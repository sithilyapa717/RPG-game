using System;
using System.Linq;

namespace Aldermere.Town
{
    public sealed partial class World
    {
        // Copper crosses from the regional ledger into the audited Old Ford ledger.
        internal void PayCarrier(Citizen buyer)
        {
            if(buyer.Coins<1 || EstateRegion.Residents[buyer.Id]!=buyer) throw new InvalidOperationException();
            buyer.Coins--;
            Put("traveller",Copper,1);
            expected[Copper]=Expected(Copper)+1;
        }
    }

    public sealed partial class Region
    {
        // LandSession owns this route. Ordinary town saves keep the pooled trade model.
        [Rebuilt] internal LandSession Haul;
        internal bool Available(Citizen c) => c.Age>=18 && c.Age<70 && Free(c);
        internal void Publish(string news) => Tell(news);
    }

    public sealed partial class LandSession
    {
        public const string Village="V03", City="C01";
        public int TripMinutes, NextEvent, Cargo, Delivered, Trips, Held;
        public string Driver, Dispatch="Awaiting the morning market.";
        public bool Returning;
        public int ClosedUntil;
        public int Pack, HandDelivered;
        /// <summary>Pays somebody for their time.</summary>
        /// One copper for the wall and the roads, paid at the city gate.
        public bool PayToll() { if(Purse<1) return false; Town.PayOut(1); Town.EstateRegion.Treasury++; Town.EstateRegion.Tolls++; return true; }
        public void PayFor(string id,int n) { Town.PayOut(n); if(Town.EstateRegion.Residents.TryGetValue(id,out var c)) c.Coins+=n; else Town.PayIn(id,n); }
        public int Purse => Town.Count("traveller",World.Copper);

        // A trader buys the grain from a miller. A city buyer pays carriage on receipt.
        public string Carry(string place)
        {
            var r=Town.EstateRegion;
            var city=r.Markets[City];
            if(place==City && Pack>0)
            {
                var buyer=Trader(1);
                if(buyer==null) return "No funded buyer. Keep the grain for now.";
                Town.PayCarrier(buyer);
                city.Stored+=Pack; r.Carted+=Pack; r.FreightPaid++;
                HandDelivered+=Pack; Pack=0;
                Report(buyer.Name+" paid you one copper for delivering 12 rations.");
                return Dispatch;
            }
            if(Pack>0) return "Take your consignment to Aldermere.";
            if(place!=Village) return "Collect a consignment in Millbrook.";
            var village=r.Markets[Village];
            if(village.Stored<21L*r.Areas[Village].Count(c=>c.Death==0)+12 ||
                city.Stored>=60L*r.Areas[City].Count(c=>c.Death==0))
                return "No surplus or no demand.";
            var merchant=Trader(2); var seller=Miller();
            if(merchant==null || seller==null) return "No buyer or miller is available.";
            merchant.Coins--; seller.Coins++;
            village.Stored-=12; Pack=12;
            Report(seller.Name+" handed you 12 rations for Aldermere.");
            return Dispatch;
        }
        Citizen Trader(int minimum)
        {
            var r=Town.EstateRegion;
            return r.Areas[City].Where(c=>c.Job=="trader" && r.Available(c) && c.Coins>=minimum).OrderByDescending(c=>c.Coins).FirstOrDefault();
        }
        Citizen Miller()
        {
            var r=Town.EstateRegion;
            return r.Areas[Village].Where(c=>c.Job=="miller" && r.Available(c)).OrderBy(c=>c.Coins).FirstOrDefault();
        }
        public void Connect(float metres)
        {
            if(TripMinutes!=0) throw new InvalidOperationException("Already connected");
            if(!(metres>0)) throw new ArgumentOutOfRangeException(nameof(metres));
            var r=Town.EstateRegion;
            if(!r.Markets.ContainsKey(Village) || !r.Markets.ContainsKey(City)) throw new InvalidOperationException("Missing markets");
            r.Haul=this;
            TripMinutes=(int)Math.Ceiling(new RidePlan(metres,4,7,12).Hours*60);
            NextEvent=Town.Now+(600-Town.Clock+1440)%1440;
            if(NextEvent==Town.Now) MarketEvent();
        }
        void Report(string message)
        {
            Dispatch=message;
            Town.Note(message);
            Town.EstateRegion.Publish(message);
        }
        void Tomorrow()
        {
            NextEvent=Town.Now+(600-Town.Clock+1440)%1440;
            if(NextEvent==Town.Now) NextEvent+=1440;
        }
        public bool DrainField(string place)
        {
            var region=Town.EstateRegion;
            if(place==null || !region.Floods.TryGetValue(place,out var plan) || plan.Lost<=plan.Repaired) return false;
            AdvanceSeconds(4*3600);
            if(region.Floods.TryGetValue(place,out var current) && current==plan && plan.Repaired<plan.Lost)
            {
                plan.Repaired++;
                Report("Traveller drained one flooded field in "+place+". "+(plan.Lost-plan.Repaired)+" still under water.");
            }
            return true;
        }

        void MarketEvent()
        {
            var r=Town.EstateRegion;
            var village=r.Markets[Village]; var city=r.Markets[City];
            if(Driver!=null && r.Residents[Driver].Death!=0)
            {
                village.Stored+=Cargo;
                Report("Millbrook recovered the cart after losing "+r.Residents[Driver].Name+".");
                Cargo=0; Driver=null; Returning=false; Tomorrow(); return;
            }
            if(Returning)
            {
                Returning=false; Driver=null; Tomorrow(); return;
            }
            if(Cargo>0)
            {
                city.Stored+=Cargo; Delivered+=Cargo; r.Carted+=Cargo; Trips++;
                Report(r.Residents[Driver].Name+" delivered "+Cargo+" rations to Aldermere.");
                Cargo=0; Returning=true;
                // The team rests overnight before its empty return.
                NextEvent=Town.Now+720+TripMinutes;
                return;
            }
            Tomorrow();
            if(Town.Now<ClosedUntil || (r.Floods.TryGetValue(Village,out var flood) && flood.Lost>flood.Repaired))
            {
                Held++; Report("Millbrook held its grain while the route or fields recover."); return;
            }
            var homes=r.Areas[Village]; var buyers=r.Areas[City];
            int local=homes.Count(c=>c.Death==0), demand=buyers.Count(c=>c.Death==0);
            long load=Math.Min(55,Math.Min(village.Stored-local*21L,demand*60L-city.Stored));
            if(load<20) { Held++; Report("No grain sale. Millbrook keeps three weeks of food, Aldermere buys up to sixty days."); return; }
            var buyer=Trader(5);
            var miller=Miller();
            var driver=homes.Where(c=>c.Job=="farmer" && r.Available(c) && c.Hunger==0).OrderBy(c=>c.Coins).FirstOrDefault();
            if(driver==null || buyer==null || miller==null) { Held++; Report("Millbrook needs a fit farmer, miller and funded trader."); return; }
            buyer.Coins-=5; miller.Coins+=3; driver.Coins+=2; r.FreightPaid+=2;
            Driver=driver.Id; Cargo=(int)load; village.Stored-=Cargo; NextEvent=Town.Now+TripMinutes;
            Report(buyer.Name+" paid "+miller.Name+" and "+driver.Name+" for "+Cargo+" rations from Millbrook.");
        }
    }
}
