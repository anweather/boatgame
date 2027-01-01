// What a loose rock's corners are told of the edges near them (697): on a plain block the true distances and turns, the same on both sides of an edge; where two blocks meet an inner corner; and on a whole island numbers that fit in halves, no dot told of an edge it lies beyond.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class RockEdgesTests
{
    static List<Vector3> Box(Vector3 lo, Vector3 hi)
    {
        Vector3 P(int k) => new((k & 1) == 0 ? lo.x : hi.x, (k & 2) == 0 ? lo.y : hi.y, (k & 4) == 0 ? lo.z : hi.z);
        var verts = new List<Vector3>();
        foreach (var f in new[] { new[] { 0, 4, 6, 2 }, new[] { 1, 3, 7, 5 }, new[] { 2, 6, 7, 3 }, new[] { 0, 1, 5, 4 }, new[] { 0, 2, 3, 1 }, new[] { 4, 5, 7, 6 } })
            foreach (int k in new[] { 0, 1, 2, 0, 2, 3 }) verts.Add(P(f[k]));
        return verts;
    }

    static (Vector4[] off, Vector2[] turns) Told(List<Vector3> verts) => Told(verts, out _);

    static (Vector4[] off, Vector2[] turns) Told(List<Vector3> verts, out float[] inner) => Told(verts, out inner, out _);

    static (Vector4[] off, Vector2[] turns) Told(List<Vector3> verts, out float[] inner, out Vector3[] near)
    {
        var all = verts.ToArray();
        var told = new Vector4[all.Length];
        var turns = new Vector2[all.Length];
        inner = new float[all.Length];
        near = new Vector3[all.Length];
        RockEdges.OfOne(all, RockWeathering.FlatNormals(all), 0, all.Length, told, turns, inner, near);
        return (told, turns);
    }

    [Test]
    public void ABlockTellsEachCornerItsFourEdges()
    {
        var verts = Box(Vector3.zero, Vector3.one);
        var (told, turns) = Told(verts);
        for (int t = 0; t < verts.Count; t += 3)
        {
            var middle = (told[t] + told[t + 1] + told[t + 2]) / 3f;
            Assert.AreEqual(turns[t], turns[t + 1]);
            Assert.AreEqual(turns[t], turns[t + 2]);
            for (int e = 0; e < RockEdges.Edges; e++)
            {
                Assert.That(middle[e], Is.EqualTo(1f / 3f).Within(1e-3f).Or.EqualTo(2f / 3f).Within(1e-3f));
                Assert.AreEqual(Mathf.PI * 0.5f, RockEdges.TurnOf(RockEdges.TurnIn(turns[t], e)), RockEdges.TurnStep * 0.5f);
            }
        }
    }

    [Test]
    public void WhereABlockStandsInAnotherIsAnInnerCorner()
    {
        var verts = Box(Vector3.zero, new Vector3(2f, 1f, 2f));
        verts.AddRange(Box(new Vector3(0.5f, 0.5f, 0.5f), new Vector3(1.5f, 2f, 1.5f)));
        Told(verts, out var inner);
        int foot = 0;
        for (int k = 36; k < 72; k++) if (Mathf.Abs(inner[k] - (verts[k].y - 1f)) < 1e-3f) foot++;
        Assert.AreEqual(24, foot, "the four walls of the one that stands in it");
    }

    [Test]
    public void ASliverFoldedOntoItsFaceIsNoEdge()
    {
        Vector3 a = new(0f, 0f, 0f), b = new(2f, 0f, 0f), c = new(2f, 0f, 2f), d = new(0f, 0f, 2f), bent = new(1.1f, 0f, 1.05f);
        var (told, turns) = Told(new List<Vector3> { a, c, b, a, bent, c, a, d, bent, bent, d, c });
        for (int k = 0; k < 3; k++)
            for (int e = 0; e < RockEdges.Edges; e++) Assert.AreEqual(0, RockEdges.TurnIn(turns[k], e));
    }

    [Test]
    public void EveryTurnComesBackAsItWasTold()
    {
        for (float turn = 0.14f; turn < 2.47f; turn += 0.05f)
        {
            Assert.AreEqual(turn, RockEdges.TurnOf(RockEdges.TurnTold(turn)), RockEdges.TurnStep);
        }
        Assert.AreEqual(0f, RockEdges.TurnOf(0));
        Assert.That(RockEdges.Told(9f, 9f), Is.EqualTo(RockEdges.Codes - 1));
    }

    [Test]
    public void LavaIsSharperThanSandstoneAndAGreatRockRounderThanASmall()
    {
        Assert.That(RockEdges.RoundTold(StoneWear.Angular, 3f), Is.LessThan(RockEdges.RoundTold(StoneWear.Flat, 3f)));
        Assert.That(RockEdges.RoundTold(StoneWear.Flat, 3f), Is.LessThan(RockEdges.RoundTold(StoneWear.Round, 3f)));
        Assert.That(RockEdges.RoundTold(StoneWear.Round, 1f), Is.LessThan(RockEdges.RoundTold(StoneWear.Round, 6f)));
        Assert.That(RockEdges.RoundOf(RockEdges.Rounds - 1), Is.InRange(0.1f, 0.13f));
    }

    [Test]
    public void AWholeIslandsRocksAreToldInNumbersThatFit()
    {
        var plan = IslandPlan.Home(1);
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        var made = IslandRocks.Build(plan, heights, n, step, null);
        int near = 0, beyond = 0;
        for (int t = 0; t < made.edges.Length; t += 3)
        {
            var code = made.turns[t];
            Assert.That(Mathf.Max(code.x, code.y), Is.InRange(0f, 4194303f));
            for (int e = 0; e < RockEdges.Edges; e++)
            {
                if (RockEdges.TurnIn(code, e) == 0) continue;
                near++;
                for (int c = 0; c < 3; c++)
                    if (made.edges[t + c][e] < -0.13f - (made.worn[t + c] - made.verts[t + c]).magnitude) beyond++;
            }
        }
        Assert.That(near, Is.GreaterThan(made.edges.Length / 6));
        Assert.AreEqual(0, beyond);
    }

    static float Slope(Vector2 p) => 20f + 0.5f * p.x - 0.15f * p.y;

    [Test]
    public void AGreatOutcropsDotByAnEdgeIsToldOfIt()
    {
        int near = 0, missed = 0;
        for (int seed = 0; seed < 40; seed++)
        {
            float wide = Mathf.Lerp(RockCrag.GreatFrom, 7f, Seeded.Unit(seed, 1));
            var v = new List<Vector3>();
            CragBlocks.Lay(new IslandRocks.Rock { kind = IslandRocks.Kind.Outcrop, at = new Vector3(0f, 19.9f, 0f), size = new Vector3(wide, wide * 0.9f, wide * 0.8f), turn = Quaternion.identity, own = Seeded.Unit(seed, 667), seed = seed }, new List<IslandRocks.Rock>(), new[] { new CragFeet(), new CragFeet() }, RockCrag.GreatBudget, Slope, v, new List<int>());
            var (told, turns) = Told(v, out _, out var drawn);
            var n = RockWeathering.FlatNormals(v.ToArray());
            var edges = new Dictionary<(Vector3, Vector3), int>();
            for (int k = 0; k < v.Count; k++) edges[(v[k], v[k / 3 * 3 + (k + 1) % 3])] = k / 3;
            foreach (var ((a, b), t) in edges)
            {
                var inward = Vector3.Cross(n[3 * t], b - a).normalized;
                if ((b - a).magnitude < 0.05f || !edges.TryGetValue((b, a), out int beyond) || Vector3.Dot(n[3 * t], n[3 * beyond]) > 0.88f || Vector3.Dot(n[3 * beyond], inward) > 0f) continue;
                for (int u = 0; u < n.Length; u += 3)
                {
                    if (Vector3.Dot(n[u], n[3 * t]) < 0.985f || v[u] != a && v[u + 1] != a && v[u + 2] != a && v[u] != b && v[u + 1] != b && v[u + 2] != b) continue;
                    for (int i = 0; i <= 8; i++)
                        for (int j = 0; j <= 8 - i; j++)
                        {
                            var share = new Vector3(8 - i - j, i, j) / 8f;
                            var p = v[u] * share.x + v[u + 1] * share.y + v[u + 2] * share.z;
                            float on = Mathf.Clamp01(Vector3.Dot(p - a, b - a) / (b - a).sqrMagnitude), off = Vector3.Dot(inward, drawn[u] * share.x + drawn[u + 1] * share.y + drawn[u + 2] * share.z - a);
                            if ((p - a - (b - a) * on).magnitude > 0.12f) continue;
                            near++;
                            bool found = false;
                            for (int e = 0; e < RockEdges.Edges; e++)
                                found |= RockEdges.TurnIn(turns[u], e) > 0 && Mathf.Abs(told[u][e] * share.x + told[u + 1][e] * share.y + told[u + 2][e] * share.z - off) < 0.03f;
                            if (!found) missed++;
                        }
                }
            }
        }
        TestContext.Out?.WriteLine($"{missed} of {near} places by an edge are not told of it");
        Assert.That(missed, Is.LessThan(near / 100));
    }

    static float Worn(Vector4[] off, Vector2[] turns, int t, Vector3 share)
    {
        float high = 0f;
        for (int e = 0; e < RockEdges.Edges; e++)
        {
            int told = RockEdges.TurnIn(turns[t], e), all = (int)(e < 2 ? turns[t].x : turns[t].y) / (e % 2 == 0 ? 1 : RockEdges.Codes) % RockEdges.Codes;
            if (told == 0) continue;
            float sine = Mathf.Sin(RockEdges.TurnOf(told)), soft = 2.9f * Mathf.Sqrt(sine) * Mathf.Min(RockEdges.WideStep * (all / RockEdges.Turns), 0.12f), under = -Mathf.Max(off[t][e] * share.x + off[t + 1][e] * share.y + off[t + 2][e] * share.z, 0f) * sine;
            float both = Mathf.Max(soft - Mathf.Abs(high - under), 0f);
            high = Mathf.Max(high, under) + 0.25f * both * both / soft;
        }
        return high;
    }

    [Test]
    public void TheTwoSidesOfASeamAgreeHowDeepTheWearIs()
    {
        int seams = 0, part = 0;
        for (int seed = 0; seed < 40; seed++)
        {
            float wide = Mathf.Lerp(RockCrag.GreatFrom, 7f, Seeded.Unit(seed, 1));
            var v = new List<Vector3>();
            CragBlocks.Lay(new IslandRocks.Rock { kind = IslandRocks.Kind.Outcrop, at = new Vector3(0f, 19.9f, 0f), size = new Vector3(wide, wide * 0.9f, wide * 0.8f), turn = Quaternion.identity, own = Seeded.Unit(seed, 667), seed = seed }, new List<IslandRocks.Rock>(), new[] { new CragFeet(), new CragFeet() }, RockCrag.GreatBudget, Slope, v, new List<int>());
            var (off, turns) = Told(v);
            var edges = new Dictionary<(Vector3, Vector3), int>();
            for (int k = 0; k < v.Count; k++) edges[(v[k], v[k / 3 * 3 + (k + 1) % 3])] = k;
            foreach (var ((a, b), k) in edges)
            {
                if (!edges.TryGetValue((b, a), out int o)) continue;
                for (float along = 0.1f; along < 1f; along += 0.2f)
                {
                    var mine = Vector3.zero;
                    var other = Vector3.zero;
                    (mine[k % 3], mine[(k + 1) % 3]) = (1f - along, along);
                    (other[o % 3], other[(o + 1) % 3]) = (along, 1f - along);
                    seams++;
                    if (Mathf.Abs(Worn(off, turns, k / 3 * 3, mine) - Worn(off, turns, o / 3 * 3, other)) > 0.03f) part++;
                }
            }
        }
        TestContext.Out?.WriteLine($"{part} of {seams} places on a seam part by more than 3 cm");
        Assert.That(part, Is.LessThan(seams / 100));
    }

    [Test]
    public void APeakIsDrawnInButNeverFarAndNoFlatCornerMoves()
    {
        int moved = 0;
        for (int seed = 0; seed < 40; seed++)
        {
            float wide = Mathf.Lerp(RockCrag.GreatFrom, 7f, Seeded.Unit(seed, 1));
            var v = new List<Vector3>();
            CragBlocks.Lay(new IslandRocks.Rock { kind = IslandRocks.Kind.Outcrop, at = new Vector3(0f, 19.9f, 0f), size = new Vector3(wide, wide * 0.9f, wide * 0.8f), turn = Quaternion.identity, own = Seeded.Unit(seed, 667), seed = seed }, new List<IslandRocks.Rock>(), new[] { new CragFeet(), new CragFeet() }, RockCrag.GreatBudget, Slope, v, new List<int>());
            Told(v, out _, out var drawn);
            for (int k = 0; k < v.Count; k++)
            {
                float by = (drawn[k] - v[k]).magnitude;
                Assert.That(by, Is.LessThan(0.25f));
                if (by > 0f) moved++;
            }
        }
        Assert.That(moved, Is.GreaterThan(0));
    }
}
