using Aldermere.Town;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Aldermere.Land
{
    // No resident component owns state. A small pool displays the nearest live records.
    public sealed class EstateView : MonoBehaviour
    {
        public Carriage carriage;
        const int Limit=96;
        readonly List<Transform> bodies=new List<Transform>();
        readonly List<(float distance,Vector3 position,string name,bool small,int color,string id)> candidates=
            new List<(float,Vector3,string,bool,int,string)>();
        readonly Material[] fabric=new Material[5];
        readonly GameObject[] designs=new GameObject[3];
        readonly Material[] cloth=new Material[4];
        static uint Key(string value) { uint h=2166136261; foreach(char c in value) h=unchecked((h^c)*16777619); return h; }
        readonly Dictionary<string,Vector3> last=new Dictionary<string,Vector3>();
        readonly Color[] colors={new Color(.14f,.38f,.46f),new Color(.43f,.39f,.23f),new Color(.46f,.25f,.37f),
            new Color(.85f,.25f,.11f),new Color(.96f,.64f,.19f)};
        float refresh;
        Vector3 eye;
        Transform nearest;
        string description,personId,inspected;
        LandSession inspecting;
        void Update()
        {
            var key=UnityEngine.InputSystem.Keyboard.current;
            if(key==null || !carriage || carriage.Road!=null) return;
            if(inspecting!=carriage.time.Session) { inspected=null; inspecting=carriage.time.Session; }
            if(key.iKey.wasPressedThisFrame) inspected=inspected==null?personId:null;
        }
        void Start()
        {
            int iDesign=0;
            foreach(var model in new[]{"Villager","VillagerB","VillagerC"})
            {
                var art=Resources.Load<GameObject>("TownArt/"+model);
                if(art) designs[iDesign]=art;
                iDesign++;
            }
            var shader=Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if(!shader) { enabled=false; return; }
            var suffix=new[]{"","Blue","Gold","Red"};
            for(int i=0;i<cloth.Length;i++)
            {
                cloth[i]=new Material(shader){mainTexture=Resources.Load<Texture2D>("TownArt/Palette"+suffix[i]),enableInstancing=true};
                cloth[i].SetFloat("_Smoothness",.12f);
            }
            for(int i=0;i<fabric.Length;i++) fabric[i]=new Material(shader){color=colors[i]};
        }
        void OnDestroy()
        {
            foreach(var body in bodies) if(body) Destroy(body.gameObject);
            foreach(var material in fabric) if(material) Destroy(material);
            foreach(var material in cloth) if(material) Destroy(material);
        }
        Transform Body()
        {
            var t=new GameObject("Resident").transform;
            if(designs[0] && designs[1] && designs[2] && cloth[0])
            {
                foreach(var design in designs) Instantiate(design,t,false).SetActive(false);

                bodies.Add(t); return t;
            }
            foreach(var kind in new[]{PrimitiveType.Capsule,PrimitiveType.Sphere})
            {
                var part=GameObject.CreatePrimitive(kind);
                Destroy(part.GetComponent<Collider>());
                part.transform.SetParent(t,false);
                bool head=kind==PrimitiveType.Sphere;
                part.transform.localPosition=Vector3.up*(head?1.53f:.72f);
                part.transform.localScale=head?Vector3.one*.38f:new Vector3(.46f,.69f,.36f);
                part.GetComponent<Renderer>().sharedMaterial=fabric[1];
            }
            bodies.Add(t); return t;
        }
        void Add(Vector3 at,string label,bool child,int color,string id)
        {
            float dx=eye.x-at.x, dz=eye.z-at.z;
            float dist=dx*dx+dz*dz;
            if(dist<=85*85) candidates.Add((dist,at,label,child,color,id));
        }
        Vector3 CartPosition(Convoy c,LandSession session)
        {
            var map=carriage.world.Map;
            float length=0;
            foreach(var key in c.Legs) length+=map.Roads[key].Length;
            float offset=length*c.Progress(session.Town.Now,session.Second);
            string current=c.From;
            foreach(var key in c.Legs)
            {
                var path=map.Roads[key];
                bool reverse=current!=key;
                if(offset<=path.Length) return LandMap.On(path,reverse?path.Length-offset:offset);
                offset-=path.Length; current=reverse?key:path.To;
            }
            return map.Places[c.To].At;
        }
        // Submit the rest of the outdoor crowd in batches, without creating thousands of GameObjects.
        readonly List<Matrix4x4>[] batches=Enumerable.Range(0,3).Select(_=>new List<Matrix4x4>()).ToArray();
        readonly Matrix4x4[] buffer=new Matrix4x4[500];
        Mesh distantMesh;
        Matrix4x4 meshPose;
        Vector3 lastOrigin;
        // Interpolate successive census samples in true metres. A new
        // resident, clock skip or change of origin never sweeps across town.
        Dictionary<string,Vector3> previous=new Dictionary<string,Vector3>(),current=new Dictionary<string,Vector3>();
        readonly List<(int batch,int index,Vector3 target,Vector3 delta)> gliding=new List<(int,int,Vector3,Vector3)>();
        float sampleTime,interval;
        int revision=-1;
        bool refreshBatches;
        void Background(LandWorld world)
        {
            if(!SystemInfo.supportsInstancing || !designs[0] || !cloth[0]) return;
            if(!distantMesh)
            {
                var part=designs[0].GetComponentInChildren<MeshFilter>();
                if(!part) return;
                distantMesh=part.sharedMesh; meshPose=part.transform.localToWorldMatrix;
                foreach(var m in cloth) m.enableInstancing=true;
            }
            var town=LivingTown.Current;
            int version=town && town.Near ? town.Revision : -1;
            if(refreshBatches || version!=revision || world.Origin!=lastOrigin)
            {
                if(version!=revision)
                {
                    var swap=previous; previous=current; current=swap; current.Clear();
                    interval=Mathf.Clamp(Time.unscaledTime-sampleTime,.025f,.35f);
                    sampleTime=Time.unscaledTime;
                }
                gliding.Clear();
                refreshBatches=false; revision=version; lastOrigin=world.Origin;
                foreach(var batch in batches) batch.Clear();
                void AddProxy(string id,Vector3 at,float yaw,float size,bool city)
                {
                    var pos=at-world.Origin;
                    pos.y=city?town.Surface(pos):world.Ground(pos);
                    int b=(int)(Key(id)%3);
                    var matrix=Matrix4x4.TRS(pos,Quaternion.Euler(0,yaw,0),Vector3.one*size)*meshPose;
                    if(city)
                    {
                        var absolute=pos+world.Origin;
                        if(previous.TryGetValue(id,out var last))
                        {
                            var delta=last-absolute;
                            if(delta.sqrMagnitude>.00001f && delta.sqrMagnitude<4)
                                gliding.Add((b,batches[b].Count,matrix.GetColumn(3),delta));
                        }
                        current[id]=absolute;
                    }
                    batches[b].Add(matrix);
                }
                if(version>=0) foreach(var p in town.Distant)
                    AddProxy(p.Id,p.True,p.Yaw,p.Size,true);
                for(int j=Limit;j<candidates.Count;j++)
                {
                    var p=candidates[j]; AddProxy(p.id,p.position,Key(p.id)%360,p.small ? .66f : 1f,false);
                }
            }
            float remaining=interval>0?Mathf.Clamp01(1-(Time.unscaledTime-sampleTime)/interval):0;
            foreach(var glide in gliding)
            {
                var batch=batches[glide.batch];
                var matrix=batch[glide.index];
                var pos=glide.target+glide.delta*remaining;
                matrix.m03=pos.x;matrix.m13=pos.y;matrix.m23=pos.z;
                batch[glide.index]=matrix;
            }
            for(int b=0;b<batches.Length;b++)
            {
                var batch=batches[b];
                for(int offset=0;offset<batch.Count;offset+=buffer.Length)
                {
                    int count=Mathf.Min(buffer.Length,batch.Count-offset);
                    batch.CopyTo(offset,buffer,0,count);
                    Graphics.RenderMeshInstanced(new RenderParams(cloth[b]),distantMesh,0,buffer,count);
                }
            }
        }

        void LateUpdate()
        {
            if(!carriage || carriage.time.Session==null) return;
            refresh-=Time.unscaledDeltaTime;
            if(refresh>0) { Background(carriage.world); return; }
            refresh=.2f;
            var world=carriage.world;
            var session=carriage.time.Session;
            eye=world.True(carriage.walker.At);
            candidates.Clear();
            foreach(var place in world.Map.Places.Values)
            {
                float dx=place.At.x-eye.x,dz=place.At.z-eye.z;
                if(dx*dx+dz*dz>(place.Radius+85)*(place.Radius+85)) continue;
                // Aldermere itself is drawn by LivingTown, where every person has a real address and a day of their own.
                if(place.Id==LandSession.City && LivingTown.Current) continue;
                foreach(var p in session.AtRadius(place.Id,place.Radius))
                {
                    if(p.Detailed && LivingTown.Current) continue;
                    Vector3 at=place.At+new Vector3(p.X,0,p.Z)*place.Radius;
                    string action=p.Action;
                    if(Mathf.Abs(at.x-eye.x)>85 || Mathf.Abs(at.z-eye.z)>85) continue;
                    Add(at,p.Name+"   "+action,p.Small,p.Hungry?3:p.Id[p.Id.Length-1]%3,p.Id);
                }
            }
            foreach(var c in session.Carts)
            {
                var person=session.Town.EstateRegion.Residents[c.Driver];
                if(person.Death==0) Add(CartPosition(c,session),person.Name+"   "+(c.Returning?"Returning home":c.Load+" rations"),false,4,person.Id);
            }
            nearest=null; personId=null;
            var cam=Camera.main;
            float best=float.MaxValue;
            int i=0;
            candidates.Sort((a,b)=>a.distance.CompareTo(b.distance));
            refreshBatches=true; Background(world);
            foreach(var item in candidates.Take(Limit))
            {
                var t=i<bodies.Count?bodies[i]:Body();
                t.gameObject.SetActive(true);
                var pos=item.position-world.Origin;
                pos.y=world.Ground(pos);
                t.position=pos; t.name=item.name;
                t.localScale=Vector3.one*(item.small ? .66f : 1f);
                uint key=Key(item.id);
                bool imported=t.childCount==3;
                if(imported)
                {
                    int model=(int)(key%3);
                    for(int j=0;j<3;j++) t.GetChild(j).gameObject.SetActive(j==model);
                    t.GetChild(model).GetComponentInChildren<Renderer>().sharedMaterial=cloth[item.color==4?2:item.color];
                }
                else t.GetChild(0).GetComponent<Renderer>().sharedMaterial=fabric[item.color];
                Vector3 direction=last.TryGetValue(item.id,out var old)?item.position-old:Vector3.zero;
                direction.y=0;
                t.rotation=direction.sqrMagnitude>.000001f ? Quaternion.LookRotation(direction) : Quaternion.Euler(0,key%360,0);
                last[item.id]=item.position;
                if(cam && item.distance<225)
                {
                    var screen=cam.WorldToViewportPoint(pos+Vector3.up);
                    float score=Mathf.Abs(screen.x-.5f)+Mathf.Abs(screen.y-.5f)*.3f+item.distance*.0003f;
                    if(screen.z>0 && screen.x>.02f && screen.x<.98f && screen.y>0 && screen.y<1 && score<best)
                    { nearest=t; description=item.name; personId=item.id; best=score; }
                }
                i++;
            }
            for(;i<bodies.Count;i++) bodies[i].gameObject.SetActive(false);
        }
        void OnGUI()
        {
            if(!carriage || !Camera.main || carriage.Road!=null || carriage.time.Session==null) return;
            if(inspected!=null)
            {
                var town=carriage.time.Session.Town;
                var r=town.EstateRegion;
                float width=Mathf.Min(344,Screen.width-18);
                GUI.Box(new Rect(Screen.width-width-9,9,width,230),"Resident     I to close");
                GUILayout.BeginArea(new Rect(Screen.width-width+3,36,width-24,196));
                if(r.Residents.TryGetValue(inspected,out var c))
                {
                    GUILayout.Label($"{c.Name}    {c.Age}    {c.Job}");
                    GUILayout.Label($"Health {c.Health}    Hunger {c.Hunger}    Food {c.Food}");
                    GUILayout.Label($"Copper {c.Coins}    Savings {c.Savings}    Debt {c.Debt}");
                    GUILayout.Label($"Household {c.Home}    {r.Homes[c.Home].Count(p=>p.Death==0)} living");
                    GUILayout.Label(c.Death!=0?"Died from "+c.Cause:c.Intention??c.Purpose??c.Job);
                    for(int i=c.Diary.Count-1;i>=Mathf.Max(0,c.Diary.Count-3);i--) GUILayout.Label(c.Diary[i]);
                }
                else if(town.ById.TryGetValue(inspected,out var p))
                {
                    GUILayout.Label(p.Name+"    "+p.Household);
                    GUILayout.Label(town.Lives[p.Id].Activity??p.At);
                    GUILayout.Label($"Health {town.Lives[p.Id].Health}    Fullness {p.Full}    Rest {p.Rest}");
                }
                else
                {
                    var child=town.Children.FirstOrDefault(k=>k.Id==inspected);
                    if(child!=null) GUILayout.Label($"{child.Name}    {child.Age}    {child.Activity}    Health {child.Health}");
                }
                GUILayout.EndArea();
                return;
            }
            if(!nearest) return;
            var point=Camera.main.WorldToScreenPoint(nearest.position+Vector3.up*2);
            if(point.z<=0) return;
            GUI.Box(new Rect(Screen.width/2f-180,Screen.height-86,360,28),"I   Inspect    "+description);
        }
    }
}
