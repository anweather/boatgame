// The gusts' lulls under the cap (B327; unity/docs/weather-and-storms.md, "A gust tops out at 1.4 times the wind"): however gusty the weather, the wind between gusts never falls below 0.71 of the steady wind, its gusts never above 1.4, and a steady wind has none.
using NUnit.Framework;
using UnityEngine;

public class GustLullTests
{
    [Test]
    public void AStormsLullsAreNoDeeperThanTheCapAllows()
    {
        float least = 1f - WindGusts.Capped(1f);
        Assert.AreEqual(0.71f, least, 0.005f);
        var g = new WindGusts();
        foreach (int seed in new[] { 1, 5, 77 })
            foreach (float gusts in new[] { 0.4f, 0.95f, 1f, 3f })
            {
                float lowest = 9f, highest = 0f;
                for (int t = 0; t < 30; t++)
                {
                    g.Set(seed, 17.0 + t * 23.0);
                    for (int i = 0; i < 900; i++)
                    {
                        var at = new Vector3((i % 30) * 29f - 430f, 0f, (i / 30) * 31f - 460f);
                        float a = g.At(at, gusts);
                        lowest = Mathf.Min(lowest, a);
                        highest = Mathf.Max(highest, a);
                    }
                }
                Assert.GreaterOrEqual(lowest, least - 1e-5f, $"seed {seed}, gustiness {gusts}");
                Assert.LessOrEqual(highest, WindGusts.MostOfTheWind + 1e-5f, $"seed {seed}, gustiness {gusts}");
                Assert.Less(lowest, 0.9f, $"seed {seed}, gustiness {gusts}: a storm still has lulls");
            }
    }

    [Test]
    public void ASteadyWindHasNoGusts()
    {
        var g = new WindGusts();
        g.Set(3, 500.0);
        for (int i = 0; i < 200; i++)
            Assert.AreEqual(1f, g.At(new Vector3(i * 13f, 0f, i * -7f), 0f));
    }
}
