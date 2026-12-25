// The cliffs' mesh (C185): surface nets closed on a sphere, two chunks joined with no gap, the faces turned out, the vertices on the surface, and the forest island's recess behind the fall meshed with its roof over a walker.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CliffMeshTests
{
    static readonly Lazy<ForestCliffs> Made = new(() => ForestCliffs.Of(IslandPlan.MakeForest(1, IslandPlan.MakeKeptHome(1))));

    static float Sphere(Vector3 p) => (p - new Vector3(3.1f, 2.7f, 3.3f)).magnitude - 2.2f;

    static Dictionary<(long, long), int> EdgeUses(IEnumerable<(List<Vector3> verts, List<int> tris)> parts)
    {
        var ids = new Dictionary<(long, long, long), long>();
        long Id(Vector3 v)
        {
            var key = ((long)Mathf.Round(v.x * 1000f), (long)Mathf.Round(v.y * 1000f), (long)Mathf.Round(v.z * 1000f));
            if (!ids.TryGetValue(key, out long id)) ids[key] = id = ids.Count;
            return id;
        }
        var uses = new Dictionary<(long, long), int>();
        foreach (var (verts, tris) in parts)
            for (int t = 0; t < tris.Count; t += 3)
                for (int e = 0; e < 3; e++)
                {
                    long a = Id(verts[tris[t + e]]), b = Id(verts[tris[t + (e + 1) % 3]]);
                    var key = (Math.Min(a, b), Math.Max(a, b));
                    uses[key] = uses.TryGetValue(key, out int n) ? n + 1 : 1;
                }
        return uses;
    }

    static int Inward(CliffMesh mesh, Func<Vector3, float> field)
    {
        int wrong = 0;
        for (int t = 0; t < mesh.tris.Count; t += 3)
        {
            Vector3 a = mesh.verts[mesh.tris[t]], b = mesh.verts[mesh.tris[t + 1]], c = mesh.verts[mesh.tris[t + 2]];
            var facing = Vector3.Cross(b - a, c - a);
            if (facing.sqrMagnitude < 1e-10f) continue;
            var middle = (a + b + c) / 3f;
            if (field(middle + facing.normalized * 0.05f) < field(middle - facing.normalized * 0.05f)) wrong++;
        }
        return wrong;
    }

    [Test]
    public void ASphereIsClosedTurnedOutAndOnItsSurface()
    {
        var mesh = CliffMesh.Build(Sphere, Vector3.zero, 14, 14, 14, 0.5f);
        var uses = EdgeUses(new[] { (mesh.verts, mesh.tris) });
        float off = mesh.verts.Max(v => Mathf.Abs(Sphere(v)));
        Console.WriteLine($"sphere: {mesh.verts.Count} vertices, {mesh.tris.Count / 3} triangles, {mesh.samples} samples, the furthest vertex {off:0.000} m off the surface");
        Assert.Greater(mesh.tris.Count, 300);
        Assert.IsTrue(uses.Values.All(n => n == 2));
        Assert.AreEqual(0, Inward(mesh, Sphere));
        Assert.Less(off, 0.05f);
    }

    [Test]
    public void TwoChunksJoinWithNoGap()
    {
        var left = CliffMesh.Build(Sphere, Vector3.zero, 6, 14, 14, 0.5f);
        var right = CliffMesh.Build(Sphere, new Vector3(3f, 0f, 0f), 8, 14, 14, 0.5f);
        var uses = EdgeUses(new[] { (left.verts, left.tris), (right.verts, right.tris) });
        int open = uses.Values.Count(n => n != 2);
        Console.WriteLine($"two chunks: {left.tris.Count / 3} and {right.tris.Count / 3} triangles, {open} edges not shared by two");
        Assert.AreEqual(0, open);
    }

    [Test]
    public void TheRecessBehindTheFallIsMeshedWithItsRoof()
    {
        var cliffs = Made.Value;
        var xz = cliffs.falls.frame.World(ForestCliffs.FallsReach, -1f);
        float bench = cliffs.beds.bench;
        var min = new Vector3(xz.x - 8f, bench - 3f, xz.y - 8f);
        var mesh = CliffMesh.Build(cliffs.Distance, min, 32, 24, 32, 0.5f, p => (int)cliffs.BedAt(p).kind);
        int roof = 0;
        for (int t = 0; t < mesh.tris.Count; t += 3)
        {
            Vector3 a = mesh.verts[mesh.tris[t]], b = mesh.verts[mesh.tris[t + 1]], c = mesh.verts[mesh.tris[t + 2]];
            var facing = Vector3.Cross(b - a, c - a).normalized;
            if (facing.y < -0.6f && a.y > bench + 1.5f && a.y < bench + 6f) roof++;
        }
        var offs = mesh.verts.Select(v => Mathf.Abs(cliffs.Distance(v))).OrderBy(d => d).ToList();
        float off = offs[^1], most = offs[(int)(offs.Count * 0.95f)];
        int full = 35 * 27 * 35;
        Console.WriteLine($"behind the fall: {mesh.verts.Count} vertices, {mesh.tris.Count / 3} triangles, {roof} facing down under the cap, {mesh.samples} samples ({full} for every corner), 95 in 100 vertices within {most:0.000} m of the surface, the furthest {off:0.000} m off, kinds {string.Join(",", mesh.kinds.Distinct().OrderBy(k => k))}");
        Assert.Greater(roof, 20);
        Assert.Less(most, 0.1f);
        Assert.Less(off, 0.5f * Mathf.Sqrt(3f) * 1.05f);
        Assert.Less(Inward(mesh, cliffs.Distance), mesh.tris.Count / 3 / 20);
        Assert.Greater(mesh.kinds.Distinct().Count(), 1);
    }

    [Test]
    public void TheSameSeedGivesTheSameMesh()
    {
        var cliffs = Made.Value;
        var again = ForestCliffs.Of(IslandPlan.MakeForest(1, IslandPlan.MakeKeptHome(1)));
        var xz = cliffs.sea.frame.World(cliffs.sea.frame.length * 0.4f, 0f);
        var min = new Vector3(xz.x - 8f, -4f, xz.y - 8f);
        var a = CliffMesh.Build(cliffs.Distance, min, 32, 32, 32, 0.5f);
        var b = CliffMesh.Build(again.Distance, min, 32, 32, 32, 0.5f);
        Assert.Greater(a.tris.Count, 100);
        Assert.IsTrue(a.verts.SequenceEqual(b.verts));
        Assert.IsTrue(a.tris.SequenceEqual(b.tris));
    }
}
