using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    public sealed partial class Citizen
    {
        public string Trade, Mentor, School;
        public int Training, Savings, Plot, SchoolDays, Moved;
    }

    public sealed partial class Region
    {
        public int FamilyCareers, Careers, Retrained, Inherited, Enrolled, RefusedFees, Migrants;
        public long SchoolFund,SchoolCosts,PaidWages;
        static bool Grower(Citizen c)=>c.Job=="farmer" || c.Job=="herder";
        Citizen Teacher(Citizen c)
        {
            Residents.TryGetValue(c.A??"",out var a);
            Residents.TryGetValue(c.B??"",out var b);
            if(c.Guardian!=null) Residents.TryGetValue(c.Guardian,out a);
            if(a==null || a.Death!=0 || a.Job=="retired") return b!=null && b.Death==0?b:null;
            if(b==null || b.Death!=0 || b.Job=="retired") return a;
            return (Grower(a)!=Grower(b))?(Grower(a)?a:b):(c.Temper<50?a:b);
        }

        void TrainingMonth(Citizen c)
        {
            if(c.School!=null)
            {
                if(Free(c))
                {
                    bool attended=Roll(c.Id,401,100)<80 && (Everyday==null || c.StudyTime>=1500);
                    c.SchoolDays+=attended?22:4;
                    if(c.Noble && attended){ c.ExtraClasses+=4; c.SchoolDays+=4; }
                }
                return;
            }
            var adult=Teacher(c);
            if(adult==null) return;
            if(c.Age>=10 && c.Age<=17 && c.Hunger==0 && c.Health>=70)
            {
                var mate=adult.Partner==null?null:Residents[adult.Partner];
                int first=Math.Max(0,adult.Coins-20-adult.Debt);
                int second=mate==null?0:Math.Max(0,mate.Coins-20-mate.Debt);
                int fee=c.Noble?World.NobleTuition:World.Tuition;
                int budget=first+second+adult.Savings+(mate?.Savings??0);
                string school=c.Temper<50?"Mere":"Sword";
                if(!c.Noble && budget<fee && c.Training>=4 && Roll(c.Id,750,1000)<8)
                {
                    var tutor=Scout(c.Area,school,c.Intelligence,c.Training,c.Id);
                    if(tutor!=null)
                    {
                        c.Sponsor=tutor.Id; c.School=school;
                        Scholarships++; Enrolled++;
                        Tell(tutor.Name+" secured a place for "+c.Name);
                        return;
                    }
                }
                if(budget>=fee)
                {
                    int due=fee;
                    foreach(var payer in new[]{adult,mate})
                    {
                        if(payer==null) continue;
                        int saved=Math.Min(due,payer.Savings);
                        due-=saved; payer.Savings-=saved;
                        int spent=Math.Min(due,Math.Max(0,payer.Coins-20-payer.Debt));
                        due-=spent; payer.Coins-=spent;
                    }
                    if(due!=0) throw new InvalidOperationException("Incomplete tuition");
                    SchoolFund+=fee; c.PaidFee=fee; Enrolled++;
                    if(c.Noble) NobleAdmissions++;
                    c.School=school;
                    return;
                }
                RefusedFees++;

            }
            if(Free(adult) && Free(c))
            {
                if(Everyday!=null && c.StudyTime<600) return;
                if(c.Inspired) { c.Training+=2; return; } // their mind is made up already
                if(c.Trade!=adult.Job) c.Training/=2;
                c.Trade=adult.Job; c.Mentor=adult.Id; c.Training++;
            }
        }

        void Graduate(Citizen c)
        {
            Careers++;
            var teacher=Teacher(c);
            string family=Useful(c,c.Trade??teacher?.Job);
            int preference=Math.Min(90,60+c.Training);
            var call=Resilient?Callings.LastOrDefault(x=>x.Closed==0 && x.Area==c.Area):null;
            if(c.Inspired && c.Trade!=null) { c.Job=c.Trade; c.Mastery=Math.Max(c.Mastery,30+c.Intelligence/4+Math.Min(15,c.Training/4)); }
            else if(call!=null && Roll(c.Id,969,100)<30+Math.Min(30,call.Months*5)) { c.Job=call.Trade; c.Mastery=Math.Max(c.Mastery,18); call.Taken++; Refilled++; }
            else if(c.SchoolDays>=180) c.Job=c.School=="Sword"?"guard":"warden";
            else if(c.Plot>0 && (family==null || family=="farmer" || family=="herder")) c.Job=c.Trade=="herder"?"herder":"farmer";
            else if(family!=null && family!="retired" && Roll(c.Id,402,100)<preference) c.Job=family;
            else c.Job=PriceIndex>=3?"farmer":(c.Skill>40?"smith":"labourer");
            if(c.Job==family) FamilyCareers++;
            if(Grower(c) && c.Plot==0) c.Plot=1;
            c.Guardian=null;
            c.Adventurer=c.SchoolDays>=180 || Roll(c.Id,76,1000)<30;
        }

        void PassFarm(Citizen c)
        {
            if(c.Plot==0) return;
            Citizen heir=null;
            foreach(var id in c.Kin)
            {
                var x=Residents[id];
                if(x.Death==0 && x.Plot==0 && (heir==null || x.Training>heir.Training)) heir=x;
            }
            if(heir==null && c.Partner!=null) heir=Residents[c.Partner];
            if(heir==null) return;
            heir.Plot=1; c.Plot=0; Inherited++;
            if(heir.Age>=18 && heir.Age<70 && (heir.Job=="labourer" || heir.Trade==c.Job)) heir.Job=c.Job;
        }

        void LabourMarket()
        {
            // Board and instruction pay into the same public market that funds wages.
            int costs=(int)Math.Min(SchoolFund,Enrolled*2L);
            SchoolFund-=costs; SchoolCosts+=costs; Treasury+=costs;
            int live=List.Count-Deaths;
            int need=Math.Max(0,(live+6)/7+live/60-Workforce);
            PriceIndex=Surplus<live*15L?5:need>0?3:Surplus>live*95L?1:2;
            string destination=null;
            int gap=0;
            foreach(var pair in Markets)
            {
                var m=pair.Value;
                if(m.Population-7*m.Workers>gap){gap=m.Population-7*m.Workers; destination=pair.Key;}
            }
            for(int i=0;i<List.Count;i++)
            {
                var c=List[(i+Days*73)%List.Count];
                if(c.Death!=0) continue;
                if(c.Age>=8 && c.Age<18){ TrainingMonth(c); continue; }
                if(c.Age<18 || c.Age>=70 || !Free(c)) continue;
                if(need>0 && !Grower(c) && (c.Job=="labourer" || c.Debt>c.Coins || c.Job=="porter" || (need>live/100 && c.Job!="guard" && c.Job!="merchant" && c.Job!="carter")) &&
                    Roll(c.Id,403,100)<PriceIndex*4 && (Treasury>=3 || c.Coins>=3))
                {
                    if(destination!=null && gap>0 && c.Partner==null && c.Kin.Count==0 && c.Area!=destination &&
                        c.Moved==0 && c.Guardian==null && c.Betrothed==null && c.Due==0 && c.Friend==null && c.Rival==null && !Homes[c.Home].Any(x=>x.Guardian==c.Id))
                    {
                        Homes[c.Home].Remove(c);
                        c.Home="homestead-"+c.Id;
                        Homes.Add(c.Home,new List<Citizen>{c});
                        Areas[c.Area].Remove(c); c.Area=destination; Areas[c.Area].Add(c);
                        c.Moved=Days; Migrants++; gap-=7;
                    }
                    c.Job=Roll(c.Id,404,2)==0?"farmer":"herder";
                    c.Plot=1;
                    if(Treasury>=3){ Treasury-=3; c.Coins+=3; }
                    else { c.Coins-=3; Treasury+=3; }
                    Retrained++; need--;
                }
                // Monthly market dues fund relief and a shortage premium for producers.
                int tax=Math.Min(Math.Max(0,c.Coins-15),PriceIndex);
                Treasury+=tax; c.Coins-=tax;
                if(Grower(c) || c.Coins<24 || c.Job=="merchant")
                {
                    int wage=Math.Min(Treasury,Grower(c)?PriceIndex*2:c.Job=="merchant"?5:2);
                    Treasury-=wage; c.Coins+=wage; PaidWages+=wage;
                }
                if(c.Loyalty>=55 && c.Debt==0 && c.Coins>18 && c.Savings<World.Tuition)
                {
                    int deposit=Math.Min(2,c.Coins-18);
                    c.Coins-=deposit; c.Savings+=deposit;
                }
            }
        }
    }
}
