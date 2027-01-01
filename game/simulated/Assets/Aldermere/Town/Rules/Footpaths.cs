using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    // Street geometry is immutable during a visit, so nearby edges are indexed once. What is solid comes from the walking map.
    public sealed class Footpaths
    {
        sealed class Block
        {
            public List<TownPlan.Link> Roads=new List<TownPlan.Link>();
        }
        readonly Dictionary<(int,int),Block> grid=new Dictionary<(int,int),Block>();
        static int Cell(float x)=>(int)Math.Floor(x/12);
        IEnumerable<Block> Cover(float e,float n,float x,float z,float margin)
        {
            for(int i=Cell(Math.Min(e,x)-margin);i<=Cell(Math.Max(e,x)+margin);i++)
            for(int j=Cell(Math.Min(n,z)-margin);j<=Cell(Math.Max(n,z)+margin);j++)
            {
                if(!grid.TryGetValue((i,j),out var block)) grid[(i,j)]=block=new Block();
                yield return block;
            }
        }
        readonly TownPlan plan;
        public Footpaths(TownPlan map)
        {
            plan=map;
            foreach(var l in map.Links)
                foreach(var b in Cover(l.A.E,l.A.N,l.B.E,l.B.N,l.Width)) b.Roads.Add(l);
            Build(null);
        }

        // ---------- what is solid ----------
        public WalkMap Map {get;private set;}
        int unreachable; public int Unreachable=>unreachable; /// Told about every spot that could not be reached, for the checks.
        public Action<string> Lost;
        // A closed building: nobody sees inside, so its whole floor counts as wall. Rooms you can look into keep their real walls and furniture.
        static bool Shell(TownPlan.Site s)=>!TownPlan.Ground(s.Role) && s.Role!="stall" && s.Role!="green" && s.Role!="lot" && s.Role!="well" && s.Role!="lodge" && s.Model!="Pier" && s.Model!="FishWeir" &&
            !TownPlan.OpenSided(s.Model) && !TownPlan.Real(s);
        /// Stamps the buildings that stand today over the settlement's other objects. Standing says how big each family house is now, or nothing for a bare plot.
        public void Build(Func<TownPlan.Site,bool> standing)
        {
            Map=plan.Walk.Copy();
            foreach(var s in plan.Sites.Values)
                if(standing!=null && (s.Role=="home" || s.Role=="lot") ? standing(s) : Shell(s)) Map.Box(s.E,s.N,s.Turn,s.Hx,s.Hz);
            Map.Widen();
            // Firewood stands at the front wall of every home, at the end where there is room to work, and everybody walks round it.
            foreach(var s in plan.Sites.Values)
            {
                if(s.Role!="home" || s.Model==null || !House.Sizes.ContainsKey(House.Kind(s.Model)) || standing!=null && !standing(s)) continue; int first=Frontage.Best(s); s.WoodSide=Roomy(s,first)?first:Roomy(s,-first)?-first:0;
                if(s.WoodSide!=0) { var p=s.At((Frontage.Wood(s)+Frontage.Block(s))/2,s.Hz+.36f); Map.Box(p.E,p.N,s.Turn,.9f,.24f); }
            }
            Map.Widen();
        }
        bool Roomy(TownPlan.Site s,int side)
        {
            s.WoodSide=side; if(Math.Abs(Frontage.Wood(s)-s.DoorX)<1.35f || Math.Abs(Frontage.Block(s)-s.DoorX)<.95f) return false;
            foreach(float x in new[]{Frontage.Wood(s),Frontage.Block(s)}) foreach(float z in new[]{.75f,1.12f,1.5f}) { var p=s.At(x,s.Hz+z); if(!Map.Clear(p.E,p.N)) return false; }
            return true;
        }
        /// The way in and out of a building: its own floor and the doorstep in front of the door.
        public static bool Doorway(TownPlan.Site s,float e,float n,bool room)
        {
            if(s==null) return false;
            float dx=e-s.E,dz=n-s.N,x=dx*s.FaceN-dz*s.FaceE,z=dx*s.FaceE+dz*s.FaceN;
            if(Math.Abs(x-s.DoorX)<.62f && z>s.Hz-1.3f && z<s.Hz+1.25f) return true;
            return !room && Math.Abs(x)<s.Hx && Math.Abs(z)<s.Hz;
        }
        /// Leads a walk round stalls, carts, walls and everything else that is really there. False when a spot cannot be reached.
        public bool Clean(List<float[]> way,TownPlan.Spot a,TownPlan.Spot b)
        {
            var from=a.Indoors?a.Site:null; var to=b.Indoors?b.Site:null;
            bool Room(TownPlan.Site s)=>TownPlan.Real(s);
            bool strictA=Room(from),strictB=Room(to);
            // People sit on a bench and serve behind a counter, so the very last step may touch it.
            float ae=way[0][0],an=way[0][1],be=way[way.Count-1][0],bn=way[way.Count-1][1];
            // The same goes for a chair, a pew, and the curtain in front of the private rooms.
            bool na=!a.Indoors || TownPlan.Rooms.Count>0 && a.Site!=null && TownPlan.Rooms.ContainsKey(a.Site.Model), nb=!b.Indoors || TownPlan.Rooms.Count>0 && b.Site!=null && TownPlan.Rooms.ContainsKey(b.Site.Model);
            bool sa=na && (a.Behind || !Map.Clear(ae,an)), sb=nb && (b.Behind || !Map.Clear(be,bn));
            bool Free(float e,float n)=>Doorway(from,e,n,strictA) || Doorway(to,e,n,strictB) ||
                sa && TownPlan.Gap(e,n,ae,an)<(a.Behind?1.35f:1f) || sb && TownPlan.Gap(e,n,be,bn)<(b.Behind?1.35f:1f);
            Func<float,float,bool> wet=null;
            if(plan.Area==LandSession.City || plan.Waters.Count>0) wet=(e,n)=>plan.NearWater(e,n,.6f) && !OnRoad(e,n) && !OnPier(e,n);
            if(Map.Clean(way,Free,wet)) return true;
            if(strictA || strictB) { strictA=strictB=false; if(Map.Clean(way,Free,wet)) return true; }
System.Threading.Interlocked.Increment(ref unreachable); Lost?.Invoke((a.Site?.Id??"?")+(a.Indoors?" in":"")+" > "+(b.Site?.Id??"?")+" "+b.Site?.Model+(b.Indoors?" in":"")+" "+WalkMap.Note); return false;
        }
        TownPlan.Site[] piers;
        /// A pier and the steps at its two ends stay dry.
        bool OnPier(float e,float n)
        {
            piers??=plan.Sites.Values.Where(s=>s.Model=="Pier").ToArray();
            foreach(var s in piers)
            {
                float dx=e-s.E,dz=n-s.N;
                if(Math.Abs(dx*s.FaceN-dz*s.FaceE)<2.1f && Math.Abs(dx*s.FaceE+dz*s.FaceN)<13.5f) return true;
            }
            return false;
        }
        bool OnRoad(float e,float n)
        {
            if(!grid.TryGetValue((Cell(e),Cell(n)),out var b)) return false;
            foreach(var l in b.Roads)
            {
                float x=l.B.E-l.A.E,z=l.B.N-l.A.N,t=Math.Max(0,Math.Min(1,((e-l.A.E)*x+(n-l.A.N)*z)/(l.Length*l.Length)));
                if(TownPlan.Gap(e,n,l.A.E+t*x,l.A.N+t*z)<l.Width*.45f) return true;
            }
            return false;
        }

        // Moves a body that was pushed into something back to the nearest open ground.
        public void Outside(ref float e, ref float n, TownPlan.Site door)
        {
            if(Map.Clear(e,n) || Doorway(door,e,n,false)) return;
            Map.Nearest(ref e,ref n,1.4f);
        }

        // Try a shorter path across a courtyard or green. Remain on the
        // bridge near the river and preserve both door approaches.
        public bool CutAcross(List<float[]> points,TownPlan.Spot a,TownPlan.Spot b)
        {
            int first=a.Indoors?2:0, last=points.Count-1-(b.Indoors?2:0);
            if(last-first<2) return false;
            for(int i=first;i<last-1;i++)
            {
                int j=Math.Min(last,i+3);
                var p=points[i]; var q=points[j];
                float dx=q[0]-p[0],dz=q[1]-p[1],length=(float)Math.Sqrt(dx*dx+dz*dz);
                if(length<1 || length>38) continue;
                float old=0;
                for(int n=i;n<j;n++) old+=TownPlan.Gap(points[n][0],points[n][1],points[n+1][0],points[n+1][1]);
                if(old-length<.65f) continue;
                bool clear=Map.Line(p[0],p[1],q[0],q[1]);
                int samples=(int)(length/.65f)+1;
                for(int k=0;k<=samples && clear;k++)
                    if(plan.NearWater(p[0]+dx*k/samples,p[1]+dz*k/samples,2)) clear=false;
                if(clear){points.RemoveRange(i+1,j-i-1);return true;}
            }
            return false;
        }

        public bool Clear(float e,float n,TownPlan.Site own)
        {
            if(!grid.TryGetValue((Cell(e),Cell(n)),out var b)) return Map.Clear(e,n);
            foreach(var l in b.Roads)
            {
                float x=l.B.E-l.A.E,z=l.B.N-l.A.N;
                float t=Math.Max(0,Math.Min(1,((e-l.A.E)*x+(n-l.A.N)*z)/(l.Length*l.Length)));
                float gap=TownPlan.Gap(e,n,l.A.E+t*x,l.A.N+t*z);
                if(gap<l.Width*.35f+.24f) return false;
            }
            if(!Map.Clear(e,n)) return false;
            return true;
        }
        public void StoppingPlace(TownPlan.Spot spot,uint key)
        {
            if(spot.Indoors || spot.Seat || Clear(spot.E,spot.N,spot.Site)) return; // nobody is moved off the bench they came to sit on
            double start=(key%360)*Math.PI/180;
            for(int radius=1;radius<=32;radius++)
            for(int i=0;i<16;i++)
            {
                double angle=start+i*Math.PI/8;
                float e=spot.E+.4f*radius*(float)Math.Sin(angle), n=spot.N+.4f*radius*(float)Math.Cos(angle);
                if(!Clear(e,n,spot.Site)) continue;
                spot.Turn=(float)(Math.Atan2(spot.E-e,spot.N-n)*180/Math.PI);
                spot.E=e; spot.N=n; spot.Link=null;
                return;
            }
        }

        // A walker can favour a verge, wander across the middle or stay
        // close to the centre with freight. Keep the two endpoints fixed.
        public void Wander(List<float[]> path,uint seed,bool freight)
        {
            for(int i=path.Count-1;i>0;i--)
            {
                var a=path[i-1]; var b=path[i];
                float x=b[0]-a[0],z=b[1]-a[1];
                float length=(float)Math.Sqrt(x*x+z*z);
                if(length<9) continue;
                float e=(a[0]+b[0])*.5f,n=(a[1]+b[1])*.5f;
                if(!grid.TryGetValue((Cell(e),Cell(n)),out var block)) continue;
                TownPlan.Link road=null;
                foreach(var l in block.Roads)
                {
                    float de=(l.B.E-l.A.E)/l.Length,dn=(l.B.N-l.A.N)/l.Length;
                    if(Math.Abs(x*de+z*dn)<length*.98f) continue;
                    float along=(e-l.A.E)*de+(n-l.A.N)*dn;
                    if(along<0 || along>l.Length || Math.Abs((e-l.A.E)*dn-(n-l.A.N)*de)>1.25f) continue;
                    road=l; break;
                }
                if(road==null) continue;
                float u=(road.B.E-road.A.E)/road.Length,v=(road.B.N-road.A.N)/road.Length;
                float edge=Math.Min(2.45f,road.Width*.5f-.53f);
                float bias=freight?.1f:((int)(seed%201)-100)*.008f;
                int steps=(int)Math.Ceiling(length/8);
                for(int j=steps-1;j>=1;j--)
                {
                    float t=(float)j/steps,px=a[0]+t*x,pz=a[1]+t*z;
                    float drift=.18f*(float)Math.Sin(seed%47+i+j*1.1);
                    float offset=(bias+drift)*edge-((px-road.A.E)*v-(pz-road.A.N)*u);
                    offset=Math.Max(-2,Math.Min(2,offset));
                    float east=px+v*offset,north=pz-u*offset;
                    if(!Map.Clear(east,north)) continue;
                    path.Insert(i,new[]{east,north});
                }
            }
        }

        /// Somebody else in the street, seen from my own line. Ahead and Across: where they are now. Closing: how fast the gap ahead shrinks. Drift: how fast they move to my right. Metres and seconds.
        public struct Passer { public float Ahead,Across,Closing,Drift; public bool Moving; }
        /// Everybody ahead is weighed together, about three seconds before they meet, and one gap is chosen: the line with the most room that is nearest to the one already taken.
        /// Reacting to one neighbour at a time makes people in a crowd sway left and right. held is the line chosen before, free says whether there is ground without a wall.
        /// The answer is a distance to the right of my own line (negative: left). soon is the time until the first meeting, or 3.4 when the way is free.
        public static float Choose(List<Passer> seen,float held,Func<float,bool> free,out float soon)
        {
            const float far=3.4f; soon=far; int n=0;
            for(int i=0;i<seen.Count;i++)
            {
                var p=seen[i]; if(p.Ahead<-.45f || Math.Abs(p.Across)>4) continue; float speed=p.Closing*p.Closing+p.Drift*p.Drift,t=0;
                if(p.Moving && speed<.06f) { if(Math.Abs(p.Across-held)>.55f || p.Ahead>1.4f || p.Ahead<0) continue; }       // in step with me: company, not an obstacle
                else { t=speed<.01f?0:(p.Ahead*p.Closing-p.Across*p.Drift)/speed; if(t<0) { if(p.Ahead*p.Ahead+p.Across*p.Across>.6f) continue; t=0; } if(t>far) continue; }
                float miss=p.Across+p.Drift*t; if(Math.Abs(p.Ahead-p.Closing*t)>.9f || Math.Abs(miss)>2.1f) continue;
                if(Math.Abs(miss)<1 || Math.Abs(miss-held)<.8f) soon=Math.Min(soon,t); p.Across=miss; p.Drift=t; seen[n++]=p;
            }
            seen.RemoveRange(n,seen.Count-n); if(soon>=far) return 0; float best=0,least=float.MaxValue;
            for(int k=-12;k<=12;k++)
            {
                float side=k*.1f,cost=Math.Abs(side)*.05f+Math.Abs(side-held)*2; if(!free(side)) cost+=6;
                foreach(var p in seen)
                {
                    float need=p.Moving?.6f:.68f,gap=Math.Abs(p.Across-side),near=Math.Min(1,(far-p.Drift)*.8f);
                    if(gap<need) cost+=(1+(1-gap/need)*3)*near; if(p.Moving && Math.Abs(p.Across)<.35f && side<0) cost+=.2f*near;     // face to face everybody keeps to the right
                }
                if(cost<least-.001f) { least=cost; best=side; }
            }
            return best;
        }
        /// Moves over in one curve: speeds up and slows down gently and never faster than somebody can step aside.
        public static float Ease(float now,float goal,ref float speed,float soon,float dt)
        {
            if(dt<=0) return now; float smooth=soon<.8f?.35f:goal==0?.75f:.6f,most=soon<.8f?.6f:.35f,o=2/smooth,x=o*dt,e=1/(1+x+.48f*x*x+.235f*x*x*x),d=now-goal,limit=most*smooth; d=Math.Max(-limit,Math.Min(limit,d));
            float target=now-d,h=(speed+o*d)*dt; speed=(speed-o*h)*e; float to=target+(d+h)*e; if((goal-now>0)==(to>goal)) { to=goal; speed=0; } return to;
        }

        // Offset the path itself, rather than teleporting sideways when the heading changes.
        // Short segments taper into doorways. Chamfer bends before measuring travel time.
        public static List<float[]> Lane(List<float[]> path,float width)
        {
            if(path.Count<3) return path;
            var result=new List<float[]>(path.Count*2){path[0]};
            float[] a=path[0];
            for(int i=1;i<path.Count-1;i++)
            {
                var b=path[i]; var c=path[i+1];
                float d=TownPlan.Gap(a[0],a[1],b[0],b[1]), f=TownPlan.Gap(b[0],b[1],c[0],c[1]);
                if(d<.01f || f<.01f) { a=b; continue; }
                float x=(b[0]-a[0])/d,z=(b[1]-a[1])/d,u=(c[0]-b[0])/f,v=(c[1]-b[1])/f;
                float reach=Math.Min(1.3f,Math.Min(d,f)*.27f);
                float side=Math.Max(-reach*.70f,Math.Min(width,reach*.70f));
                result.Add(new[]{b[0]-x*reach+z*side,b[1]-z*reach-x*side});
                result.Add(new[]{b[0]+u*reach+v*side,b[1]+v*reach-u*side});
                a=b;
            }
            result.Add(path[path.Count-1]);
            return result;
        }
    }
}
