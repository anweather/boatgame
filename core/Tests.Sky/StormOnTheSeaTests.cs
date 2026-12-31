using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

// The storms the sea is told of (StormOnTheSea, #1725): the weather's own blows and none of another making, so the dark line on the water lies where the wind begins; the nearest first; nothing told, and nothing compiled in, with no storm about; and the shaders' share said as GustFront says it.
public class StormOnTheSeaTests
{
    static GustFront.Blow Blow(float x, float size, float gale = 1f, float ran = 1e9f) => new()
    {
        at = new Vector2(x, 0f), way = new Vector2(-1f, 0f), moves = 1f, radius = Storms.Radius(size), lead = 600f, size = size, gale = gale, ran = ran,
    };

    static (int found, Vector4[] at, Vector4[] way, Vector4[] force) Told(params GustFront.Blow[] blows)
    {
        Vector4[] at = new Vector4[StormOnTheSea.Most], way = new Vector4[StormOnTheSea.Most], force = new Vector4[StormOnTheSea.Most];
        int found = StormOnTheSea.Blows(new WeatherCells.Systems { blows = blows, blowCount = blows.Length }, Vector2.zero, new Vector2(100f, 0f), at, way, force);
        return (found, at, way, force);
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    static float ShaderShare(Vector4 at, Vector4 way, Vector4 force, Vector2 place)
    {
        var n = StormOnTheSea.Numbers;
        var off = place - new Vector2(at.x, at.y);
        float d = off.magnitude, edge = at.z + at.w * Mathf.Lerp(1f, S(-0.2f, 0.5f, Vector2.Dot(off / Mathf.Max(d, 1f), new Vector2(way.x, way.y))), way.z), within = edge - d;
        return force.x * S(0f, n.z, force.y - n.y * d / edge) * S(0f, n.x, within);
    }

    [Test]
    public void TheWaterIsRoughWhereTheWindBlowsAndNowhereElse()
    {
        foreach (float ran in new[] { 25f, 45f, 70f, 1e9f })
        {
            var b = Blow(9000f, 0.9f, 0.8f, ran);
            var t = Told(b);
            for (float a = 0f; a < 6.28f; a += 0.3f)
                for (float d = 50f; d < b.radius + 900f; d += 90f)
                {
                    var place = b.at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * d;
                    Assert.That(ShaderShare(t.at[0], t.way[0], t.force[0], place - new Vector2(100f, 0f)), Is.EqualTo(GustFront.Share(b, place, out _, out _)).Within(2e-3f), $"{ran} s, {place}");
                }
            Assert.That(t.way[0].w, Is.EqualTo(WeatherHere.StormSeaWind(0.9f)));
        }
    }

    [Test]
    public void TheNearestStandFirstAndTheFarAreLeftOut()
    {
        var t = Told(Blow(30000f, 0.5f), Blow(12000f, 0.5f), Blow(90000f, 1f), Blow(20000f, 0.5f), Blow(25000f, 0.5f), Blow(8000f, 0.5f), Blow(9000f, 0.5f, 0f));
        Assert.That(t.found, Is.EqualTo(StormOnTheSea.Most));
        Assert.That(new[] { t.at[0].x, t.at[1].x, t.at[2].x, t.at[3].x }, Is.EqualTo(new[] { 7900f, 11900f, 19900f, 24900f }));
        Assert.That(Told().found, Is.Zero);
        Assert.That(Told().at[0], Is.EqualTo(Vector4.zero));
    }

    [Test]
    public void NothingIsCompiledInWithNoStormAboutOrTheSwitchOff()
    {
        var storms = new Vector4[StormsAfar.Most];
        Assert.That(StormOnTheSea.Shows(true, storms, 0, 0, Vector2.zero), Is.False);
        storms[0] = new Vector4(70000f, 0f, 5000f, 1f);
        Assert.That(StormOnTheSea.Shows(true, storms, 1, 0, Vector2.zero), Is.False, "too far for anything on the water");
        storms[0] = new Vector4(20000f, 0f, 5000f, 1f);
        Assert.That(StormOnTheSea.Shows(true, storms, 1, 0, Vector2.zero), Is.True);
        Assert.That(StormOnTheSea.Shows(false, storms, 1, 1, Vector2.zero), Is.False);
    }

    static string Script(string at)
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (!Directory.Exists(Path.Combine(folder, "unity/Assets"))) folder = Path.GetDirectoryName(folder);
        return File.ReadAllText(Path.Combine(folder, "unity/Assets/Boat/Scripts", at));
    }

    [Test]
    public void TheShadersSayTheWeathersShareAndNothingWithoutTheirWord()
    {
        string sea = Script("Sea/Shaders/SeaStorm.hlsl"), sky = Script("Sky/Shaders/StormWayOut.hlsl"), front = Script("Sky/GustFront.cs");
        Assert.That(front, Does.Contain("S(-0.2f, 0.5f,"));
        Assert.That(sea, Does.Contain("smoothstep(-0.2, 0.5, dot(off / max(d, 1.0), way.xy))"));
        Assert.That(sea, Does.Contain($"_SeaBlow[{StormOnTheSea.Most}]"));
        Assert.That(Script("Sea/Shaders/Sea.shader"), Does.Match(@"#else\s+StormSea storm = NoStorm\(\);\s+#endif"));
        foreach (Match m in Regex.Matches(sky.Substring(sky.IndexOf("#else")), @"\{([^}]*)\}")) Assert.That(m.Groups[1].Value.Trim(), Does.Match(@"^return [01]\.0;$"));
        Assert.That(Script("Sky/LooksCompiled.cs"), Does.Contain("SetKeyword(SeaMet, Any(Word.Whale | Word.Legend | Word.Storm | Word.Squall | Word.Milk | Word.RunOff | Word.Walls | Word.Stream | Word.Dirt))"));
    }
}
