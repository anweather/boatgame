// The far walls of a rock that weathers round (679, FarRockEvened): a fluted round stack is lit as a round one, two walls back to back keep each its own light, and what is no wall is left as it was.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class FarRockEvenedTests
{
    const int Sides = 24;
    const float Wide = 15f;

    static ForestFar.Shape Stack(out int[] tris)
    {
        var verts = new List<Vector3>();
        var colors = new List<Color>();
        for (int k = 0; k < Sides; k++)
        {
            float turn = k * 2f * Mathf.PI / Sides, out_ = Wide + (k % 2 == 0 ? 2f : -2f);
            for (int high = 0; high < 2; high++)
            {
                verts.Add(new Vector3(Mathf.Cos(turn) * out_, 30f * high, Mathf.Sin(turn) * out_));
                colors.Add(new Color(k % 2 * 0.4f + 0.2f, 0.3f, 0.3f, 0.7f));
            }
        }
        var all = new List<int>();
        for (int k = 0; k < Sides; k++)
        {
            int a = 2 * k, b = 2 * ((k + 1) % Sides);
            all.AddRange(new[] { a, a + 1, b, b, a + 1, b + 1 });
        }
        tris = all.ToArray();
        return new ForestFar.Shape { verts = verts.ToArray(), normals = new Vector3[verts.Count], colors = colors.ToArray() };
    }

    [Test]
    public void AFlutedStackIsLitAsARoundOne()
    {
        var on = Stack(out var tris);
        FarRockEvened.Lay(on, tris, _ => true, 0, 13f);
        for (int k = 0; k < on.verts.Length; k++)
        {
            var out_ = new Vector3(on.verts[k].x, 0f, on.verts[k].z).normalized;
            Assert.That(Vector3.Dot(on.normals[k], out_), Is.GreaterThan(0.98f), $"corner {k} faces outward");
            Assert.That(on.colors[k].r, Is.EqualTo(0.4f).Within(0.03f));
            Assert.That(on.colors[k].a, Is.EqualTo(0.7f));
        }
    }

    [Test]
    public void AThinWallsTwoFacesKeepTheirOwnLight()
    {
        var verts = new[] { new Vector3(-9f, 0f, 1f), new Vector3(9f, 0f, 1f), new Vector3(0f, 20f, 1f), new Vector3(-9f, 0f, -1f), new Vector3(0f, 20f, -1f), new Vector3(9f, 0f, -1f) };
        var on = new ForestFar.Shape { verts = verts, normals = new Vector3[6], colors = new Color[6] };
        FarRockEvened.Lay(on, new[] { 0, 1, 2, 3, 4, 5 }, _ => true, 0, 13f);
        for (int k = 0; k < 6; k++) Assert.That(on.normals[k].z * (k < 3 ? 1f : -1f), Is.GreaterThan(0.99f));
    }

    [Test]
    public void WhatIsNoWallIsLeft()
    {
        var on = Stack(out var tris);
        FarRockEvened.Lay(on, tris, _ => false, 0, 13f);
        Assert.That(on.normals, Is.All.EqualTo(Vector3.zero));
    }
}
