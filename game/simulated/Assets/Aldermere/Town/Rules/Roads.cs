using System;
using System.Linq;
using System.Collections.Generic;

namespace Aldermere.Town
{
    public sealed partial class Region
    {
        public int Robberies,Reports,Sentences,Aid;
        public long Harvest,Consumed;
        public Dictionary<string,List<Citizen>> Homes=new Dictionary<string,List<Citizen>>();
        public Dictionary<string,List<Citizen>> Areas=new Dictionary<string,List<Citizen>>();
        public void Register(Citizen c)
        {
            Profile(c);
            if(!Homes.ContainsKey(c.Home)) Homes[c.Home]=new List<Citizen>();
            if(!Areas.ContainsKey(c.Area)) Areas[c.Area]=new List<Citizen>();
            Homes[c.Home].Add(c); Areas[c.Area].Add(c);
        }
        public void Road(Citizen actor,Citizen target,Citizen witness,CrimeScene scene=null)
        {
            if(!Free(actor) || !Free(target) || actor.Struck!=0 || target.Struck!=0 || actor==target || actor.Area!=target.Area || actor.Death!=0 || target.Death!=0 ||
                actor.Age<18 || target.Age<18 || actor.Jail>Days || target.Jail>Days || target.Coins<1) return;
            bool hungry=Homes[actor.Home].Any(c=>c.Death==0 && c.Hunger>=2);
            bool debt=actor.Debt>actor.Coins;
            if(!actor.Bandit && !hungry && !debt) return;
            if(!actor.Bandit && hungry && target.Food>=3 && Roll(target.Id,35,100)<65)
            {
                target.Food--; actor.Food++; Aid++; return;
            }
            int risk=actor.Bandit?75:actor.Hunger>=3?35:12;
            if(Roll(actor.Id,33,100)>=risk) return;
            int taken=Math.Min(target.Coins,5);
            target.Coins-=taken; actor.Coins+=taken; Robberies++;
            if(actor.Temper>=80 && Roll(actor.Id,97,100)<15)
            { Homicide(actor,target,"robbery",witness,scene); return; }
            string reason=actor.Bandit?"habit":hungry?"hunger":"debt";
            Tell(actor.Name+" robbed "+target.Name+" for "+taken+" ("+reason+")");
            var file=Open("robbery",actor,target,reason,taken,witness,scene); var guard=OnTheSpot(actor,target,witness,scene); if(guard==null) return;
            // Caught in the act: the coins go straight back, and there is nothing to find out.
            Report(file); file.Officer=guard.Id; file.Clues.Add(new Clue{From=guard.Id,About=actor.Id,Weight=100,Why="caught in the act",Day=Days}); file.Held=Math.Max(1,Days);
            Seize(actor,guard,scene?.Minute??0); Convict(file,actor); Tell(guard.Name+" caught "+actor.Name+" in the act");
        }
        void Economy()
        {
            Provision(); Lean(List.Count-Deaths);
            if(Everyday==null) WholeDay();
            if(Days%30==0) { LabourMarket(); TradesMonth(); foreach(var c in List) c.StudyTime=0; }
            if(Everyday!=null) foreach(var c in List) Intend(c);
            Wake();
        }
        public long Surplus,Spoiled;
    }
}
