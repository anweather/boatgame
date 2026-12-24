using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The weather held by hand in a bench's picture, written as the golden views' file writes it: a kind of sky everywhere (humidity=, overcast=, mid=...), laid in patches as Sky.ForcedAt lays it, or a storm (storm=<km>@<bearing>:<size>) over a background, as ViewTaker holds one; nothing written is the seed's own weather. The patches' noise stands in for Unity's Mathf.PerlinNoise, which is not published: Perlin's own improved noise in two of its dimensions, scaled as Unity's is found to be.
public sealed class HeldWeather
{
    const float BackgroundHumidity = 0.4f;

    readonly Dictionary<string, float> sky = new();
    bool storm, ruins;
    float stormKm, stormBearing, stormSize, stormRains = 1f, stormTowers = 1f;

    public float? Wind { get; private set; }

    public bool IsStorm => storm;

    public WeatherCells.Local? Everywhere => storm || sky.Count == 0 ? null : Local(0f);

    public static HeldWeather Read(string text)
    {
        var held = new HeldWeather();
        foreach (var part in text.Split(',', System.StringSplitOptions.RemoveEmptyEntries))
        {
            int equals = part.IndexOf('=');
            if (equals < 0) throw new System.FormatException($"the weather is name=value, with commas: {part}");
            string name = part.Substring(0, equals), value = part.Substring(equals + 1);
            if (name == "loose") continue;
            if (name == "wind") held.Wind = Number(value);
            else if (name == "ruin")
            {
                held.storm = held.ruins = true;
                held.stormKm = Number(value.Substring(0, value.IndexOf('@')));
                held.stormBearing = Number(value.Substring(value.IndexOf('@') + 1));
            }
            else if (name == "storm" && !float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
            {
                int at = value.IndexOf('@'), colon = value.IndexOf(':');
                if (at < 0 || colon < at) throw new System.FormatException($"storm=<km>@<bearing>:<size>: {value}");
                held.storm = true;
                held.stormKm = Number(value.Substring(0, at));
                held.stormBearing = Number(value.Substring(at + 1, colon - at - 1));
                var life = value.Substring(colon + 1).Split(':');
                held.stormSize = Number(life[0]);
                if (life.Length > 1) held.stormRains = Number(life[1]);
                if (life.Length > 2) held.stormTowers = Number(life[2]);
            }
            else
            {
                if (typeof(WeatherCells.Local).GetField(name) == null) throw new System.FormatException($"no part of the sky's weather is named {name}");
                held.sky[name] = Number(value);
            }
        }
        return held;
    }

    public void Now(int seed, double weather, PaceSettings pace, Vector2 eye, WeatherCells.Systems into) => Now(seed, weather, pace, eye, eye, into);

    public void Now(int seed, double weather, PaceSettings pace, Vector2 at, Vector2 eye, WeatherCells.Systems into)
    {
        if (storm) StormOver(seed, eye)(at, into);
        else WeatherCells.Now(seed, weather, pace, at, into);
        if (Everywhere != null) into.weatherTime = double.NaN;
    }

    public System.Action<Vector2, WeatherCells.Systems> StormOver(int seed, Vector2 eye)
    {
        if (!storm) return null;
        float b = stormBearing * Mathf.Deg2Rad;
        var from = eye + new Vector2(Mathf.Sin(b), Mathf.Cos(b)) * (stormKm * 1000f);
        return (_, into) =>
        {
            WeatherCells.Hold(seed, eye, Local(BackgroundHumidity), into);
            if (ruins)
            {
                var way = (eye - from).normalized;
                into.ruin = new RuiningStorm.Now
                {
                    on = true, way = way, shape = RuiningStorm.ShapeOf(PaceSettings.Default),
                    disc = new Storms.Disc { at = from, from = from - way, to = from + way, size = RuiningStorm.Size, storm = 1f, cirrus = 1f, high = 1f, mid = 1f, towers = 1f },
                };
                return;
            }
            Storms.Hold(seed, from, stormSize, into, true);
            for (int i = 0; i < into.sites.Length; i++)
            {
                into.sites[i].storm *= stormRains;
                into.sites[i].towers *= stormTowers;
            }
        };
    }

    WeatherCells.Local Local(float humidityIfNone)
    {
        object local = new WeatherCells.Local();
        if (sky.Count == 0) typeof(WeatherCells.Local).GetField("humidity").SetValue(local, humidityIfNone);
        foreach (var part in sky) typeof(WeatherCells.Local).GetField(part.Key).SetValue(local, part.Value);
        return (WeatherCells.Local)local;
    }

    static float Number(string s) => float.Parse(s, CultureInfo.InvariantCulture);

    public static WeatherCells.Local InPatches(WeatherCells.Local held, Vector2 xz, int seed) =>
        WeatherHere.ForcedAt(held, xz, seed, Noise(WeatherHere.ForcedRentX(xz, seed), WeatherHere.ForcedRentY(xz)));

    static readonly byte[] Order =
    {
        151, 160, 137, 91, 90, 15, 131, 13, 201, 95, 96, 53, 194, 233, 7, 225, 140, 36, 103, 30, 69, 142, 8, 99, 37, 240, 21, 10, 23,
        190, 6, 148, 247, 120, 234, 75, 0, 26, 197, 62, 94, 252, 219, 203, 117, 35, 11, 32, 57, 177, 33, 88, 237, 149, 56, 87, 174, 20, 125, 136, 171, 168, 68, 175,
        74, 165, 71, 134, 139, 48, 27, 166, 77, 146, 158, 231, 83, 111, 229, 122, 60, 211, 133, 230, 220, 105, 92, 41, 55, 46, 245, 40, 244, 102, 143, 54, 65, 25, 63, 161,
        1, 216, 80, 73, 209, 76, 132, 187, 208, 89, 18, 169, 200, 196, 135, 130, 116, 188, 159, 86, 164, 100, 109, 198, 173, 186, 3, 64, 52, 217, 226, 250, 124, 123, 5,
        202, 38, 147, 118, 126, 255, 82, 85, 212, 207, 206, 59, 227, 47, 16, 58, 17, 182, 189, 28, 42, 223, 183, 170, 213, 119, 248, 152, 2, 44, 154, 163, 70, 221,
        153, 101, 155, 167, 43, 172, 9, 129, 22, 39, 253, 19, 98, 108, 110, 79, 113, 224, 232, 178, 185, 112, 104, 218, 246, 97, 228, 251, 34, 242, 193, 238, 210,
        144, 12, 191, 179, 162, 241, 81, 51, 145, 235, 249, 14, 239, 107, 49, 192, 214, 31, 181, 199, 106, 157, 184, 84, 204, 176, 115, 121, 50, 45, 127, 4, 150, 254,
        138, 236, 205, 93, 222, 114, 67, 29, 24, 72, 243, 141, 128, 195, 78, 66, 215, 61, 156, 180,
    };

    const float UnityLowest = 0.69f, UnitySpan = 1.483f;

    public static float Noise(float x, float y)
    {
        int xi = Mathf.FloorToInt(x), yi = Mathf.FloorToInt(y);
        float fx = x - xi, fy = y - yi, u = Eased(fx), v = Eased(fy);
        int a = At(xi & 255) + (yi & 255), b = At((xi + 1) & 255) + (yi & 255);
        float low = Mathf.Lerp(Slope(At(At(a)), fx, fy), Slope(At(At(b)), fx - 1f, fy), u);
        float high = Mathf.Lerp(Slope(At(At(a + 1)), fx, fy - 1f), Slope(At(At(b + 1)), fx - 1f, fy - 1f), u);
        return (Mathf.Lerp(low, high, v) + UnityLowest) / UnitySpan;
    }

    static int At(int i) => Order[i & 255];

    static float Eased(float t) => t * t * t * (t * (t * 6f - 15f) + 10f);

    static float Slope(int hash, float x, float y)
    {
        int h = hash & 15;
        float u = h < 8 ? x : y, v = h < 4 ? y : h == 12 || h == 14 ? x : 0f;
        return ((h & 1) == 0 ? u : -u) + ((h & 2) == 0 ? v : -v);
    }
}
