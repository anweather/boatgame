// The wind round a shower (ShowerWind, #1722, -clouds-breathe): off, the weather is as it was to the bit; on, the wind is drawn in before the rain, falls light in front of it and blows out from under it behind a hard edge; no gust of it is stronger than a mast minds; the side the wind blows to gains; the same for everybody; and the sea is told of the very edge the wind has.
using NUnit.Framework;
using UnityEngine;

public class ShowerWindTests
{
    static readonly Vector2 Way = new(1f, 0f);

    static PaceSettings Pace(float breathes)
    {
        var pace = PaceSettings.Default;
        pace[ShowerWind.Breathes] = breathes;
        return pace;
    }

    static Showers.Shower Shower(float since, float radius = 1200f) => new() { radius = radius, begins = 0.0, ends = 600.0, since = since, shown = 1f, grown = 1f, rain = since > 80f ? 1f : 0f };

    static WeatherCells.Systems With(Showers.Shower c) => new() { showers = new[] { c }, showerCount = 1, ahead = Way, pace = Pace(1f) };

    static Vector2 Wind(Showers.Shower c, Vector2 at, Vector2 own)
    {
        var l = new WeatherCells.Local();
        ShowerWind.Add(at, With(c), ref l);
        return ShowerWind.Laid(own, l);
    }

    static WeatherCells.Local At(int seed, Vector2 place, double weather, PaceSettings pace, WeatherCells.Systems s)
    {
        WeatherCells.Now(seed, weather, pace, place, s, WeatherAhead.Near);
        var by = WeatherCells.Steering(seed) * 8f;
        return WeatherCells.At(seed, place, new Vector2((float)(by.x * weather), (float)(by.y * weather)), s);
    }

    [Test]
    public void OffNothingBreathesAndTheShowersAreAsTheyWere()
    {
        var pace = PaceSettings.Default;
        Assert.That(pace[ShowerWind.Breathes], Is.Zero);
        Assert.That(ShowerWind.Breathes.Flag, Is.EqualTo("-clouds-breathe"));
        Assert.That(PaceSettings.FromFlags(new[] { "-clouds-breathe" }, "-", pace, out _)[ShowerWind.Breathes], Is.EqualTo(1f));
        var s = new WeatherCells.Systems();
        bool any = false;
        for (double t = 3000.0; t < 6000.0; t += 150.0)
        {
            var place = World.HomeCentre + new Vector2(15000f, 4000f);
            var l = At(1, place, t, pace, s);
            any |= s.showerCount > 0;
            Assert.That(l.breath.Any, Is.False);
            Assert.That(ShowerWind.Laid(new Vector2(3f, 4f), l), Is.EqualTo(new Vector2(3f, 4f)));
        }
        Assert.That(Showers.Spacing(pace), Is.EqualTo(World.Fit(3500f)));
        Assert.That(any, Is.True);
    }

    [Test]
    public void BeforeItsRainItDrawsTheWindIn()
    {
        var grown = Shower(-60f);
        Assert.That(Wind(grown, new Vector2(1800f, 0f), Vector2.zero).x, Is.LessThan(-1f), "from ahead");
        Assert.That(Wind(grown, new Vector2(-1800f, 0f), Vector2.zero).x, Is.GreaterThan(0.4f), "from behind");
        Assert.That(Wind(grown, new Vector2(0f, 1800f), Vector2.zero).y, Is.LessThan(-0.5f), "from the side");
        Assert.That(Wind(grown, new Vector2(1800f, 0f), new Vector2(6f, 0f)).magnitude, Is.LessThan(5f), "less wind where it is coming to");
        Assert.That(Wind(grown, new Vector2(6000f, 0f), new Vector2(6f, 0f)), Is.EqualTo(new Vector2(6f, 0f)), "nothing far from it");
    }

