using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    public sealed class Recollection
    {
        public int Minute;
        public string Event, Who;
    }

    public sealed partial class Child
    {
        public List<Recollection> Memories=new List<Recollection>();
        public Dictionary<string,int> Trust=new Dictionary<string,int>();
        public Person Guardian;
        public bool Missing, Bereaved;
        public int LastChat=-1440, Joined, Distress, LastComfort=-1440;
    }

    public sealed partial class World
    {
        public List<string> Adults=new List<string>();
        public int ReportAt=-1;

        void Remember(Child c,string what,Person who,int feeling,int trust)
        {
            c.Memories.Add(new Recollection{Minute=Now,Event=what,Who=who?.Id??""});
            if(c.Memories.Count>24) c.Memories.RemoveAt(0);
            c.Distress=Bound(c.Distress+feeling);
            if(who!=null)
            {
                c.Trust.TryGetValue(who.Id,out int old);
                c.Trust[who.Id]=Bound(old+trust);
            }
        }

        // Opening case only. No live promises or estate transfers are cancelled.
        public void MissingTurners(int reportAfter=2*Day)
        {
            if(Now!=0 || ReportAt!=-1 || reportAfter<60 || reportAfter%60!=0)
                throw new InvalidOperationException();
            ReportAt=reportAfter;
            foreach(var p in People.Where(x=>x.Household=="C01-0003").ToList())
            {
                People.Remove(p);
                Lives[p.Id].Children.Clear();
            }
            foreach(var c in Children.Where(x=>x.Home=="C01-0003"))
            {
                c.Missing=true;
                Remember(c,"Parents overdue",null,25,0);
            }
        }

        void CareHour()
        {
            foreach(var c in Children)
            {
                if(c.Died>0) continue;
                if(c.Missing && Now==ReportAt)
                {
                    c.Missing=false;
                    c.Bereaved=true;
                    Remember(c,"Guild confirmed both deaths",null,55,0);
                    Note(c.Name+" received the guild report.");
                }
                if(c.Full<20 && Clock%360==0) Remember(c,"Went hungry",null,10,0);
                if(c.Missing && Clock==1080) Remember(c,"Still waiting",null,8,0);
                if(c.Full>=60 && c.Attention>=60 && Clock%360==0)
                    c.Distress=Bound(c.Distress-1);
            }
            // A caregiver introduces a child to a neighbour. Later requests depend on that acquaintance.
            if(Clock==1020 || Clock==480)
            foreach(var c in Children.Where(x=>x.Died==0 && x.Campus=="" && x.Age>=6 && x.LastChat+720<=Now))
            {
                bool asking=(c.Missing || c.Bereaved) && c.Guardian==null;
                var friend=People.Where(p=>Adults.Contains(p.Id) && !p.Asleep && !p.Travelling &&
                    p!=c.Guardian && !c.Parents.Contains(p) && p.Full>=35 &&
                    (asking ? c.Trust.ContainsKey(p.Id) : c.Parents.Any(q=>People.Contains(q) &&
                    !q.Travelling && q.At==p.At && q.Toward(p).Trust>=50)))
                    .OrderByDescending(p=>c.Trust.TryGetValue(p.Id,out int t)?t:p.Generous/4)
                    .ThenBy(p=>p.Id,StringComparer.Ordinal).FirstOrDefault();
                if(friend==null) continue;
                c.LastChat=Now;
                bool kind=friend.Generous+Lives[friend.Id].Care>=100;
                Remember(c,asking?(kind?"Asked for shelter":"Refused shelter"):(kind?"Encouraged by neighbour":"Brief greeting"),
                    friend,kind?-3:2,kind?12:-3);
                c.Attention=Bound(c.Attention+(kind?6:0));
                friend.Company=Bound(friend.Company+3);
                Note(c.Name+" spoke with "+friend.Name);
            }
            if(Clock<420 || Clock>=1200) return;
            foreach(var group in Children.Where(c=>c.Died==0 && (c.Missing || c.Bereaved) && c.Guardian==null && c.Campus=="")
                .GroupBy(c=>c.Home).ToList())
            {
                var kids=group.ToList();
                var offers=People.Where(p=>Adults.Contains(p.Id) && !p.Travelling && !p.Asleep && p.Full>=40 &&
                    Lives[p.Id].Health>=60 && p.Arrears==0 &&
                    Children.Count(c=>c.Died==0 && c.Home==p.Household)+kids.Count<=4 &&
                    Portions(p)+Math.Max(0,Spare(p,"meal"))>=Children.Count(c=>c.Died==0 && c.Home==p.Household)+kids.Count)
                    .Select(p=>new { Adult=p, Bond=kids[0].Parents.Max(parent=>p.Toward(parent).Trust),
                        Familiarity=kids.Max(c=>c.Trust.TryGetValue(p.Id,out int t)?t:0) })
                    .Where(x=>(x.Bond>=55 || x.Familiarity>=40) &&
                        x.Adult.Generous+Lives[x.Adult.Id].Care+x.Bond+x.Familiarity>=160)
                    .OrderByDescending(x=>x.Bond+x.Familiarity+Lives[x.Adult.Id].Care)
                    .ThenBy(x=>x.Adult.Id,StringComparer.Ordinal).FirstOrDefault();
                if(offers==null) continue;
                var guardian=offers.Adult;
                int food=Count("shelf:"+group.Key,"meal");
                if(food>0) Move("shelf:"+group.Key,Shelf(guardian),"meal",food);
                foreach(var c in kids)
                {
                    c.Joined=Now;
                    c.Guardian=guardian;
                    c.Home=guardian.Household;
                    Lives[guardian.Id].Children.Add(c);
                    Remember(c,"Taken in",guardian,-8,20);
                    Note(guardian.Name+" took in "+c.Name);
                }
            }
        }

        void ComfortChild(Child c,Person p)
        {
            if(Now-c.LastComfort<360) return;
            c.LastComfort=Now;
            Remember(c,"Spent time together",p,-4-Lives[p.Id].Care/20,5);
        }
    }
}
