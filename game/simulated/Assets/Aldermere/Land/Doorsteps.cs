using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    // Every home you come near opens up: a door, a real staircase, and the rooms of the families who live there. Who is inside comes from the rules, never from here.
    public sealed partial class LivingTown
    {
        sealed class Doorstep
        {
            public GameObject Original,Root,Bar;
            public Transform Leaf;
            public TownPlan.Site Site;
            public int Storeys;
            public float Swing;
            public bool Locked;
            public int Candle;
            public readonly Dictionary<int,Light> Lights=new Dictionary<int,Light>();
            // The closed house stays where it is, out of sight, so that it is back the very moment this one goes.
            public readonly List<Renderer> Faces=new List<Renderer>(); public readonly List<Collider> Bodies=new List<Collider>();
            public void Veil() { foreach(var r in Original.GetComponentsInChildren<Renderer>()) if(r.enabled) { r.enabled=false; Faces.Add(r); } foreach(var c in Original.GetComponentsInChildren<Collider>()) if(c.enabled) { c.enabled=false; Bodies.Add(c); } }
            public void Unveil() { foreach(var r in Faces) if(r) r.enabled=true; foreach(var c in Bodies) if(c) c.enabled=true; }
            public readonly Dictionary<int,(string Sign,GameObject Model)> Rooms=new Dictionary<int,(string,GameObject)>();
        }
        readonly Dictionary<string,Doorstep> lodgings=new Dictionary<string,Doorstep>();
        public int DetailedHomes => lodgings.Count;
        public int FurnishedFloors => lodgings.Values.Sum(d=>d.Rooms.Count);
        float nextHomes,said;
        string roomNow="";
        int lastCheck=-1;
        const float OpenAt=26,CloseAt=34,Candlelight=3;
        public bool IsOpen(string area,string site)=>area==Area && lodgings.ContainsKey(site);
        /// Shuts a house again, for example because the builders are about to change it.
        public void Shut(string site) { if(lodgings.ContainsKey(site)) Restore(site); }
        void Restore(string id)
        {
            var d=lodgings[id];
            d.Unveil();
            HouseMaker.Release(d.Root);
            lodgings.Remove(id);
        }
        void ClearHomes()
        {
            foreach(var id in lodgings.Keys.ToArray()) Restore(id);
            nextHomes=0;
        }
        // The closed house that stands on a plot now: the one from the scene, or the one its family has built since.
        GameObject Closed(string id)
        {
            // The free plots around Aldermere stand in a scene of their own.
            Settlement.Open.TryGetValue(Area,out var place); if((!sites.TryGetValue(id,out var b) || !b) && (place==null || !place.Sites.TryGetValue(id,out b) || !b)) return null; if(b.gameObject.activeSelf) return b.gameObject;
            GameObject holder=null; if(InCity && cityBuilt.TryGetValue(id,out var x)) holder=x.model; if(!holder && place!=null && place.Built.TryGetValue(id,out x)) holder=x.model; if(!holder) return null;
            foreach(Transform t in holder.transform) if(HouseMaker.Known(t.name)) return t.gameObject; return null;
        }
        // Ordinary homes: the first houses, and those families have built on the plots. The twelve have rooms of their own.
        static bool Lodging(string id)=>id.StartsWith("house:",System.StringComparison.Ordinal) || id.StartsWith("lot:",System.StringComparison.Ordinal);
        static FlatPlan On(List<FlatPlan> flats,int floor)=>flats.Find(f=>f.Floor<=floor && f.Top>=floor);
        static string Sign(FlatPlan f,int floor)=>f==null?"bare":f.Family+"|"+f.Floor+"|"+f.Top+"|"+string.Join(",",f.Members.Select(m=>m.Id+(m.Age<3?"s":m.Age<11?"c":"")))+"|"+(floor==f.Floor?Mathf.Min(12,f.Members.Sum(m=>m.Food))/3:0);
        void Detail(string id,GameObject old)
        {
            var site=Routine.Buildings[id][0].House; int storeys=Routine.Storeys(site); float side=Routine.StairSide(id);
            var paint=EstateArt.Get.paint;
            var root=HouseMaker.Build(transform,"Home "+id,HouseMaker.House(site,site.Model,storeys,side),paint,NightGlass.Clear(HouseMaker.Candle(site)));
            root.transform.SetPositionAndRotation(old.transform.position,old.transform.rotation);
            int colour=Fronts.Door(HouseMaker.Letter(site.Model),HouseMaker.District(site.Model));
            var k=new Kit();
            k.Wall(.59f,1.09f,0,1.18f,2.18f,.08f,colour);
            for(int j=1;j<5;j++) k.Box(j*.236f,1.09f,.045f,.022f,2.18f,.02f,Kit.Timber); foreach(float y in new[]{.35f,1.8f}) k.Box(.52f,y,.055f,.98f,.07f,.02f,Kit.Iron);
            foreach(int e in new[]{-1,1}) k.Ball(1.06f,1.05f,e*.08f,.1f,.1f,.1f,Kit.Brass);
            var leaf=HouseMaker.Build(root.transform,"Front door",k,paint).transform;
            leaf.localPosition=new Vector3(site.DoorX-.59f,.21f,site.Hz-.1f);
            k=new Kit();
            k.Box(.59f,1.13f,.08f,1.18f,.13f,.07f,Kit.Iron);
            var bar=HouseMaker.Build(leaf,"Bolt",k,paint);
            var step=new Doorstep{Root=root,Leaf=leaf,Bar=bar,Original=old,Locked=true,Site=site,Storeys=storeys,Candle=HouseMaker.Candle(site)}; lodgings.Add(id,step);
            step.Veil();
            lastCheck=-1;
        }
        // One floor at a time, the nearest first, so that walking down a street never makes the picture stumble.
        bool Furnish(Vector3 player)
        {
            Doorstep best=null; int which=0; string sign=null; float near=float.MaxValue;
            foreach(var pair in lodgings)
            {
                var d=pair.Value; if(!Routine.Buildings.TryGetValue(pair.Key,out var flats)) continue; var by=player-d.Root.transform.position; float away=Flat(by).sqrMagnitude; if(away>=near) continue;
                for(int n=0;n<d.Storeys;n++)
                {
                    if(Mathf.Abs(FlatPlan.Level(n)-by.y)>FlatPlan.Height*1.7f && !(n==0 && by.y<4)) continue; string want=Sign(On(flats,n),n); if(d.Rooms.TryGetValue(n,out var has) && has.Sign==want) continue;
                    near=away; best=d; which=n; sign=want; break;
                }
            }
            if(best==null) return false; var plan=On(Routine.Buildings[best.Site.Id],which); if(best.Rooms.TryGetValue(which,out var was)) HouseMaker.Release(was.Model);
            best.Rooms[which]=(sign,HouseMaker.Build(best.Root.transform,"Floor "+(which+1),plan==null?new Kit():HouseMaker.Rooms(plan,which),EstateArt.Get.paint));
            if(plan!=null && !best.Lights.ContainsKey(which)) { var g=new GameObject("Candlelight"); g.transform.SetParent(best.Root.transform,false); g.transform.localPosition=new Vector3(0,FlatPlan.Level(which)+1.85f,plan.Landing+1); var l=g.AddComponent<Light>(); l.type=LightType.Point; l.range=6.5f; l.color=new Color(1,.74f,.44f); l.shadows=LightShadows.None; l.enabled=false; best.Lights[which]=l; } return true;
        }
        void Houses(Vector3 focus,float minute)
        {
            var hero=view.hero;
            var player=hero && !view.flying?hero.transform.position:view.At;
            if(Time.unscaledTime>=nextHomes && day>=0 && EstateArt.Get!=null)
            {
                nextHomes=Time.unscaledTime+.07f;
                float nearest=OpenAt*OpenAt;
                string build=null,drop=null; GameObject closed=null;
                foreach(var pair in Routine.Buildings)
                {
                    string id=pair.Key;
                    var site=pair.Value[0].House; if(!Lodging(id)) continue; var p=Place(site.E,site.N);
                    float dist=Mathf.Min(Flat(p-focus).sqrMagnitude,Flat(p-player).sqrMagnitude);
                    if(lodgings.TryGetValue(id,out var open)) { if(dist>CloseAt*CloseAt || open.Storeys!=Routine.Storeys(site)) drop=id; continue; }
                    if(dist>=nearest || !HouseMaker.Known(site.Model)) continue; var h=Rules.EstateRegion.HouseAt(Area,id); if(h!=null && (h.Stage!=5 || h.Task=="Clear" || h.Style!=site.Model)) continue;
                    var shut=Closed(id); if(shut==null) continue; nearest=dist; build=id; closed=shut;
                }
                foreach(var id in lodgings.Keys) if(drop==null && !Routine.Buildings.ContainsKey(id)) { var p=lodgings[id].Root.transform.position; if(Flat(p-player).sqrMagnitude>OpenAt*OpenAt) drop=id; }
                if(drop!=null) Restore(drop);
                else if(build!=null) Detail(build,closed);
                else Furnish(player);
            }
            foreach(var d in lodgings.Values) { float level=NightGlass.Level(d.Candle); foreach(var l in d.Lights.Values) { if(!l) continue; bool on=level>.01f; if(l.enabled!=on) l.enabled=on; if(on) l.intensity=Candlelight*level; } }
            string room="";
            foreach(var pair in lodgings)
            {
                var d=pair.Value;
                Routine.Buildings.TryGetValue(pair.Key,out var flats); float hz=d.Site.Hz;
                var door=d.Leaf.parent.TransformPoint(d.Site.DoorX,.2f,hz);
                bool ready=daysReady;
                if(ready && lastCheck!=Rules.Now) d.Locked=Routine.Locked(pair.Key,day,minute);
                bool resident=false;
                foreach(var f in citizens.Values)
                {
                    if(f.Hidden || !f.Sight.Moving || Routine.Home(f.Citizen).Id!=pair.Key) continue;
                    if(Flat(f.At-door).sqrMagnitude<3.8f && Mathf.Abs(f.At.y-door.y)<1.5f){resident=true;break;}
                }
                var here=d.Root.transform.InverseTransformPoint(player);
                bool inside=Mathf.Abs(here.x)<d.Site.Hx && Mathf.Abs(here.z)<hz && here.y>-.5f && here.y<FlatPlan.Level(d.Storeys)+1;
                bool atDoor=Mathf.Abs(here.x-d.Site.DoorX)<1.1f && Mathf.Abs(here.z-hz)<1.6f && hero && !view.flying;
                bool openDoor=resident || atDoor && here.y<2 && (!d.Locked || here.z<hz-.15f);
                bool bolted=d.Locked && !openDoor && d.Swing<.01f;
                if(d.Bar.activeSelf!=bolted) d.Bar.SetActive(bolted);
                float swing=Mathf.MoveTowards(d.Swing,openDoor?1:0,Time.deltaTime*3.5f);
                if(swing!=d.Swing) d.Leaf.localRotation=Quaternion.Euler(0,100*swing,0);
                d.Swing=swing;
                if(!hero || view.flying || hero.Watching) continue;
                if(atDoor && bolted && here.y<2 && here.z>hz && Time.unscaledTime-said>8) { said=Time.unscaledTime; Say(minute<50 || minute>=930?"The household has bolted the door for the night.":"Nobody is at home, and the door is locked."); }
                if(!inside || flats==null) continue; int floor=Mathf.Clamp(Mathf.RoundToInt((here.y-FlatPlan.Base)/FlatPlan.Height),0,d.Storeys-1); room=pair.Key+"/"+floor; if(room==roomNow) continue;
                var who=On(flats,floor); string[] names={"Ground floor","First floor up","Second floor up","Third floor up","Top floor"}; Say((d.Storeys>1?names[Mathf.Min(floor,4)]+"  ·  ":"")+(who==null?"Nobody rents these rooms":(floor>who.Floor?"Bedrooms of ":"Home of ")+string.Join(", ",who.Members.Select(c=>c.Name))));
            }
            roomNow=room; Lamp(room,player); if(room.Length==0) Threshold(player,minute);
            if(daysReady) lastCheck=Rules.Now;
        }
        // Inns, temples, halls and the like have no rooms to walk through yet, but at their door you learn who really is inside.
        string threshold=""; float nextThreshold;
        void Threshold(Vector3 player,float minute)
        {
            if(Time.unscaledTime<nextThreshold || !daysReady || !view.hero || view.flying) return; nextThreshold=Time.unscaledTime+.3f; TownPlan.Site at=null; var everyday=Rules.EstateRegion.Everyday; if(everyday==null) return;
            foreach(var s in Plan.Sites.Values)
            {
                if(Routine.Buildings.ContainsKey(s.Id) || s.Id.StartsWith("house:",System.StringComparison.Ordinal) || s.Role=="lot" || s.Role=="stall" || s.Hx<1.6f || TownPlan.Ground(s.Role) || TownPlan.OpenSided(s.Model) || TownPlan.Real(s)) continue;
                var door=Place(s.E+s.FaceE*(s.Hz+.7f),s.N+s.FaceN*(s.Hz+.7f)); if(Flat(door-player).sqrMagnitude<(threshold==s.Id?9:3.2f)) { at=s; break; }
            }
            if(at==null) { threshold=""; return; } if(threshold==at.Id) return;
            var inside=everyday.At(Area,at.Id).Where(c=>Routine.Planned(c,day) && !Gone(c)).Select(c=>(c,s:Routine.See(c,day,minute))).Where(x=>x.s.Indoors && !x.s.Moving && x.s.Site==at).ToList(); threshold=at.Id; if(inside.Count==0) { Say("Nobody is inside at the moment."); return; }
            Say("Inside now: "+string.Join(", ",inside.Take(5).Select(x=>x.c.Name+" ("+x.s.Doing+")"))+(inside.Count>5?" and "+(inside.Count-5)+" more":""));
        }
        // The lamp over the rug really lights the room you are in once the sun is low.
        Light lamp;
        void Lamp(string room,Vector3 player)
        {
            float hour=time.hour, dusk=Mathf.Clamp01(Mathf.Max((7.2f-hour)/1.2f,(hour-16.8f)/1.4f)); int cut=room.LastIndexOf('/');
            if(dusk<=0 || cut<0 || !lodgings.TryGetValue(room.Substring(0,cut),out var d)) { if(lamp) lamp.enabled=false; return; }
            if(!lamp) { var g=new GameObject("Lamp light"); g.transform.SetParent(transform,false); lamp=g.AddComponent<Light>(); lamp.type=LightType.Point; lamp.range=9; lamp.color=new Color(1,.78f,.5f); lamp.shadows=LightShadows.None; }
            int floor=int.Parse(room.Substring(cut+1)); Routine.Buildings.TryGetValue(d.Site.Id,out var flats); float z=flats==null?0:flats[0].Landing+1; lamp.transform.position=d.Root.transform.TransformPoint(0,FlatPlan.Level(floor)+1.9f,z); lamp.intensity=Mathf.Max(0,2.4f*dusk-(d.Lights.ContainsKey(floor)?Candlelight*NightGlass.Level(d.Candle):0)); lamp.enabled=lamp.intensity>.01f;
        }
        bool daysReady;
        bool InFlat(Figure f,out FlatPlan plan)
        {
            plan=null;
            return f.Sight.Indoors && f.Sight.Site!=null && lodgings.ContainsKey(f.Sight.Site.Id) &&
                Routine.Flats.TryGetValue(f.Citizen.Home,out plan) && plan.House==f.Sight.Site;
        }
        // The rules know the very step of the stairs somebody is on. Here they are only drawn there.
        void InRoom(Figure f,FlatPlan plan,float minute)
        {
            var site=plan.House; var root=lodgings[site.Id].Root.transform; bool sleep=false,seat=false; float stride=0; Vector3 goal; float yaw;
            // At dawn everybody stays as they are for the moment it takes to plan their day.
            if(!Routine.Planned(f.Citizen,day) && !f.Fresh) { f.Sight.Moving=false; Draw(f,f.Sight.Act,0,f.Lying,f.Seated); if(f.Lying) f.T.rotation=Quaternion.Euler(0,site.Turn+180,0); return; }
            if(Routine.AtHome(f.Citizen,day,minute,out var at))
            {
                goal=root.TransformPoint(at.X,at.Y,at.Z); yaw=site.Turn+Mathf.Atan2(at.FaceX,at.FaceZ)*Mathf.Rad2Deg; sleep=at.Sleeping; seat=at.Seated; f.Sight.Act=at.Act; f.Sight.Doing=at.Doing; f.Sight.Moving=at.Moving;
            }
            else
            {
                // Between the doorstep and the middle of the room.
                float e=f.Sight.E-site.E,n=f.Sight.N-site.N; goal=root.TransformPoint(Mathf.Clamp(e*site.FaceN-n*site.FaceE,Mathf.Min(-.5f,site.DoorX-.4f),Mathf.Max(.5f,site.DoorX+.4f)),FlatPlan.Base,e*site.FaceE+n*site.FaceN); yaw=Mathf.Atan2(f.Sight.FaceE,f.Sight.FaceN)*Mathf.Rad2Deg;
            }
            // Getting in and out of bed takes a moment too.
            float reach=(goal-f.At).magnitude; if(!f.Fresh && reach<2.6f) goal=Vector3.MoveTowards(f.At,goal,Mathf.Max(2.6f,1.6f*time.Rate*time.speedUp*World.MetresPerMinute/60)*Time.deltaTime); if(sleep && reach>.5f && reach<2.6f && !f.Fresh) { sleep=false; f.Sight.Act=Act.Idle; }
            if(!f.Fresh) { stride=(goal-f.At).magnitude; if(stride>1.2f) stride=0; }
            f.At=goal; f.Lying=sleep; f.Seated=seat; if(f.Partner!=null && !sleep && !f.Sight.Moving && !seat) { var to=f.Partner.At-f.At; if(to.x*to.x+to.z*to.z>.04f) yaw=Mathf.Atan2(to.x,to.z)*Mathf.Rad2Deg; }
            f.Yaw=f.Fresh || sleep?yaw:Mathf.MoveTowardsAngle(f.Yaw,yaw,420*Time.deltaTime);
            f.Offset=Vector3.zero;
            f.Rig.WorkAt(0); f.Rig.Take(f.Sight.Moving || sleep?Hold.Nothing:InHand(f.Sight) is Hold h && h!=Hold.Nothing?h:f.Sight.Act==Act.Sweep?Hold.Broom:f.Sight.Act==Act.Water?Hold.Bucket:Hold.Nothing);
            Draw(f,f.Sight.Act,stride,sleep,seat);
            if(sleep) f.T.rotation=Quaternion.Euler(0,site.Turn+180,0);
        }
    }
}
