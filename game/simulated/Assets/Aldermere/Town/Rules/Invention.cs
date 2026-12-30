using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    public sealed partial class Citizen
    {
        public int Mastery, Experiments, ProjectDue, Breakthroughs;
        public string Project, KnownWork;
        public int Defence,Scouting;
        public bool HealingArt,WardArt;
    }

    public sealed class Creation
    {
        public string Id,Title,Kind,Creator,Area,Model,Holder,Effect;
        public int Day,Quality,Students,Strength;
    }

    public sealed partial class Region
    {
        public List<Creation> Works=new List<Creation>();
        public int StarIron,Crystal,Trials,Failures;
        public bool BeginWork(Citizen c,string kind)
        {
            if(!Free(c) || c.ProjectDue!=0 || c.Age<20 || c.Age>=70 || c.Health<75 ||
                c.Hunger>0 || c.Debt>0 || c.Coins<12 || c.Breakthroughs>0) return false;
            bool forge=kind=="Blade";
            if(forge)
            {
                if(c.Job!="smith" || c.Mastery<90 || StarIron<3 || Crystal<1) return false;
                StarIron-=3; Crystal--;
            }
            else if(kind=="Spell")
            {
                if(c.Job!="warden" || c.Mastery<78 || Crystal<1) return false;
                Crystal--;
            }
            else if(kind!="Footwork" || c.Job!="guard" || c.Mastery<78) return false;
            c.Project=kind; c.ProjectDue=Days+(forge?45:21);
            c.Coins-=8; Treasury+=8; Trials++; c.Intention="Develop "+kind;
            return true;
        }

        void FinishWork(Citizen c)
        {
            string kind=c.Project; c.Project=null; c.ProjectDue=0;
            if(c.Death!=0 || c.Jail>Days || c.Health<55){ Failures++; return; }
            int precision=Estimate(c,100,Roll(c.Id,525+c.Experiments,161)-80);
            int quality=c.Mastery+Math.Min(8,c.Experiments*2)-Math.Abs(100-precision);
            c.Experiments++;
            if(quality<(kind=="Blade"?88:75))
            {
                Failures++; c.Insight=Math.Min(12,c.Insight+2);
                c.Intention="Revise failed "+kind; return;
            }
            c.Breakthroughs++;
            string id="work-"+(Works.Count+1);
            bool alternate=Roll(c.Id,526,2)==1;
            string idea,model,effect;
            if(kind=="Blade")
            {
                idea=alternate?"Starwake":"Reedglass";
                model=alternate?"star_iron_longsword":"river_sabre";
                effect=alternate?"expedition survival":"expedition avoidance";
            }
            else if(kind=="Spell")
            {
                idea=alternate?"Mending Light":"Lantern Ward";
                model=alternate?"healer_folio":"ward_folio";
                effect=alternate?"treatment capacity":"district protection";
            }
            else
            {
                idea=alternate?"Heron Retreat":"Ford Crossing";
                model=alternate?"retreat_manual":"crossing_manual";
                effect=alternate?"expedition survival":"expedition avoidance";
            }
            var work=new Creation{Id=id,Title=idea+" of "+c.Name,Creator=c.Id,Kind=kind,Area=c.Area,
                Day=Days,Quality=quality,Holder=c.Id,Model=model,Effect=effect,
                Strength=(kind=="Blade"?6:2)+Math.Max(0,quality-75)/5};
            Works.Add(work); c.KnownWork=id;
            c.Intention="Demonstrate "+work.Title;
            ApplyWork(c,work);
            Councils[c.Area].Last=c.Name+" completed "+work.Title;
            Tell(Councils[c.Area].Last);
        }

        static void ApplyWork(Citizen c,Creation work)
        {
            if(work.Effect=="expedition survival") c.Defence+=work.Strength;
            if(work.Effect=="expedition avoidance") c.Scouting+=work.Strength;
            if(work.Effect=="treatment capacity") c.HealingArt=true;
            if(work.Effect=="district protection") c.WardArt=true;
        }

        void WorkshopDay()
        {
            bool month=Days%30==0;
            foreach(var c in List)
            {
                if(c.ProjectDue!=0 && c.ProjectDue<=Days) FinishWork(c);
                if(!month || !Free(c) || c.Age<18 || c.Age>=70) continue;
                if(c.Job=="miner")
                {
                    if(Roll(c.Id,520,500)==0) StarIron++;
                    if(Roll(c.Id,521,220)==0) Crystal++;
                }
                if(c.Job!="smith" && c.Job!="warden" && c.Job!="guard") continue;
                if(c.Mastery<100 && Roll(c.Id,522,100)<25+c.Intelligence/3) c.Mastery++;
                if(c.Mastery>=78 && Roll(c.Id,523,100)<6)
                    BeginWork(c,c.Job=="smith"?"Blade":c.Job=="warden"?"Spell":"Footwork");
            }
            if(!month) return;
            foreach(var work in Works)
            {
                if(work.Kind=="Blade" || work.Students>=6) continue;
                var teacher=Residents[work.Creator];
                if(!Free(teacher)) continue;
                var student=Areas[teacher.Area].FirstOrDefault(c=>c.Job==teacher.Job && c.Age>=18 &&
                    c.KnownWork==null && Free(c) && c.Id!=teacher.Id);
                if(student==null) continue;
                student.KnownWork=work.Id; work.Students++;
                ApplyWork(student,work);
            }
        }
    }
}
