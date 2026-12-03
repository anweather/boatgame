// A storm's gusts top out at about 1.4 times its wind (B327, the user, 2026-11-25): the gust's peak against the steady wind for each weather's gustiness, before (1 + 1.4 times the gustiness, 2.4 at a storm's 1) and after (no more than WindGusts.MostOfTheWind), measured over the gusts' field; the everyday 0.15 as before, bit for bit.
using NUnit.Framework;
using UnityEngine;

public class GustCapTests
{
    static readonly (string weather, float gusts)[] Weathers =
    {
        ("steady", 0f), ("everyday, no storm (WeatherHere's least)", 0.15f), ("a rain sheet, no storm", 0.4f),
        ("half under a storm", 0.425f), ("under a storm, raining", 0.95f), ("the storm skip point", 1f),
    };

    static float Before(Vector4[] waves, Vector3 at, float gusts)
    {
        float n = 0f;
        for (int i = 0; i < WindGusts.Count; i++) n += waves[i].w * Mathf.Sin(waves[i].x * at.x + waves[i].y * at.z + waves[i].z);
        return Mathf.Max(0.35f, 1f + gusts * Mathf.Clamp(n * 2.4f, -1f, 1.4f));
    }

    [Test]
    public void AGustTopsOutAtTheCapAndTheEverydayGustsAreAsBefore()
    {
        var g = new WindGusts();
        TestContext.Out?.WriteLine("weather | gustiness | peak before | lull before | peak after | lull after");
        foreach (var (weather, gusts) in Weathers)
        {
            float mostBefore = 0f, leastBefore = 9f, most = 0f, least = 9f;
            for (int t = 0; t < 40; t++)
            {
                g.Set(1, 31.0 + t * 15.0);
                for (int i = 0; i < 400; i++)
                {
                    var at = new Vector3((i % 20) * 41f - 400f, 0f, (i / 20) * 37f - 400f);
                    float b = Before(g.waves, at, gusts), a = g.At(at, gusts);
                    mostBefore = Mathf.Max(mostBefore, b);
                    leastBefore = Mathf.Min(leastBefore, b);
                    most = Mathf.Max(most, a);
                    least = Mathf.Min(least, a);
                    if (gusts <= 0.15f) Assert.AreEqual(b, a, weather);
                }
            }
            TestContext.Out?.WriteLine($"{weather} | {gusts:0.00} | {mostBefore:0.00} | {leastBefore:0.00} | {most:0.00} | {least:0.00}");
            Assert.LessOrEqual(most, WindGusts.MostOfTheWind + 1e-5f, weather);
            Assert.LessOrEqual(most, WindGusts.Peak(gusts) + 1e-5f, weather);
        }
        Assert.AreEqual(1.4f, WindGusts.Peak(1f), 1e-5f, "a storm's gusts top out at 1.4 times its wind");
        Assert.AreEqual(1f + 0.15f * 1.4f, WindGusts.Peak(0.15f), 1e-6f, "the everyday gusts as before");
    }
}
