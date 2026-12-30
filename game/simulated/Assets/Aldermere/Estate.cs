using System;
using System.Collections.Generic;

namespace Aldermere
{
    // One record per resident, independent of GameObjects and camera position.
    public sealed class Resident
    {
        public readonly string Id, Site, Home, Name, Role, Parent1, Parent2;
        public readonly int Age, Offset;
        public int Coins, Hunger, Meals, Shifts, Contacts, Pantry;
        public string Activity = "At home", LastContact = "None yet";
        public readonly Queue<string> Memories = new Queue<string>();
        public Resident(string[] fields, int index)
        {
            Id=fields[0]; Site=fields[1]; Home=fields[2]; Age=int.Parse(fields[3]);
            Name=fields[4]; Role=fields[6]; Parent1=fields[7]; Parent2=fields[8];
            Offset=index%30;
            Coins=index%13; Hunger=40+index%30; Pantry=index%4;
        }
        public void Remember(string entry)
        {
            if(Memories.Count==6) Memories.Dequeue();
            Memories.Enqueue(entry);
        }
    }

    public sealed class Estate
    {
        public const int End=8*1440;
        public readonly List<Resident> People = new List<Resident>(16000);
        public readonly Dictionary<string, Resident> Index = new Dictionary<string,Resident>();
        public readonly Dictionary<string,List<Resident>> Sites = new Dictionary<string,List<Resident>>();
        public readonly List<string> Ledger = new List<string>();
        readonly Dictionary<string,List<Resident>> homes = new Dictionary<string,List<Resident>>();
        public int ReliefMeals;
        readonly Dictionary<string,int> relief = new Dictionary<string,int>();
        public int Minute {get; private set;}
        public int Meals, Missed, Conversations, Wages, FoodReceipts;
        public int Carrier=24, Shop, Deposit, Rivets=2;
        public bool HasShield, Ready, Collected, Discharged;
        public string Shield="Awaiting inspection";
        public Resident Smith => Index["C01-0305-2"];
        public string Clock => Stamp(Minute);
        public static string Stamp(int minute)
        {
            int m=minute+360;
            return $"{10+m/1440} Reaping   {m/60%24:00}:{m%60:00}";
        }
        public Estate(string[] csv)
        {
            for(int i=1;i<csv.Length;i++)
            {
                if(string.IsNullOrWhiteSpace(csv[i])) continue;
                var fields=csv[i].Split(',');
                if(fields.Length!=9) throw new FormatException("Roster column count at line "+(i+1));
                var p=new Resident(fields,People.Count);
                People.Add(p); Index.Add(p.Id,p);
                if(!Sites.TryGetValue(p.Site,out var site)) Sites.Add(p.Site,site=new List<Resident>());
                site.Add(p);
                if(!homes.TryGetValue(p.Home,out var house)) homes.Add(p.Home,house=new List<Resident>());
                house.Add(p);
            }
            if(People.Count!=16000 || Sites.Count!=200 || Smith.Name!="Runa Pell" || Smith.Role!="smith")
                throw new FormatException("Expected the Aldermere 418 opening roster.");
            foreach(var p in People)
                foreach(var id in new[]{p.Parent1,p.Parent2})
                    if(id.Length>0 && (!Index.TryGetValue(id,out var parent) || parent.Age<p.Age+18))
                        throw new FormatException("Invalid parent for "+p.Id);
            // Trial reserve per site for eight days. No replenishment in this slice.
            foreach(var site in Sites) relief[site.Key]=site.Value.Count*5;
            // Runa bought porridge at 05:45 before the opening snapshot.
            Smith.Coins=7; Smith.Hunger=33; Smith.Pantry=1;
            Smith.Remember("05:45   Paid 2 copper for porridge");
            Ledger.Add("10 Reaping   06:00   Three Nails opens");
        }
        void Log(string text)
        {
            var entry=Clock+"   "+text;
            Ledger.Add(entry); Smith.Remember(entry);
        }
        public void Advance(int minutes)
        {
            if(minutes<0) throw new ArgumentOutOfRangeException(nameof(minutes));
            int target=Minute+Math.Min(minutes,End-Minute);
            while(Minute<target)
            {
                Minute++;
                // One half-hour review per resident, staggered across the minute wheel.
                for(int i=Minute%30;i<People.Count;i+=30) Review(People[i],i);
                Workshop();
                if(Minute==End)
                {
                    Discharged=true;
                    Ledger.Add(Clock+"   Tavia lost in the discharge. No intervention in this trial.");
                    Ledger.Add("Evidence: tally case at lower grate, practice drum at Three Nails.");
                }
            }
        }
        void Review(Resident p,int index)
        {
            int hour=(Minute+360-p.Offset)/60%24;
            bool first=(Minute+360-p.Offset)%60==0;
            p.Hunger=Math.Min(100,p.Hunger+2);
            if(hour<6 || hour>=22) { p.Activity="Sleeping"; return; }
            if(first && (hour==7 || hour==12 || hour==19) && p.Hunger>=30)
            {
                var relatives=homes[p.Home];
                Resident supplier=null;
                foreach(var r in relatives)
                    if(r.Pantry>0){supplier=r;break;}
                string source;
                if(supplier!=null)
                {
                    supplier.Pantry--;
                    source="Household pantry";
                }
                else
                {
                    if(p.Coins>=2) supplier=p;
                    else foreach(var r in relatives)
                        if(r.Age>=18 && r.Coins>=2){supplier=r;break;}
                    if(supplier!=null)
                    {
                        supplier.Coins-=2; FoodReceipts+=2;
                        source=supplier==p?"Bought meal for 2c":"Meal paid by "+supplier.Name;
                    }
                    else if((hour==12 || p.Hunger>=75) && relief[p.Site]>0)
                    {
                        // Track uncovered relief demand separately from shop receipts.
                        relief[p.Site]--; ReliefMeals++;
                        source="Community meal";
                    }
                    else
                    {
                        Missed++; p.Activity="Seeking food";
                        p.Remember(Clock+"   Missed meal. No portion or cash.");return;
                    }
                }
                p.Hunger=Math.Max(0,p.Hunger-40); p.Meals++; Meals++;
                p.Activity="Eating"; p.Remember(Clock+"   "+source);
                return;
            }
            if(p==Smith && hour>=6 && hour<18){p.Activity="Three Nails";return;}
            if(p.Role=="dependent" || p.Role=="retired") {p.Activity="At home";return;}
            if(hour>=8 && hour<16)
            {
                if(p.Hunger>=90) {p.Activity="Too hungry to work";return;}
                p.Activity=p.Role=="learner"?"Studying":"Working";
                if(first && hour==15 && p.Role!="learner")
                {
                    p.Coins+=12; Wages+=12; p.Shifts++;
                    p.Remember(Clock+"   Shift paid 12 copper");
                }
                return;
            }
            if(hour==18)
            {
                p.Activity="Market";
                var neighbors=Sites[p.Site];
                var other=neighbors[(index+Minute/1440+1)%neighbors.Count];
                if(first && other!=p && other.Activity=="Market")
                {
                    p.LastContact=other.Name; other.LastContact=p.Name;
                    p.Contacts++;other.Contacts++;Conversations++;
                    p.Remember(Clock+"   Spoke to "+other.Name);
                    other.Remember(Clock+"   Spoke to "+p.Name);
                }
                return;
            }
            p.Activity="At home";
        }
        void Workshop()
        {
            switch(Minute)
            {
                case 65: Log("Sword refused. Offer 68, minimum 80. No sale.");break;
                case 95:
                    Log("Shield SH17 inspected. Quote 20, counter 14.");
                    if(Carrier<6 || Rivets<2) { Log("Repair declined. Missing deposit or rivets.");break; }
                    Carrier-=6; Deposit=6; Rivets-=2; HasShield=true;
                    Shield="Deposit held";
                    Log("Agreed 18. Deposit 6 held. Two rivets reserved."); break;
                case 105: if(HasShield){Shield="Due 13 Reaping 07:45";Log("Bench booked. Due 13 Reaping 07:45.");}break;
                case 1440+525: if(HasShield){Shield="Strap cut";Log("Tenn finished cutting the strap.");}break;
                case 2880+570: if(HasShield){Shield="Riveted";Log("Rim secured. Test pending.");}break;
                case 4320+90:
                    if(HasShield){Ready=true; Shield="Ready";Log("Bench test passed. Balance 12.");}break;
                case 2880+360: Ledger.Add(Clock+"   Ansel leaves the upper deck open. No rubbing submitted.");break;
                case 4320+135:
                    if(Ready && HasShield && Carrier>=12)
                    {
                        Carrier-=12; Shop+=Deposit+12; Deposit=0; HasShield=false;
                        Collected=true; Shield="Collected"; Log("Returned SH17. Shop received 18 total.");
                    }
                    break;
            }
        }
    }
}
