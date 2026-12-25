// Whether a flat piece on the sea shows from an eye (E1324, after E1127's Sighting): the core's own sea (SeaWaves) at a wind level, marched out along seeded lines at seeded times, gives how high a thing must stand at each metre out to clear the nearer crests, the sea falling away with the drawn world's radius; a piece shows when some part of its length along the line stands clear, and is noticed in a glance when its mark's contrast reaches E1127's line.
using UnityEngine;

public sealed class Sightline
{
    public const float Pixel = 60f * Mathf.Deg2Rad / 1080f, WidthPixels = 2f, NoticedAt = 0.1f;
    public const int Far = 3000, Lines = 64;

    public readonly float eye, level, waveHeight;
    readonly float[][] hidden;

    public static float Radius => WorldShapes.NewGameKm * 1000f;

    public static float Drop(float x) => x * x / (2f * Radius);

    public static SeaWaves Sea(int seed, float level)
    {
        var waves = new SeaWaves();
        waves.Build(seed, SeaWeather.OfWind(level));
        return waves;
    }

    public static float Height(SeaWaves waves, Vector2 at) => waves.Sample(at, 1).height;

    public Sightline(int seed, float level, float eye)
    {
        this.eye = eye;
        this.level = level;
        hidden = new float[Lines][];
        var waves = Sea(seed, level);
        double sum = 0, sum2 = 0;
        int n = 0;
        for (int s = 0; s < Lines; s++)
        {
            waves.Advance(600.0 + s * 13.37);
            var from = new Vector2(Seeded.Unit(seed, 1324, s, 10) * 2000f, Seeded.Unit(seed, 1324, s, 11) * 2000f);
            var way = SlackWeed.Compass(Seeded.Unit(seed, 1324, s, 12) * 360f);
            var line = hidden[s] = new float[Far + 1];
            float eyeZ = Height(waves, from) + eye, slope = float.NegativeInfinity;
            for (int x = 2; x <= Far; x++)
            {
                float h = Height(waves, from + way * x);
                if (x % 7 == 0) { sum += h; sum2 += h * h; n++; }
                float z = h - Drop(x);
                line[x] = slope == float.NegativeInfinity ? 0f : Mathf.Max(0f, eyeZ + slope * x - z);
                slope = Mathf.Max(slope, (z - eyeZ) / x);
            }
        }
        double mean = sum / n;
        waveHeight = 4f * Mathf.Sqrt((float)(sum2 / n - mean * mean));
    }

    public float Shows(float d, float along, float top)
    {
        int a = Mathf.Clamp(Mathf.RoundToInt(d), 2, Far), b = Mathf.Clamp(Mathf.RoundToInt(d + along), a, Far);
        if (d > Far) return 0f;
        int seen = 0;
        foreach (var line in hidden)
            for (int x = a; x <= b; x++)
                if (line[x] < top) { seen++; break; }
        return seen / (float)Lines;
    }

    public static float TallPixels(float d, float along, float top, float eye) => (top / d + eye * along / (d * d)) / Pixel;

    public static float WidePixels(float d, float across) => across / d / Pixel;

    public static float Contrast(DriftKind k, float d, float along, float across, float eye, Air air) =>
        k.contrast * air.Seen(d) * Mathf.Min(1f, TallPixels(d, along, k.top, eye)) * Mathf.Min(1f, WidePixels(d, across) / WidthPixels);

    public float Noticed(Piece p, Vector2 eyeAt, Air air, out float d, out float bearing)
    {
        var to = p.at - eyeAt;
        d = to.magnitude;
        bearing = SlackWeed.Bearing(to);
        if (d < 3f || d > Far) return 0f;
        SlackWeed.Extents(p, bearing, out float along, out float across);
        if (Contrast(p.kind, d, along, across, eye, air) < NoticedAt) return 0f;
        return Shows(d, along, p.kind.top);
    }

    public float Glance(Piece p, float d, Air air)
    {
        float sum = 0f;
        for (int t = 0; t < 8; t++)
        {
            SlackWeed.Extents(p, t * 22.5f, out float along, out float across);
            if (Contrast(p.kind, d, along, across, eye, air) >= NoticedAt) sum += Shows(d, along, p.kind.top);
        }
        return sum / 8f;
    }

    public float Reach(Piece p, Air air, float least = 0.1f)
    {
        float reach = 0f;
        for (int d = 10; d <= Far; d += 10)
            if (Glance(p, d, air) >= least) reach = d;
        return reach;
    }

    public static Air Clear() => Air.Of(Air.Clear, 0f, 0f, 0.5f, 0f, 0f, 0f, 0f, Color.white);
}
