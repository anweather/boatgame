using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// A chunk of broken cliff as it is drawn (#1660): light enough to hand over in one frame, the same made twice, and with no line of sky between two chunks of different fineness: rays from the sea at the seams, each going well into the rock and not past an edge of it, each meeting a face close by (the shader draws both sides of one).
public sealed class CliffPieceTests
{
    public const int MostBytes = 220 * 1024;

    [Test]
    public void ACornerLiesInMemoryAsTheMeshReadsIt()
    {
        int Off(string field) => (int)System.Runtime.InteropServices.Marshal.OffsetOf<CliffPiece.Corner>(field);
        Assert.That(new[] { Off("at"), Off("look"), Off("way") }, Is.EqualTo(new[] { 0, 12, 16 }), "the place, then the colour, then the first texture coordinate, as Unity orders a mesh's streams");
        Assert.That(System.Runtime.InteropServices.Marshal.SizeOf<CliffPiece.Corner>(), Is.EqualTo(CliffPiece.CornerBytes));
    }

    [Test]
    public void EveryChunkIsSmallEnoughForAFrameAndHalfAsHeavyAsItsSkin()
    {
        var of = CliffHeadland.Made();
        var open = new CliffOpen(of);
        for (int level = 0; level < CliffKey.Levels; level++)
        {
            int most = 0, raw = 0, rock = 0;
            foreach (var key in CliffHeadland.Leaves(of, level).Where((_, k) => level < 2 || k % 7 == 0))
            {
                var p = CliffPiece.Made(of, open, key);
                most = Mathf.Max(most, p.Bytes);
                raw += p.raw;
                rock += (p.rock.curtain + p.ground.curtain) / 3;
                Assert.That(p.rock.corners.Length, Is.LessThan(65000));
                Assert.That(p.rock.tris.All(t => t >= 0 && t < p.rock.corners.Length));
            }
            TestContext.Out.WriteLine($"{CliffKey.CellOf(level)} m: the most a chunk {most / 1024} KB; {raw} triangles of skin, {rock} drawn with the stones");
            Assert.That(most, Is.LessThan(MostBytes));
            Assert.That(rock, Is.LessThan(raw * (level >= CliffKey.Near ? 1.3f : 1f)));
        }
    }

    [Test]
    public void TheSameMadeTwice()
    {
        var a = CliffHeadland.Made();
        var b = CliffHeadland.Made();
        CliffOpen x = new(a), y = new(b);
        foreach (var key in CliffHeadland.Leaves(a, CliffKey.Near).Where((_, k) => k % 11 == 0))
        {
            CliffPiece p = CliffPiece.Made(a, x, key), q = CliffPiece.Made(b, y, key);
            Assert.That(p.rock.tris, Is.EqualTo(q.rock.tris));
            Assert.That(p.rock.corners.Select(c => (c.at, c.look)), Is.EqualTo(q.rock.corners.Select(c => (c.at, c.look))));
        }
    }

    [Test]
    public void TheDarkInsideNeverStandsOutOfTheRock()
    {
        var of = CliffHeadland.Made("chalk");
        var seen = new BrokenCliffs.Seen();
        int faces = 0, asked = 0, bare = 0;
        foreach (var key in CliffHeadland.Leaves(of, 0))
        {
            var core = CliffPiece.Core(of, key);
            faces += core.tris.Length / 3;
            for (int t = 0; t < core.tris.Length; t += 3)
                for (int k = 0; k < 12; k++)
                {
                    float u = Seeded.Unit(t, k, 1), v = Seeded.Unit(t, k, 2);
                    if (u + v > 1f) (u, v) = (1f - u, 1f - v);
                    Vector3 a = core.corners[core.tris[t]].at, b = core.corners[core.tris[t + 1]].at, c = core.corners[core.tris[t + 2]].at;
                    asked++;
                    if (of.At(a + (b - a) * u + (c - a) * v, seen, out _) == RockSide.Air) bare++;
                }
        }
        TestContext.Out.WriteLine($"{faces} faces of core, {bare} of {asked} places on them out in the air");
        Assert.That(faces, Is.GreaterThan(800));
        Assert.That(bare, Is.LessThan(asked / 100));
    }

    sealed class Sight
    {
        readonly Dictionary<(int, int, int), List<(Vector3 a, Vector3 b, Vector3 c)>> near = new();
        const float Cell = 6f;

        static int Of(float v) => Mathf.FloorToInt(v / Cell);

        public void Add(CliffPiece.Part part)
        {
            for (int t = 0; t < part.tris.Length; t += 3)
            {
                Vector3 a = part.corners[part.tris[t]].at, b = part.corners[part.tris[t + 1]].at, c = part.corners[part.tris[t + 2]].at, lo = Vector3.Min(a, Vector3.Min(b, c)), hi = Vector3.Max(a, Vector3.Max(b, c));
                for (int x = Of(lo.x); x <= Of(hi.x); x++)
                    for (int y = Of(lo.y); y <= Of(hi.y); y++)
                        for (int z = Of(lo.z); z <= Of(hi.z); z++)
                        {
                            if (!near.TryGetValue((x, y, z), out var some)) near[(x, y, z)] = some = new();
                            some.Add((a, b, c));
                        }
            }
        }

