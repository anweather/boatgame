using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The palms and the flax drawn the right way out (B85): a trunk's faces and normals point out from its spine, and every leaflet and blade has a face on each side, lit from its own side.
public class PlantShapeTests
{
    [Test]
    public void PalmTrunksFaceOutward()
    {
        foreach (bool full in new[] { true, false })
            for (int seed = 0; seed < 12; seed++)
            {
                var mesh = PalmShape.Build(seed, 6f + seed % 4, full);
                var v = mesh.vertices;
                var n = mesh.normals;
                int ring = 1;
                while ((v[ring] - v[0]).sqrMagnitude > 1e-8f) ring++;
                ring++;
                var t = mesh.GetTriangles(0);
                Assert.Greater(t.Length, 0);
                for (int i = 0; i < t.Length; i += 3)
                {
                    Vector3 a = v[t[i]], b = v[t[i + 1]], c = v[t[i + 2]];
                    var face = Vector3.Cross(b - a, c - a);
                    var away = (a + b + c) / 3f - (Centre(v, t[i], ring) + Centre(v, t[i + 1], ring) + Centre(v, t[i + 2], ring)) / 3f;
                    Assert.Greater(Vector3.Dot(face, away), 0f, $"seed {seed} full {full}: trunk face {i / 3} faces its spine");
                    for (int k = 0; k < 3; k++)
                        Assert.Greater(Vector3.Dot(n[t[i + k]], v[t[i + k]] - Centre(v, t[i + k], ring)), 0f, $"seed {seed} full {full}: a trunk normal points in");
                }
                Object.DestroyImmediate(mesh);
            }
    }

    [Test]
    public void PalmFrondsHaveAFaceEachSide()
    {
        foreach (bool full in new[] { true, false })
        {
            var mesh = PalmShape.Build(3, 7f, full);
            EachTriangleHasItsBack(mesh, 1, $"palm fronds, full {full}");
            Object.DestroyImmediate(mesh);
        }
    }

    [Test]
    public void PalmFrondsDarkerBeneath()
    {
        foreach (bool full in new[] { true, false })
            for (int seed = 0; seed < 6; seed++)
            {
                var mesh = PalmShape.Build(seed, 6f + seed % 4, full);
                var v = mesh.vertices;
                var uv = mesh.uv;
                var t = mesh.GetTriangles(1);
                float up = 0f, down = 0f;
                for (int i = 0; i < t.Length; i += 6)
                {
                    float u = uv[t[i]].x, back = uv[t[i + 3]].x;
                    Assert.IsTrue(FrondPlan.IsTop(u) != FrondPlan.IsTop(back) && Mathf.Abs(FrondPlan.AgeOf(u) - FrondPlan.AgeOf(back)) < 1e-4f, $"seed {seed} full {full}: leaflet {i / 6} has a top and an underside");
                    var face = Vector3.Cross(v[t[i + 1]] - v[t[i]], v[t[i + 2]] - v[t[i]]).normalized;
                    if (FrondPlan.IsTop(u)) up += face.y; else up -= face.y;
                    down += 1f;
                }
                Assert.Greater(up / down, 0.3f, $"seed {seed} full {full}: the tops face up");
                Object.DestroyImmediate(mesh);
            }
    }

    [Test]
    public void PalmCrownStandsOverItsTop()
    {
        for (int shape = 0; shape < PalmPlan.Shapes; shape++)
        {
            var mesh = PalmShape.Build(PalmPlan.Seed(1, shape), PalmPlan.Height(shape), true);
            var v = mesh.vertices;
            int ring = 8, top = 9 * ring;
            var centre = Vector3.zero;
            for (int k = 0; k < ring - 1; k++) centre += v[top + k];
            centre /= ring - 1;
            var foot = new Vector2(3f, -2f);
            var placed = Quaternion.Euler(0f, 130f, 0f) * (centre * 1.1f);
            var palm = PalmPlan.Stands(1, shape, foot, 130f, 1.1f);
            Assert.AreEqual(0f, (palm.crown - (foot + new Vector2(placed.x, placed.z))).magnitude, 0.01f, $"shape {shape}: the crown's shade under the trunk's top");
            Object.DestroyImmediate(mesh);
        }
    }

    [Test]
    public void FlaxBladesHaveAFaceEachSide() => EachTriangleHasItsBack(Flax.Shape(), 0, "flax");

    static Vector3 Centre(Vector3[] v, int index, int ring)
    {
        int first = index / ring * ring;
        var centre = Vector3.zero;
        for (int k = 0; k < ring - 1; k++) centre += v[first + k];
        return centre / (ring - 1);
    }

    static void EachTriangleHasItsBack(Mesh mesh, int submesh, string what)
    {
        var v = mesh.vertices;
        var n = mesh.normals;
        var t = mesh.GetTriangles(submesh);
        var faces = new HashSet<(Vector3, Vector3, Vector3)>();
        for (int i = 0; i < t.Length; i += 3) faces.Add((v[t[i]], v[t[i + 1]], v[t[i + 2]]));
        Assert.Greater(t.Length, 0, what);
        for (int i = 0; i < t.Length; i += 3)
        {
            Vector3 a = v[t[i]], b = v[t[i + 1]], c = v[t[i + 2]];
            Assert.IsTrue(faces.Contains((a, c, b)) || faces.Contains((c, b, a)) || faces.Contains((b, a, c)), $"{what}: triangle {i / 3} has no back face");
            var face = Vector3.Cross(b - a, c - a);
            for (int k = 0; k < 3; k++) Assert.Greater(Vector3.Dot(n[t[i + k]], face), 0f, $"{what}: triangle {i / 3} lit from its other side");
        }
    }
}
