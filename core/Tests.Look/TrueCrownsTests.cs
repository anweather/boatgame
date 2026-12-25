// The far trees with fine crowns (#1745, ForestShapes.FineCrown): no more triangles than the plain ones, no lump wider than a branch's leaves, as tall as before, faces outward, gaps in the crown.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TrueCrownsTests
{
    static readonly ForestTrees.Kind[] Fine = { ForestTrees.Kind.Timber, ForestTrees.Kind.Resin, ForestTrees.Kind.Pine, ForestTrees.Kind.Aspen };

    [TestCaseSource(nameof(Fine))]
    public void AsTallForNoMoreTriangles(ForestTrees.Kind kind)
    {
        PlantAfarKept.Off = true;
        ForestShapes.Shape was = ForestShapes.Of(kind, false), now = ForestShapes.FineCrown(kind);
        PlantAfarKept.Off = false;
        TestContext.Out.WriteLine($"{kind}: {was.Tris} triangles before, {now.Tris} now; {was.verts.Count} points before, {now.verts.Count} now; half as wide as {was.verts.Max(v => new Vector2(v.x, v.z).magnitude):0.0} m before, {now.verts.Max(v => new Vector2(v.x, v.z).magnitude):0.0} now; near {ForestShapes.Of(kind, true).verts.Max(v => new Vector2(v.x, v.z).magnitude):0.0}");
        Assert.LessOrEqual(now.Tris, was.Tris);
        Assert.AreEqual(ForestShapes.HeightOf(kind), now.verts.Max(v => v.y), 0.01f);
        Assert.AreEqual(now.verts.Count, now.sway.Count);
        Assert.AreEqual(now.verts.Count, now.colors.Count);
        for (int t = 0; t < now.tris.Count; t += 3)
            for (int k = 0; k < 3; k++)
                if (now.verts[now.tris[t]].y > ForestShapes.HeightOf(kind) * 0.75f) Assert.Less((now.verts[now.tris[t + k]] - now.verts[now.tris[t + (k + 1) % 3]]).magnitude, ForestShapes.LumpMost * 2.6f);
    }

    static float Outward(ForestShapes.Shape s)
    {
        int with = 0;
        for (int t = 0; t < s.tris.Count; t += 3)
        {
            Vector3 a = s.verts[s.tris[t]], b = s.verts[s.tris[t + 1]], c = s.verts[s.tris[t + 2]];
            if (Vector3.Dot(Vector3.Cross(b - a, c - a), s.normals[s.tris[t]] + s.normals[s.tris[t + 1]] + s.normals[s.tris[t + 2]]) > 0f) with++;
        }
        return with / (s.tris.Count / 3f);
    }

    [TestCaseSource(nameof(Fine))]
    public void ItsFacesLookTheWayTheOthersDo(ForestTrees.Kind kind)
    {
        TestContext.Out.WriteLine($"{kind}: {Outward(ForestShapes.Of(kind, false)):0.00} before, {Outward(ForestShapes.FineCrown(kind)):0.00} now");
        Assert.Greater(Outward(ForestShapes.FineCrown(kind)), 0.97f);
    }

    static (float cover, float holes) Shadow(ForestShapes.Shape s, float from)
    {
        const float Cell = 0.25f;
        const int N = 160;
        var full = new bool[N * N];
        for (int t = 0; t < s.tris.Count; t += 3)
        {
            Vector2 P(int k) => new Vector2(s.verts[s.tris[t + k]].x / Cell + N / 2, (s.verts[s.tris[t + k]].y - from) / Cell);
            Vector2 a = P(0), b = P(1), c = P(2);
            float whole = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
            if (Mathf.Abs(whole) < 1e-5f) continue;
            for (int j = Mathf.Max(0, (int)Mathf.Min(a.y, Mathf.Min(b.y, c.y))); j <= Mathf.Min(N - 1, (int)Mathf.Max(a.y, Mathf.Max(b.y, c.y)) + 1); j++)
                for (int i = Mathf.Max(0, (int)Mathf.Min(a.x, Mathf.Min(b.x, c.x))); i <= Mathf.Min(N - 1, (int)Mathf.Max(a.x, Mathf.Max(b.x, c.x)) + 1); i++)
                {
                    float u = ((i - a.x) * (c.y - a.y) - (j - a.y) * (c.x - a.x)) / whole, v = ((b.x - a.x) * (j - a.y) - (b.y - a.y) * (i - a.x)) / whole;
                    if (u >= 0f && v >= 0f && u + v <= 1f) full[j * N + i] = true;
                }
        }
        int covered = 0, open = 0;
        for (int j = 0; j < N; j++)
        {
            int first = -1, last = -1;
            for (int i = 0; i < N; i++)
                if (full[j * N + i]) (first, last) = (first < 0 ? i : first, i);
            for (int i = first; first >= 0 && i <= last; i++)
                if (full[j * N + i]) covered++;
                else open++;
        }
        return (covered * Cell * Cell, open / (float)Mathf.Max(1, covered + open));
    }

    [TestCaseSource(nameof(Fine))]
    public void ItCoversAsMuchSkyAsTheTreeNearBy(ForestTrees.Kind kind)
    {
        float from = ForestShapes.HeightOf(kind) * 0.45f;
        var (near, was, now) = (Shadow(ForestShapes.Of(kind, true), from), Shadow(ForestShapes.Of(kind, false), from), Shadow(ForestShapes.FineCrown(kind), from));
        TestContext.Out.WriteLine($"{kind}: near {near.cover:0} m2, {near.holes:0.00} of it gaps; plain before {was.cover:0} m2, {was.holes:0.00}; now {now.cover:0} m2, {now.holes:0.00}");
        Assert.That(now.cover / near.cover, Is.InRange(0.75f, 1.25f));
    }

    [Test]
    public void ABareTrunkIsCheaperThanATree()
    {
        ForestShapes.Shape near = ForestShapes.Snag(true), far = ForestShapes.Snag(false);
        TestContext.Out.WriteLine($"a dead tree: {near.Tris} near, {far.Tris} far");
        Assert.Less(far.Tris, ForestShapes.Of(ForestTrees.Kind.Timber, false).Tris);
        Assert.Less(near.Tris, ForestShapes.Of(ForestTrees.Kind.Timber, true).Tris);
        int dead = Enumerable.Range(0, 4000).Count(k => TrueSize.Dead(k % 63 * 7.3f, k / 63 * 6.1f));
        Assert.That(dead / 4000f, Is.InRange(0.035f, 0.075f));
    }
}