        public bool Meets(Vector3 from, Vector3 way, float to, out float met)
        {
            met = float.MaxValue;
            bool meets = false;
            var seen = new HashSet<(int, int, int)>();
            for (float d = 0f; d <= to; d += Cell * 0.4f)
            {
                var p = from + way * d;
                var key = (Of(p.x), Of(p.y), Of(p.z));
                if (!seen.Add(key) || !near.TryGetValue(key, out var some)) continue;
                foreach (var (a, b, c) in some)
                {
                    Vector3 u = b - a, v = c - a, n = Vector3.Cross(u, v);
                    float facing = Vector3.Dot(n, way);
                    if (facing == 0f) continue;
                    float t = Vector3.Dot(n, a - from) / facing;
                    if (t < 0f || t > to || t >= met) continue;
                    var q = from + way * t;
                    const float e = -1e-5f;
                    float all = n.sqrMagnitude;
                    if (Vector3.Dot(Vector3.Cross(b - a, q - a), n) < e * all || Vector3.Dot(Vector3.Cross(c - b, q - b), n) < e * all || Vector3.Dot(Vector3.Cross(a - c, q - c), n) < e * all) continue;
                    met = t;
                    meets = true;
                }
            }
            return meets;
        }
    }

    [TestCase(66f, "basalt")]
    [TestCase(66f, "chalk")]
    [TestCase(66f, "sandstone")]
    [TestCase(150f, "chalk")]
    [TestCase(450f, "basalt")]
    public void NoLineOfSkyBetweenChunksOfTwoFinenesses(float off, string rock)
    {
        var of = CliffHeadland.Made(rock);
        var open = new CliffOpen(of);
        var s = CliffHeadland.Stream(of);
        var by = new Vector3(off, 3f, 0f);
        CliffHeadland.Settle(s, by);
        var shown = s.Holding.Where(s.Shown).ToList();
        Assert.That(shown.Select(k => k.level).Distinct().Count(), Is.GreaterThanOrEqualTo(2));
        var pieces = shown.AsParallel().Select(k => CliffPiece.Made(of, open, k)).ToList();
        var sight = new Sight();
        foreach (var p in pieces)
        {
            sight.Add(p.rock);
            sight.Add(p.ground);
        }
        foreach (var key in s.Coarsest.Where(k => !s.Shown(k))) sight.Add(CliffPiece.Core(of, key));
        var level = shown.ToHashSet();
        int Level(Vector3 p)
        {
            for (int l = 0; l < CliffKey.Levels; l++)
            {
                float size = BrokenSkin.Size(CliffKey.CellOf(l));
                var k = new CliffKey(l, Mathf.FloorToInt(p.x / size), Mathf.FloorToInt(p.y / size), Mathf.FloorToInt(p.z / size));
                if (level.Contains(k)) return l;
            }
            return -1;
        }
        var seen = new BrokenCliffs.Seen();
        var broad = new BrokenCliffs.Seen(true);
        bool Left(Vector3 p, float cell) => !of.Hold(cell).Gone(Mathf.RoundToInt(p.x / cell), Mathf.RoundToInt(p.y / cell), Mathf.RoundToInt(p.z / cell), cell < 2f ? seen : broad);
        bool Deep(Vector3 p) => of.At(p, seen, out _) != RockSide.Air && Left(p, 0.5f) && Left(p, 1f) && Left(p, 2f) && Left(p, 4f);
        int rays = 0, open_ = 0, bare = 0;
        string first = null;
        foreach (var p in pieces)
            for (int t = p.rock.curtain; t < p.rock.tris.Length; t += 6)
            {
                Vector3 at = p.rock.corners[p.rock.tris[t]].at;
                if (!of.InHole(at.x, at.z) || at.y < 0.5f) continue;
                int mine = p.key.level;
                float cell = p.key.Cell;
                bool seam = false;
                for (int k = 0; k < 6; k++)
                {
                    var o = at + new Vector3(k == 0 ? cell : k == 1 ? -cell : 0f, k == 2 ? cell : k == 3 ? -cell : 0f, k == 4 ? cell : k == 5 ? -cell : 0f);
                    int l = Level(o);
                    seam |= l >= 0 && l != mine;
                }
                if (!seam) continue;
                foreach (var eye in new[] { by, by + new Vector3(30f, 25f, 40f), by + new Vector3(20f, 60f, -60f) })
                    for (int j = 0; j < 3; j++)
                    {
                        float U(int k) => (Seeded.Unit(t, rays, j, k) - 0.5f) * 1.2f * cell;
                        var way = (at + new Vector3(U(1), U(2), U(3)) - eye).normalized;
                        float far = 0f, into = -1f;
                        for (; far < off + 140f && into < 0f; far += 0.3f)
                        {
                            bool deep = true;
                            for (int d = 0; d < 8 && deep; d++) deep = Deep(eye + way * (far + 0.5f * d));
                            if (deep) into = far;
                        }
                        var hit = eye + way * into;
                        if (into < 0f || !of.InHole(hit.x, hit.z)) continue;
                        Vector3 side = Vector3.Cross(way, Vector3.up).normalized * (1.5f * cell), up = Vector3.Cross(side, way).normalized * (1.5f * cell), within = hit + way * 3f;
                        if (!Deep(within + side) || !Deep(within - side) || !Deep(within + up) || !Deep(within - up)) continue;
                        rays++;
                        if (sight.Meets(eye, way, into + 9f, out _)) continue;
                        bare++;
                        if (!sight.Meets(eye, way, into + 120f, out _))
                        {
                            open_++;
                            first ??= $"from {eye} toward {hit}, a {cell} m chunk's edge";
                        }
                    }
            }
        TestContext.Out.WriteLine($"{pieces.Count} chunks shown, {pieces.Sum(p => p.Triangles)} triangles; {rays} rays at the seams, {bare} see deeper into the rock, {open_} see the sky: {first}");
        Assert.That(rays, Is.GreaterThan(40));
        Assert.That(open_, Is.LessThanOrEqualTo(rays / 2000), first);
        Assert.That(bare, Is.LessThanOrEqualTo(2 + rays / 500), "pinholes that show the dark of the rock");
    }
}
