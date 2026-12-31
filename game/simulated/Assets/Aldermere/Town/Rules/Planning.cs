using System;
using System.Linq;
using System.Collections.Generic;

namespace Aldermere.Town
{
    public sealed partial class Citizen
    {
        public int Intelligence, Insight, Experience, LastEstimate, RefusedWork, DrainUntil;
        public string Intention;
    }

    public sealed class FloodPlan
    {
        public string Area,Reporter,Elder,Steward,Decision="Unreported";
        public int Start,Lost,Observed,Forecast,Ordered,Accepted,Repaired,Spent,End;
        public List<string> Crew=new List<string>();
    }

    public sealed partial class Region
    {
        public List<FloodPlan> Plans=new List<FloodPlan>();
        public Dictionary<string,FloodPlan> Floods=new Dictionary<string,FloodPlan>();
        public bool PublicWorks=true;

        // Equal evidence and equal uncertainty draws isolate the effect of reasoning.
        public static int Estimate(Citizen c,int evidence,int uncertainty)
        {
            int precision=Math.Min(98,c.Intelligence+c.Insight+Math.Min(12,c.Experience/4));
            return Math.Max(0,evidence+(int)Math.Round(evidence*(double)uncertainty*(100-precision)/10000));
        }

        public void Flood(string area,int percent)
        {
            if(percent<1 || percent>100 || !Markets.ContainsKey(area) || Floods.ContainsKey(area))
                throw new ArgumentException("Invalid flood");
            int plots=Areas[area].Count(x=>x.Death==0 && x.Job=="farmer" && x.Age>=18 && x.Age<70);
            if(plots==0) return;
            var plan=new FloodPlan{Area=area,Lost=(plots*percent+99)/100,Start=Days,End=Days+90};
            Floods.Add(area,plan); Plans.Add(plan); FloodHouses(area,percent);
            if(Haul?.Network==true && percent>=25 && Haul.Roads.ContainsKey(area))
                Haul.CloseRoad(area,1440+percent*12);
            Tell("Flood in "+area+". Farmers are checking their fields.");
        }

        void Decide(FloodPlan f,Citizen leader)
        {
            f.Steward=leader.Id;
            int estimate=Estimate(leader,f.Observed,Roll(leader.Id,510,141)-70);
            leader.LastEstimate=f.Forecast=estimate;
            int growing=0;
            for(int i=Days;i<f.End;i++) if((i-1)%365<270) growing++;
            int benefit=11*Math.Max(0,growing-7);
            // One worker can reclaim two plots. Compare labour with imported 100-portion lots.
            int wage=4+PriceIndex;
            int affordable=Treasury/wage;
            int hires=Math.Min((estimate+1)/2,affordable);
            if(!PublicWorks || estimate==0 || growing==0)
                f.Decision="Monitor";
            else if(hires>0 && benefit*2>wage*100/3)
            {
                f.Decision="Recruit"; f.Ordered=hires;
            }
            else if(Reserve>0 && (Haul?.Network!=true || f.Area==LandSession.City))
            {
                long food=Math.Min(Reserve,estimate*(long)growing*11);
                Reserve-=food; Markets[f.Area].Stored+=food; Released+=food;
                f.Decision="Release reserve";
            }
            else f.Decision="No funds";
            leader.Intention=f.Decision;
            Councils[f.Area].Last=leader.Name+" chose "+f.Decision+" for "+estimate+" reported plots";
            Tell(Councils[f.Area].Last);
        }

        void PlanDay()
        {
            if((Days-1)%365==30)
            {
                foreach(var area in Areas.Keys)
                    if(!Floods.ContainsKey(area) && Roll(area,501,100)<6) Flood(area,30);
            }
            if(Floods.Count==0) return;
            foreach(var f in Floods.Values.ToList())
            {
                var people=Areas[f.Area];
                int elapsed=Days-f.Start;
                if(Days>=f.End)
                {
                    if(f.Steward!=null)
                    {
                        var official=Residents[f.Steward];
                        official.Insight=Math.Min(12,official.Insight+(f.Forecast==f.Lost?1:3));
                    }
                    Floods.Remove(f.Area); continue;
                }
                if(f.Reporter==null)
                {
                    var farmer=people.FirstOrDefault(c=>c.Job=="farmer" && c.Age>=18 && c.Age<70 && Free(c));
                    if(farmer==null) continue;
                    f.Reporter=farmer.Id;
                    f.Observed=Estimate(farmer,f.Lost,Roll(farmer.Id,502,61)-30);
                    farmer.LastEstimate=f.Observed; farmer.Intention="Report flood damage";
                    f.Decision="Report travelling"; continue;
                }
                if(f.Elder==null)
                {
                    var elder=people.Where(c=>c.Age>=25 && Free(c) && c.Id!=f.Reporter)
                        .OrderByDescending(c=>c.Influence).ThenByDescending(c=>c.Age).FirstOrDefault();
                    if(elder==null) continue;
                    f.Elder=elder.Id; elder.LastEstimate=f.Observed;
                    elder.Intention="Request estate assistance"; f.Decision="Petition travelling"; continue;
                }
                if(f.Steward==null)
                {
                    var leader=Areas["C01"].Where(c=>c.Age>=25 && Free(c) && c.Id!=f.Elder && c.Id!=f.Reporter)
                        .OrderByDescending(c=>c.Influence).ThenByDescending(c=>c.Experience).FirstOrDefault();
                    if(leader!=null) Decide(f,leader);
                    continue;
                }
                if(f.Decision!="Recruit") continue;
                foreach(var id in f.Crew.ToList())
                {
                    var worker=Residents[id];
                    if(worker.DrainUntil>Days) continue;
                    f.Crew.Remove(id);
                    if(worker.Death!=0 || worker.Jail>Days) continue;
                    f.Repaired=Math.Min(f.Lost,f.Repaired+2);
                    worker.Experience++; worker.Intention="Finished flood work";
                }
                if(f.Repaired==f.Lost || elapsed>28 || f.Accepted>=f.Ordered) continue;
                int price=4+PriceIndex;
                foreach(var c in people)
                {
                    if(Treasury<price || f.Accepted>=f.Ordered) break;
                    if(!Free(c) || c.Age<18 || c.Age>=70 || Grower(c) || c.DrainUntil>=f.Start && c.DrainUntil>0 ||
                       c.Id==f.Elder || c.Id==f.Steward || c.Job=="guard" || c.Job=="warden" || c.RefusedWork>Days) continue;
                    int expected=Estimate(c,price,Roll(c.Id,505,81)-40);
                    int cost=(c.Job=="labourer"?2:5)+(c.Health<80?4:0)+(c.Kin.Count>2?2:0);
                    if(expected+(c.Debt>0?3:0)<=cost)
                    { c.RefusedWork=Days+14; c.Intention="Keep regular work"; continue; }
                    c.Intention="Drain fields in "+f.Area; c.DrainUntil=Days+7;
                    c.Coins+=price; Treasury-=price; f.Spent+=price; f.Accepted++; f.Crew.Add(c.Id);
                }
            }
        }
    }
}