    [Test]
    public void ALightPlaceThenAHardEdgeThenTheGustAndLightAirBehind()
    {
        var raining = Shower(200f);
        var own = new Vector2(6f, 0f);
        float edge = raining.radius + ShowerWind.Ran(200f);
        float light = Wind(raining, new Vector2(edge + 120f, 0f), own).magnitude, gust = Wind(raining, new Vector2(edge - 150f, 0f), own).magnitude;
        Assert.That(light, Is.LessThan(3.5f));
        Assert.That(gust, Is.GreaterThan(9f));
        Assert.That(Wind(raining, new Vector2(-2000f, 0f), own).magnitude, Is.LessThan(4f));
        Assert.That(Wind(raining, new Vector2(0f, 1500f), Vector2.zero).y, Is.GreaterThan(3f), "out from it at its side");
        Assert.That(Wind(raining, new Vector2(edge + 2500f, 0f), own), Is.EqualTo(own));
    }

    [Test]
    public void TheEdgeRunsOutAndTheGustDiesWithDistance()
    {
        float before = 0f, gale = 2f;
        for (float t = 100f; t <= 600f; t += 100f)
        {
            var b = ShowerWind.Blow(Shower(t), Way);
            Assert.That(b.lead, Is.GreaterThan(before));
            Assert.That(b.gale, Is.LessThan(gale));
            (before, gale) = (b.lead, b.gale);
        }
        Assert.That(ShowerWind.Blow(Shower(600f + ShowerWind.Lingers), Way).gale, Is.Zero);
        Assert.That(ShowerWind.Blow(Shower(200f, Showers.LeastRadius), Way).radius, Is.LessThan(ShowerWind.Blow(Shower(200f, Showers.MostRadius), Way).radius));
        Assert.That(ShowerWind.Size(Showers.LeastRadius), Is.LessThan(ShowerWind.Size(Showers.MostRadius)));
    }

    [Test]
    public void NoGustOfItIsStrongerThanAMastMindsAndAStrongerWindIsNotRaised()
    {
        for (float since = -600f; since < 1100f; since += 50f)
            for (float a = 0f; a < 6.28f; a += 0.4f)
                for (float d = 0f; d < 5000f; d += 200f)
                    foreach (float own in new[] { 0f, 6f, 10.5f, 14f })
                    {
                        float felt = Wind(Shower(since, Showers.MostRadius), new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * d, new Vector2(0f, own)).magnitude;
                        Assert.That(felt, Is.LessThanOrEqualTo(Mathf.Max(own, ShowerWind.Safest) + 1e-3f));
                    }
    }

    [Test]
    public void TheWindDoesNotJumpAsOneSailsThroughNorAsItAges()
    {
        var own = new Vector2(5f, 3f);
        for (float since = -400f; since < 1000f; since += 100f)
            for (float d = -5000f; d < 5000f; d += 10f)
                Assert.That((Wind(Shower(since), new Vector2(d, 400f), own) - Wind(Shower(since), new Vector2(d + 10f, 400f), own)).magnitude, Is.LessThan(2.2f), $"{since} s, {d} m");
        for (float since = -700f; since < 1100f; since += 1f)
            Assert.That((Wind(Shower(since), new Vector2(-1500f, 900f), own) - Wind(Shower(since + 1f), new Vector2(-1500f, 900f), own)).magnitude, Is.LessThan(1f), $"{since} s");
    }

    [Test]
    public void AStormsOwnWindIsLeftAlone()
    {
        var l = new WeatherCells.Local { blow = 1f, blowSize = 0.5f, blowToward = Vector2.right, breath = new ShowerWind.Felt { push = new Vector2(5f, 5f), light = 1f } };
        Assert.That(ShowerWind.Laid(new Vector2(0f, 7f), l), Is.EqualTo(new Vector2(0f, 7f)));
    }

