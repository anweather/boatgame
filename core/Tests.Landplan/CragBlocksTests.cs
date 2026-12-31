// Great outcrops in beds (684): whole from wherever one looks though their hidden faces are left out, broad and not tall, in more than one block and no two alike, moss on their ledges and dark where beds meet, no island dearer than before 667, and none that keeps a sailor who climbs about on it.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CragBlocksTests
{
    static float Slope(Vector2 p) => 20f + 0.5f * p.x - 0.15f * p.y;

    static (List<Vector3> verts, CragTold told, Vector3 size) One(int seed, int most = RockCrag.GreatBudget)
    {
        float wide = Mathf.Lerp(RockCrag.GreatFrom, 7f, Seeded.Unit(seed, 1));
        var size = new Vector3(wide, wide * Mathf.Lerp(0.6f, 1.1f, Seeded.Unit(seed, 2)), wide * Mathf.Lerp(0.6f, 0.9f, Seeded.Unit(seed, 3)));
        var verts = new List<Vector3>();
        var told = CragBlocks.Lay(new IslandRocks.Rock { kind = IslandRocks.Kind.Outcrop, at = new Vector3(0f, 19.9f, 0f), size = size, turn = Quaternion.Euler(0f, 360f * Seeded.Unit(seed, 4), 0f), own = Seeded.Unit(seed, 667), seed = seed }, new List<IslandRocks.Rock>(), new[] { new CragFeet(), new CragFeet() }, most, Slope, verts, new List<int>());
        return (verts, told, size);
    }

    static bool Hit(List<Vector3> v, int t, Vector3 from, Vector3 way, out float far, out bool front)
    {
        Vector3 a = v[t], ab = v[t + 1] - a, ac = v[t + 2] - a, p = Vector3.Cross(way, ac);
        float det = Vector3.Dot(ab, p);
        (far, front) = (0f, det > 0f);
        if (Mathf.Abs(det) < 1e-9f) return false;
        var s = from - a;
        float u = Vector3.Dot(s, p) / det;
        if (u < 0f || u > 1f) return false;
        var q = Vector3.Cross(s, ab);
        float w = Vector3.Dot(way, q) / det;
        if (w < 0f || u + w > 1f) return false;
        far = Vector3.Dot(ac, q) / det;
        return far > 1e-4f;
    }

    [Test]
    public void NoOneLooksIntoAHollowRock()
    {
        int rays = 0, into = 0;
        for (int seed = 0; seed < 60; seed++)
        {
            var (verts, _, size) = One(seed);
            for (int k = 0; k < 400; k++)
            {
                float a = 6.2832f * Seeded.Unit(seed, 100 + k), b = 6.2832f * Seeded.Unit(seed, 900 + k);
                var from = new Vector3(Mathf.Cos(a) * size.x * 2f, 0f, Mathf.Sin(a) * size.x * 2f);
                from.y = Slope(new Vector2(from.x, from.z)) + Mathf.Lerp(0.5f, 6f, Seeded.Unit(seed, 1700 + k));
                var to = new Vector3(Mathf.Cos(b) * size.x * 0.4f, 0f, Mathf.Sin(b) * size.z * 0.4f);
                to.y = Slope(new Vector2(to.x, to.z)) + size.y * Seeded.Unit(seed, 2500 + k);
                float near = float.MaxValue;
                bool front = true;
                var way = (to - from).normalized;
                for (int t = 0; t < verts.Count; t += 3)
                    if (Hit(verts, t, from, way, out float far, out bool faces) && far < near) (near, front) = (far, faces);
                if (near == float.MaxValue) continue;
                var on = from + way * near;
                if (on.y < Slope(new Vector2(on.x, on.z))) continue;
                rays++;
                if (!front) into++;
            }
        }
        TestContext.Out?.WriteLine($"{into} of {rays} looks met the back of a face");
        Assert.Greater(rays, 8000);
        Assert.LessOrEqual(into, rays / 2000);
    }

    [Test]
    public void EachIsBroadInItsOwnWayAndWithinItsTriangles()
    {
        var seen = new HashSet<string>();
        for (int seed = 0; seed < 60; seed++)
        {
            var (verts, told, size) = One(seed);
            Assert.That(verts.Count / 3, Is.InRange(60, RockCrag.GreatBudget));
            Assert.AreEqual(verts.Count, told.tone.Count);
            Assert.AreEqual(verts.Count, told.moss.Count);
            var over = verts.Select(v => v.y - Slope(new Vector2(v.x, v.z))).ToList();
            Assert.That(over.Max(), Is.InRange(0.4f * size.y, 1.4f * size.x), $"{seed}");
            Assert.Less(verts.Max(v => new Vector2(v.x, v.z).magnitude), size.x, $"{seed} keeps to its place");
            Assert.IsTrue(told.moss.Any(m => m > 0.3f) && told.moss.All(m => m is >= 0f and <= 1f));
            Assert.Less(told.tone.Min() * 2f, told.tone.Max(), "dark where beds meet");
            seen.Add($"{over.Max():0.00} {verts.Count}");
        }
        Assert.Greater(seen.Count, 50);
    }

    [Test]
    public void APoorerIslandsRockIsPlainerAndStillWithinWhatItIsGiven([Values(70, 80, 95)] int most)
    {
        for (int seed = 0; seed < 60; seed++)
        {
            var (verts, told, size) = One(seed, most);
            Assert.That(verts.Count / 3, Is.InRange(35, most), $"{seed}");
            Assert.AreEqual(verts.Count, told.tone.Count);
            Assert.Greater(verts.Max(v => v.y - Slope(new Vector2(v.x, v.z))), 0.35f * size.y, $"{seed}");
        }
    }

    [Test]
    public void ADarkStoneIsLiftedAndAPaleOneNotBleached()
    {
        var dark = new Vector4(0.03f, 0.03f, 0.03f, 1f);
        var pale = new Vector4(0.4f, 0.4f, 0.4f, 1f);
        Assert.Greater(RockCrag.Toned(dark, 2f).x, 0.09f);
        Assert.Less(RockCrag.Toned(pale, 2f).x, 0.41f);
    }

    [Test]
    public void NoForestIslandIsDearerThanBefore667([Values(1, 2, 3, 4, 5, 6, 7, 8)] int world)
    {
        var plan = IslandPlan.Forest(world);
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        var made = IslandRocks.Build(plan, heights, n, step, null);
        int before = made.rocks.Sum(r => RockCrag.Before(r.kind)), great = made.rocks.Count(r => r.told != null);
        TestContext.Out?.WriteLine($"world {world}: {made.verts.Length / 3} triangles, {before} before 667, {great} great");
        Assert.LessOrEqual(made.verts.Length / 3, before);
    }

    [Test]
    public void NoMadeIslandIsDearerThanBefore667()
    {
        var world = IslandWorld.Current;
        var home = world.Home(1).DockHead;
        MadeIslands.Use(world);
        try
        {
            var near = new List<IslandPlan>();
            world.Near(1, home, 25000f, near);
            int asked = 0, great = 0;
            foreach (var plan in near.Where(p => p.kind != IslandKind.Cay))
            {
                var heights = BeachPlants.Heights(plan, out int n, out float step);
                var made = IslandRocks.Build(plan, heights, n, step, null);
                Assert.LessOrEqual(made.verts.Length / 3, made.rocks.Sum(r => RockCrag.Before(r.kind)), $"{plan.seed}");
                asked++;
                great += made.rocks.Count(r => r.told != null);
            }
            TestContext.Out?.WriteLine($"{asked} made islands asked, {great} great rocks");
            Assert.Greater(great, 100);
        }
        finally
        {
            MadeIslands.Stop(world);
        }
    }

    [Test]
    public void AHoleTooDeepToJumpOutOfKeepsSomebodyAndAShallowOneDoesNot()
    {
        CragFeet Dug(float deep)
        {
            var feet = new CragFeet().Round(Vector2.zero, 3f, p => 0f);
            void Ledge(float west, float east, float south, float north)
            {
                Vector3 a = new(west, deep, south), b = new(west, deep, north), c = new(east, deep, north), d = new(east, deep, south);
                feet.Laid(a, b, c);
                feet.Laid(a, c, d);
            }
            Ledge(-1f, -0.4f, -1f, 1f);
            Ledge(0.4f, 1f, -1f, 1f);
            Ledge(-0.5f, 0.5f, -1f, -0.4f);
            Ledge(-0.5f, 0.5f, 0.4f, 1f);
            return feet;
        }
        Assert.Greater(Dug(1.2f).Keeps(2f, out _), 10);
        Assert.AreEqual(0, Dug(0.8f).Keeps(2f, out _));
    }

    [Test]
    public void NobodyIsKeptOnOne([Values(1, 2, 3, 4, 5, 6, 7, 8)] int world)
    {
        var plan = IslandPlan.Forest(world);
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        var made = IslandRocks.Build(plan, heights, n, step, null);
        var kept = new List<string>();
        int asked = 0, between = 0;
        foreach (var r in made.rocks.Where(r => r.told != null))
        {
            asked++;
            float Ground(Vector2 p) => IslandRocks.GroundAt(heights, n, step, plan.half, p);
            int held = Held(new[] { r }, made.verts, r, Ground, out var where);
            if (Held(made.rocks, made.verts, r, Ground, out _) > held) between++;
            if (held > 0) kept.Add($"{r.at} wide {r.size.x:0.0} {held} cells at {where - r.at}");
        }
        TestContext.Out?.WriteLine($"{asked} asked, {kept.Count} keep somebody, {between} between two rocks\n{string.Join("\n", kept)}");
        Assert.Greater(asked, 15);
        Assert.IsEmpty(kept);
        Assert.LessOrEqual(between, 1, "no more than before");
    }

    static int Held(IReadOnlyList<IslandRocks.Rock> rocks, Vector3[] verts, IslandRocks.Rock of, System.Func<Vector2, float> ground, out Vector3 where)
    {
        CragFeet feet = new CragFeet().Round(new Vector2(of.at.x, of.at.z), of.size.x * 1.5f, ground), beside = new CragFeet().Round(new Vector2(of.at.x, of.at.z), of.size.x * 1.5f, ground, 0.5f);
        foreach (var r in rocks)
            for (int t = r.first; t < r.first + r.count; t += 3)
            {
                feet.Laid(verts[t], verts[t + 1], verts[t + 2]);
                beside.Laid(verts[t], verts[t + 1], verts[t + 2]);
            }
        int first = feet.Keeps(0.8f * of.size.x, out where);
        return first > 0 ? first : beside.Keeps(0.8f * of.size.x, out where);
    }
}
