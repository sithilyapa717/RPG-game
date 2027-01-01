using System;
using System.Collections.Generic;
using Aldermere.Town;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>
    /// Shows the talks people near you are having. The rules decide who talks with whom, what about and what comes of it. Here they step up to each other, turn, speak with their hands, listen, and you can read along.
    /// </summary>
    public sealed partial class LivingTown
    {
        public sealed class Exchange
        {
            public Figure A, B; public List<Speech.Line> Lines; public float Seconds, Heard; public int Line = -1, Turn, Started; public Speech.Line Now; public Figure Speaker => Now == null ? null : Now.Lead ? A : B; public bool Trade;
        }
        /// <summary>What is being said around you, nearest first, for the speech bubbles.</summary>
        public readonly List<(Figure Who, string Text, float Distance)> Said = new List<(Figure, string, float)>();
        readonly Dictionary<string, Exchange> talks = new Dictionary<string, Exchange>(); readonly List<string> silent = new List<string>(); readonly List<Figure> walkers = new List<Figure>();
        struct Call { public Figure Who, To; public string Text; public Tone Tone; public float From, Until; public bool Began; } readonly List<Call> calls = new List<Call>(); float nextGlance; int greetings;
        /// <summary>Talks and greetings shown so far, for tests.</summary>
        public int TalksShown { get; private set; } public int Greetings => greetings; public int TalksNow => talks.Count;

        static bool Fixed(Act a) => a == Act.Serve || a == Act.Sit || a == Act.Hammer || a == Act.Weave || a == Act.Guard || a == Act.Play || a == Act.Rest;
        static Vector3 Face(Figure f) => f.At + Vector3.up * (f.Seated ? 1.1f : f.Rig.Height * .88f);

        void Converse(float minute)
        {
            var region = Rules.EstateRegion; float rate = Mathf.Max(.01f, time.Rate), flow = time.running ? Time.deltaTime * time.speedUp : 0; Said.Clear();
            foreach (var f in Figures) { f.Partner = null; f.Talking = false; }
            // The estate's people.
            foreach (var f in citizens.Values)
            {
                var c = f.Citizen; if (f.Hidden || f.Lying || !region.Talking(c, minute) || !c.TalkLead || !citizens.TryGetValue(c.TalkWith, out var g) || g.Hidden || g.Lying || f.Sight.Moving || g.Sight.Moving || g.Citizen.TalkAt != c.TalkAt || g.Citizen.TalkWith != c.Id) continue;
                if (!talks.TryGetValue(f.Id, out var t) || t.Started != c.TalkDay * World.Day + c.TalkAt) { talks[f.Id] = t = new Exchange { A = f, B = g, Started = c.TalkDay * World.Day + c.TalkAt, Lines = Speech.Of(region, c, g.Citizen), Trade = c.TalkAbout == Topic.Haggle }; TalksShown++; }
                t.A = f; t.B = g; t.Seconds = (minute - c.TalkAt) * 60 / rate; Keep(t);
            }
            // The twelve, and the children who are out with them.
            if (InCity) foreach (var f in main)
            {
                var p = f.Person; if (f.Hidden || p.Asleep) continue; var q = p.Travelling ? null : p.Doing?.With; var g = q == null || q == p || q.At != p.At || q.Travelling || q.Asleep || p.Doing.Verb == "steal" ? null : main.Find(x => x.Person == q);
                if (g != null && !g.Hidden && g.Partner == null && f.Partner == null && Flat(g.At - f.At).sqrMagnitude < 36) { Ongoing(f, g, p.Id.GetHashCode(), t => Speech.Between(Rules, p, q, t), flow); continue; }
                if (f.Partner != null) continue; var kid = young.Find(x => !x.Hidden && x.Partner == null && x.Child.Minder == p.Id && !x.Child.Activity.StartsWith("Sleep") && Flat(x.At - f.At).sqrMagnitude < 9); if (kid != null && (int)(Time.time / 40 + f.Look) % 2 == 0) Ongoing(f, kid, kid.Look, t => Speech.WithChild(p, kid.Child, t + Rules.Now / 60), flow);
            }
            silent.Clear(); foreach (var t in talks) if (t.Value.Heard < Time.frameCount) silent.Add(t.Key); foreach (var id in silent) talks.Remove(id);
            foreach (var t in talks.Values) Listeners(t); Hails(); Glances();
            Said.Sort((a, b) => a.Distance.CompareTo(b.Distance));
        }
        void Ongoing(Figure f, Figure g, int seed, Func<int, List<Speech.Line>> words, float flow)
        {
            if (!talks.TryGetValue(f.Id, out var t) || t.B != g) { talks[f.Id] = t = new Exchange { A = f, B = g, Lines = words(0) }; TalksShown++; }
            t.Seconds += flow; if (t.Lines.Count == 0 || t.Seconds > t.Lines[t.Lines.Count - 1].To + (t.Turn == 0 ? 7 : 35 + (seed & 31))) { t.Turn++; t.Seconds = 0; t.Line = -1; t.Lines = words(t.Turn); } Keep(t);
        }
        void Keep(Exchange t)
        {
            t.Heard = Time.frameCount; t.A.Partner = t.B; t.B.Partner = t.A; t.Now = null; int at = -1; for (int i = 0; i < t.Lines.Count; i++) if (t.Seconds >= t.Lines[i].From && t.Seconds < t.Lines[i].To) at = i; if (at >= 0) t.Now = t.Lines[at];
            t.A.Talking = t.Now != null && t.Now.Lead; t.B.Talking = t.Now != null && !t.Now.Lead; if (at < 0) return; var speaker = t.Speaker; if (at != t.Line) { t.Line = at; speaker.Rig.Speak(t.Now.Tone, (t.Now.To - t.Now.From) / Mathf.Max(1, time.speedUp)); }
            if (time.speedUp <= 3 && Hear(speaker, t.Now.Text)) Speech.Remember(t.Now.Text);
        }
        bool Hear(Figure who, string text)
        {
            var ear = view.hero != null && !view.flying ? view.hero.transform.position : eyeAt; float d = (who.At - ear).magnitude; if (d > 13 || Mathf.Abs(who.At.y - ear.y) > 2.2f && !view.flying) return false;
            // Nothing is heard through a wall.
            if (d > 2 && (who.Sight.Indoors || who.Person != null) && Physics.Linecast(eyeAt, Face(who), out var wall, ~0, QueryTriggerInteraction.Ignore) && wall.distance < (Face(who) - eyeAt).magnitude - .6f && wall.collider.GetComponentInParent<Hero>() == null) return false; Said.Add((who, text, d)); return true;
        }
        // Whoever stands close by follows the talk with their eyes.
        void Listeners(Exchange t)
        {
            t.A.Rig.Watch(Face(t.B)); t.B.Rig.Watch(Face(t.A)); t.A.Rig.Listen(t.B.Talking); t.B.Rig.Listen(t.A.Talking); if (t.Now == null || t.A.Distance > 30) return; var speaker = t.Speaker;
            foreach (var f in Figures) { if (f.Hidden || f.Partner != null || f.Lying || f.Sight.Moving || f.Citizen != null && (f.Sight.Act == Act.Hammer || f.Sight.Act == Act.Study || f.Sight.Act == Act.Weave) || f.Person != null && f.Person.Working) continue; if (Flat(f.At - speaker.At).sqrMagnitude < 5.5f && Mathf.Abs(f.At.y - speaker.At.y) < 1) { f.Rig.Watch(Face(speaker), .3f); f.Rig.Listen(true); } }
        }
        // People who know each other say something in passing.
        void Hails()
        {
            for (int i = calls.Count - 1; i >= 0; i--)
            {
                var c = calls[i]; if (Time.time > c.Until || c.Who.Rig == null || c.To.Rig == null || c.Who.Hidden) { calls.RemoveAt(i); continue; } if (Time.time < c.From) continue; if (!c.Began) { c.Began = true; calls[i] = c; c.Who.Rig.Speak(c.Tone != Tone.Plain ? c.Tone : c.Who.Citizen.Rival == c.To.Citizen.Id ? Tone.Refuse : Tone.Greet, c.Until - Time.time); } c.Who.Rig.Watch(Face(c.To)); if (c.Who.Partner == null) Hear(c.Who, c.Text);
            }
            if (!time.running || time.speedUp > 3 || Time.frameCount % 5 != 0) return; double now = Rules.Now + Session.Second / 60; walkers.Clear(); foreach (var f in citizens.Values) if (!f.Hidden && f.Sight.Moving && f.Distance < 22 && !f.Fresh && now > f.Hailed) walkers.Add(f);
            foreach (var f in walkers) foreach (var g in citizens.Values)
            {
                if (g == f || g.Hidden || g.Fresh || g.Lying || g.Partner != null || now < g.Hailed || now < f.Hailed || f.Citizen.Home == g.Citizen.Home && f.Citizen.Age > 13) continue; var d = Flat(g.At - f.At); if (d.sqrMagnitude > 7.5f || Mathf.Abs(g.At.y - f.At.y) > 1 || Vector3.Dot(d, f.T.forward) < .4f) continue;
                Citizen a = f.Citizen, b = g.Citizen; if (!a.Met.Contains(b.Id) && a.Friend != b.Id && b.Friend != a.Id && a.Rival != b.Id && !a.Kin.Contains(b.Id)) continue; int minute = Rules.Now % World.Day, seed = Rules.Now;
                f.Hailed = now + 4 + a.Temper / 20; g.Hailed = now + 4 + b.Temper / 20; greetings++; calls.Add(new Call { Who = f, To = g, Text = Speech.Passing(Rules.EstateRegion, a, b, minute, seed), From = Time.time, Until = Time.time + 2.3f }); if (b.Temper < 80) calls.Add(new Call { Who = g, To = f, Text = Speech.Passing(Rules.EstateRegion, b, a, minute, seed + 1), From = Time.time + 1.2f, Until = Time.time + 3.4f }); break;
            }
        }
        // Somebody in a red cloak walks by. Some look up, children stare.
        void Glances()
        {
            if (view.flying || view.hero == null) return; var head = view.hero.transform.position + Vector3.up * 1.5f; foreach (var f in Figures) { if (f.Hidden || f.Lying || f.Partner != null || f.Distance > 7) continue; bool child = f.Child != null || f.Citizen != null && f.Citizen.Age < 13; if (f.Distance < (child ? 6 : 3.6f) && ((int)(Time.time * .35f + f.Yaw * .01f) + f.Look) % 3 != 0) f.Rig.Watch(head, .25f); }
        }
        /// <summary>How far this person has stepped away from their own spot to stand with the one they talk to.</summary>
        Vector3 Stepped(Figure f, Vector3 spot)
        {
            if (f.Sight.Moving || f.Sight.Indoors) return f.Beside = Vector3.zero; var g = f.Partner; if (g == null || f.Citizen == null || Fixed(f.Sight.Act)) return f.Beside; var other = g.Citizen != null && !Fixed(g.Sight.Act) ? Place(g.Sight.E, g.Sight.N) : g.At; var d = Flat(other - spot); float gap = d.magnitude; const float near = 1.15f; if (gap < near && gap > .75f) return f.Beside;
            float walk = (gap - near) * (g.Citizen != null && !Fixed(g.Sight.Act) ? .5f : 1); return f.Beside = gap < .05f ? Vector3.right * (string.CompareOrdinal(f.Id, g.Id) < 0 ? .5f : -.5f) : d / gap * Mathf.Clamp(walk, -.6f, 4.5f);
        }
    }
}
