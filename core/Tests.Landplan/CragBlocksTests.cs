// Great outcrops in beds (684): whole from wherever one looks though their hidden faces are left out, broad and not tall, in more than one block and no two alike, moss on their ledges and dark where beds meet, no island dearer than before 667, and none that keeps a sailor who climbs about on it.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CragBlocksTests
{
    static float Slope(Vector2 p) => 20f + 0.5f * p.x - 0.15f * p.y;

    static (List<Vector3> verts, CragTold told, Vector3 size) One(int seed)
    {
        float wide = Mathf.Lerp(RockCrag.GreatFrom, 7f, Seeded.Unit(seed, 1));
        var size = new Vector3(wide, wide * Mathf.Lerp(0.6f, 1.1f, Seeded.Unit(seed, 2)), wide * Mathf.Lerp(0.6f, 0.9f, Seeded.Unit(seed, 3)));
        var verts = new List<Vector3>();
        var told = RockForm.Lay(seed, IslandRocks.Kind.Outcrop, RockShape.Round, new Vector3(0f, 19.9f, 0f), size, Quaternion.Euler(0f, 360f * Seeded.Unit(seed, 4), 0f), Slope, verts, new List<int>());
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
            Assert.That(verts.Count / 3, Is.InRange(60, RockCrag.GreatMost));
            Assert.AreEqual(verts.Count, told.tone.Count);
            Assert.AreEqual(verts.Count, told.moss.Count);
            var over = verts.Select(v => v.y - Slope(new Vector2(v.x, v.z))).ToList();
            Assert.That(over.Max(), Is.InRange(0.4f * size.y, 1.4f * size.x), $"{seed}");
            Assert.Less(verts.Max(v => new Vector2(v.x, v.z).magnitude), size.x * 1.25f, $"{seed} keeps to its place");
            Assert.IsTrue(told.moss.Any(m => m > 0.5f) && told.moss.All(m => m is >= 0f and <= 1f));
            Assert.Less(told.tone.Min() * 2f, told.tone.Max(), "dark where beds meet");
            seen.Add($"{over.Max():0.00} {verts.Count}");
        }
        Assert.Greater(seen.Count, 50);
    }

    static int Before667(IslandRocks.Kind kind) => kind switch
    {
        IslandRocks.Kind.Outcrop => 70,
        IslandRocks.Kind.Boulder => 64,
        IslandRocks.Kind.Block => 20,
        _ => 36,
    };

    [Test]
    public void NoForestIslandIsDearerThanBefore667([Values(1, 2, 3, 4, 5, 6, 7, 8)] int world)
    {
        var plan = IslandPlan.Forest(world);
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        var made = IslandRocks.Build(plan, heights, n, step, null);
        int before = made.rocks.Sum(r => Before667(r.kind)), great = made.rocks.Count(r => r.told != null);
        TestContext.Out?.WriteLine($"world {world}: {made.verts.Length / 3} triangles, {before} before 667, {great} great");
        Assert.LessOrEqual(made.verts.Length / 3, before);
    }

    [Test]
    public void AHoleTooDeepToJumpOutOfKeepsSomebodyAndAShallowOneDoesNot()
    {
        CragFeet Dug(float deep) => new CragFeet(Vector2.zero, 3f, p => Mathf.Abs(p.x) < 0.4f && Mathf.Abs(p.y) < 0.4f ? -deep : 0f);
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
        CragFeet feet = new(new Vector2(of.at.x, of.at.z), of.size.x * 1.5f, ground), beside = new(new Vector2(of.at.x + 0.5f * CragFeet.Cell, of.at.z + 0.5f * CragFeet.Cell), of.size.x * 1.5f, ground);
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
