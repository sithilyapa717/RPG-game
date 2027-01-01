using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    // Only the nearest houses need their furniture, collision and working door.
    public static class HouseMaker
    {
        public static GameObject Build(Transform parent,string name,Kit kit,Material paint,Material clear=null)
        {
            var g=new GameObject(name);
            g.transform.SetParent(parent,false);
            g.AddComponent<MeshFilter>().sharedMesh=kit.Bake(name);
            var skin=g.AddComponent<MeshRenderer>(); var art=EstateArt.Get; skin.sharedMaterials=kit.Skins(paint,art && art.glass?art.glass:paint,clear?clear:art?art.clear:null);
            foreach(var box in kit.Colliders)
            {
                // Sloping things such as stairs need a collider of their own that slopes with them.
                var euler=box.turn.eulerAngles; bool square=Straight(euler.x) && Straight(euler.y) && Straight(euler.z);
                if(!square)
                {
                    var slope=new GameObject("Slope"); slope.transform.SetParent(g.transform,false); slope.transform.localPosition=box.at; slope.transform.localRotation=box.turn; slope.layer=g.layer; slope.AddComponent<BoxCollider>().size=box.size; continue;
                }
                var c=g.AddComponent<BoxCollider>();
                c.center=box.at;
                var d=box.turn*box.size;
                c.size=new Vector3(Mathf.Abs(d.x),Mathf.Abs(d.y),Mathf.Abs(d.z));
            }
            return g;
        }
        /// Which candles this house keeps, from the same choice its closed front uses.
        public static int Candle(TownPlan.Site site)=>NightGlass.Kind(Seed(site.Id)+(int)(Aldermere.Town.House.DoorAt(Plan(site.Model),site.Id)*20));
        public static void Release(GameObject root)
        {
            if(!root) return;
            foreach(var f in root.GetComponentsInChildren<MeshFilter>(true)) Object.Destroy(f.sharedMesh);
            root.SetActive(false);
            Object.Destroy(root);
        }
        static bool Straight(float angle) { float a=Mathf.Repeat(angle,90); return a<1 || a>89; }

        // ---------- what a kind of house looks like ----------
        // The city's joined houses are RowA to RowH, with a digit for the colours of their district. Country houses have a small letter in the drawing code.
        public static char Letter(string style)
        {
            switch(Aldermere.Town.House.Kind(Plan(style)))
            {
                case "RowA": return 'A'; case "RowB": return 'B'; case "RowC": return 'C'; case "RowD": return 'D'; case "RowE": return 'E'; case "RowF": return 'F'; case "RowG": return 'G'; case "RowH": return 'H';
                case "Cottage": return 'a'; case "StoneCottage": return 'b'; case "HouseA": return 'c'; case "HouseB": return 'd'; case "HouseC": return 'e'; case "HouseD": return 'f'; case "HouseE": return 'g'; case "HouseF": return 'h'; default: return 'i';
            }
        }
        public static int District(string style) { style=Plan(style); char c=string.IsNullOrEmpty(style)?'1':style[style.Length-1]; return c>='1' && c<='9'?c-'0':1; }
        public static int Seed(string site) { uint h=2166136261u; foreach(char c in site) h=unchecked((h^c)*16777619u); return (int)((h^h>>15)%64); }
        // A house being replaced is written "old>new". Until it is gone the old one stands there.
        static string Plan(string model) { int cut=model==null?-1:model.IndexOf('>'); return cut>0?model.Substring(0,cut):model; }
        public static bool Known(string model) => !string.IsNullOrEmpty(model) && Aldermere.Town.House.Sizes.ContainsKey(Aldermere.Town.House.Kind(Plan(model)));
        static Fronts.Spec Spec(TownPlan.Site site,string model,int storeys,float side,bool open)
        {
            model=Plan(model); var size=Aldermere.Town.House.Sizes[Aldermere.Town.House.Kind(model)];
            return new Fronts.Spec{Kind=Letter(model),District=District(model),Hx=size[0]/100f,Hz=size[1]/100f,DoorX=Aldermere.Town.House.DoorAt(model,site.Id),Side=side,Storeys=Mathf.Clamp(storeys,1,5),Seed=Seed(site.Id),Open=open,LeftEnd=(site.Ends&1)!=0,RightEnd=(site.Ends&2)!=0};
        }
        /// The plain shape of a house with this many storeys, for drawing a town from far away.
        public static Mesh Plain(TownPlan.Site site,string model,int storeys,float side)
        {
            var k=new Kit(); bool was=Kit.Plain; Kit.Plain=true; try { Fronts.Draw(k,Spec(site,model,storeys,side,false)); } finally { Kit.Plain=was; } return k.Bake("Far "+model);
        }
        /// Gives a house that stands in the town its own front and the right number of storeys. Its place, its name and everything else on it stay as they are.
        public static void Cloak(GameObject g,TownPlan.Site site,string model,int storeys,float side)
        {
            if(!g || site==null || !Known(model)) return; model=Plan(model); var skin=g.GetComponent<HouseSkin>(); if(!skin) { var lod=g.GetComponent<LODGroup>(); if(lod) Object.Destroy(lod); var far=g.transform.Find("Far"); if(far) Object.Destroy(far.gameObject); skin=g.AddComponent<HouseSkin>(); }
            skin.Set(site,model,storeys,side); var size=Aldermere.Town.House.Sizes[Aldermere.Town.House.Kind(model)]; float x=size[0]/100f,z=size[1]/100f;
            BoxCollider body=null; foreach(var b in g.GetComponents<BoxCollider>()) if(b.size.y>2) body=b; if(!body) body=g.AddComponent<BoxCollider>(); float h=FlatPlan.Base+FlatPlan.Height*storeys; body.center=new Vector3(0,h/2,0); body.size=new Vector3(2*x,h,2*z);
        }

        // ---------- the house you walk into ----------
        /// Walls, floors, stairs and roof of the open house. The rooms are furnished one floor at a time by Rooms.
        public static Kit House(TownPlan.Site site,string model,int storeys,float side)
        {
            float x=site.Hx,z=site.Hz; const float h=FlatPlan.Height,slab=FlatPlan.Slab; var k=new Kit{Panes=true,Carve=true}; Fronts.Draw(k,Spec(site,model,storeys,side,true)); var f=new FlatPlan(site,"",0,0,storeys,side); float ix=x-.2f,iz=z-.2f;
            for(int i=0;i<12;i++) k.Box(-ix+(i+.5f)*ix/6,FlatPlan.Base+.004f,0,ix/6-.015f,.02f,2*iz,i%3==0?Kit.Oak:Kit.Plank);
            for(int n=1;n<storeys;n++)
            {
                float y=FlatPlan.Base+h*n-slab/2,edge=f.StairEdge; float main=(edge-(-side*ix))*side; // boards everywhere except over the staircase
                Boards(k,(-side*ix+edge)/2,y,0,main,2*iz); Boards(k,f.StairX,y,(f.HoleFront+iz)/2,f.StairWide,iz-f.HoleFront); Boards(k,f.StairX,y,(f.StairTop-iz)/2,f.StairWide,f.StairTop+iz);
                for(int i=-1;i<=1;i++) k.Box(-side*x*.2f+i*x*.55f,y-slab/2-.07f,0,.16f,.16f,2*iz,Kit.Timber);
                using(k.In(new Vector3(0,FlatPlan.Base+h*(n-1),0))) Flight(k,f);
                using(k.In(new Vector3(0,FlatPlan.Base+h*n,0))) Railing(k,f,n==storeys-1);
            }
            return k;
        }
        static void Boards(Kit k,float x,float y,float z,float wide,float deep) { if(wide<.02f || deep<.02f) return; k.Wall(x,y,z,wide,FlatPlan.Slab,deep,Kit.Plank); int n=Mathf.Max(1,Mathf.RoundToInt(wide/.6f)); for(int i=1;i<n;i++) k.Box(x-wide/2+wide*i/n,y+FlatPlan.Slab/2+.002f,z,.02f,.008f,deep,Kit.Wood); }
        // A straight flight of steps up to the next floor, with a smooth slope under your feet.
        static void Flight(Kit k,FlatPlan f)
        {
            float w=f.StairWide; const int n=FlatPlan.Steps; float rise=FlatPlan.Height/n,tread=f.Run/n,x=f.StairX;
            for(int i=0;i<n;i++) { float top=rise*(i+1),mid=f.StairFoot-tread*(i+.5f); k.Box(x,top-.03f,mid,w,.06f,tread+.03f,Kit.Plank); k.Box(x,top-rise/2-.03f,mid+tread/2-.015f,w-.04f,rise-.02f,.03f,Kit.Oak); }
            foreach(int e in new[]{-1,1}) k.Beam(new Vector3(x+e*(w/2-.03f),-.02f,f.StairFoot+.02f),new Vector3(x+e*(w/2-.03f),FlatPlan.Height-.16f,f.StairTop+.02f),.07f,Kit.Timber,.26f);
            float inner=f.StairEdge+f.Side*.03f; var low=new Vector3(inner,.95f,f.StairFoot); var high=new Vector3(inner,FlatPlan.Height+.95f,f.StairTop); k.Beam(low,high,.07f,Kit.Oak,.07f); for(int i=0;i<=6;i++) { float t=i/6f,z=Mathf.Lerp(f.StairFoot-.04f,f.StairTop+.04f,t),y=FlatPlan.Height*t; if(y+.95f<FlatPlan.Height+.9f || i==6) k.Box(inner,y+.47f,z,.06f,.96f,.06f,Kit.Timber); }
            float slope=Mathf.Atan2(FlatPlan.Height,f.Run)*Mathf.Rad2Deg,length=Mathf.Sqrt(FlatPlan.Height*FlatPlan.Height+f.Run*f.Run); var q=Quaternion.Euler(slope,0,0); var centre=new Vector3(x,FlatPlan.Height/2,(f.StairFoot+f.StairTop)/2)-q*Vector3.up*.08f; k.Solid(centre.x,centre.y,centre.z,w,.16f,length,q);
        }
        static void Railing(Kit k,FlatPlan f,bool last)
        {
            float x=f.StairEdge,from=f.HoleFront,to=f.StairTop+.34f,mid=(from+to)/2; k.Box(x,.96f,mid,.08f,.07f,from-to,Kit.Oak); k.Solid(x,.5f,mid,.08f,1,from-to); int n=Mathf.Max(2,Mathf.RoundToInt((from-to)/.42f)); for(int i=0;i<=n;i++) k.Box(x,.48f,Mathf.Lerp(to,from,i/(float)n),i==0 || i==n?.1f:.05f,.96f,i==0 || i==n?.1f:.05f,Kit.Timber);
            if(!last) return; k.Box(f.StairX,.96f,from,f.StairWide,.07f,.08f,Kit.Oak); k.Solid(f.StairX,.5f,from,f.StairWide,1,.08f); for(int i=1;i<3;i++) k.Box(x+f.Side*f.StairWide*i/3,.48f,from,.05f,.96f,.05f,Kit.Timber);
        }

        /// The furniture of one household on one of its floors.
        public static Kit Rooms(FlatPlan f,int floor)
        {
            var k=new Kit(); float x=f.House.Hx,z=f.House.Hz,s=f.Side,p=f.Partition; int cloth=new[]{Kit.Rust,Kit.Green,Kit.Teal,Kit.Plum,Kit.Navy}[f.Style%5]; bool living=floor==f.Floor,beds=floor==f.Top; var people=f.Members; const float h=FlatPlan.Height;
            using(k.In(new Vector3(0,FlatPlan.Base+h*floor,0)))
            {
                using(k.In(new Vector3(0,0,p))) k.Side(2*x-.4f,h-FlatPlan.Slab,.11f,Kit.Oak,new Kit.Gap(0,0,2.1f,1.3f)); foreach(int e in new[]{-1,1}) k.Box(e*.69f,1.05f,p,.1f,2.1f,.16f,Kit.Timber); k.Box(0,2.15f,p,1.5f,.12f,.16f,Kit.Timber);
                for(int i=0;i<Mathf.Min(people.Count,f.Places);i++) if(floor==f.BedFloor(i))
                {
                    float bx=f.BedX(i),y=f.BedY(i),bz=f.BedAt(i); bool small=people[i].Age<3; if(i>=f.Beds) { k.Box(bx,.08f,bz,.8f,.14f,1.8f,Kit.Straw); k.Box(bx,.17f,bz+.2f,.82f,.05f,1.3f,cloth); k.Box(bx,.2f,bz-.65f,.5f,.1f,.32f,Kit.White); continue; }
                    k.Wall(bx,y-.14f,bz,.94f,.18f,1.88f,Kit.Oak); k.Box(bx,y,bz,.9f,.12f,1.84f,Kit.Cream); k.Box(bx,y+.07f,bz+.23f,.91f,.08f,1.28f,small?Kit.White:cloth); k.Box(bx,y+.12f,bz-.65f,.62f,.14f,.34f,Kit.White); k.Box(bx,y+.16f,bz-.93f,.94f,.5f,.05f,Kit.Wood);
                    if(small) foreach(int e in new[]{-1,1}) k.Box(bx+e*.45f,y+.2f,bz,.04f,.3f,1.84f,Kit.Light);
                    foreach(int a in new[]{-1,1}) foreach(int b in new[]{-1,1}) k.Box(bx+a*.43f,y/2,bz+b*.88f,.07f,y,.07f,Kit.Timber); if(i>=f.Columns) for(int r=0;r<3;r++) k.Box(bx,.5f+r*.36f,bz+.95f,.5f,.04f,.05f,Kit.Wood); // a short ladder to the upper bunk
                }
                if(!beds) { for(int i=0;i<3;i++) k.Barrel(-(x-.62f)+i*.72f,0,-z+.62f,.3f,.85f); for(int i=0;i<4;i++) k.Sack(x-.6f-i%2*.6f,0,-z+.6f+i/2*.6f,i%2==0?Kit.Sand:Kit.Straw); k.Box(x*.45f,1.5f,-z+.42f,x*.8f,.06f,.36f,Kit.Plank); for(int i=0;i<4;i++) k.Tube(x*.45f-x*.3f+i*x*.2f,1.66f,-z+.42f,.1f,.24f,i%2==0?Kit.Clay:Kit.Sand); }
                if(living) Kitchen(k,f,cloth); else Upstairs(k,f,cloth);
                k.Box(0,.03f,f.Landing+1.05f,1.5f,.02f,1.9f,cloth); k.Box(0,.042f,f.Landing+1.05f,1.34f,.015f,1.74f,Kit.Sand);
                k.Beam(new Vector3(0,h-.2f,f.Landing+1),new Vector3(0,2.25f,f.Landing+1),.035f,Kit.Iron); k.Tube(0,2.2f,f.Landing+1,.2f,.07f,Kit.Brass); k.Glow=true; k.Tube(0,2.1f,f.Landing+1,.14f,.16f,Kit.Lit); k.Glow=false;
                for(int i=0;i<4;i++) { k.Box(s*(.86f+i*.2f),1.62f,p+.08f,.03f,.03f,.1f,Kit.Iron); if(i<people.Count) k.Box(s*(.86f+i*.2f),1.32f,p+.1f,.17f,.56f,.07f,new[]{cloth,Kit.Brown,Kit.Navy,Kit.Rust}[i]); } // coats by the door
                if(people.Any(m=>m.Age<11)) { k.Ball(.62f*s,.12f,f.Landing+.5f,.2f,.2f,.2f,Kit.Red); k.Box(-.66f*s,.08f,f.Landing+1.3f,.12f,.12f,.12f,Kit.Gold); k.Box(-.62f*s,.08f,f.Landing+1.5f,.12f,.12f,.12f,Kit.Teal); }
            }
            return k;
        }
        static void Kitchen(Kit k,FlatPlan f,int cloth)
        {
            float x=f.House.Hx,z=f.House.Hz,s=f.Side,tx=f.TableX,tz=f.TableZ,w=f.TableWidth,d=f.TableDepth; var people=f.Members;
            k.Box(tx,.77f,tz,w,.09f,d,Kit.Plank); k.Solid(tx,.4f,tz,w,.8f,d); foreach(int a in new[]{-1,1}) foreach(int b in new[]{-1,1}) k.Box(tx+a*w*.42f,.37f,tz+b*d*.38f,.07f,.74f,.07f,Kit.Timber);
            for(int i=0;i<2;i++) { float cx=f.ChairX(i),cz=f.ChairZ; k.Box(cx,.44f,cz,.4f,.06f,.38f,Kit.Wood); foreach(int a in new[]{-1,1}) foreach(int b in new[]{-1,1}) k.Box(cx+a*.16f,.21f,cz+b*.15f,.05f,.42f,.05f,Kit.Wood); k.Box(cx,.75f,cz+.18f,.4f,.5f,.05f,Kit.Oak); k.Tube(cx,.83f,tz,.13f,.04f,Kit.Cream); }
            int food=people.Sum(m=>m.Food); for(int i=0;i<Mathf.Min(4,food/4+1);i++) k.Ball(tx-w*.3f+i*w*.2f,.87f,tz-d*.2f,.18f,.13f,.15f,i%2==0?Kit.Straw:Kit.Red); // bread and apples
            float hx=f.HearthX,hz=f.HearthZ; k.Solid(hx,.41f,hz,.74f,.82f,1.76f); k.Box(hx-s*.27f,.41f,hz,.2f,.82f,1.76f,Kit.Brick); foreach(int e in new[]{-1,1}) k.Box(hx,.41f,hz+e*.69f,.74f,.82f,.38f,Kit.Brick); k.Box(hx,.05f,hz,.74f,.1f,1.02f,Kit.Brick); k.Box(hx,.745f,hz,.74f,.15f,1.02f,Kit.Brick); k.Box(hx,.84f,hz,.8f,.08f,1.8f,Kit.StoneDark); k.Box(hx-s*.155f,.385f,hz,.03f,.57f,1,Kit.Soot); k.Box(hx,1.75f,hz,.62f,1.85f,.8f,Kit.Brick);
            using(k.In(new Vector3(hx+s*.1f,.1f,hz),s*90)) Fires.Hearth(k,0,0,0,.84f,.4f,.5f,(int)(f.House.Hx*7)+f.Floor);
            k.Tube(hx+s*.05f,1.02f,hz-.62f,.2f,.28f,Kit.Iron); k.Tube(hx+s*.05f,1.17f,hz-.62f,.17f,.02f,Kit.Rust); k.Tube(hx,.98f,hz+.62f,.13f,.2f,Kit.Clay);
            float ax=f.WashX,az=f.WashZ; k.Tube(ax,.29f,az,.34f,.56f,Kit.Plank); k.Tube(ax,.55f,az,.355f,.06f,Kit.Iron); k.Glow=false; k.Tube(ax,.59f,az,.29f,.02f,Kit.Ice); k.Solid(ax,.3f,az,.64f,.6f,.64f); k.Box(ax-s*.3f,1.5f,az,.04f,.46f,.4f,Kit.Ice); k.Box(ax-s*.32f,1.5f,az,.04f,.56f,.5f,Kit.Oak);
            // The shelf fills and empties with the food the family really has.
            float px=f.PantryX,pz=f.PantryZ,pw=f.PantryWide; k.Solid(px,.8f,pz,pw,1.6f,.28f); for(int i=0;i<4;i++) k.Box(px,.18f+i*.46f,pz,pw,.05f,.28f,Kit.Plank); foreach(int e in new[]{-1,1}) k.Box(px+e*pw*.5f,.82f,pz,.05f,1.64f,.28f,Kit.Timber);
            int jars=Mathf.Clamp(food,0,12); for(int i=0;i<jars;i++) { float jx=px-pw*.36f+i%4*pw*.24f,y=.21f+i/4*.46f; if(i%3==0) k.Ball(jx,y+.09f,pz,.17f,.15f,.17f,Kit.Straw); else k.Tube(jx,y+.12f,pz,.065f,.22f,i%3==1?Kit.Clay:Kit.Green); }
            if(f.Deep) Bench(k,f,cloth);
            if(f.Stairs && f.Floor==0) { k.Crate(f.StairX,0,f.StairTop+.42f,.55f); k.Barrel(f.StairX,0,f.StairTop+1.05f,.27f,.7f); } else if(f.Stairs) { } else if(f.Style%2==0) k.Crate(s*(x-.55f),0,z-.6f,.56f); else k.Barrel(s*(x-.55f),0,z-.6f,.29f,.6f); // never in the opening of a staircase
            if(people.Any(m=>m.Age>=65)) { float ex=-s*(x-1.42f),ez=f.WashZ+.95f; if(ez<f.HearthZ-1.2f) { k.Box(ex,.42f,ez,.52f,.1f,.5f,cloth); k.Box(ex,.8f,ez-.24f,.54f,.85f,.08f,Kit.Wood); k.Box(ex,.2f,ez,.5f,.36f,.46f,Kit.Timber); } }
            string job=people.Where(m=>m.Age>=18).Select(m=>m.Job).FirstOrDefault(j=>j=="weaver" || j=="clerk" || j=="smith" || j=="farmer" || j=="healer" || j=="guard"); float gx=tx+w*.28f*s; // the tools of somebody's trade
            if(job=="weaver") for(int i=-1;i<=1;i++) k.Tube(gx+i*.13f,.93f,tz,.055f,.22f,i==0?Kit.Teal:cloth); else if(job=="clerk") { k.Box(gx,.84f,tz,.24f,.05f,.2f,Kit.Brown); k.Box(gx,.87f,tz,.22f,.02f,.18f,Kit.White); } else if(job=="smith") { k.Box(gx,.86f,tz,.3f,.05f,.05f,Kit.Wood); k.Box(gx+.14f,.87f,tz,.09f,.09f,.18f,Kit.Iron); }
            else if(job=="healer") for(int i=0;i<3;i++) k.Tube(gx-.12f+i*.12f,.9f,tz,.04f,.17f,i==1?Kit.Green:Kit.Ice); else if(job=="guard") k.Beam(new Vector3(-s*.95f,0,f.Partition+.12f),new Vector3(-s*.95f,2,f.Partition+.08f),.04f,Kit.Wood); else if(job=="farmer") { k.Beam(new Vector3(-s*.72f,0,f.Partition+.14f),new Vector3(-s*.72f,1.7f,f.Partition+.09f),.04f,Kit.Wood); k.Box(-s*.72f,1.72f,f.Partition+.12f,.34f,.05f,.06f,Kit.Iron); }
        }
        // The work place by the front window: a loom, a shoemaker's last, a scribe's desk or a counter, whatever this family lives by.
        static void Bench(Kit k,FlatPlan f,int cloth)
        {
            float s=f.Side; string job=f.Members.Where(m=>m.Age>=16).Select(m=>m.Job).FirstOrDefault(j=>!string.IsNullOrEmpty(j))??""; using(k.In(new Vector3(f.BenchX,0,f.BenchZ),-90*s))
            {
                // Here x runs along the wall and z points into the room.
                k.Solid(0,.45f,0,1.5f,.9f,.6f); if(job=="weaver")
                {
                    foreach(int e in new[]{-1,1}) { k.Box(e*.68f,.75f,-.1f,.08f,1.5f,.1f,Kit.Oak); k.Box(e*.68f,.55f,.1f,.08f,.08f,.5f,Kit.Oak); } k.Box(0,1.46f,-.1f,1.44f,.09f,.12f,Kit.Oak); k.Box(0,.6f,.22f,1.36f,.12f,.12f,Kit.Wood); for(int i=0;i<13;i++) k.Beam(new Vector3(-.6f+i*.1f,1.4f,-.08f),new Vector3(-.6f+i*.1f,.66f,.2f),.014f,i%3==0?cloth:Kit.Cream); k.Box(0,.72f,.17f,1.24f,.2f,.03f,cloth,Quaternion.Euler(-20,0,0)); return;
                }
                k.Box(0,.84f,0,1.5f,.07f,.6f,Kit.Plank); foreach(int e in new[]{-1,1}) { k.Box(e*.68f,.41f,-.2f,.08f,.8f,.08f,Kit.Timber); k.Box(e*.68f,.41f,.2f,.08f,.8f,.08f,Kit.Timber); } k.Box(0,.24f,0,1.36f,.05f,.46f,Kit.Oak);
                if(job=="clerk") { for(int i=0;i<4;i++) k.Box(-.5f+i*.07f,.99f,-.12f,.05f,.24f,.18f,new[]{Kit.Rust,Kit.Navy,Kit.Brown,Kit.Green}[i]); k.Box(.2f,.885f,.05f,.34f,.02f,.26f,Kit.White); k.Tube(.52f,.92f,0,.04f,.08f,Kit.Ink); }
                else if(job=="smith" || job=="carpenter" || job=="woodworker" || job=="builder") { k.Box(-.3f,.9f,0,.5f,.05f,.06f,Kit.Wood); k.Box(-.52f,.92f,0,.1f,.1f,.2f,Kit.Iron); k.Box(.35f,.93f,-.05f,.18f,.12f,.3f,Kit.Steel); for(int i=0;i<4;i++) k.Box(-.5f+i*.3f,.3f,0,.2f,.09f,.4f,i%2==0?Kit.Light:Kit.Oak); }
                else if(job=="healer") for(int i=0;i<6;i++) k.Tube(-.55f+i*.2f,.96f,-.12f,.05f,.17f,new[]{Kit.Green,Kit.Ice,Kit.Clay}[i%3]);
                else if(job=="cook" || job=="baker" || job=="merchant" || job=="trader") { k.Tube(-.45f,.95f,0,.16f,.15f,Kit.Clay,8,.2f); for(int i=0;i<3;i++) k.Ball(0.02f+i*.2f,.94f,-.05f,.17f,.13f,.16f,i==1?Kit.Straw:Kit.Gold); k.Sack(.4f,.27f,0,Kit.Sand); }
                else { k.Tube(-.4f,.95f,-.05f,.14f,.14f,Kit.Straw,8,.18f); k.Box(.05f,.9f,.02f,.42f,.05f,.3f,cloth); k.Tube(.5f,.93f,-.05f,.05f,.12f,Kit.Clay); k.Box(-.3f,.36f,0,.42f,.2f,.34f,Kit.Straw); }
            }
        }
        static void Upstairs(Kit k,FlatPlan f,int cloth)
        {
            float x=f.House.Hx,z=f.House.Hz,s=f.Side; float cx=-s*(x-.6f),cz=z-1.1f; k.Wall(cx,.28f,cz,.58f,.5f,.96f,Kit.Brown); k.Box(cx,.57f,cz,.62f,.1f,1,Kit.Oak); foreach(int e in new[]{-1,1}) k.Box(cx,.36f,cz+e*.3f,.61f,.54f,.06f,Kit.Iron);
            float wx=-s*(x-.52f),wz=f.Partition+.75f; k.Wall(wx,.95f,wz,.5f,1.9f,1.05f,Kit.Oak); k.Box(wx+s*.26f,.95f,wz,.02f,1.7f,.03f,Kit.Timber); foreach(int e in new[]{-1,1}) k.Ball(wx+s*.28f,.95f,wz+e*.09f,.06f,.06f,.06f,Kit.Brass);
            float t=s*(x-1.75f); if(Mathf.Abs(t)>.95f) { k.Box(t,.42f,z-.55f,.5f,.06f,.36f,Kit.Wood); foreach(int e in new[]{-1,1}) k.Box(t+e*.2f,.2f,z-.55f,.05f,.4f,.3f,Kit.Wood); k.Tube(t,.5f,z-.55f,.05f,.1f,Kit.White); }
            k.Box(-s*(x-.23f),1.6f,.95f,.04f,.5f,.4f,cloth);
        }
    }
}
