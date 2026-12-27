using System.IO;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using UnityEngine;

// The ground and the grass by a lamp are lit as the paving beside them (GroundLamps): the same strength within a fifth (the grass, whose blades stand up to the light, within four tenths) from the lamp's foot to six metres for a street's post and a village's lamp, never burnt white, no leap as the next lamp takes over, a fire near by keeps its place, and whoever hangs such a lamp has named it for the ground.
public class GroundLampsTests
{
    static readonly (float high, float reach, float bright)[] Lamps = { (3f, 11f, 2.2f), (2.2f, 11f, 2.2f), (2.5f, 7f, 1.6f) };

    static float Held(float light) => light * LampHeld.Share(light);

    static float Paving(float high, float reach, float bright, float along)
    {
        float d2 = high * high + along * along, r = d2 / (reach * reach), edge = Mathf.Clamp01(1f - r * r);
        return Held(bright * edge * edge / d2) * high / Mathf.Sqrt(d2);
    }

    static float Ground(float high, float reach, float bright, float along, float wrap)
    {
        float d2 = high * high + along * along, r = reach * GroundLamps.Reaches, edge = Mathf.Clamp01(1f - d2 / (r * r));
        return Held(bright * GroundLamps.Bright * edge * edge * edge / (d2 + 1f)) * (high / Mathf.Sqrt(d2) + wrap) / (1f + wrap);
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
        Assert.AreEqual(2, Code("City/Scene/CityLamps.cs").Split("GroundLampsLit.Hang(light);").Length - 1, "a street's posts and an inn's lamps");
        StringAssert.Contains("GroundLampsLit.Hang(light);", Code("City/Game/HomeVillageLamps.cs"));
        StringAssert.Contains("GroundLampsLit.Hang(s.light);", Code("City/Game/CityIndoorsShown.cs"));
    }

    static string Code(string file, [CallerFilePath] string here = "") => File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts", file));
}
