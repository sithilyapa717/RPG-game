using System.Linq;

namespace Aldermere.Town
{
    public sealed partial class Child
    {
        public string Minder;
        public bool LostSponsor;
        public int AwakeTicks,AloneTicks,ReliefMeals,Died;
    }

    public sealed partial class World
    {
        public int LocalDeaths,NeighbourAid;
        public string DistrictNews;
        public void ReceiveNews()
        {
            if(EstateRegion==null) return;
            var r=EstateRegion;
            int before=Price["meal"];
            int cost=r.LocalPrice("C01");
            if(r.Floods.Values.Any(f=>f.Reporter!=null && f.Observed-f.Repaired>=10)) cost++;
            Price["meal"]=System.Math.Max(1,cost);
            if(cost!=before) Note("Market meal price changed to "+cost+" copper.");
            foreach(var pupil in Children.Where(x=>x.Sponsor!=null && !x.LostSponsor && x.Died==0))
            {
                if(!r.Residents.TryGetValue(pupil.Sponsor,out var tutor) || tutor.Death==0) continue;
                pupil.LostSponsor=true;
                Remember(pupil,"News of the death of "+tutor.Name,null,25,0);
                Note(pupil.Name+" lost sponsor "+tutor.Name+". The academy honours the waiver.");
            }
            if(r.News.Count>0 && r.News.Last()!=DistrictNews)
            {
                DistrictNews=r.News.Last();
                Note("Estate dispatch "+DistrictNews);
            }
        }

        bool CanWatch(Person p)=>Adults.Contains(p.Id) && Lives[p.Id].Health>=40 && !p.Asleep &&
            p.At!="road" && p.Doing?.Verb!="haul" && !p.Heavy;

        void Supervise(Child c,bool awake)
        {
            c.Minder=null;
            if(!awake || c.Age>=6 || c.Campus!="") return;
            c.AwakeTicks++;
            var keeper=People.Where(p=>p.Household==c.Home && CanWatch(p))
                .OrderByDescending(p=>p.At==p.Home).FirstOrDefault();
            if(keeper==null)
                keeper=People.Where(p=>CanWatch(p) && !p.Travelling && p.At==p.Home && p.Generous>=50 &&
                    Children.Count(x=>x.Minder==p.Id)<2 &&
                    (c.Trust.ContainsKey(p.Id) || c.Parents.Any(q=>q!=p && q.Toward(p).Trust>=45)))
                    .OrderByDescending(p=>Lives[p.Id].Care).FirstOrDefault();
            if(keeper==null){ c.AloneTicks++; return; }
            c.Minder=keeper.Id;
            if(keeper.Household!=c.Home && Clock%120==0)
                Remember(c,"Watched by neighbour",keeper,-2,2);
        }

        void Rescue(Child c,string shelf)
        {
            if(c.Campus!="" || c.Full>25 || Count(shelf,"meal")>0 || Now%60!=0) return;
            var donor=People.Where(p=>p.Household!=c.Home && Adults.Contains(p.Id) && !p.Asleep &&
                !p.Travelling && p.Full>=50 && Lives[p.Id].Health>=50 && p.Generous>=45 &&
                Reach(p,"meal")>0 && Spare(p,"meal")>1 &&
                (c.Health<60 || c.Minder==p.Id || c.Parents.Any(x=>x!=p && p.Toward(x).Trust>=40)))
                .OrderByDescending(p=>p.Generous+Reach(p,"meal")).FirstOrDefault();
            if(donor==null) return;
            Give(donor,shelf,"meal",1);
            c.ReliefMeals++; NeighbourAid++;
            Remember(c,"Brought food",donor,-6,10);
            Note(donor.Name+" brought a meal for "+c.Name);
        }

        void ChildDeath(Child c)
        {
            c.Activity="Deceased"; c.Died=Now; c.Minder=null; LocalDeaths++;
            foreach(var l in Lives.Values)
                if(l.Children.Remove(c)) l.Wellbeing=Bound(l.Wellbeing-45);
            Note(c.Name+" died after prolonged hunger.");
        }
    }
}
