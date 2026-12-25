using NUnit.Framework;
using UnityEngine;

// The ship drawn (B261, ShipMesh): every part of her list in the meshes, a mesh a look, each face turned out (Unity's winding: a triangle's corners clockwise seen from outside), within the triangle budget.
public class ShipMeshTests
{
    [Test]
    public void EveryPartIsDrawnALookAtATimeFacingOutWithinTheBudget()
    {
        var pieces = ShipMesh.Build(ShipParts.All);
        int triangles = 0, inward = 0, vertices = 0;
        foreach (var (key, piece) in pieces)
        {
            triangles += piece.Triangles;
            vertices += piece.vertices.Count;
            for (int t = 0; t < piece.triangles.Count; t += 3)
            {
                int a = piece.triangles[t], b = piece.triangles[t + 1], c = piece.triangles[t + 2];
                var n = Vector3.Cross(piece.vertices[b] - piece.vertices[a], piece.vertices[c] - piece.vertices[a]);
                if (n.sqrMagnitude > 1e-14f && Vector3.Dot(n, piece.normals[a] + piece.normals[b] + piece.normals[c]) < 0f) inward++;
            }
            TestContext.Out?.WriteLine($"{key.look}{(key.wet ? " wet" : "")}: {piece.Triangles} triangles, {piece.vertices.Count} vertices");
        }
        TestContext.Out?.WriteLine($"{pieces.Count} looks, {triangles} triangles, {vertices} vertices, {ShipParts.All.Count} parts");
        Assert.AreEqual(0, inward, "faces turned in");
        Assert.That(triangles, Is.LessThanOrEqualTo(ShipParts.BudgetTriangles * 1.5f), "within half again the budget");
        var kinds = new System.Collections.Generic.HashSet<(KitLook, bool)>();
        foreach (var p in ShipParts.All) kinds.Add((p.look, ShipMesh.Wet(p)));
        Assert.AreEqual(kinds.Count, pieces.Count, "a mesh for every look her parts have, wet and dry");
    }

    [Test]
    public void HerHullsPlanksAreShadedSmoothAcrossTheirPiecesNotAsBricks()
    {
        var pieces = ShipMesh.Build(ShipParts.All);
        var seen = new System.Collections.Generic.Dictionary<(int, int, int), System.Collections.Generic.List<Vector3>>();
        foreach (var (key, piece) in pieces)
        {
            if (key.look != KitLook.Tarred) continue;
            for (int i = 0; i < piece.vertices.Count; i++)
            {
                var v = piece.vertices[i];
                var at = (Mathf.RoundToInt(v.x * PartsMesh.SmoothGrid), Mathf.RoundToInt(v.y * PartsMesh.SmoothGrid), Mathf.RoundToInt(v.z * PartsMesh.SmoothGrid));
                if (!seen.TryGetValue(at, out var normals)) seen[at] = normals = new System.Collections.Generic.List<Vector3>();
                normals.Add(piece.normals[i]);
            }
        }
        int corners = 0, creased = 0;
        float least = Mathf.Cos(PartsMesh.SmoothWithin * Mathf.PI / 180f);
        foreach (var normals in seen.Values)
            for (int a = 0; a < normals.Count; a++)
                for (int b = a + 1; b < normals.Count; b++)
                {
                    float dot = Vector3.Dot(normals[a], normals[b]);
                    if (dot < least) continue;
                    corners++;
                    if (dot < 0.9999f) creased++;
                }
        TestContext.Out?.WriteLine($"{corners} meetings of her planks' faces, {creased} creased");
        Assert.That(corners, Is.GreaterThan(1000));
        Assert.That(creased, Is.LessThan(corners / 200), "faces meeting at a corner within the smoothing angle share one normal, but where a fold meets a curve");
    }

    [Test]
    public void ABoxIsItsSixFacesAndARoundSparItsSidesAndEnds()
    {
        var box = new PartsMesh.Piece();
        ShipMesh.Add(box, new BuiltParts.Part(BuiltParts.Kind.Board, KitLook.FreshPlank, BuiltParts.Shape.Box, Vector3.zero, new Vector3(1f, 2f, 3f), Quaternion.identity, "a board"));
        Assert.AreEqual(12, box.Triangles);
        foreach (var v in box.vertices) Assert.That(new[] { Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z) }, Is.EqualTo(new[] { 0.5f, 1f, 1.5f }).Within(1e-5f));
        var spar = new PartsMesh.Piece();
        ShipMesh.Add(spar, new BuiltParts.Part(BuiltParts.Kind.Mast, KitLook.Pole, BuiltParts.Shape.Round, Vector3.zero, new Vector3(0.5f, 0.5f, 10f), Quaternion.identity, "a mast"));
        Assert.AreEqual(PartsMesh.RoundSides * 2 + PartsMesh.RoundSides * 2, spar.Triangles);
    }

    [Test]
    public void TheSeaIsKeptOutOfHerHullAndOnlyHer()
    {
        var d = ShipPlan.Lines;
        var halves = ShipMesh.HullHalves(d, out float most);
        Assert.IsTrue(ShipMesh.Inside(d, halves, most, new Vector3(0f, ShipPlan.Waterline, 0f)), "her waterline amidships");
        Assert.IsTrue(ShipMesh.Inside(d, halves, most, new Vector3(2.5f, ShipPlan.LowerDeck, -6f)), "her lower deck by the side");
        Assert.IsTrue(ShipMesh.Inside(d, halves, most, new Vector3(0f, ShipPlan.Waterline, ShipPlan.Bow - 2f)), "near the bow");
        Assert.IsFalse(ShipMesh.Inside(d, halves, most, new Vector3(HullPlan.HalfWidthAt(d, 0f, ShipPlan.Waterline) + 0.2f, ShipPlan.Waterline, 0f)), "a hand's breadth outside her side");
        Assert.IsFalse(ShipMesh.Inside(d, halves, most, new Vector3(0f, ShipPlan.Waterline, ShipPlan.Bow + 0.5f)), "past her stem");
        Assert.IsFalse(ShipMesh.Inside(d, halves, most, new Vector3(0f, ShipMesh.HullBottom(d) - 0.2f, 0f)), "under her keel");
        int inside = 0;
        for (float z = -d.length * 0.5f; z <= d.length * 0.5f; z += 0.5f)
            for (float x = -d.beam; x <= d.beam; x += 0.25f)
            {
                var p = new Vector3(x, ShipPlan.Waterline, z);
                float skin = ShipParts.SkinHalf(ShipParts.Skin(z), ShipPlan.Waterline);
                float drawn = float.IsNaN(skin) ? HullPlan.HalfWidthAt(d, z, ShipPlan.Waterline) : Mathf.Min(skin, HullPlan.HalfWidthAt(d, z, ShipPlan.Waterline));
                bool within = Mathf.Abs(x) < drawn - ShipMesh.HullSeaMargin - 0.15f;
                bool outside = Mathf.Abs(x) > HullPlan.HalfWidthAt(d, z, ShipPlan.Waterline) + 0.05f;
                if (within) Assert.IsTrue(ShipMesh.Inside(d, halves, most, p), $"inside at ({x}, {z})");
                if (outside) Assert.IsFalse(ShipMesh.Inside(d, halves, most, p), $"outside at ({x}, {z})");
                if (within) inside++;
            }
        TestContext.Out?.WriteLine($"the table {ShipMesh.HullAlong} by {ShipMesh.HullUp}, half-width at most {most:0.00} m; {inside} waterline points inside checked");
    }
}
