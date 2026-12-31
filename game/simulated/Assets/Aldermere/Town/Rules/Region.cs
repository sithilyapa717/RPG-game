using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    public sealed partial class Citizen
    {
        public string OtherParent,Id,Name,Home,Area,Job,A,B,Partner;
        public bool Bandit;
        public int Debt,Jail;
        public int Age,Birthday,Coins,Due,RestUntil,Death,Food=4,Hunger,Health=100;
        public List<string> Kin=new List<string>();
    }

    public sealed partial class Region
    {
        public Dictionary<string,Citizen> Residents=new Dictionary<string,Citizen>();
        public List<Citizen> List=new List<Citizen>();
        public int Days,Births,Deaths,Treasury,Seed;
        public List<string> News=new List<string>();
        public int Roll(string id,int salt,int sides)
        {
            uint h=unchecked((uint)(Seed+salt*7919));
            foreach(char c in id) h=unchecked((h^c)*16777619);
            h=unchecked((h^(uint)Days)*2654435761u);
            return (int)((h^(h>>16))%(uint)sides);
        }
        void Tell(string s)
        {
            if(News.Count>=48) News.RemoveAt(0);
            News.Add(Days+" "+s);
        }
        public void Init(string directory,int seed,HashSet<string> local=null)
        {
            Seed=seed;
            foreach(var f in Table.Rows(directory,"Residents"))
            {
                if(local!=null && local.Contains(f[0])) continue;
                var c=new Citizen{Id=f[0],Name=f[4],Age=int.Parse(f[3]),Area=f[1],Home=f[2],Job=f[6],A=f[7],B=f[8],
                    Birthday=1+Roll(f[0],7,365),Coins=5+Roll(f[0],12,36)};
                Residents.Add(c.Id,c); List.Add(c); Register(c);
                c.Bandit=c.Age>=18 && c.Job!="guard" && Roll(c.Id,31,500)==0;
                if(c.Age>=18 && Roll(c.Id,32,80)==0) c.Debt=25;
            }
            foreach(var c in List)
            {
                if(Residents.TryGetValue(c.A,out var a)) a.Kin.Add(c.Id);
                if(Residents.TryGetValue(c.B,out var b)) b.Kin.Add(c.Id);
                if(a!=null && b!=null && a!=b && a.Home==b.Home && a.Partner==null && b.Partner==null)
                { a.Partner=b.Id; b.Partner=a.Id; }
            }
            Healers();
            OpenMarkets();
            SurveyHousing(directory);
            Remember(); Wake();
        }
        public void Die(Citizen c,string cause="age",Citizen killer=null)
        {
            if(c.Death!=0) return;
            // Whoever falls during the day lies where they fell and is mourned in the evening.
            if(inDay && Everyday!=null) { if(c.Struck==0) { c.Struck=Days+1; c.StruckCause=cause; c.StruckBy=killer?.Id; } return; }
            c.Death=Days+1; c.Health=0; Deaths++;
            c.Coins+=c.Savings; c.Savings=0;
            PassFarm(c);
            var heirs=c.Kin.Select(k=>Residents[k]).Where(x=>x.Death==0).ToList();
            if(c.Partner!=null && Residents[c.Partner].Death==0) heirs.Add(Residents[c.Partner]);
            foreach(var work in Works)
            {
                if(work.Kind!="Blade" || work.Holder!=c.Id) continue;
                var bearer=heirs.OrderByDescending(x=>x.Skill).FirstOrDefault();
                PassRelic(work,c,bearer,cause);
            }
            for(int i=0;i<heirs.Count;i++)
            {
                int share=c.Coins/(heirs.Count-i);
                heirs[i].Coins+=share; c.Coins-=share;
            }
            Treasury+=c.Coins; c.Coins=0;
            Loss(c,cause,killer);
            Mourn(c);
            Tell(c.Name+" died from "+cause+". Living heirs "+heirs.Count);
        }
        // Sample the opening population across waiting, pregnancy and recovery.
        // Keep the same pair ordering and family interval as ordinary conception.
        internal void OpenFamilies()
        {
            foreach(var c in List)
            {
                if(c.Partner==null || string.CompareOrdinal(c.Id,c.Partner)>=0 || c.Due>0) continue;
                var p=Residents[c.Partner];
                if(!Free(c) || !Free(p) || c.Age<20 || p.Age<20 || c.Age>42 || p.Age>45 ||
                    c.Kin.Count>=6 || c.Health<75 || p.Health<75 || c.Hunger>0 || p.Hunger>0) continue;
                int youngest=c.Kin.Where(id=>Residents[id].Age==0).Select(id=>Residents[id].Birthday).DefaultIfEmpty(0).Max();
                if(youngest>0) { c.RestUntil=youngest; continue; }
                int stage=Roll(c.Id,901,FamilyInterval(c,p)+270+365);
                if(stage>=270) continue;
                c.Due=1+stage; c.OtherParent=p.Id;
            }
        }

        void Family(Citizen c)
        {
            if(c.Due==0 && (c.Partner==null || string.CompareOrdinal(c.Id,c.Partner)>=0)) return;
            var p=c.Partner==null?null:Residents[c.Partner];
            if(c.Due!=0)
            {
                if(c.Due>Days) return;
                c.Due=0; c.RestUntil=Days+365;
                var child=new Citizen{Id="born-"+(++Births),Name="Infant of "+c.Name,Area=c.Area,Home=c.Home,
                    Job="dependent",Noble=c.Noble || Residents[c.OtherParent??p.Id].Noble,A=c.Id,B=c.OtherParent??p.Id,Birthday=(Days-1)%365+1,Food=0};
                c.Kin.Add(child.Id); Residents[child.B].Kin.Add(child.Id); c.OtherParent=null;
                List.Add(child); Register(child); Residents.Add(child.Id,child);
                Tell(child.Name+" born in "+child.Area);
            }
            else if(p!=null && Free(p) && Free(c) && Days>=c.RestUntil && c.Age>=20 && p.Age>=20 && c.Age<=42 && p.Age<=45 &&
                c.Health>=75 && p.Health>=75 && c.Hunger==0 && p.Hunger==0 && c.Kin.Count<6 &&
                Roll(c.Id,9,FamilyInterval(c,p))==0)
            { c.Due=Days+270; c.OtherParent=p.Id; }
        }
        int FamilyInterval(Citizen a,Citizen b)
        {
            // Expected waiting time after recovery. Food security and work matter alongside cash.
            int wait=1250;
            if(a.Coins+b.Coins<24) wait+=320;
            if(a.Debt+b.Debt>0 || a.GriefUntil>Days || b.GriefUntil>Days) wait+=600;
            if(PriceIndex>=4) wait+=1200;
            if(a.Plot!=0 || b.Plot!=0) wait-=180;
            return Math.Max(240,wait-Room(a.Area));
        }

        public void Step() { Everyday?.Finish(); Routine.Still(Pass); Everyday?.Dawn(); }
        void Pass()
        {
            Days++;
            PlanDay();
            DistrictDay();
            WorkshopDay();
            HousingDay();
            int n=List.Count;
            for(int i=0;i<n;i++)
            {
                var c=List[i];
                if(c.Death!=0) continue;
                if((Days-1)%365+1==c.Birthday)
                {
                    c.Age++;
                    if(c.Age>=18 && c.Age<70) c.Experience++;
                    if(c.Age>=8 && c.Age<=18 && (c.Training>0 || c.SchoolDays>0))
                        c.Intelligence=Math.Min(98,c.Intelligence+(c.SchoolDays>0?2:1));
                    if(c.Age==18)
                    {
                        Graduate(c);
                    }
                    if(c.Age==70) PassFarm(c);
                    if(c.Age>=105 || (c.Age>=65 && Roll(c.Id,21,1000)<(c.Age-64)*3)) { Die(c); continue; }
                }
                if(c.Betrothed!=null && c.Wedding<=Days) Wedding(c);
                if(c.Death==0) Family(c);
            }
            SetOff();
            Economy();
            SetOff();
        }
        public long Money()=>List.Sum(x=>(long)x.Coins+x.Savings)+Treasury+SchoolFund+ForeignCoins+BuildingFund;
    }
}
