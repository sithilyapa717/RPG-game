using System;
using System.Linq;

namespace Aldermere.Town
{
    public sealed partial class Region
    {
        public int LocalPrice(string area)
        {
            if(Haul?.Network!=true) return PriceIndex;
            long days=Markets[area].Stored/Math.Max(1,Areas[area].Count);
            return days<3 ? PriceIndex+3 : days<14 ? PriceIndex+1 : PriceIndex;
        }
        bool AtReserve(Citizen c) => Haul?.Network!=true || c.Area==LandSession.City;
    }

    public sealed partial class LandSession
    {
        public int Appeals,ReliefRuns;
        public bool ReliefEnabled=true;
        void Relief()
        {
            var r=Town.EstateRegion;
            var warehouse=r.Markets[City];
            var incoming=Carts.Where(c=>!c.ToReserve).GroupBy(c=>c.To).ToDictionary(g=>g.Key,g=>g.Sum(c=>c.Load));
            var drivers=r.Areas[City].Where(c=>c.Job=="porter" && r.Available(c) && c.Hunger==0)
                .OrderByDescending(c=>c.Loyalty).GetEnumerator();
            foreach(var id in r.Areas.Keys.OrderBy(k=>r.Markets[k].Stored/Math.Max(1,r.Areas[k].Count)))
            {
                var m=r.Markets[id];
                int pop=r.Areas[id].Count(c=>c.Death==0);
                incoming.TryGetValue(id,out int coming);
                if(pop==0 || m.Stored+coming>=pop*7L) continue;
                Appeals++;
                long gap=pop*14L-m.Stored-coming;
                var council=r.Councils[id];
                council.Last="Requested "+gap+" rations. Local meal price "+r.LocalPrice(id)+".";
                if(!ReliefEnabled) continue;
                if(r.Reserve<gap && r.Treasury>=3)
                {
                    int lots=(int)Math.Min((gap-r.Reserve+99)/100,Math.Min(r.ForeignStock/100,r.Treasury/3));
                    r.Treasury-=lots*3; r.ForeignCoins+=lots*3; r.ForeignStock-=lots*100;
                    r.Reserve+=lots*100; r.Imports+=lots*100; r.Surplus+=lots*100;
                }
                if(id==City)
                {
                    long sent=Math.Min(gap,r.Reserve);
                    warehouse.Stored+=sent; r.Reserve-=sent; r.Released+=sent;
                    council.Last="City reserve released "+sent+" rations."; continue;
                }
                var legs=PathBetween(City,id);
                if(legs.Any(Blocked)) { council.Last="Relief delayed by a road closure."; continue; }
                int minutes=(int)Math.Ceiling(new RidePlan(legs.Sum(k=>Roads[k].Metres),4,7,12).Hours*60);
                long sentByRoad=0;
                while(gap>0 && r.Reserve>0 && drivers.MoveNext())
                {
                    var driver=drivers.Current;
                    if(r.Treasury>0) { r.Treasury--; driver.Coins++; r.FreightPaid++; }
                    else if(driver.Loyalty<50) continue;
                    int amount=(int)Math.Min(220,Math.Min(gap,r.Reserve));
                    var trip=new Convoy{From=City,To=id,Driver=driver.Id,Load=amount,Legs=legs,
                        Depart=Town.Now,Minutes=minutes,Due=Town.Now+minutes};
                    Travelling.Add(driver.Id,trip); Carts.Add(trip); ReliefRuns++; r.ReliefShifts++;
                    gap-=amount; r.Reserve-=amount; r.Released+=amount; sentByRoad+=amount;
                }
                council.Last=sentByRoad>0 ? "Relief on the road. "+sentByRoad+" rations." : "Relief unavailable. Seeking local supplies.";
                Post(id+" "+council.Last);
            }
            drivers.Dispose();
        }
    }
}
