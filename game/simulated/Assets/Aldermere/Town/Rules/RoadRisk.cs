using System;
using System.Linq;
using System.Collections.Generic;

namespace Aldermere.Town
{
    public sealed partial class LandSession
    {
        public Dictionary<string,int> Closures=new Dictionary<string,int>();
        public Dictionary<string,int> WatchUntil=new Dictionary<string,int>();
        public int Raids,Stolen,Delayed,Stopped;
        public List<string> Incidents=new List<string>();
        public bool Blocked(string edge) => Closures.TryGetValue(edge,out int end) && end>Town.Now;
        public void CloseRoad(string edge,int minutes)
        {
            if(!Roads.ContainsKey(edge) || minutes<1) throw new ArgumentException();
            int end=checked(Town.Now+minutes);
            if(Blocked(edge) && end<=Closures[edge]) return;
            Closures[edge]=end;
            Incident(edge,"Road closed until "+World.Stamp(end));
            foreach(var cart in Carts.Where(c=>c.Legs.Contains(edge) && c.Due<end))
            {
                cart.Due=end+Math.Max(1,cart.Minutes/4); Delayed++;
            }
        }
        void Incident(string id,string text)
        {
            if(Incidents.Count>=48) Incidents.RemoveAt(0);
            Incidents.Add(World.Stamp(Town.Now)+" "+id+" "+text);
            Town.EstateRegion.Councils[id].Last=text;
            Town.EstateRegion.Publish(id+" "+text);
        }
        bool RoadCheck(Convoy cart,Citizen driver)
        {
            var r=Town.EstateRegion;
            if(cart.Checked || cart.Returning || driver.Death!=0) return false;
            cart.Checked=true;
            foreach(var edge in cart.Legs)
            {
                var council=r.Councils[edge];
                int chance=Math.Max(1,council.Danger/4);
                if(r.Roll(driver.Id+edge,801,1000)>=chance) continue;
                var people=r.Areas[edge];
                var thief=people.FirstOrDefault(c=>r.Available(c) && (c.Bandit || c.Debt>c.Coins || c.Hunger>=2));
                if(thief==null) continue;
                bool extra=WatchUntil.TryGetValue(edge,out int until) && until>Town.Now && r.Residents[Watchmen[edge]].Death==0;
                var guard=people.FirstOrDefault(c=>r.Available(c) && (c.Job=="guard" || c.Job=="watch" || c.Job=="warden"));
                if((council.Patrol && guard!=null) || extra)
                {
                    Stopped++; thief.Jail=r.Days+2; r.Sentences++;
                    Incident(edge,(extra?r.Residents[Watchmen[edge]].Name:guard.Name)+" stopped "+thief.Name+" at the crossing.");
                    return false;
                }
                int amount=Math.Min(cart.Load,Math.Max(1,cart.Load/5));
                cart.Load-=amount; thief.Food+=amount; r.Surplus-=amount;
                Raids++; r.Robberies++; Stolen+=amount;
                cart.Due+=180; Delayed++;
                driver.Health=Math.Max(1,driver.Health-8);
                council.Danger=Math.Min(95,council.Danger+5);
                string reason=thief.Hunger>=2?"hunger":thief.Debt>thief.Coins?"debt":"banditry";
                Incident(edge,thief.Name+" stole "+amount+" from "+driver.Name+" ("+reason+"). Three hours lost.");
                AnswerRaid(edge,driver,thief);
                return true;
            }
            return false;
        }
    }
}
