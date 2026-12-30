using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Aldermere.Town
{
    // Plain data. No rule knows a resident, a building or an object by name.
    public sealed class Place
    {
        public string Id, Label;
        public float X, Z;
        public int Far; // minutes of road beyond the visible neighbourhood
        public bool Door, Locked, Forced;
        public bool Named => Label.Length > 0;
    }

    public sealed class Path
    {
        public string A, B;
        public int Minutes;
        public bool Closed;
        public string Key => A + "~" + B;
    }

    // A physical object. People look for what it can do, who may use it and whether it is free.
    public sealed class Thing
    {
        public string Id, Kind, Place;
        public Person Owner; // null means anyone may use it
        public List<string> Can;
        public int Slots;
        public float X, Z;
        public bool Broken;
        public readonly List<Person> Users = new List<Person>();
    }

    public sealed class Recipe
    {
        public string Id, Label, Skill, Place;
        public List<string> Needs;
        public int Level, Minutes, Cure, Mends;
        public bool Heavy, Tool;
        public List<KeyValuePair<string, int>> Inputs, Outputs, Required; // Required adds the working tool, which is not used up
    }

    public sealed class Offer // trade with people from beyond the neighbourhood
    {
        public bool Buys;
        public string Item, Skill, Place;
        public int Price, Daily, Left, Every, First, From, To;
        public bool Visitor => Every > 0;
    }

    public sealed class Booking
    {
        public string Kind, By, To, Item;
        public int Every, First, Qty, Pay, Hours;
    }

    // One physical shield. Strength 2 is sound, 1 is bound with cloth, 0 is broken.
    public sealed class Gear
    {
        public const int WornOut = 5;
        public string Id, Kind;
        public Person Owner, Holder;
        public int Wear, Patch, CuredAt;
        public int Strength(int now)
        {
            if (now < CuredAt || Wear >= (Patch == 1 ? 2 : WornOut)) return 0;
            return Patch == 1 ? 1 : 2;
        }
    }

    // One direction of a relationship. The other person keeps their own view.
    public sealed class Bond
    {
        public int Trust = 45, Warmth = 40;
        public int Owed; // favours this person owes me, negative when I owe them
        public string Why = "neighbours";
        public int LastTalkDay = -1;
        public bool Regret; // I know I let them down
        public void Shift(int trust, int warmth)
        {
            if (trust > 0) trust = (trust * (110 - Trust) + 59) / 60;
            if (warmth > 0) warmth = (warmth * (110 - Warmth) + 59) / 60;
            Trust = Math.Max(0, Math.Min(100, Trust + trust));
            Warmth = Math.Max(0, Math.Min(100, Warmth + warmth));
        }
    }

    // Something a person believes. It can be old, second hand or wrong.
    public sealed class Fact
    {
        public string Key, Kind, Text, Item;
        public Person About, Witness, HeardFrom;
        public Promise Promise;
        public Crime Crime;
        public int Value, SeenAt, Hops;
        public Fact Told(Person teller)
        {
            var f = (Fact)MemberwiseClone();
            f.Hops++; f.HeardFrom = teller;
            return f;
        }
    }

    // What truly happened. Nobody can read this. They need a fact about it.
    public sealed class Crime
    {
        public int Id, Qty, At;
        public string Item, Place;
        public Person Thief, Victim;
        public bool Settled;
    }

    // What the victim makes of it.
    public sealed class Grievance
    {
        public Crime Crime;
        public Person Suspect;
        public int Certainty, FoundAt;
        public readonly HashSet<string> Asked = new HashSet<string>(), Cleared = new HashSet<string>();
        public bool Reported, Closed;
    }

    public sealed class Ambition
    {
        public string Kind, Item, Why;
        public int Target, Progress, Since, DoneAt = -1;
        public Person With;
    }

    public enum PromiseState { Open, Kept, Broken, Released }

    public sealed class Promise
    {
        public int Id;
        public string Kind; // goods, mend, haul, supper, loan, repay
        public Person By, To; // To is null for travellers
        public string Item, Place;
        public int Qty, Pay, Deposit, Made, Due, FirstDue, Extended;
        public PromiseState State = PromiseState.Open;
        public Promise Parent, Child;
        public Gear Gear;
        public Recipe Recipe;
        public bool WorkDone, LateSeen;
        public string Purse => "held:" + Id;
        public string Crate => Parent != null ? Parent.Crate : "crate:" + Id;
        public Person Recipient => Parent != null ? Parent.To : To;
        public bool Open => State == PromiseState.Open;
    }

    // A feasible choice. Every candidate is scored on the same scale.
    public sealed class Option
    {
        public string Goal, Way, Verb, Place, Item, Swap;
        public int Minutes, Qty, Score, Urge;
        public Person With;
        public Recipe Recipe;
        public Promise Promise;
        public Gear Gear;
        public Offer Offer;
        public Fact Fact;
        public Grievance Wrong;
        public Block Block;
    }

    // Something physical stood in the way of a choice that still matters.
    public sealed class Block
    {
        public string Kind, Place, Need, Step; // locked or in use, and the spot outside where they stood
        public Option Wanted;
        public int Until;
    }

    public sealed class Decision
    {
        public int Minute;
        public Person Who;
        public Option Chosen;
        public List<Option> Rejected;
        public string Result = "under way";
    }

    public sealed class Person
    {
        public string Id, Name, Household, Usual, At;
        public int Generous, Careful, Diligent, Social, Proud, Honest;
        public readonly Dictionary<string, int> Skills = new Dictionary<string, int>(), Practice = new Dictionary<string, int>();
        public readonly Dictionary<Person, Bond> Bonds = new Dictionary<Person, Bond>();
        public readonly SortedDictionary<string, Fact> Facts = new SortedDictionary<string, Fact>(StringComparer.Ordinal);
        public readonly SortedDictionary<string, int> Lacks = new SortedDictionary<string, int>(StringComparer.Ordinal); // item -> minute last found missing
        public readonly HashSet<string> Told = new HashSet<string>(), Keys = new HashSet<string>(), Borrowed = new HashSet<string>();
        public readonly HashSet<string> Judged = new HashSet<string>(); // events whose outcome already changed an opinion
        public readonly Dictionary<string, int> Refused = new Dictionary<string, int>();
        public readonly List<Grievance> Wrongs = new List<Grievance>();
        public readonly List<Ambition> Ambitions = new List<Ambition>();
        public int Full = 130, Rest = 700, Company = 60; // 0-200, 0-800, 0-100
        public int Meals, HungryTicks, WorstHunger = 200, Arrears, ToolWear, LessonDay = -1;
        public bool Wary; // has been robbed, so locks up from now on
        public Option Doing; public Decision Current; public Block Block;
        public bool Travelling, Asleep, Working, Heavy, Fetching, Waiting;
        public int LegStart, Until, Leg, Phase, WaitSince;
        public List<string> Route;
        public Thing Station;
        public string Home => "home:" + Household;
        public string First => Name.Split(' ')[0];
        public string Box => "box:" + Id;
        public int Skill(string s) => s.Length == 0 ? 1 : Skills.TryGetValue(s, out var v) ? v : 0;
        public Ambition Dream => Ambitions.Count == 0 ? null : Ambitions[Ambitions.Count - 1];
        public Bond Toward(Person other)
        {
            if (!Bonds.TryGetValue(other, out var b)) Bonds.Add(other, b = new Bond());
            return b;
        }
    }

    public static class Table
    {
        public static IEnumerable<string[]> Rows(string folder, string name) =>
            File.ReadLines(System.IO.Path.Combine(folder, name + ".csv")).Skip(1)
                .Where(l => l.Trim().Length > 0).Select(l => l.TrimEnd('\r').Split(','));
        public static List<KeyValuePair<string, int>> Pairs(string text) =>
            Words(text).Select(x => x.Split(':')).Select(x => new KeyValuePair<string, int>(x[0], int.Parse(x[1]))).ToList();
        public static List<string> Words(string text) => text.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).ToList();
        public static int Number(string text) => text.Length == 0 ? 0 : int.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
        public static float Metres(string text) => float.Parse(text, System.Globalization.CultureInfo.InvariantCulture);
    }
}
