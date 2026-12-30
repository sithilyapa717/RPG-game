using System;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;

namespace Aldermere.Town
{
    // Test assembly only. Run every resident through regional rules, including the
    // 24 ordinarily represented by minute-level Old Ford households. No double stepping.
    public sealed partial class World
    {
        internal void RegionalTime(int now)
        {
            Now=now;
            if(now%Day==0) EstateRegion.Step();
        }
    }
    public sealed partial class LandSession
    {
        void RegionalDay()
        {
            int end=Town.Now+World.Day;
            while(Town.Now<end)
            {
                int next=Math.Min(end,NextStop());
                if(next<=Town.Now) throw new InvalidOperationException("Schedule stalled");
                Town.RegionalTime(next);
                Arrivals();
                if(next==NextEvent) Exchange();
            }
        }

        public static void Study(string folder,EstateRoad[] roads,int seed,int years)
        {
            var s=new LandSession(folder,seed);
            var r=s.Town.EstateRegion=new Region();
            r.Init(folder,seed);
            s.MapEstate(roads);
            if(r.List.Count!=16000) throw new Exception("Population mismatch");
            long money=r.Money();
            var timer=Stopwatch.StartNew();
            Console.WriteLine("seed,day,alive,births,deaths,hunger_deaths,peak_hungry,empty_days,reserve,public_food,deliveries,raids,care_refused,risk_refused,debt_jobs,kin_gifts,ms");
            int peak=0,empty=0;
            for(int day=1;day<=365*years;day++)
            {
                s.RegionalDay();
                int hungry=r.List.Count(c=>c.Death==0 && c.Hunger>0);
                peak=Math.Max(peak,hungry);
                if(r.Reserve==0) empty++;
                if(r.Money()!=money || r.Reserve<0 || r.Surplus!=r.Reserve+s.InTransit+r.Markets.Values.Sum(m=>m.Stored)
                    || r.Markets.Values.Any(m=>m.Stored<0) || s.Travelling.Count!=s.Carts.Count || r.Days!=day)
                    throw new Exception("Accounting or schedule failed on day "+day);
                if(hungry>100 && day%15==0)
                {
                    var worst=r.Areas.OrderByDescending(a=>a.Value.Count(c=>c.Death==0 && c.Hunger>0)).First();
                    Console.Error.WriteLine($"D{day} {worst.Key} {hungry} hungry, cash {worst.Value.Sum(c=>c.Coins)}, buyers {worst.Value.Count(c=>r.Available(c)&&c.Coins>=5)}, porters {r.Areas["C01"].Count(c=>c.Job=="porter" && r.Available(c))}, reserve {r.Reserve}, incoming {s.Carts.Where(c=>c.To==worst.Key && !c.ToReserve).Sum(c=>c.Load)}, treasury {r.Treasury}, stock {r.Surplus}, producers {r.Workforce}");
                }
                if(day%365==0 || day==90)
                {
                    int deaths=r.List.Count(c=>c.Cause=="hunger");
                    Console.WriteLine($"{seed},{day},{r.List.Count-r.Deaths},{r.Births},{r.Deaths},{deaths},{peak},{empty},{r.Reserve},{r.Surplus},{s.Trips},{s.Raids},{s.CareRefusals},{s.RiskRefusals},{s.DebtShifts},{s.FamilyGifts},{timer.ElapsedMilliseconds}");
                    if(day%365==0) peak=empty=0;
                }
            }
            Console.Error.WriteLine(string.Join(", ",r.List.Where(c=>c.Death>0).GroupBy(c=>c.Cause).Select(g=>g.Key+" "+g.Count())));
        }
    }
}