    [Test]
    public void TheHostAndAFriendElsewhereFeelTheSameWind()
    {
        var pace = Pace(1f);
        WeatherCells.Systems near = new(), wide = new();
        int felt = 0;
        for (int seed = 1; seed <= 3; seed++)
            for (double t = 3300.0; t < 6000.0; t += 60.0)
            {
                var place = World.HomeCentre + new Vector2(20000f, 9000f);
                var l = At(seed, place, t, pace, near);
                WeatherCells.Now(seed, t, pace, place + new Vector2(6000f, -4000f), wide, 30000f);
                var by = WeatherCells.Steering(seed) * 8f;
                var other = WeatherCells.At(seed, place, new Vector2((float)(by.x * t), (float)(by.y * t)), wide);
                Assert.That((l.breath.push - other.breath.push).magnitude, Is.LessThan(0.02f), $"seed {seed}, {t} s");
                Assert.That(l.breath.light, Is.EqualTo(other.breath.light).Within(0.01f));
                if (l.breath.Any) felt++;
            }
        Assert.That(felt, Is.GreaterThan(5));
    }

    [Test]
    public void ItIsSeenTenMinutesBeforeItsGustAndTheWindElsewhereIsAsItWas()
    {
        var pace = Pace(1f);
        Assert.That(ShowerWind.Grows(pace), Is.GreaterThanOrEqualTo(600f));
        var s = new WeatherCells.Systems();
        var place = World.HomeCentre + new Vector2(20000f, 9000f);
        for (double t = 3300.0; t < 6000.0; t += 100.0)
        {
            var l = At(1, place, t, pace, s);
            var wind = WeatherCells.Wind(1, place, s);
            At(1, place, t, Pace(0f), s);
            Assert.That(WeatherCells.Wind(1, place, s), Is.EqualTo(wind), "the weather's own wind");
            if (!l.breath.Any) Assert.That(ShowerWind.Laid(wind, l), Is.EqualTo(wind));
        }
    }

    [Test]
    public void TheSeaIsToldOfTheVeryEdgeTheWindHasAndTheSkyOfItsShelf()
    {
        Vector4[] at = new Vector4[StormOnTheSea.Most], way = new Vector4[StormOnTheSea.Most], force = new Vector4[StormOnTheSea.Most];
        var c = Shower(200f);
        var s = With(c);
        Assert.That(StormOnTheSea.Blows(s, Vector2.zero, Vector2.zero, at, way, force), Is.EqualTo(1));
        var b = ShowerWind.Blow(c, Way);
        Assert.That(at[0], Is.EqualTo(new Vector4(0f, 0f, b.radius, b.lead)));
        Assert.That(force[0].x, Is.EqualTo(b.gale));
        Assert.That(way[0].w, Is.InRange(1.5f, WeatherCells.Strength(ShowerWind.Safest)));
        var life = new Vector4[StormsAfar.Most];
        Assert.That(StormsAfar.Find(s, new Vector2(5000f, 0f), Vector2.zero, at, life), Is.EqualTo(1));
        Assert.That(life[0].w, Is.EqualTo(1f), "its shelf");
        Assert.That(life[0].z, Is.Zero, "no anvil of ice");
        s.pace = Pace(0f);
        Assert.That(StormOnTheSea.Blows(s, Vector2.zero, Vector2.zero, at, way, force), Is.Zero);
        Assert.That(StormsAfar.Find(s, new Vector2(5000f, 0f), Vector2.zero, at, life), Is.Zero);
    }

    [Test]
    public void TheBirdsComeDownWhereTheAirIsHeld()
    {
        var c = Shower(200f);
        var l = new WeatherCells.Local();
        ShowerWind.Add(new Vector2(c.radius + ShowerWind.Ran(200f) + 120f, 0f), With(c), ref l);
        Assert.That(ShowerWind.Held(l), Is.GreaterThan(0.8f));
        Assert.That(ShowerWind.BirdsAt(40f, 0f, ShowerWind.Held(l)), Is.LessThan(13f));
        Assert.That(ShowerWind.BirdsAt(40f, 0f, 0f), Is.EqualTo(40f));
        Assert.That(ShowerWind.BirdsAt(2f, 0f, 1f), Is.EqualTo(2f), "one that is low already stays");
    }
}
