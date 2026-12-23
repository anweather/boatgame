using NUnit.Framework;
using UnityEngine;

// The storms the sky draws as shapes far off (StormsAfar, -cloud-fluff): the weather's own storms, the largest-looking first, none near enough to be marched nor past where the air has taken them; as wide as the storm is great; their anvils drawn out the way the storms go.
public class StormsAfarTests
{
    static WeatherCells.Systems Held(Vector2 at, float size)
    {
        var systems = new WeatherCells.Systems();
        WeatherCells.Hold(1, Vector2.zero, new WeatherCells.Local { humidity = 0.3f }, systems);
        Storms.Hold(1, at, size, systems, true);
        return systems;
    }

    [Test]
    public void AHeldStormIsFoundWhereItStandsAndAsWideAsItIsGreat()
    {
        var into = new Vector4[StormsAfar.Most];
        Assert.That(StormsAfar.Find(Held(new Vector2(30000f, 5000f), 0.8f), Vector2.zero, new Vector2(100f, 200f), into), Is.EqualTo(1));
        Assert.That(into[0].x, Is.EqualTo(29900f).Within(1f));
        Assert.That(into[0].y, Is.EqualTo(4800f).Within(1f));
        Assert.That(into[0].w, Is.EqualTo(1f));
        Assert.That(into[1], Is.EqualTo(Vector4.zero));
        float great = into[0].z;
        StormsAfar.Find(Held(new Vector2(30000f, 5000f), 0.2f), Vector2.zero, Vector2.zero, into);
        Assert.That(into[0].z, Is.LessThan(0.6f * great));
    }

    [Test]
    public void NoneNearEnoughToBeMarchedAndNonePastTheAir()
    {
        var into = new Vector4[StormsAfar.Most];
        foreach (float km in new[] { 2f, 14.5f, 80f }) Assert.That(StormsAfar.Find(Held(new Vector2(km * 1000f, 0f), 0.8f), Vector2.zero, Vector2.zero, into), Is.EqualTo(0), $"{km} km");
        Assert.That(StormsAfar.LooksLarge(1f, 5000f, 30000f), Is.GreaterThan(StormsAfar.LooksLarge(1f, 5000f, 45000f)));
        Assert.That(StormsAfar.LooksLarge(1f, 5000f, 30000f), Is.GreaterThan(StormsAfar.LooksLarge(1f, 2000f, 30000f)));
        Assert.That(StormsAfar.LooksLarge(0.1f, 5000f, 30000f), Is.EqualTo(0f), "a storm not yet one");
    }

    [Test]
    public void TheSeedsOwnStormsComeLargestFirst()
    {
        int seen = 0;
        var pace = PaceSettings.Default;
        var into = new Vector4[StormsAfar.Most];
        var systems = new WeatherCells.Systems();
        for (int seed = 1; seed <= 4; seed++)
            for (int day = 3; day < 12; day++)
            {
                WeatherCells.Now(seed, day * pace.DaySeconds, pace, Vector2.zero, systems);
                int found = StormsAfar.Find(systems, Vector2.zero, Vector2.zero, into);
                seen += found;
                for (int k = 0; k < found; k++)
                {
                    float away = new Vector2(into[k].x, into[k].y).magnitude;
                    Assert.That(away, Is.InRange(StormsAfar.From, StormsAfar.Gone));
                    Assert.That(into[k].w, Is.InRange(0f, 1f));
                }
            }
        TestContext.Out?.WriteLine($"STORMS {seen} drawn far off in 36 looks");
        Assert.That(seen, Is.GreaterThan(3));
    }

    [Test]
    public void TheAnvilsGoTheWayTheStormsGo()
    {
        var way = StormsAfar.Way(new Vector2(-6f, 2f), 1500f, 11000f, 2);
        Assert.That(new Vector2(way.x, way.y).magnitude, Is.EqualTo(1f).Within(1e-4f));
        Assert.That(way.x, Is.LessThan(0f));
        Assert.That(way.z, Is.InRange(9000f, 11000f));
        Assert.That(way.w, Is.EqualTo(2f));
        Assert.That(float.IsNaN(StormsAfar.Way(Vector2.zero, 1500f, 11000f, 0).x), Is.False);
    }
}
