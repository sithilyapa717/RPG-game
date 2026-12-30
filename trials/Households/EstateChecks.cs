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
        Console.WriteLine("Estate checks passed");
    }
}
