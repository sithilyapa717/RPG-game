using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aldermere.Town;

/// The player's side of the plan: rescue clock, clues, guild, fights, learning, ruins and saving.
static class JourneyChecks
{
    static readonly string root=AppContext.BaseDirectory;
    static int passed;
    static void Must(bool ok,string what) { if(!ok) throw new Exception("FAILED: "+what); passed++; Console.WriteLine("ok  "+what); }
    static Dictionary<string,float[]> spots; static Dictionary<string,string> names;
    static List<EstateRoad> roads;
    static LandSession New(int seed=1459)
    {
        if(roads==null)
        {
            roads=new List<EstateRoad>(); var c=System.Globalization.CultureInfo.InvariantCulture;
            foreach(var line in File.ReadLines(System.IO.Path.Combine(root,"LandPaths.txt")))
            {
                if(!line.StartsWith("road,")) continue; var f=line.Split(',',5); float m=0,px=0,pz=0; bool any=false;
                foreach(var q in f[4].Split(' ',StringSplitOptions.RemoveEmptyEntries)) { var v=q.Split(':'); float x=float.Parse(v[0],c),z=float.Parse(v[2],c); if(any) m+=LandSession.Apart(x,z,px,pz); px=x; pz=z; any=true; }
                roads.Add(new EstateRoad{From=f[1],To=f[2],Metres=m});
            }
            spots=Table.Rows(System.IO.Path.Combine(root,"Estate"),"areas").ToDictionary(r=>r[0],r=>new[]{Table.Metres(r[1]),Table.Metres(r[2])}); names=Table.Rows(System.IO.Path.Combine(root,"Estate"),"areas").ToDictionary(r=>r[0],r=>r[6]); spots["C01"]=new float[]{0,0}; names["C01"]="Aldermere";
        }
        var s=new LandSession(System.IO.Path.Combine(root,"Town"),seed); s.MapEstate(roads.Select(r=>new EstateRoad{From=r.From,To=r.To,Metres=r.Metres})); LandSession.Survey(spots); LandSession.Call(names); s.BeginJourney(System.IO.Path.Combine(root,"Estate")); return s;
    }
    static void To(LandSession s,int minute) { if(minute>s.Town.Now) s.AdvanceSeconds((minute-s.Town.Now)*60d); }
    static void See(LandSession s,string id) { var c=LandSession.Clues.Find(x=>x.Id==id); if(!s.Open(c)) throw new Exception("clue closed: "+id); s.Examine(c); }
    static void Pay(LandSession s,int n) { var rich=s.Town.EstateRegion.List.Where(c=>c.Death==0).OrderByDescending(c=>c.Coins).First(); rich.Coins-=n; s.Town.Earn(n); }

