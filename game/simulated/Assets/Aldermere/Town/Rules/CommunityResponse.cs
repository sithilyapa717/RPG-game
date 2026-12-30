using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    public sealed partial class Region
    {
        internal void RememberShock(Citizen person,string action)
        {
            person.Intention=action;
            Record(person,action);
        }
    }

    public sealed partial class LandSession
    {
        public int CareRefusals,RiskRefusals,DebtShifts,FamilyGifts;
        internal bool TakeShift(Citizen person,int minutes,int danger,int pay)
        {
            var r=Town.EstateRegion;
            var home=r.Homes[person.Home];
            bool care=home.Any(c=>c.Death==0 && (c.Age<6 || c.Health<40));
            if(care && !home.Any(c=>c!=person && r.Available(c)) && minutes>180)
            {
                CareRefusals++;
                r.RememberShock(person,"Stay home as sole carer");
                return false;
            }
            int risk=Region.Estimate(person,danger,r.Roll(person.Id,904,81)-40);
            int need=person.Debt>person.Coins ? 18 : 0;
            int tolerance=30+person.Skill/3+person.Temper/5+pay*5+need;
            // Danger is a district index. Escorts and road exposure reduce its weight.
            int exposure=risk/3+Math.Min(20,minutes/240)+(100-person.Health)/3;
            if(exposure>tolerance)
            {
                RiskRefusals++;
                r.RememberShock(person,"Refuse dangerous haul");
                return false;
            }
            if(need>0 && pay>0) DebtShifts++;
            r.RememberShock(person,need>0 && pay>0?"Take freight work for debt":pay>0?"Take freight work":"Carry the grain levy");
            return true;
        }

        internal void AidFamily(Citizen giver)
        {
            var r=Town.EstateRegion;
            if(!r.Available(giver) || giver.Food<2 || giver.Hunger!=0 || giver.Loyalty<35) return;
            var kin=r.Homes[giver.Home].Where(c=>c.Death==0 && c.Hunger>0 && c.Food==0 && !Away(c.Id))
                .OrderByDescending(c=>c.Hunger+(c.Age<12?2:0)).FirstOrDefault();
            if(kin==null) return;
            giver.Food--; kin.Food++; FamilyGifts++; r.Aid++;
            r.RememberShock(giver,"Save a ration for "+kin.Name);
            r.RememberShock(kin,"Family food from "+giver.Name);
        }

        public Dictionary<string,string> Watchmen=new Dictionary<string,string>();
        public int Patrols,Shared,Refusals;
        public Dictionary<string,int> WatchDuty=new Dictionary<string,int>();
        internal bool OnWatch(Citizen c) => WatchDuty.TryGetValue(c.Id,out int end) &&
            end>Town.Now && c.Death==0;

        // Construct a separate scenario. The live session and its save never enter this method.
        public static LandSession FloodTrial(string folder,IEnumerable<EstateRoad> roads)
        {
            var trial=new LandSession(folder,1459);
            trial.MapEstate(roads);
            var r=trial.Town.EstateRegion;
            trial.AdvanceSeconds(3*3600);
            r.Flood(Village,35);
            var granary=r.Markets[Village];
            r.Spoiled+=granary.Stored; r.Surplus-=granary.Stored; granary.Stored=0;
            foreach(var c in r.Areas[Village])
            {
                if(c.Age>=18) continue;
                c.Food=0; c.Hunger=1;
            }
            trial.Incident(Village,"Millbrook flood trial. Granary lost and children missed breakfast.");
            return trial;
        }

        void AnswerRaid(string edge,Citizen driver,Citizen thief)
        {
            var r=Town.EstateRegion;
            r.RememberShock(driver,"Report the raid in "+edge);
            r.RememberShock(thief,"Hide stolen food at home");
            var local=r.Areas[edge];
            var captain=local.Where(c=>r.Available(c) && c!=thief).OrderByDescending(c=>c.Influence+c.Intelligence).FirstOrDefault();
            if(captain==null)
            {
                local=r.Areas[Roads[edge].To];
                captain=local.Where(r.Available).OrderByDescending(c=>c.Influence+c.Intelligence).FirstOrDefault();
                if(captain==null) { Refusals++; Incident(edge,"No one could organise a watch."); return; }
            }
            var volunteer=local.Where(c=>r.Available(c) && c!=thief && c.Hunger==0 && !c.Bandit)
                .OrderByDescending(c=>c.Skill+c.Loyalty).FirstOrDefault();
            if(volunteer==null || (r.Treasury==0 && volunteer.Loyalty<40))
            {
                Refusals++;
                r.RememberShock(captain,"Petition for patrol wages");
                Incident(edge,captain.Name+" could not staff a watch.");
                return;
            }
            if(r.Treasury>0) {r.Treasury--; volunteer.Coins++;}
            Watchmen[edge]=volunteer.Id; WatchUntil[edge]=Town.Now+2880;
            WatchDuty[volunteer.Id]=WatchUntil[edge]; Patrols++;
            r.RememberShock(volunteer,"Guard the crossing after a raid");
            Incident(edge,captain.Name+" organised a two-day watch with "+volunteer.Name+".");
        }

        // Bread is taken from actual stores in the same community before the next meal.
        void Neighbours()
        {
            var r=Town.EstateRegion;
            foreach(var pair in r.Areas)
            {
                var area=pair.Value;
                if(r.Markets[pair.Key].Stored>=area.Count) continue;
                foreach(var giver in area) AidFamily(giver);
                var helpers=area.Where(c=>r.Available(c) && c.Food>=3 && c.Loyalty>=55 && c.Hunger==0)
                    .OrderByDescending(c=>c.Food).ToArray();
                int n=0;
                foreach(var child in area.Where(c=>c.Death==0 && c.Age<18 && c.Food==0 && c.Hunger>0).OrderByDescending(c=>c.Hunger))
                {
                    if(n==helpers.Length) break;
                    var helper=helpers[n++];
                    helper.Food--; child.Food++; r.Aid++; Shared++;
                    r.RememberShock(helper,"Shared a ration with "+child.Name);
                    r.RememberShock(child,"Received food from "+helper.Name);
                    if(n==1) Incident(pair.Key,helper.Name+" shared food with "+child.Name+".");
                }
            }
        }
    }
}
