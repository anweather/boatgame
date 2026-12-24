using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

// Any place of the list kept whole in a file for play (TownKept): `town-keep <place> <file>` makes it, walks it on its own solid parts (TownWalkedKept), puts its people and where a player begins in it, writes it, reads it again and says whether it is the same; `town-keep all <folder> [place ...]` does so for each and prints the table of numbers and the list of what cannot be walked; with beside-whole the place's whole shapes are walked too, and a fault is said to be the town's own or the packing's.
[PlaceTool("town-keep")]
public static class TownKeepTool
{
    public const float NearTo = 110f, FringeTo = 70f, RoomsTo = 62f, SolidTo = 60f, LitTo = 60f, HomeStep = 3f, SeesHalf = 45f;

    public static TownKept Make(MadePlace place, Func<double> clock, out TownWalkedKept walked)
    {
        var spot = TownSpots.Of(place.key);
        var land = LowWork.Run(() => TownLand.Of(place, spot?.rim ?? 0f, spot?.sea ?? 0f, spot?.Step ?? HomeStep));
        var made = new TownMade(place, clock, PlaceRocks.MetAt(place.key));
        var town = new TownKept { key = place.key, land = land.Result, lamps = made.lamps, cells = made.cells, took = made.took, start = new TownStart() };
        walked = new TownWalkedKept(place, town);
        town.hands = TownHandsTried.Of(place, walked);
        return town;
    }

    public static bool Whole;

    static string N(FormattableString s) => FormattableString.Invariant(s);

    static int One(MadePlace listed, string file)
    {
        var place = listed.InPlay;
        var clock = Stopwatch.StartNew();
        double Now() => clock.Elapsed.TotalSeconds;
        var town = Make(place, Now, out var walked);
        double made = Now();
        town.Write(file);
        double wrote = Now();
        TownKept again = null;
        double read = double.MaxValue;
        for (int i = 0; i < 3; i++)
        {
            clock.Restart();
            again = TownKept.Read(file, Now);
            read = Math.Min(read, Now());
        }
        clock.Restart();
        var folk = again.folk.Select(f => new TownFolkMade(place, f)).ToArray();
        double bodies = Now();
        string differs = Differs(town, again);
        var said = new List<string> { N($"TOWN {place.key}: {town.took}; walked and made {made:0.0} s, written {wrote - made:0.0} s") };
        said.Add(N($"read {again.took}; the people's shapes {bodies:0.00} s, {folk.Max(f => f.still.triangles.Count / 3 + f.walkers.Sum(w => w.steps[0].triangles.Count / 3)) / 1000}k triangles at the fullest hour, {string.Join(", ", again.folk.Select((f, i) => N($"{(PlaceHour)i} {f.Count} people, {f.Count(p => p.Walks)} walking")))}"));
        if (differs != null) said.Add("NOT the same read again: " + differs);
        var s = again.start;
        if (walked.landed) said.Add(N($"begins at {s.stand.x:0.0} {s.stand.y:0.0} {s.stand.z:0.0} looking {s.yaw:0}; the raft at {s.berth.x:0.0} {s.berth.z:0.0} turned {s.berthYaw:0}, her post {s.post.x:0.0} {s.post.z:0.0}"));
        said.Add("tried: " + string.Join(", ", walked.counted.Select(c => $"{c.Key} {c.Value.tried - c.Value.wrong}/{c.Value.tried}")) + $"; {walked.byLadder.Count} places only by a ladder: {string.Join(", ", walked.byLadder.GroupBy(n => n).Select(g => g.Count() > 1 ? $"{g.Key} x{g.Count()}" : g.Key))}");
        var whole = Whole ? new TownWalkedKept(place, town, true) : null;
        if (whole != null) said.Add("the whole shapes walked: " + string.Join(", ", whole.counted.Select(c => $"{c.Key} {c.Value.tried - c.Value.wrong}/{c.Value.tried}")));
        foreach (var (kind, what, at) in walked.faults) said.Add(N($"FAULT {place.key} | {(whole == null || whole.faults.Exists(w => w.kind == kind && ((w.at - at).magnitude < 1.5f || w.what.Split(':')[0] == what.Split(':')[0] && kind != "way")) ? "the town's" : "the packing's")} | {kind} | {what} | {at.x:0.0}, {at.y:0.0}, {at.z:0.0}"));
        said.Add("ROW " + Row(again, folk, new FileInfo(file).Length, made, read));
        lock (Console.Out) Console.WriteLine(string.Join("\n", said));
        return differs == null ? 0 : 1;
    }

