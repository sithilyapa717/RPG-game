using System;
using System.Collections.Generic;

namespace Aldermere.Town
{
    /// The firewood of one household: billets stacked and dry, whole logs still lying there, and billets that are split and not yet stacked.
    public sealed class Woodpile { public int Stack,Logs,Loose; }
    /// When a doorstep was last swept, and how dirty it was when the sweeping began.
    public sealed class Step { public int From,Till; public float Before; }
    /// Who carries wood for whom today, and what they have on their shoulder.
    public sealed partial class Citizen { public string WoodFor; public int Shoulder; } // 0 nothing, 1 a log, 2 a bundle of split wood

    // Every household burns real wood. Somebody fetches a log from the wood store, splits it on the block in front of the house and stacks it against the wall.
    // Nothing of this costs coins: firewood is a common right on the estate.
    public sealed partial class Region
    {
        public const int Billets=16;                    // what one log gives
        public Dictionary<string,Woodpile> Wood=new Dictionary<string,Woodpile>();      // by household
        public Dictionary<string,Step> Steps=new Dictionary<string,Step>();             // by settlement and building
        public int Burned,Chopped,Cold,Carried,Brushed;                                 // billets burned, logs split, evenings without a fire, loads brought to somebody who cannot, steps swept

        /// The one place where trees will come in. It asks the woodland around a settlement for logs and answers how many really arrived at the wood store. Until trees stand there, the store's own people see to it.
        int Felled(string area,int wanted)=>wanted;

        public static bool Winter(int day)=>day%365>270;
        /// Billets a household needs for one day: cooking, and warmth in the cold months.
        public static int Fuel(int people,int day)=>people==0?0:2+people/4+(Winter(day)?3:0);
        public Woodpile WoodOf(string home) { if(!Wood.TryGetValue(home,out var w)) { uint h=Key(home); Wood[home]=w=new Woodpile{Stack=5+(int)(h%20)}; } return w; }
        static uint Key(string s) { uint h=2166136261; foreach(char x in s) h=unchecked((h^x)*16777619u); h^=h>>13; h=unchecked(h*1274126177u); return h^h>>16; }

        void DawnHearths()
        {
            foreach(var c in List) { c.WoodFor=null; c.Shoulder=0; }
            var helpers=new Dictionary<string,int>(); var seen=new HashSet<string>();
            foreach(var home in Homes)
            {
                int people=0; string area=null; foreach(var c in home.Value) if(c.Death==0) { people++; area=c.Area; } if(people==0) { Wood.Remove(home.Key); continue; }
                var house=HouseOf(home.Key); if(house==null) continue; // the twelve keep their own fires, in rules of their own
                // The evening's fire took its share. Whoever has nothing left sits in the cold.
                var pile=WoodOf(home.Key); int need=Fuel(people,Days),burn=Math.Min(need,pile.Stack); pile.Stack-=burn; Burned+=burn; if(burn<need) Cold++;
                // Is there wood for two more days? If not, somebody of the house sees to it before work.
                bool wood=pile.Stack<need*2 || pile.Logs+pile.Loose>0,dirty=false; string step=Plot(house.Area,house.Site); dirty=Dust(step)>=.72f && seen.Add(step); if(!wood && !dirty) continue;
                Citizen best=null,second=null; int most=-999; foreach(var c in home.Value)
                {
                    if(c.Death!=0 || c.Age<12 || c.WoodFor!=null || c.School!=null || c.Health<50 || !Able(c) || c.DawnJail>Days) continue;
                    int free=(c.Job=="domestic"?50:c.Job=="retired"?40:c.Age<18?45:c.DawnCare?35:c.WorkSite!=null || c.Job=="guard"?0:25)+(c.Age>=70?-25:0)+(c.Age<16?-500:0)+Roll(c.Id,731,25)-(c.DawnChore!=Chore.None?45:0);
                    if(free>most) { second=best; most=free; best=c; } else second??=c;
                }
                if(dirty) { var who=second??best; if(who!=null) who.DawnChore|=Chore.Step; }
                if(!wood) continue; bool split=pile.Logs==0 && pile.Loose==0;
                if(best!=null && best.Age>=16) { best.DawnChore|=pile.Logs>0?Chore.Chop|Chore.Stack:split?Chore.Fetch|Chore.Chop|Chore.Stack:Chore.Stack; continue; }
                // Nobody here can lift an axe today. A neighbour brings a bundle that is split already.
                if(pile.Stack>=need) continue; var all=Areas[area]; helpers.TryGetValue(area,out int from); for(int i=from;i<all.Count;i++)
                {
                    var c=all[i]; if(c.Death!=0 || c.Age<18 || c.Age>=65 || c.Health<50 || c.Home==home.Key || c.DawnCare || c.Job=="guard" || c.School!=null || c.DawnChore!=Chore.None || !Able(c) || c.DawnJail>Days) continue;
                    c.DawnChore|=Chore.Bundle|Chore.Stack; c.WoodFor=home.Key; helpers[area]=i+1; break;
                }
            }
            foreach(var yard in Yards)
            {
                var y=yard.Value; int families=0; foreach(var c in Areas[yard.Key]) if(c.Death==0) families++; int cap=8+families/5; if(y.Logs<cap) y.Logs+=Felled(yard.Key,cap-y.Logs);
                int ready=Billets*(2+families/60); while(y.Split<ready && y.Logs>0 && y.Split<Billets) { y.Logs--; y.Split+=Billets; } // one bundle is always ready, the rest is what the woodworkers split
            }
        }

