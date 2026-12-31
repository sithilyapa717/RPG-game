using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    /// <summary>One paid notice. The copper was taken from named people when it went up and waits in custody.</summary>
    public sealed class Posting { public int Id, Posted, Until, Pay, Fee, Rank, DoneAt; public string Kind, Title, Why, Area, Target, Taker = ""; public bool Yours, Ready, Closed; public List<KeyValuePair<string, int>> Paid = new List<KeyValuePair<string, int>>(); }

    public sealed partial class LandSession
    {
        const int Most = 14;
        void OpenBoard() { for (int i = 0; i < 10; i++) PostJob(i); }
        void BoardTick()
        {
            var y = You; int now = Town.Now;
            foreach (var p in y.Board.Where(p => !p.Closed).ToList())
            {
                if (p.Kind == "Remove" && y.Beasts.TryGetValue(p.Target, out var b) && (b.Gone != 0 || b.Calm)) { if (p.Yours) p.Ready = true; else if (p.Taker == "") Refund(p); }
                if (p.DoneAt > 0 && now >= p.DoneAt) Rival(p); if (!p.Closed && now >= p.Until && !p.Ready) { if (p.Yours) Write("Changes", "Too late: " + p.Title + ".", "Guild board"); Refund(p); }
            }
            if (now % World.Day != 180) return; y.Board.RemoveAll(p => p.Closed && now - p.Until > 3 * World.Day); foreach (var p in y.Board.Where(p => !p.Closed && !p.Yours && p.Taker == "" && now - p.Posted > World.Day).ToList()) if (Lore.Hash(p.Title, Day, 100) < 30) Claim(p); for (int i = 0; y.Board.Count(p => !p.Closed) < Most && i < 3; i++) PostJob(i);
        }
        /// <summary>Somebody with a need finds the money, alone or together with neighbours. Without money there is no notice.</summary>
        void PostJob(int salt)
        {
            var y = You; var r = Town.EstateRegion; if (Spots == null) return; int id = ++y.Issued; string key = "job" + id; int kind = Lore.Hash(key, salt, 100); var p = new Posting { Id = id, Posted = Town.Now, Until = Town.Now + (6 + Lore.Hash(key, 2, 8)) * World.Day };
            var places = Spots.Keys.Where(a => r.Areas.ContainsKey(a)).OrderBy(a => Apart(Spots[a][0], Spots[a][1], 0, 0)).ToList(); string near = places[Lore.Hash(key, 3, Math.Min(id < 8 ? 24 : 120, places.Count))];
            if (kind < 45)
            {
                var b = Nearest(near, x => x.Ruin == "" && !x.Asleep && !y.Board.Any(q => !q.Closed && q.Target == x.Id)); if (b == null) return; var k = Lore.Kinds[b.Kind]; p.Kind = "Remove"; p.Target = b.Id; p.Area = Around(b.E, b.N); p.Rank = Math.Max(0, k.Rank - 1); p.Pay = new[] { 12, 24, 36, 60, 110, 180, 300 }[k.Rank]; p.Title = "Make the land safe from a " + k.Name.ToLowerInvariant() + " near " + Name(p.Area); p.Why = Capital(k.Trace) + ". Warning sign: " + k.Warning + ". Known way round a fight: " + k.Response + ".";
            }
            else if (kind < 80)
            {
                if (near == City) return; p.Kind = "Carry"; p.Area = p.Target = near; float km = Apart(Spots[near][0], Spots[near][1], 0, 0) / 1000; p.Pay = 6 + (int)(km / 2); p.Title = "Carry a sealed packet to " + Name(near); p.Why = "Straight-line distance " + (int)Math.Round(km) + " km. Hand it over in the settlement, then settle at any inn.";
            }
            else
            {
                var d = Lore.Ruins.Values.Where(x => x.E != 0 && x.Id != "D001" && !State(x.Id).Copied && !State(x.Id).Taken && !y.Board.Any(q => !q.Closed && q.Target == x.Id)).OrderBy(x => Apart(x.E, x.N, 0, 0)).Skip(Lore.Hash(key, 5, 30)).FirstOrDefault(); if (d == null) return; p.Kind = "Survey"; p.Target = d.Id; p.Area = d.Area; p.Rank = d.Scope == "delve" ? 1 : d.Scope == "vault" ? 2 : 3; p.Pay = p.Rank * 30; p.Title = "Bring a rubbing from the old place near " + Name(d.Area); p.Why = "It lies " + Direction(d.Area, d.E, d.N).Replace("of here", "of " + Name(d.Area)) + ". Look for this: " + d.Trace + ".";
            }
            if (!Collect(p, p.Kind == "Carry" ? City : p.Area)) return; p.Fee = Math.Max(1, p.Pay / 12); y.Board.Add(p);
        }
        bool Collect(Posting p, string from)
        {
            var r = Town.EstateRegion; int left = p.Pay; var give = new List<KeyValuePair<Citizen, int>>(); foreach (var c in r.Areas[from].Concat(from == City ? Enumerable.Empty<Citizen>() : r.Areas[Catchment(from)]).Where(c => r.Available(c) && c.Hunger == 0 && c.Coins >= 8).OrderByDescending(c => c.Coins).ThenBy(c => c.Id, StringComparer.Ordinal)) { if (left == 0) break; if (give.Any(g => g.Key == c)) continue; int n = Math.Min(left, Math.Max(1, c.Coins / 4)); give.Add(new KeyValuePair<Citizen, int>(c, n)); left -= n; }
            if (left > 0) return false; foreach (var g in give) { g.Key.Coins -= g.Value; You.Custody += g.Value; p.Paid.Add(new KeyValuePair<string, int>(g.Key.Id, g.Value)); } return true;
        }
        void Refund(Posting p) { p.Closed = true; foreach (var g in p.Paid) { You.Custody -= g.Value; if (Town.EstateRegion.Residents.TryGetValue(g.Key, out var c) && c.Death == 0) c.Coins += g.Value; else Town.EstateRegion.Treasury += g.Value; } p.Paid.Clear(); }
        public string Client(Posting p) => p.Paid.Count == 0 ? "" : Town.EstateRegion.Residents[p.Paid[0].Key].Name + (p.Paid.Count > 1 ? " and " + (p.Paid.Count - 1) + (p.Paid.Count == 2 ? " neighbour" : " neighbours") : "");

        // ---------- other people take work too ----------
        void Claim(Posting p)
        {
            var r = Town.EstateRegion; var c = r.Areas[City].Concat(r.Areas[p.Area]).Where(x => (p.Kind == "Carry" ? x.Job == "porter" : x.Job == "guard") && r.Available(x) && x.Health > 60 && !You.Board.Any(q => !q.Closed && q.Taker == x.Id)).OrderBy(x => Lore.Hash(x.Id, p.Id, 9999)).FirstOrDefault(); if (c == null) return; p.Taker = c.Id; float km = Apart(Spots[p.Area][0], Spots[p.Area][1], 0, 0) / 1000; p.DoneAt = Town.Now + 240 + (int)(km * 2 * 10) + (int)(km / 40) * 600;
        }
        void Rival(Posting p)
        {
            p.DoneAt = 0; var r = Town.EstateRegion; var c = r.Residents[p.Taker]; if (c.Death != 0) { p.Taker = ""; return; } bool win = p.Kind != "Remove" || Lore.Hash(c.Id, p.Id, 100) < 85 - p.Rank * 14; if (!win) { c.Health = Math.Max(20, c.Health - 30); p.Taker = ""; Post(c.Name + " came back hurt from: " + p.Title); return; }
            if (p.Kind == "Remove" && You.Beasts.TryGetValue(p.Target, out var b)) { if (b.Gone != 0) { Refund(p); return; } b.Gone = Town.Now; b.Health = 0; } if (p.Kind == "Survey") State(p.Target).Found = true; p.Closed = true; int sum = p.Paid.Sum(g => g.Value); You.Custody -= sum; You.GuildFund += p.Fee; c.Coins += sum - p.Fee; p.Paid.Clear(); Post(c.Name + " finished: " + p.Title);
        }

        // ---------- your side of the desk ----------
        public string Join()
        {
            if (You.Rank >= 0) return "You are on the books, grade " + Lore.Grades[You.Rank] + "."; You.Rank = 0; Write("Changes", "You are a member of the Adventurers' Guild of Old Ford, grade F.", "Clerk Perin"); return "\"Name? Good. You start at F: daylight work, local deliveries, marked lanes. The board is behind you.\"";
        }
        public string Accept(Posting p) { if (You.Rank < 0) return "Sign the members' book first."; if (p.Closed || p.Taker != "") return "Somebody else has it."; if (p.Rank > You.Rank) return "That needs a grade " + Lore.Grades[p.Rank] + " licence."; if (You.Board.Count(q => q.Yours && !q.Closed) >= 3) return "Three at a time is the rule."; p.Yours = true; p.Taker = "you"; if (p.Kind == "Remove") You.Beasts[p.Target].Heard = true; if (p.Kind == "Survey") State(p.Target).Heard = true; if (p.Kind == "Carry") You.Take("Sealed packet"); You.Pinned = p.Title; return "It is yours until " + World.Stamp(p.Until) + "."; }
        public string HandOver(string area)
        {
            var p = You.Board.Find(q => q.Yours && !q.Closed && !q.Ready && q.Kind == "Carry" && q.Target == area); if (p == null) return "You carry nothing for this place."; var c = Town.EstateRegion.Areas[area].FirstOrDefault(x => Town.EstateRegion.Available(x)); if (c == null) return "Nobody is here to receive it."; You.Take("Sealed packet", -1); p.Ready = true; Write("Changes", c.Name + " received the packet in " + Name(area) + ".", "You handed it over"); return c.Name + " signs for it. Settle at any inn.";
        }
        /// <summary>Pays once for everything finished.</summary>
        public string Collect()
        {
            int pay = 0, n = 0; foreach (var p in You.Board.Where(q => q.Yours && !q.Closed))
            {
                if (p.Kind == "Survey" && !p.Ready && (State(p.Target).Copied || State(p.Target).Taken)) p.Ready = true; if (p.Kind == "Remove" && (You.Beasts[p.Target].Gone != 0 || You.Beasts[p.Target].Calm)) p.Ready = true; if (!p.Ready) continue; int sum = p.Paid.Sum(g => g.Value); p.Closed = true; You.Custody -= sum; You.GuildFund += p.Fee; Town.Earn(sum - p.Fee); pay += sum - p.Fee; n++; You.Finished++;
                string client = p.Paid[0].Key + "/" + Day / 6; You.Credits.TryGetValue(client, out int seen); if (seen < 2) { You.Credits[client] = seen + 1; You.Service += p.Rank >= 1 ? 2 : 1; } foreach (var g in p.Paid) { Town.Rapport.TryGetValue(g.Key, out int t); Town.Rapport[g.Key] = Math.Min(100, t + 6); } p.Paid.Clear(); if (You.Pinned == p.Title) You.Pinned = "";
            }
            return n == 0 ? "Nothing of yours is finished yet." : "Paid: " + pay + " copper for " + n + (n == 1 ? " job" : " jobs") + ", after the guild's share. Service " + You.Service + ".";
        }
        public string GiveUp(Posting p) { if (!p.Yours || p.Closed) return ""; if (p.Kind == "Carry" && !p.Ready) You.Take("Sealed packet", -1); p.Yours = false; p.Taker = ""; if (You.Pinned == p.Title) You.Pinned = ""; return "The notice goes back on the board."; }
        /// <summary>The next licence needs service, then a practical test in the yard. Score is what you really did there.</summary>
        public string CanTry() { if (You.Rank < 0) return "Sign the members' book first."; if (You.Rank >= 6) return "There is no higher grade."; int need = Lore.Service(You.Rank + 1); return You.Service < need ? "Grade " + Lore.Grades[You.Rank + 1] + " needs " + need + " service. You have " + You.Service + "." : You.Rank + 1 >= 6 && !You.Deeds.Any(d => d.Text.Contains("weir") || d.Text.Contains("choir")) ? "S is for one exceptional feat, seen by others." : null; }
        public string Tested(int score) { string no = CanTry(); if (no != null) return no; int need = 60 + 5 * (You.Rank + 1); if (score < need) return "The assessors write down " + score + ". You need " + need + ". Come back when you are ready."; You.Rank++; Write("Changes", "You passed the test for grade " + Lore.Grades[You.Rank] + " with " + score + ".", "Guild yard"); return "\"" + score + ". Grade " + Lore.Grades[You.Rank] + ". Do not make me regret it.\""; }
    }
}
