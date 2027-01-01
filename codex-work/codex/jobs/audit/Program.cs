using System;
using System.IO;
using System.Linq;
using Aldermere.Town.Editing;
class Audit {
 static void Main(string[] args){
 var root=Path.Combine(args[0],"Assets/StreamingAssets/Town");
 var tmp=Directory.CreateDirectory("generated").FullName;
 foreach(var f in new[]{"paths.csv","places.csv"}) File.Copy(Path.Combine(root,f),Path.Combine(tmp,f),true);
 var original=Directory.CreateDirectory("baseline").FullName;
 foreach(var f in new[]{"paths.csv","places.csv"}) File.Copy(Path.Combine(root,f),Path.Combine(original,f),true);
 Console.WriteLine("Original "+OriginalLayout.Write(original));
 Console.WriteLine(TownLayout.Write(tmp));
 Console.WriteLine("Layout flags "+string.Join(",",TownLayout.Problems));
 foreach(var f in new[]{"buildings.csv","walls.csv","streets.csv","links.csv"}){
 var old=File.ReadAllLines(Path.Combine(root,f));var fresh=File.ReadAllLines(Path.Combine(tmp,f));
 var basis=File.ReadAllLines(Path.Combine(original,f));
 var changed=fresh.Except(basis).ToArray();
 Console.WriteLine($"Shipped CSV vs baseline differences {basis.Except(old).Count()}");
 Console.WriteLine($"{f} {basis.Length} -> {fresh.Length}, changed or added {changed.Length}");
 foreach(var row in changed.Take(3))Console.WriteLine(row);
 }
 }
}
