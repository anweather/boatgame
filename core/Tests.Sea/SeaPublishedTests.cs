// What the sea hands its shader as plain sums (R47, SeaPublished, SeaDrift and SeaRings.Grid, out of Sea): waves past those drawn are flat, a bend's numbers spread four to a vector, the roughness lies between its nine steps by how far into a storm a place is, the detail's layers drift with the wind and stay on their tile, the streaks run on, and the mesh's grid is its rows squared.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class SeaPublishedTests
{
    [Test]
    public void WavesPastThoseDrawnAreFlat()
    {
        var waves = new SeaWaves();
        waves.Bank(3);
        var energy = new float[SeaWaves.BankSize];
        waves.WindSea(SeaWeather.Default, energy);
        waves.Set(energy, SeaWeather.Default);
        waves.Advance(12.0, 0.0, 0.0);
        var a = new Vector4[SeaWaves.MaxDrawn];
        var b = new Vector4[SeaWaves.MaxDrawn];
        var seam = new Vector4[SeaWaves.MaxDrawn];
        SeaPublished.Waves(waves, a, b, seam);
        Assert.That(waves.drawn, Is.GreaterThan(0));
        Assert.That(a[0].w, Is.EqualTo(waves.waves[0].a));
        Assert.That(new Vector2(seam[0].x, seam[0].y).magnitude, Is.EqualTo(1f).Within(1e-5f));
        Assert.That(SeaPublished.Undrawn(waves, 0.01f, 5f, 7f), Is.EqualTo(0f), "a fine enough mesh draws every wave");
        waves.LayFlat();
        SeaPublished.Waves(waves, a, b, seam);
        Assert.That(a[0], Is.EqualTo(new Vector4(1f, 0f, 1f, 0f)));
        Assert.That(b[0], Is.EqualTo(Vector4.zero));
        Assert.That(seam[0], Is.EqualTo(new Vector4(1f, 0f, 0f, 0f)));
    }

    [Test]
    public void ABendSpreadsFourToAVectorAndRoughnessLiesBetweenItsSteps()
    {
        var shown = new Vector4[2];
        SeaPublished.Spread(new[] { 1f, 2f, 3f, 4f, 5f, 6f, 7f, 8f }, shown);
        Assert.That(shown[1], Is.EqualTo(new Vector4(5f, 6f, 7f, 8f)));
        var by = new float[9];
        SeaPublished.RoughBy(3f, by);
        Assert.That(by[4], Is.EqualTo(SeaWaves.Higher(3f, 0f)));
        Assert.That(SeaPublished.Rough(by, 0.5f, 0.5f), Is.EqualTo(by[4]));
        Assert.That(SeaPublished.Rough(by, 0.625f, 0.5f), Is.EqualTo((by[4] + by[5]) * 0.5f).Within(1e-5f));
        Assert.That(SeaPublished.Rough(by, 9f, 0f), Is.EqualTo(by[8]).Within(1e-3f));
    }

    [Test]
    public void TheDetailDriftsWithTheWindOnItsTileAndTheStreaksRunOn()
    {
        var drift = new SeaDrift();
        var toward = SeaDrift.Toward(new Vector2(3f, 4f));
        Assert.That(toward, Is.EqualTo(new Vector2(0.6f, 0.8f)));
        Assert.That(SeaDrift.Toward(Vector2.zero), Is.EqualTo(Vector2.right));
        float run = SeaDrift.Run(10f);
        Assert.That(drift.Drift(toward, run, 1.0), Is.EqualTo(0f), "the first frame has no step");
        Assert.That(drift.Drift(toward, run, 1.1), Is.EqualTo(0.1f).Within(1e-6f));
        Assert.That(drift.Drift(toward, run, 3.0), Is.EqualTo(0.25f), "a long frame is a quarter second at most");
        foreach (var d in drift.drifted)
        {
            Assert.That(d.x, Is.InRange(0f, 1f));
            Assert.That(d.y, Is.InRange(0f, 1f));
        }
        Assert.That(drift.A, Is.Not.EqualTo(Vector4.zero));
        drift.Streaks(Vector2.right, run, 0.25f, out var a, out var b);
        Assert.That(a.z + b.z, Is.EqualTo(1f).Within(1e-6f));
        Assert.That(a.w, Is.EqualTo(run).Within(1e-6f));
        Assert.That(SeaDrift.Murk(1f, 3.5f), Is.EqualTo(2.2f).Within(1e-6f));
    }

    [Test]
    public void TheMeshGridIsItsRowsSquared()
    {
        var (positions, triangles, normals) = SeaRings.Grid(new List<float> { -1f, 0f, 2f });
        Assert.That(positions.Length, Is.EqualTo(9));
        Assert.That(positions[5], Is.EqualTo(new Vector3(2f, 0f, 0f)));
        Assert.That(triangles.Length, Is.EqualTo(24));
        Assert.That(triangles[0..6], Is.EqualTo(new[] { 0, 3, 1, 1, 3, 4 }));
        Assert.That(normals[8], Is.EqualTo(Vector3.up));
    }
}
