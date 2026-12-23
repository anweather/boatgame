using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Where rain stands and runs on a ground (WetGround, #1110), and which stuff each look of the kit is in the rain (KitWetLooks).
public class WetGroundTests
{
    const float Cell = 0.2f;
    const int Size = 200;

    static WetGround Sloping(float slope) => WetGround.Of((x, z) => slope * z, Vector2.zero, Cell, Size);

    static float Share(float[] of, float over) => of.Count(v => v > over) / (float)of.Length;

    [Test]
    public void AFlatWayHoldsPuddlesASlopeFewerAndASteepOneNextToNone()
    {
        float flat = Share(Sloping(0f).deep, 0.005f), slope = Share(Sloping(0.09f).deep, 0.005f), steep = Share(Sloping(0.3f).deep, 0.005f);
        Assert.That(flat, Is.InRange(0.1f, 0.4f));
        Assert.That(slope, Is.InRange(0.03f, flat));
        Assert.That(steep, Is.LessThan(0.005f));
    }

    [Test]
    public void ABowlFillsToItsLipAndNoHigher()
    {
        var g = WetGround.Of((x, z) => Mathf.Min(1f, 0.02f * (x * x + z * z)), Vector2.zero, Cell, Size);
        Assert.That(g.DeepAt(0f, 0f), Is.InRange(0.9f, 1.15f));
        Assert.That(g.DeepAt(15f, 15f), Is.LessThan(0.15f));
    }

    [Test]
    public void WaterRunsOnlyWhereItSlopesAndGathersDownhill()
    {
        var g = Sloping(0.15f);
        float Mean(float from, float to) => Enumerable.Range(0, Size).SelectMany(i => Enumerable.Range((int)(from * Size), (int)((to - from) * Size)).Select(j => g.run[j * Size + i])).Average();
        Assert.That(Mean(0.05f, 0.3f), Is.GreaterThan(Mean(0.7f, 0.95f)));
        Assert.That(g.run.Max(), Is.GreaterThan(0.3f));
        Assert.That(g.run.Min(), Is.GreaterThanOrEqualTo(0f));
    }

    [Test]
    public void TheSameGroundGivesTheSameWaterWhereverItIsAskedFrom()
    {
        float Height(float x, float z) => 0.04f * z + 0.3f * KitNoise.Noise(x / 9f, z / 9f, 77);
        var a = WetGround.Of(Height, Vector2.zero, Cell, Size);
        var b = WetGround.Of(Height, Vector2.zero, Cell, Size);
        CollectionAssert.AreEqual(a.Picture(), b.Picture());
        Assert.That(WetGround.Dips(3.3f, 8.1f, 0.05f), Is.EqualTo(WetGround.Dips(3.3f, 8.1f, 0.05f)));
    }

    [Test]
    public void TheTownsAreDryUnlessAskedFor() => Assert.IsFalse(RainyTowns.On);

    [Test]
    public void EveryLookOfTheKitIsAStuff()
    {
        foreach (string look in CityLooks.Shared.Concat(CityLooks.All.Select(l => l.id)))
        {
            Assert.IsNotNull(KitWetLooks.Of(look), look);
            Assert.AreSame(KitWetLooks.Of(look), KitWetLooks.Of(look + KitMesh.Worn), look);
        }
        foreach (KitLook paint in System.Enum.GetValues(typeof(KitLook))) Assert.IsNotNull(KitWetLooks.Of(paint), paint.ToString());
        string[] lit = { CityLooks.Window, CityLooks.Glow, CityLooks.SmokeHole, CityLooks.Missing };
        foreach (string look in KitWetLooks.Named.Except(lit)) Assert.IsTrue(CityLooks.Known(look), look);
        Assert.AreSame(WetStuff.CapSkin, KitWetLooks.Of(CityLooks.CapSkin));
        Assert.AreSame(WetStuff.Thatch, KitWetLooks.Of(CityLooks.HomeThatch));
        Assert.AreSame(WetStuff.Dry, KitWetLooks.Of(CityLooks.Glow));
    }
}
