using System;
using System.Collections.Generic;

namespace Aldermere.Town
{
    public sealed class Granary
    {
        public int Population,Workers,Merchants;
        public long Stored, Growing;
    }

    public sealed partial class Region
    {
        public Dictionary<string,Granary> Markets=new Dictionary<string,Granary>();
        public int Workforce,PriceIndex=2,ForeignStock=320000,ForeignCoins;
        public long Imports,Carted,Reserve,Released,Opening;
        public int ForestTrips,Foraged,ReliefShifts;
        public long FreightPaid;
        void OpenMarkets()
        {
            foreach(var pair in Areas)
            {
                var m=new Granary{Stored=pair.Value.Count*55L};
                Markets.Add(pair.Key,m);
                Opening+=m.Stored;
                int flooded=Floods.TryGetValue(pair.Key,out var damage)?damage.Lost-damage.Repaired:0;
                foreach(var c in pair.Value)
                {
                    if(Grower(c)) c.Plot=1;
                    c.Noble=Roll(c.Home,749,100)<2;
                    if(c.Noble && c.Age>=18) c.Savings=100;
                    // A few established merchant households start with pre-existing savings.
                    if(c.Job=="merchant") c.Savings+=Roll(c.Id,405,150);
                }
            }
            Reserve=List.Count*12L; Opening+=Reserve; Surplus=Opening;
        }

        void Provision()
        {
            int season=(Days-1)%365;
            Workforce=0;
            long trade=0, demand=0;
            int routes=0, live=List.Count-Deaths;
            foreach(var pair in Areas)
            {
                var m=Markets[pair.Key]; m.Population=m.Workers=m.Merchants=0;
                int flooded=Floods.TryGetValue(pair.Key,out var damage)?damage.Lost-damage.Repaired:0;
                foreach(var c in pair.Value)
                {
                    if(c.Death!=0) continue;
                    m.Population++;
                    if(c.Age<18 || c.Age>=70 || !Free(c)) continue;
                    if(c.Job=="merchant" || c.Job=="carter" || c.Job=="trader") m.Merchants++;
                    if(!Grower(c)) continue;
                    m.Workers++; Workforce++;
                    // Three growing periods followed by winter. Herds supply food daily.
                    if(c.Job=="farmer") { c.Flooded=flooded>0; if(c.Flooded) { flooded--; continue; } }
                    // Where days are lived, food comes in as the work is done.
                    if(Everyday!=null) continue;
                    float full=Yield(c); int got=(int)full; if(Roll(c.Id,968,100)<(full-got)*100) got++;
                    if(c.Job=="herder") { m.Stored+=got; Harvest+=got; } else m.Growing+=got;
                }
                if(Everyday==null && Hands>0 && season<270) foreach(var c in pair.Value) if(c.Hand && Able(c)) m.Growing+=6;
                if(season==89 || season==179 || season==269)
                {
                    long crop=(long)(m.Growing*(90+Roll(pair.Key,410,21))/100*(.88f+.12f*Math.Min(1,Cover(pair.Key,"miller"))));
                    Harvest+=crop; m.Stored+=crop; m.Growing=0;
                }
                routes+=m.Merchants;
                demand+=Math.Max(0,m.Population*14L-m.Stored);
            }
            if(Haul?.Network==true) { AccountStocks(live); return; }
            // Send loaded carts first to districts below a fortnight of food.
            long capacity=routes*55L;
            // Municipal carts supplement regular routes when fewer than two days can move.
            if(capacity<live*2L && demand>0)
            {
                int slots=(int)((live*2L-capacity+34)/35);
                int offset=Days*83%List.Count;
                for(int i=0;i<List.Count && slots>0;i++)
                {
                    var driver=List[(i+offset)%List.Count];
                    if(driver.Age<18 || driver.Age>=70 || !Free(driver) || Grower(driver) ||
                        driver.Job=="merchant" || driver.Job=="carter" || driver.Job=="trader") continue;
                    capacity+=35; slots--; ReliefShifts++;
                    if(Treasury>0 && Roll(driver.Id,415,10)==0)
                    { Treasury--; driver.Coins++; FreightPaid++; }
                }
            }
            int keep=Surplus<live*35L?3:21;
            foreach(var m in Markets.Values)
            {
                if(Haul!=null && m==Markets[LandSession.Village]) continue;
                long load=Math.Min(capacity,Math.Max(0,m.Stored-m.Population*(long)keep));
                trade+=load; m.Stored-=load; capacity-=load;
            }
            Carted+=trade;
            if(trade<demand)
            {
                long relief=Math.Min(Reserve,Math.Min(capacity,demand-trade));
                trade+=relief; Reserve-=relief; Released+=relief; capacity-=relief;
            }
            if(trade<demand && Surplus<(List.Count-Deaths)*12L && Treasury>=3)
            {
                int lots=(int)Math.Min(Math.Min(ForeignStock/100,Treasury/3),Math.Min(capacity/100,(demand-trade)/100));
                Treasury-=lots*3; ForeignCoins+=lots*3;
                ForeignStock-=lots*100; Imports+=lots*100; trade+=lots*100;
            }
            foreach(var m in Markets.Values)
            {
                long shortfall=Math.Max(0,m.Population*14L-m.Stored);
                long sent=demand==0?0:Math.Min(shortfall,trade*shortfall/demand);
                demand-=shortfall; trade-=sent; m.Stored+=sent;
            }
            Reserve+=trade;
            AccountStocks(live);
        }

        void AccountStocks(int live)
        {
            long cap=live*190L;
            Surplus=Reserve+(Haul?.InTransit ?? 0)+(Haul?.Cargo ?? 0)+(Haul?.Pack ?? 0);
            foreach(var m in Markets.Values) Surplus+=m.Stored;
            if(Surplus>cap)
            {
                // Rotate emergency stores. Discard local excess before the protected twelve days.
                long waste=Math.Min(Haul?.Network==true?Math.Max(0,Reserve-live*12L):Reserve,Surplus-cap);
                Spoiled+=waste; Reserve-=waste; Surplus-=waste;
                // Surplus stranded behind limited cart capacity must also spoil.
                if(Surplus>cap)
                foreach(var m in Markets.Values)
                {
                    long excess=Math.Max(0,m.Stored-m.Population*(Haul?.Network==true?170L:190L));
                    long discarded=Math.Min(excess,Surplus-cap);
                    m.Stored-=discarded; Spoiled+=discarded; Surplus-=discarded;
                    if(Surplus==cap) break;
                }
            }
        }

        void Feed(Citizen c, Granary market)
        {
            if(Goes_without(c)) { c.Hunger=1; return; }
            var donor=market.Stored>0?null:c.Food>0?c:Homes[c.Home].Find(x=>x.Food>0);
            if(market.Stored>0 || donor!=null)
            {
                if(market.Stored>0){ market.Stored--; Surplus--; } else donor.Food--;
                Consumed++; c.Hunger=0; c.Health=Math.Min(100,c.Health+1);
            }
            else if(++c.Hunger>=4 && (c.Health-=5)<=0) Die(c,"hunger");
        }
    }
}
