using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    public sealed partial class Routine
    {
        // Timed reservations belong to the day, not to the camera or the rig pool.
        readonly Dictionary<(int,int),List<Stop>> occupied=new Dictionary<(int,int),List<Stop>>();
        int plannedDay=-1, cursor, shortcuts, fullStops;
        static int Cell(float p)=>(int)Math.Floor(p);
        bool Free(TownPlan.Spot p,float start,float end)
        {
            for(int x=Cell(p.E)-1;x<=Cell(p.E)+1;x++)
            for(int z=Cell(p.N)-1;z<=Cell(p.N)+1;z++)
            {
                if(!occupied.TryGetValue((x,z),out var list)) continue;
                foreach(var other in list)
                {
                    if(start>=other.To+.2f || end+.2f<=other.From) continue;
                    float dx=p.E-other.Spot.E,dz=p.N-other.Spot.N;
                    if(dx*dx+dz*dz<.78f*.78f) return false;
                }
            }
            return true;
        }
        // Rooms have space for everybody, except the inn whose chairs you can count.
        static bool Shared(Stop s)=>!s.Spot.Behind && (!s.Spot.Indoors || s.Spot.Site?.Id=="place:inn" || s.Spot.Site!=null && TownPlan.Rooms.ContainsKey(s.Spot.Site.Model));
        void Book(Stop s)
        {
            if(!Shared(s)) return;
            var key=(Cell(s.Spot.E),Cell(s.Spot.N));
            if(!occupied.TryGetValue(key,out var list)) occupied[key]=list=new List<Stop>();
            list.Add(s);
        }
        public int Shortcuts=>shortcuts;
        public int FullStops=>fullStops;

        // A bout starts and ends at the reserved spot. Position depends on
        // world time alone, so a child keeps playing outside the camera view.
        void PlayOutside(Citizen c,Stop stop,float minute,ref Sight sight)
        {
            float period=.83f+Hash(c.Id,315)%53*.01f;
            int bout=(int)((minute-stop.From)/period);
            float start=stop.From+bout*period;
            float t=(minute-start)/period;
            if(start+period>stop.To || t>=.78f) return;
            uint seed=Hash(c.Id,317+bout);
            double angle=(seed%360)*Math.PI/180;
            float dx=(float)Math.Sin(angle),dz=(float)Math.Cos(angle);
            float reach=.9f+(seed%125)*.01f;
            if(stop.Spot.Site?.Role=="green")
            {
                var g=stop.Spot.Site;
                float x=sight.E-g.E,z=sight.N-g.N;
                if(x*dx+z*dz<0 && x*x+z*z<12){dx=-dx;dz=-dz;}
            }
            for(float step=.32f;step<reach+.32f;step+=.32f)
            {
                float e=sight.E+dx*step,n=sight.N+dz*step;
                if(!streets.Clear(e,n,null) || !streets.Map.Line(sight.E+dx*(step-.32f),sight.N+dz*(step-.32f),e,n)){reach=step-.32f;break;}
            }
            if(reach<.3f) return;
            float phase=t/.78f;
            float d=reach*(float)Math.Sin(phase*Math.PI);
            sight.E+=d*dx; sight.N+=d*dz;
            sight.FaceE=phase<.5f?dx:-dx; sight.FaceN=phase<.5f?dz:-dz;
            sight.Moving=true;
        }

        /// Whoever works on a building, buys at a counter or knocks at a door looks at it, not back at the street.
        static void FaceWork(TownPlan.Spot spot,Act act,string doing)
        {
            var s=spot.Site; if(s==null || spot.Indoors || TownPlan.Ground(s.Role) || doing.IndexOf("doorstep",StringComparison.Ordinal)>=0 || doing.IndexOf("at the door",StringComparison.Ordinal)>=0) return;
            if(act!=Act.Hammer && act!=Act.Shop && act!=Act.Search && act!=Act.Serve && act!=Act.Carry) return;
            float e=spot.E-s.E,n=spot.N-s.N,x=e*s.FaceN-n*s.FaceE,z=e*s.FaceE+n*s.FaceN; if(z<s.Hz-.05f) return; // behind the counter or inside the yard
            float wide=Math.Max(0,s.Hx-.3f),at=Math.Max(-wide,Math.Min(wide,x)); var wall=s.At(at,s.Hz); float de=wall.E-spot.E,dn=wall.N-spot.N; if(de*de+dn*dn>.0004f) spot.Turn=(float)(Math.Atan2(de,dn)*180/Math.PI);
        }

        // ---------- rooms you can walk into ----------
        static readonly string[] seat={"sit","visit"},pew={"pray","sit","visit"},pupil={"learn","sit"},staff={"work"},guest={"visit"},apprentice={"work","visit"},patient={"sleep","sit","visit"},fighter={"train","sit"},sentry={"guard"},private_={};
        /// What somebody who comes here to do this is looking for, best first.
        static string[] Wanted(Act act,string doing)
        {
            bool Has(string s)=>doing.IndexOf(s,StringComparison.Ordinal)>=0;
            if(act==Act.Rest || Has("cells") || Has("dormitory")) return private_;
            if(act==Act.Pray) return pew; if(act==Act.Train) return fighter; if(act==Act.Guard) return sentry;
            if(Has("the healer")) return patient; if(doing=="at the temple") return pew; if(Has("temple school") || Has("boarding at") || Has("at lessons")) return pupil;
            if(act==Act.Sit || Has("reporting to") || Has("warming up")) return seat; if(Has("learning") || Has("practising")) return apprentice;
            return act==Act.Talk || act==Act.Water || act==Act.Shop || act==Act.Search || act==Act.Idle?guest:staff;
        }
        /// The free places in a real room, in the order this person would look at them. Whoever finds none goes through the curtain, or stays outside when that was the plan.
        IEnumerable<TownPlan.Spot> Rooms(TownPlan.Site s,Act act,string doing,uint seed,float start,float end,bool curtain)
        {
            var rooms=TownPlan.Rooms[s.Model];
            foreach(var use in Wanted(act,doing))
            {
                if(!rooms.TryGetValue(use,out var all)) continue; int from=(int)(seed%(uint)all.Length),step=all.Length%7==0?1:7;
                for(int k=0;k<all.Length;k++)
                {
                    var p=all[(from+k*step)%all.Length]; var spot=s.At(p.X,p.Z,true); if(!Free(spot,start-2,end+2)) continue;
                    spot.Turn=s.Turn+p.Turn; spot.Seat=use=="sit" || use=="learn"; spot.Bed=use=="sleep"; yield return spot;
                }
            }
            if(!curtain || !rooms.TryGetValue("door",out var doors)) yield break; var way=doors[seed%(uint)doors.Length]; var hidden=s.At(way.X,way.Z,true); hidden.Turn=s.Turn+way.Turn; hidden.Behind=true; yield return hidden;
        }
        /// Where somebody already is when the day begins, such as a pupil in class.
        TownPlan.Spot Settled(TownPlan.Site s,Act act,string doing,string id,float start,float end)
        {
            if(!TownPlan.Rooms.ContainsKey(s.Model)) return Inside(s,id); foreach(var spot in Rooms(s,act,doing,Hash(id,40),start,end,true)) return spot; return Inside(s,id);
        }
        Stop Enter(Stop last,TownPlan.Spot destination,float minutes,Act act,string doing,bool load,float speed,uint seed)
        {
            var site=destination.Site; float rough=last.To+1.04f*TownPlan.Length(Plan.Route(last.Spot,site.At(0,site.Hz-1,true)))/speed;
            foreach(var spot in Rooms(site,act,doing,seed,rough,rough+minutes,destination.Indoors))
            {
                var path=Plan.Route(last.Spot,spot); bool shortcut=!load && seed%5!=0 && streets.CutAcross(path,last.Spot,spot);
                var way=Footpaths.Lane(path,load?.35f:((int)(seed%199)-99)*.012f); streets.Wander(way,seed,load); if(!streets.Clean(way,last.Spot,spot)) continue;
                float length=TownPlan.Length(way),arrive=last.To+length/speed; if(!spot.Behind && !Free(spot,arrive,arrive+minutes)) continue;
                if(shortcut) System.Threading.Interlocked.Increment(ref shortcuts); if(act==Act.Sit && !spot.Seat && !spot.Behind) act=spot.Bed?Act.Rest:Act.Idle;
                return new Stop{Spot=spot,Speed=speed,From=arrive,To=arrive+minutes,Act=act,Doing=doing,Way=way,Length=length,Load=load};
            }
            return null;
        }

        const float SeatAt=.48f;
        readonly System.Collections.Concurrent.ConcurrentDictionary<TownPlan.Site,TownPlan.Site[]> benches=new System.Collections.Concurrent.ConcurrentDictionary<TownPlan.Site,TownPlan.Site[]>();
        static TownPlan.Spot SeatOn(TownPlan.Site bench,int side) { var s=bench.At(side*SeatAt,.02f); s.Turn=bench.Turn; s.Seat=true; return s; }
        List<TownPlan.Spot> Benches(TownPlan.Site first,uint seed)
        {
            var near=benches.GetOrAdd(first,f=>roles["bench"].OrderBy(b=>TownPlan.Gap(b.E,b.N,f.E,f.N)).ThenBy(b=>b.Id,StringComparer.Ordinal).Take(4).ToArray()); var list=new List<TownPlan.Spot>(); int side=(seed&1)==0?-1:1;
            foreach(var b in near) { list.Add(SeatOn(b,side)); list.Add(SeatOn(b,-side)); } return list;
        }
        // Where people stand and talk on a green: a few spots with room for four in a ring, looking at each other.
        readonly System.Collections.Concurrent.ConcurrentDictionary<TownPlan.Site,TownPlan.Spot[][]> rings=new System.Collections.Concurrent.ConcurrentDictionary<TownPlan.Site,TownPlan.Spot[][]>();
        TownPlan.Spot[][] Rings(TownPlan.Site s)
        {
            var found=new List<TownPlan.Spot[]>(); var middles=new List<(float E,float N)>(); float reach=Math.Max(s.Hx,s.Hz)+5;
            for(int i=0;i<90 && found.Count<6;i++)
            {
                double a=i*2.39996+Hash(s.Id,77)%628/100.0; float r=2+(reach-2)*(float)Math.Sqrt((i+.5)/90); var m=s.At((float)Math.Sin(a)*r,(float)Math.Cos(a)*r); if(middles.Any(x=>TownPlan.Gap(x.E,x.N,m.E,m.N)<4.6f)) continue;
                if(roles.TryGetValue("bench",out var seats) && seats.Any(b=>TownPlan.Gap(b.E,b.N,m.E,m.N)<2.6f)) continue; var ring=new TownPlan.Spot[4]; bool room=streets.Clear(m.E,m.N,null);
                for(int k=0;k<4 && room;k++)
                {
                    double t=a+new[]{0,Math.PI,Math.PI/2,-Math.PI/2}[k]; float e=m.E+.62f*(float)Math.Sin(t),n=m.N+.62f*(float)Math.Cos(t); room=streets.Clear(e,n,null) && !Plan.NearWater(e,n,1);
                    ring[k]=new TownPlan.Spot{Site=s,E=e,N=n,Turn=(float)(t*180/Math.PI+180)};
                }
                if(room) { found.Add(ring); middles.Add((m.E,m.N)); }
            }
            return found.ToArray();
        }
        List<TownPlan.Spot> Company(TownPlan.Site green,uint seed,Stop last,float speed,float minutes)
        {
            var all=rings.GetOrAdd(green,Rings); if(all.Length==0) return null; var list=new List<TownPlan.Spot>();
            // Groups with somebody in them first, then an empty spot. Every group has room for four.
            float from=last.To+1.1f*TownPlan.Length(Plan.Route(last.Spot,all[0][0]))/speed,to=from+minutes; var order=Enumerable.Range(0,all.Length).Select(i=>(int)((i+seed)%(uint)all.Length)).Select(i=>(Ring:all[i],There:all[i].Count(p=>!Free(p,from,to)))).Where(x=>x.There<4).OrderByDescending(x=>x.There>0 && x.There<4).ToList();
            foreach(var x in order) foreach(var p in x.Ring) if(Free(p,from,to)) list.Add(new TownPlan.Spot{Site=p.Site,E=p.E,N=p.N,Turn=p.Turn}); return list;
        }

        Stop Visit(Stop last,TownPlan.Spot destination,float minutes,Act act,string doing,
            bool load,float speed,uint seed,TownPlan.Spot home)
        {
            var site=destination.Site;
            if(Swift)
            {
                float far=1.28f*TownPlan.Gap(last.Spot.E,last.Spot.N,destination.E,destination.N),there=last.To+far/speed;
                return new Stop{Spot=destination,Speed=speed,From=there,To=there+minutes,Act=act,Doing=doing,Length=far,Load=load};
            }
            // Open yards aren't extra rooms. Unstaffed benches and shop counters
            // cannot accept an unlimited number of apprentices or customers.
            if(destination.Indoors && site!=null &&
               TownPlan.OpenSided(site.Model))
                destination=site.At((seed%2==0?-1:1)*(1.25f+seed%300*.01f),site.Hz+1.25f);
            // Staff and customers of a building with real rooms go inside. Only sweeping, waiting and carrying happen in front of it.
            if(site!=null && TownPlan.Rooms.ContainsKey(site.Model) && (destination.Indoors || act!=Act.Sweep && act!=Act.Play && doing.IndexOf("doorstep",StringComparison.Ordinal)<0))
            {
                var stop=Enter(last,destination,minutes,act,doing,load,speed,seed); if(stop!=null) return stop;
                if(destination.Indoors) destination=site.At((seed%2==0?-1:1)*(1.25f+seed%300*.01f),site.Hz+1.6f);
            }
            // On a bench there are two places. When both are taken people look at the next benches, and at the green for a group that has room.
            List<TownPlan.Spot> places=destination.Seat && site?.Role=="bench"?Benches(site,seed):act==Act.Talk && site?.Role=="green" && !destination.Indoors?Company(site,seed,last,speed,minutes):null;
            int most=places==null?26:places.Count-1;
            for(int attempt=0; ;attempt++)
            {
                var spot=places!=null && attempt<=most?places[attempt]:destination;
                if(attempt>0 || places!=null && most<0)
                {
                    if(attempt>most)
                    {
                        System.Threading.Interlocked.Increment(ref fullStops);
                        spot=home;
                        if(act==Act.Sit) doing=doing=="eating at midday"?"eating at midday":"resting at home";
                        else if(act==Act.Carry) doing="sorting supplies at home while the yard clears";
                        else if(act==Act.Shop || act==Act.Search) doing="checking the pantry after finding a crowd";
                        else doing="waiting at home for a quieter time";
                        act=Act.Rest; load=false;
                    }
                    else if(destination.Indoors && site?.Id=="place:inn")
                    {
                        int chair=(int)((seed+attempt)%12);
                        spot=site.At((chair%4-1.5f)*1.55f,(chair/4-1)*1.45f,true);
                    }
                    else if(places==null)
                    {
                        double angle=seed%360*Math.PI/180+attempt*2.39996;
                        float reach=.94f*(float)Math.Sqrt(attempt);
                        spot=new TownPlan.Spot{Site=site,E=destination.E+reach*(float)Math.Sin(angle),
                            N=destination.N+reach*(float)Math.Cos(angle),Turn=(float)(angle*180/Math.PI+180)};
                        if(!streets.Clear(spot.E,spot.N,null)) continue;
                    }
                }
                streets.StoppingPlace(spot,seed);
                FaceWork(spot,act,doing);
                var path=Plan.Route(last.Spot,spot);
                bool shortcut=!load && seed%5!=0 && streets.CutAcross(path,last.Spot,spot);
                float width=load?.35f:((int)(seed%199)-99)*.012f;
                var way=Footpaths.Lane(path,width);
                streets.Wander(way,seed,load);
                if(!streets.Clean(way,last.Spot,spot) && attempt<=most) continue;
                float length=TownPlan.Length(way), arrive=last.To+length/speed;
                if((!spot.Indoors || spot.Site?.Id=="place:inn") && !Free(spot,arrive,arrive+minutes)) continue; // the twelve's own buildings
                if(shortcut) System.Threading.Interlocked.Increment(ref shortcuts);
                var stop=new Stop{Spot=spot,Speed=speed,From=arrive,To=arrive+minutes,Act=act,
                    Doing=doing,Way=way,Length=length,Load=load};
                return stop;
            }
        }
    }
}
