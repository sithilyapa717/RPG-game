using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    public sealed partial class Citizen
    {
        public string Purpose, Contact, Avoid;
        public int RetryAfter, NextThink, LastPlanDay;
        public List<string> Agenda=new List<string>();
        public List<string> Diary=new List<string>();
    }

    public sealed partial class Region
    {
        public int ChosenPlans, CompletedPlans, FailedSteps, LessonsGiven, Recovered;
        const int MoneyInHand=1, FoodInHand=2, Secured=4, Settled=8, Skilled=16;
        sealed class StepOption
        {
            public string Verb;
            public int Needs,Adds,Cost;
        }

        void Record(Citizen c,string message)
        {
            if(c.Diary.Count>=12) c.Diary.RemoveAt(0);
            c.Diary.Add(Days+" "+message);
        }

        // Search only the reachable states for this decision. Balances and contacts
        // are checked again before each transfer, including after a reload.
        static List<string> Route(int start,int goal,List<StepOption> options)
        {
            var cost=new int[32]; var previous=new int[32]; var via=new string[32];
            for(int i=0;i<32;i++) cost[i]=int.MaxValue;
            cost[start]=0;
            // Every edge adds a fact, so integer order is topological.
            int best=-1;
            for(int state=start;state<32;state++)
            {
                if(cost[state]==int.MaxValue) continue;
                if((state&goal)!=0 && (best<0 || cost[state]<cost[best])) best=state;
                foreach(var op in options)
                {
                    if((state&op.Needs)!=op.Needs) continue;
                    int next=state|op.Adds;
                    if(cost[next]<=cost[state]+op.Cost) continue;
                    cost[next]=cost[state]+op.Cost; previous[next]=state; via[next]=op.Verb;
                }
            }
            var result=new List<string>();
            for(int i=best;i>start;i=previous[i]) result.Add(via[i]);
            result.Reverse(); return result;
        }

        Citizen Dependent(Citizen c)
        {
            Citizen need=null;
            foreach(var kid in Homes[c.Home])
                if(kid.Age<18 && kid.Death==0 && kid.Hunger>0 && (need==null || kid.Hunger>need.Hunger)) need=kid;
            return need;
        }

        public void Consider(Citizen c)
        {
            if(!Free(c) || c.Age<18 || c.Agenda.Count>0) return;
            var child=Dependent(c);
            bool protect=child!=null && (c.Hunger<3 || c.Loyalty>=80);
            bool food=protect || c.Hunger>0;
            bool debt=c.Debt>0;
            int goal=food?Secured:debt?Settled:Skilled;
            var market=Markets[c.Area];
            var choices=new List<StepOption>();
            void Offer(string verb,int needs,int adds,int effort)
            {
                if(c.RetryAfter>Days && c.Avoid==verb) return;
                int score=Estimate(c,effort,Roll(c.Id,650+choices.Count,121)-60);
                choices.Add(new StepOption{Verb=verb,Needs=needs,Adds=adds,Cost=Math.Max(1,score)});
            }
            c.Contact=null;
            if(food || debt)
            {
                if(Treasury>=LocalPrice(c.Area) && c.Health>=65) Offer("carry goods",0,MoneyInHand,4);
                if(c.Savings>=LocalPrice(c.Area)) Offer("withdraw savings",0,MoneyInHand,2);
                if(food)
                {
                    if(market.Stored>0) Offer("buy food",MoneyInHand,FoodInHand,2);
                    if(c.Friend!=null && c.Trust>=35 && Residents[c.Friend].Area==c.Area)
                        Offer("ask friend",0,FoodInHand,Math.Max(1,9-c.Trust/15));
                    if(AtReserve(c) && Reserve>0) Offer("petition for relief",0,FoodInHand,5);
                    Offer("seek forest food",0,FoodInHand,4+Councils[c.Area].Danger/10);
                    c.Contact=protect?child.Id:c.Id;
                    Offer("feed household",FoodInHand,Secured,1);
                }
                else Offer("repay loan",MoneyInHand,Settled,1);
            }
            else if(c.Age<50 && c.Mastery<95)
            {
                var tutor=Areas[c.Area].FirstOrDefault(x=>x!=c && x.Job==c.Job && Free(x) && x.Age>=18 && x.Mastery>=c.Mastery+15);
                if(tutor!=null)
                {
                    c.Contact=tutor.Id;
                    Offer("learn from mentor",0,Skilled,3);
                }
                Offer("practice alone",0,Skilled,6);
            }
            int start=(c.Coins>=LocalPrice(c.Area)?MoneyInHand:0)|(c.Food>0?FoodInHand:0);
            c.Agenda=Route(start,goal,choices);
            c.NextThink=Days+30;
            if(c.Agenda.Count==0) return;
            c.Purpose=food?protect?"Protect child":"Survive":debt?"Reduce debt":"Improve craft";
            c.Intention=c.Agenda[0]; ChosenPlans++;
            Record(c,c.Purpose+" via "+string.Join(" / ",c.Agenda));
        }

        bool Execute(Citizen c,string step)
        {
            var person=c.Contact==null?null:Residents[c.Contact];
            switch(step)
            {
                case "carry goods":
                    if(Treasury<LocalPrice(c.Area) || c.Health<65) return false;
                    Treasury-=LocalPrice(c.Area); c.Coins+=LocalPrice(c.Area); PaidWages+=LocalPrice(c.Area); break;
                case "withdraw savings":
                    if(c.Savings<LocalPrice(c.Area)) return false;
                    c.Savings-=LocalPrice(c.Area); c.Coins+=LocalPrice(c.Area); break;
                case "buy food":
                    if(c.Coins<LocalPrice(c.Area) || Markets[c.Area].Stored<1) return false;
                    c.Coins-=LocalPrice(c.Area); Treasury+=LocalPrice(c.Area);
                    Markets[c.Area].Stored--; Surplus--; c.Food++; break;
                case "ask friend":
                    if(c.Friend==null) return false;
                    var donor=Residents[c.Friend];
                    if(donor.Area!=c.Area || !Free(donor) || donor.Food<2 || donor.Hunger>0 || c.Trust<35) return false;
                    donor.Food--; c.Food++; c.Trust=Math.Min(100,c.Trust+4);
                    Record(donor,"Shared food with "+c.Id); break;
                case "petition for relief":
                    if(!AtReserve(c) || Reserve<=0) return false;
                    Reserve--; Surplus--; Released++; c.Food++; break;
                case "seek forest food":
                    ForestTrips++;
                    if(Monsters && Roll(c.Id,673,1000)<Councils[c.Area].Danger)
                    { Hurt(c,"forest encounter",8); return false; }
                    if(Roll(c.Id,674,100)>=65) return false;
                    c.Food++; Harvest++; Foraged++; break;
                case "feed household":
                    if(c.Food==0 || person==null || person.Death!=0 || person.Home!=c.Home || person.Hunger==0) return false;
                    c.Food--; Consumed++; person.Hunger=0; break;
                case "repay loan":
                    int n=Math.Min(c.Debt,c.Coins);
                    if(n<1) return false;
                    c.Coins-=n; Treasury+=n; c.Debt-=n; break;
                case "learn from mentor":
                    if(person==null || !Free(person) || person.Area!=c.Area || person.Job!=c.Job ||
                        person.Mastery<=c.Mastery || person.LastPlanDay==Days) return false;
                    person.LastPlanDay=Days;
                    c.Mastery=Math.Min(100,c.Mastery+2); LessonsGiven++;
                    Record(person,"Mentored "+c.Id); break;
                case "practice alone": c.Mastery=Math.Min(100,c.Mastery+1); break;
                default: throw new InvalidOperationException(step);
            }
            return true;
        }

        public void ThinkDay(Citizen c) { if(Intend(c)) DoErrand(c); }
        bool Needy(Citizen c)=>c.Hunger>0 || (Markets[c.Area].Stored==0 && Dependent(c)!=null);

        // In the morning people decide what they mean to get done today.
        bool Intend(Citizen c)
        {
            c.Errand=null;
            if(c.Age<18 || !Free(c) || c.LastPlanDay==Days) return false;
            bool hungry=Needy(c);
            if(c.Agenda.Count>0 && (hungry!=(c.Purpose=="Survive" || c.Purpose=="Protect child") ||
                (c.Purpose=="Reduce debt" && c.Debt==0)))
            { c.Agenda.Clear(); Record(c,"Priorities changed"); }
            if(c.Agenda.Count==0 && (hungry || c.Debt>0 || (c.NextThink<=Days && c.Age<50 && Roll(c.Id,680,90)==0)))
                Consider(c);
            if(c.Agenda.Count==0) return false;
            c.Errand=c.Agenda[0]; return true;
        }
        // The errand itself, at the place and the minute they get to it.
        internal void DoErrand(Citizen c)
        {
            if(c.Agenda.Count==0 || c.Agenda[0]!=c.Errand || c.LastPlanDay==Days || !Free(c)) return;
            if(Everyday!=null && (c.Purpose=="Survive" || c.Purpose=="Protect child") && !Needy(c) && Dependent(c)==null)
            { c.Agenda.Clear(); c.Intention="There was enough to eat after all"; Record(c,c.Intention); return; }
            c.LastPlanDay=Days;
            string step=c.Agenda[0];
            if(!Execute(c,step))
            {
                c.Avoid=step; c.RetryAfter=Days+7; c.Agenda.Clear();
                c.Insight=Math.Min(12,c.Insight+1); c.NextThink=Days+1; FailedSteps++;
                Record(c,"Failed "+step); c.Intention="Reconsider"; return;
            }
            Record(c,"Completed "+step);
            c.Agenda.RemoveAt(0);
            if(c.Agenda.Count==0){ CompletedPlans++; c.Intention="Completed "+c.Purpose; }
            else c.Intention=c.Agenda[0];
        }
    }
}
