using System.Linq;

namespace Aldermere.Town
{
    public sealed partial class Child
    {
        public string Preference, Campus="";
        public string Apprenticeship;
        public int Practice;
        public int Focus, Intelligence=20, Magic, Sword, Lessons, Skipped, Terms, Returns, BoardMeals;
        public int Merit, SkippingUntil;
    }

    public sealed partial class World
    {
        public bool Schools;
        public const int Tuition=120, TermDays=6, Cycle=8, Seats=3;
        public static readonly string[] Colleges={"Mere","Sword"};
        public void EnableSchools()
        {
            if(Now!=0 || Schools) throw new System.InvalidOperationException();
            Schools=true;
            foreach(var college in Colleges) Open(college,"meal",Seats*(TermDays*2+1));
            foreach(var c in Children)
            {
                var p=c.Parents.First();
                c.Preference=Roll(2,p,"interest:"+c.Id)==0?"Mere":"Sword";
                c.Talent=Roll(101,p,"potential:"+c.Id);
                c.Focus=Bound((int)c.Parents.Average(x=>x.Diligent)/2+Roll(51,p,"focus:"+c.Id));
            }
        }

        void SchoolMorning()
        {
            int day=Now/Day%Cycle;
            if(day==TermDays)
            {
                GradeTerm();
                foreach(var c in Children.Where(x=>x.Campus!=""))
                {
                    Note(c.Name+" returned for vacation from "+c.Campus);
                    c.Campus="";
                    c.Returns++;
                }
            }
            if(day!=0) return;
            // Only buy missing board from food a local vendor can actually reach.
            if(Now>0)
            foreach(var college in Colleges)
            {
                int wanted=Seats*(TermDays*2+1)-Count(college,"meal");
                if(wanted<=0 || Count(college,"meal")>=TermDays*2+1) continue;
                foreach(var seller in People.Where(p=>!p.Travelling && (p.Skill("trade")>0 || p.Skill("cook")>0)))
                {
                    int stock=System.Math.Min(Reach(seller,"meal"),Spare(seller,"meal")-2-Lives[seller.Id].Children.Count);
                    int n=System.Math.Min(wanted,System.Math.Min(stock,Count(college,Copper)/Price["meal"]));
                    if(n<=0) continue;
                    Give(seller,college,"meal",n);
                    Move(college,seller.Id,Copper,n*Price["meal"]);
                    wanted-=n;
                }
            }
            // The trial term compresses time. Tuition buys a place on the whole course.
            if(Now>0)
            foreach(var p in People)
            {
                var life=Lives[p.Id];
                string fund="tuition:"+p.Id;
                if(life.Care<65 || p.Arrears>0 || p.Full<60 || Count(p.Id,Copper)<24 ||
                    !life.Children.Any(c=>c.Terms==0 && c.Age>=6) || Count(fund,Copper)>=Tuition) continue;
                Move(p.Id,fund,Copper,System.Math.Min(2,Tuition-Count(fund,Copper)));
            }
            foreach(var c in Children.Where(x=>x.Health>0 && x.Age>=10 && x.Age<=17)
                .OrderBy(x=>x.Terms).ThenByDescending(x=>x.Age).ThenBy(x=>x.Id,System.StringComparer.Ordinal))
            {
                string school=c.Preference;
                int size=Children.Count(x=>x.Campus==school);
                if(size>=Seats || Count(school,"meal")<(size+1)*(TermDays*2+1)) continue;
                var payers=(c.Guardian==null?c.Parents:new System.Collections.Generic.List<Person>{c.Guardian}).Where(People.Contains).Select(p=>new {p, cash=System.Math.Max(0,Count(p.Id,Copper)-p.Arrears-3-
                    Lives[p.Id].Children.Count*Price["meal"])}).ToList();
                int fee=c.Terms>0?0:c.Noble?NobleTuition:c.Sponsor!=null?0:Tuition;
                if(payers.Count==0 || payers.Sum(x=>x.cash+Count("tuition:"+x.p.Id,Copper))<fee) continue;
                int due=fee;
                foreach(var payer in payers)
                {
                    string fund="tuition:"+payer.p.Id;
                    int saved=System.Math.Min(due,Count(fund,Copper));
                    Move(fund,school,Copper,saved);
                    due-=saved;
                }
                foreach(var payer in payers)
                {
                    int paid=System.Math.Min(due,payer.cash);
                    if(paid>0) Move(payer.p.Id,school,Copper,paid);
                    due-=paid;
                }
                c.PaidFee+=fee;
                c.Campus=school;
                c.Terms++;
                Note(c.Name+" enrolled at "+school+" for "+fee+" copper.");
            }
        }

        void Learn(Child c,bool tutorial=false)
        {
            if(c.Age<6 || c.Activity=="Sleeping") return;
            bool boarding=c.Campus!="";
            if(boarding)
            {
                c.Activity=Clock<540?"Dormitory duties":Clock<780?"Class":Clock<960?"Practice":"Free time";
                if(c.Noble && Clock>=1080 && Clock<1140) c.Activity="Private instruction";
                if(Clock==1020) c.Attention=Bound(c.Attention+16);
            }
            if(Now<c.SkippingUntil) { c.Activity="Skipping study"; return; }
            if(Now<c.TutorialUntil) c.Activity="Special tutorial";
            bool extra=boarding && c.Noble && Clock==1080;
            if(!extra && !tutorial && Clock!=540 && !(boarding && Clock==840)) return;
            int support=c.Guardian!=null ? c.Trust[c.Guardian.Id]/5 :
                c.Missing || c.Bereaved ? 0 : (int)c.Parents.Average(p=>Lives[p.Id].Care)/5;
            support+=c.Attention/5-c.Distress/3;
            int chance=Bound(c.Focus/2+support+(boarding?12:0)-(c.Full<40?35:0)-(100-c.Health)/2);
            if(Roll(100,c.Parents[0],"lesson:"+c.Id+":"+Now)>=chance)
            {
                c.Skipped++;
                c.SkippingUntil=Now+60;
                c.Activity="Skipping study";
                return;
            }
            if(extra) c.ExtraClasses++;
            if(tutorial) c.Tutorials++;
            c.Lessons++;
            c.Intelligence=Bound(c.Intelligence+1);
            if(!boarding)
            {
                var mentor=c.Guardian??c.Parents.FirstOrDefault(p=>People.Contains(p) && !p.Travelling && !p.Asleep);
                if(c.Age>=8 && mentor!=null && !mentor.Travelling && !mentor.Asleep)
                {
                    c.Apprenticeship=Lives[mentor.Id].Occupation;
                    c.Practice++;
                    c.Activity="Learning at "+mentor.Usual;
                }
                return;
            }
            if(c.Campus=="Mere") c.Magic=Bound(c.Magic+2);
            else c.Sword=Bound(c.Sword+2);
            if(c.Merit==0 && c.Magic+c.Sword>=20)
            {
                c.Merit++;
                Note(c.Name+" earned a practical distinction at "+c.Campus);
            }
        }
    }
}
