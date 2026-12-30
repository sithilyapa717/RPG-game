using System.Collections.Generic;
using Aldermere.Town;
using UnityEngine;

namespace Aldermere.Land
{
    // Runtime only. Terrain scenes and their baked heights remain untouched.
    public sealed class TownMarket : MonoBehaviour
    {
        public LandWorld world;
        public Material[] cloth=new Material[4];
        readonly List<Transform> buildings=new List<Transform>();
        Transform root;
        Material earth;
        Mesh lanes;
        MeshFilter roads;
        bool detailed;
        public static Vector3 Centre=>new Vector3(MarketQuarter.East,0,MarketQuarter.North);
        public static void Enter(LandWorld world,FlyCamera walker)
        {
            var p=Centre-world.Origin+Vector3.back*21;
            p.y=world.Ground(p)+walker.clearance;
            walker.enabled=false;
            walker.flying=false;
            walker.transform.SetPositionAndRotation(p,Quaternion.Euler(2,0,0));
            walker.enabled=true;
        }

        public void Build(LandWorld land)
        {
            world=land;
            root=new GameObject("Old Ford market quarter").transform;
            root.position=Centre-world.Origin;
            var shader=Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if(!shader) return;
            var suffix=new[]{"","Blue","Gold","Red"};
            for(int i=0;i<cloth.Length;i++)
            {
                var texture=Resources.Load<Texture2D>("TownArt/Palette"+suffix[i]);
                cloth[i]=new Material(shader){color=Color.white,mainTexture=texture,enableInstancing=true};
                cloth[i].SetFloat("_Smoothness",.12f);
            }
            earth=new Material(shader){color=new Color(.57f,.44f,.30f)};
            earth.SetFloat("_Smoothness",.04f);
            roads=root.gameObject.AddComponent<MeshFilter>();
            root.gameObject.AddComponent<MeshRenderer>().sharedMaterial=earth;
            for(int row=0;row<4;row++)
            for(int col=0;col<6;col++)
            {
                int x=col*16-40,z=row*16-24;
                if(Mathf.Abs(x)==8 && Mathf.Abs(z)==8) continue;
                string kind=(x==-24 && z==8)?"Forge":(x==8 && z==24)?"Inn":
                    ((row*5+col)%3==0?"House":"Cottage");
                Place(kind,x,z,z>0?180:0,(row*5+col*3)%4);
            }
            Place("Well",6,6,180,0);
            Place("Stall",-7,6,180,3); Place("Stall",-7,11,180,2);
            Place("Stall",7,-6,0,1); Place("Stall",-7,-6,0,0);
            Place("Stall",11,10,270,2);
            Fit();
        }
        void Place(string name,float x,float z,float angle,int shade)
        {
            var prefab=Resources.Load<GameObject>("TownArt/"+name);
            if(!prefab) { Debug.LogWarning("Missing town model "+name); return; }
            var item=Instantiate(prefab,root);
            item.name=name;
            item.transform.localPosition=new Vector3(x,0,z);
            item.transform.localRotation=Quaternion.Euler(0,angle,0);
            foreach(var mesh in item.GetComponentsInChildren<Renderer>()) mesh.sharedMaterial=cloth[shade];
            buildings.Add(item.transform);
        }
        public bool Blocked(Vector3 pos)
        {
            if(!root || !MarketQuarter.Contains(pos.x+world.Origin.x,pos.z+world.Origin.z)) return false;
            foreach(var b in buildings)
            {
                Vector3 q=b.InverseTransformPoint(pos);
                float radius=b.name=="Well"?1.55f:b.name=="Stall"?2.05f:b.name=="Inn"?5.5f:b.name=="Forge"?5f:b.name=="House"?4f:3.5f;
                if(Mathf.Abs(q.x)<radius && Mathf.Abs(q.z)<radius) return true;
            }
            return false;
        }
        void Fit()
        {
            detailed=world.Detailed(root.position);
            foreach(var building in buildings)
            {
                var pos=building.position;
                pos.y=world.Ground(pos)-.04f;
                building.position=pos;
            }
            // Drape a connected street mesh over the terrain. A single grid avoids overlapping junctions.
            var verts=new List<Vector3>(); var indices=new List<int>();
            const int width=109;
            for(int z=-38;z<=38;z++)
            for(int x=-54;x<=54;x++)
            {
                var p=new Vector3(x,0,z);
                p.y=world.Ground(root.position+p)-root.position.y+.065f;
                verts.Add(p);
                if(x==54 || z==38) continue;
                float a=Mathf.Abs(x+.5f),b=Mathf.Abs(z+.5f);
                if(a<14 && b<14 || a<3 || b<3 || Mathf.Abs(a-16)<2 || Mathf.Abs(a-32)<2 ||
                    Mathf.Abs(a-48)<2 || Mathf.Abs(b-16)<2 || Mathf.Abs(b-32)<2)
                {
                    int i=verts.Count-1;
                    indices.Add(i);indices.Add(i+width);indices.Add(i+1);
                    indices.Add(i+1);indices.Add(i+width);indices.Add(i+width+1);
                }
            }
            if(!lanes) lanes=new Mesh{name="Market streets"};
            lanes.SetVertices(verts); lanes.SetTriangles(indices,0); lanes.RecalculateNormals();
            roads.sharedMesh=lanes;
        }
        void LateUpdate()
        {
            if(!root || !roads) return;
            root.position=Centre-world.Origin;
            if(detailed!=world.Detailed(root.position)) Fit();
        }
        void OnDestroy()
        {
            if(root) Destroy(root.gameObject);
            foreach(var mat in cloth) if(mat) Destroy(mat);
            if(earth) Destroy(earth);
            if(lanes) Destroy(lanes);
        }
    }
}
