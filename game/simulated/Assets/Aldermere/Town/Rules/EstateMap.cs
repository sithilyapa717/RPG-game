using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    public sealed class EstateRoad
    {
        public string From,To;
        public float Metres;
    }

    // A read-only projection of existing citizens. Never create a second population.
    public readonly struct MapResident
    {
        public readonly string Id,Name,Area,Action,Home,Job;
        public readonly bool Detailed;
        public readonly float X,Z;
        public readonly bool Small,Hungry;
        static uint Hash(string key)
        {
            uint h=2166136261;
            foreach(char c in key) h=unchecked((h^c)*16777619);
            return h;
        }
        static float Offset(uint bits) => (bits%10001-5000f)/5000;
        public MapResident(string id,string name,string area,string home,string activity,int minute,bool small,bool hungry,string job=null)
        {
            Home=home; Job=job; Detailed=job==null; Id=id; Name=name; Area=area; Small=small; Hungry=hungry;
            uint h=Hash(home), who=Hash(id), work=Hash(id+"work");
            int begin=420+(int)(who%120), end=960+(int)(who%150);
            float blend=Math.Max(0,Math.Min(1,Math.Min(minute-begin,end-minute)/40f));
            if(small) blend*=.2f;
            float x=.60f*Offset(h)+.04f*Offset(who), z=.60f*Offset(h>>16)+.04f*Offset(who>>16);
            X=x+blend*(.65f*Offset(work)-x); Z=z+blend*(.65f*Offset(work>>16)-z);
            Action=activity;
        }
    }

    public sealed partial class LandSession
    {
        public Dictionary<string,EstateRoad> Roads=new Dictionary<string,EstateRoad>();
        public void MapEstate(IEnumerable<EstateRoad> roads)
        {
            var r=Town.EstateRegion;
            var graph=roads.ToDictionary(e=>e.From);
            if(graph.Count!=r.Areas.Count-1 || graph.ContainsKey(City)) throw new ArgumentException("Wrong road count");
            foreach(var area in r.Areas.Keys)
            {
                string at=area;
                for(int i=0;at!=City;i++)
                {
                    if(i>=graph.Count || !graph.TryGetValue(at,out var edge) || !(edge.Metres>0) || float.IsInfinity(edge.Metres))
                        throw new ArgumentException("Unreachable settlement "+area);
                    at=edge.To;
                }
            }
            if(graph[Village].To!=City) throw new ArgumentException("Missing Millbrook road");
            Connect(graph[Village].Metres);
            Roads=graph;
            r.OpenFamilies();
        }

        public IEnumerable<MapResident> Locals(string area)
        {
            var region=Town.EstateRegion;
            if(!region.Areas.TryGetValue(area,out var people)) yield break;
            foreach(var c in people)
            {
                if(c.Death!=0 || Away(c.Id)) continue;
                string activity=c.Jail>region.Days ? "Detained" : c.DrainUntil>region.Days ? "Drain fields" :
                    c.Hunger>0 ? c.Purpose??"Find food" : Town.Clock<360 || Town.Clock>=1320 ? "Rest" : c.Intention??c.Job;
                yield return new MapResident(c.Id,c.Name,area,c.Home,activity,Town.Clock,c.Age<12,c.Hunger>0,c.Job);
            }
            // The detailed households include residents of F120 and Ironhold.
            foreach(var p in Town.People)
                if(p.Id.StartsWith(area+"-",StringComparison.Ordinal)) yield return new MapResident(p.Id,p.Name,area,p.Household,Town.Lives[p.Id].Activity??p.At,Town.Clock,false,p.Full<30);
            foreach(var c in Town.Children)
                if(c.Died==0 && c.Id.StartsWith(area+"-",StringComparison.Ordinal)) yield return new MapResident(c.Id,c.Name,area,c.Home,c.Activity,Town.Clock,c.Age<12,c.Full<30);
        }
        public bool Away(string id) => Driver==id || Travelling.ContainsKey(id);
    }
}
