using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    // A crime happens at one minute in one place, and whoever stood there saw it or did not. That is all the watch can ever find out.
    // Somebody has to report it. An officer walks to the place and to the doors of the people who were there, hears what each of them really knows, and only then has a name or has none.
    // The name can be the wrong one. Whoever is named has to be found at home, is walked to the cells, and is judged three days later on what has been said by then.
    public sealed partial class Citizen
    {
        public int Record;                              // how often convicted
        public int Cell,DawnCell;                       // which cell of the castle, 0 for none
        public int Seized,Escort; public float SeizedAt; public string SeizedBy;  // the day after which this day was cut short, the minute, and by whom
        public int Sentence;                            // days that begin tomorrow morning
        public int Vengeful;                            // until this day they mean to harm their rival when they meet
        public string DawnDuty; public bool DawnFreed;  // what the law wants of them today; let out this morning
    }

    /// One thing one person said.
    public sealed class Clue { public string From,About,Look,Why; public int Weight,Day; }

    public sealed partial class Inquiry
    {
        // Suspect is the truth, which only the rules know. Named is whom the watch believes it was.
        public int Number,Minute,Taken,Reported,Looked,Held,Misses,Silent,Sentenced;
        public string Kind,Area,Place,Named,Outcome;
        public List<string> Saw=new List<string>(),Glimpsed=new List<string>(),Present=new List<string>(); // who stood close, who stood further off, everybody who was there
        public List<string> Asked=new List<string>(),Missed=new List<string>(),There=new List<string>(),Cleared=new List<string>();
        public List<Clue> Clues=new List<Clue>();
        public bool Killing=>Kind==null || Kind=="homicide";
    }
    public sealed partial class Council { public string Constable; }

    /// Who was where when it happened.
    public sealed class CrimeScene { public string Place; public float Minute; public List<(Citizen Who,float Far)> Near=new List<(Citizen,float)>(); }

    public sealed partial class Region
    {
        public int CaseNumber,Arrests,Wrongful,Unsolved,LetGo,Killings;
        public const int Enough=50; const int Close_=7,Distant=18,Hearing=3,Patience=45;
        /// Told at the minute when somebody is taken away, so that the rest of their day and the officer's can be walked.
        [Rebuilt] public Action<Citizen,Citizen,float> Taken;

        static bool Sworn(Citizen c)=>c.Job=="guard" || c.Job=="watch" || c.Job=="warden";
        bool Serving(Citizen c)=>Free(c) && c.Age>=18 && c.Age<70 && !c.Bandit && c.Jail<=Days;
        /// What a stranger can say about somebody: about how old, and dressed for which trade.
        public static string Look(Citizen c)=>(c.Age<30?"a young ":c.Age<50?"a grown ":"an old ")+(c.Job??"person");
        /// Whether one of them can put a name to the other's face.
        bool Knows(Citizen a,Citizen b)=>Everyday==null || Close(a,b) || a.Rival==b.Id || b.Rival==a.Id || Areas[a.Area].Count<150 && a.Area==b.Area || a.Met.Contains(b.Id) || b.Met.Contains(a.Id);

        // ---------- what happened ----------
        Inquiry Open(string kind,Citizen culprit,Citizen victim,string motive,int taken,Citizen witness,CrimeScene scene)
        {
            var f=new Inquiry{Number=++CaseNumber,Kind=kind,Suspect=culprit.Id,Victim=victim.Id,Motive=motive,Taken=taken,Opened=Days,Area=culprit.Area,Place=scene?.Place,Minute=(int)(scene?.Minute??0)};
            bool Fits(Citizen w)=>w!=null && w!=culprit && w!=victim && w.Death==0 && w.Struck==0 && w.Age>=10;
            f.Present.Add(culprit.Id);
            if(scene!=null) foreach(var (who,far) in scene.Near) { if(!Fits(who) || f.Present.Contains(who.Id)) continue; f.Present.Add(who.Id); if(far<=Close_) f.Saw.Add(who.Id); else if(far<=Distant) f.Glimpsed.Add(who.Id); }
            else if(Fits(witness) && witness.Age>=16 && witness.Area==culprit.Area && Free(witness)) { f.Saw.Add(witness.Id); f.Present.Add(witness.Id); }
            if(kind!="homicide") { f.Saw.Insert(0,victim.Id); f.Present.Add(victim.Id); }
            f.Witness=f.Saw.FirstOrDefault(x=>x!=victim.Id);
            // Somebody lying dead in the street is seen by everybody. A robbery nobody hears of unless the one who was robbed goes to the watch.
            if(kind=="homicide" ? scene!=null || f.Saw.Count>0 : Everyday==null) Report(f); Cases.Add(f); return f;
        }
        void Report(Inquiry f) { if(f.Reported!=0) return; f.Reported=Math.Max(1,Days); Reports++; }
        /// An officer who stands there and sees it does not have to ask anybody.
        Citizen OnTheSpot(Citizen culprit,Citizen victim,Citizen witness,CrimeScene scene)
        {
            if(scene==null) return witness!=null && witness!=culprit && witness!=victim && Sworn(witness) && witness.Area==culprit.Area && Serving(witness)?witness:null;
            foreach(var (who,far) in scene.Near) if(far<=12 && Sworn(who) && who!=culprit && who!=victim && Serving(who)) return who; return null;
        }

        // ---------- the morning at the watch ----------
        void Inquiries()
        {
            foreach(var c in List) if(c.DawnDuty!=null) c.DawnDuty=null;
            for(int i=0;i<Cases.Count;i++)
            {
                var f=Cases[i]; if(f.Number==0) Adopt(f); if(f.Closed!=0) continue;
                if(f.Named!=null && Residents[f.Named].Death!=0) { Shut(f,"died before the hearing"); continue; }
                if(f.Held!=0) { if(Days>=f.Held+Hearing) { Hear(f); continue; } }
                else if(f.Reported!=0 && Days-f.Reported>Patience) { Unsolved++; Shut(f,f.Named==null?"never found out":"never caught"); Tell("Nobody was brought to the cells for what happened to "+Residents[f.Victim].Name); continue; }
                if(f.Reported==0 && f.Killing) Report(f); // found dead the morning after
                if(f.Reported==0)
                {
                    var hurt=Residents[f.Victim]; if(hurt.Death!=0 || Days-f.Opened>8) { Shut(f,"never reported"); continue; }
                    if(Close(hurt,Residents[f.Suspect])) { Shut(f,"kept in the family"); continue; } Order(hurt,"report",f,null); continue;
                }
                var officer=Officer(f); if(officer==null) continue; f.Officer=officer.Id; var todo=Todo(f); foreach(var (verb,who) in todo) Order(officer,verb,f,who);
            }
            Cases.RemoveAll(f=>f.Closed!=0 && !f.Killing && Days-f.Closed>90);
            // In long trials without a map nobody walks anywhere. The first errand of the day is simply done.
            if(Everyday==null) foreach(var c in List) if(c.DawnDuty!=null) { Duty(c,0,null,_=>true); c.DawnDuty=null; }
        }
        // A case from a saved game that was begun before the watch asked questions.
        void Adopt(Inquiry f)
        {
            f.Number=++CaseNumber; f.Kind="homicide"; f.Area=Residents[f.Suspect].Area; f.Reported=Math.Max(1,f.Opened); if(f.Closed!=0) return; f.Looked=f.Reported; if(!f.Present.Contains(f.Suspect)) f.Present.Add(f.Suspect); if(f.Witness!=null && !f.Saw.Contains(f.Witness)) { f.Saw.Add(f.Witness); f.Present.Add(f.Witness); }
        }
        void Shut(Inquiry f,string outcome) { f.Closed=Days; f.Outcome=outcome; }
        static void Order(Citizen c,string verb,Inquiry f,string who) { string one=verb+":"+f.Number+":"+who; c.DawnDuty=c.DawnDuty==null?one:c.DawnDuty+";"+one; }

        /// Who looks into it. The city has its watch. Everywhere else the neighbours have sworn in one of their own.
        Citizen Officer(Inquiry f)
        {
            bool Good(Citizen c)=>c!=null && c.Death==0 && c.Area==f.Area && Serving(c) && c.Id!=f.Named && c.Id!=f.Victim && !c.DawnFreed;
            if(f.Officer!=null && Residents.TryGetValue(f.Officer,out var now) && Good(now)) return now;
            Citizen best=null; int least=int.MaxValue; foreach(var g in Areas[f.Area]) { if(!Sworn(g) || !Good(g) || g.Id==f.Suspect) continue; int load=Cases.Count(x=>x.Closed==0 && x.Officer==g.Id)*1000+Roll(g.Id,1501+f.Number,997); if(load<least) { least=load; best=g; } }
            if(best!=null) return best; var c=Constable(f.Area); return Good(c)?c:null;
        }
        /// The neighbour who keeps the peace where there is no watch. Farms are too small for one.
        public Citizen Constable(string area)
        {
            var council=Councils[area]; var people=Areas[area]; if(people.Count<30) return null; if(council.Constable!=null && Residents.TryGetValue(council.Constable,out var now) && now.Death==0 && now.Area==area && now.Age<70 && now.Jail<=Days && !now.Bandit) return now;
            Citizen best=null; foreach(var c in people) if(Serving(c) && c.Age>=24 && c.Age<62 && c.Record==0 && (best==null || c.Influence+c.Intelligence>best.Influence+best.Intelligence)) best=c; council.Constable=best?.Id; return best;
        }

        // What is the next thing to do about it, from what is known so far?
        List<(string Verb,string Who)> Todo(Inquiry f)
        {
            var list=new List<(string,string)>(); int asks=Everyday==null?1:2;
            if(f.Held==0 && f.Named==null) { Weigh(f,out string name,out int sure); if(name!=null && sure>=Enough) f.Named=name; }
            if(f.Held==0 && f.Named!=null)
            {
                var c=Residents[f.Named]; if(c.Jail>Days) { f.Held=Days; return list; } // sits already, for something else
                list.Add((f.Misses%3==2?"await":"catch",c.Id)); return list;
            }
            if(f.Looked==0) { list.Add(("look",null)); if(Everyday==null) return list; }
            foreach(var id in f.Saw.Concat(f.Glimpsed).Concat(f.There)) { if(list.Count(x=>x.Item1=="ask")>=asks) break; if(f.Asked.Contains(id) || id==f.Officer || id==f.Named && f.Held!=0 || f.Missed.Count(x=>x==id)>=5 || list.Any(x=>x.Item2==id)) continue; var w=Residents[id]; if(w.Death==0 && w.Area==f.Area) list.Add(("ask",id)); }
            // An officer who was there knows what they saw.
            if(f.Officer!=null && f.Saw.Contains(f.Officer) && !f.Asked.Contains(f.Officer)) Hearken(f,Residents[f.Officer]);
            return list;
        }

        // ---------- what is done on the way ----------
        /// Does errand number n of today. Meets tells whether somebody is really there now. True when it is done with.
        internal bool Duty(Citizen c,int n,CrimeScene now,Func<Citizen,bool> meets)
        {
            if(c.DawnDuty==null) return true; var all=c.DawnDuty.Split(';'); if(n>=all.Length) return true; var part=all[n].Split(':'); int number=int.Parse(part[1]); var f=Cases.Find(x=>x.Number==number); if(f==null || f.Closed!=0) return true;
            Residents.TryGetValue(part[2],out var who); if(part[0]!="report" && !Able(c)) return true;
            switch(part[0])
            {
                case "report": Report(f); Tell(c.Name+" told the watch of a robbery"); return true;
                case "look": f.Looked=Days; return true;
                case "ask": if(f.Asked.Contains(who.Id)) return true; if(!Able(who) || !meets(who)) return false; Hearken(f,who); return true;
                case "catch": case "await":
                    if(f.Held!=0 || f.Named!=who.Id) return true; if(!Able(who) || !meets(who)) return false; Seize(who,c,now?.Minute??0); f.Held=Days; Tell(c.Name+" took "+who.Name+" to the cells"); return true;
            }
            return true;
        }
        /// The officer leaves without having met anybody.
        internal void Vain(Citizen c,int n)
        {
            if(c.DawnDuty==null) return; var all=c.DawnDuty.Split(';'); if(n>=all.Length) return; var part=all[n].Split(':'); int number=int.Parse(part[1]); var f=Cases.Find(x=>x.Number==number); if(f==null || f.Closed!=0) return;
            if(part[0]=="ask" && !f.Asked.Contains(part[2])) f.Missed.Add(part[2]); else if((part[0]=="catch" || part[0]=="await") && f.Held==0) f.Misses++;
        }
        // Somebody tells what they know. It can be nothing, a description, a name, or the wrong name.
        void Hearken(Inquiry f,Citizen w)
        {
            f.Asked.Add(w.Id); var who=Residents[f.Suspect]; bool saw=f.Saw.Contains(w.Id),glimpsed=f.Glimpsed.Contains(w.Id); if(w==who) return;
            void Say(string about,string look,int weight,string why)=>f.Clues.Add(new Clue{From=w.Id,About=about,Look=look,Weight=weight,Why=why,Day=Days});
            if((saw || glimpsed) && w.Id!=f.Victim && Close(w,who)) { f.Silent++; Say(null,null,0,"would rather not say"); return; }
            foreach(var id in f.Present) if(id!=w.Id && id!=f.Victim && !f.There.Contains(id) && Residents.TryGetValue(id,out var p) && Knows(w,p)) f.There.Add(id);
            if(saw) { if(Knows(w,who)) Say(who.Id,null,60,"saw the face"); else Say(null,Look(who),0,"saw a stranger"); }
            else if(glimpsed)
            {
                // From the other side of the square one young smith looks like another.
                string like=Look(who); Citizen taken=Knows(w,who)?who:null; if(taken==null) foreach(var id in f.Present) if(id!=who.Id && id!=w.Id && id!=f.Victim && Residents.TryGetValue(id,out var p) && Look(p)==like && Knows(w,p)) { taken=p; break; }
                if(taken!=null) Say(taken.Id,null,40,"thinks it was them"); else Say(null,like,0,"saw somebody from afar");
            }
        }
        /// Adds up what has been said. Only people somebody has spoken of can come out of it.
        internal void Weigh(Inquiry f,out string name,out int sure)
        {
            var sum=new SortedDictionary<string,int>(StringComparer.Ordinal); foreach(var c in f.Clues) if(c.About!=null) { sum.TryGetValue(c.About,out int had); sum[c.About]=had==0?c.Weight:had+c.Weight/2; }
            var victim=Residents[f.Victim]; var looks=f.Clues.Where(c=>c.Look!=null).Select(c=>c.Look).Distinct().ToList();
            if(looks.Count>0)
            {
                var like=f.There.Where(id=>looks.Contains(Look(Residents[id]))).ToList(); bool known=like.Count==0; if(known) like=Areas[f.Area].Where(c=>c.Record>0 && c.Death==0 && c.Id!=f.Victim && looks.Contains(Look(c))).Select(c=>c.Id).ToList(); // nobody there fits, so the watch thinks of its old acquaintances
                foreach(var id in like)
                {
                    var c=Residents[id]; if(!known && f.Saw.Contains(id) && f.Clues.Any(x=>x.From==id && x.Weight>0)) continue; int w=30+(like.Count==1?15:0)+(c.Record>0?10:0)+(f.Killing?victim.Rival==id || c.Rival==f.Victim?20:0:c.Debt>c.Coins?10:0); sum.TryGetValue(id,out int had); sum[id]=had+w;
                }
            }
            name=null; sure=0; foreach(var x in sum) if(x.Value>sure && !f.Cleared.Contains(x.Key) && Residents[x.Key].Death==0) { name=x.Key; sure=x.Value; }
        }

        // ---------- the cells ----------
        void Seize(Citizen c,Citizen officer,float minute)
        {
            Arrests++; c.Jail=Days+Hearing+1; if(c.Cell==0) c.Cell=Cellar(c); if(Everyday==null || !inDay) return;
            c.Seized=Days+1; c.SeizedAt=minute; c.SeizedBy=officer.Id; officer.Escort=Days+1; officer.SeizedAt=minute; Taken?.Invoke(c,officer,minute);
        }
        // Two pallets to a cell, but nobody shares one while another stands empty.
        int Cellar(Citizen c)
        {
            if(c.Area!=LandSession.City) return 0; var used=new int[Gaol.Cells+1]; foreach(var x in Areas[c.Area]) if(x.Cell>0 && x!=c) used[x.Cell]++; int best=1; for(int i=1;i<used.Length;i++) if(used[i]<used[best]) best=i; return best;
        }
        // Three days later everything said so far is heard at the court. What came to light in the meantime can clear somebody.
        void Hear(Inquiry f)
        {
            var c=Residents[f.Named]; Weigh(f,out string name,out int sure);
            if(name!=c.Id || sure<Enough)
            {
                f.Cleared.Add(c.Id); f.Held=0; f.Misses=0; f.Named=sure>=Enough?name:null; LetGo++; if(!Cases.Any(x=>x!=f && x.Closed==0 && x.Held!=0 && x.Named==c.Id) && c.Sentence==0) c.Jail=Days; Tell(c.Name+" was let go, it was somebody else"); return;
            }
            Convict(f,c); var victim=Residents[f.Victim]; Residents.TryGetValue(f.Officer??"",out var officer); Tell(c.Name+(f.Killing?" was sentenced for the death of ":" was sentenced for robbing ")+victim.Name+(officer!=null?" after "+officer.Name+" had asked around":""));
        }
        void Convict(Inquiry f,Citizen c)
        {
            int days=f.Killing?365:10+15*Math.Min(4,c.Record); c.Jail=Math.Max(c.Jail,Days+days); c.Record++; f.Named=c.Id; f.Sentenced=days; if(f.Killing) Convictions++; else Sentences++;
            bool right=f.Suspect==c.Id; if(!right) Wrongful++; if(!f.Killing) Restore(c,Residents[f.Victim],f.Taken); Shut(f,right?"solved":"the wrong one was sentenced");
        }
        void Restore(Citizen c,Citizen victim,int taken)
        {
            int back=Math.Min(c.Coins,taken); c.Coins-=back; if(victim.Death==0) victim.Coins+=back; else Treasury+=back; int fine=Math.Min(c.Coins,2); Treasury+=fine; c.Coins-=fine;
        }
        /// Whoever is stopped on a road far from any cell begins the sentence the next morning.
        public void Sentenced(Citizen c,int days) { Sentences++; c.Record++; if(Everyday==null) c.Jail=Math.Max(c.Jail,Days+days); else c.Sentence=Math.Max(c.Sentence,days); }
        void DawnWatch()
        {
            foreach(var c in List)
            {
                if(c.Death!=0) { c.Cell=c.DawnCell=0; continue; } bool was=c.DawnJail>Days-1 && c.DawnJail>0 || c.Seized==Days && Days>0;
                if(c.Sentence>0) { c.Jail=Math.Max(c.Jail,Days+c.Sentence); c.Sentence=0; }
                if(c.Jail>Days && c.Cell==0) c.Cell=Cellar(c); c.DawnFreed=was && c.Jail<=Days; if(c.Jail<=Days && !c.DawnFreed) c.Cell=0; c.DawnCell=c.Cell;
            }
        }
    }
}
