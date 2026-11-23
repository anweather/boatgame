using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

// The numbers the sky's shaders and the far haze share (F25, D20, unity/docs/sky-and-light.md "The far haze"): each typed once, here. FarHaze reads them as they are; the shaders read Shaders/SkySums.hlsl, which is made from this table (Hlsl) and never edited by hand (SkySumsTests fails when it is out of date; BOAT_WRITE_SKY_SUMS=1 writes it again).
public static class SkySums
{
    public const int FarHazeWays = 128, AirSteps = 24, DeckSamples = 6, DeckNearSamples = 3;
    public const float EyeKmLeast = 0.001f, GreyLeast = 1e-6f;
    public const float DeckFull = 0.3f, UnderDeckLight = 0.12f, DeckReach = 25000f, DeckFirst = 1500f, DeckHazeDepth = 0.04f, DeckBaseFade = 400f, DeckBelowLeast = 0.15f;
    public const float DryDeckHaze = 0.12f, WetDeckHazeFull = 0.3f, MurkShieldFull = 0.6f, MurkDepth = 0.4f, LowestRise = 0.02f, HazeRise = 0.005f;
    public const float SunLowFrom = 0.1f, GloomDims = 0.55f, GloomOvercast = 0.6f, GloomRainSheet = 0.8f, GloomStratus = 0.7f;
    public static readonly Vector3 LowSunWarmth = new(1f, 0.62f, 0.36f), DeckGreyTint = new(0.94f, 1f, 1.08f), Luminance709 = new(0.2126f, 0.7152f, 0.0722f);

    public static float Gloom(float dark, float overcast, float rainSheet, float stratus) =>
        Mathf.Max(Mathf.Max(dark, overcast * GloomOvercast), Mathf.Max(rainSheet * GloomRainSheet, stratus * GloomStratus));

    public const string HlslFile = "unity/Assets/Boat/Shaders/SkySums.hlsl";

    public static string Hlsl()
    {
        var text = new StringBuilder();
        text.Append("// The numbers the sky's shaders and the far haze share, made from Scripts/Sea/SkySums.cs (F25): never edited by hand; SkySumsTests fails when it is out of date, BOAT_WRITE_SKY_SUMS=1 dotnet test core --filter SkySumsTests writes it again.\n");
        text.Append("#ifndef BOAT_SKY_SUMS\n#define BOAT_SKY_SUMS\n\n");
        foreach (var f in typeof(SkySums).GetFields(BindingFlags.Public | BindingFlags.Static).Where(f => f.Name != nameof(HlslFile)))
        {
            object v = f.GetValue(null);
            string line = v switch
            {
                int i => $"static const int {f.Name} = {i.ToString(CultureInfo.InvariantCulture)};",
                float x => $"static const float {f.Name} = {Number(x)};",
                Vector3 c => $"static const float3 {f.Name} = float3({Number(c.x)}, {Number(c.y)}, {Number(c.z)});",
                _ => null,
            };
            if (line != null) text.Append(line).Append('\n');
        }
        text.Append("\n#endif\n");
        return text.ToString();
    }

    static string Number(float x)
    {
        string s = x.ToString("R", CultureInfo.InvariantCulture);
        return s.Contains('.') || s.Contains('E') ? s : s + ".0";
    }
}