        // ---------- what is done by hand ----------
        internal void FetchWood(Citizen c,bool bundle)
        {
            if(c.Shoulder!=0 || !Yards.TryGetValue(c.Area,out var y)) return; if(bundle && y.Split>=Billets) { y.Split-=Billets; c.Shoulder=2; } else if(y.Logs>0) { y.Logs--; c.Shoulder=bundle?2:1; }
        }
        /// The log is laid on the ground beside the block as soon as it is home.
        internal void DropLog(Citizen c) { if(c.Shoulder==1) { WoodOf(c.WoodFor??c.Home).Logs++; c.Shoulder=0; } }
        internal void ChopWood(Citizen c) { DropLog(c); var w=WoodOf(c.WoodFor??c.Home); if(w.Logs<1) return; w.Logs--; w.Loose+=Billets; Chopped++; }
        internal void StackWood(Citizen c)
        {
            var w=WoodOf(c.WoodFor??c.Home); if(c.Shoulder==2) { w.Loose+=Billets; Carried++; } else if(c.Shoulder==1) w.Logs++; c.Shoulder=0; w.Stack+=w.Loose; w.Loose=0;
        }
        /// A woodworker at the store turns logs into bundles for those who cannot split their own.
        internal void SplitWood(Citizen c,int minutes)
        {
            if(!Yards.TryGetValue(c.Area,out var y)) return; int ready=Billets*(2+Areas[c.Area].Count/60); for(int n=Math.Max(1,minutes/20);n>0 && y.Logs>0 && y.Split<ready;n--) { y.Logs--; y.Split+=Billets; }
        }
        /// Wood somebody gathered outside the wall.
        internal void BringSticks(Citizen c)=>WoodOf(c.Home).Stack+=6;

        // ---------- doorsteps ----------
        const float Soiled=2.6f*1440; // after this many minutes a step is as dirty as it gets
        int Instant=>Days*1440+Math.Min(1440,Lived);
        /// How dirty the ground before a door is, from 0 just swept to 1. It goes down while somebody sweeps and comes back with every foot and every wind.
        public float Dust(string key)
        {
            int now=Instant; if(!Steps.TryGetValue(key,out var s)) return .15f+Key(key)%80*.01f; if(now>=s.Till) return Math.Min(1,(now-s.Till)/Soiled); float t=(now-s.From)/(float)Math.Max(1,s.Till-s.From); return s.Before*(1-Math.Max(0,Math.Min(1,t)));
        }
        public float Dust(string area,string site)=>Dust(Plot(area,site));
        internal void Sweep(string area,string site,float from,float to)
        {
            string key=Plot(area,site); float before=Dust(key); int day=Days*1440; Steps[key]=new Step{Before=before,From=day+(int)from,Till=day+Math.Max((int)from+1,(int)to)}; Brushed++;
        }
    }

    /// Where things stand in front of a home. The door stays free, the wood lies dry against the wall at one end, and the washing hangs between the two or on the other side.
    public static class Frontage
    {
        static uint Key(string s) { uint h=2166136261; foreach(char x in s) h=unchecked((h^x)*16777619u); return h^h>>15; }
        /// The end of the front with more room, seen from the door.
        public static int Best(TownPlan.Site s)=>s.DoorX>.05f?-1:s.DoorX<-.05f?1:(Key(s.Id)&1)==0?1:-1;
        static int Side(TownPlan.Site s)=>s.WoodSide!=0?s.WoodSide:Best(s);
        /// Middle of the stack, which is a metre wide.
        public static float Wood(TownPlan.Site s)=>Side(s)*(s.Hx-.6f);
        public static float Block(TownPlan.Site s)=>Side(s)*(s.Hx-1.36f);
        /// Middle of a washing rack or a tub, 1.9 metres wide at most.
        public static float Rack(TownPlan.Site s)
        {
            float d=s.DoorX; int side=Side(s); if(Math.Abs(d)<.05f) return -side*Math.Max(1.83f,Math.Min(2.1f,s.Hx-.95f)); return d+Best(s)*1.83f;
        }
        /// Somebody at the front wall works beside the wood, not in it.
        public static float Clear(TownPlan.Site s,float x) { if(s.WoodSide==0) return x; float a=Side(s)*x,edge=s.Hx-1.9f; return a>edge?Side(s)*Math.Max(-s.Hx+.5f,2*edge-a):x; }
    }
}
