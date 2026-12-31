using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aldermere.Land
{
    public sealed partial class LivingTown
    {
        sealed class Doorstep
        {
            public TownBuilding Original;
            public GameObject Root,Bar;
            public Transform Leaf;
            public float Swing;
            public bool Locked;
        }
        readonly Dictionary<string,Doorstep> lodgings=new Dictionary<string,Doorstep>();
        public int DetailedHomes => lodgings.Count;
        float nextHomes;
        int lastCheck=-1;
        void Restore(string id)
        {
            var d=lodgings[id];
            if(d.Original) d.Original.gameObject.SetActive(true);
            HouseMaker.Release(d.Root);
            lodgings.Remove(id);
        }
        void ClearHomes()
        {
            foreach(var id in lodgings.Keys.ToArray()) Restore(id);
            nextHomes=0;
        }
        void Detail(string id)
        {
            var old=sites[id];
            var floors=Routine.Buildings[id];
            var paint=old.GetComponent<MeshRenderer>().sharedMaterial;
            var root=HouseMaker.Build(old.transform.parent,"Lodgings "+id,HouseMaker.House(floors),paint);
            root.transform.SetPositionAndRotation(old.transform.position,old.transform.rotation);
            var k=new Kit();
            k.Wall(.73f,1.09f,0,1.46f,2.18f,.09f,Kit.Oak);
            for(int j=1;j<6;j++) k.Box(j*.245f,1.09f,.05f,.025f,2.18f,.03f,Kit.Timber);
            k.Ball(1.27f,1.05f,.09f,.14f,.14f,.14f,Kit.Brass);
            var leaf=HouseMaker.Build(root.transform,"Front door",k,paint).transform;
            leaf.localPosition=new Vector3(-.73f,.21f,floors[0].House.Hz-.09f);
            k=new Kit();
            k.Box(.74f,1.13f,.08f,1.47f,.15f,.08f,Kit.Iron);
            var bar=HouseMaker.Build(leaf,"Bolt",k,paint);
            lodgings.Add(id,new Doorstep{Root=root,Leaf=leaf,Bar=bar,Original=old,Locked=true});
            old.gameObject.SetActive(false);
            lastCheck=-1;
        }
        void Houses(Vector3 focus,float minute)
        {
            var hero=view.hero;
            var player=hero?hero.transform.position:view.At;
            if(Time.unscaledTime>=nextHomes && day>=0)
            {
                nextHomes=Time.unscaledTime+.13f;
                float nearest=26*26;
                string build=null,drop=null;
                foreach(var pair in Routine.Buildings)
                {
                    string id=pair.Key;
                    if(!id.StartsWith("house:",System.StringComparison.Ordinal) || !sites.TryGetValue(id,out var b)) continue;
                    var p=b.transform.position;
                    float dist=Mathf.Min(Flat(p-focus).sqrMagnitude,Flat(p-player).sqrMagnitude);
                    if(lodgings.ContainsKey(id))
                    {
                        if(dist>34*34) drop=id;
                    }
                    else if(dist<nearest){ nearest=dist; build=id; }
                }
                if(drop!=null) Restore(drop);
                if(build!=null) Detail(build);
            }
            foreach(var pair in lodgings)
            {
                var d=pair.Value;
                var flats=Routine.Buildings[pair.Key];
                var door=d.Leaf.parent.TransformPoint(0,.2f,flats[0].House.Hz);
                bool ready=daysReady;
                if(ready && lastCheck!=Rules.Now) d.Locked=Routine.Locked(pair.Key,day,minute);
                bool resident=false;
                foreach(var f in citizens.Values)
                {
                    if(f.Hidden || !f.Sight.Moving || Routine.Home(f.Citizen).Id!=pair.Key) continue;
                    if(Flat(f.At-door).sqrMagnitude<3.8f){resident=true;break;}
                }
                var here=d.Root.transform.InverseTransformPoint(player);
                bool atDoor=Mathf.Abs(here.x)<1.1f && Mathf.Abs(here.z-flats[0].House.Hz)<1.6f && hero && !view.flying;
                bool openDoor=resident || atDoor && here.y<2.8f && (!d.Locked || here.z<flats[0].House.Hz-.15f);
                bool bolted=d.Locked && !openDoor && d.Swing<.01f;
                if(d.Bar.activeSelf!=bolted) d.Bar.SetActive(bolted);
                float swing=Mathf.MoveTowards(d.Swing,openDoor?1:0,Time.deltaTime*3.5f);
                if(swing!=d.Swing) d.Leaf.localRotation=Quaternion.Euler(0,100*swing,0);
                d.Swing=swing;
                if(!atDoor || hero.Watching || Keyboard.current==null) continue;
                int step=Keyboard.current.pageUpKey.wasPressedThisFrame?1:Keyboard.current.pageDownKey.wasPressedThisFrame?-1:0;
                if(step==0) continue;
                if(here.z>flats[0].House.Hz-.28f){ Say(bolted?"The household has bolted the door.":"Stand on the brass disc inside.");continue; }
                int floor=Mathf.RoundToInt((here.y-.2f)/FlatPlan.Height)+step;
                if(floor<0 || floor>=flats.Count) continue;
                var target=d.Root.transform.TransformPoint(0,.24f+floor*FlatPlan.Height,flats[0].House.Hz-.98f);
                hero.Put(target,hero.Yaw,hero.Pitch);
                Say(flats[floor].Address+"  ·  "+string.Join(", ",flats[floor].Members.Select(c=>c.Name)));
            }
            if(daysReady) lastCheck=Rules.Now;
        }
        bool daysReady;
        bool InFlat(Figure f,out FlatPlan plan)
        {
            plan=null;
            return f.Sight.Indoors && f.Sight.Site!=null && lodgings.ContainsKey(f.Sight.Site.Id) &&
                Routine.Flats.TryGetValue(f.Citizen.Home,out plan) && plan.House==f.Sight.Site;
        }
        void InRoom(Figure f,FlatPlan plan)
        {
            int n=plan.Members.IndexOf(f.Citizen);
            bool sleep=!f.Sight.Moving && f.Sight.Act==Act.Rest && f.Sight.Doing=="at home";
            var site=plan.House;
            float depth=(f.Sight.E-site.E)*site.FaceE+(f.Sight.N-site.N)*site.FaceN;
            float z=f.Sight.Moving?depth:plan.Partition+.33f+(n/2)*.76f;
            float x=f.Sight.Moving?0:(n%2==0?-.41f:.41f);
            if(sleep){ x=plan.BedX(n);z=plan.BedZ; }
            var root=lodgings[plan.House.Id].Root.transform;
            int floor=f.Sight.Moving && z>site.Hz-.9f?0:plan.Floor;
            var goal=root.TransformPoint(x,.2f+FlatPlan.Height*floor+(sleep?plan.BedY(n)-.46f:0),z);
            float stride=0;
            if(!sleep && !f.Fresh && Mathf.Abs(goal.y-f.At.y)<.5f && Flat(goal-f.At).magnitude<3)
            {
                var next=Vector3.MoveTowards(f.At,goal,time.running?Time.deltaTime*time.speedUp*1.65f:0);
                stride=Flat(next-f.At).magnitude;
                goal=next;
            }
            f.At=goal;
            f.Yaw=f.Sight.Moving?Mathf.Atan2(f.Sight.FaceE,f.Sight.FaceN)*Mathf.Rad2Deg:plan.House.Turn+(x<0?90:-90);
            f.Offset=Vector3.zero;
            f.Rig.Take(Hold.Nothing);
            Draw(f,f.Sight.Act,stride,sleep,false);
            if(sleep) f.T.rotation=Quaternion.Euler(0,plan.House.Turn+180,0);
        }
    }
}
