using NUnit.Framework;
using UnityEngine;

// The combed cirrus's grid (experiment #1491): laid back against the wind aloft, the way the tails trail, and its drift wrapped so the wisps do not jump when the clouds' drift wraps at the map's 120 km.
public class CirrusGridTests
{
    const double Map = 120000.0;

    [Test]
    public void TheTailsTrailBackAgainstTheWindAloftTurnedOffTheSteeringWind()
    {
        var along = CirrusGrid.Along(new Vector2(3f, 4f));
        Assert.That(along.magnitude, Is.EqualTo(1f).Within(1e-5f));
        Assert.That(Vector2.Dot(along, new Vector2(0.6f, 0.8f)), Is.EqualTo(-Mathf.Cos(CirrusGrid.Sheared)).Within(1e-5f));
    }

    [Test]
    public void TheDriftWrapsWhereTheGridRepeats()
    {
        var along = CirrusGrid.Along(new Vector2(0.37f, -0.93f));
        foreach (var (x, z) in new[] { (12345.6, -9876.5), (5.0e6, 3.1e6), (-7.7e6, 4.4e5) })
        {
            var off = CirrusGrid.Offset(along, x, z);
            Assert.That(off.x, Is.InRange(0f, CirrusGrid.Period));
            Assert.That(off.y, Is.InRange(0f, CirrusGrid.Period));
            var past = CirrusGrid.Offset(along, x + 2.0 * Map * 7.0, z - 2.0 * Map * 3.0);
            var straight = CirrusGrid.Offset(along, x, z);
            double mx = 2.0 * Map * 7.0, mz = -2.0 * Map * 3.0;
            var moved = new Vector2((float)((mx * along.x + mz * along.y) % CirrusGrid.Period), (float)((-mx * along.y + mz * along.x) % CirrusGrid.Period));
            Assert.That(Gap(past.x, straight.x + moved.x), Is.LessThan(0.05f));
            Assert.That(Gap(past.y, straight.y + moved.y), Is.LessThan(0.05f));
        }
    }

    [Test]
    public void EveryWispSizeDividesThePeriod()
    {
        foreach (float size in new[] { 24000f, 12000f, 6000f, 30000f, 20000f, 45000f, 120000f })
            Assert.That(CirrusGrid.Period / size % 1f, Is.EqualTo(0f), size.ToString());
    }

    static float Gap(float a, float b)
    {
        float d = Mathf.Abs(a - b) % CirrusGrid.Period;
        return Mathf.Min(d, CirrusGrid.Period - d);
    }
}
