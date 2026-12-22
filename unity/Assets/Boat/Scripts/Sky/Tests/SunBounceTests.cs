using NUnit.Framework;
using UnityEngine;

// Sunlight thrown back off the ground (experiment #1114, SunBounce): nothing with the sun down or at night, a lobe that lights a face turned down and leaves one turned up nearly dark, as bright as the albedo under the eye and the sun's light, and nothing when a storm takes the sun.
public class SunBounceTests
{
    static readonly Vector3 Noon = new Vector3(0.15f, 0.97f, 0.2f).normalized, Four = new Vector3(0.75f, 0.5f, 0.43f).normalized;
    static readonly Vector3 Sun = new(3f, 2.9f, 2.7f);

    static float[] Lobe(Vector3 toSun, Vector3 light, float albedo) => SunBounce.Lobe(toSun, light, albedo, new float[27]);

    static float Luma(Vector3 c) => 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;

    [Test]
    public void TheLobeIsZeroWithTheSunDown()
    {
        var lobe = Lobe(new Vector3(0.3f, -0.1f, 0.95f).normalized, Sun, SunBounce.OverDrySand);
        foreach (var v in lobe) Assert.That(v, Is.EqualTo(0f));
    }

    [Test]
    public void ItAddsNothingAtNight()
    {
        var lobe = Lobe(new Vector3(-0.1f, -0.98f, 0.17f).normalized, new Vector3(0.03f, 0.035f, 0.05f), SunBounce.OverDrySand);
        foreach (var v in lobe) Assert.That(v, Is.EqualTo(0f));
    }

    [Test]
    public void ItAddsNothingWhenAStormTakesTheSun()
    {
        var lobe = Lobe(Noon, Vector3.zero, SunBounce.OverDrySand);
        foreach (var v in lobe) Assert.That(v, Is.EqualTo(0f));
    }

    [Test]
    public void ItLightsFromBelow()
    {
        foreach (var toSun in new[] { Noon, Four })
        {
            var lobe = Lobe(toSun, Sun, SunBounce.OverDrySand);
            float down = Luma(SunBounce.Shade(lobe, Vector3.down)), up = Luma(SunBounce.Shade(lobe, Vector3.up));
            float mirror = Luma(SunBounce.Shade(lobe, SunBounce.Mirrored(toSun))), toward = Luma(SunBounce.Shade(lobe, toSun));
            TestContext.Out?.WriteLine($"sun {toSun}: down {down:F3}, up {up:F3}, from the mirror {mirror:F3}, from the sun {toward:F3}");
            Assert.That(down, Is.GreaterThan(5f * Mathf.Max(up, 0.01f)));
            Assert.That(mirror, Is.GreaterThanOrEqualTo(down));
            Assert.That(Mathf.Abs(up), Is.LessThan(0.1f * mirror));
            Assert.That(toward, Is.LessThan(mirror));
        }
    }

    [Test]
    public void AFaceTurnedToTheMirrorGetsTheThrownLight()
    {
        var lobe = Lobe(Noon, Sun, SunBounce.OverDrySand);
        var shade = SunBounce.Shade(lobe, SunBounce.Mirrored(Noon));
        var thrown = SunBounce.Thrown(Noon, Sun, SunBounce.OverDrySand);
        TestContext.Out?.WriteLine($"thrown {thrown}, shade facing the mirror {shade}");
        Assert.That(shade.y / thrown.y, Is.EqualTo(1.0625f).Within(0.01f));
    }

    [Test]
    public void ItIsProportionalToTheAlbedo()
    {
        var sea = Lobe(Noon, Sun, SunBounce.OverSea);
        var sand = Lobe(Noon, Sun, SunBounce.OverDrySand);
        for (int k = 0; k < sea.Length; k++) Assert.That(sand[k], Is.EqualTo(sea[k] * SunBounce.OverDrySand / SunBounce.OverSea).Within(1e-5f));
        float s = Luma(SunBounce.Shade(sea, Vector3.down)), d = Luma(SunBounce.Shade(sand, Vector3.down));
        TestContext.Out?.WriteLine($"noon, a face turned down: sea {s:F3}, wet sand {s * SunBounce.OverWetSand / SunBounce.OverSea:F3}, grass {s * SunBounce.OverGrass / SunBounce.OverSea:F3}, dry sand {d:F3}, the sun on the ground {Luma(Sun) * Noon.y:F3}");
    }

    [Test]
    public void TheGroundUnderTheEyePicksTheAlbedo()
    {
        Assert.That(SunBounce.Albedo(-100f), Is.EqualTo(SunBounce.OverSea));
        Assert.That(SunBounce.Albedo(-0.2f), Is.EqualTo(SunBounce.OverSea));
        Assert.That(SunBounce.Albedo(0.2f), Is.EqualTo(SunBounce.OverWetSand));
        Assert.That(SunBounce.Albedo(1.5f), Is.EqualTo(SunBounce.OverDrySand));
        Assert.That(SunBounce.Albedo(8f), Is.EqualTo(SunBounce.OverGrass));
        var was = SunBounce.GroundHeight;
        SunBounce.GroundHeight = null;
        Assert.That(SunBounce.AlbedoAt(Vector2.zero), Is.EqualTo(SunBounce.OverSea));
        SunBounce.GroundHeight = was;
    }
}
