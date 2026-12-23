// The hulk landing from inside (docs/design/studies/city-from-ground/quarters/hulks/inside/): every home furnished by who lives there and by nobody else's things, nothing it wants left out, every bed, table, hearth and door on deck reached from the street door by a body as broad as the game's; every ladder climbed step by step with head room and floor at its foot and its head; a lamp in every room; and none of it drawn in the plain quarter.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HulkInsideTests
{
    const float Stoop = 1.72f;
    static readonly HulkLandingPlan plan = HulkLanding.Plan;
    static readonly Lazy<Dictionary<string, KitRecipe>> made = new(() => plan.buildings.AsParallel().Select(b => (b.household.name, r: HulkLandingKit.Make(b))).ToDictionary(m => m.name, m => m.r));

    static List<(Vector3 a, Vector3 b, Vector3 c, string look)> Faces(KitRecipe r)
    {
        var all = new List<(Vector3, Vector3, Vector3, string)>();
        foreach (var g in r.grown.Where(g => g.shown != GrownShown.Plain))
            for (int i = 0; i < g.triangles.Count; i += 3) all.Add((g.vertices[g.triangles[i]], g.vertices[g.triangles[i + 1]], g.vertices[g.triangles[i + 2]], g.look));
        return all;
    }

    static string Over(List<(Vector3 a, Vector3 b, Vector3 c, string look)> faces, Vector3 from, float high)
    {
        foreach (var (a, b, c, look) in faces)
        {
            if (Mathf.Max(a.x, Mathf.Max(b.x, c.x)) < from.x || Mathf.Min(a.x, Mathf.Min(b.x, c.x)) > from.x || Mathf.Max(a.z, Mathf.Max(b.z, c.z)) < from.z || Mathf.Min(a.z, Mathf.Min(b.z, c.z)) > from.z) continue;
            float d = (b.z - c.z) * (a.x - c.x) + (c.x - b.x) * (a.z - c.z);
            if (Mathf.Abs(d) < 1e-8f) continue;
            float u = ((b.z - c.z) * (from.x - c.x) + (c.x - b.x) * (from.z - c.z)) / d, v = ((c.z - a.z) * (from.x - c.x) + (a.x - c.x) * (from.z - c.z)) / d;
            if (u < 0f || v < 0f || u + v > 1f) continue;
            float y = u * a.y + v * b.y + (1f - u - v) * c.y - from.y;
            if (y > 0f && y < high) return $"{look} {y:0.00} m up";
        }
        return null;
    }

    [Test]
    public void EveryHomeHasItsHouseholdAndNoTwoAreAlike()
    {
        foreach (var b in plan.buildings.Where(b => b.household.use is "home" or "shop" or "inn")) Assert.IsNotNull(HulkHousehold.Of(b.household.name), b.household.name);
        Assert.AreEqual(HulkHousehold.All.Length, HulkHousehold.All.Select(h => h.own).Distinct().Count(), "one thing only theirs");
        foreach (var h in HulkHousehold.All) Assert.IsTrue(plan.buildings.Exists(b => b.household.name == h.home), $"{h.home} has no hull");
    }

    [Test]
    public void NothingAHomeWantsIsLeftOutAndAllOfItIsReached() => Assert.IsEmpty(made.Value.SelectMany(m => m.Value.storeys.SelectMany(l => l.wanting).Select(w => $"{m.Key}: {w}")));

    [Test]
    public void EveryWholeHullAndLoftHasAnUpperRoomAndEveryRoomALamp()
    {
        foreach (var b in plan.buildings)
        {
            var r = made.Value[b.household.name];
            Assert.AreEqual(b.kit switch { HulkLandingKit.HalfSunk or HulkLandingKit.CutHull => 1, HulkLandingKit.Flagship => 3, _ => 2 }, r.storeys.Count, b.household.name);
            foreach (var l in r.storeys)
            {
                Assert.Greater(l.small.Count, 0, $"{b.household.name}: a dark room");
                Assert.Greater(l.doors.Count, 0, b.household.name);
                Assert.Greater(l.clear.Count, 0, $"{b.household.name}: nowhere to stand");
            }
            if (b.kit != HulkLandingKit.CutHull && r.storeys.Count > 1) Assert.IsTrue(r.storeys.Any(l => l.stands.Any(s => s.what is "the ladder's head" or "the head of the stair")), b.household.name);
        }
    }

    [Test]
    public void WhereAPersonStandsNothingMeetsTheirHead()
    {
        var hits = plan.buildings.AsParallel().SelectMany(b =>
        {
            var r = made.Value[b.household.name];
            var faces = Faces(r);
            return r.storeys.SelectMany(l => l.stands).Select(s => (s.what, hit: Over(faces, s.at + Vector3.up * 0.2f, Stoop - 0.2f))).Where(s => s.hit != null).Select(s => $"{b.household.name}, before {s.what}: {s.hit}");
        }).ToList();
        Assert.IsEmpty(hits, string.Join("\n", hits));
    }

    [Test]
    public void EveryLadderIsClimbedWithHeadRoomFromAFloorToAFloor()
    {
        var hits = new List<string>();
        int climbed = 0;
        foreach (var b in plan.buildings)
        {
            var r = made.Value[b.household.name];
            if (r.ladders.Count == 0) continue;
            var faces = Faces(r);
            foreach (var (foot, head, wide) in r.ladders)
            {
                climbed++;
                var way = new Vector3(head.x - foot.x, 0f, head.z - foot.z).normalized;
                var side = new Vector3(-way.z, 0f, way.x);
                int steps = Mathf.RoundToInt((head.y - foot.y) / 0.23f);
                for (int k = -2; k <= steps + 2; k++)
                    foreach (float s in new[] { -0.16f, 0f, 0.16f })
                    {
                        float t = Mathf.Clamp01(k / (float)steps);
                        var at = Vector3.Lerp(foot, head, t) + way * (k < 0 ? 0.2f * k : k > steps ? 0.2f * (k - steps) : 0f) + side * s;
                        if (Over(faces, at + Vector3.up * 0.32f, Stoop - 0.32f) is { } hit) hits.Add($"{b.household.name}, step {k} of {steps}: {hit}");
                    }
                foreach (var (what, at) in new[] { ("foot", foot - way * 0.4f), ("head", head + way * 0.4f) })
                    if (Over(faces, at - Vector3.up * 0.3f, 0.45f) == null) hits.Add($"{b.household.name}: no floor at the ladder's {what}");
            }
        }
        TestContext.Out?.WriteLine($"{climbed} ladders climbed");
        Assert.Greater(climbed, 28);
        Assert.IsEmpty(hits, string.Join("\n", hits.Take(40)));
    }

    [Test]
    public void TheRoomsAreDrawnOnlyFromWithin()
    {
        foreach (var name in new[] { HulkLanding.Flag, "the net mother's stern", "the ferryman's half hull", "the sail loft" })
        {
            var plain = new KitMesh { plain = true, leavesWithin = true };
            plain.Add(made.Value[name], Vector3.zero, Quaternion.identity);
            Assert.AreEqual(0, plain.Counted().indoors, name);
        }
    }
}
