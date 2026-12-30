using System;
using System.Linq;

namespace Aldermere.Town
{
    public sealed partial class Citizen
    {
        public bool Noble;
        public string Sponsor;
        public int PaidFee,ExtraClasses,LastScout;
    }

    public sealed partial class Child
    {
        public int Talent,PaidFee,ExtraClasses;
        public string Sponsor;
    }

    public sealed partial class Region
    {
        public int Scholarships, NobleAdmissions, SponsoredVisits;
        public static bool Recognises(int intellect,int potential,int evidence,int error)
        {
            // A perceptive teacher discounts noise. Talent still needs a demonstration.
            int estimate=potential+error*(100-intellect)/100;
            return intellect>=60 && potential>=70 && evidence>=4 && estimate>=83;
        }

        public Citizen Scout(string area,string school,int talent,int practice,string pupil)
        {
            if(!Areas.TryGetValue(area,out var people)) return null;
            string job=school=="Mere"?"warden":"guard";
            var teacher=people.FirstOrDefault(x=>x.Job==job && x.Age>=25 && x.Mastery>=55 &&
                x.LastScout+30<=Days && Free(x));
            if(teacher==null) return null;
            teacher.LastScout=Days; SponsoredVisits++;
            if(!Recognises(teacher.Intelligence,talent,practice,Roll(pupil,751,61)-30)) return null;
            Record(teacher,"Recommended "+pupil+" for "+school);
            return teacher;
        }
    }

    public sealed partial class World
    {
        public const int NobleTuition=180;
        void VisitingTeacher()
        {
            if(EstateRegion==null || EstateRegion.Days%30!=0) return;
            foreach(var c in Children.Where(x=>x.Health>0 && x.Terms==0 && !x.Noble && x.Sponsor==null &&
                x.Age>=10 && x.Age<=17 && x.Activity!="Sleeping" && x.Practice>=4))
            {
                if(Roll(100,c.Parents[0],"scout:"+c.Id)>9) continue;
                var teacher=EstateRegion.Scout("C01",c.Preference,c.Talent,c.Practice,c.Id);
                if(teacher==null) continue;
                c.Sponsor=teacher.Id;
                Remember(c,"Recommended by "+teacher.Name,null,-5,0);
                Note(teacher.Name+" recommended "+c.Name+" for a fee waiver.");
            }
        }
    }
}
