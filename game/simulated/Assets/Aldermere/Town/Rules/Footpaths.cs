using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    // Street geometry is immutable during a visit. Index nearby edges and walls once.
    public sealed class Footpaths
    {
        sealed class Block
        {
            public List<TownPlan.Link> Roads=new List<TownPlan.Link>();
            public List<TownPlan.Site> Walls=new List<TownPlan.Site>();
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
        public Footpaths(TownPlan map)
        {
            foreach(var l in map.Links)
                foreach(var b in Cover(l.A.E,l.A.N,l.B.E,l.B.N,l.Width)) b.Roads.Add(l);
            foreach(var s in map.Sites.Values)
            {
                if(s.Role=="green" || s.Role=="pasture" || s.Role=="gate" || s.Role=="bench") continue;
                foreach(var b in Cover(s.E,s.N,s.E,s.N,s.Hx+s.Hz+1)) b.Walls.Add(s);
            }
        }

        // Keep the whole body outside solid facades. Only the centre of the
        // front wall admits a resident who is using that particular door.
        public void Outside(ref float e, ref float n, TownPlan.Site door)
        {
            if(!grid.TryGetValue((Cell(e),Cell(n)),out var block)) return;
            foreach(var s in block.Walls)
            {
                if(s.Role=="stall" || s.Model=="OpenForge" || s.Model=="Workshop" ||
                   s.Model=="WeavingShed" || s.Model=="Stable") continue;
                float dx=e-s.E,dz=n-s.N;
                float radius=s.Hx+s.Hz+.5f;
                if(dx*dx+dz*dz>radius*radius) continue;
                float u=s.FaceE,v=s.FaceN,x=dx*v-dz*u,z=dx*u+dz*v;
                float side=s.Hx+.26f-Math.Abs(x),front=s.Hz+.26f-Math.Abs(z);
                if(side<=0 || front<=0) continue;
                if(s==door && z>0 && Math.Abs(x)<.44f) continue;
                if(side<front) { float push=x<0?-side:side; e+=v*push; n-=u*push; }
                else { float push=z<0?-front:front; e+=u*push; n+=v*push; }
            }
        }

        bool Clear(float e,float n,TownPlan.Site own)
        {
            if(!grid.TryGetValue((Cell(e),Cell(n)),out var b)) return true;
            foreach(var l in b.Roads)
            {
                float x=l.B.E-l.A.E,z=l.B.N-l.A.N;
                float t=Math.Max(0,Math.Min(1,((e-l.A.E)*x+(n-l.A.N)*z)/(l.Length*l.Length)));
                float gap=TownPlan.Gap(e,n,l.A.E+t*x,l.A.N+t*z);
                if(gap<l.Width*.35f+.24f) return false;
            }
            foreach(var s in b.Walls)
            {
                if(s==own && s.Role=="stall") continue;
                float x=e-s.E,z=n-s.N;
                if(Math.Abs(x*s.FaceN-z*s.FaceE)<s.Hx+.28f && Math.Abs(x*s.FaceE+z*s.FaceN)<s.Hz+.28f) return false;
            }
            return true;
        }
        public void StoppingPlace(TownPlan.Spot spot,uint key)
        {
            if(spot.Indoors || Clear(spot.E,spot.N,spot.Site)) return;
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

        // Lateral clearance only. Longitudinal progress stays on the street clock,
        // so a stationary person cannot deadlock a pair of approaching walkers.
        public static float Pass(float forward,float across,float previous)
        {
            if(forward<-.28f || forward>1.65f || Math.Abs(across)>.75f) return 0;
            float sign=Math.Abs(across)<.18f ? (previous<0?-1:1) : (across>0?-1:1);
            float strength=Math.Min(1,Math.Min((forward+.28f)*2.5f,(1.65f-forward)*1.4f));
            return sign*strength*(.75f-Math.Abs(across));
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
                float side=Math.Min(width,reach*.70f);
                result.Add(new[]{b[0]-x*reach+z*side,b[1]-z*reach-x*side});
                result.Add(new[]{b[0]+u*reach+v*side,b[1]+v*reach-u*side});
                a=b;
            }
            result.Add(path[path.Count-1]);
            return result;
        }
    }
}
