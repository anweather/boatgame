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
        foreach (var (look, piece) in pieces)
        {
            triangles += piece.Triangles;
            vertices += piece.vertices.Count;
            for (int t = 0; t < piece.triangles.Count; t += 3)
            {
                int a = piece.triangles[t], b = piece.triangles[t + 1], c = piece.triangles[t + 2];
                var n = Vector3.Cross(piece.vertices[b] - piece.vertices[a], piece.vertices[c] - piece.vertices[a]);
                if (n.sqrMagnitude > 1e-14f && Vector3.Dot(n, piece.normals[a] + piece.normals[b] + piece.normals[c]) < 0f) inward++;
            }
            TestContext.Out?.WriteLine($"{look}: {piece.Triangles} triangles, {piece.vertices.Count} vertices");
        }
        TestContext.Out?.WriteLine($"{pieces.Count} looks, {triangles} triangles, {vertices} vertices, {ShipParts.All.Count} parts");
        Assert.AreEqual(0, inward, "faces turned in");
        Assert.That(triangles, Is.LessThanOrEqualTo(ShipParts.BudgetTriangles * 1.5f), "within half again the budget");
        var kinds = new System.Collections.Generic.HashSet<KitLook>();
        foreach (var p in ShipParts.All) kinds.Add(p.look);
        Assert.AreEqual(kinds.Count, pieces.Count, "a mesh for every look her parts have");
    }

    [Test]
    public void ABoxIsItsSixFacesAndARoundSparItsSidesAndEnds()
    {
        var box = new ShipMesh.Piece();
        ShipMesh.Add(box, new ShipParts.Part(ShipParts.Kind.Board, KitLook.FreshPlank, ShipParts.Shape.Box, Vector3.zero, new Vector3(1f, 2f, 3f), Quaternion.identity, "a board"));
        Assert.AreEqual(12, box.Triangles);
        foreach (var v in box.vertices) Assert.That(new[] { Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z) }, Is.EqualTo(new[] { 0.5f, 1f, 1.5f }).Within(1e-5f));
        var spar = new ShipMesh.Piece();
        ShipMesh.Add(spar, new ShipParts.Part(ShipParts.Kind.Mast, KitLook.Pole, ShipParts.Shape.Round, Vector3.zero, new Vector3(0.5f, 0.5f, 10f), Quaternion.identity, "a mast"));
        Assert.AreEqual(ShipMesh.RoundSides * 2 + ShipMesh.RoundSides * 2, spar.Triangles);
    }
}
