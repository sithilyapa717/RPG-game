using System;
using System.Linq;
using Aldermere.Town;

static class EstateChecks
{
    public static Region New()
    {
        var r=new Region(); r.Init(AppContext.BaseDirectory,1459); return r;
    }
    public static void Run()
    {
        var r=New();
        var p=r.List.First(x=>x.Partner!=null && x.Age<45);
        long cash=r.Money();
        p.Due=1; p.Birthday=1; int age=p.Age;
        r.Step();
        if(r.Births!=1 || p.Age!=age+1 || !p.Kin.Contains("born-1")) throw new Exception("birth");
        r.Die(p); r.Die(p);
        if(r.Money()!=cash || p.Coins!=0 || r.Residents["born-1"].Coins==0) throw new Exception("inheritance");
        var g=r.List.First(x=>x.Job=="guard" && x.Death==0);
        var pool=r.Areas[g.Area].Where(x=>x.Age>=18 && x.Death==0 && x!=g).ToList();
        var a=pool.First(x=>r.Roll(x.Id,33,100)<75);
        var v=pool.First(x=>x!=a);
        a.Bandit=true;
        int before=v.Coins, cases=r.Sentences;
        r.Road(a,v,g);
        if(v.Coins!=before || r.Sentences!=cases+1 || r.Money()!=cash || a.Jail<=r.Days) throw new Exception("restitution");
        Console.WriteLine("Estate checks passed");
    }
}

