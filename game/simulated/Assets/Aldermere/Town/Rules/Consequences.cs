using System;
using System.Linq;
using System.Collections.Generic;

namespace Aldermere.Town
{
    public sealed partial class Citizen
    {
        public int Skill,ReturnDay,FeverUntil,WoundUntil,Expeditions;
        public bool Adventurer;
    }

    public sealed class Inquiry
    {
        public string Suspect,Victim,Witness,Motive,Officer;
        public int Opened,Closed;
    }

    public sealed partial class Region
    {
        public Dictionary<string,int> Causes=new Dictionary<string,int>();
        public List<Inquiry> Cases=new List<Inquiry>();
        public int Trips,Victories,Injuries,Fevers,Healing,Orphans,Placed,Convictions;
        public bool Monsters=true;

        void Loss(Citizen c,string cause,Citizen killer)
        {
            Councils[c.Area].Deaths++;
            Councils[c.Area].Last=c.Name+" died from "+cause;
            c.Cause=cause; c.Killer=killer?.Id;
            Causes.TryGetValue(cause,out int count); Causes[cause]=count+1;
            if(c.Partner!=null)
            {
                var spouse=Residents[c.Partner];
                spouse.Partner=null; spouse.Alliance=false; spouse.Mourning=Days+120;
                spouse.GriefUntil=Days+90; c.Partner=null;
            }
            if(c.Betrothed!=null){ Residents[c.Betrothed].Betrothed=null; c.Betrothed=null; }
            foreach(var id in c.Kin)
            {
                var kid=Residents[id];
                if(kid.Death!=0) continue;
                kid.GriefUntil=Days+90;
                if(kid.Age>=18 || (Residents.TryGetValue(kid.A,out var a) && a.Death==0) ||
                    (Residents.TryGetValue(kid.B,out var b) && b.Death==0)) continue;
                Orphans++;
                var keeper=Homes[kid.Home].FirstOrDefault(x=>x.Age>=18 && Free(x));
                if(keeper==null && c.Friend!=null && Residents.TryGetValue(c.Friend,out var friend) &&
                    Free(friend) && c.Trust>=40) keeper=friend;
                // A surviving adult sibling may have moved away on marriage.
                if(keeper==null) keeper=c.Kin.Select(k=>Residents[k]).FirstOrDefault(x=>x.Age>=18 && Free(x));
                if(keeper==null)
                {
                    Tell(kid.Name+" needs a guardian in "+kid.Area);
                    continue;
                }
                Homes[kid.Home].Remove(kid); kid.Home=keeper.Home; Homes[kid.Home].Add(kid); Relocate(kid,keeper.Area);
                kid.Guardian=keeper.Id; Placed++;
            }
        }

        public void Homicide(Citizen actor,Citizen victim,string motive,Citizen witness)
        {
            if(actor==victim || actor.Age<18 || victim.Age<18 || !Free(actor) || victim.Death!=0 ||
               actor.Area!=victim.Area) return;
            bool seen=witness!=null && witness!=actor && witness!=victim && witness.Area==actor.Area &&
                witness.Age>=16 && Free(witness);
            Cases.Add(new Inquiry{Suspect=actor.Id,Victim=victim.Id,Motive=motive,
                Witness=seen?witness.Id:null,Opened=Days});
            if(seen) Reports++;
            Die(victim,"homicide",actor);
        }

        void HearCases()
        {
            foreach(var file in Cases)
            {
                if(file.Closed!=0 || file.Witness==null || Days<file.Opened+3) continue;
                var suspect=Residents[file.Suspect];
                if(suspect.Death!=0 || suspect.ReturnDay!=0) continue;
                var officer=Areas[suspect.Area].FirstOrDefault(x=>x.Job=="guard" && x!=suspect && Free(x));
                if(officer==null) continue;
                file.Officer=officer.Id; file.Closed=Days; Convictions++;
                suspect.Jail=Math.Max(suspect.Jail,Days+365);
                Tell(officer.Name+" detained "+suspect.Name+" after testimony about "+Residents[file.Victim].Name);
            }
        }

        void Hurt(Citizen c,string reason,int fatal)
        {
            if(Roll(c.Id,120,100)<fatal){ Die(c,reason); return; }
            c.Health=Math.Max(1,c.Health-35); c.WoundUntil=Days+12; Injuries++;
        }

