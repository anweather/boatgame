using NUnit.Framework;
using UnityEngine;

// How far off a crew sees what it left at a far town (FarFlame), as the game reckons any small light at night (LampSeen, Air): the oil fire on the peak's edge from well before its harbour, the lamp at the hollow's gate from a raft's evening away, the flame under the sea only from over the bank; and none of them by day.
public class FarFlameTests
{
    static Air Night(float humidity) => Air.Of(Air.Clear, 0f, 0f, humidity, 0f, 0f, 0f, 0f, Color.black);

    static float Seen(float candles, float daylight, float humidity)
    {
        var air = Night(humidity);
        float needs = LampSeen.Needs(daylight, 0f, false), far = 0f;
        for (float d = 50f; d < FarFlame.Farthest; d += 50f)
            if (LampSeen.Sees(false, LampSeen.Reaches(candles, d, air), needs)) far = d;
        return far;
    }

    [Test]
    public void EachIsSeenFromAsFarAsItIsWorth()
    {
        foreach (var (what, candles, least, most) in new[] { ("the oil fire", FarFlame.OilOnTheLip, 8000f, 20000f), ("the lamp at the gate", FarFlame.LampAtTheGate, 3000f, 6000f), ("the flame under the sea", FarFlame.UnderTheSea, 2000f, 4000f) })
        {
            float clear = Seen(candles, 0f, 0.2f), damp = Seen(candles, 0f, 0.7f), day = Seen(candles, 1f, 0.2f);
            TestContext.Out?.WriteLine($"{what}: {clear:0} m on a clear night, {damp:0} in damp air, {day:0} by day");
            Assert.That(clear, Is.InRange(least, most), what);
            Assert.LessOrEqual(damp, clear);
            Assert.Less(day, 400f, what);
        }
    }

    [Test]
    public void TheWorldsCurveHidesNoneOfThemWhereTheyAreBrightEnough()
    {
        Assert.IsTrue(LampSeen.Clear(1.7f, 2270f, 15000f, 2000000f, 0f));
        Assert.IsTrue(LampSeen.Clear(1.7f, 3.9f, 4300f, 2000000f, 0f));
        Assert.IsTrue(OverTheSeas.Seen(1.9f, FarFlame.LitWater(1f), 2000f, 2000000f, 1f) > 0.4f, "over the crests of a metre's sea from a raft");
        Assert.IsFalse(OverTheSeas.Seen(1.9f, 0.1f, 1500f, 2000000f, 1f) > 0.01f, "a point at the level itself would be hidden");
    }
}
