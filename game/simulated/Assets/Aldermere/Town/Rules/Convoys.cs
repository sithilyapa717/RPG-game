using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    public sealed class Convoy
    {
        public string From,To,Driver,Merchant;
        public int Depart,Due,Minutes,Load;
        public bool Returning,Checked,ToReserve;
        public float Progress(int now,double second)
        {
            double part=Math.Max(0,Math.Min(1,(now+second/60-Depart)/Math.Max(1,Due-Depart)));
            return (float)(Returning?1-part:part);
        }
        public List<string> Legs;
    }

    public sealed partial class LandSession
    {
        public List<Convoy> Carts=new List<Convoy>();
        public Dictionary<string,Convoy> Travelling=new Dictionary<string,Convoy>();
        public long InTransit => Carts.Sum(c=>(long)c.Load);
        public int Contracts, Competing, TurnedAway, WatchPay;
        public bool Network => Roads.Count>0;
        public List<string> Bulletin=new List<string>();
        void Post(string message)
        {
            if(Bulletin.Count>=64) Bulletin.RemoveAt(0);
            Bulletin.Add(World.Stamp(Town.Now)+" "+message);
        }
        int NextStop()
        {
            int next=NextEvent;
            foreach(var cart in Carts) next=Math.Min(next,cart.Due);
            return next;
        }
        void Arrivals()
        {
            var r=Town.EstateRegion;
            for(int i=Carts.Count-1;i>=0;i--)
            {
                var cart=Carts[i];
                if(cart.Due!=Town.Now) continue;
                var driver=r.Residents[cart.Driver];
                if(RoadCheck(cart,driver)) continue;
                if(cart.Returning || driver.Death!=0)
                {
                    if(cart.Load>0) { r.Markets[cart.From].Stored+=cart.Load; Post("Cart recovered at "+cart.From); }
                    Travelling.Remove(cart.Driver); Carts.RemoveAt(i); continue;
                }
                if(cart.ToReserve) r.Reserve+=cart.Load;
                else r.Markets[cart.To].Stored+=cart.Load;
                Delivered+=cart.Load; r.Carted+=cart.Load; Trips++;
                Post(driver.Name+" delivered "+cart.Load+" from "+cart.From+" to "+(cart.ToReserve?"the reserve":cart.To));
                ReturnTrade(cart,driver);
                cart.Load=0; cart.Returning=true; cart.Depart=Town.Now+720; cart.Due=cart.Depart+cart.Minutes;
            }
        }

        // The charter collects an in-kind levy only after farms have a season in hand.
        internal void Restock()
        {
            var r=Town.EstateRegion;
            long missing=12L*(r.List.Count-r.Deaths)-r.Reserve-Carts.Where(c=>c.ToReserve).Sum(c=>(long)c.Load);
            if(missing<=0) return;
            int slots=r.Reserve<3L*(r.List.Count-r.Deaths)?64:24;
            foreach(var pair in r.Markets.OrderByDescending(p=>p.Value.Stored-120L*p.Value.Population))
            {
                var m=pair.Value; string src=pair.Key;
                if(m.Population==0 || m.Workers==0 || src==City || m.Stored<=120L*m.Population) continue;
                var legs=PathBetween(src,City);
                if(legs.Any(Blocked)) continue;
                int minutes=(int)Math.Ceiling(new RidePlan(legs.Sum(k=>Roads[k].Metres),4,7,12).Hours*60);
                int danger=legs.Max(k=>r.Councils[k].Danger);
                var driver=r.Areas[src].Where(c=>r.Available(c) && c.Hunger==0)
                    .OrderBy(c=>c.Job=="farmer" || c.Job=="herder").ThenByDescending(c=>c.Loyalty).FirstOrDefault(c=>TakeShift(c,minutes,danger,0));
                if(driver==null) continue;
                int amount=(int)Math.Min(220,Math.Min(missing,m.Stored-120L*m.Population));
                if(amount<55 && amount<missing) continue;
                var trip=new Convoy{Driver=driver.Id,From=src,To=City,ToReserve=true,Legs=legs,Load=amount,Depart=Town.Now,Due=Town.Now+minutes,Minutes=minutes};
                m.Stored-=amount; missing-=amount;
                Carts.Add(trip); Travelling.Add(driver.Id,trip);
                if(--slots==0 || missing==0) break;
            }
        }

        // Return trips create demand for repairs, lodging and replacement clothing.
        void ReturnTrade(Convoy wagon,Citizen driver)
        {
            var r=Town.EstateRegion;
            if(wagon.Merchant==null) return;
            var shops=r.Areas[wagon.To];
            if(shops.Count==0) return;
            int start=r.Roll(driver.Id,914,shops.Count);
            var merchant=r.Residents[wagon.Merchant];
            var payer=driver.Coins>16 ? driver : merchant;
            if(payer.Death!=0 || payer.Coins<10) return;
            for(int i=0;i<shops.Count;i++)
            {
                var local=shops[(start+i)%shops.Count];
                if(!r.Available(local) || local.Coins>=15 || local==payer) continue;
                string job=local.Job;
                if(job!="smith" && job!="weaver" && job!="farrier" && job!="innkeeper" && job!="porter" && job!="cook") continue;
                int price=Math.Min(6,payer.Coins-6);
                payer.Coins-=price; local.Coins+=price;
                r.RememberShock(local,"Earned "+price+" copper serving "+driver.Name+"'s cart");
                return;
            }
        }

        void EmergencyGrain(string dest,long unmet,Dictionary<string,long> sources)
        {
            var r=Town.EstateRegion;
            if(!ReliefEnabled || unmet<=0 || r.Markets[dest].Stored>=r.Areas[dest].Count*7L) return;
            // Only requisition the immediate shortfall. Leave at least six weeks at source.
            long inFlight=Carts.Where(c=>c.To==dest && !c.ToReserve).Sum(c=>(long)c.Load);
            long gap=Math.Min(unmet,14L*r.Areas[dest].Count-r.Markets[dest].Stored-inFlight);
            if(gap<=0) return;
            foreach(var src in sources.Keys.Where(id=>id!=dest && sources[id]>0).OrderByDescending(id=>sources[id]).ToArray())
            {
                var legs=PathBetween(src,dest);
                if(legs.Any(Blocked)) continue;
                int minutes=(int)Math.Ceiling(new RidePlan(legs.Sum(k=>Roads[k].Metres),4,7,12).Hours*60);
                foreach(var worker in r.Areas[src].Where(c=>r.Available(c) && c.Hunger==0).OrderByDescending(c=>c.Loyalty).Take(6))
                {
                    if(!TakeShift(worker,minutes,legs.Max(k=>r.Councils[k].Danger),0)) continue;
                    int n=(int)Math.Min(220,Math.Min(gap,sources[src]));
                    var cart=new Convoy{From=src,To=dest,Driver=worker.Id,Load=n,Legs=legs,
                        Depart=Town.Now,Due=Town.Now+minutes,Minutes=minutes};
                    Carts.Add(cart); Travelling.Add(worker.Id,cart); ReliefRuns++;
                    sources[src]-=n; r.Markets[src].Stored-=n; gap-=n;
                    r.Councils[dest].Last="Emergency grain requested from "+src;
                    if(gap==0) return;
                    if(sources[src]==0) break;
                }
            }
        }

        void Exchange()
        {
            Tomorrow();
            Neighbours();
            Relief();
            Restock();
            var r=Town.EstateRegion;
            var traders=r.List.Where(c=>(c.Job=="merchant" || c.Job=="trader") && r.Available(c)).ToList();
            // Road users fund watch stations. Pay whole shifts so wardens can actually bid.
            var wardens=r.List.Where(c=>c.Area.StartsWith("O",StringComparison.Ordinal) &&
                (c.Job=="watch" || c.Job=="warden") && r.Available(c)).GroupBy(c=>c.Area)
                .Select(g=>g.OrderByDescending(c=>c.Skill).First()).OrderBy(c=>c.Area,StringComparer.Ordinal).ToArray();
            var stock=r.Markets;
            var needs=new Dictionary<string,long>();
            var sources=new Dictionary<string,long>();
            foreach(var pair in r.Areas)
            {
                string id=pair.Key;
                int pop=pair.Value.Count(c=>c.Death==0);
                if(pop==0) continue;
                long available=stock[id].Stored;
                bool exports=pair.Value.Any(c=>c.Death==0 && (c.Job=="herder" || c.Job=="farmer") && c.Age>=18 && c.Age<70);
                if(exports && available>pop*42L && (!r.Floods.TryGetValue(id,out var flood) || flood.Repaired>=flood.Lost))
                    sources[id]=available-pop*42L;
                long target=pop*(exports?14L:60L);
                if(available<target) needs[id]=target-available;
            }
            foreach(var cart in Carts) if(!cart.ToReserve && needs.ContainsKey(cart.To)) needs[cart.To]-=cart.Load;
            int count=Contracts;
            var used=new HashSet<string>();
            foreach(string dest in needs.Keys.OrderBy(id=>stock[id].Stored/Math.Max(1,r.Areas[id].Count)).ThenBy(id=>id,StringComparer.Ordinal).ToArray())
            {
                // Consolidate requests and avoid spending an entire haulage fee on scraps.
                if(needs[dest]<=0 || (needs[dest]<220 && stock[dest].Stored>=14L*r.Areas[dest].Count)) continue;
                var customers=r.Areas[dest].Where(c=>r.Available(c) && c.Coins>=5).OrderByDescending(c=>c.Coins).ToArray();
                int index=0;
                var offers=sources.Where(p=>p.Value>=1 && p.Key!=dest)
                    .Select(p=>new {Id=p.Key,Legs=PathBetween(p.Key,dest)})
                    .Where(p=>!p.Legs.Any(Blocked))
                    .Select(p=>new {p.Id,p.Legs,Length=p.Legs.Sum(k=>Roads[k].Metres)})
                    .OrderBy(p=>p.Length).ThenBy(p=>p.Id,StringComparer.Ordinal);
                foreach(var offer in offers)
                {
                    string src=offer.Id;
                    if(sources[src]<Math.Min(110,needs[dest]) && stock[dest].Stored>7L*r.Areas[dest].Count) continue;
                    int minutes=(int)Math.Ceiling(new RidePlan(offer.Length,4,7,12).Hours*60);
                    var workers=r.Areas[src];
                    var seller=workers.FirstOrDefault(c=>r.Available(c) && (c.Job=="miller" || c.Job=="farmer" || c.Job=="herder"));
                    if(seller==null) continue;
                    int wage=1+minutes/1440;
                    foreach(var driver in workers.Where(c=>c!=seller && r.Available(c) && c.Hunger==0).OrderBy(c=>c.Coins).Take(8))
                    {
                        int load=(int)Math.Min(220,Math.Min(needs[dest],sources[src]));
                        if(load<=0) break;
                        int price=(load+109)/110;
                        while(index<customers.Length && (customers[index].Coins<price+wage+1 || !r.Available(customers[index]))) index++;
                        if(index==customers.Length) break;
                        var buyer=customers[index++];
                        var quote=Quote(traders,dest+index,minutes,buyer.Coins-price-wage,used,buyer);
                        if(quote.Merchant==null) break;
                        if(!TakeShift(driver,minutes,offer.Legs.Max(k=>r.Councils[k].Danger),wage)) { index--; continue; }
                        var trader=quote.Merchant; used.Add(trader.Id);
                        buyer.Coins-=price+wage+quote.Fee; seller.Coins+=price; driver.Coins+=wage; trader.Coins+=quote.Fee;
                        if(wardens.Length>0 && quote.Fee>1)
                        {
                            trader.Coins--;
                            wardens[(WatchPay/8)%wardens.Length].Coins++; WatchPay++;
                        }
                        r.FreightPaid+=wage; stock[src].Stored-=load; sources[src]-=load; needs[dest]-=load;
                        var trip=new Convoy{From=src,To=dest,Driver=driver.Id,Merchant=trader.Id,Load=load,Legs=offer.Legs,
                            Depart=Town.Now,Minutes=minutes,Due=Town.Now+minutes};
                        Travelling.Add(driver.Id,trip); Carts.Add(trip); Contracts++;
                        if(quote.Offers>=2) Competing++;
                        Post(trader.Name+" hired "+driver.Name+" for "+src+" to "+dest+" ("+load+" rations, "+quote.Offers+" bids)");
                    }
                    if(index>=customers.Length || needs[dest]<=0) break;
                }
                if(needs[dest]>0) { TurnedAway++; EmergencyGrain(dest,needs[dest],sources); }
            }
            Dispatch=(Contracts-count)+" grain contracts today. "+InTransit+" rations on the road.";
        }
    }
}
