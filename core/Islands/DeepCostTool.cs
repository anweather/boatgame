using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

// What the city under the sea asks of the card at an eye (brief 361): `deep-cost <the-deep.town>` prints a table as docs/design/studies/kept-towns has for every great city's quarter, the triangles and draws of the dearest quarter turn, a view 90 degrees wide, at the six dearest of some hundred eyes (every door, the ten eyes of the page for the builder), with its shade and its people beside.
[PlaceTool("deep-cost")]
public static class DeepCostTool
{
    const int Turns = 16, Most = 340, Together = 64;
    const float SeesHalf = 45f;

    struct Ask
    {
        public float yaw, half;
        public int tris;
        public string lot;
        public bool folk;
    }

    struct Cost
    {
        public string name;
        public Vector3 eye;
        public long tris, folk, shade;
        public int draws, folkDraws, shadeDraws, people;
    }

    public static int Run(string[] args)
    {
        var kept = DeepKept.Read(args[1], () => 0.0);
        string file = Path.ChangeExtension(args[1], ".folk");
        var folk = File.Exists(file) ? DeepFolkKept.Read(file) : null;
        var there = folk == null ? null : new DeepFolk(folk, kept.solid);
        there?.Goes(12f, 0.1f, 0f, Vector3.zero, Vector3.zero);
        var shapes = DeepShapes.All().ToDictionary(s => s.name, s => new[] { s.near.faces.Count / 3, s.far.faces.Count / 3, s.speck.faces.Count / 3 });
        var eyes = DeepEyes.All.Select(e => (e.name, at: e.from)).Concat(kept.solid.homes.SelectMany((h, i) => h.doors.Select((d, k) => (name: $"the door of house {i}, a {h.kind}", at: d + h.ways[k] * 1.5f)))).ToArray();
        var all = new Cost[eyes.Length];
        LowWork.For(0, all.Length, i => all[i] = Of(kept, folk, there, shapes, eyes[i].name, eyes[i].at));
        Console.WriteLine("| Eye | Triangles seen | Draws | its people | their triangles | their draws | The shade's triangles | The shade's draws |\n|---|---|---|---|---|---|---|---|");
        foreach (var c in all.OrderByDescending(c => c.tris + c.folk).Take(6)) Console.WriteLine(Row(c));
        Console.WriteLine("| **The ten eyes** | | | | | | | |");
        foreach (var c in all.Take(DeepEyes.All.Length)) Console.WriteLine(Row(c));
        Console.WriteLine(FormattableString.Invariant($"{eyes.Length} eyes tried; the middle one {all.Select(c => c.tris + c.folk).OrderBy(v => v).ElementAt(all.Length / 2) / 1000} k; {kept.took}"));
        return 0;
    }

    static string Row(Cost c) => FormattableString.Invariant($"| {c.name} | {c.tris / 1000} k | {c.draws} | {c.people} | {c.folk / 1000} k | {c.folkDraws} | {c.shade / 1000} k | {c.shadeDraws} |");

    static Ask Toward(Vector3 to, float wide, int tris, string lot, bool folk = false)
    {
        float off = Mathf.Sqrt(to.x * to.x + to.z * to.z);
        return new Ask { yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, half = off <= wide ? 180f : SeesHalf + Mathf.Atan2(wide, off) * Mathf.Rad2Deg, tris = tris, lot = lot, folk = folk };
    }

    static Cost Of(DeepKept kept, DeepFolkKept folk, DeepFolk there, Dictionary<string, int[]> shapes, string name, Vector3 eye)
    {
        int box = kept.BoxOf(eye);
        var asks = new List<Ask>();
        var cost = new Cost { name = name, eye = eye };
        foreach (var p in kept.pieces)
        {
            float off = DeepPicked.Off(eye, p.lo, p.hi);
            if (DeepPicked.Shades(p.part, off, false))
            {
                cost.shade += p.faces.Length / 3;
                cost.shadeDraws++;
            }
            if (DeepPicked.Drawn(p.part, p.alone, off, false) && kept.Sees(box, p)) asks.Add(Toward(p.Middle - eye, (p.hi - p.lo).magnitude * 0.5f, p.faces.Length / 3, null));
        }
        foreach (var t in kept.things) Things(kept, t, shapes[t.shape], eye, box, asks);
        if (there != null) foreach (var p in there.about) Person(kept, folk, p, eye, box, asks);
        for (int k = 0; k < Turns; k++) Turned(ref cost, asks, k * 360f / Turns);
        return cost;
    }

    static void Things(DeepKept kept, DeepThings t, int[] tris, Vector3 eye, int box, List<Ask> asks)
    {
        for (int b = 0; b < t.boxes.Length; b++)
        {
            if (!kept.Sees(box, t.boxes[b])) continue;
            for (int i = t.firsts[b]; i < t.firsts[b + 1]; i++)
            {
                Vector3 to = (Vector3)t.ones[i].at - eye;
                int level = DeepPicked.Level(to, t.ones[i].at.w, i, DeepPicked.Kelp(t.shape), DeepPicked.Big(t.shape), false);
                if (level != DeepPicked.Not) asks.Add(Toward(to, DeepSight.Box * 0.7f, tris[level], t.shape + level));
            }
        }
    }

    static void Person(DeepKept kept, DeepFolkKept folk, DeepPerson p, Vector3 eye, int box, List<Ask> asks)
    {
        float far = Vector3.Distance(p.now.at + Vector3.up, eye);
        if (far > DeepFolk.FolkTo || !kept.Sees(box, kept.BoxOf(p.now.at + DeepFolk.Turned(p.now) * Vector3.up))) return;
        var b = folk.builds[p.build];
        int level = DeepFolkTold.Level(b, far, false);
        asks.Add(Toward(p.now.at - eye, 1.4f, (DeepFolkTold.Holds(b, p) ? b.levels[level].ends : b.levels[level].body) / 3, $"{b.name}{level}{DeepFolkTold.Holds(b, p)}", true));
    }

    static void Turned(ref Cost cost, List<Ask> asks, float yaw)
    {
        var seen = asks.Where(a => Mathf.Abs(Mathf.DeltaAngle(yaw, a.yaw)) <= a.half).ToList();
        var things = seen.Where(a => !a.folk);
        var people = seen.Where(a => a.folk);
        long tris = things.Sum(a => (long)a.tris), folk = people.Sum(a => (long)a.tris);
        if (tris + folk <= cost.tris + cost.folk) return;
        (cost.tris, cost.folk, cost.people) = (tris, folk, people.Count());
        cost.draws = things.Count(a => a.lot == null) + things.Where(a => a.lot != null).GroupBy(a => a.lot).Sum(g => (g.Count() + Most - 1) / Most);
        cost.folkDraws = people.GroupBy(a => a.lot).Sum(g => (g.Count() + Together - 1) / Together);
    }
}
