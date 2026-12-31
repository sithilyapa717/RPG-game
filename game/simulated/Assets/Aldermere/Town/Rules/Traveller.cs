using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    public sealed partial class World
    {
        public Region EstateRegion;
        public string Stop="gate", Destination="";
        public float Walked;
        public Dictionary<string,int> Rapport=new Dictionary<string,int>();
        public List<string> FieldNotes=new List<string>();
        public HashSet<string> ReadRecords=new HashSet<string>();
        public string Investigate()
        {
            if(EstateRegion==null || Destination!="") return "Finish walking first.";
            if(Stop!="office" && Stop!="forge" && Stop!="gate") return "Try the letter office, forge or west gate.";
            foreach(var w in EstateRegion.Works)
            for(int i=0;i<w.History.Count;i++)
            {
                var e=w.History[i];
                string source=e.Event.StartsWith("Lost") || e.Event=="Recovered"?"gate":
                    w.Kind=="Blade" && i==0?"forge":"office";
                string key=w.Id+"/"+i;
                if(source!=Stop || !ReadRecords.Add(key)) continue;
                var actor=EstateRegion.Residents[e.Actor];
                string action=e.Event;
                foreach(string prefix in new[]{"Learned from ","Inherited from "})
                    if(action.StartsWith(prefix) && EstateRegion.Residents.TryGetValue(action.Substring(prefix.Length),out var teacher))
                        action=prefix+teacher.Name;
                string line="Day "+e.Day+" • "+w.Title+" • "+actor.Name+" • "+action;
                FieldNotes.Add(line);
                return line;
            }
            return "No unread records here.";
        }

        public void StartEstate(string folder,int seed)
        {
            SetUpHomes(folder);
            EnableSchools();
            EstateRegion=new Region();
            EstateRegion.Init(folder,seed,new HashSet<string>(ById.Keys.Concat(Children.Select(c=>c.Id))));
            foreach(var pupil in Children) pupil.Noble=EstateRegion.Roll(pupil.Home,749,100)<2;
            Open("traveller","meal",6);
            Open("traveller",Copper,20);
            Audit();
        }

        public string BuyMeal()
        {
            if(Destination!="") return "Finish walking first.";
            int price=Price["meal"];
            if(Count("traveller",Copper)<price) return "You cannot afford another meal.";
            var vendor=People.FirstOrDefault(p=>p.At==Stop && !p.Travelling && !p.Asleep &&
                (p.Skill("trade")>0 || p.Skill("cook")>0) && p.Full>=40 &&
                Reach(p,"meal")>0 && Spare(p,"meal")>1+Lives[p.Id].Children.Count);
            if(vendor==null) return "No seller with spare food here.";
            Give(vendor,"traveller","meal",1);
            Move("traveller",vendor.Id,Copper,price);
            Note("Traveller bought a meal from "+vendor.Name);
            return vendor.First+" sold you a meal for "+price+" copper.";
        }

        public string OfferMeal(Citizen receiver)
        {
            var r=EstateRegion;
            if(receiver==null || receiver.Death!=0 || r==null || !r.Residents.TryGetValue(receiver.Id,out var current) ||
               current!=receiver || r.Haul?.Away(receiver.Id)==true) return "They are no longer here.";
            if(Count("traveller","meal")<=0) return "No meals left.";
            var dependent=r.Homes[receiver.Home].Where(c=>c!=receiver && c.Death==0 && c.Hunger>0 && c.Age<18 &&
                c.Area==receiver.Area && r.Haul?.Away(c.Id)!=true).OrderByDescending(c=>c.Hunger).FirstOrDefault();
            bool share=receiver.Age>=18 && dependent!=null && (receiver.Hunger==0 || receiver.Loyalty>=80);
            var eater=share?dependent:receiver;
            if(eater.Hunger==0 && eater.Food>=5) return receiver.Name+" already has enough. Try another household.";
            Use("traveller","meal",1);
            string action;
            if(eater.Hunger>0)
            {
                eater.Hunger=0; r.Consumed++;
                action=share?"shared your meal with "+eater.Name:"ate your meal";
            }
            else { eater.Food++; action="saved your meal for later"; }
            Rapport.TryGetValue(receiver.Id,out int trust);
            Rapport[receiver.Id]=Bound(trust+8);
            r.RememberShock(receiver,"I "+action);
            if(share) r.RememberShock(eater,"Received the traveller's meal from "+receiver.Name);
            string result=receiver.Name+" "+action+".";
            Note(result); return result;
        }

        public string OfferMeal(Child child)
        {
            if(child==null || child.Died!=0 || child.Campus!="" || !Children.Contains(child)) return "They are away.";
            if(Count("traveller","meal")<=0) return "No meals left.";
            if(child.Full>=120) return child.Name+" is full.";
            Use("traveller","meal",1);
            child.Full+=Food["meal"]; child.Meals++; child.Distress=System.Math.Max(0,child.Distress-5);
            Note("Traveller gave "+child.Name+" a meal.");
            return child.Name+" ate your meal.";
        }

        public string Meet(Person p,bool offer)
        {
            if(p==null || p.At!=Stop || Destination!="" || p.Asleep || p.Travelling) return "Find an awake neighbour at your stop.";
            if(offer)
            {
                if(Count("traveller","meal")==0) return "No meals left.";
                Move("traveller",p.Id,"meal",1);
                Rapport.TryGetValue(p.Id,out int score);
                Rapport[p.Id]=Bound(score+8);
                Note("Traveller gave "+p.Name+" a meal.");
                return p.First+" accepted food. Trust "+Rapport[p.Id];
            }
            var child=Lives[p.Id].Children.OrderBy(x=>x.Full).FirstOrDefault();
            return p.First+" — "+(child==null ? p.Dream?.Why??"Good day." :
                child.Campus!="" ? child.Name+" is studying at "+child.Campus :
                child.Distress>30 ? child.Name+" needs company." :
                "We have "+Portions(p)+" portions at home.");
        }
    }
}
