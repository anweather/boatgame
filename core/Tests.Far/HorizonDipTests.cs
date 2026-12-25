// The horizon's dip worked out in one place (F03, IWorldShape.HorizonDip, Air.hlsl's HorizonDip): from 0.5 m to 500 m up, on worlds of 600, 2,000 and 6,371 km and a flat one, the line from the eye to the horizon falls by the dip, as the shape's own drop and horizon say; an eye lower than the floor is taken at the floor, and the shaders' floor is the same number.
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class HorizonDipTests
{
    static readonly float[] Heights = { 0.5f, 1f, 1.7f, 2f, 15f, 60f, 250f, 500f };

    [TestCase(600f)]
    [TestCase(2000f)]
    [TestCase(6371f)]
    public void TheDipIsTheSlopeToTheHorizon(float km)
    {
        var shape = WorldShapes.Of(km);
        foreach (float h in Heights)
        {
            float away = shape.Horizon(h);
            float slope = (h + shape.Drop(away, 0f)) / away;
            TestContext.Out?.WriteLine($"{km} km, {h} m up: the horizon {away:0} m off, the dip {shape.HorizonDip(h) * Mathf.Rad2Deg:0.000} degrees");
            Assert.That(shape.HorizonDip(h), Is.EqualTo(slope).Within(slope * 1e-4f), $"{km} km, {h} m");
        }
    }

    [Test]
    public void AFlatWorldHasNoDip()
    {
        var flat = WorldShapes.Of(0f);
        foreach (float h in Heights)
        {
            Assert.That(flat.HorizonDip(h), Is.EqualTo(0f));
            Assert.That(flat.Drop(10000f, h), Is.EqualTo(0f));
        }
    }

    [Test, Category("Smoke")]
    public void AnEyeUnderTheFloorIsTakenAtTheFloor()
    {
        var shape = WorldShapes.Of(2000f);
        Assert.That(shape.HorizonDip(0.1f), Is.EqualTo(shape.HorizonDip(WorldShapes.LowestEye)));
        Assert.That(shape.HorizonDip(-3f), Is.EqualTo(shape.HorizonDip(WorldShapes.LowestEye)));
        Assert.That(shape.HorizonDip(2f), Is.GreaterThan(shape.HorizonDip(WorldShapes.LowestEye)));
    }

    [Test]
    public void TheShadersFloorIsTheSame()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "Scripts", "Air", "Shaders", "Air.hlsl"))) d = d.Parent;
        Assert.That(d, Is.Not.Null);
        var air = File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "Scripts", "Air", "Shaders", "Air.hlsl"));
        var m = Regex.Match(air, @"static const float LowestEye = ([\d.]+);");
        Assert.That(m.Success, "Air.hlsl names its LowestEye");
        Assert.That(float.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture), Is.EqualTo(WorldShapes.LowestEye));
        Assert.That(Regex.Matches(air, @"float HorizonDip\(").Count, Is.EqualTo(1));
    }
}
