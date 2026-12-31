using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    public sealed class FlatPlan
    {
        public readonly TownPlan.Site House;
        public readonly string Family;
        public readonly int Floor,Style;
        public readonly List<Citizen> Members=new List<Citizen>();
        public const float Height=2.95f;
        public float Partition => -House.Hz+2.97f;
        public float TableWidth => Math.Min(1.55f,House.Hx-1.8f);
        public float TableDepth => Math.Min(.84f,(House.Hz-Partition-2.25f)*.48f);
        public float TableX => House.Hx-1.17f;
        public float TableZ => Partition+1.13f;
        public bool Mirrored => (Style&1)!=0;
        public float Side => Mirrored?-1:1;
        public int Columns => House.Hx>=3.15f?4:3;
        public FlatPlan(TownPlan.Site site,string family,int floor,int style)
        { House=site; Family=family; Floor=floor; Style=style; }
        public float BedX(int n)
        {
            int column=n%Columns;
            float x=column<2?House.Hx-.73f:House.Hx-1.82f;
            return column%2==0?-x:x;
        }
        public float BedZ => -House.Hz+1.27f;
        public float BedY(int n) => .46f+n/Columns*1.12f;
        public string Address => House.Id+" / floor "+(Floor+1);
    }
    public sealed partial class Routine
    {
        public readonly Dictionary<string,FlatPlan> Flats=new Dictionary<string,FlatPlan>();
        public readonly Dictionary<string,List<FlatPlan>> Buildings=new Dictionary<string,List<FlatPlan>>();
        void AssignFlats()
        {
            Buildings.Clear(); Flats.Clear();
            foreach(var c in People.OrderBy(c=>c.Home,StringComparer.Ordinal).ThenBy(c=>c.Id,StringComparer.Ordinal))
            {
                if(!Flats.TryGetValue(c.Home,out var flat))
                {
                    var building=Home(c);
                    if(!Buildings.TryGetValue(building.Id,out var list))
                        Buildings.Add(building.Id,list=new List<FlatPlan>());
                    flat=new FlatPlan(building,c.Home,list.Count,(int)(Hash(c.Home,92)%100000));
                    Flats.Add(c.Home,flat);
                    list.Add(flat);
                }
                flat.Members.Add(c);
            }
        }
        public bool Locked(string site,int day,float minute)
        {
            if(!Buildings.TryGetValue(site,out var flats)) return true;
            foreach(var flat in flats)
            foreach(var member in flat.Members)
            {
                if(member.Death!=0 || member.Age<14) continue;
                var s=See(member,day,minute);
                if(s.Site?.Id==site && s.Indoors && minute>=50 && minute<930 &&
                    (member.Debt==0 || member.Intelligence<45)) return false;
            }
            return true;
        }
    }
}
