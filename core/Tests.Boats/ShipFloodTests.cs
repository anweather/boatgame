// Water the ship takes in (B305): with 0, 5, 20, 60 and 100 cubic metres aboard in still water, how much lower she floats, her trim and roll, and how deep it stands over her lower deck's floor, now (it lies on that floor, the hold under it her ballast) beside before (the bilge's box in her bottom, 1.7 m under the floor); 5 m3 wets the floor, 20 is ankle deep, and none is none; she floats lower by the water's weight, about as before, and lists a little (its weight follows `Bilge.Sloshes` of the water's run). Long: each line is 200 s of her afloat.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class ShipFloodTests
{
    static readonly float[] Amounts = { 0f, 5f, 20f, 60f, 100f };

    [Test]
    public void TheWaterSheTakesInLiesOnHerLowerDeckAndSheFloatsLowerForIt()
    {
        var before = BoatDesign.Ship;
        before.levels = false;
        var now = BoatDesign.Ship;
        TestContext.Out?.WriteLine("m3 aboard | lower (m) before / now | trim (deg) before / now | roll (deg) before / now | over the lower deck's floor (m) before / now, deepest now | the main deck's edge over the sea now (m)");
        float lastLower = -1f;
        var afloat = SideBySide.Each(Amounts.SelectMany(m3 => new[] { (d: before, m3), (d: now, m3) }), x => QuickRun.ShipWithWater(x.d, x.m3));
        for (int i = 0; i < Amounts.Length; i++)
        {
            float m3 = Amounts[i];
            var a = afloat[2 * i];
            var b = afloat[2 * i + 1];
            TestContext.Out?.WriteLine($"{m3,4:0} | {a.lower:0.000} / {b.lower:0.000} | {a.trim:+0.00;-0.00;0.00} / {b.trim:+0.00;-0.00;0.00} | {a.roll:+0.00;-0.00;0.00} / {b.roll:+0.00;-0.00;0.00} | {a.overFloor:0.000} / {b.overFloor:0.000}, {b.deepestOverFloor:0.000} | {b.freeboard:0.00}");
            Assert.That(b.water, Is.EqualTo(m3).Within(0.01f), "the water stays aboard in still water");
            if (m3 == 0f) Assert.That(b.overFloor, Is.EqualTo(0f), "none seen with none aboard");
            if (m3 == 5f) Assert.That(b.overFloor, Is.InRange(0.03f, 0.1f), "5 m3 wets the floor");
            if (m3 == 20f) Assert.That(b.overFloor, Is.InRange(0.1f, 0.5f), "20 m3 ankle to knee deep");
            Assert.That(b.lower, Is.GreaterThan(lastLower), "lower the more she holds");
            if (m3 > 0f && m3 <= 20f) Assert.That(b.lower, Is.EqualTo(a.lower).Within(Mathf.Max(0.03f, a.lower * 0.3f)), "lower by the water's weight, about as before");
            if (m3 <= 20f) Assert.That(Mathf.Abs(b.roll), Is.LessThan(8f), "a list, not a capsize, with the weight following a share of the water's run (Bilge.Sloshes)");
            lastLower = b.lower;
        }
    }
}
