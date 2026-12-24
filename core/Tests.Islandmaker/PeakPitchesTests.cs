// The three pitches of the lift on the game's own mountain (PeakPitch, PeakSeats): each ends where the next begins, at a landing one can cross on foot; nothing of the mountain stands in a basket's or a barrel's way, neither as the places draw it nor as the isle does; the isle's ground lies under a place's finer one; and the barrel comes down past the basket without touching it.
using NUnit.Framework;
using UnityEngine;

public class PeakPitchesTests
{
    const float Sea = PeakMountain.Sea;
    static readonly PeakMountain isle = new();

    static float Fine(float x, float z)
    {
        float natural = PeakMountain.Natural(x, z);
        foreach (var s in PeakSeats.All)
            if (s.Within(x, z) > 0f) return Sea + PeakSeats.Cut(s, x, z, natural);
        return Sea + natural;
    }

    [Test]
    public void TheyClimbFromTheSeaToTheTownInThree()
    {
        var all = PeakPitch.All;
        Assert.AreEqual(3, all.Length);
        Assert.AreEqual(2f, all[0].foot.y - Sea, 0.01f);
        Assert.AreEqual(PeakHanging.BasketAt, all[2].head);
        Assert.AreEqual(PeakHanging.BarrelAt, all[2].barrelHead);
        for (int i = 1; i < all.Length; i++)
        {
            var step = all[i].foot - all[i - 1].head;
            Assert.AreEqual(0f, step.y, 0.01f);
            Assert.That(new Vector2(step.x, step.z).magnitude, Is.InRange(4.5f, 12f), "from one basket to the next");
        }
        foreach (var p in all) Assert.That(p.Length, Is.InRange(600f, 1200f), p.name);
        foreach (var p in all) Assert.That(p.Lean, Is.InRange(50f, 80f), p.name);
    }

    [Test]
    public void NothingStandsInTheWay([Values(0, 1, 2)] int which)
    {
        var p = PeakPitch.All[which];
        for (float d = 0f; d <= p.Length; d += 2f)
            foreach (var at in new[] { p.BasketAt(d), p.BarrelAt(d) })
                for (int k = 0; k < 4; k++)
                {
                    var c = at + new Vector3(k % 2 == 0 ? -1.2f : 1.2f, 0f, k / 2 == 0 ? -1.2f : 1.2f);
                    float clear = Mathf.Min(d, p.Length - d) < 5f ? 0f : 0.6f;
                    Assert.Greater(c.y - Fine(c.x, c.z), clear, $"{p.name}: {d:0} m up at {c}");
                    Assert.Greater(c.y - isle.Height(c.x, c.z), clear, $"{p.name}: the isle, {d:0} m up at {c}");
                    Assert.Less(PeakRock.Rock(c), -0.4f, $"{p.name}: the town's rock, {d:0} m up at {c}");
                }
    }

    [Test]
    public void TheBarrelPassesWithoutTouching()
    {
        foreach (var p in PeakPitch.All)
        {
            float least = float.MaxValue;
            for (float d = 0f; d <= p.Length; d += 2f)
                for (float e = 0f; e <= p.Length; e += 2f)
                {
                    var off = p.BasketAt(d) - p.BarrelAt(e);
                    if (Mathf.Abs(off.y) < 4f) least = Mathf.Min(least, new Vector2(off.x, off.z).magnitude);
                }
            Assert.Greater(least, 2.8f, $"{p.name}: neither the barrel nor the rope it runs on");
        }
    }

    [Test]
    public void TheIsleLiesUnderAPlacesOwnGround()
    {
        foreach (var seat in PeakSeats.All)
            for (float x = 24f; x < seat.size - 24f; x += 1.7f)
                for (float z = 24f; z < seat.size - 24f; z += 1.7f)
                {
                    float wx = seat.corner.x + x, wz = seat.corner.y + z, i = Mathf.Floor(wx / 10.4f) * 10.4f, j = Mathf.Floor(wz / 10.4f) * 10.4f, u = (wx - i) / 10.4f, v = (wz - j) / 10.4f;
                    float coarse = Mathf.Lerp(Mathf.Lerp(isle.Height(i, j), isle.Height(i + 10.4f, j), u), Mathf.Lerp(isle.Height(i, j + 10.4f), isle.Height(i + 10.4f, j + 10.4f), u), v);
                    Assert.Less(coarse, Fine(wx, wz) + 0.5f, $"{wx} {wz}");
                }
    }

    [Test]
    public void WhereSomebodyStandsInABasketIsReadFromWhereTheyAreToldToBe()
    {
        foreach (var p in PeakPitch.All)
            foreach (float d in new[] { 0f, 100f, p.Length * 0.5f, p.Length })
            {
                var stands = new Vector3(0.6f, 0f, -0.4f);
                Assert.Less((p.Rides(p.BasketAt(d) + stands, Mathf.Clamp(d - 3f, 0f, p.Length)).Value - stands).magnitude, 0.02f, "told a little late");
                Assert.IsNull(p.Rides(p.BasketAt(d) + new Vector3(p.open.x, 0f, p.open.y) * 1.6f, d));
                Assert.IsTrue(p.Holds(d, p.BasketAt(d) + stands));
                Assert.IsFalse(p.Holds(d, p.BasketAt(d) + new Vector3(p.open.x, 0f, p.open.y) * 1.6f));
            }
    }
}
