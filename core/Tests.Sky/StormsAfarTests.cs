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
        systems.ruin = new RuiningStorm.Now { on = true, disc = new Storms.Disc { at = new Vector2(30000f, 0f), size = RuiningStorm.Size, storm = 1f, towers = 1f } };
        Assert.That(StormsAfar.Find(systems, Vector2.zero, Vector2.zero, into, life), Is.EqualTo(0), "with the switch off as it was");
        Assert.That(StormsAfar.Find(systems, Vector2.zero, Vector2.zero, into, life, ruinToo: true), Is.EqualTo(1));
        Assert.That(into[0].z, Is.GreaterThan(1.3f * StormsAfar.CloudWider * Storms.MostRadius));
        Assert.That(into[0].w, Is.EqualTo(1f));
        Assert.That(StormsAfar.RuinWhole(16000f), Is.InRange(0.3f, 0.7f));
        systems.ruin.disc.at = new Vector2(12000f, 0f);
        Assert.That(StormsAfar.Find(systems, Vector2.zero, Vector2.zero, into, life, ruinToo: true), Is.EqualTo(0), "its own wall and eye near by");
    }

    [Test]
    public void TheMarchIsWholeBeforeTheShapeGoesAndTheShapeIsThereBeforeTheMarchThins()
    {
        string shader = Shader();
        Assert.That(System.Text.RegularExpressions.Regex.Match(Shader("StormShade.hlsl"), @"_StormAfar\[(\d+)\]").Groups[1].Value, Is.EqualTo(StormsAfar.Most.ToString()), "room for as many as are handed over");
        Assert.That(Given(shader, "AfarWhole"), Is.LessThanOrEqualTo(Given(shader, "AfarMarchGoes")), "coming nearer the shape stays till the march is whole");
        Assert.That(Given(shader, "AfarMarchGone") - Given(shader, "AfarMarchGoes"), Is.GreaterThanOrEqualTo(4000f), "over kilometres, not at once");
    }
}
