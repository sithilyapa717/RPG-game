using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    /// What has to be done today besides the day's work. It is settled at dawn, so a day planned again after loading is the same day.
    [Flags] public enum Chore { None=0, Wash=1, TakeIn=2, Mend=4, Dress=8, Fetch=16, Chop=32, Stack=64, Bundle=128, Step=256 }
    /// What a smith or a weaver is needed for today.
    public enum Craftwork { None, Spin, Weave, Dye, Sew, Forge, Mend, Nails }

    public sealed partial class Citizen
    {
        public Chore DawnChore; public Craftwork DawnCraft;
        public int GearWear,GearMends,GearState;    // the tool they work with: minutes used, times mended, and 0 sound, 1 broken, 2 with the smith
        public int ClothesWorn;                     // days since the last new clothes
    }
    /// The real stock of one place's smiths and weavers. Every piece was made by somebody and goes to somebody.
    public sealed class Workshop
    {
        public int Iron=40,Wool=50,Yarn=16,Cloth=10,Dyed=8,Clothes=12,Tools=10,Shelf=10;
        public int SpinTime,WeaveTime,DyeTime,SewTime,ForgeTime,MendTime;
        public int ToolsMade,ToolsMended,ToolsSold,ClothesMade,ClothesSold,Broken; public string LastSmith,LastWeaver;
        public List<string> Waiting=new List<string>();     // whose tools lie at the forge
    }

    public sealed partial class Region
    {
        public Dictionary<string,Workshop> Workshops=new Dictionary<string,Workshop>();
        public Dictionary<string,int> Washed=new Dictionary<string,int>(),Hanging=new Dictionary<string,int>();  // by household: the day of the last wash, and the minute the washing went up
        public int OreTime,WoolTime,Ore,Fleeces,Tolls,Washes;
        const int SpinNeed=280,WeaveNeed=480,DyeNeed=110,SewNeed=480,ForgeNeed=200,MendNeed=60;

        public Workshop WorkshopOf(string area) { if(!Workshops.TryGetValue(area,out var w)) Workshops[area]=w=new Workshop(); return w; }
        public static bool Toolwork(string job)=>job=="farmer" || job=="labourer" || job=="woodworker" || job=="miner";
        int ToolLife(Citizen c)=>FullDay*(38+Roll2(c.Id,701,40));
        static int Every(string home) { int h=7; foreach(char x in home) h=unchecked(h*31+x); return 5+(h&0x7fffffff)%4; }

        // At dawn everybody knows what the day asks of them at home and at the bench.
        void DawnChores()
        {
            foreach(var c in List)
            {
                c.DawnChore=Chore.None; c.DawnCraft=Craftwork.None; if(c.Death!=0) continue;
                if(c.ClothesWorn==0) c.ClothesWorn=1+Roll2(c.Id,702,300); else c.ClothesWorn++;
                if(c.GearWear==0 && Toolwork(c.Job)) c.GearWear=1+Roll2(c.Id,705,ToolLife(c)-1); if(c.Age<18 || !Able(c)) continue;
                if(c.GearState==1 && c.Coins>=1) c.DawnChore|=Chore.Mend; if(c.ClothesWorn>=300 && c.Coins>=6) c.DawnChore|=Chore.Dress;
            }
            foreach(var home in Homes)
            {
                bool hung=Hanging.ContainsKey(home.Key); if(!Washed.TryGetValue(home.Key,out int last)) { if(home.Value.Count==0) continue; Washed[home.Key]=last=Days-Roll2(home.Key,703,Every(home.Key)); }
                bool due=Days-last>=Every(home.Key); if(!hung && !due) continue; Citizen best=null; int most=-1;
                foreach(var c in home.Value)
                {
                    if(c.Death!=0 || c.Age<14 || c.School!=null || c.Health<50 || !Able(c)) continue; int free=(c.Job=="domestic"?60:c.Age>=70 || c.Job=="retired"?50:c.Age<18?40:c.DawnCare?55:c.WorkSite!=null || c.Job=="guard"?0:20)+Roll(c.Id,704,25);
                    if(free>most) { most=free; best=c; }
                }
                if(best!=null) best.DawnChore|=(hung?Chore.TakeIn:0)|(due?Chore.Wash:0);
            }
            foreach(var area in Areas)
            {
                var w=WorkshopOf(area.Key); int smiths=0,weavers=0,shelf=w.Shelf=Math.Max(10,area.Value.Count/70); foreach(var c in area.Value) if(c.Death==0 && c.Age>=18) { if(c.Job=="smith" || c.Job=="farrier") smiths++; else if(c.Job=="weaver") weavers++; }
                // Ore and fleeces come in with the carts, no more than the miners and herders of the estate brought up.
                int iron=Math.Min(Ore,Math.Min(smiths*2,shelf*2-w.Iron)); if(iron>0) { w.Iron+=iron; Ore-=iron; } int wool=Math.Min(Fleeces,Math.Min(weavers*3,shelf*3-w.Wool)); if(wool>0) { w.Wool+=wool; Fleeces-=wool; }
                if(smiths+weavers==0) continue; int mend=w.Waiting.Count,forge=Math.Min(w.Iron,shelf-w.Tools),i=0;
                foreach(var c in area.Value)
                {
                    if(c.Death!=0 || c.Age<18) continue;
                    if(c.Job=="smith" || c.Job=="farrier") { if(mend>0) { c.DawnCraft=Craftwork.Mend; mend-=5; } else if(forge>0 && c.Job=="smith") { c.DawnCraft=Craftwork.Forge; forge-=2; } else c.DawnCraft=Craftwork.Nails; }
                    else if(c.Job=="weaver") { int k=(i+++Days*5)%17; c.DawnCraft=w.Clothes<shelf && w.Dyed>0 && k<5?Craftwork.Sew:w.Dyed<shelf && w.Cloth>0 && k<7?Craftwork.Dye:w.Cloth<shelf && w.Yarn>1 && k<12?Craftwork.Weave:Craftwork.Spin; }
                }
            }
        }

        // ---------- what the hours at work leave behind ----------
        void Crafted(Citizen c,int minutes)
        {
            if(Toolwork(c.Job) && c.GearState==0) { c.GearWear+=minutes; if(c.GearWear>=ToolLife(c)) { c.GearState=1; WorkshopOf(c.Area).Broken++; } }
            if(c.Job=="miner") { OreTime+=minutes; int n=OreTime/220; OreTime-=n*220; Ore=Math.Min(4000,Ore+n); return; }
            if(c.Job=="herder") { WoolTime+=minutes; int n=WoolTime/240; WoolTime-=n*240; Fleeces=Math.Min(6000,Fleeces+n); return; }
            if(c.DawnCraft==Craftwork.None) return; var w=WorkshopOf(c.Area);
            switch(c.DawnCraft)
            {
                case Craftwork.Spin: w.SpinTime+=minutes; while(w.SpinTime>=SpinNeed && w.Wool>0 && w.Yarn<w.Shelf*2) { w.SpinTime-=SpinNeed; w.Wool--; w.Yarn++; } w.SpinTime=Math.Min(w.SpinTime,SpinNeed); w.LastWeaver=c.Id; break;
                case Craftwork.Weave: w.WeaveTime+=minutes; while(w.WeaveTime>=WeaveNeed && w.Yarn>1 && w.Cloth<w.Shelf) { w.WeaveTime-=WeaveNeed; w.Yarn-=2; w.Cloth++; } w.WeaveTime=Math.Min(w.WeaveTime,WeaveNeed); w.LastWeaver=c.Id; break;
                case Craftwork.Dye: w.DyeTime+=minutes; while(w.DyeTime>=DyeNeed && w.Cloth>0 && w.Dyed<w.Shelf) { w.DyeTime-=DyeNeed; w.Cloth--; w.Dyed++; } w.DyeTime=Math.Min(w.DyeTime,DyeNeed); w.LastWeaver=c.Id; break;
                case Craftwork.Sew: w.SewTime+=minutes; while(w.SewTime>=SewNeed && w.Dyed>0 && w.Clothes<w.Shelf) { w.SewTime-=SewNeed; w.Dyed--; w.Clothes++; w.ClothesMade++; } w.SewTime=Math.Min(w.SewTime,SewNeed); w.LastWeaver=c.Id; break;
                case Craftwork.Forge: w.ForgeTime+=minutes; while(w.ForgeTime>=ForgeNeed && w.Iron>0 && w.Tools<w.Shelf) { w.ForgeTime-=ForgeNeed; w.Iron--; w.Tools++; w.ToolsMade++; } w.ForgeTime=Math.Min(w.ForgeTime,ForgeNeed); w.LastSmith=c.Id; break;
                case Craftwork.Mend:
                    w.MendTime+=minutes; while(w.MendTime>=MendNeed && w.Waiting.Count>0)
                    {
                        w.MendTime-=MendNeed; var id=w.Waiting[0]; w.Waiting.RemoveAt(0); if(!Residents.TryGetValue(id,out var owner) || owner.GearState!=2) continue; owner.GearState=0; owner.GearWear=1; owner.GearMends++; w.ToolsMended++;
                    }
                    w.MendTime=Math.Min(w.MendTime,MendNeed); w.LastSmith=c.Id; break;
            }
        }
        Citizen Maker(string area,string job,string last)
        {
            if(last!=null && Residents.TryGetValue(last,out var x) && x.Death==0 && x.Area==area && x.Job==job) return x; return Areas[area].Find(c=>c.Death==0 && c.Age>=18 && c.Job==job);
        }
        void Hand(Citizen from,Citizen to,int coins) { coins=Math.Min(coins,from.Coins); from.Coins-=coins; if(to!=null) to.Coins+=coins; else Treasury+=coins; }
        /// A worn tool is handed over the smith's counter. One that has been mended three times is not worth it again: then only a new one will do.
        internal void TakeToSmith(Citizen c)
        {
            if(c.GearState!=1) return; var w=WorkshopOf(c.Area); var smith=Maker(c.Area,"smith",w.LastSmith);
            if(smith==null) { c.GearState=0; c.GearWear=ToolLife(c)/2; c.GearMends++; return; } // no smith for miles: patched up at home, it will not last
            if(c.GearMends>=3 && w.Tools>0 && c.Coins>=4) { w.Tools--; w.ToolsSold++; Hand(c,smith,4); c.GearState=0; c.GearWear=1; c.GearMends=0; return; }
            Hand(c,smith,1); c.GearState=2; w.Waiting.Add(c.Id);
        }
        internal void BuyClothes(Citizen c)
        {
            var w=WorkshopOf(c.Area); if(w.Clothes<1 || c.Coins<3) return; w.Clothes--; w.ClothesSold++; Hand(c,Maker(c.Area,"weaver",w.LastWeaver),3); c.ClothesWorn=1;
        }
        internal void HangOut(Citizen c) { Hanging[c.Home]=Days*1440+Lived; Washed[c.Home]=Days; Washes++; }
        internal void TakeIn(Citizen c)=>Hanging.Remove(c.Home);
        internal void PayToll(Citizen c) { if(c.Coins<1) return; c.Coins--; Treasury++; Tolls++; }
        /// Work with a broken tool goes slower.
        static float Gear(Citizen c)=>Toolwork(c.Job) && c.GearState!=0?.88f:1;
    }
}
