// E1127's console program: lays the forest island's litter plume, measures how far each piece shows from a deck, how thick the plume is at 2 to 8 km, how often a crew crossing it sees a piece, how well it points to land, and draws the plan and the deck views.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public static class Program
{
    public const int Seed = 1;
    public const double From = 60.0 * 3600.0, To = 62.0 * 3600.0;
    public static readonly float[] Aways = { 2000f, 4000f, 6000f, 8000f };

    static readonly CultureInfo C = CultureInfo.InvariantCulture;

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "docs/research/experiments/1127-land-litter";
        Directory.CreateDirectory(folder);
        var forest = IslandPlan.Forest(Seed);
        var belts = new WindBelts(Seed);
        var near = new List<IslandPlan>();
        IslandPlan.Near(Seed, forest.centre, 15000f, near);
        var round = new List<(Vector2, float)>();
        foreach (var p in near) round.Add((p.centre, p.kind == IslandKind.Atoll ? p.reefAt : p.radius * Mathf.Sqrt(p.stretch)));
        if (!near.Contains(forest)) round.Add((forest.centre, forest.half));
        var currents = new SeaCurrents(belts, round);
        var plume = new LitterPlume(Seed, forest, belts, currents);

        Say($"forest island at ({forest.centre.x:0}, {forest.centre.y:0}), shore points {plume.shore.Count}, source {plume.source:0.00}");
        var w = belts.Wind(forest.centre);
        Say($"wind there toward {IslandPlan.BearingOf(w):0} deg at {w.magnitude:0.0} m/s (level {belts.Level(forest.centre):0.0})");
        Say("which islands near it would let litter go (palms < 0.2: none):");
        foreach (var p in near) Say($"  {p.kind,-7} palms {p.palms:0.00} radius {p.radius:0} -> source {LitterPlume.SourceOf(p):0.00}");

        var axis = plume.Axis(9000f);
        Say("along the plume's middle (mean leeway 3.5%):");
        foreach (var a in Aways)
        {
            var at = LitterPlume.AxisPoint(axis, forest.centre, a, out var along);
            var cur = plume.Current(at);
            Say($"  {a / 1000f:0} km: bearing from land {IslandPlan.BearingOf(at - forest.centre):0}, drift toward {IslandPlan.BearingOf(along):0}, current {cur.magnitude:0.00} m/s toward {IslandPlan.BearingOf(cur):0}, upwind {IslandPlan.BearingOf(-belts.Wind(at)):0}");
        }

        var clear = Sighting.Clear();
        var haze = Sighting.Haze(Fog.HazeSee);
        Say($"air: clear keeps {clear.Seen(2000f):0.00} at 2 km, {clear.Seen(8000f):0.00} at 8 km; haze keeps {haze.Seen(300f):0.00} at 300 m, {haze.Seen(1000f):0.00} at 1 km, {haze.Seen(2000f):0.00} at 2 km, {haze.Seen(2200f):0.000} at 2.2 km, {haze.Seen(4000f):0.0000} at 4 km");

        float level = belts.Level(forest.centre);
        var raft = new Sighting(Seed, level, 1.9f, 96);
        var ship = new Sighting(Seed, level, 4.0f, 96);
        var calm = new Sighting(Seed, 1f, 1.9f, 96);
        var rough = new Sighting(Seed, 3f, 1.9f, 96);
        var sheet = new List<string> { "| piece | sea, eye | air | noticed at | seen in a glance at 100 / 200 / 300 / 500 m | reach (a glance in ten) |", "|---|---|---|---|---|---|" };
        var reach = new Dictionary<int, float>();
        var raftTables = new Dictionary<int, float[]>();
        var shipTables = new Dictionary<int, float[]>();
        foreach (var k in LitterKind.All)
        {
            float length = 0.5f * (k.lengthLow + k.lengthHigh);
            foreach (var (name, s) in new[] { ($"level {level:0.0}, raft 1.9 m", raft), ($"level {level:0.0}, ship 4 m", ship), ("level 1, raft", calm), ("level 3, raft", rough) })
                foreach (var (an, air) in new[] { ("clear", clear), ("haze", haze) })
                    foreach (var noticed in new[] { 0.05f, 0.1f, 0.2f })
                    {
                        if ((s != raft || an != "clear") && noticed != 0.1f) continue;
                        if (s != raft && s != ship && an == "haze") continue;
                        var t = s.Table(k, length, air, noticed);
                        float r = Sighting.Reach(t);
                        if (s == raft && an == "clear" && noticed == 0.1f) { reach[k.id] = r; raftTables[k.id] = t; }
                        if (s == ship && an == "clear" && noticed == 0.1f) shipTables[k.id] = t;
                        sheet.Add($"| {k.name} ({length:0.##} m) | {name} | {an} | {noticed:0.00} | {P(t[4])} / {P(t[6])} / {P(t[7])} / {P(t[9])} | {r:0} m |");
                    }
        }
        foreach (var line in sheet) Say(line);
        Say("share of glances the crests leave a piece's top showing (raft, level " + level.ToString("0.0", C) + "):");
        foreach (var k in LitterKind.All)
            Say($"  {k.name,-9} top {k.top:0.00} m: 50 m {P(raft.FreeShare(2, k.top))}, 100 m {P(raft.FreeShare(4, k.top))}, 200 m {P(raft.FreeShare(6, k.top))}, 400 m {P(raft.FreeShare(8, k.top))}");

        plume.Release(From - 3600.0, To);
        Say($"pieces made for the window: {plume.pieces.Count}");
        Say("| away | pieces a km2 (all; frond, coconut, branch, leaf mat) | plume half-width (1 sd) | pieces in reach of a raft's deck | of a ship's |");
        Say("|---|---|---|---|---|");
        var widths = new Dictionary<float, float>();
        foreach (var a in Aways)
        {
            var at = LitterPlume.AxisPoint(axis, forest.centre, a, out var along);
            var across = new Vector2(-along.y, along.x);
            var per = new float[4];
            float inRaft = 0f, inShip = 0f, sum = 0f, sum2 = 0f, nAcross = 0f;
            int shots = 25;
            for (int s = 0; s < shots; s++)
            {
                double t = From + s * 300.0;
                foreach (var p in plume.pieces)
                {
                    if (!plume.At(p, t, out var where)) continue;
                    var off = where - at;
                    float d = off.magnitude;
                    if (d < 500f) per[p.kind.id] += 1f;
                    if (d < reach[p.kind.id]) inRaft += 1f;
                    if (d < Sighting.Reach(shipTables[p.kind.id])) inShip += 1f;
                    if (Mathf.Abs(Vector2.Dot(off, along)) < 400f)
                    {
                        float x = Vector2.Dot(off, across);
                        sum += x;
                        sum2 += x * x;
                        nAcross += 1f;
                    }
                }
            }
            float disc = Mathf.PI * 0.25f * shots;
            float sd = nAcross > 1f ? Mathf.Sqrt(Mathf.Max(0f, sum2 / nAcross - (sum / nAcross) * (sum / nAcross))) : 0f;
            widths[a] = sd;
            Say($"| {a / 1000f:0} km | {(per[0] + per[1] + per[2] + per[3]) / disc:0.0} ({per[0] / disc:0.0}, {per[1] / disc:0.0}, {per[2] / disc:0.0}, {per[3] / disc:0.0}) | {sd:0} m | {inRaft / shots:0.00} | {inShip / shots:0.00} |");
        }

        Say("crossing the plume for 5 minutes, square to it, at 7 even places across +-1.5 sd, 12 start times: pieces seen (expected), by kind, and the chance of at least one at the rates as set, a third of them and a tenth:");
        Say("| away | boat, who looks | pieces seen (frond, coconut, branch, leaf mat) | at least one: rates x1 / x0.3 / x0.1 | on the middle, x0.3 |");
        Say("|---|---|---|---|---|");
        foreach (var a in Aways)
        {
            var at = LitterPlume.AxisPoint(axis, forest.centre, a, out var along);
            foreach (var (boat, speed, tables) in new[] { ("raft", 1.7f, raftTables), ("ship", 4.8f, shipTables) })
                foreach (var (who, watch) in new[] { ("one player glancing (a quarter of the round)", 0.25f), ("a lookout all round", 1f) })
                {
                    var seen = Cross(plume, at, along, widths[a], speed, tables, watch, false);
                    var mid = Cross(plume, at, along, widths[a], speed, tables, watch, true);
                    float e = seen[0] + seen[1] + seen[2] + seen[3], m = mid[0] + mid[1] + mid[2] + mid[3];
                    Say($"| {a / 1000f:0} km | {boat}, {who} | {e:0.0} ({seen[0]:0.0}, {seen[1]:0.0}, {seen[2]:0.0}, {seen[3]:0.0}) | {P(AtLeastOne(e, 1f))} / {P(AtLeastOne(e, 0.3f))} / {P(AtLeastOne(e, 0.1f))} | {P(AtLeastOne(m, 0.3f))} |");
                }
        }

        Say("which way is land, read from the pieces within 2 km of the plume's middle at each distance:");
        Say("| away | land's bearing from the pieces, spread (5% to 95%) | upwind there | land minus upwind, mean (5% to 95%) | land minus up-drift (wind and current) |");
        Say("|---|---|---|---|---|");
        Bearings(plume, axis, forest);

        var stream = new LitterPlume(Seed, forest, belts, currents) { extraCurrent = IslandPlan.Compass(IslandPlan.BearingOf(belts.Wind(forest.centre)) + 90f) * 0.5f };
        stream.Release(From - 3600.0, To);
        Say("the same island with a 0.5 m/s current running across the wind (to the right of it), as if it stood in a stream:");
        Say("| away | land's bearing from the pieces, spread (5% to 95%) | upwind there | land minus upwind, mean (5% to 95%) | land minus up-drift (wind and current) |");
        Say("|---|---|---|---|---|");
        var streamAxis = stream.Axis(9000f);
        Bearings(stream, streamAxis, forest);

        PlanMap.Draw(Path.Combine(folder, "plume-plan.png"), plume, axis, From + 3600.0, reach);
        PlanMap.Draw(Path.Combine(folder, "plume-plan-cross-current.png"), stream, streamAxis, From + 3600.0, reach);
        foreach (var (an, air) in new[] { ("clear", clear), ("haze", haze) })
            DeckView.Sheet(Path.Combine(folder, $"deck-{an}.png"), plume, axis, From + 3600.0, air, level, 1.9f, new[] { 2000f, 4000f, 6000f });
    }

    static void Say(string s) => Console.WriteLine(s);

    static string P(float f) => (f * 100f).ToString("0", C) + "%";

    static float AtLeastOne(float expected, float rate) => 1f - Mathf.Exp(-expected * rate);

    static float[] Cross(LitterPlume plume, Vector2 at, Vector2 along, float sd, float speed, Dictionary<int, float[]> tables, float watch, bool middleOnly)
    {
        var across = new Vector2(-along.y, along.x);
        float length = speed * 300f;
        var total = new float[4];
        int runs = 0;
        for (int o = 0; o < 7; o++)
        {
            float off = middleOnly ? 0f : (o - 3) * 0.5f * sd;
            for (int s = 0; s < 12; s++)
            {
                double start = From + s * 600.0 + o * 37.0;
                foreach (var p in plume.pieces)
                {
                    if (p.born > start + 300.0 || p.Dies < start) continue;
                    float missed = 1f;
                    for (int k = 0; k <= 60; k++)
                    {
                        double t = start + k * 5.0;
                        if (!plume.At(p, t, out var where)) continue;
                        var boat = at + across * (off - 0.5f * length + speed * k * 5f);
                        float d = (where - boat).magnitude;
                        if (d > 1500f) { k += 5; continue; }
                        missed *= 1f - watch * Sighting.GlimpseAt(d, tables[p.kind.id]);
                    }
                    total[p.kind.id] += 1f - missed;
                }
                runs++;
            }
        }
        for (int k = 0; k < 4; k++) total[k] /= runs;
        return total;
    }

    static void Bearings(LitterPlume plume, List<Vector2> axis, IslandPlan forest)
    {
        foreach (var a in Aways)
        {
            var at = LitterPlume.AxisPoint(axis, forest.centre, a, out _);
            var land = new List<float>();
            var minusUp = new List<float>();
            var minusDrift = new List<float>();
            float up = IslandPlan.BearingOf(-plume.Wind(at));
            for (int s = 0; s < 6; s++)
                foreach (var p in plume.pieces)
                {
                    if (!plume.At(p, From + s * 1200.0, out var where) || (where - at).magnitude > 2000f) continue;
                    float b = IslandPlan.BearingOf(forest.centre - where);
                    land.Add(b);
                    minusUp.Add(Mathf.DeltaAngle(IslandPlan.BearingOf(-plume.Wind(where)), b));
                    minusDrift.Add(Mathf.DeltaAngle(IslandPlan.BearingOf(-plume.Drift(where, LitterPlume.LeewayMean, 0f)), b));
                }
            if (land.Count < 3) { Say($"| {a / 1000f:0} km | too few pieces | | | |"); continue; }
            var rel = land.ConvertAll(b => Mathf.DeltaAngle(up, b));
            Say($"| {a / 1000f:0} km | {Range(rel, up)} (n {land.Count}) | {up:0} | {Spread(minusUp)} | {Spread(minusDrift)} |");
        }
    }

    static string Range(List<float> rel, float about)
    {
        rel.Sort();
        float lo = rel[(int)(rel.Count * 0.05f)], hi = rel[(int)(rel.Count * 0.95f)];
        return $"{Mathf.Repeat(about + lo, 360f):0} to {Mathf.Repeat(about + hi, 360f):0}";
    }

    static string Spread(List<float> v)
    {
        v.Sort();
        float sum = 0f;
        foreach (var x in v) sum += x;
        return $"{sum / v.Count:+0;-0} ({v[(int)(v.Count * 0.05f)]:+0;-0} to {v[(int)(v.Count * 0.95f)]:+0;-0})";
    }
}