        void Hazards(Citizen c,Council town,List<Citizen> area)
        {
            if(c.Death!=0) return;
            if(c.ReturnDay>0)
            {
                if(c.ReturnDay>Days) return;
                c.ReturnDay=0;
                if(Monsters && Roll(c.Id,101,100)<Math.Max(4,town.Danger-c.Skill/2-c.Scouting))
                {
                    Hurt(c,"expedition",Math.Max(3,25-c.Skill/4-c.Defence));
                    return;
                }
                c.Skill=Math.Min(95,c.Skill+3); Victories++;
                var relic=Works.FirstOrDefault(w=>w.LostAt==c.Area);
                if(relic!=null && Roll(c.Id,681,100)<10+c.Skill/3) Recover(c,relic);
                town.Danger=Math.Max(5,town.Danger-3);
                int reward=Math.Min(3,Treasury);
                Treasury-=reward; c.Coins+=reward;
            }
            if(c.FeverUntil==Days)
            {
                int severity=(c.Age<5?13:c.Age>=60?20:4)+(c.Health<60?10:0);
                if(town.Clinic>0){ town.Clinic--; severity/=3; Healing++; }
                if(Roll(c.Id,102,100)<severity){ Die(c,"fever"); return; }
                c.FeverUntil=0;
            }
            if(c.WoundUntil==Days && c.Health<80)
            {
                int risk=7;
                if(town.Clinic>0){ town.Clinic--; Healing++; risk=2; }
                if(Roll(c.Id,112,100)<risk){ Die(c,"wounds"); return; }
            }
            if(c.FeverUntil==0 && Roll(c.Id,103,100000)<(c.GriefUntil>Days?80:38)*town.Cold)
            {
                c.FeverUntil=Days+6; c.Health=Math.Max(1,c.Health-18); Fevers++;
                if(Roll(c.Id,104,100)<28)
                {
                    var met=Everyday!=null && Roll(c.Id,113,2)==0?Acquaintance(c,114,null):null;
                    var contact=met!=null && met.FeverUntil==0 && met.ReturnDay==0?met:Homes[c.Home].FirstOrDefault(x=>x!=c && x.Death==0 && x.FeverUntil==0 && x.ReturnDay==0);
                    if(contact!=null){ contact.FeverUntil=Days+7; contact.Health=Math.Max(1,contact.Health-18); Fevers++; }
                }
            }
            if(c.Age<18 || !Free(c) || c.FeverUntil>Days || c.WoundUntil>Days) return;
            if(c.Feuding && c.Rival!=null && c.Grudge>=70 && c.Temper>=85 && Roll(c.Id,105,10000)<12)
            {
                var target=Residents[c.Rival];
                if(Free(target))
                {
                    Homicide(c,target,"political feud",area[Roll(c.Id,106,area.Count)]);
                    return;
                }
            }
            if(c.Age>=70) return;
            if(c.Adventurer && c.Due==0 && c.GriefUntil<=Days && Roll(c.Id,107,1000)<18)
            {
                c.ReturnDay=Days+3+Roll(c.Id,108,6); c.Expeditions++; Trips++; town.Trips++;
                return;
            }
            bool wild=c.Job=="herder" || c.Job=="carter" || c.Job=="courier" || c.Job=="woodworker";
            if(wild && Monsters && Roll(c.Id,109,100000)<town.Danger/(town.Watch>0?3:1))
            {
                Hurt(c,"monster",town.Watch>0?7:20);
                town.Danger=Math.Min(95,town.Danger+4);
            }
            else if((c.Job=="miner" || c.Job=="smith" || c.Job=="miller") && Roll(c.Id,110,100000)<19)
                Hurt(c,"work accident",12);
        }

        void DistrictDay()
        {
            HearCases();
            foreach(var pair in Areas)
            {
                var area=pair.Value; var town=Councils[pair.Key];
                if((Days-1)%30==0) CouncilDay(area,town);
                town.Watch=0; town.Cold=1+.6f*(1-Math.Min(1,Cover(pair.Key,"weaver")));
                foreach(var member in area)
                    if((member.Job=="guard" || member.Job=="watch" || member.Job=="warden") && Free(member))
                        town.Watch++;
                if(Days%7==1)
                {
                    int wards=0,medics=0;
                    foreach(var member in area)
                    {
                        if(member.WardArt && Free(member)) wards++;
                        if(member.HealingArt && Free(member)) medics++;
                    }
                    { float healers=Math.Min(1.25f,Cover(pair.Key,"healer")); town.Clinic=Math.Max(healers>.2f?1:0,(int)(area.Count/(town.Patrol?400:140)*healers))+medics; }
                    town.Danger=Math.Min(95,Math.Max(5,town.Danger-Math.Min(3,wards)+Roll(pair.Key,111,7)-(town.Patrol && town.Watch>0?4:1)));
                }
                foreach(var c in area) Hazards(c,town,area);
            }
        }
    }
}
