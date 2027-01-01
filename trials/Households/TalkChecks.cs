using System; using System.Collections.Generic; using System.Diagnostics; using System.Linq; using Aldermere.Town;
/// Lives one real day on foot everywhere and looks at what people said to each other: whether it is true, varied, and changes anything.
static class TalkChecks
{
    // A few months in, people have lives behind them: births, deaths, debts and quarrels.
    static LandSession Later(int skip) { var s=new LandSession(System.IO.Path.Combine(AppContext.BaseDirectory,"Town"),1459){Waits=true}; for(int i=0;i<skip;i++) s.Town.EstateRegion.Step(); s.Wake(LivesChecks.Plans()); return s; }
    public static void Go(int days,int show,int skip)
    {
        var s=skip==0?LivesChecks.Session(1459,LivesChecks.Plans(),6,"C01"):Later(skip); var r=s.Town.EstateRegion; var watch=new Stopwatch(); int food=r.List.Sum(c=>c.Food); var about=new Dictionary<Topic,int>(); var first=new HashSet<string>(); var texts=new Dictionary<string,int>(); var shown=new List<string>(); int read=0,bad=0,longest=0; float over=0; long held=0;
        var seen=new HashSet<(string,int)>(); var hours=new int[24];
        for(int m=0;m<days*1440 && m<days*1440-420;m++)
        {
            watch.Start(); s.AdvanceMicros(60000000); watch.Stop(); int now=s.Town.Now%1440; if(m%3!=0) continue; int busy=0;
            foreach(var c in r.List)
            {
                if(c.Death!=0 || !r.Talking(c,r.Lived)) continue; busy++; if(!c.TalkLead || !seen.Add((c.Id,c.TalkDay*1440+c.TalkAt))) continue; held++; about.TryGetValue(c.TalkAbout,out int n); about[c.TalkAbout]=n+1;
                var b=r.Residents[c.TalkWith]; if(b.TalkWith!=c.Id || b.TalkAt!=c.TalkAt || b.TalkLead) { bad++; continue; } if(held%7!=0) continue;
                var lines=Speech.Of(r,c,b); read++; if(lines.Count<3) bad++; over=Math.Max(over,lines[lines.Count-1].To); foreach(var l in lines) { longest=Math.Max(longest,l.Text.Length); texts.TryGetValue(l.Text,out n); texts[l.Text]=n+1; if(l.Text.Contains("  ")||l.Text.Contains("{")||l.Text.Contains("null")||l.Text.Contains("copper copper")) { bad++; Console.WriteLine("BAD "+l.Text); } }
                if(about[c.TalkAbout]<=7*Math.Max(1,show) && shown.Count<400 && !shown.Exists(x=>x.StartsWith("["+c.TalkAbout+"]"))) shown.Add("["+c.TalkAbout+"] "+c.Name+", "+c.Age+" "+c.Job+" / "+b.Name+", "+b.Age+" "+b.Job+"\n"+string.Join("\n",lines.Select(l=>"   "+(l.Lead?Speech.First(c.Name):Speech.First(b.Name))+": "+l.Text+"  ("+l.Tone+")")));
            }
            hours[now/60]=Math.Max(hours[now/60],busy);
        }
        if(show>0) foreach(var x in shown) Console.WriteLine(x);
        int after=r.List.Sum(c=>c.Food); Console.WriteLine("talks "+r.TalksHeld+" in "+days+" day(s), "+(r.TalksHeld/(double)days/r.List.Count(c=>c.Death==0)).ToString("0.0")+" each a day; food shared "+r.FoodGiven+", comforted "+r.Comforted+", made up "+r.MadeUp);
        Console.WriteLine("most talking at once by hour from 06:00: "+string.Join(" ",hours)); Console.WriteLine(string.Join(", ",about.OrderByDescending(x=>x.Value).Select(x=>x.Key+" "+x.Value)));
        Console.WriteLine("read "+read+", different lines "+texts.Count+", longest "+longest+" letters, ends at "+over.ToString("0.0")+" s, wrong "+bad+", rules took "+watch.Elapsed.TotalSeconds.ToString("0.0")+" s"); Console.WriteLine("most repeated: "+string.Join(" | ",texts.OrderByDescending(x=>x.Value).Take(6).Select(x=>x.Value+"x "+x.Key)));
        if(bad>0 || r.TalksHeld==0) { Console.WriteLine("FAILED"); Environment.ExitCode=1; } else Console.WriteLine("PASSED");
    }
}
