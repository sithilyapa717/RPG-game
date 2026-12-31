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
        var cross=map.Sites["green:cross"];
        var blocked=cross.At(.5f,.8f);
        residents.Streets.StoppingPlace(blocked,73);
        Check(TownPlan.Gap(blocked.E,blocked.N,cross.E,cross.N)>2.2f,"reserved a place on the market monument");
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
        Console.WriteLine(string.Join(", ",residents.People.GroupBy(c=>c.Job).Select(g=>g.Key+" "+g.Count())));
        Console.WriteLine("Largest family "+residents.People.GroupBy(c=>c.Home).Max(g=>g.Count()));
        Check(residents.Flats.Count==residents.People.Select(c=>c.Home).Distinct().Count(),"family addresses");
        foreach(var unit in residents.Flats.Values)
        {
            Check(residents.Buildings[unit.House.Id].Contains(unit) && unit.Top>=unit.Floor && unit.Top<residents.Storeys(unit.House),"a household on a floor that does not exist");
            Check(unit.Members.Count>0 && unit.Members.All(c=>residents.Home(c)==unit.House),"split family");
            Check(unit.Members.Count<=unit.Columns*2,"insufficient sleeping spaces");
            Check(unit.BedZ+.95f<unit.Partition && Math.Abs(unit.TableX)-unit.TableWidth/2>.45f,"blocked aisle");
        }
        for(int w=56;w<=92;w+=2)
        for(int d=66;d<=88;d+=2)
        {
            var houseSize=new TownPlan.Site{Hx=w*.05f,Hz=d*.05f};
            foreach(float side in new[]{-1f,1f}) for(int storeys=1;storeys<=(FlatPlan.Roomy(houseSize.Hz)?5:1);storeys+=4)
            {
                var test=new FlatPlan(houseSize,"size test",0,w+d,storeys,side);
                Check(test.TableDepth>=.44f && Math.Abs(test.TableX)+test.TableWidth*.5f<houseSize.Hx-.17f,"table fit");
                Check(test.ChairZ+.3f<houseSize.Hz-.2f,"chair clearance");
                Check(storeys==1 || test.StairTop>test.Partition+.4f && test.StairFoot<houseSize.Hz-.9f,"stairs fit");
            }
            var flat=new FlatPlan(houseSize,"size test",0,w+d);
            for(int i=0;i<flat.Columns;i++)
            {
                Check(Math.Abs(flat.BedX(i))+.47f<houseSize.Hx-.19f,"bed outside");
                for(int j=0;j<i;j++) Check(Math.Abs(flat.BedX(i)-flat.BedX(j))>.94f,"bed overlap");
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
                    Check(stop.Doing=="reporting to the watch" || c.Job=="guard" && stop.Spot.Indoors,"freight blocking the watch lodge: "+stop.Doing);
                if(!stop.Spot.Indoors && stop.To-stop.From>=5)
                {
                    var where=stop.Spot;
                    if(where.Link==null) map.Attach(where);
                    var l=where.Link;
                    float t=where.Along/l.Length;
                    float gap=TownPlan.Gap(where.E,where.N,l.A.E+t*(l.B.E-l.A.E),l.A.N+t*(l.B.N-l.A.N));
                    if(gap<l.Width*.28f)
                    {
                        stopped++; if(stopped<9) Console.WriteLine($"  stands in the road {gap:0.00} of {l.Width}: {c.Id} {stop.Doing} at {where.E:0.0},{where.N:0.0} site {where.Site?.Id} {l.A.Id}-{l.B.Id}");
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
                    if(step>.25f) { jumps++; if(jumps<6) Console.WriteLine($"  jump {step:0.00} {c.Id} {stop.Doing} at {p.E:0.0},{p.N:0.0}"); }
                    if(step<.005f && residents.See(c,0,m+.03f) is var later && TownPlan.Gap(p.E,p.N,later.E,later.N)<.03f) { stuck++; if(stuck<6) Console.WriteLine($"  stuck {step:0.0000} {c.Id} {stop.Doing} at {p.E:0.0},{p.N:0.0} moving {p.Moving} speed {stop.Speed:0.0} length {stop.Length:0.0}"); }
                }
            }
            var sight=residents.See(c,0,180);
            if(!sight.Indoors) outside++;
            if(sight.Moving) moving++;
        }
        Console.WriteLine($"Shortcuts {residents.Shortcuts} full {residents.FullStops}");
        Check(residents.Shortcuts>0,"every path still follows streets");
        for(int minute=0;minute<1440;minute+=15)
        {
            var spots=residents.People.Select(p=>residents.See(p,0,minute)).Where(a=>!a.Moving && !a.Indoors).ToList();
            var ordered=spots.OrderBy(a=>a.E).ToArray();
            for(int i=0;i<ordered.Length;i++)
            for(int j=i+1;j<ordered.Length && ordered[j].E-ordered[i].E<.74f;j++)
                Check(TownPlan.Gap(ordered[i].E,ordered[i].N,ordered[j].E,ordered[j].N)>.73f,"crowded stops");
        }
        var miner=s.Town.People.First(p=>p.Usual=="quarry");
        Check(s.Town.CartLoad(miner)==Math.Min(3,s.Town.Count(miner.Id,"iron")),"cart manifest");
        Console.WriteLine($"standing in the road {stopped}, jumps {jumps}, stuck {stuck}: "+string.Join(", ",kinds.Select(k=>k.Key+" "+k.Value)));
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
        var mine=Program.New();
        var worker=mine.People.First(p=>p.Usual=="quarry");
        int digging=0,loaded=0,highest=0;
        for(int minute=0;minute<World.Day*4;minute++)
        {
            mine.Advance(1);
            if(worker.Doing?.Recipe?.Id=="dig" && worker.Working) digging++;
            int load=mine.CartLoad(worker);
            if(worker.Travelling && load>0) loaded++;
            highest=Math.Max(highest,load);
        }
        mine.Audit();
        Check(digging>0 && loaded>0 && highest<=3,"quarry work and delivery");
        Check(residents.Buildings.Keys.Where(id=>id.StartsWith("house:")).All(id=>residents.Locked(id,0,1020)),"late night bolts");
        Console.WriteLine($"Quarry digging {digging} min, moving loaded {loaded} min, largest load {highest}");
        Console.WriteLine($"{residents.People.Count}/{r.Areas["C01"].Count} residents; {residents.Households} families. 09:00 {outside} outside, {moving} walking.");
        Console.WriteLine($"Road stops {stopped}, jumps {jumps}, stalled {stuck}. "+string.Join(", ",kinds.OrderByDescending(x=>x.Value).Take(6)));
    }
}
