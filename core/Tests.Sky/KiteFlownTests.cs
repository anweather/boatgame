using NUnit.Framework;
using UnityEngine;

// The blue kite on its string (KiteFlown): it stands where its air blows to, comes there by and by and not in a jump, comes down beside its reel in a calm or in the water, and shows the way the wind will blow a day later at that very quay, by the game's own weather.
public class KiteFlownTests
{
    static TomorrowsKite.Air Blows(float toward, float speed) => new() { toward = new Vector2(Mathf.Sin(toward * Mathf.Deg2Rad), Mathf.Cos(toward * Mathf.Deg2Rad)), speed = speed, gusts = 0.2f };

    [Test]
    public void ItStandsWhereItsAirBlowsTo()
    {
        var k = new KiteFlown();
        k.Step(Blows(90f, 8f), false, 0.02f);
        var off = k.At(Vector3.zero, 0f);
        Assert.IsTrue(k.Flying);
        Assert.Greater(off.x, 3f);
        Assert.Greater(off.y, 5f);
        Assert.Less(Mathf.Abs(off.z), 1.2f);
        Assert.AreEqual(KiteFlown.Long, off.magnitude, 0.01f);
    }

    [Test]
    public void AnotherWindTurnsItByAndBy()
    {
        var k = new KiteFlown();
        k.Step(Blows(0f, 8f), false, 0.02f);
        var was = k.At(Vector3.zero, 0.3f);
        float longest = 0f;
        for (int i = 0; i < 400; i++)
        {
            k.Step(Blows(170f, 8f), false, 0.02f);
            var now = k.At(Vector3.zero, 0.3f);
            longest = Mathf.Max(longest, (now - was).magnitude);
            was = now;
        }
        Assert.Less(longest, 0.25f, "a jump would be seen");
        Assert.AreEqual(0f, Mathf.DeltaAngle(170f, k.bearing), 0.01f);
    }

    [Test]
    public void InACalmAndInTheWaterItHangsBesideItsReel()
    {
        foreach (bool drowned in new[] { false, true })
        {
            var k = new KiteFlown();
            k.Step(Blows(0f, 8f), false, 0.02f);
            for (int i = 0; i < 1000; i++) k.Step(Blows(0f, drowned ? 8f : 0.5f), drowned, 0.02f);
            Assert.IsFalse(k.Flying);
            Assert.AreEqual(KiteFlown.Hangs, k.Out, 0.01f);
            Assert.Less(k.At(Vector3.zero, 0.2f).y, 0f);
        }
    }

    [Test]
    public void OnAQuayItShowsTheWindOfTheNextDay()
    {
        var pace = PaceSettings.Default;
        WeatherCells.Systems one = new(), two = new();
        var quay = new Vector2(120f, 1500f);
        for (int day = 3; day < 23; day++)
        {
            double world = (day + 0.4) * pace.DaySeconds;
            var kite = new KiteFlown();
            kite.Step(TomorrowsKite.Tomorrow(1, quay, world, pace, one), false, 0.02f);
            var then = TomorrowsKite.Now(1, quay, world + pace.DaySeconds, pace, two);
            Assert.AreEqual(TomorrowsKite.Flies(then.speed), kite.Flying, $"day {day}");
            Assert.AreEqual(0f, Mathf.DeltaAngle(kite.bearing, Mathf.Atan2(then.toward.x, then.toward.y) * Mathf.Rad2Deg), 0.01f, $"day {day}");
        }
    }
}
