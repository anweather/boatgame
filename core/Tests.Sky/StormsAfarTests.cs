using NUnit.Framework;
using UnityEngine;

// The storms the sky draws as solid shapes, near and far (StormsAfar, -cloud-fluff): the weather's own storms, the few largest-looking, the nearest of them first, none past where the air has taken them; a young one low and with no ice; as wide as the storm is great; their anvils drawn out the way the storms go.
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
        Vector4[] into = new Vector4[StormsAfar.Most], life = new Vector4[StormsAfar.Most];
        Assert.That(StormsAfar.Find(Held(new Vector2(30000f, 5000f), 0.8f), Vector2.zero, new Vector2(100f, 200f), into, life), Is.EqualTo(1));
        Assert.That(into[0].x, Is.EqualTo(29900f).Within(1f));
        Assert.That(into[0].y, Is.EqualTo(4800f).Within(1f));
        Assert.That(into[0].w, Is.EqualTo(1f));
        Assert.That(into[1], Is.EqualTo(Vector4.zero));
        float great = into[0].z;
        StormsAfar.Find(Held(new Vector2(30000f, 5000f), 0.2f), Vector2.zero, Vector2.zero, into, life);
        Assert.That(into[0].z, Is.LessThan(0.6f * great));
    }

    [Test]
    public void OneIsHandedOverAtEveryDistanceItIsSeenFromAndNonePastTheAir()
    {
        Vector4[] into = new Vector4[StormsAfar.Most], life = new Vector4[StormsAfar.Most];
        foreach (float km in new[] { 0f, 2f, 14.5f, 40f }) Assert.That(StormsAfar.Find(Held(new Vector2(km * 1000f, 0f), 0.8f), Vector2.zero, Vector2.zero, into, life), Is.EqualTo(1), $"{km} km");
        Assert.That(StormsAfar.Find(Held(new Vector2(80000f, 0f), 0.8f), Vector2.zero, Vector2.zero, into, life), Is.EqualTo(0));
        Assert.That(float.IsFinite(StormsAfar.LooksLarge(1f, 5000f, 0f)), Is.True, "with the eye in its middle");
        Assert.That(StormsAfar.LooksLarge(1f, 5000f, 30000f), Is.GreaterThan(StormsAfar.LooksLarge(1f, 5000f, 45000f)));
        Assert.That(StormsAfar.LooksLarge(1f, 5000f, 30000f), Is.GreaterThan(StormsAfar.LooksLarge(1f, 2000f, 30000f)));
        Assert.That(StormsAfar.LooksLarge(0.1f, 5000f, 30000f), Is.EqualTo(0f), "a storm not yet one");
    }

    [Test]
    public void ByDayAWhiteTopIsSeenFartherAndUnderALowSunAsFarAsBefore()
    {
        foreach (float sunUp in new[] { -0.9f, 0f, 0.02f, StormsAfar.DayFrom }) Assert.That(StormsAfar.GoneAt(sunUp), Is.EqualTo(StormsAfar.Gone), $"the sun at {sunUp}");
        foreach (float sunUp in new[] { StormsAfar.DayWhole, 0.83f, 1f }) Assert.That(StormsAfar.GoneAt(sunUp), Is.EqualTo(StormsAfar.GoneByDay), $"the sun at {sunUp}");
        Vector4[] into = new Vector4[StormsAfar.Most], life = new Vector4[StormsAfar.Most];
        Assert.That(StormsAfar.Find(Held(new Vector2(80000f, 0f), 0.8f), Vector2.zero, Vector2.zero, into, life, StormsAfar.GoneAt(0.9f)), Is.EqualTo(1));
        Assert.That(StormsAfar.Find(Held(new Vector2(91000f, 0f), 0.8f), Vector2.zero, Vector2.zero, into, life, StormsAfar.GoneAt(0.9f)), Is.EqualTo(0));
    }

    [Test]
    public void TheShaderTakesTheSameHoursForDayAndLosesAStormWhereTheListDoes()
    {
        string shader = System.IO.File.ReadAllText(System.IO.Path.Combine(Shaders(), "StormAfar.hlsl"));
        float Said(string name) => float.Parse(System.Text.RegularExpressions.Regex.Match(shader, $@"\b{name} = ([0-9.]+)").Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        Assert.That(Said("AfarNoonFrom"), Is.EqualTo(StormsAfar.DayFrom));
        Assert.That(Said("AfarNoonWhole"), Is.EqualTo(StormsAfar.DayWhole));
        Assert.That(Said("AfarGone"), Is.EqualTo(StormsAfar.Gone));
        Assert.That(Said("DayGone"), Is.EqualTo(StormsAfar.GoneByDay));
    }

    [Test]
    public void OnlyUnderALowSunIsAFarStormsFootLostInTheAir()
    {
        string shader = System.IO.File.ReadAllText(System.IO.Path.Combine(Shaders(), "StormAfar.hlsl"));
        Assert.That(shader, Does.Contain("footSinks = (1.0 - day) * _SunDisc * (1.0 - saturate(_Night.x));"), "none of it by day nor by night");
        Assert.That(shader, Does.Contain("+ footSinks * LowFootLost * smoothstep(LowFootLostFrom, LowFootLostWhole, away)"), "a storm near by keeps its foot");
    }

    [Test]
    public void TheCloudsOnTheLineAreTracedJustUnderItAndNoFurther()
    {
        string traced = System.IO.File.ReadAllText(System.IO.Path.Combine(Shaders(), "CloudTraced.hlsl"));
        Assert.That(traced, Does.Contain("if (underTheLine > SkyPixelSpread * (LineCloudsUnder * _CloudSparse.z + 1.0)) return float4(0.0, 0.0, 0.0, 1.0);"));
        Assert.That(traced, Does.Contain("d.y = SkyPixelSpread * 0.5 - SeaDip();"));
    }

    static string Shaders([System.Runtime.CompilerServices.CallerFilePath] string here = "") =>
        System.IO.Path.Combine(System.IO.Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts/Sky/Shaders");

    [Test]
    public void TheSeedsOwnStormsComeNearestFirstForTheNearHideTheFar()
    {
        int seen = 0;
        var pace = PaceSettings.Default;
        Vector4[] into = new Vector4[StormsAfar.Most], life = new Vector4[StormsAfar.Most];
        var systems = new WeatherCells.Systems();
        for (int seed = 1; seed <= 4; seed++)
            for (int day = 3; day < 12; day++)
            {
                WeatherCells.Now(seed, day * pace.DaySeconds, pace, Vector2.zero, systems);
                int found = StormsAfar.Find(systems, Vector2.zero, Vector2.zero, into, life);
                seen += found;
                for (int k = 0; k < found; k++)
                {
                    float away = new Vector2(into[k].x, into[k].y).magnitude;
                    Assert.That(k == 0 || new Vector2(into[k - 1].x, into[k - 1].y).magnitude <= away, Is.True, "the nearest first");
                    Assert.That(away, Is.InRange(0f, StormsAfar.Gone));
                    Assert.That(into[k].w, Is.InRange(0f, 1f));
                }
            }
        TestContext.Out?.WriteLine($"STORMS {seen} drawn far off in 36 looks");
        Assert.That(seen, Is.GreaterThan(3));
    }

    [Test]
    public void TheStormANewWorldBeginsWithIsOneOfThem()
    {
        var pace = PaceSettings.Default;
        Vector4[] into = new Vector4[StormsAfar.Most], life = new Vector4[StormsAfar.Most];
        var systems = new WeatherCells.Systems();
        for (int seed = 1; seed <= 4; seed++)
        {
            double now = 0.5 * FairStart.Seconds(pace);
            Assert.That(FairStart.Storm(seed, now, pace, WeatherCells.Steering(seed).normalized, World.HomeCentre, out var at, out _), Is.True);
            WeatherCells.Now(seed, now, pace, World.HomeCentre, systems);
            int found = StormsAfar.Find(systems, World.HomeCentre, Vector2.zero, into, life);
            int k = System.Array.FindIndex(into, 0, found, s => (new Vector2(s.x, s.y) - at).magnitude < 50f);
            Assert.That(k, Is.Not.EqualTo(-1), $"seed {seed}: left to the weather map's own ragged tower");
            Assert.That(into[k].w, Is.EqualTo(1f), "whole");
            Assert.That(life[k].y, Is.GreaterThan(0.5f), "raining");
            Assert.That(into[k].z, Is.InRange(0.4f * FairStart.StormRadius, 0.6f * FairStart.StormRadius), "about as wide as the map's tower of it");
        }
    }

    [Test]
    public void AShowerWithNoStormInItStandsAsNone()
    {
        Assert.That(StormsAfar.Stands(StormsAfar.OfCell(new WeatherCells.Cell { radius = 9000f, intensity = 0.65f, storm = 0f, fate = false })), Is.EqualTo(0f));
        Assert.That(StormsAfar.Stands(StormsAfar.OfCell(new WeatherCells.Cell { radius = 9000f, intensity = 0.65f, storm = 0f, fate = true })), Is.EqualTo(0.65f), "its tower is its sign");
    }

    [Test]
    public void AnEveningsStormOverHomeIsOneOfThem()
    {
        Vector4[] into = new Vector4[StormsAfar.Most], life = new Vector4[StormsAfar.Most];
        var systems = Held(new Vector2(30000f, 5000f), 0.8f);
        systems.home = new StormsAtHome.Now { on = true, disc = new Storms.Disc { at = new Vector2(4000f, 0f), size = 0.5f, storm = 1f, towers = 1f } };
        Assert.That(StormsAfar.Find(systems, Vector2.zero, Vector2.zero, into, life), Is.EqualTo(2));
        Assert.That(into[0].x, Is.EqualTo(4000f).Within(1f));
    }

    [Test]
    public void TheStormThatRuinsTheVillageIsSeenFromTheVillageAsSoonAsItsTowersAreASign()
    {
        Vector4[] into = new Vector4[StormsAfar.Most], life = new Vector4[StormsAfar.Most];
        var systems = new WeatherCells.Systems();
        for (int seed = 1; seed <= 4; seed++)
        {
            var pace = PaceSettings.Default;
            pace[RuiningStorm.RuinDay] = 6f;
            var village = RuiningStorm.Village(seed);
            double comes = RuiningStorm.ComesAt(RuinSign.Towers, pace), whole = RuiningStorm.ComesAt(RuinSign.Flashes, pace), wall = RuiningStorm.OverheadAt(pace);
            float was = 0f;
            for (double now = comes - 60.0; now < wall + 60.0; now += 5.0)
            {
                WeatherCells.Now(seed, pace.Weather(now), pace, village, systems);
                var at = systems.ruin.disc.at;
                int found = StormsAfar.Find(systems, village, Vector2.zero, into, life);
                int k = System.Array.FindIndex(into, 0, found, s => (new Vector2(s.x, s.y) - at).magnitude < 1f);
                float seen = k < 0 ? 0f : into[k].w;
                if (now == comes - 60.0) TestContext.Out?.WriteLine($"RUIN seed {seed}: its towers begin {(at - village).magnitude / 1000f:0.0} km off, {(wall - comes) / 60.0:0} min before its wall");
                Assert.That(Mathf.Abs(seen - was), Is.LessThan(0.15f), $"seed {seed}, {wall - now:0} s before: there at once");
                if (now >= whole && now < wall - RuiningStorm.RainFrom) Assert.That(seen, Is.GreaterThan(0.95f), $"seed {seed}, {wall - now:0} s before its wall, {(at - village).magnitude / 1000f:0} km off, {found} found");
                was = seen;
            }
            Assert.That(was, Is.EqualTo(0f), "under it the map's own rings are the storm, its still eye open");
        }
    }

    [Test]
    public void NoStormIsThereInOnePictureAndGoneInTheNextHoweverFastOneFlies()
    {
        const float speed = 1080f, step = 1f / 60f;
        var pace = PaceSettings.Default;
        Vector4[] into = new Vector4[StormsAfar.Most], life = new Vector4[StormsAfar.Most];
        var systems = new WeatherCells.Systems();
        float most = 0f;
        int swaps = 0;
        string where = "";
        for (int seed = 1; seed <= 3; seed++)
            for (int flight = 0; flight < 6; flight++)
            {
                double began = 1700 + flight * 5000;
                float turn = flight * 1.1f;
                Vector2 way = new(Mathf.Cos(turn), Mathf.Sin(turn)), from = World.HomeCentre - way * 20000f;
                WeatherCells.Now(seed, began, pace, from + way * 20000f, systems);
                var before = new System.Collections.Generic.Dictionary<Vector3, float>();
                for (int f = 0; f < 60 * 40; f++)
                {
                    var eye = from + way * (speed * step * f);
                    int found = StormsAfar.Find(systems, eye, Vector2.zero, into, life);
                    var now = new System.Collections.Generic.Dictionary<Vector3, float>();
                    for (int k = 0; k < found; k++) now[new Vector3(into[k].x, into[k].z, into[k].y)] = into[k].w;
                    if (f > 0)
                        foreach (var at in System.Linq.Enumerable.Union(before.Keys, now.Keys))
                        {
                            before.TryGetValue(at, out float was);
                            now.TryGetValue(at, out float isNow);
                            if (before.ContainsKey(at) != now.ContainsKey(at)) swaps++;
                            if (Mathf.Abs(isNow - was) <= most) continue;
                            most = Mathf.Abs(isNow - was);
                            where = $"seed {seed} flight {flight} at {f * step:0.0} s, {(new Vector2(at.x, at.z) - eye).magnitude / 1000f:0} km off, {at.y:0} m wide: {was:0.00} to {isNow:0.00}";
                        }
                    before = now;
                }
            }
        TestContext.Out?.WriteLine($"STORMS {swaps} come and gone in 18 flights of 40 s, the greatest step a picture {most:0.000} ({where})");
        Assert.That(swaps, Is.GreaterThan(3), "the flights are where storms come and go");
        Assert.That(most, Is.LessThan(0.05f), where);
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

    [Test]
    public void AStormBuildingStandsBeforeItRainsAndAFadingOneKeepsItsIce()
    {
        Storms.Disc building = new() { size = 0.7f, towers = 0.4f }, raining = new() { size = 0.7f, towers = 1f, storm = 1f }, fading = new() { size = 0.7f, towers = 1f, storm = 0.2f };
        Assert.That(StormsAfar.Stands(building), Is.GreaterThan(StormsAfar.LeastStorm), "its towers are its sign");
        Assert.That(StormsAfar.Life(building).x, Is.LessThan(StormsAfar.Life(raining).x), "it is not grown");
        Assert.That(StormsAfar.Life(building).y, Is.EqualTo(0f), "no rain yet");
        Assert.That(StormsAfar.Life(building).z, Is.EqualTo(0f), "no ice yet");
        Assert.That(StormsAfar.Life(fading).z, Is.EqualTo(1f));
        Assert.That(StormsAfar.Life(fading).y, Is.LessThan(0.3f));
        Assert.That(StormsAfar.Stands(new Storms.Disc { size = 0.2f, towers = 1f }), Is.EqualTo(0f), "a shower has no tower for a sign");
    }

    static string Shader(string file = "StormAfar.hlsl", [System.Runtime.CompilerServices.CallerFilePath] string here = "") =>
        System.IO.File.ReadAllText(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts/Sky/Shaders", file));

    static float Given(string shader, string name) => float.Parse(System.Text.RegularExpressions.Regex.Match(shader, $@"\b{name} = ([0-9.]+)").Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);

    [Test]
    public void TheStormThatRuinsTheVillageStandsLargerAmongThemTillItIsNear()
    {
        Vector4[] into = new Vector4[StormsAfar.Most], life = new Vector4[StormsAfar.Most];
        var systems = new WeatherCells.Systems();
        WeatherCells.Hold(1, Vector2.zero, new WeatherCells.Local { humidity = 0.3f }, systems);
        systems.ruin = new RuiningStorm.Now { on = true, shape = StormShape.Default, disc = new Storms.Disc { at = new Vector2(30000f, 0f), size = RuiningStorm.Size, storm = 1f, towers = 1f } };
        float its = StormsAfar.CloudWider * Storms.MostRadius;
        Assert.That(StormsAfar.Find(systems, Vector2.zero, Vector2.zero, into, life), Is.EqualTo(1), "never left out, whatever the sea's switch says");
        Assert.That(into[0].z, Is.EqualTo(its).Within(1f), "with the switch off in its own size");
        Assert.That(StormsAfar.Find(systems, Vector2.zero, Vector2.zero, into, life, ruinLarger: true), Is.EqualTo(1));
        Assert.That(into[0].z, Is.GreaterThan(1.3f * its));
        Assert.That(into[0].w, Is.EqualTo(1f));
        Assert.That(StormsAfar.RuinWide(16000f), Is.InRange(1.1f, 1.25f));
        systems.ruin.disc.at = new Vector2(12000f, 0f);
        Assert.That(StormsAfar.Find(systems, Vector2.zero, Vector2.zero, into, life, ruinLarger: true), Is.EqualTo(1), "its wall is still ten minutes off");
        Assert.That(into[0].z, Is.EqualTo(its).Within(1f), "no body reaches out over whoever waits before its wall");
        systems.ruin.disc.at = new Vector2(8000f, 0f);
        Assert.That(StormsAfar.Find(systems, Vector2.zero, Vector2.zero, into, life, ruinLarger: true), Is.EqualTo(0), "its own wall and eye near by");
    }

    [Test]
    public void TheMarchIsWholeBeforeTheShapeGoesAndTheShapeIsThereBeforeTheMarchThins()
    {
        string shader = Shader();
        Assert.That(System.Text.RegularExpressions.Regex.Match(Shader("StormShade.hlsl"), @"_StormAfar\[(\d+)\]").Groups[1].Value, Is.EqualTo(StormsAfar.Most.ToString()), "room for as many as are handed over");
        Assert.That(Given(shader, "AfarWhole"), Is.LessThanOrEqualTo(Given(shader, "AfarMarchGoes")), "coming nearer the shape stays till the march is whole");
        Assert.That(Given(shader, "AfarMarchGone") - Given(shader, "AfarMarchGoes"), Is.GreaterThanOrEqualTo(4000f), "over kilometres, not at once");
    }

    [Test]
    public void AStormKeepsItsOwnShapeAsAnotherComesNearerThanIt()
    {
        var systems = Held(new Vector2(30000f, 0f), 0.8f);
        systems.home.on = true;
        systems.home.disc = new Storms.Disc { at = new Vector2(-30000f, 0f), size = 0.6f, storm = 1f, towers = 1f, key = 41 };
        Vector4[] into = new Vector4[StormsAfar.Most], life = new Vector4[StormsAfar.Most];
        float Shape(Vector2 eye, bool east)
        {
            int many = StormsAfar.Find(systems, eye, Vector2.zero, into, life);
            Assert.That(many, Is.EqualTo(2));
            for (int k = 0; k < many; k++)
                if (into[k].x > 0f == east) return life[k].w;
            return float.NaN;
        }
        Vector2 toEast = new(5000f, 0f), toWest = new(-5000f, 0f);
        Assert.That(Shape(toEast, true), Is.EqualTo(Shape(toWest, true)));
        Assert.That(Shape(toEast, false), Is.EqualTo(Shape(toWest, false)));
        Assert.That(Shape(toEast, false), Is.Not.EqualTo(Shape(toEast, true)), "each has its own");
        string shader = System.IO.File.ReadAllText(System.IO.Path.Combine(Shaders(), "StormAfarShape.hlsl"));
        Assert.That(shader, Does.Contain("s.slice = _StormAfarLife[k].w;"), "and the shader makes it from that");
    }
}
