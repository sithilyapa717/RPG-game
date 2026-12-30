using System;
using System.Linq;
using System.Collections.Generic;

namespace Aldermere.Town
{
    public sealed partial class Region
    {
        public int Robberies,Reports,Sentences,Aid,Harvest,Consumed;
        public Dictionary<string,List<Citizen>> Homes=new Dictionary<string,List<Citizen>>();
        public Dictionary<string,List<Citizen>> Areas=new Dictionary<string,List<Citizen>>();
        public void Register(Citizen c)
        {
            Profile(c);
            if(!Homes.ContainsKey(c.Home)) Homes[c.Home]=new List<Citizen>();
            if(!Areas.ContainsKey(c.Area)) Areas[c.Area]=new List<Citizen>();
            Homes[c.Home].Add(c); Areas[c.Area].Add(c);
        }
        public void Road(Citizen actor,Citizen target,Citizen witness)
        {
            if(!Free(actor) || !Free(target) || actor==target || actor.Area!=target.Area || actor.Death!=0 || target.Death!=0 ||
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
            { Homicide(actor,target,"robbery",witness); return; }
            string reason=actor.Bandit?"habit":hungry?"hunger":"debt";
            Tell(actor.Name+" robbed "+target.Name+" for "+taken+" ("+reason+")");
            if(witness==null || witness==actor || witness==target || witness.Death!=0 || witness.Area!=actor.Area ||
                witness.Age<16 || !Free(witness)) return;
            Reports++;
            var guard=Areas[actor.Area].FirstOrDefault(g=>g.Job=="guard" && g.Death==0 && g!=actor && g!=target && Free(g));
            if(guard==null) return;
            actor.Coins-=taken; target.Coins+=taken;
            int fine=Math.Min(actor.Coins,2); Treasury+=fine; actor.Coins-=fine;
            actor.Jail=Days+3; Sentences++;
            Tell(guard.Name+" recovered the money on "+witness.Name+"'s evidence");
        }
        void Economy()
        {
            long stock=Surplus;
            Surplus=0;
            foreach(var area in Areas.Values)
            {
                foreach(var c in area)
                {
                    if(c.Death!=0) continue;
                    if(Free(c) && c.Age>=18 && c.Age<70)
                    {
                        int crops=c.Job=="farmer" || c.Job=="herder"?7:0;
                        stock+=crops; Harvest+=crops;
                    }
                }
            }
            foreach(var area in Areas.Values)
            {
                // Estate commons first, then family stores. Rotate the queue each day.
                for(int i=0;i<area.Count;i++)
                {
                    var c=area[(i+Days*73)%area.Count];
                    if(c.Death!=0) continue;
                    var donor=stock>0?null:c.Food>0?c:Homes[c.Home].FirstOrDefault(x=>x.Food>0);
                    if(stock>0 || donor!=null)
                    {
                        if(stock>0) stock--; else donor.Food--;
                        Consumed++; c.Hunger=0; c.Health=Math.Min(100,c.Health+1);
                    }
                    else if(++c.Hunger>=4 && (c.Health-=5)<=0) Die(c,"hunger");
                }
                foreach(var c in area)
                {
                    if(c.Death!=0 || c.Age<18 || !Free(c)) continue;
                    if(c.Debt>0 && c.Coins>0){ c.Debt--; c.Coins--; Treasury++; }
                    if(Roll(c.Id,22,1000)>=(c.Bandit?100:4)) continue;
                    var victim=area[Roll(c.Id,23,area.Count)];
                    var witness=Roll(c.Id,24,2)==0?null:area[Roll(c.Id,25,area.Count)];
                    if(witness==null && Councils[c.Area].Patrol)
                        witness=area.FirstOrDefault(g=>g.Job=="guard" && Free(g));
                    Road(c,victim,witness);
                }
            }
            Surplus=Math.Min(stock,(List.Count-Deaths)*21L);
            Spoiled+=stock-Surplus;
        }
        public long Surplus,Spoiled;
    }
}
