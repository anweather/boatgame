// Every door, stair, ladder, gangway, bridge and way of a town tried by itself, close up: the triangles of the very town TownWalked walks, cut to a small patch round each and laid into columns 3 cm wide, on which a body of the player's own size (TownStride's round and its skin, 1.7 m tall) goes from before it to past it and back again by no long way round, and then one with a log on its shoulder, 0.6 m across from 1.15 m up; a ladder has a place before its foot as wide as a person with a bundle, room for the body on every rung, a floor to step off to and something to hold over its head (but for a ladder to a sleeping shelf, a bed under the roof that nobody can stand on: its people lie there, a player does not get up); what fails says what stands there. `dotnet run --project core/Islands -c Release -- tried <settlement key> [...]` prints the table and each that fails.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class TownTried
{
    public const float Cell = 0.03f, Wide = 0.4f, Tall = 1.7f, LoadWide = 0.6f, LoadTall = 1.7f, Round = 1.5f, Turns = 2f, Apart = 3f, HoldLow = 0.3f, HoldHigh = 1.3f, HoldWithin = 1f, StepMost = 0.32f, Dips = 0.45f;
    const float Index = 2f;

    public readonly TownWalked town;
    public readonly SortedDictionary<string, (int tried, int wrong, int laden)> counted = new();
    public readonly List<string> faults = new(), laden = new();
    readonly Dictionary<(int, int), List<(int source, int triangle)>> near = new();

    sealed class Try
    {
        public string kind, who, what;
        public Vector3 lo, hi, at;
        public Func<TownWalk, bool, string> goes;
        public bool byHand;
    }

    public TownTried(TownWalked town)
    {
        this.town = town;
        for (int s = 0; s < town.sources.Count; s++)
        {
            var v = town.sources[s].triangles;
            for (int t = 0; t < v.Count; t += 3)
            {
                Vector3 lo = Vector3.Min(v[t], Vector3.Min(v[t + 1], v[t + 2])), hi = Vector3.Max(v[t], Vector3.Max(v[t + 1], v[t + 2]));
                for (int x = At(lo.x); x <= At(hi.x); x++)
                    for (int z = At(lo.z); z <= At(hi.z); z++)
                    {
                        if (!near.TryGetValue((x, z), out var list)) near[(x, z)] = list = new List<(int, int)>();
                        list.Add((s, t));
                    }
            }
        }
        var tries = Doors().Concat(Climbs()).Concat(Ways()).ToList();
        var said = new (string plain, string laden)[tries.Count];
        Parallel.For(0, tries.Count, i =>
        {
            var patch = Patch(tries[i].lo, tries[i].hi);
            string plain = tries[i].goes(patch, false);
            said[i] = (plain, plain != null || tries[i].byHand ? null : tries[i].goes(patch.Again(LoadWide, LoadTall), true));
        });
        for (int i = 0; i < tries.Count; i++)
        {
            var t = tries[i];
            counted.TryGetValue(t.kind, out var c);
            counted[t.kind] = (c.tried + 1, c.wrong + (said[i].plain != null ? 1 : 0), c.laden + (said[i].laden != null ? 1 : 0));
            if (said[i].plain != null) faults.Add(Said(t, said[i].plain));
            if (said[i].laden != null) laden.Add(Said(t, said[i].laden));
        }
    }

    static string Said(Try t, string why) => FormattableString.Invariant($"{t.kind} | {t.who} | {t.what}: {why} | {t.at.x:0.0}, {t.at.y:0.0}, {t.at.z:0.0}");

    static int At(float v) => Mathf.FloorToInt(v / Index);

    TownWalk Patch(Vector3 lo, Vector3 hi)
    {
        var seen = new HashSet<(int, int)>();
        var by = new Dictionary<int, List<Vector3>>();
        Vector3[] a = new Vector3[12], b = new Vector3[12];
        for (int x = At(lo.x); x <= At(hi.x); x++)
            for (int z = At(lo.z); z <= At(hi.z); z++)
            {
                if (!near.TryGetValue((x, z), out var list)) continue;
                foreach (var (s, t) in list)
                {
                    var v = town.sources[s].triangles;
                    if (Mathf.Max(v[t].y, Mathf.Max(v[t + 1].y, v[t + 2].y)) < lo.y || Mathf.Min(v[t].y, Mathf.Min(v[t + 1].y, v[t + 2].y)) > hi.y || !seen.Add((s, t))) continue;
                    (a[0], a[1], a[2]) = (v[t], v[t + 1], v[t + 2]);
                    int n = TownWalk.Cut(a, 3, b, 0, lo.x, true);
                    n = TownWalk.Cut(b, n, a, 0, hi.x, false);
                    n = TownWalk.Cut(a, n, b, 2, lo.z, true);
                    n = TownWalk.Cut(b, n, a, 2, hi.z, false);
                    if (n < 3) continue;
                    if (!by.TryGetValue(s, out var into)) by[s] = into = new List<Vector3>();
                    for (int i = 1; i + 1 < n; i++)
                    {
                        into.Add(a[0]);
                        into.Add(a[i]);
                        into.Add(a[i + 1]);
                    }
                }
            }
        return new TownWalk(by.Select(p => (p.Key, p.Value)).ToList(), new[] { (new Vector2(lo.x, lo.z), new Vector2(hi.x, hi.z)) }, town.ground.Height, town.ground.Water, Tall, Wide, Cell, true);
    }

    static float Off(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

    string Goes(TownWalk patch, Vector3 a, Vector3 b, float by, float up, float most, Func<Vector3, bool> before = null, Func<Vector3, bool> past = null)
    {
        before ??= _ => true;
        past ??= _ => true;
        bool A(Vector3 p) => Off(p, a) <= by && Mathf.Abs(p.y - a.y) <= up && before(p);
        bool B(Vector3 p) => Off(p, b) <= by && Mathf.Abs(p.y - b.y) <= up && past(p);
        if (patch.Between(a, by, q => A(q.at), _ => true, 0f) == null) return "no room to stand before it" + Stops(patch, a, a);
        if (patch.Between(b, by, q => B(q.at), _ => true, 0f) == null) return "no room to stand past it" + Stops(patch, b, b);
        if (patch.Between(a, by, q => A(q.at), B, most) == null)
            return (patch.Between(a, by, q => A(q.at), B, 1000f) is { } round ? FormattableString.Invariant($"gone through only by {round:0} m round, for {Off(a, b):0.0}") : "cannot be gone through") + Stops(patch, a, b);
        return patch.Between(b, by, q => B(q.at), A, most) == null ? "cannot be come back through" + Stops(patch, b, a) : null;
    }

    string Stops(TownWalk patch, Vector3 a, Vector3 b)
    {
        for (int i = 0; i <= 20; i++)
        {
            var p = Vector3.Lerp(a, b, i / 20f);
            var floor = patch.Near(p, 0.05f, 0.6f, 0.4f).OrderByDescending(q => q.at.y).ToList();
            if (floor.Exists(q => q.stands)) continue;
            if (floor.Count == 0) return FormattableString.Invariant($" (no floor at {p.x:0.00}, {p.y:0.00}, {p.z:0.00})");
            string by = patch.Stopped(floor[0].at);
            int colon = by.IndexOf(':');
            if (colon > 0 && int.TryParse(by[..colon], out int s)) by = town.sources[s].name + by[colon..];
            return FormattableString.Invariant($" ({by} at {floor[0].at.x:0.00}, {floor[0].at.y:0.00}, {floor[0].at.z:0.00})");
        }
        return "";
    }

    const float Before = 0.95f, Past = 0.85f, ByDoor = 0.45f, Outside = 2.4f;

    IEnumerable<Try> Doors()
    {
        foreach (var s in town.sources)
        {
            if (s.recipe == null || s.recipe.shut != null) continue;
            for (int i = 0; i < s.recipe.doors.Count; i++)
            {
                var d = s.recipe.doors[i];
                var sill = s.World(d.at);
                bool front = s.building >= 0 && i == 0;
                if (s.recipe.Leaves.Any(l => l.store && Off(s.World(l.hinge), sill) < l.wide + 0.4f)) continue;
                yield return new Try
                {
                    kind = "door", who = s.name, what = $"door {i + 1}", at = sill, lo = sill - new Vector3(3.4f, 1.8f, 3.4f), hi = sill + new Vector3(3.4f, 3f, 3.4f),
                    goes = (patch, load) =>
                    {
                        if (!load && front && HangsLow(patch, s, d.at) is { } low) return low;
                        if (!load && front && InTheWay(patch, s, d.at) is { } heap) return heap;
                        string first = null;
                        foreach (var way in new[] { Vector3.forward, Vector3.right })
                        {
                            string why = Goes(patch, s.World(d.at - way * Before), s.World(d.at + way * Past), ByDoor, 0.9f, (Before + Past) * Round + Turns);
                            if (why == null) return null;
                            first ??= why;
                        }
                        return first;
                    },
                };
            }
        }
    }

    const float Stooped = 1.2f;

    string HangsLow(TownWalk patch, TownWalked.Source s, Vector3 sill)
    {
        Vector3 a = s.World(sill - Vector3.forward * Outside), b = s.World(sill - Vector3.forward * Before);
        if (!town.walk.Near(a, ByDoor, 0.5f, 0.5f).Any(q => q.reached)) return null;
        float most = (Outside - Before) * Round + Turns;
        return Goes(patch, a, b, ByDoor, 0.6f, most) is { } why && why.Contains($"({s.name}: ") && Goes(patch.Again(Wide, Stooped), a, b, ByDoor, 0.6f, most) == null ? $"something hangs lower than a head before it, {why}" : null;
    }

    const float WayIn = 0.6f, Level = 0.3f;
    const int LaneWide = 8;
    static readonly float[] Lane = Enumerable.Range(-8, 17).Select(k => 0.05f * k).ToArray();

    string InTheWay(TownWalk patch, TownWalked.Source s, Vector3 sill)
    {
        for (float z = 0.2f; z <= WayIn; z += 0.1f)
        {
            var over = Lane.Select(x => patch.Over(s.World(sill + new Vector3(x, 0f, z)), Level, Tall)).ToArray();
            if (Enumerable.Range(0, Lane.Length - LaneWide + 1).Any(i => over.Skip(i).Take(LaneWide).All(o => o == null))) continue;
            return FormattableString.Invariant($"its way in is not free: {town.sources[over.First(o => o != null).Value.source].name} {z:0.0} m past the sill");
        }
        return null;
    }

    bool Wet(Vector3 foot) => town.ground.Height(foot.x, foot.z) < town.ground.Water - 0.3f && foot.y < town.ground.Water + 0.6f;

    IEnumerable<Try> Climbs()
    {
        var had = new List<TownWalked.Climb>();
        foreach (var c in town.Climbs)
        {
            if (had.Exists(o => o.on == c.on && Vector3.Distance(o.Foot, c.Foot) < 0.75f && Vector3.Distance(o.Head, c.Head) < 0.75f)) continue;
            had.Add(c);
            if (c.name.EndsWith(FjordHomes.ShelfLadder)) continue;
            Vector3 lo = c.treads.Aggregate(Vector3.Min) - new Vector3(1.6f, 1f, 1.6f), hi = c.treads.Aggregate(Vector3.Max) + new Vector3(1.6f, 2.6f, 1.6f);
            yield return new Try { kind = ByHand(c) ? "ladder" : c.kind, who = c.on.name, what = FormattableString.Invariant($"{c.name}, {c.Rise:0.0} m up"), at = c.Foot, lo = lo, hi = hi, byHand = ByHand(c), goes = (patch, load) => ByHand(c) ? ByHand(patch, c) : OnFoot(patch, c) };
        }
    }

    static bool OffTreads(TownWalked.Climb c, Vector3 p, int from, int to)
    {
        for (int i = from; i < to; i++)
            if (Off(c.treads[i], p) < 0.25f && Mathf.Abs(c.treads[i].y - p.y) < 0.3f) return false;
        return true;
    }

    static bool ByHand(TownWalked.Climb c) => c.ByHand || c.laddered;

    string OnFoot(TownWalk patch, TownWalked.Climb c)
    {
        float up = c.kind == "bridge" ? 0.4f : 0.36f;
        int n = c.treads.Count, k = 0;
        while (Wet(c.Foot) && k < n - 1 && c.treads[k].y < town.ground.Water - Dips) k++;
        for (int i = k + 1; c.kind != "bridge" && i < n; i++)
            if (c.treads[i].y - c.treads[i - 1].y > StepMost && Off(c.treads[i], c.treads[i - 1]) < 0.6f) return FormattableString.Invariant($"step {i + 1} is {c.treads[i].y - c.treads[i - 1].y:0.00} m high");
        if (k > 0) return Goes(patch, c.treads[k], c.Head, 0.85f, up, c.Run * Round + 2f * Turns, null, p => p.y > c.Head.y - 0.13f && OffTreads(c, p, 0, n - 1));
        return Goes(patch, c.Foot, c.Head, 0.85f, up, c.Run * Round + 2f * Turns, p => p.y < c.Foot.y + 0.1f && OffTreads(c, p, 1, n), p => p.y > c.Head.y - 0.13f && OffTreads(c, p, 0, n - 1));
    }

    string ByHand(TownWalk patch, TownWalked.Climb c)
    {
        var way = c.Head - c.Foot;
        way.y = 0f;
        way = way.magnitude < 0.05f ? c.on.turn * Vector3.forward : way.normalized;
        var side = new Vector3(way.z, 0f, -way.x);
        if (!Wet(c.Foot) && !patch.Again(LoadWide, LoadTall).Near(c.Foot - way * 0.35f, 0.75f, 0.75f, 0.35f).Any(q => q.stands)) return "no place before its foot as wide as a person with a bundle" + Stops(patch, c.Foot - way * 0.4f, c.Foot - way * 0.4f);
        for (int i = 0; i < c.treads.Count; i++)
        {
            var t = c.treads[i];
            if (t.y < c.Foot.y + 0.3f) continue;
            (float y, int source)? over = null;
            bool free = false;
            foreach (float back in new[] { 0.2f, 0.32f })
                foreach (float aside in new[] { 0f, 0.1f, -0.1f })
                {
                    over = patch.Over(t - way * back + side * aside, 0.45f, 1.55f);
                    free |= over == null;
                }
            if (!free) return FormattableString.Invariant($"{town.sources[over.Value.source].name} stands in it, {over.Value.y - t.y:0.0} m over rung {i + 1} of {c.treads.Count}");
        }
        if (!patch.Near(c.Head + way * 0.4f, 0.75f, 0.2f, 0.5f).Any(q => q.stands && Off(q.at, c.Foot) > 0.2f)) return "no floor to step off to at its head" + Stops(patch, c.Head + way * 0.4f, c.Head + way * 0.4f);
        bool held = patch.Within(new Vector2(c.Head.x - HoldWithin, c.Head.z - HoldWithin), new Vector2(c.Head.x + HoldWithin, c.Head.z + HoldWithin), c.Head.y + HoldLow, c.Head.y + HoldHigh).Any();
        return held ? null : "nothing to hold on to over its head";
    }

    const float BoardsUp = 5f;

    Vector3 OnItsBoards(Vector3 p, float within)
    {
        float water = town.ground.Water;
        if (p.y > water - 0.2f) return p;
        var boards = town.walk.Near(new Vector3(p.x, water, p.z), within, 0f, BoardsUp).Where(q => q.reached && q.source >= 0).OrderBy(q => Off(q.at, p)).ToList();
        return boards.Count == 0 ? p : new Vector3(p.x, boards[0].at.y, p.z);
    }

    IEnumerable<Try> Ways()
    {
        foreach (var (name, line, half) in TownWalkMaker.Heights(town.place))
        {
            float within = Mathf.Clamp(half, 0.45f, 1.2f), up = 0.7f;
            var at = new List<(Vector3 p, float along)> { (line[0], 0f) };
            float along = 0f;
            for (int k = 1; k < line.Length; k++)
            {
                float length = Vector3.Distance(line[k - 1], line[k]);
                int n = Mathf.Max(1, Mathf.CeilToInt(length / Apart));
                for (int i = 1; i <= n; i++) at.Add((Vector3.Lerp(line[k - 1], line[k], i / (float)n), along + length * i / n));
                along += length;
            }
            for (int i = 0; i < at.Count; i++) at[i] = (OnItsBoards(at[i].p, within), at[i].along);
            at.RemoveAll(q => q.p.y < town.ground.Water - 0.2f || !town.walk.Near(q.p, within, up, up).Any(s => s.reached));
            string kind = name.Contains("gangway") ? "gangway" : name.Contains("bridge") || name.Contains("plank") || name.Contains("brow") ? "plank or bridge" : "way";
            for (int k = 1; k < at.Count; k++)
            {
                Vector3 a = at[k - 1].p, b = at[k].p;
                float far = at[k].along - at[k - 1].along;
                if (far > 2f * Apart) continue;
                var pad = new Vector3(within + 1.4f, 1.6f, within + 1.4f);
                yield return new Try { kind = kind, who = name, what = $"{at[k - 1].along:0} to {at[k].along:0} m along it", at = a, lo = Vector3.Min(a, b) - pad, hi = Vector3.Max(a, b) + pad + Vector3.up, goes = (patch, load) => Goes(patch, a, b, within, up, far * Round + Turns + within) };
            }
        }
    }

    public string Table() => string.Join("\n", counted.Select(c => $"| {town.key} | {c.Key} | {c.Value.tried} | {c.Value.wrong} | {c.Value.laden} |"));

    public const string Head = "| Town | What | Tried | Fails | Fails with a load |\n|---|---|---|---|---|";
}

[PlaceTool("tried")]
public static class TownTriedTool
{
    public static int Run(string[] args)
    {
        Console.WriteLine(TownTried.Head);
        int wrong = 0;
        foreach (string key in args.Skip(1))
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var walked = new TownWalked(key);
            double made = clock.Elapsed.TotalSeconds;
            var tried = new TownTried(walked);
            Console.WriteLine(tried.Table());
            foreach (string f in tried.faults) Console.WriteLine("FAULT " + f);
            foreach (string f in tried.laden) Console.WriteLine("LOAD " + f);
            Console.WriteLine($"{key}: walked in {made:0} s, tried in {clock.Elapsed.TotalSeconds - made:0} s");
            wrong += tried.faults.Count;
        }
        return wrong > 0 ? 1 : 0;
    }
}
