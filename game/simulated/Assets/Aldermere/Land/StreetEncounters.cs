using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    public sealed partial class LivingTown
    {
        public int Bumps {get;private set;}
        void Encounter(Figure a,Figure b,Vector3 delta,float distance)
        {
            if(a.Citizen==null || b.Citizen==null || a.Fresh || b.Fresh || distance<.01f ||
                a.Sight.Indoors || b.Sight.Indoors || !time.running || time.speedUp>3) return;
            double now=Rules.Now+Session.Second/60;
            if(now<a.Again || now<b.Again) return;
            var motion=Flat((a.At-a.T.position)-(b.At-b.T.position));
            float dt=Time.deltaTime*time.speedUp;
            if(dt<=0 || motion.magnitude>dt*5 || Vector3.Dot(motion,delta/distance)<1.95f*dt) return;
            Bumps++;
            React(a,b,now); React(b,a,now);
            Sorry(a,b,0); Sorry(b,a,.9f);
        }
        // They say it themselves, out loud.
        void Sorry(Figure a,Figure b,float later)
        {
            if(time.speedUp>3 || a.Distance>25) return; bool cross=a.Citizen.Temper>60 && a.Citizen.Home!=b.Citizen.Home; int k=Mathf.Abs(a.Look*7+b.Look+Rules.Now)%4;
            string text=cross?new[]{"Watch your step!","Eyes in front, friend!","Oi!","Do you own the street?"}[k]:new[]{"Oh! Sorry.","Pardon me.","My fault. Go ahead.","Didn't see you there!"}[k];
            calls.Add(new Call{Who=a,To=b,Text=text,Tone=cross?Tone.Angry:Tone.Thank,From=Time.time+later,Until=Time.time+later+2});
        }
        static void React(Figure a,Figure b,double now)
        {
            bool irritable=a.Citizen.Temper>60 && a.Citizen.Home!=b.Citizen.Home;
            a.Response=a.Name+(irritable?" asks ":" apologises to ")+b.Name+(irritable?" to watch their step.":".");
            a.Gaze=b.At;
            a.Until=now+(irritable?.082:.055);
            a.Again=now+4;
            a.Sidestep=irritable?.55f:-.55f;
        }
        void Haul(Figure f)
        {
            var p=f.Person;
            int count=Rules.CartLoad(p);
            if(count==0 || f.Hidden)
            {
                if(f.Cart) f.Cart.SetActive(false);
                return;
            }
            if(!f.Cart || count!=f.Cargo)
            {
                HouseMaker.Release(f.Cart);
                var k=new Kit();
                k.Box(0,.57f,0,.9f,.1f,1.12f,Kit.Oak);
                for(int i=-1;i<=1;i+=2)
                {
                    k.Box(i*.43f,.73f,0,.07f,.3f,1.12f,Kit.Plank);
                    k.Box(i*.33f,.61f,.92f,.06f,.06f,1.1f,Kit.Timber);
                    k.Tube(i*.53f,.36f,0,.36f,.09f,Kit.Wood,12,-1,Quaternion.Euler(0,0,90));
                    k.Tube(i*.59f,.36f,0,.09f,.09f,Kit.Iron,8,-1,Quaternion.Euler(0,0,90));
                }
                for(int i=0;i<Mathf.Min(count,6);i++)
                    k.Box(0,.7f+(i/3)*.16f,(i%3-1)*.31f,.68f,.15f,.27f,Kit.Steel);
                f.Cart=HouseMaker.Build(transform,p.Name+" · handcart",k,sites["place:forge"].GetComponent<MeshRenderer>().sharedMaterial);
                f.Cargo=count;
            }
            bool parked=!p.Travelling && p.At!="quarry";
            var dir=f.T.forward;
            var at=parked && rooms.TryGetValue(p.At,out var room)?room.Doorway(1.45f)+room.transform.right*1.8f:f.At-dir*1.35f;
            at.y=Surface(at);
            if(!f.Cart.activeSelf) f.Cart.SetActive(true);
            f.Cart.transform.SetPositionAndRotation(at,f.T.rotation);
        }
    }
}
