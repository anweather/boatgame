using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Broken rock on steep ground (#1660), on a made-up headland: the same to the bit whatever order its chunks are made in and to a kept digest, chunks that join, kept ground left whole, low and gentle ground left alone, stones that leave room for a body, and off unless asked.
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

    const long KeptDigest = 4921281498976297927;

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

    [Test]
    public void TheWallIsBrokenAndTheKeptGroundIsNot()
    {
        var bare = Cliffs();
        var kept = new List<KeptRound>();
        for (int k = 0; k < 24; k++)
        {
            float x = 0f, z = 0f, a = k * 0.2617994f, dx = Mathf.Cos(a), dz = Mathf.Sin(a);
            while (bare.Drawn(x + dx, z + dz) > bare.Drawn(x, z) - 0.6f && x * x + z * z < 9000f) (x, z) = (x + dx, z + dz);
            kept.Add(new KeptRound(new Vector3(x, bare.Drawn(x, z), z), 1.3f, 0.6f));
        }
        var of = Cliffs(kept: kept);
        var seen = new BrokenCliffs.Seen();
        int cut = 0;
        foreach (var r in kept)
        {
            Assert.That(of.Top(r.x, r.z, seen), Is.EqualTo(of.Drawn(r.x, r.z)).Within(0.3f));
            if (Mathf.Abs(bare.Top(r.x, r.z, seen) - bare.Drawn(r.x, r.z)) > 0.5f) cut++;
        }
        Assert.That(cut, Is.GreaterThan(4), "on the rim, most of it would have broken away");
    }

    [Test]
    public void LowAndGentleGroundIsLeftAlone()
    {
        Assert.That(Cliffs(5f, 1.5f).Any, Is.False, "under six metres");
        Assert.That(Cliffs(30f, 45f).Any, Is.False, "gentle");
        Assert.That(Cliffs(30f, 8f).Any, Is.True);
    }

    [Test]
    public void EveryRockKeepsTwelveWalls([Values("basalt", "chalk", "sandstone")] string rock)
    {
        var set = WallSets.Of(Folder, rock);
        Assert.That(set.Length, Is.EqualTo(WallSets.Each));
        foreach (var p in set) Assert.That(p.Cuts, Is.GreaterThan(400));
        Assert.That(new FileInfo(Path.Combine(Folder, rock + ".walls")).Length, Is.LessThan(500 * 1024));
    }

    [Test]
    public void BigStonesTouchOrLeaveRoomForABody()
    {
        var of = Cliffs();
        var stones = CliffStones.Near(of, -Half, -Half, Half, Half, false);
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
