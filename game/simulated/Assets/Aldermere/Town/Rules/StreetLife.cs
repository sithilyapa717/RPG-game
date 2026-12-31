using System;
using System.Collections.Generic;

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
        static bool Shared(Stop s)=>!s.Spot.Indoors || s.Spot.Site?.Id=="place:inn";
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
            for(int attempt=0; ;attempt++)
            {
                var spot=destination;
                if(attempt>0)
                {
                    bool seat=act==Act.Sit && site?.Role=="bench";
                    if(attempt>26 || seat && attempt>3)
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
                    else if(seat) spot=site.At(((int)((attempt+seed)%3)-1)*.82f,.05f);
                    else
                    {
                        double angle=seed%360*Math.PI/180+attempt*2.39996;
                        float reach=.94f*(float)Math.Sqrt(attempt);
                        spot=new TownPlan.Spot{Site=site,E=destination.E+reach*(float)Math.Sin(angle),
                            N=destination.N+reach*(float)Math.Cos(angle),Turn=(float)(angle*180/Math.PI+180)};
                        if(!streets.Clear(spot.E,spot.N,null)) continue;
                    }
                }
                streets.StoppingPlace(spot,seed);
                var path=Plan.Route(last.Spot,spot);
                bool shortcut=!load && seed%5!=0 && streets.CutAcross(path,last.Spot,spot);
                float width=load?.35f:((int)(seed%199)-99)*.012f;
                var way=Footpaths.Lane(path,width);
                streets.Wander(way,seed,load);
                if(!streets.Clean(way,last.Spot,spot) && attempt<=26) continue;
                float length=TownPlan.Length(way), arrive=last.To+length/speed;
                if((!spot.Indoors || spot.Site?.Id=="place:inn") && !Free(spot,arrive,arrive+minutes)) continue;
                if(shortcut) System.Threading.Interlocked.Increment(ref shortcuts);
                var stop=new Stop{Spot=spot,Speed=speed,From=arrive,To=arrive+minutes,Act=act,
                    Doing=doing,Way=way,Length=length,Load=load};
                return stop;
            }
        }
    }
}
