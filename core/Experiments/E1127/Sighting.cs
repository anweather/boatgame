// Whether a piece of litter shows from a deck (E1127): the core's own sea (SeaWaves) hides it behind nearer crests, the sea falls away with the drawn world's radius, the air (Air.Seen, clear or the haze before a fog) fades it, and a screen pixel of a 60 degree view sets how small a mark can be; all sampled at seeded times and bearings.
using UnityEngine;

public sealed class Sighting
{
    public const float Pixel = 60f * Mathf.Deg2Rad / 1080f, WidthPixels = 2f, Noticed = 0.1f, Mean = 2f / Mathf.PI;
    public static readonly float[] Distances = { 10f, 25f, 50f, 75f, 100f, 150f, 200f, 300f, 400f, 500f, 700f, 1000f, 1500f };

    public readonly float eye, strength;
    public readonly int samples;
    public readonly float[][] hidden;
    public static float Radius => WorldShapes.NewGameKm * 1000f;

    public static float Drop(float x) => x * x / (2f * Radius);

    public Sighting(int seed, float strength, float eye, int samples)
    {
        this.eye = eye;
        this.strength = strength;
        this.samples = samples;
        hidden = new float[Distances.Length][];
        for (int i = 0; i < Distances.Length; i++) hidden[i] = new float[samples];
        var waves = Sea(seed, strength);
        for (int s = 0; s < samples; s++)
        {
            double t = 600.0 + s * 13.37;
            waves.Advance(t);
            var from = new Vector2(Seeded.Unit(seed, 1127, s, 10) * 2000f, Seeded.Unit(seed, 1127, s, 11) * 2000f);
            var way = IslandPlan.Compass(Seeded.Unit(seed, 1127, s, 12) * 360f);
            for (int i = 0; i < Distances.Length; i++) hidden[i][s] = Hidden(waves, from, way, Distances[i], eye);
        }
    }

    public static SeaWaves Sea(int seed, float strength)
    {
        var waves = new SeaWaves();
        waves.Build(seed, SeaWeather.OfWind(strength));
        return waves;
    }

    public static float Height(SeaWaves waves, Vector2 at) => waves.Sample(at, 1).height;

    public static float Hidden(SeaWaves waves, Vector2 from, Vector2 way, float d, float eye)
    {
        float eyeZ = Height(waves, from) + eye;
        float baseZ = Height(waves, from + way * d) - Drop(d);
        float need = float.NegativeInfinity;
        for (float x = 2f; x < d - 0.4f; x += x > d - 12f ? 0.4f : 1f)
        {
            float z = Height(waves, from + way * x) - Drop(x);
            float s = x / d;
            need = Mathf.Max(need, eyeZ + (z - eyeZ) / s);
        }
        return Mathf.Max(0f, need - baseZ);
    }

    public static Air Clear() => Air.Of(Air.Clear, 0f, 0f, 0.5f, 0f, 0f, 0f, 0f, Color.white);

    public static Air Haze(float see)
    {
        float thick = Mathf.Clamp(PaceSettings.Default[Fog.FogSee], 1f, Fog.Clear);
        float share = Mathf.Clamp01(Mathf.Log(Fog.Clear / Mathf.Clamp(see, thick, Fog.Clear)) / Mathf.Log(Fog.Clear / thick));
        float look = Mathf.Pow(share, WeatherHereNow.FogShapeOfLook);
        float seen = Fog.DrawnSee(look, WeatherHereNow.FogTold / Air.Clear, thick);
        float density = look > 0f ? WeatherHereNow.FogTold / seen : 0f;
        return Air.Of(Air.Clear, 0f, 0f, 0.5f, density, look, 0f, 0f, Color.white);
    }

    public static float Contrast(LitterKind k, float length, float d, float showing, Air air)
    {
        float wide = (length + k.width) * Mean / d / Pixel;
        float tall = showing / d / Pixel;
        return k.contrast * air.Seen(d) * Mathf.Min(1f, tall) * Mathf.Min(1f, wide / WidthPixels);
    }

    public float Glimpse(LitterKind k, float length, int di, Air air, float noticed = Noticed)
    {
        float d = Distances[di];
        int seen = 0;
        foreach (var h in hidden[di])
        {
            float showing = k.top - h;
            if (showing > 0f && Contrast(k, length, d, showing, air) >= noticed) seen++;
        }
        return seen / (float)samples;
    }

    public static float GlimpseAt(float d, float[] table)
    {
        if (d <= Distances[0]) return table[0];
        for (int i = 1; i < Distances.Length; i++)
            if (d <= Distances[i]) return Mathf.Lerp(table[i - 1], table[i], (d - Distances[i - 1]) / (Distances[i] - Distances[i - 1]));
        return 0f;
    }

    public float[] Table(LitterKind k, float length, Air air, float noticed = Noticed)
    {
        var t = new float[Distances.Length];
        for (int i = 0; i < Distances.Length; i++) t[i] = Glimpse(k, length, i, air, noticed);
        return t;
    }

    public static float Reach(float[] table, float least = 0.1f)
    {
        float r = 0f;
        for (int i = 0; i < Distances.Length; i++)
            if (table[i] >= least) r = Distances[i];
            else if (i > 0 && table[i - 1] >= least) r = Mathf.Lerp(Distances[i - 1], Distances[i], (table[i - 1] - least) / Mathf.Max(table[i - 1] - table[i], 1e-6f));
        return r;
    }

    public float FreeShare(int di, float top)
    {
        int n = 0;
        foreach (var h in hidden[di]) if (h < top) n++;
        return n / (float)samples;
    }
}
