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
        readonly List<(float distance,Vector3 position,string name,bool small,int color)> candidates=
            new List<(float,Vector3,string,bool,int)>();
        readonly Material[] fabric=new Material[5];
        readonly Color[] colors={new Color(.14f,.38f,.46f),new Color(.43f,.39f,.23f),new Color(.46f,.25f,.37f),
            new Color(.85f,.25f,.11f),new Color(.96f,.64f,.19f)};
        float refresh;
        Vector3 eye;
        Transform nearest;
        string description;
        void Start()
        {
            var shader=Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if(!shader) { enabled=false; return; }
            for(int i=0;i<fabric.Length;i++) fabric[i]=new Material(shader){color=colors[i]};
        }
        void OnDestroy()
        {
            foreach(var body in bodies) if(body) Destroy(body.gameObject);
            foreach(var material in fabric) if(material) Destroy(material);
        }
        Transform Body()
        {
            var t=new GameObject("Resident").transform;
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
        void Add(Vector3 at,string label,bool child,int color)
        {
            float dx=eye.x-at.x, dz=eye.z-at.z;
            float dist=dx*dx+dz*dz;
            if(dist<=85*85) candidates.Add((dist,at,label,child,color));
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
        void LateUpdate()
        {
            if(!carriage || carriage.time.Session==null) return;
            refresh-=Time.unscaledDeltaTime;
            if(refresh>0) return;
            refresh=.2f;
            var world=carriage.world;
            var session=carriage.time.Session;
            eye=world.True(carriage.walker.transform.position);
            candidates.Clear();
            foreach(var place in world.Map.Places.Values)
            {
                float dx=place.At.x-eye.x,dz=place.At.z-eye.z;
                if(dx*dx+dz*dz>(place.Radius+85)*(place.Radius+85)) continue;
                foreach(var p in session.Locals(place.Id))
                {
                    Vector3 at=place.At+new Vector3(p.X,0,p.Z)*place.Radius;
                    if(Mathf.Abs(at.x-eye.x)>85 || Mathf.Abs(at.z-eye.z)>85) continue;
                    Add(at,p.Name+"   "+p.Action,p.Small,p.Hungry?3:p.Id[p.Id.Length-1]%3);
                }
            }
            foreach(var c in session.Carts)
            {
                var person=session.Town.EstateRegion.Residents[c.Driver];
                if(person.Death==0) Add(CartPosition(c,session),person.Name+"   "+(c.Returning?"Returning home":c.Load+" rations"),false,4);
            }
            nearest=null;
            int i=0;
            foreach(var item in candidates.OrderBy(x=>x.distance).Take(Limit))
            {
                var t=i<bodies.Count?bodies[i]:Body();
                t.gameObject.SetActive(true);
                var pos=item.position-world.Origin;
                pos.y=world.Ground(pos);
                t.position=pos; t.name=item.name;
                t.localScale=Vector3.one*(item.small ? .66f : 1f);
                t.GetChild(0).GetComponent<Renderer>().sharedMaterial=fabric[item.color];
                if(i==0 && item.distance<144) {nearest=t; description=item.name;}
                i++;
            }
            for(;i<bodies.Count;i++) bodies[i].gameObject.SetActive(false);
        }
        void OnGUI()
        {
            if(!nearest || !Camera.main || carriage.Road!=null) return;
            var point=Camera.main.WorldToScreenPoint(nearest.position+Vector3.up*2);
            if(point.z<=0 || Screen.height-point.y<235) return;
            GUI.Box(new Rect(point.x-140,Screen.height-point.y-25,280,24),description);
        }
    }
}
