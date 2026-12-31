using System;
using System.Linq;
using System.Collections.Generic;
using Aldermere.Town;

static class PedestrianChecks
{
    static void Check(bool ok,string reason) { if(!ok) throw new Exception(reason); }
    public static void Run()
    {
        string folder=System.IO.Path.Combine(AppContext.BaseDirectory,"Town");
        Check(Footpaths.Pass(.55f,0,0)>0 && Footpaths.Pass(.55f,.25f,0)<0 && Footpaths.Pass(-1,0,0)==0,"pedestrian yielding");
        foreach(int radius in new[]{25,180,520})
        {
            MapResident Rural(float m)=>new MapResident("walker","Test","V03","family","working",m,false,false,"farmer",radius);
            var last=Rural(0);
            for(int i=1;i<14400;i++)
            {
                var p=Rural(i*.1f);
                Check(radius*TownPlan.Gap(last.X,last.Z,p.X,p.Z)<2.2f,"rural jump");
                last=p;
            }
        }
        var s=new LandSession(folder,1459);
        var r=s.Town.EstateRegion;
        var map=TownPlan.Load(folder);
        var residents=new Routine(map,r);
        var house=map.Sites.Values.First(h=>h.Model.StartsWith("House"));
        var edge=house.At(house.Hx-.05f,0);
        residents.Streets.Outside(ref edge.E,ref edge.N,null);
        Check(TownPlan.Gap(edge.E,edge.N,house.E,house.N)>house.Hx+.25f,"facade clearance");
        var door=house.At(0,house.Hz);
        residents.Streets.Outside(ref door.E,ref door.N,house);
        Check(Math.Abs(TownPlan.Gap(door.E,door.N,house.E,house.N)-house.Hz)<.001f,"door blocked");
        var path=map.Route(house.At(-1,0,true),house.Door);
        Check(path.Count>=3 && TownPlan.Gap(path[1][0],path[1][1],door.E,door.N)<.81f,"interior approach");
        var counter=map.Sites["stall:2"];
        var customer=counter.At(-.6f,3.55f);
        var street=counter.At(0,-4); street.Site=null;
        foreach(var way in new[]{map.Route(customer,street),map.Route(street,customer)})
        {
            var lane=Footpaths.Lane(way,.85f);
            float length=TownPlan.Length(lane);
            for(float d=0;d<length;d+=.05f)
            {
                TownPlan.Sample(lane,d,out float e,out float n,out _,out _);
                float x=e-counter.E,z=n-counter.N;
                Check(Math.Abs(x*counter.FaceN-z*counter.FaceE)>counter.Hx ||
                      Math.Abs(x*counter.FaceE+z*counter.FaceN)>counter.Hz,"walked through a market counter");
            }
        }
        int stopped=0, moving=0, outside=0, jumps=0, stuck=0;
        var kinds=new Dictionary<string,int>();
        foreach(var c in residents.People)
        {
            var day=residents.For(c,0);
            foreach(var stop in day.Stops)
            {
                if(stop.Spot.Site?.Model=="Guardhouse")
                    Check(stop.Doing=="reporting to the watch","freight blocking the watch lodge: "+stop.Doing);
                if(!stop.Spot.Indoors && stop.To-stop.From>=5)
                {
                    var where=stop.Spot;
                    if(where.Link==null) map.Attach(where);
                    var l=where.Link;
                    float t=where.Along/l.Length;
                    float gap=TownPlan.Gap(where.E,where.N,l.A.E+t*(l.B.E-l.A.E),l.A.N+t*(l.B.N-l.A.N));
                    if(gap<l.Width*.28f)
                    {
                        stopped++;
                        kinds.TryGetValue(stop.Doing,out int count); kinds[stop.Doing]=count+1;
                    }
                }
                if(stop.Length<1) continue;
                float start=stop.From-stop.Length/stop.Speed;
                for(float d=.05f;d<stop.Length-.25f;d+=.73f)
                {
                    float m=start+d/stop.Speed;
                    var p=residents.See(c,0,m);
                    var q=residents.See(c,0,m+.01f);
                    float step=TownPlan.Gap(p.E,p.N,q.E,q.N);
                    if(step>.25f) jumps++;
                    if(step<.005f) stuck++;
                }
            }
            var sight=residents.See(c,0,180);
            if(!sight.Indoors) outside++;
            if(sight.Moving) moving++;
        }
        Check(stopped==0 && jumps==0 && stuck==0,"stalled pedestrian, road stop or discontinuity");
        Check(residents.People.Count==r.Areas["C01"].Count,"unmapped city resident");
        var shifts=residents.People.Select(c=>residents.See(c,0,210)).Where(p=>p.Doing=="selling at a stall").GroupBy(p=>p.Site.Id);
        Check(shifts.Any() && shifts.All(g=>g.Count()<=2),"stall capacity");
        var parent=residents.People.First(c=>c.Age>=18 && r.Homes[c.Home].Any(p=>p.Age<12));
        var kid=r.Homes[parent.Home].First(c=>c.Age<12); kid.Hunger=2;
        int meals=s.Town.Count("traveller","meal");
        s.Town.OfferMeal(parent);
        Check(kid.Hunger==0 && kid.Diary.Count>0 && s.Town.Rapport[parent.Id]==8,"family response");
        parent.Food=6; s.Town.OfferMeal(parent);
        Check(s.Town.Count("traveller","meal")==meals-1,"refused meal is retained");
        var child=s.Town.Children.First(); child.Full=20; s.Town.OfferMeal(child);
        Check(child.Full>20 && s.Town.Count("traveller","meal")==meals-2,"child meal");
        s.Town.Audit();
        Console.WriteLine($"{residents.People.Count}/{r.Areas["C01"].Count} residents; {residents.Households} families. 09:00 {outside} outside, {moving} walking.");
        Console.WriteLine($"Road stops {stopped}, jumps {jumps}, stalled {stuck}. "+string.Join(", ",kinds.OrderByDescending(x=>x.Value).Take(6)));
    }
}
