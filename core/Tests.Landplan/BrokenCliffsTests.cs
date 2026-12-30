using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Broken rock on steep ground (#1660), on a made-up headland: the same to the bit whatever order its chunks are made in and to a kept digest, chunks that join, kept ground left whole, low and gentle ground left alone, heaps that lie no steeper than stones, trees that stand or have gone down with the rim, whole columns, stones that leave room for a body, and off unless asked.
public sealed class BrokenCliffsTests
{
    const int N = 101;
    const float Step = 2f, Half = 100f;

    static string Folder
    {
        get
        {
            var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (at != null && !Directory.Exists(Path.Combine(at.FullName, "unity/Assets/StreamingAssets"))) at = at.Parent;
            return Path.Combine(at.FullName, "unity/Assets/StreamingAssets", WallSets.FolderName);
        }
    }

    static float[] Ground(float tall, float wide)
    {
        var h = new float[N * N];
        for (int j = 0; j < N; j++)
            for (int i = 0; i < N; i++)
            {
                float x = i * Step - Half, z = j * Step - Half, inland = 60f + 6f * BrokenCliffs.Noise(x / 30f, z / 30f, 9) - Mathf.Sqrt(x * x + z * z);
                h[j * N + i] = inland < 0f ? Mathf.Max(-12f, inland * 0.12f) : 0.5f + tall * Mathf.Clamp01((inland - 6f) / wide) + 0.04f * inland;
            }
        return h;
    }

    static BrokenCliffs Cliffs(float tall = 38f, float wide = 9f, string rock = "basalt", List<KeptRound> kept = null) => new(Ground(tall, wide), N, Step, Half, 7, WallSets.Of(Folder, rock), kept);

    static long Digest(BrokenSkin s)
    {
        unchecked
        {
            long d = 17;
            foreach (var p in s.at) d = ((d * 31 + Mathf.RoundToInt(p.x * 256f)) * 31 + Mathf.RoundToInt(p.y * 256f)) * 31 + Mathf.RoundToInt(p.z * 256f);
            foreach (int t in s.tris) d = d * 31 + t;
            foreach (var f in s.faces) d = d * 31 + (int)f.side + 8 * f.young + 64 * f.tone + (f.soft ? 1024 : 0) + (f.scar ? 2048 : 0);
            return d;
        }
    }

    [Test]
    public void TheCubesKeptOfTheRockAreWhatTheRockSays()
    {
        var of = Cliffs();
        var (kept, seen, plain) = (new RockCubes(of), new BrokenCliffs.Seen(), new BrokenCliffs.Seen());
        int one = Mathf.RoundToInt(RockCubes.Cell * BrokenCliffs.Unit), stone = 0;
        for (int round = 0; round < 2; round++)
            for (int x = -130; x <= 130; x += 7)
                for (int z = -130; z <= 130; z += 7)
                {
                    int y0 = -40 + (x + z & 31);
                    ulong bits = kept.From(x, y0, z, 50, seen);
                    float ground = of.Ground(x * 0.5f, z * 0.5f), heap = of.Heap(x * 0.5f, z * 0.5f);
                    for (int k = 0; k < 50; k++)
                    {
                        bool rock = (y0 + k) * 0.5f < Mathf.Max(ground, heap) && of.At(x * one, (y0 + k) * one, z * one, ground, heap, of.Spare(x * 0.5f, z * 0.5f), plain, out _) != RockSide.Air;
                        Assert.That((bits >> k & 1UL) != 0UL, Is.EqualTo(rock), $"{x} {y0 + k} {z}");
                        stone += rock ? 1 : 0;
                    }
                }
        Assert.That(stone, Is.GreaterThan(1000));
    }

    static long[] Digests(BrokenCliffs of, bool backward)
    {
        var chunks = BrokenSkin.Chunks(of, 1f);
        var all = new long[chunks.Count];
        for (int k = 0; k < all.Length; k++)
        {
            int c = backward ? all.Length - 1 - k : k;
            all[c] = Digest(BrokenSkin.Made(of, 1f, chunks[c].x, chunks[c].y, chunks[c].z));
        }
        return all;
    }

    [Test]
    public void TheSameToTheBitInAnyOrderAndToAKeptDigest()
    {
        var once = Digests(Cliffs(), false);
        Assert.That(Digests(Cliffs(), true), Is.EqualTo(once));
        long all = once.Aggregate(3L, (d, one) => unchecked(d * 31 + one));
        Assert.That(all, Is.EqualTo(KeptDigest), "made otherwise than on the machine the digest was taken on");
    }

    const long KeptDigest = -8314893105974013368;

    [Test]
    public void ChunksJoinWithNoGap()
    {
        var of = Cliffs();
        var edges = new Dictionary<(Vector3, Vector3), int>();
        int triangles = 0;
        foreach (var (x, y, z) in BrokenSkin.Chunks(of, 1f))
        {
            var s = BrokenSkin.Made(of, 1f, x, y, z, false);
            triangles += s.faces.Count;
            for (int k = 0; k < s.tris.Count; k++)
            {
                Vector3 a = s.at[s.tris[k]], b = s.at[s.tris[k - k % 3 + (k + 1) % 3]];
                edges[(a, b)] = edges.GetValueOrDefault((a, b)) + 1;
            }
        }
        int open = 0;
        foreach (var e in edges)
        {
            var (a, b) = e.Key;
            if (edges.GetValueOrDefault((b, a)) == e.Value) continue;
            bool inside = true;
            for (int k = 0; k < 9; k++) inside &= of.InHole(a.x + (k % 3 - 1) * 3f, a.z + (k / 3 - 1) * 3f);
            if (inside && a.y > -8f) open++;
        }
        Assert.That(triangles, Is.GreaterThan(20000));
        Assert.That(open, Is.LessThan(triangles / 1000), "open edges away from the hole's outline");
    }

    [TestCase("basalt", 1f)]
    [TestCase("chalk", 1f)]
    [TestCase("sandstone", 1f)]
    [TestCase("columns", 1f)]
    [TestCase("basalt", 2f)]
    [TestCase("chalk", 4f)]
    public void NoChipOfRockHangsInTheAir(string rock, float cell)
    {
        var of = CliffHeadland.Made(rock);
        var place = new Dictionary<Vector3, int>();
        var up = new List<int>();
        var at = new List<Vector3>();
        int Root(int k)
        {
            while (up[k] != k) k = up[k] = up[up[k]];
            return k;
        }
        var faces = new List<(int a, int b, int c)>();
        foreach (var (x, y, z) in BrokenSkin.Chunks(of, cell))
        {
            var s = BrokenSkin.Made(of, cell, x, y, z, false);
            var own = s.at.Select(p =>
            {
                if (!place.TryGetValue(p, out int k))
                {
                    place[p] = k = at.Count;
                    at.Add(p);
                    up.Add(k);
                }
                return k;
            }).ToArray();
            for (int t = 0; t < s.tris.Count; t += 3)
            {
                faces.Add((own[s.tris[t]], own[s.tris[t + 1]], own[s.tris[t + 2]]));
                up[Root(own[s.tris[t + 1]])] = Root(own[s.tris[t]]);
                up[Root(own[s.tris[t + 2]])] = Root(own[s.tris[t]]);
            }
        }
        var holds = new float[at.Count];
        foreach (var (a, b, c) in faces) holds[Root(a)] += Vector3.Dot(at[a] - at[Root(a)], Vector3.Cross(at[b] - at[Root(a)], at[c] - at[Root(a)])) / 6f;
        var bodies = Enumerable.Range(0, at.Count).GroupBy(Root).Where(b => b.Count() >= 4).Select(b => (rock: holds[b.Key], lo: b.Select(k => at[k]).Aggregate(Vector3.Min), hi: b.Select(k => at[k]).Aggregate(Vector3.Max), goesOn: b.Any(k => !of.InHole(at[k].x, at[k].z) && of.At(new Vector3(at[k].x, of.Drawn(at[k].x, at[k].z) - 0.5f, at[k].z), new BrokenCliffs.Seen(), out _) != RockSide.Air))).ToList();
        var chips = bodies.Where(b => !b.goesOn && b.rock > 0f && b.lo.y > 2f && (b.hi - b.lo).magnitude is var wide && wide > 1.5f * cell && wide < 5f * cell).ToList();
        TestContext.Out.WriteLine($"{rock} at {cell} m: {bodies.Count} bodies, {bodies.Count(b => !b.goesOn && b.rock < 0f)} hollows shut in, {chips.Count} chips in the air: {string.Join(" ", chips.Take(4).Select(b => $"{(b.lo + b.hi) * 0.5f} {(b.hi - b.lo).magnitude:0.0} m, {b.rock:0.0} m3"))}");
        Assert.That(chips, Is.Empty);
    }

    [Test]
    public void FlatFacesMergedKeepTheChunksSides()
    {
        var of = Cliffs();
        int before = 0, after = 0;
        foreach (var (x, y, z) in BrokenSkin.Chunks(of, 0.5f).Where((_, k) => k % 9 == 0))
        {
            var whole = BrokenSkin.Made(of, 0.5f, x, y, z, false);
            var merged = BrokenSkin.Made(of, 0.5f, x, y, z);
            before += whole.faces.Count;
            after += merged.faces.Count;
            var kept = new HashSet<Vector3>(merged.at);
            Assert.That(merged.at.All(new HashSet<Vector3>(whole.at).Contains), "a merged point stands where a point stood");
            Assert.That(kept.Count, Is.LessThanOrEqualTo(whole.at.Count));
        }
        Assert.That(after, Is.LessThan(before * 0.75f));
    }

    static List<KeptRound> AlongTheRim(BrokenCliffs bare, float whole, float fades)
    {
        var kept = new List<KeptRound>();
        for (int k = 0; k < 24; k++)
        {
            float x = 0f, z = 0f, a = k * 0.2617994f, dx = Mathf.Cos(a), dz = Mathf.Sin(a);
            while (bare.Drawn(x + dx, z + dz) > bare.Drawn(x, z) - 0.6f && x * x + z * z < 9000f) (x, z) = (x + dx, z + dz);
            kept.Add(new KeptRound(new Vector3(x, bare.Drawn(x, z), z), whole, fades));
        }
        return kept;
    }

    [Test]
    public void TheWallIsBrokenAndTheKeptGroundIsNot()
    {
        var bare = Cliffs();
        var kept = AlongTheRim(bare, 2.7f, CliffsKept.WayFades);
        var of = Cliffs(kept: kept);
        var seen = new BrokenCliffs.Seen();
        int cut = 0;
        foreach (var r in kept)
        {
            Assert.That(of.Top(r.x, r.z, seen), Is.EqualTo(of.Drawn(r.x, r.z)).Within(0.3f));
            if (Mathf.Abs(bare.Top(r.x, r.z, seen) - bare.Drawn(r.x, r.z)) > 0.5f) cut++;
        }
        Assert.That(cut, Is.GreaterThan(4), "on the rim, most of it would have broken away");
        Assert.That(of.TreesFell, Is.Zero, "a way never falls");
    }

    [Test]
    public void ATreeOnTheRimStandsOnRockOrHasGoneDown()
    {
        var kept = AlongTheRim(Cliffs(), CliffsKept.TreeRound, CliffsKept.TreeFades);
        var of = Cliffs(kept: kept);
        var seen = new BrokenCliffs.Seen();
        int fell = 0, stood = 0;
        foreach (var r in kept)
        {
            var foot = new Vector3(r.x, of.Drawn(r.x, r.z), r.z);
            var now = CliffTrees.Now(of, foot, seen, out var at, out var up);
            Assert.That(up.magnitude, Is.EqualTo(1f).Within(0.01f));
            if (now == TreeNow.Fell)
            {
                fell++;
                Assert.That(at.y, Is.LessThan(foot.y - 10f), "it lies below");
                Assert.That(up.y, Is.LessThan(0.5f), "it lies down");
                continue;
            }
            if (now == TreeNow.Gone) continue;
            stood++;
            Assert.That((at.x, at.z), Is.EqualTo((foot.x, foot.z)));
            Assert.That(at.y, Is.EqualTo(of.Top(r.x, r.z, seen)).Within(0.3f), "on its rim, or on the ledge left when its ground broke");
            Assert.That(up.y, Is.GreaterThan(0.95f));
        }
        Assert.That(stood, Is.Positive);
        Assert.That(fell, Is.EqualTo(of.TreesFell).And.InRange(1, 20));
    }

    [Test]
    public void AHeapLiesAtTheFootAndIsNeverSteeperThanStonesLie()
    {
        var of = Cliffs();
        int heaped = 0, steep = 0;
        for (float z = -90f; z < 90f; z += 1f)
            for (float x = -90f; x < 90f; x += 1f)
            {
                float ground = of.Drawn(x, z), here = of.Heap(x, z), beside = of.Heap(x + 3f, z);
                if (here < ground + 0.5f || beside < of.Drawn(x + 3f, z) + 0.5f) continue;
                heaped++;
                if (Mathf.Abs(here - beside) > 3f * 1.2f) steep++;
            }
        Assert.That(heaped, Is.GreaterThan(500));
        Assert.That(steep, Is.LessThan(heaped / 50));
    }

    [Test]
    public void ColumnsAreWholeAndGraniteAndColumnsBreakToo()
    {
        var of = Cliffs(rock: WallSets.Columns);
        Assert.That(of.Columned);
        var seen = new BrokenCliffs.Seen();
        var sides = new Dictionary<(int, int, int), RockSide>();
        int asked = 0;
        for (float x = -60f; x < 60f; x += 0.7f)
            for (float z = -60f; z < 60f; z += 0.7f)
            {
                var side = of.At(new Vector3(x, 22f, z), seen, out var place);
                if (place.piece == null || place.drum.high == 0) continue;
                asked++;
                var key = (place.drum.i, place.drum.j, place.drum.k);
                if (sides.TryGetValue(key, out var had)) Assert.That(side, Is.EqualTo(had), "a drum is all there or all gone");
                sides[key] = side;
            }
        Assert.That(asked, Is.GreaterThan(500));
        Assert.That(sides.Values.Distinct().Count(), Is.GreaterThan(1));
        Assert.That(Cliffs(rock: "granite").Any);
    }

    [Test]
    public void LowAndGentleGroundIsLeftAlone()
    {
        Assert.That(Cliffs(5f, 1.5f).Any, Is.False, "under six metres");
        Assert.That(Cliffs(30f, 45f).Any, Is.False, "gentle");
        Assert.That(Cliffs(30f, 8f).Any, Is.True);
    }

    [Test]
    public void EveryRockKeepsTwelveWalls([Values("basalt", "chalk", "sandstone", "granite")] string rock)
    {
        var set = WallSets.Of(Folder, rock);
        Assert.That(set.Length, Is.EqualTo(WallSets.Each));
        foreach (var p in set) Assert.That(p.Cuts, Is.GreaterThan(rock == "granite" ? 200 : 400));
        Assert.That(new FileInfo(Path.Combine(Folder, rock + ".walls")).Length, Is.LessThan(500 * 1024));
    }

    [Test]
    public void BigStonesTouchOrLeaveRoomForABody()
    {
        var of = Cliffs();
        var stones = CliffStones.Near(of, -Half, -Half, Half, Half);
        Assert.That(stones.Count, Is.GreaterThan(20));
        for (int a = 0; a < stones.Count; a++)
            for (int b = 0; b < a; b++)
            {
                float dx = stones[a].at.x - stones[b].at.x, dz = stones[a].at.z - stones[b].at.z, gap = Mathf.Sqrt(dx * dx + dz * dz) - (stones[a].size + stones[b].size) * 0.8f;
                Assert.That(gap <= 0f || gap >= CliffStones.Room - 0.001f, $"a gap of {gap:0.00} m");
            }
    }

    [Test]
    public void OffUnlessAsked()
    {
        Assert.That(BrokenCliffsSwitch.On(null), Is.False);
        Assert.That(BrokenCliffsSwitch.On(new[] { "game", "-aboard" }), Is.False);
        Assert.That(BrokenCliffsSwitch.On(new[] { "game", BrokenCliffsSwitch.Asked }), Is.True);
    }
}
