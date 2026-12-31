using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    // The physical neighbourhood: roads, doors, keys and things that can be used, shared, blocked or missing.
    public sealed partial class World
    {
        public const float MetresPerMinute = 12.5f; // the design's walking pace: 1.25 metres each real second at normal speed
        public readonly Dictionary<string, Place> Places = new Dictionary<string, Place>();
        public readonly List<Path> Paths = new List<Path>();
        public readonly List<Thing> Things = new List<Thing>();
        [Rebuilt] Dictionary<string, Dictionary<string, KeyValuePair<int, string>>> journeys = new Dictionary<string, Dictionary<string, KeyValuePair<int, string>>>();

        void LoadSpace(string f)
        {
            foreach (var r in Table.Rows(f, "places")) Places.Add(r[0], new Place { Id = r[0], Label = r[1], X = Table.Metres(r[2]), Z = Table.Metres(r[3]), Door = r[4] == "1", Far = Table.Number(r[5]) });
            foreach (var r in Table.Rows(f, "paths"))
            {
                Place a = Places[r[0]], b = Places[r[1]]; double metres = Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Z - b.Z) * (a.Z - b.Z));
                Paths.Add(new Path { A = r[0], B = r[1], Minutes = Math.Max(1, (int)Math.Ceiling(metres / MetresPerMinute)) + a.Far + b.Far });
            }
        }
        void LoadThings(string f)
        {
            var kinds = Table.Rows(f, "kinds").ToDictionary(r => r[0]);
            foreach (var r in Table.Rows(f, "things"))
            {
                var k = kinds[r[1]];
                Things.Add(new Thing { Id = r[0], Kind = r[1], Place = r[2], Owner = r[3].Length > 0 ? ById[r[3]] : null, X = Table.Metres(r[4]), Z = Table.Metres(r[5]), Can = Table.Words(k[1]), Slots = int.Parse(k[2]) });
            }
        }

        // ---- roads ----
        public Path Between(string a, string b) => Paths.First(x => x.A == a && x.B == b || x.A == b && x.B == a);
        public void Block(string a, string b, bool closed = true) { Between(a, b).Closed = closed; Note("The road between " + Named(a) + " and " + Named(b) + (closed ? " is blocked" : " is open again")); }
        string Named(string id) => Places[id].Named ? "the " + Places[id].Label : "junction " + id;

        // People plan with the roads they believe are open. A new barrier is a surprise until they reach it or hear about it.
        string Avoided(Person p) { string s = ""; foreach (var f in p.Facts.Values) if (f.Kind == "closed" && Now - f.SeenAt < Day) s += f.Text + ";"; return s; }
        Dictionary<string, KeyValuePair<int, string>> Journeys(string from, string avoid)
        {
            string key = from + "|" + avoid;
            if (journeys.TryGetValue(key, out var known)) return known;
            var best = new Dictionary<string, KeyValuePair<int, string>> { [from] = new KeyValuePair<int, string>(0, null) }; var open = new List<string> { from };
            while (open.Count > 0)
            {
                string at = open[0]; foreach (var x in open) if (best[x].Key < best[at].Key) at = x;
                open.Remove(at);
                foreach (var e in Paths)
                {
                    if (e.A != at && e.B != at || avoid.Contains(e.Key + ";")) continue;
                    string to = e.A == at ? e.B : e.A; int cost = best[at].Key + e.Minutes;
                    if (best.TryGetValue(to, out var b) && b.Key <= cost) continue;
                    best[to] = new KeyValuePair<int, string>(cost, at); if (!open.Contains(to)) open.Add(to);
                }
            }
            if (journeys.Count > 4000) journeys.Clear();
            journeys[key] = best; return best;
        }
        public int Travel(Person p, string to)
        {
            if (p.At == to) return 0;
            return Journeys(p.At == "road" ? "gate" : p.At, Avoided(p)).TryGetValue(to, out var x) ? x.Key : -1;
        }

        // A miner can haul up to three bars in the quarry handcart.
        // The existing order/pack/handover rules own the goods throughout.
        public int CartLoad(Person p)
        {
            if(p.Doing?.Verb=="unload" && p.Doing.Item!=null)
                return Count(p.Id+":cart",p.Doing.Item);
            return p.Usual=="quarry" ? Math.Min(3,Count(p.Id,"iron")):0;
        }
        int JourneyMinutes(Person p,Path link)
        {
            int cargo=Math.Min(3,CartLoad(p));
            return cargo==0 ? link.Minutes : link.Minutes+(link.Minutes*cargo+9)/10;
        }

        void Go(Person p, string to)
        {
            if (p.At == to) { p.Travelling = false; Inside(p); return; } // already through the door
            Leave(p);
            for (int tries = 0; tries < 6; tries++)
            {
                var j = Journeys(p.At, Avoided(p)); if (!j.ContainsKey(to)) { Fail(p, p.Doing, "no way there"); return; }
                var route = new List<string>(); for (string n = to; n != null; n = j[n].Value) route.Add(n);
                route.Reverse(); var first = Between(route[0], route[1]);
                if (first.Closed) { SeeBarrier(p, first); continue; } // visible from here, so plan again at once
                p.Route = route; p.Leg = 0; p.Travelling = true; p.LegStart = Now; p.Until = Now + JourneyMinutes(p,first); return;
            }
            Fail(p, p.Doing, "road blocked");
        }
        void SeeBarrier(Person p, Path x) => Learn(p, new Fact { Key = "closed:" + x.Key, Kind = "closed", Text = x.Key, SeenAt = Now, Witness = p });

        void Walk(Person p)
        {
            p.Leg++; p.At = p.Route[p.Leg];
            if (p.Leg == p.Route.Count - 1) { p.Travelling = false; Enter(p); return; }
            var next = Between(p.At, p.Route[p.Leg + 1]);
            if (next.Closed)
            {
                SeeBarrier(p, next); Tally("turned back at a barrier");
                string to = p.Route[p.Route.Count - 1]; p.Travelling = false; Go(p, to); return; // same errand, another way round
            }
            p.LegStart = Now; p.Until = Now + JourneyMinutes(p,next);
        }

        // ---- doors and keys ----
        void Enter(Person p)
        {
            var place = Places[p.At];
            if (place.Door && place.Locked)
            {
                if (p.Keys.Contains(place.Id) || People.Any(q => q != p && q.At == p.At && !q.Asleep && !q.Travelling && q.Keys.Contains(place.Id))) place.Locked = false;
                else
                {
                    if (p.Route != null && p.Route.Count > 1) p.At = p.Route[p.Route.Count - 2]; // still outside
                    Fail(p, p.Doing, "locked"); return;
                }
            }
            Inside(p);
        }
        void Inside(Person p)
        {
            Notice(p); Discover(p);
            if (p.Fetching) { p.Fetching = false; Pack(p, p.Doing); Go(p, p.Doing.Place); return; }
            Unpack(p); Begin(p);
        }
        void Leave(Person p)
        {
            var place = Places[p.At];
            if (place.Door && !place.Forced && p.Keys.Contains(place.Id) && (p.Careful >= 50 || p.Wary) && !People.Any(q => q != p && q.At == p.At && !q.Travelling)) place.Locked = true;
        }
        void LockIn(Person p) { var place = Places[p.At]; if (place.Door && !place.Forced && p.Keys.Contains(place.Id) && p.Careful >= 40) place.Locked = true; }
        IEnumerable<Person> Near(string place) => People.Where(w => !w.Asleep && w.At != "road" && w.Doing != null && (w.At == place || Math.Abs(Places[w.At].X - Places[place].X) + Math.Abs(Places[w.At].Z - Places[place].Z) < 26));
        void Clear(Person p, Block b) { p.Refused.Remove(Key(b.Wanted)); p.Block = null; }

        string Knock(Person p, Option o)
        {
            foreach (var q in People)
            {
                if (q.At != o.Block.Place || q.Travelling || !q.Keys.Contains(o.Block.Place)) continue;
                if (q.Asleep && q.Rest < 330) continue; // too deeply asleep to hear
                if (q.Asleep) { q.Current.Result = "woken by " + p.First; q.Doing = null; Rest(q); q.Toward(p).Shift(0, -3); Note(p.First + " knocked and woke " + q.First); }
                Places[o.Block.Place].Locked = false; Clear(p, o.Block); return null;
            }
            return "no answer";
        }

        // ---- objects ----
        public bool Allowed(Person p, Thing t) => t.Owner == null || t.Owner == p || t.Owner.Household == p.Household || p.Keys.Contains(t.Place);
        public Thing Find(Person p, string place, string can, bool free)
        {
            foreach (var t in Things) if (t.Place == place && !t.Broken && t.Can.Contains(can) && Allowed(p, t) && (!free || t.Users.Count < t.Slots)) return t;
            return null;
        }
        bool Free(Person p, string place, string can) => Find(p, place, can, true) != null;
        // Prefer your own bed or bench when there is one.
        bool Claim(Person p, string can)
        {
            if (p.Station != null && p.Station.Place == p.At && !p.Station.Broken && p.Station.Can.Contains(can)) return true; // the same object also does the next step
            Thing t = Things.FirstOrDefault(x => x.Owner == p && x.Place == p.At && !x.Broken && x.Can.Contains(can) && x.Users.Count < x.Slots) ?? Find(p, p.At, can, true);
            if (t == null) return false;
            Release(p); t.Users.Add(p); p.Station = t; return true;
        }
        void Release(Person p) { if (p.Station != null) { p.Station.Users.Remove(p); p.Station = null; } }

        // Where can this person do this work? Somewhere offering every capability, whatever the objects are called.
        public string Site(Person p, Recipe r)
        {
            if (r.Needs.Count == 0) return Travel(p, r.Place) < 0 ? null : r.Place;
            string best = null; int near = int.MaxValue;
            foreach (var place in Places.Values)
            {
                if (r.Place.Length > 0 && r.Place != place.Id || !place.Named) continue;
                bool all = true; foreach (var n in r.Needs) if (Find(p, place.Id, n, false) == null) { all = false; break; }
                if (!all) continue;
                int d = Travel(p, place.Id); if (d >= 0 && d < near) { near = d; best = place.Id; }
            }
            return best;
        }

        // ---- merchants from outside ----
        bool Visiting(Offer o) => o.Visitor && Today >= o.First && (Today - o.First) % o.Every == 0 && Clock < o.To && Clock >= o.From;
        bool Knows(Person p, Offer o) => !o.Visitor || p.Facts.ContainsKey("merchant:" + Today + o.Place);
        void Visitors()
        {
            var o = Offers.FirstOrDefault(x => x.Visitor && Today >= x.First && (Today - x.First) % x.Every == 0 && Clock == x.From); if (o == null) return;
            foreach (var x in Offers) if (x.Visitor && x.Place == o.Place && Visiting(x)) x.Left = x.Daily;
            Note("A merchant arrived at the " + Places[o.Place].Label); Tally("merchant visit");
            foreach (var p in People) // a merchant knocks for whoever keeps a stall here
            {
                if (p.Usual != o.Place || !p.Asleep) continue;
                if (p.Rest < 450) { Note(p.First + " slept through the merchant's knock"); Tally("slept through a merchant"); continue; }
                p.Current.Result = "woken by a merchant"; p.Doing = null; Rest(p); Learn(p, Merchant(p, o)); Note("The merchant's knock woke " + p.First);
            }
        }
        Fact Merchant(Person p, Offer o) => new Fact { Key = "merchant:" + Today + o.Place, Kind = "merchant", Text = o.Place, SeenAt = Now, Witness = p };
    }

    [AttributeUsage(AttributeTargets.Field)] public sealed class RebuiltAttribute : Attribute { } // not saved, recalculated when needed
}
