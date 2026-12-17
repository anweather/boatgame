// What a crew reads of a boat labouring in a sea (B338, RollWatch): her roll's rms and largest over the last minute and the minute before, a growing roll, the share of the minute water came aboard, and the water in her.
using NUnit.Framework;
using UnityEngine;

public class RollWatchTests
{
    const float Step = 0.02f;

    static PlainBody Heeled(float degrees) => new PlainBody { rotation = Quaternion.Euler(0f, 0f, degrees) };

    static (Bilge bilge, BoatDesign design, HullWater hull) CanoeBilge()
    {
        var d = BoatDesign.Canoe;
        var (verts, tris) = HullPlan.Shell(d);
        float min = float.MaxValue, max = float.MinValue;
        foreach (var v in verts)
        {
            min = Mathf.Min(min, v.z);
            max = Mathf.Max(max, v.z);
        }
        var w = new HullWater { waterlineLength = d.length * (d.endSharpness > 0f ? 0.9f : 1f), dragMass = d.mass };
        w.Load(verts.ToArray(), tris.ToArray(), max - min);
        return (new Bilge(d, w), d, w);
    }

    static void Watch(RollWatch watch, Bilge bilge, PlainBody body, float seconds)
    {
        for (int i = 0; i < Mathf.RoundToInt(seconds / Step); i++) watch.Step(body, bilge, Step);
    }

    [Test]
    public void ASteadyHeelReadsAsHerRollOverTheLastMinute()
    {
        var (bilge, _, _) = CanoeBilge();
        var watch = new RollWatch();
        Watch(watch, bilge, Heeled(12f), RollWatch.Minute);
        Assert.AreEqual(12f, watch.RollRms, 0.2f);
        Assert.AreEqual(12f, watch.RollMost, 0.2f);
    }

    [Test]
    public void TheLargestRollIsKeptThoughOnlyAMomentOfTheMinute()
    {
        var (bilge, _, _) = CanoeBilge();
        var watch = new RollWatch();
        Watch(watch, bilge, Heeled(5f), 20f);
        Watch(watch, bilge, Heeled(-30f), 0.2f);
        Watch(watch, bilge, Heeled(5f), 30f);
        Assert.AreEqual(30f, watch.RollMost, 0.5f, "a knock-down to the other side counts by its size");
        Assert.Less(watch.RollRms, 10f);
    }

    [Test]
    public void ARollOlderThanAMinuteLeavesTheLastMinute()
    {
        var (bilge, _, _) = CanoeBilge();
        var watch = new RollWatch();
        Watch(watch, bilge, Heeled(25f), RollWatch.Minute);
        Watch(watch, bilge, Heeled(4f), RollWatch.Minute + 5f);
        Assert.AreEqual(4f, watch.RollMost, 0.2f);
        Assert.AreEqual(4f, watch.RollRms, 0.2f);
    }

    [Test]
    public void TheMinuteBeforeIsReadApartFromTheLast()
    {
        var (bilge, _, _) = CanoeBilge();
        var watch = new RollWatch();
        Watch(watch, bilge, Heeled(6f), RollWatch.Minute);
        Assert.AreEqual(0f, watch.RollRmsBefore, "no minute before the first");
        Watch(watch, bilge, Heeled(18f), RollWatch.Minute);
        Assert.AreEqual(6f, watch.RollRmsBefore, 0.3f);
        Assert.AreEqual(6f, watch.RollMostBefore, 0.3f);
        Assert.AreEqual(18f, watch.RollRms, 0.3f);
        Assert.AreEqual(3f, watch.Growing, 0.2f, "a roll three times the minute before's has grown threefold");
    }

    [Test]
    public void ARollFromACalmIsNotCalledGrowing()
    {
        var (bilge, _, _) = CanoeBilge();
        var watch = new RollWatch();
        Watch(watch, bilge, Heeled(0f), RollWatch.Minute);
        Watch(watch, bilge, Heeled(20f), RollWatch.Minute);
        Assert.AreEqual(1f, watch.Growing);
    }

    [Test]
    public void ShippingIsTheShareOfTheMinuteWaterCameAboard()
    {
        var (bilge, d, hull) = CanoeBilge();
        var watch = new RollWatch();
        var body = Heeled(0f);
        Watch(watch, bilge, body, RollWatch.Minute);
        Assert.AreEqual(0f, watch.Shipping);
        d.leak = 40f;
        for (int i = 0; i < Mathf.RoundToInt(30f / Step); i++)
        {
            bilge.Step(body, hull, Step);
            watch.Step(body, bilge, Step);
        }
        Assert.Greater(bilge.Inflow, RollWatch.ComingAboard);
        Assert.AreEqual(0.5f, watch.Shipping, 0.05f);
    }

    [Test]
    public void TheWaterInHerIsTheBilgesWater()
    {
        var (bilge, d, hull) = CanoeBilge();
        var watch = new RollWatch();
        var body = Heeled(0f);
        d.leak = 40f;
        for (int i = 0; i < 100; i++) bilge.Step(body, hull, Step);
        watch.Step(body, bilge, Step);
        Assert.Greater(bilge.Water, 0f);
        Assert.AreEqual(bilge.Water, watch.Water);
        Assert.AreEqual(bilge.Fill, watch.Fill);
    }
}