    public static void Run()
    {
        var s=New(); Must(World.Stamp(0)=="10 Reaping 06:00" && World.Stamp(LandSession.Discharge)=="18 Reaping 06:00" && World.Date(LandSession.FairDay)=="18 Hay" && World.Date(21*World.Day)=="1 Sheaf","the calendar has real months");
        Must(s.Purse==24 && s.You.Health==100 && s.You.Stamina==80 && s.You.Mana==60 && s.You.Focus==6,"you arrive with two silver and a rested body");
        Must(s.You.Beasts.Count>300 && s.You.Beasts.Values.Select(b=>b.Kind).Distinct().Count()>=170,"creatures live all over the map ("+s.You.Beasts.Count+")");
        Must(Lore.Ruins.Count==216 && Lore.Ruins.Values.All(d=>d.E!=0||d.N!=0),"all 216 ruins have a door on the land");
        int loops=0; foreach(var d in Lore.Ruins.Values) { var p=RuinPlan.Of(d); if(p.Prize==null || p.Reach(true).Count!=p.Rooms.Count) throw new Exception("unreachable room in "+d.Id); if(p.Ways.Any(w=>w.Gate) && (p.Lever==null || !p.Reach(false).Contains(p.Lever) || p.Reach(false).Contains(p.Prize))) throw new Exception("bad gate in "+d.Id); if(p.Rooms.GroupBy(r=>(r.Cx,r.Cz)).Any(g=>g.Count()>1)) throw new Exception("overlap in "+d.Id); if(p.Ways.Any(w=>Math.Abs(w.A.Cx-w.B.Cx)+Math.Abs(w.A.Cz-w.B.Cz)!=1)) throw new Exception("passage in "+d.Id); if(p.Ways.Count>=p.Rooms.Count) loops++; }
        Must(loops==18,"every room of every ruin can be reached, and all 18 complexes have two ways round");

        // Tavia: alone, one minute too late, by the watch, and never heard of.
        See(s,"letter"); Must(!s.Open(LandSession.Clues.Find(c=>c.Id=="vent")) && !s.Open(LandSession.Clues.Find(c=>c.Id=="sling")),"clues that build on others stay closed"); See(s,"tapping"); See(s,"vent"); Must(s.Hoist(false).Contains("private count"),"the hoist cannot be forced"); See(s,"spaces"); Must(s.HoistLeft(false)==30 && s.HoistLeft(true)==22,"thirty minutes alone, twenty-two with help");
        To(s,LandSession.Discharge-31); string end=null; int began=s.Town.Now; while(end==null) end=s.Hoist(false); Must(s.River.Safe && s.Town.Now==LandSession.Discharge-1 && s.Town.Now-began==30,"a solo start at 05:29 finishes at 05:59"); To(s,LandSession.Discharge+60); Must(!s.River.Lost && s.River.Flooded && s.You.Facts.Contains("tavia"),"the works still flood, but she is safe");
        s=New(); See(s,"tapping"); See(s,"vent"); See(s,"marks"); To(s,LandSession.Discharge-30); end=null; while(end==null) end=s.Hoist(false); Must(s.River.Lost && !s.River.Safe,"a solo start at 05:30 ties with the water and loses");
        Must(!s.Open(LandSession.Clues.Find(c=>c.Id=="case")),"nothing washes out while the water is high"); To(s,LandSession.Discharge+3*World.Day); See(s,"case"); See(s,"drum"); See(s,"inquest"); Must(s.You.Book.Any(e=>e.Tab=="Changes" && e.Text.StartsWith("The spare drum turned")),"three later finds show it could have been done");
        s=New(); Must(s.Dispatch_Crew().Contains("Which gallery"),"the watch needs a place"); See(s,"tapping"); See(s,"vent"); Must(s.Dispatch_Crew().Contains("setting"),"the watch needs the count"); See(s,"watchman"); s.Dispatch_Crew(); Must(s.River.CrewDue>0 && !s.River.Safe,"asking the crew is not a rescue"); To(s,s.Town.Now+100); Must(s.River.Safe && !s.River.BySelf,"a real crew can do it and gets the credit");
        s=New(); To(s,LandSession.Discharge+World.Day); Must(s.River.Lost && !s.You.Book.Any(e=>e.Text.Contains("Tavia") && e.Tab!="Now"),"a player who never looked is not told");

        // Guild: named money, other hands, licence.
        s=New(); var y=s.You; Must(y.Board.Count>=6 && y.Board.All(p=>p.Paid.Sum(g=>g.Value)==p.Pay) && y.Custody==y.Board.Sum(p=>p.Pay),"every notice is paid for by named people ("+y.Board.Count+")"); Must(s.Accept(y.Board[0]).Contains("members"),"members only"); s.Join(); var carry=y.Board.Find(p=>p.Kind=="Carry"); Must(carry!=null,"there is work for a beginner"); s.Accept(carry); int purse=s.Purse; Must(s.Collect().StartsWith("Nothing"),"no pay before the work"); s.HandOver(carry.Target); s.Collect(); int gain=s.Purse-purse; Must(gain==carry.Pay-carry.Fee && y.Service==1,"paid once, less the guild's share"); s.Collect(); Must(s.Purse-purse==gain,"never paid twice");
        Must(s.CanTry()!=null,"no test without service"); y.Service=6; Must(s.CanTry()==null && s.Tested(40).Contains("need") && y.Rank==0,"a poor test fails"); s.Tested(90); Must(y.Rank==1,"a good test earns grade E"); long coins=s.Town.EstateRegion.List.Sum(c=>(long)c.Coins); To(s,12*World.Day); Must(y.Board.Any(p=>p.Closed && p.Taker!="" && p.Taker!="you") || s.Bulletin.Any(b=>b.Contains(" finished: ")),"other people take and finish jobs"); Must(y.Custody==y.Board.Where(p=>!p.Closed).Sum(p=>p.Paid.Sum(g=>g.Value)),"the money in custody always matches the open notices"); s.Town.Audit();

        // The body, creatures and magic.
        s=New(); y=s.You; var glass=y.Beasts.Values.First(b=>b.Kind=="M001"); int blows=0; while(!s.Wound(glass,10,"beat")) blows++; Must(blows==3,"four staff blows for a glassback"); Must(!s.Wound(glass,10,"beat") && glass.Gone>0,"what is dead stays dead"); To(s,40*World.Day); Must(glass.Gone>0,"and does not come back"); for(int i=0;i<4;i++) s.Harm(20); Must(y.Down==0 && y.Health==20,"four rushes leave you standing"); s.Harm(20); Must(y.Down==1,"five do not"); s.Stabilise("Ann",6); Must(y.Down==0 && y.Health==10 && y.MostStamina(s.Town.Now)==50,"a helper can save you, but you stay weak for a day");
        Must(s.CannotCast("Gale stroke")!=null,"no magic without learning it"); s.BorrowWand(); int mana=y.Mana; Must(s.Cast("Lantern mote","yard")==null && y.Mana==mana-2 && y.Focus==5,"a borrowed wand makes a light"); int before=y.Skill("Lantern mote"); To(s,s.Town.Now+World.Day); for(int i=0;i<20;i++) s.Practise("Lantern mote","place"+i); Must(y.Skill("Lantern mote")==before+6,"six points a day at most"); s.BorrowWand(); Pay(s,200); int stock=y.Shelves["Slotted wand"]; s.Buy("Slotted wand","C01"); s.Buy("Charged ringstone","C01"); Must(y.Has("Slotted wand")==1 && y.Shelves["Slotted wand"]==stock-1,"the shop really runs down"); s.Teach("Gale stroke","test"); y.Mana=60; y.Focus=6; for(int i=0;i<3;i++) { string no=s.Cast("Gale stroke","c"+i); if(no!=null) throw new Exception(no); } Must(y.Loaded==0 && y.Has("Empty ringstone")==1 && s.Cast("Gale stroke","d")!=null,"three charges, then an empty stone"); s.Town.Audit();
        var calm=y.Beasts.Values.First(b=>b.Gone==0 && b.Kind=="M002"); s.Settle(calm); Must(calm.Calm && calm.Gone==0,"a creature can be settled without killing it");

        // Ruins.
        s=New(); y=s.You; var book=Lore.Ruins.Values.First(d=>d.FindKind=="book" && d.Id!="D001"); s.EnterRuin(book.Id); int guards=y.Beasts.Values.Count(b=>b.Ruin==book.Id); s.EnterRuin(book.Id); Must(guards>0 && y.Beasts.Values.Count(b=>b.Ruin==book.Id)==guards,"a ruin keeps the creatures it had"); s.Find(book.Id,true); Must(y.Can(book.Find) && !s.State(book.Id).Taken,"a copy teaches and leaves the book"); s.Find(book.Id,false); Must(s.Find(book.Id,false).Contains("empty"),"a thing can be taken once"); s.Return(book.Area); Must(s.State(book.Id).Settled && y.Service==2,"giving it back is remembered");
        foreach(var d in Lore.Ruins.Values) { s.EnterRuin(d.Id); s.Find(d.Id,false); } Must(Lore.Ruins.Values.Where(d=>d.FindKind=="legendary").All(d=>y.Has(d.Find)==1),"all nine legendary weapons exist once");

        // The fair, and a save in the middle of everything.
        s=New(); s.Gather("counterbook"); s.Gather("gauge"); s.File_(); s.Back("repair"); See(s,"tapping"); See(s,"vent"); See(s,"marks"); for(int i=0;i<7;i++) s.Hoist(false); s.EnterRuin("D013"); string file=System.IO.Path.GetTempFileName(); s.Save(file); var t=LandSession.Load(file); File.Delete(file); Must(t.River.Pawl==7 && t.You.Beasts.Count==s.You.Beasts.Count,"half-done work is saved"); To(s,30*World.Day); To(t,30*World.Day); Must(Print(s)==Print(t),"a loaded game continues exactly the same");
        Console.WriteLine(passed+" checks passed");
    }
    public static void Fair() { var s=New(); s.Gather("counterbook"); s.Gather("gauge"); s.File_(); s.Back("repair"); To(s,LandSession.FairDay+60); Must(s.River.Fair=="repair","evidence and support carry the repair at the fair on 18 Hay"); s.Town.Audit(); s=New(); To(s,LandSession.FairDay+60); Must(s.River.Fair!="" && s.River.Fair!="repair","without evidence the town decides something else: "+s.River.Fair); s.Town.Audit(); }
    static string Print(LandSession s) { var r=s.Town.EstateRegion; return string.Join("|",s.You.Board.Select(p=>p.Id+p.Title+p.Taker+p.Closed))+s.You.Book.Count+"/"+s.You.Custody+"/"+s.You.GuildFund+"/"+s.You.Mana+"/"+r.List.Sum(c=>(long)c.Coins*31+c.Health+c.Food)+"/"+s.Bulletin.LastOrDefault()+string.Join(",",s.You.Deeds.Select(d=>d.Heard.Count)); }
}