    static string Row(TownKept t, TownFolkMade[] folk, long bytes, double made, double read)
    {
        long tris = t.cells.Sum(c => c.parts.Sum(p => p.Sum(s => (long)s.Triangles))), solid = t.cells.Sum(c => c.solidTriangles.Length / 3L);
        var views = t.start.eyes.Select(e => Seen(t, e)).ToList();
        string Span(Func<(long tris, int draws, long solid, int lamps), double> of, string form) => views.Count == 0 ? "-" : views.Min(of).ToString(form, CultureInfo.InvariantCulture) + " to " + views.Max(of).ToString(form, CultureInfo.InvariantCulture);
        return N($"| {t.key} | {bytes / 1e6:0.0} | {made:0} | {read:0.00} | {tris / 1e6:0.0} M | {solid / 1000} k | {Span(v => v.tris / 1000.0, "0")} k | {Span(v => v.draws, "0")} | {Span(v => v.solid / 1000.0, "0")} k | {Span(v => v.lamps, "0")} of {t.lamps.lamps.Count} |");
    }

    public static (long tris, int draws, long solid, int lamps) Seen(TownKept t, Vector3 eye, bool upright = false)
    {
        float Over(TownCell c) => upright && c.Of(TownPart.Near).Count > 0 ? c.foot.y + c.Of(TownPart.Near).Average(s => s.vertices.Average(v => v.y)) - eye.y : 0f;
        var over = t.cells.ToDictionary(c => c, Over);
        (long, int) best = (0, 0);
        for (int k = 0; k < 16; k++)
        {
            float yaw = k * 22.5f;
            long tris = 0;
            int draws = 0;
            foreach (var c in t.cells)
            {
                var to = c.foot - eye;
                float off = new Vector2(to.x, to.z).magnitude;
                if (off > 30f && Mathf.Abs(Mathf.DeltaAngle(yaw, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg)) > SeesHalf + Mathf.Atan2(28f, off) * Mathf.Rad2Deg) continue;
                off = Mathf.Sqrt(off * off + over[c] * over[c]);
                void Add(TownPart part, int laid = -1)
                {
                    tris += c.Of(part).Sum(s => s.Triangles);
                    draws += laid < 0 ? c.Of(part).Count : laid;
                }
                if (off <= RoomsTo) Add(TownPart.Rooms, c.rooms.Length);
                if (off <= NearTo)
                {
                    Add(TownPart.Near, c.near.Length);
                    Add(TownPart.Glows);
                    Add(off <= FringeTo ? TownPart.Fringe : TownPart.Bare);
                }
                else
                {
                    Add(TownPart.FarGlows);
                    Add(off <= QuarterPieces.MiddleTo ? TownPart.Plain : TownPart.Skyline, 1);
                }
            }
            foreach (var p in t.ground)
            {
                var to = p.foot - eye;
                float off = new Vector2(to.x, to.z).magnitude;
                if (off > 24f && Mathf.Abs(Mathf.DeltaAngle(yaw, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg)) > SeesHalf + Mathf.Atan2(23f, off) * Mathf.Rad2Deg) continue;
                tris += (off <= 90f ? p.near : p.far).Length / 3;
                draws++;
            }
            if (tris > best.Item1) best = (tris, draws);
        }
        long solid = t.cells.Where(c => new Vector2(c.foot.x - eye.x, c.foot.z - eye.z).magnitude < SolidTo).Sum(c => c.solidTriangles.Length / 3L);
        return (best.Item1, best.Item2, solid, t.lamps.lamps.Count(l => (l.at - eye).magnitude < LitTo));
    }

