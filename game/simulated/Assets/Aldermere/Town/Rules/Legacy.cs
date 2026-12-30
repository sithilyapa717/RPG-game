using System;
using System.Linq;
using System.Collections.Generic;

namespace Aldermere.Town
{
    public sealed class ChronicleEntry
    {
        public int Day;
        public string Actor,Area,Event;
    }

    public sealed partial class Creation
    {
        public List<ChronicleEntry> History=new List<ChronicleEntry>();
        public List<string> Teachers=new List<string>();
        public string LostAt,ParentWork,Aspect;
        public int Generation,LastLesson;
    }

    public sealed partial class Region
    {
        void Inscribe(Creation work,Citizen actor,string what)
        {
            work.History.Add(new ChronicleEntry{Day=Days,Actor=actor.Id,Area=actor.Area,Event=what});
        }

        void RegisterWork(Creation work,Citizen maker)
        {
            work.Teachers.Add(maker.Id);
            var source=Works.FirstOrDefault(x=>x.Id==maker.KnownWork && x.Kind==work.Kind);
            if(source!=null)
            {
                work.ParentWork=source.Id;
                work.Generation=source.Generation+1;
                work.Strength=Math.Min(18,work.Strength+Math.Min(4,work.Generation));
            }
            // A creator adapts the pattern to a local need.
            var town=Councils[maker.Area];
            if(work.Kind=="Spell")
                work.Aspect=town.Danger>50?"Pathfinding":"Restoration";
            else if(work.Kind=="Footwork")
                work.Aspect=maker.Temper>50?"Vanguard":"Escort";
            else work.Aspect=work.Quality>=95?"Oathsteel":"Patterned";
            work.Title=work.Aspect+" "+work.Title;
            Inscribe(work,maker,source==null?"Created":"Adapted "+source.Id);
        }

        void PassRelic(Creation work,Citizen former,Citizen heir,string cause)
        {
            bool lost=cause=="expedition" || cause=="forest encounter" || heir==null;
            work.Holder=lost?null:heir.Id;
            work.LostAt=lost?former.Area:null;
            if(lost) Inscribe(work,former,"Lost after "+cause);
            else
            {
                ApplyWork(heir,work);
                Inscribe(work,heir,"Inherited from "+former.Id);
            }
        }

        public bool Recover(Citizen finder,Creation work)
        {
            if(work.Kind!="Blade" || work.LostAt!=finder.Area || work.Holder!=null ||
                !Free(finder) || finder.Age<18 || !Works.Contains(work)) return false;
            work.Holder=finder.Id; work.LostAt=null; Recovered++;
            ApplyWork(finder,work);
            Inscribe(work,finder,"Recovered");
            Tell(finder.Name+" recovered "+work.Title); return true;
        }

        void ContinueTeaching(Creation work)
        {
            if(work.Kind=="Blade" || work.LastLesson+30>Days) return;
            if(work.Students>=6 && work.Teachers.Count(id=>Residents[id].Death==0)>=6) return;
            var teacher=work.Teachers.Select(id=>Residents[id]).FirstOrDefault(c=>Free(c) && c.Mastery>=60);
            if(teacher==null) return;
            var student=Areas[teacher.Area].FirstOrDefault(c=>c.Job==teacher.Job && c.Age>=18 &&
                c.KnownWork==null && Free(c) && c.Id!=teacher.Id);
            if(student==null) return;
            student.KnownWork=work.Id; work.Students++; work.LastLesson=Days;
            work.Teachers.Add(student.Id);
            ApplyWork(student,work);
            Inscribe(work,student,"Learned from "+teacher.Id);
        }
    }
}
