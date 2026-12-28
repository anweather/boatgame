using NUnit.Framework;
using UnityEngine;

// The table's cloth (brief 407) over real worlds and days, where the city's hill stands: laid two to three hours before every hard wind, never without one, poured the way that wind will blow, gone once it stands, and the same for whoever asks.
public class TableClothTests
{
    const int Days = 40;
    static readonly Vector2 Place = new(-77466f, 32780f);

    static TableCloth Over(int seed) => new(seed, Place, PaceSettings.Default);

    [Test]
    public void EveryHardWindIsToldOfAndNothingElseIs([Values(1, 2, 3, 4)] int seed)
    {
        var cloth = Over(seed);
        long day = 24 * TableCloth.AnHour, from = 2 * day, till = from + Days * day;
        int winds = 0, told = 0, short_ = 0, layings = 0, quartersLaid = 0, calm = TableCloth.Ahead;
        float warned = 0f, least = 99f;
        long shownSince = -1;
        for (long q = from; q < till; q++)
        {
            bool hard = cloth.MomentOf(q).strength >= TableCloth.Hard;
            var lies = cloth.Quarter(q);
            if (hard)
            {
                Assert.AreEqual(0f, lies.amount, "gone once the hard wind stands");
                if (calm > 0)
                {
                    winds++;
                    if (shownSince >= 0)
                    {
                        told++;
                        float hours = (q - shownSince) / (float)TableCloth.AnHour;
                        warned += hours;
                        least = Mathf.Min(least, hours);
                    }
                    if (calm >= TableCloth.Ahead) Assert.That((q - shownSince) / (float)TableCloth.AnHour, Is.InRange(2f, 3.1f), $"warned of the wind at quarter {q}");
                    else short_++;
                }
                shownSince = -1;
                calm = 0;
                continue;
            }
            calm++;
            if (lies.amount > 0.05f) quartersLaid++;
            if (lies.amount <= 0f) continue;
            if (shownSince < 0)
            {
                shownSince = q;
                layings++;
            }
            bool comes = false;
            for (int k = 1; k <= TableCloth.Ahead && !comes; k++) comes = cloth.MomentOf(q + k).strength >= TableCloth.Hard;
            Assert.IsTrue(comes, $"a cloth at quarter {q} and no hard wind");
            Assert.AreEqual(1f, lies.toward.magnitude, 1e-3f);
            Assert.That(lies.down, Is.InRange(TableCloth.LeastDown, TableCloth.MostDown));
        }
        TestContext.Out?.WriteLine($"world {seed}, {Days} days: laid {layings} times, {quartersLaid / (float)(TableCloth.AnHour * Days):0.0} hours a day; hard winds {winds}, told {told}, {short_} of them after less than three hours' lull; warning {warned / Mathf.Max(told, 1):0.0} hours, least {least:0.0}");
        Assert.Greater(layings, 0);
    }

    [Test]
    public void ItPoursTheWayTheWindWillBlowAndFartherBeforeAFiercerOne()
    {
        var strong = TableCloth.Of(2f, 1f, 3f, new Vector2(0f, -9f));
        var gale = TableCloth.Of(2f, 1f, 4.5f, new Vector2(0f, -9f));
        Assert.AreEqual(1f, strong.amount);
        Assert.AreEqual(new Vector2(0f, -1f), strong.toward);
        Assert.Greater(gale.down, strong.down);
        Assert.Less(TableCloth.Of(2f, 2.9f, 3f, Vector2.up).amount, 0.1f, "torn as the wind comes");
        Assert.AreEqual(0f, TableCloth.Of(3.3f, 1f, 5f, Vector2.up).amount);
    }

    [Test]
    public void ItGrowsWithoutAJumpAndIsTheSameForWhoeverAsks()
    {
        TableCloth one = Over(1), other = Over(1);
        double day = PaceSettings.Default.DaySeconds, step = one.QuarterSeconds / 8.0;
        float before = one.At(3 * day).amount;
        for (double t = 3 * day; t < 8 * day; t += step)
        {
            var lies = one.At(t);
            Assert.Less(Mathf.Abs(lies.amount - before), 0.14f);
            before = lies.amount;
        }
        for (double t = 7.9 * day; t > 7 * day; t -= 700.0) Assert.AreEqual(one.At(t).amount, other.At(t).amount);
    }

    [Test]
    public void ItLiesOnTheTopReachesPastTheRimAndKnowsTheGroundUnderIt()
    {
        const float Half = 3000f;
        static float Table(Vector2 p) => p.magnitude < 1500f ? 1000f : 100f;
        var middle = new Vector2(400f, -200f);
        var ground = TableCloth.Ground(p => Table(p - middle), middle, Half);
        int n = TableCloth.GroundTexels, row = n / 2;
        Vector2 At(float off) => ground[row * n + Mathf.FloorToInt((off / Half + 1f) * 0.5f * n)];
        Assert.AreEqual(new Vector2(1000f, 1000f), At(0f));
        Assert.AreEqual(new Vector2(100f, 100f), At(2000f));
        Assert.Greater(At(1530f).x, 700f, "past the rim it lies nearly as high as on it");
        Assert.AreEqual(100f, At(1530f).y, "and the ground under it is the foot's");
    }
}
