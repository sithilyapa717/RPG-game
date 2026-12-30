using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aldermere.Town.Scene
{
    public sealed class Traveller : MonoBehaviour
    {
        public Neighbourhood town;
        TownCamera view;
        Transform avatar;
        Material coat;
        bool showCouncil,showJournal;
        int page;

        void Start()
        {
            view=FindAnyObjectByType<TownCamera>();
            avatar=new GameObject("Traveller").transform;
            avatar.SetParent(transform,false);
            coat=new Material(Shader.Find("Universal Render Pipeline/Lit"));
            coat.color=new Color(.08f,.54f,.57f);
            Part(PrimitiveType.Capsule,new Vector3(0,.82f,0),new Vector3(.69f,.72f,.69f));
            Part(PrimitiveType.Sphere,new Vector3(0,1.65f,0),Vector3.one*.57f);
            Part(PrimitiveType.Cylinder,new Vector3(0,1.76f,0),new Vector3(.94f,.045f,.94f));
            view.Follow=avatar;
        }
        void Part(PrimitiveType shape,Vector3 pos,Vector3 size)
        {
            var part=GameObject.CreatePrimitive(shape);
            Destroy(part.GetComponent<Collider>());
            part.transform.SetParent(avatar,false);
            part.transform.localPosition=pos;
            part.transform.localScale=size;
            part.GetComponent<Renderer>().sharedMaterial=coat;
        }
        void OnDestroy(){ if(coat!=null) Destroy(coat); }
        static Vector3 At(Place p)=>new Vector3(p.X,0,p.Z);
        void Update()
        {
            var w=town.World;
            var k=Keyboard.current;
            var start=At(w.Places[w.Stop]);
            avatar.position=start;
            if(k!=null && !town.Looking && !town.Paused)
            {
                if(k.nKey.wasPressedThisFrame){ showCouncil=!showCouncil; showJournal=false; }
                if(k.iKey.wasPressedThisFrame){ town.Say(w.Investigate()); page=0; }
                if(k.jKey.wasPressedThisFrame){ showJournal=!showJournal; showCouncil=false; page=0; }
                if(showJournal && k.pageDownKey.wasPressedThisFrame && (page+1)*4<w.FieldNotes.Count) page++;
                if(showJournal && k.pageUpKey.wasPressedThisFrame && page>0) page--;
                if(k.homeKey.wasPressedThisFrame) view.Follow=avatar;
                var dir=new Vector3(k.rightArrowKey.isPressed?1:k.leftArrowKey.isPressed?-1:0,0,
                    k.upArrowKey.isPressed?1:k.downArrowKey.isPressed?-1:0);
                if(w.Destination=="" && dir!=Vector3.zero)
                {
                    float best=.55f;
                    foreach(var path in w.Paths)
                    {
                        if(path.Closed || (path.A!=w.Stop && path.B!=w.Stop)) continue;
                        var next=w.Places[path.A==w.Stop?path.B:path.A];
                        float score=Vector3.Dot((At(next)-start).normalized,dir.normalized);
                        if(next.Locked || next.Far>0 || score<=best) continue;
                        best=score;
                        w.Destination=next.Id;
                        view.Follow=avatar;
                    }
                }
                if(k.bKey.wasPressedThisFrame) town.Say(w.BuyMeal());
                if(k.tKey.wasPressedThisFrame || k.gKey.wasPressedThisFrame)
                {
                    var p=w.People.Where(x=>x.At==w.Stop && !x.Asleep && !x.Travelling)
                        .OrderByDescending(x=>x==town.Selected).FirstOrDefault();
                    town.Say(w.Meet(p,k.gKey.wasPressedThisFrame));
                }
            }
            if(w.Destination=="") return;
            var end=At(w.Places[w.Destination]);
            if(w.Between(w.Stop,w.Destination).Closed || w.Places[w.Destination].Locked)
            { w.Destination=""; w.Walked=0; return; }
            if(!town.Paused && !town.Looking) w.Walked+=Time.deltaTime*3.5f;
            avatar.position=Vector3.MoveTowards(start,end,w.Walked);
            if(avatar.position==end) { w.Stop=w.Destination; w.Destination=""; w.Walked=0; }
        }
        void OnGUI()
        {
            if(town==null || town.World==null) return;
            var w=town.World;
            var r=w.EstateRegion;
            if(r==null) return;
            if(showJournal)
            {
                var notes=w.FieldNotes.AsEnumerable().Reverse().Skip(4*page).Take(4);
                string body=w.FieldNotes.Count==0?"Press I at the gate, forge or letter office to investigate.":string.Join("\n",notes);
                GUI.Box(new Rect((Screen.width-700)/2,Screen.height-240,700,150),
                    "Discoveries   •   Page "+(page+1)+"   •   Page Up / Page Down\n\n"+body);
            }
            if(showCouncil && r.Councils.TryGetValue("C01",out var c))
            {
                var last=r.Works.LastOrDefault();
                var project=r.Plans.LastOrDefault();
                string craft=last==null?"No recorded discoveries":last.Title+" • "+last.Effect;
                string report=project==null?"No flood reports":project.Area+" • "+project.Decision+" • restored "+project.Repaired+" plots";
                GUI.Box(new Rect((Screen.width-540)/2,Screen.height-254,540,168),
                    $"Aldermere council   •   {(r.Days==0?"awaiting vote":c.Patrol?"patrols":"healers")}   •   threat {c.Danger}/100\n"+
                    $"Weddings {c.Weddings}   •   political {c.Alliances}   •   expeditions {c.Trips}   •   deaths {c.Deaths}\n"+
                    $"Estate food {r.Surplus:N0}  •  price index {r.PriceIndex}  •  academy {World.Tuition:N0}c\n"+
                    c.Last+"\n"+craft+"\n"+report);
            }
            GUI.Box(new Rect((Screen.width-540)/2,Screen.height-82,540,74),
                $"Traveller   •   {w.Stop}   •   {w.Count("traveller","meal")} meals   •   {w.Count("traveller",World.Copper)}c   •   {r.List.Count-r.Deaths+w.Children.Count+w.People.Count} residents\n"+
                "Arrows walk  ·  T talk  ·  G give  ·  B buy  ·  I investigate  ·  J notes  ·  N council\n"+
                (r.News.LastOrDefault()??"Old Ford • West road"));
        }
    }
}
