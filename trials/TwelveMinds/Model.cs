using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Aldermere.Minds
{
    // Plain data. Nothing here knows any resident by name or trade.
    public sealed class Recipe
    {
        public string Id, Skill, Place;
        public int Level, Minutes, Cure, Mends;
        public bool Heavy;
        public List<KeyValuePair<string, int>> Inputs, Outputs;
    }

    public sealed class Offer // trade with travellers beyond the twelve
    {
        public bool Buys;
        public string Item, Skill, Place;
        public int Price, Daily, Left;
    }

    public sealed class Booking
    {
        public string Kind, By, To, Item;
        public int Every, First, Qty, Pay, Hours;
    }

    // One physical shield. Strength 2 is sound, 1 is bound with cloth, 0 is broken.
    public sealed class Gear
    {
        public string Id, Kind;
        public Person Owner, Holder;
        public const int WornOut = 5; // trips before it needs mending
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
        public void Shift(int trust, int warmth)
        {
            // Good opinions are earned more slowly near the top. Damage is felt in full.
            if (trust > 0) trust = (trust * (110 - Trust) + 59) / 60;
            if (warmth > 0) warmth = (warmth * (110 - Warmth) + 59) / 60;
            Trust = Math.Max(0, Math.Min(100, Trust + trust));
            Warmth = Math.Max(0, Math.Min(100, Warmth + warmth));
        }
    }

    // Something a person believes. It can be old, second hand or wrong.
    public sealed class Fact
    {
        public string Key, Kind, Text;
        public Person About;
        public string Item;
        public Promise Promise;
        public int Value, SeenAt, Hops;
        public Person Witness, HeardFrom;
        public Fact Told(Person teller)
        {
            var f = (Fact)MemberwiseClone();
            f.Hops++; f.HeardFrom = teller;
            return f;
        }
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
        public string Goal, Way, Verb, Place, Item;
        public int Minutes, Qty, Score;
        public Person With;
        public Recipe Recipe;
        public Promise Promise;
        public Gear Gear;
        public Offer Offer;
        public Fact Fact;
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
        public int Generous, Careful, Diligent, Social, Proud;
        public readonly Dictionary<string, int> Skills = new Dictionary<string, int>();
        public readonly Dictionary<Person, Bond> Bonds = new Dictionary<Person, Bond>();
        public readonly Dictionary<string, Fact> Facts = new Dictionary<string, Fact>();
        public readonly HashSet<string> Told = new HashSet<string>();
        public readonly HashSet<int> Judged = new HashSet<int>(); // promises whose outcome already changed an opinion
        public readonly Dictionary<string, int> Refused = new Dictionary<string, int>();
        public int Full = 130, Rest = 700, Company = 60; // 0-200, 0-800, 0-100
        public int Meals, HungryTicks, WorstHunger = 200, Arrears;
        public Option Doing; public Decision Current;
        public int Until; public bool Travelling, Asleep, Working, Heavy;
        public Dictionary<string, int> Lacks = new Dictionary<string, int>(); // item -> minute last found missing
        public string Home => "home:" + Household;
        public string First => Name.Split(' ')[0];
        public int Skill(string s) => s.Length == 0 ? 1 : Skills.TryGetValue(s, out var v) ? v : 0;
        public Bond Toward(Person other)
        {
            if (!Bonds.TryGetValue(other, out var b)) Bonds.Add(other, b = new Bond());
            return b;
        }
    }

    public sealed class Setup
    {
        public string Folder;
        public int Seed = 1459;
        public Action<World> Change; // applied to the opening state before the first minute
    }

    public static class Table
    {
        public static IEnumerable<string[]> Rows(string folder, string name) =>
            File.ReadLines(Path.Combine(folder, name + ".csv")).Skip(1)
                .Where(l => l.Trim().Length > 0).Select(l => l.TrimEnd('\r').Split(','));
        public static List<KeyValuePair<string, int>> Pairs(string text) =>
            text.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Split(':'))
                .Select(x => new KeyValuePair<string, int>(x[0], int.Parse(x[1]))).ToList();
    }
}
