// The line where the sea meets the sky (SeaLine.hlsl, 687): how far the sea pales before it, by the shader's own numbers, is hardly at all on a clear evening, a little by day, most in damp or thick air, and never in a jump; the mesh reaches past the line of an eye 2 km up, for as many rows as it had, and its outline stays within a fifth of a dot of the bent world's own line; the last dot is asked of the screen and only near the line.
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class SeaLineTests
{
    const float Fine = 0.5f, FineHalf = 48f, Growth = 1.07f;

    static string Shader(string name, [System.Runtime.CompilerServices.CallerFilePath] string here = "") =>
        File.ReadAllText(Path.Combine(Path.GetDirectoryName(here)!, "../../unity/Assets/Boat/Scripts/Sea/Shaders", name));

    static float Said(string number) => float.Parse(Regex.Match(Shader("SeaLine.hlsl"), $@"\b{number} = ([\d.]+)").Groups[1].Value, CultureInfo.InvariantCulture);

    static float Eased(float from, float to, float x)
    {
        float t = Mathf.Clamp01((x - from) / (to - from));
        return t * t * (3f - 2f * t);
    }

    static float Hair(Vector4 air, float sunUp, float night)
    {
        float clear = Said("LineClearReach"), damp = Mathf.Clamp01((clear - 1f / air.x) / (clear - Said("LineDampReach")));
        float hazed = Mathf.Max(Eased(Said("LineDampFrom"), Said("LineDampWhole"), damp), Eased(Said("LineThickFrom"), Said("LineThickWhole"), air.y));
        return Said("LineHairMost") * Mathf.Max(hazed, Said("LineHairByDay") * Eased(Said("LineDayFrom"), Said("LineDayWhole"), sunUp) * (1f - night));
    }

    static Vector4 AirIn(float humidity, float dark = 0f) => Air.Of(Air.Clear, dark, 0f, humidity, 0f, 0f, 0f, 0f, Color.white).Shaders;

    [Test, Category("Smoke")]
    public void AClearEveningsLineIsSharpAndDampAirPalesIt()
    {
        Assert.That(Said("LineClearReach"), Is.EqualTo(Air.ClearReach));
        Assert.That(Said("LineDampReach"), Is.EqualTo(Air.DampReach));
        float evening = Hair(AirIn(0.4f), 0.03f, 0f), noon = Hair(AirIn(0.4f), 0.9f, 0f), damp = Hair(AirIn(0.9f), 0.03f, 0f), thick = Hair(AirIn(0.4f, 1f), 0.9f, 0f), night = Hair(AirIn(0.3f), 0.9f, 1f);
        TestContext.Out?.WriteLine($"a clear evening {evening:0.00}, a fair noon {noon:0.00}, damp air {damp:0.00}, thick weather {thick:0.00}, a clear night {night:0.00}");
        Assert.That(evening, Is.LessThan(0.1f));
        Assert.That(night, Is.LessThan(0.05f));
        Assert.That(noon, Is.InRange(0.3f, 0.6f));
        Assert.That(damp, Is.GreaterThan(0.75f));
        Assert.That(thick, Is.GreaterThan(noon));
    }

    [Test]
    public void ItNeverJumpsAsTheAirOrTheHourTurns()
    {
        for (float x = 0f; x < 1f; x += 0.01f)
        {
            Assert.That(Mathf.Abs(Hair(AirIn(x + 0.01f), 0.03f, 0f) - Hair(AirIn(x), 0.03f, 0f)), Is.LessThan(0.04f), $"humidity {x:0.00}");
            Assert.That(Mathf.Abs(Hair(AirIn(0.4f), x + 0.01f, 0f) - Hair(AirIn(0.4f), x, 0f)), Is.LessThan(0.03f), $"the sun at {x:0.00}");
        }
    }

    [Test]
    public void TheMeshReachesTheLineFromTwoKilometresUpForAsManyRows()
    {
        var shape = WorldShapes.Of(2000f);
        float reach = SeaRings.ReachFor(shape);
        Assert.That(reach, Is.GreaterThan(shape.Horizon(2000f)));
        int now = SeaRings.Stops(Fine, FineHalf, reach, Growth, 0f).Count;
        TestContext.Out?.WriteLine($"{now} rows, 427 before");
        Assert.That(now, Is.LessThanOrEqualTo(429));
    }

    [TestCase(1.6f)]
    [TestCase(14.9f)]
    [TestCase(60f)]
    [TestCase(250f)]
    [TestCase(1000f)]
    [TestCase(2000f)]
    public void ItsOutlineStaysOnTheBentWorldsLine(float eye)
    {
        const float dot = 2f * 0.57735f / 720f;
        var shape = WorldShapes.Of(2000f);
        var stops = SeaRings.Stops(Fine, FineHalf, SeaRings.ReachFor(shape), Growth, SeaRings.HeightStep(eye));
        float dip = Mathf.Sqrt(2f * eye * shape.ForShaders.x), worst = 0f;
        for (float turn = 0f; turn < 45f; turn += 1.7f)
        {
            float s = Mathf.Sin(turn * Mathf.Deg2Rad), c = Mathf.Cos(turn * Mathf.Deg2Rad), highest = -1f, last = 0f, lastDown = 0f;
            foreach (float z in stops)
            {
                float r = z / c;
                if (r < 100f) continue;
                float across = r * s;
                int k = stops.FindIndex(x => x >= across);
                if (k < 1) break;
                float share = (across - stops[k - 1]) / (stops[k] - stops[k - 1]);
                float down = Mathf.Lerp(shape.Drop(Mathf.Sqrt(stops[k - 1] * stops[k - 1] + z * z), 0f), shape.Drop(Mathf.Sqrt(stops[k] * stops[k] + z * z), 0f), share) + eye;
                highest = Mathf.Max(highest, -down / r);
                (last, lastDown) = (r, down);
            }
            Assert.That(last, Is.GreaterThan(shape.Horizon(eye)));
            Assert.That(lastDown, Is.GreaterThan(0f));
            worst = Mathf.Max(worst, Mathf.Abs(highest + dip) / dot);
        }
        TestContext.Out?.WriteLine($"{eye} m: {worst:0.000} dots off at the most");
        Assert.That(worst * dot, Is.LessThan(Said("LineLift")), "the farthest water is drawn high enough that no dot under the line is missed");
    }

    [Test]
    public void OnlyWaterByTheLineAsksTheScreen()
    {
        string line = Shader("SeaLine.hlsl"), sea = Shader("Sea.shader");
        Assert.That(line, Does.Contain("[branch] if (down < asks)"));
        Assert.That(line, Does.Contain("(eye + WorldDrop(seenFrom)) / seenFrom - dip"), "a crest close by that stands over the line is not taken for the line");
        Assert.That(sea, Does.Contain("float3 byTheLine = SeaByTheLine(p, v.y, input.water.w, input.skyUp.w);"));
        Assert.That(line, Does.Not.Contain("HazeBehind("), "a second asking of the haze doubled the older compiler's time");
        Assert.That(sea, Does.Contain("drawn = SeaMeetsTheSky(drawn, byTheLine, v.y, screen);"));
    }
}
