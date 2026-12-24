using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Falling water in strands (#1707): a drop over a sheer wall takes the time real water takes; a ledge strikes it and throws it out; a small stream has fewer strands than a river; the same fall is the same twice; what a strand is told goes down only and later as it goes; and close under it one is wet, far off one is dry.
public class FallingWaterTests
{
    static FallPlace Place(float flow = 1.9f) => new() { lip = new Vector3(0f, 70f, -10f), way = new Vector2(0f, 1f), wide = 3.4f, flow = flow, level = 8f, pool = new Vector2(0f, 9f), lands = new Vector2(0f, 9f), poolReach = 14f, toPool = p => (p - new Vector2(0f, 9f)).magnitude - 8f };

    static float Wall(float x, float z, float from) => z < 0f ? 70f - 0.1f * (z + 10f) : 5.5f;

    static float Ledged(float x, float z, float from) => z >= 0f && z < 10f && from > 38f ? 38f : Wall(x, z, from);

    [Test]
    public void ADropFallsSixtyMetresInTheSecondsRealWaterTakes()
    {
        var water = FallingWater.Of(Place(), Wall);
        var last = water.strands.Select(s => s[^1]).ToList();
        TestContext.Out.WriteLine($"{water.strands.Count} strands, {last.Min(s => s.free):0.00} to {last.Max(s => s.free):0.00} s in the air, landing {water.lands}");
        Assert.That(last.Average(s => s.free), Is.InRange(3.3f, 3.8f), "61 m of free fall takes 3.5 s");
        Assert.That(water.lands.y, Is.EqualTo(8f));
        Assert.That(water.lands.z, Is.InRange(6f, 16f), "thrown clear of the wall, so one can stand behind it");
        Assert.That(water.struck, Is.Empty);
    }

    [Test]
    public void ALedgeStrikesItAndThrowsItOut()
    {
        var water = FallingWater.Of(Place(), Ledged);
        Assert.That(water.struck.Count, Is.GreaterThan(water.strands.Count / 3));
        Assert.That(water.struck.Count(s => Mathf.Abs(s.at.y - 38f) < 0.5f), Is.GreaterThan(0));
        Assert.That(water.strands.All(s => s[^1].at.y <= 8.1f), "and it goes on down");
    }

    [Test]
    public void EachStrandGoesDownAndEachPlaceIsReachedLater()
    {
        foreach (var strand in FallingWater.Of(Place(), Ledged).strands)
            for (int k = 1; k < strand.Count; k++) Assert.That(strand[k].since, Is.GreaterThan(strand[k - 1].since));
        var piece = FallingWater.Of(Place(), Wall).falling;
        Assert.That(piece.tris.Max(), Is.LessThan(piece.corners.Count));
        Assert.That(piece.corners.All(c => c.along.z > 0f && c.own.y >= 0f && c.own.y <= 1f));
    }

    [Test]
    public void ARillHasFewStrandsAndLittleMistAndARiverMany()
    {
        var rill = FallingWater.Of(Place(0.05f), Wall);
        var river = FallingWater.Of(Place(6f), Wall);
        Assert.That(rill.strands.Count * 2, Is.LessThan(river.strands.Count));
        Assert.That(rill.mist.corners.Count, Is.LessThan(river.mist.corners.Count));
        Assert.That(river.falling.tris.Count / 3 + river.mist.tris.Count / 3 + river.pool.tris.Count / 3, Is.LessThan(6000), "light, however big");
    }

    [Test]
    public void TheSameFallIsTheSameTwice()
    {
        var a = FallingWater.Of(Place(), Ledged);
        var b = FallingWater.Of(Place(), Ledged);
        Assert.That(a.falling.corners, Is.EqualTo(b.falling.corners));
        Assert.That(a.mist.corners, Is.EqualTo(b.mist.corners));
    }

    [Test]
    public void OneIsSoakedUnderItDampBesideItAndDryFarOff()
    {
        var water = FallingWater.Of(Place(), Wall);
        var under = water.strands[0][^2].at;
        Assert.That(water.WetAt(new Vector3(under.x, 9.7f, under.z), Vector2.zero), Is.GreaterThan(0.9f));
        Assert.That(water.WetAt(water.lands + new Vector3(8f, 1.5f, 0f), Vector2.zero), Is.InRange(0.05f, 0.5f));
        Assert.That(water.WetAt(water.lands + new Vector3(60f, 1.5f, 0f), Vector2.zero), Is.Zero);
        Assert.That(water.WetAt(water.lands + new Vector3(20f, 1.5f, 0f), new Vector2(9f, 0f)), Is.GreaterThan(water.WetAt(water.lands + new Vector3(-20f, 1.5f, 0f), new Vector2(9f, 0f))), "the wind carries the mist");
    }

    [Test]
    public void AWallBeforeTheSunShadesItsFootAndALowerSunShadesMore()
    {
        var water = FallingWater.Of(Place(), (x, z, from) => z > 100f && z < 130f ? 60f : Wall(x, z, from));
        float Shaded(float high, float z = 1f) => FallingWater.ShadedTo(water.shade, new Vector3(0f, high, z).normalized);
        Assert.That(Shaded(0.4f), Is.InRange(15f, 30f), "60 m high and 90 m off");
        Assert.That(Shaded(0.15f), Is.GreaterThan(Shaded(0.4f)));
        Assert.That(Shaded(1.5f), Is.LessThan(10f));
        Assert.That(Shaded(-0.1f), Is.GreaterThan(500f), "no sun");
    }

    static readonly string Shaders = System.IO.Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../../unity/Assets/Boat/Scripts/Land/Shaders");

    [Test]
    public void TheRockIsWetWhereTheWaterFalls()
    {
        string said = System.IO.File.ReadAllText(System.IO.Path.Combine(Shaders, "RockBesideFall.hlsl"));
        float[] Of(string name) => System.Text.RegularExpressions.Regex.Match(said, name + @" = (?:float\d?\()?([-0-9., ]+)").Groups[1].Value.Split(',').Select(v => float.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToArray();
        Assert.That(Of("FallEdge"), Is.EqualTo(new[] { DoorFall.Edge.x, DoorFall.Edge.y, DoorFall.Edge.z }));
        Assert.That(Of("FallOut")[0], Is.EqualTo(DoorFall.Out.x).Within(1e-3f));
        Assert.That(Of("FallOut")[1], Is.EqualTo(DoorFall.Out.y).Within(1e-3f));
    }
}