    public static string Differs(TownKept a, TownKept b)
    {
        if (a.cells.Count != b.cells.Count) return "cells";
        for (int i = 0; i < a.cells.Count; i++)
        {
            TownCell p = a.cells[i], q = b.cells[i];
            if (p.at != q.at || p.foot != q.foot) return $"cell {i}'s place";
            for (int k = 0; k < TownCell.Parts; k++)
            {
                if (p.parts[k].Count != q.parts[k].Count) return $"cell {i}'s {(TownPart)k}";
                for (int s = 0; s < p.parts[k].Count; s++)
                {
                    KitMesh.Skin x = p.parts[k][s], y = q.parts[k][s];
                    if (x.look != y.look || x.soft.Count != y.soft.Count || x.Painted != y.Painted) return $"{x.look} in cell {i}";
                    if (Shape(x.vertices, x.normals, x.uvs, x.triangles, y.vertices, y.normals, y.uvs, y.triangles) is { } why) return $"{x.look} in cell {i}: {why}";
                }
            }
            if (Shape(p.solid, null, null, p.solidTriangles, q.solid, null, null, q.solidTriangles) is { } solid) return $"cell {i}'s solid: {solid}";
        }
        if (!Same(a.land.heights, b.land.heights, 0.0021f) || !Same(a.land.farHeights, b.land.farHeights, 0.011f)) return "the ground's heights";
        if (!a.land.colours.SequenceEqual(b.land.colours)) return "the ground's colours";
        if (a.land.scatter.stones.Count != b.land.scatter.stones.Count || a.land.scatter.trees.Count != b.land.scatter.trees.Count || a.land.scatter.tufts.Count != b.land.scatter.tufts.Count) return "what lies and grows";
        if (!a.lamps.lamps.SequenceEqual(b.lamps.lamps) || a.lamps.rooms.Count != b.lamps.rooms.Count || !a.lamps.canopies.SequenceEqual(b.lamps.canopies)) return "the light";
        for (int h = 0; h < TownKept.Hours; h++)
            if (!a.folk[h].Select(f => (f.who.at, f.who.number, f.path?.Length)).SequenceEqual(b.folk[h].Select(f => (f.who.at, f.who.number, f.path?.Length)))) return "the people";
        if (!HandsSaid(a.hands).SequenceEqual(HandsSaid(b.hands))) return "the hands";
        return a.start.stand == b.start.stand && a.start.berth == b.start.berth && a.start.eyes.SequenceEqual(b.start.eyes) ? null : "where one begins";
    }

    static byte[] HandsSaid(TownHands h)
    {
        var w = new TownPacked();
        TownHandsKept.Write(w, h);
        return w.Packed();
    }

    static bool Same(float[] a, float[] b, float within) => a.Length == b.Length && !Enumerable.Range(0, a.Length).Any(i => Mathf.Abs(a[i] - b[i]) > within);

    static string Shape(IReadOnlyList<Vector3> av, IReadOnlyList<Vector3> an, IReadOnlyList<Vector2> au, IReadOnlyList<int> at, IReadOnlyList<Vector3> bv, IReadOnlyList<Vector3> bn, IReadOnlyList<Vector2> bu, IReadOnlyList<int> bt)
    {
        if (at.Count != bt.Count) return "triangles";
        for (int t = 0; t < at.Count; t++)
        {
            Vector3 p = av[at[t]] - bv[bt[t]];
            if (Mathf.Abs(p.x) > 0.00105f || Mathf.Abs(p.y) > 0.00105f || Mathf.Abs(p.z) > 0.00105f) return FormattableString.Invariant($"a corner {p.x} {p.y} {p.z} off");
            if (an != null && an[at[t]].sqrMagnitude > 0.5f && (an[at[t]].normalized - bn[bt[t]]).magnitude > 0.012f) return "a normal";
            if (au != null && au.Count > 0 && (at[t] < au.Count ? au[at[t]] - bu[bt[t]] : bu[bt[t]]).magnitude > 0.0004f) return "its paint";
        }
        return null;
    }

    public static int Run(string[] args)
    {
        HomeIslandGround.Fill();
        Whole = args.Contains("beside-whole");
        args = args.Where(a => a != "beside-whole").ToArray();
        if (args.Length < 3)
        {
            Console.WriteLine($"town-keep <place> <file>, or town-keep all <folder> [place ...]; the places: {string.Join(", ", PlaceList.Keys)}");
            return 1;
        }
        if (args[1] != "all") return PlaceList.Find(args[1]) is { } place ? One(place, args[2]) : throw new ArgumentException($"no place {args[1]}: one of {string.Join(", ", PlaceList.Keys)}");
        int wrong = 0;
        foreach (var p in PlaceList.Keys.Select(PlaceList.Find).Where(p => args.Length < 4 || args.Skip(3).Contains(p.key)))
            try
            {
                wrong += One(p, Path.Combine(args[2], p.key + ".town"));
            }
            catch (Exception e)
            {
                wrong++;
                Console.WriteLine($"BROKE {p.key}: {e}");
            }
        return wrong;
    }
}
