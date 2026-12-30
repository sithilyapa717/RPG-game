using System;
using System.Linq;
using System.Collections.Generic;

namespace Aldermere.Town
{
    public sealed class Tender
    {
        public Citizen Merchant;
        public int Fee, Offers;
    }

    public sealed partial class LandSession
    {
        // A guild desk samples the day's book in rotating order. No instant transfers at quote time.
        public Tender Quote(List<Citizen> book,string market,int minutes,int limit,HashSet<string> used=null,Citizen buyer=null)
        {
            var r=Town.EstateRegion;
            var best=new Tender();
            if(book.Count==0) return best;
            int start=r.Roll(market,729,book.Count);
            for(int i=0;i<book.Count && best.Offers<5;i++)
            {
                var c=book[(start+i)%book.Count];
                if(c==buyer || used?.Contains(c.Id)==true || (c.Job!="trader" && c.Job!="merchant") || !r.Available(c) || c.Coins<1) continue;
                int fee=Math.Max(1,2+minutes/1440+r.Roll(c.Id,730,3)-(c.Intelligence+c.Experience>70?1:0)-(c.Debt>c.Coins?1:0));
                if(fee>limit) continue;
                best.Offers++;
                if(best.Merchant==null || fee<best.Fee || (fee==best.Fee && c.Experience>best.Merchant.Experience))
                { best.Merchant=c; best.Fee=fee; }
            }
            return best;
        }

        // Each road is identified by the child settlement. Follow the unique path via the common ancestor.
        public List<string> PathBetween(string from,string to)
        {
            var up=new List<string>();
            for(string id=from;id!=City;id=Roads[id].To) up.Add(id);
            var down=new List<string>(); string at=to;
            while(at!=City && !up.Contains(at)) { down.Add(at); at=Roads[at].To; }
            if(at!=City) up.RemoveRange(up.IndexOf(at),up.Count-up.IndexOf(at));
            down.Reverse(); up.AddRange(down);
            return up;
        }
    }
}
