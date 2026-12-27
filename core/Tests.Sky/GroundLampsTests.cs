using System.IO;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using UnityEngine;

// The ground and the grass by a lamp are lit as the paving beside them (GroundLamps): the same strength within a fifth (the grass, whose blades stand up to the light, within four tenths) from the lamp's foot to six metres for a street's post and a village's lamp, never burnt white, no leap as the next lamp takes over, a fire near by keeps its place, a lawn is seen no brighter than a dark paving beside the same lamp (the chalk city's low cressets) and by a pale one the light is the usual, and whoever hangs such a lamp has named it for the ground.
public class GroundLampsTests
{
    static readonly (float high, float reach, float bright)[] Lamps = { (3f, 11f, 2.2f), (2.2f, 11f, 2.2f), (2.5f, 7f, 1.6f) };

    static readonly (float high, float reach, float bright)[] CityLampsHung = { (0.92f, 11f, 2.2f), (0.92f, 4.5f, 1.4f), (0.92f, 12f, 2.6f), (0.5f, 16f, 4f), (0.86f, 5f, 1.4f), (3f, 11f, 2.2f) };
    static readonly Color DarkStone = KitPalette.SwatchOf(KitLook.Stone).colour, BoneSand = KitMesh.ColourOf("bone.bonesand");

    static float Paving(float high, float reach, float bright, float along) => GroundLamps.Paved(high, reach, bright, along);

    static float Ground(float high, float reach, float bright, float along, float wrap) => GroundLamps.Grown(high, reach, bright, along, wrap, GroundLamps.Usual);

    [Test]
    public void ALawnIsSeenNoBrighterThanTheDarkPavingBesideTheSameLamp([Values(0, 1, 2, 3, 4, 5)] int which)
    {
        var (high, reach, bright) = CityLampsHung[which];
        float paving = GroundLamps.Seen(DarkStone);
        var fit = GroundLamps.FittedTo(high, reach, bright, paving);
        TestContext.Out?.WriteLine($"{high} m high: bright {fit.bright:0.00}, reaches {fit.reaches:0.00}");
        for (float along = 0f; along <= 6f; along += 0.25f)
            Assert.LessOrEqual(GroundLamps.Lawn * GroundLamps.Grown(high, reach, bright, along, 0.8f, fit), paving * Paving(high, reach, bright, along) * 1.05f + GroundLamps.Unseen, along + " m");
        Assert.Greater(GroundLamps.Lawn * GroundLamps.Grown(high, reach, bright, 1f, 0.8f, fit), paving * Paving(high, reach, bright, 1f) * 0.4f, "and still lit");
    }

    [Test]
    public void ByThePaleStreetsOfTheBoneCityALampLightsTheGroundAsItDid([Values(0, 1, 2, 3, 4, 5)] int which)
    {
        var (high, reach, bright) = CityLampsHung[which];
        Assert.AreEqual(GroundLamps.Usual, GroundLamps.FittedTo(high, reach, bright, GroundLamps.Seen(BoneSand)));
    }

    [Test]
    public void TheGroundIsLitAsThePavingBesideIt([Values(0, 1, 2)] int which, [Values(0.25f, 0.8f)] float wrap)
    {
        float within = wrap > 0.5f ? 0.4f : 0.2f;
        var (high, reach, bright) = Lamps[which];
        for (float along = 0f; along <= 6f; along += 0.5f)
            Assert.AreEqual(Paving(high, reach, bright, along), Ground(high, reach, bright, along, wrap), Mathf.Max(within * Paving(high, reach, bright, along), 0.015f), along + " m");
    }

    [Test]
    public void TheGroundRightUnderALowLampIsNotBurntWhite()
    {
        for (float high = 0.3f; high < 3f; high += 0.1f) Assert.Less(Ground(high, 12f, 4f, 0f, 0.25f), 1.6f);
    }

    [Test]
    public void TheNearestLampsAreFoundInOrder()
    {
        var nearest = new int[3];
        var away = new float[3];
        int found = 0;
        float[] lamps = { 20f, 5f, 70f, 9f, 2f, 30f };
        for (int i = 0; i < lamps.Length; i++) found = GroundLamps.Put(nearest, away, found, i, lamps[i]);
        Assert.AreEqual(3, found);
        CollectionAssert.AreEqual(new[] { 4, 1, 3 }, nearest);
        CollectionAssert.AreEqual(new[] { 2f, 5f, 9f }, away);
    }

    [Test]
    public void ALampGivesNoLightWhereTheNextTakesItsPlaceAndAllOfItNearBy()
    {
        Assert.AreEqual(0f, GroundLamps.Share(20f, 20f));
        Assert.AreEqual(0f, GroundLamps.Share(GroundLamps.Within, float.MaxValue));
        Assert.AreEqual(1f, GroundLamps.Share(10f, 20f));
        for (float away = 0f; away < 20f; away += 0.1f) Assert.Less(Mathf.Abs(GroundLamps.Share(away, 20f) - GroundLamps.Share(away + 0.1f, 20f)), 0.02f);
    }

    [Test]
    public void AFireNearByKeepsItsPlaceAndOneAcrossTheSeaLendsIt()
    {
        var fire = new Vector4(100f, 3f, 0f, 18f);
        Assert.IsFalse(GroundLamps.Free(fire, Vector3.zero));
        Assert.IsTrue(GroundLamps.Free(fire, new Vector3(3000f, 0f, 0f)));
        Assert.IsTrue(GroundLamps.Free(Vector4.zero, Vector3.zero));
    }

    [Test]
    public void TheShadersSumsAreThese()
    {
        string shader = Code("World/Shaders/FireLight.hlsl");
        StringAssert.Contains("edge * edge * edge / (d2 + max(_FireLightSoft[i], 1.0))", shader);
        StringAssert.Contains("float edge = 1.0 - d2 / r2;", shader);
        StringAssert.Contains("FireLightShadowedOn(p, n, 0.25,", Code("Land/Shaders/Land.shader"));
        StringAssert.Contains("FireLightOn(p, float3(0.0, 1.0, 0.0), 0.8,", Code("Look/Shaders/Grass.shader"));
    }

    [Test]
    public void WhoeverHangsALampNamesItForTheGround()
    {
        Assert.AreEqual(2, Code("City/Scene/CityLamps.cs").Split("GroundLampsLit.Hang(light, fit);").Length - 1, "a street's posts and an inn's lamps, fitted to the paving");
        StringAssert.Contains("GroundLampsLit.Hang(light);", Code("City/Game/HomeVillageLamps.cs"));
        StringAssert.Contains("GroundLampsLit.Hang(s.light, lampFit);", Code("City/Game/CityIndoorsShown.cs"));
        StringAssert.Contains("* fit.bright *", Code("World/GroundLampsLit.cs"));
        StringAssert.Contains("* fit.reaches)", Code("World/GroundLampsLit.cs"));
    }

    static string Code(string file, [CallerFilePath] string here = "") => File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts", file));
}
