using System.Linq;
using Aldermere.Town;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aldermere.Land
{
    /// <summary>
    /// Ask a driver to take you somewhere. The carriage follows the real road for its whole length while the ride and the world clock both run faster.
    /// Nothing is skipped: every metre of road and every hour of the day still passes.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public sealed class Carriage : MonoBehaviour
    {
        public LandWorld world; public DayCycle time; public FlyCamera walker;
        [Tooltip("A public carriage covers 6 km in an hour.")] public float kmPerHour = 6;
        public float hoursPerDay = 9, nightHours = 10, seatHeight = 2.6f;
        [Tooltip("Your own carriage model can go here later. It is moved along the road.")] public Transform model;

        public LandPath Road { get; private set; } public float Along { get; private set; }
        public LandPlace Bound { get; private set; }
        float rest, yaw, pitch; bool menu; Vector2 scroll; LandPlace here; float look;
        RidePlan ride;
        double started;
        long charged;
        float normalRate;
        bool wasRunning;
        string notice { get=>noticed; set { noticed=value; noticedAt=Time.unscaledTime; } } string noticed=""; float noticedAt;
        bool journal;
        int departed, beforeDelivered;
        Vector2 newsScroll;
        public string Notice => Time.unscaledTime-noticedAt<8 ? noticed : "";
        string FileName => System.IO.Path.Combine(Application.persistentDataPath,"land-v7.save");

        [Tooltip("Starting estate seed. The separate F8 flood drill always uses 1459.")]
        public int estateSeed=1459;
        LandSession original;
        Vector3 originalPosition;
        Quaternion originalRotation;
        bool originalFlying;
        string folder;
        EstateRoad[] graph;
        void Start()
        {
            if(world==null || world.Map==null || time==null || walker==null) { enabled=false; return; }
            folder=System.IO.Path.Combine(Application.streamingAssetsPath,"Town");
            Adventure.Prepare(world);
            var session=new LandSession(folder,estateSeed);
            graph=world.Map.Roads.Values.Select(p=>new EstateRoad{From=p.Id,To=p.To,Metres=p.Length}).ToArray();
            session.MapEstate(graph);
            var town=LivingTown.Current;
            if(town!=null) town.Furnish(session.Town);
            // Honour the designed scene start. Town begins at 06:00.
            session.AdvanceSeconds(System.Math.Max(0,((time.day-1)*24+time.hour-6)*3600d));
            time.Bind(session);
            if(town!=null) town.Enter();
            gameObject.AddComponent<EstateView>().carriage=this;
            gameObject.AddComponent<Adventure>().carriage=this;
            Locate();
        }

        void Update()
        {
            var k=Keyboard.current;
            if(Road!=null)
            {
                Ride();
                if(Road!=null && k!=null && k.xKey.wasPressedThisFrame) GetOff();
                return;
            }
            look-=Time.unscaledDeltaTime;
            if(look<=0) { look=.25f; Locate(); }
            if(k==null || Hero.Held) return;
            if(k.f5Key.wasPressedThisFrame && original==null) Store(false);
            if(k.f9Key.wasPressedThisFrame && original==null) Store(true);
            if(Adventure.Current!=null && Adventure.Current.Inside!=null) return;
            if(k.mKey.wasPressedThisFrame && here?.Id==LandSession.City)
            {
                LivingTown.Current?.Enter(); menu=false; journal=false;
            }
            if(k.oKey.wasPressedThisFrame) { journal=!journal; menu=false; newsScroll=Vector2.zero; }
            if(k.f8Key.wasPressedThisFrame) { ToggleTrial(); return; }
            if(k.yKey.wasPressedThisFrame && journal) time.Later(24);
            if(k.tKey.wasPressedThisFrame) time.Later(1);
            if(here==null) menu=false;
            else if(k.cKey.wasPressedThisFrame) { menu=!menu; journal=false; }
            if(k.hKey.wasPressedThisFrame && !menu)
            {
                Locate(); notice=time.Session.Carry(here?.Id);
            }
            if(k.gKey.wasPressedThisFrame && !menu && here?.Id!=LandSession.City)
            {
                Locate();
                if(time.Session.DrainField(here?.Id)) { time.Sync(); notice="Four hours spent draining fields."; }
                else notice="No flooded fields here.";
            }
        }
        void Locate() => here=world.Map.PlaceAt(world.True(walker.At),1.4f);

        void ToggleTrial()
        {
            if(original==null)
            {
                original=time.Session;
                originalPosition=world.True(walker.At); originalRotation=walker.Look;
                originalFlying=walker.flying;
                time.Bind(LandSession.FloodTrial(folder,graph));
                var p=world.Map.Places[LandSession.Village].At-world.Origin;
                p.y=world.Ground(p)+walker.clearance; walker.flying=false; walker.Put(p,walker.Look);
                notice="Flood trial. T advances an hour, Y advances a day.";
            }
            else
            {
                time.Bind(original); original=null;
                walker.flying=originalFlying; walker.Put(originalPosition-world.Origin,originalRotation); notice="Returned to the main estate.";
            }
            Locate(); journal=true; menu=false; newsScroll=Vector2.zero;
        }

        void Store(bool load)
        {
            try
            {
                if(load)
                {
                    if(!System.IO.File.Exists(FileName)) { notice="No land save yet."; return; }
                    Restore(FileName,"Estate restored.");
                }
                else
                {
                    Mark(time.Session);
                    time.Session.Save(FileName);
                    notice="Estate saved.";
                }
            }
            catch(System.Exception e) { notice="Save or load failed. See console."; Debug.LogException(e); }
        }
        /// <summary>Notes where the player stands. Under the ground that is the door they came in by.</summary>
        public void Mark(LandSession session)
        {
            var game=Adventure.Current; var p=game!=null && game.Inside!=null ? game.Outside+Vector3.up*walker.clearance : world.True(walker.At); var look=walker.Look;
            session.X=p.x; session.Y=p.y; session.Z=p.z; session.Yaw=look.eulerAngles.y; session.Pitch=Mathf.DeltaAngle(0,look.eulerAngles.x);
        }
        public void Restore(string file,string said)
        {
            var saved=LandSession.Load(file); if(Adventure.Current!=null) Adventure.Current.Leave(false);
            time.Bind(saved); var p=new Vector3(saved.X,saved.Y,saved.Z)-world.Origin; p.y=Mathf.Max(p.y,world.Ground(p)+walker.clearance);
            walker.Put(p,Quaternion.Euler(saved.Pitch,saved.Yaw,0)); Locate(); menu=false; notice=said;
        }
        public bool Board(string from,string to)
        {
            if(Road!=null || time.Session==null || from==to) return false;
            Locate();
            if(here?.Id!=from || !world.Map.Places.ContainsKey(to)) return false;
            var road=world.Map.Route(from,to);
            if(road==null || road.Length<=0) return false;
            ride=new RidePlan(road.Length,kmPerHour,hoursPerDay,nightHours);
            departed=time.Session.Town.Now; beforeDelivered=time.Session.Delivered;
            normalRate=time.Rate; wasRunning=time.running; time.running=false;
            Road=road; Along=rest=yaw=0; pitch=4; Bound=world.Map.Places[to];
            menu=false; walker.enabled=false; world.Riding=this; charged=0;
            if(model==null && EstateArt.Get!=null && EstateArt.Get.Find("Carriage")!=null) model=Instantiate(EstateArt.Get.Find("Carriage"),transform).transform;
            if(model!=null) model.gameObject.SetActive(true);
            started=Time.realtimeSinceStartupAsDouble; Place(); return true;
        }
        public void GetOff()
        {
            if(Road==null) return;
            int passed=time.Session.Town.Now-departed;
            notice=$"Trip took {passed/60} h {passed%60} min. Estate delivered {time.Session.Delivered-beforeDelivered} rations.";
            float rideLength=Road.Length;
            Road=null; world.Riding=null; time.Rate=normalRate; time.running=wasRunning;
            var p=walker.transform.position; p.y=world.Footing(p)+walker.clearance;
            walker.enabled=true; walker.flying=false; walker.Put(p,Quaternion.Euler(10,walker.transform.eulerAngles.y,0)); Locate();
            if(model!=null) model.gameObject.SetActive(false);
            if(Along>=rideLength) { if(Bound.Id==LandSession.City) LivingTown.Current?.Arrive(); else LivingTown.Current?.Visit(Bound.Id); Locate(); }
        }
        void Ride()
        {
            double elapsed=Time.realtimeSinceStartupAsDouble-started;
            double hours=ride.Sample(elapsed,out var metres,out var remaining);
            long target=(long)System.Math.Round(hours*3600000000d);
            time.Session.AdvanceMicros(target-charged);
            charged=target; time.Sync(); Along=(float)metres; rest=(float)remaining;
            // Ground() samples the far map while detailed tiles are streaming.
            var m = Mouse.current; if (m != null && m.rightButton.isPressed) { var d = m.delta.ReadValue() * .12f; yaw += d.x; pitch = Mathf.Clamp(pitch - d.y, -80, 80); }
            Place(); if (elapsed >= RidePlan.Seconds) GetOff();
        }
        void Place()
        {
            Along = Mathf.Min(Along, Road.Length); float reach = 70;
            Vector3 a = LandMap.On(Road, Mathf.Max(0, Along - reach * .4f)), b = LandMap.On(Road, Mathf.Min(Road.Length, Along + reach)), at = LandMap.On(Road, Along); at.y = (a.y + b.y + at.y * 2) / 4;
            var way = b - a; way.y *= .6f; if (way.sqrMagnitude < 1) way = walker.transform.forward; var face = Quaternion.LookRotation(way); var local = at - world.Origin; float ground = world.Footing(local); if (ground > local.y || world.Detailed(local)) local.y = ground + .08f;
            if (model != null) model.SetPositionAndRotation(local, face);
            walker.transform.position = local + Vector3.up * seatHeight; var turn = Quaternion.Euler(pitch, face.eulerAngles.y + yaw, 0);
            walker.transform.rotation = Road != null && Along > 0 ? Quaternion.Slerp(walker.transform.rotation, turn, 1 - Mathf.Exp(-5 * Time.deltaTime)) : turn;
        }

        static string Hours(float h) => Mathf.FloorToInt(h) + " h " + Mathf.FloorToInt(h % 1 * 60).ToString("00") + " min";
        void OnGUI()
        {
            if (world == null || world.Map == null || time.Session==null) return; float s = Mathf.Min(Mathf.Max(1, Screen.height / 900f),Screen.width/540f,Screen.height/480f); GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1)); float w = Screen.width / s, h = Screen.height / s;
            string place=Road!=null ? "To "+Bound.Name : here?.Name ?? "Open country";
            bool panel=TownHud.Shown && Road==null;
            if(!panel) { GUI.Box(new Rect(12,12,300,64),"");
            GUI.Label(new Rect(24, 18, 280, 24), "Day " + time.day + ", " + time.Clock + "     " + place);
            GUI.Label(new Rect(24, 42, 280, 24), Road==null ? "Clock "+time.Rate.ToString("0")+"x    T +1h    F5 save    F9 load" : "Travelling at "+(ride.Hours*360).ToString("0")+"x"); }
            if (Road != null)
            {
                float left = (Road.Length - Along) / 1000; GUI.Box(new Rect(w / 2 - 230, h - 104, 460, 88), "");
                GUI.Label(new Rect(w / 2 - 215, h - 98, 430, 24), rest > 0 ? "The horses rest for the night. " + Hours(rest) + " until morning" : "Riding to " + Bound.Name + ": " + left.ToString("0.0") + " km left, about " + Hours(left / kmPerHour) + " on the road");
                GUI.HorizontalSlider(new Rect(w / 2 - 215, h - 72, 430, 16), Along, 0, Road.Length);
                GUI.Label(new Rect(w / 2 - 215, h - 50, 210, 28), "Arrival in "+Mathf.CeilToInt(Mathf.Max(0,10-(float)(Time.realtimeSinceStartupAsDouble-started)))+" s");
                if (GUI.Button(new Rect(w / 2 + 5, h - 50, 210, 28), "Get off here (X)")) GetOff(); return;
            }
            if(!menu && (journal || !panel)) EstatePanel(w,h);
            if (here == null || journal) return; if (!menu && panel && here.Id==LandSession.City) return; if (!menu) { GUI.Box(new Rect(w / 2 - 150, h - 52, 300, 32), here.Id==LandSession.City?"C   Carriage      M   Smithy":"C   Ask for a carriage"); return; }
            var list = world.Map.Places.Values.Where(p => p != here && (p.Kind == "city" || p.Kind == "town" || p.Kind == "village")).OrderBy(p => (p.At - here.At).sqrMagnitude).ToList();
            GUI.Box(new Rect(w / 2 - 250, h / 2 - 220, 500, 440), "Where to?"); scroll = GUI.BeginScrollView(new Rect(w / 2 - 240, h / 2 - 190, 480, 400), scroll, new Rect(0, 0, 455, list.Count * 32));
            for (int i = 0; i < list.Count; i++)
            {
                float metres=Length(list[i].Id); if(metres<=0) continue;
                float km=metres/1000;
                var plan=new RidePlan(metres,kmPerHour,hoursPerDay,nightHours);
                if (GUI.Button(new Rect(0, i * 32, 455, 28), list[i].Name + "     " + km.ToString("0") + " km     world time " + Hours((float)plan.Hours) + "     you wait " + RidePlan.Seconds + " s")) { Board(here.Id, list[i].Id); break; }
            }
            GUI.EndScrollView();
        }
        void EstatePanel(float w,float h)
        {
            var session=time.Session;
            var town=session.Town;
            var region=town.EstateRegion;
            float width=Mathf.Min(510,w-24);
            GUI.Box(new Rect(12,80,width,144),"");
            GUILayout.BeginArea(new Rect(24,86,width-24,134));
            string summary=original==null?"O   Estate records    F8   Trial":"TRIAL    F8 return";
            if(here!=null && region.Areas.TryGetValue(here.Id,out var people))
            {
                int locals=town.People.Count(p=>p.Id.StartsWith(here.Id+"-"))+town.Children.Count(c=>c.Died==0 && c.Id.StartsWith(here.Id+"-"));
                summary+="     "+(people.Count(c=>c.Death==0)+locals)+" residents     "+region.Markets[here.Id].Stored+" rations";
            }
            GUILayout.Label(summary);
            GUILayout.Label(session.Network ? session.Contracts+" contracts    "+session.InTransit+" rations moving    "+session.Competing+" contested" : session.Dispatch);
            string job=session.Pack>0 ? "H   Deliver 12 rations in Aldermere" : here?.Id==LandSession.Village ? "H   Collect 12 rations for Aldermere" : "Freight available in Millbrook";
            GUILayout.Label($"{session.Purse} copper     {job}");
            if(here!=null && region.Floods.TryGetValue(here.Id,out var flood) && flood.Lost>flood.Repaired)
                GUILayout.Label($"G   Drain a field (4 h)     {flood.Lost-flood.Repaired} flooded");
            else GUILayout.Label(notice);
            GUILayout.EndArea();
            if(!journal) return;
            float height=Mathf.Max(100,h-242);
            GUI.Box(new Rect(12,228,width,height),"");
            GUILayout.BeginArea(new Rect(24,236,width-24,height-16));
            newsScroll=GUILayout.BeginScrollView(newsScroll);
            DrawReport(session);
            if(here!=null && region.Councils.TryGetValue(here.Id,out var council))
                GUILayout.Label(here.Name+" council    "+council.Last);
            GUILayout.Label("Estate news    "+region.Births+" births    "+region.Deaths+" deaths outside Old Ford");
            for(int i=region.News.Count-1;i>=0;i--) GUILayout.Label(region.News[i]);
            GUILayout.Label("Old Ford");
            for(int i=town.Log.Count-1;i>=Mathf.Max(0,town.Log.Count-12);i--) GUILayout.Label(town.Log[i]);
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        int reportMinute=-1;
        LandSession reportOwner;
        string census,distress;
        void DrawReport(LandSession session)
        {
            var town=session.Town;
            var r=town.EstateRegion;
            if(reportMinute!=town.Now || reportOwner!=session)
            {
                reportMinute=town.Now; reportOwner=session;
                int alive=r.List.Count-r.Deaths+town.People.Count+town.Children.Count-town.LocalDeaths;
                var hungry=r.List.Where(c=>c.Death==0 && c.Hunger>0).ToList();
                census=$"{alive:N0} living     {hungry.Count} hungry outside the detailed households     {session.Carts.Count} drivers away";
                distress=string.Join("   ",hungry.GroupBy(c=>c.Area).OrderByDescending(g=>g.Count()).Take(4)
                    .Select(g=>world.Map.Places[g.Key].Name+" "+g.Count()));
            }
            GUILayout.Label(original==null?"F8   Try a separate Millbrook flood     Y   Advance a day":"F8   Return to main estate     Y   Advance a day     Saving off");
            GUILayout.Label("Seed "+r.Seed+"    "+census);
            GUILayout.Label($"Reserve {r.Reserve:N0} rations    Family gifts {session.FamilyGifts}    Neighbour gifts {session.Shared}");
            GUILayout.Label($"Hauls refused    Care {session.CareRefusals:N0}    Risk {session.RiskRefusals:N0}");
            if(distress!="") GUILayout.Label("Hunger     "+distress);
            GUILayout.Label($"{session.Trips} arrivals    {session.Raids} raids    {session.Patrols} watches    {session.Shared} gifts");
            GUILayout.Label($"{session.Delivered+session.HandDelivered} rations delivered    {session.ReliefRuns} relief trips");
            if(here!=null)
            {
                string id=here.Id;
                GUILayout.Label($"{here.Name}    Meal {r.LocalPrice(id)} copper    {session.Carts.Where(c=>c.To==id).Sum(c=>c.Load)} rations inbound");
                if(session.Blocked(id)) GUILayout.Label("Road closed until "+Aldermere.Town.World.Stamp(session.Closures[id]));
                foreach(var wagon in session.Carts.Where(c=>c.To==id && !c.Returning).OrderBy(c=>c.Due).Take(2))
                    GUILayout.Label(r.Residents[wagon.Driver].Name+" from "+world.Map.Places[wagon.From].Name+"    "+wagon.Load+" rations in "+(wagon.Due-town.Now)+" min");
                foreach(var c in r.Areas[id].Where(c=>c.Death==0 && c.Diary.Count>0).OrderByDescending(c=>c.Hunger).Take(4))
                    GUILayout.Label(c.Name+"    "+c.Diary.Last());
            }
            GUILayout.Label("Incidents and responses");
            for(int i=session.Incidents.Count-1;i>=Mathf.Max(0,session.Incidents.Count-8);i--) GUILayout.Label(session.Incidents[i]);
            GUILayout.Label("Freight ledger");
            for(int i=session.Bulletin.Count-1;i>=Mathf.Max(0,session.Bulletin.Count-6);i--) GUILayout.Label(session.Bulletin[i]);
        }

        string measuredFrom; readonly System.Collections.Generic.Dictionary<string, float> lengths = new System.Collections.Generic.Dictionary<string, float>();
        float Length(string to) { if (measuredFrom != here.Id) { measuredFrom = here.Id; lengths.Clear(); } if (!lengths.TryGetValue(to, out float v)) lengths[to] = v = world.Map.Route(here.Id, to)?.Length ?? 0; return v; }
    }
}
