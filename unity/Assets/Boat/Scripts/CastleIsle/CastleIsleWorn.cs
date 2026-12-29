using System;
using UnityEngine;

// The castle island after its water (#1823): CastleIsleRock worn by the game's own rule of erosion (LandPlan/Erosion), harder than lava as granite is, its streams found and bedded. A grid of Metre metres; heights in metres. This is the island before people.
public sealed class CastleIsleWorn
{
    public const float Cell = 4f;
    public const int Wide = 225, Years = 12000;
    public readonly StreamBeds streams;
    public readonly float[] high;

    public CastleIsleWorn()
    {
        var a = new AgesAsked { seed = CastleIsleRock.Seed, wide = Wide, cell = (int)(Cell * 256f), years = Years, soft = 52000, ground = new int[Wide * Wide], holds = new int[Wide * Wide] };
        for (int c = 0; c < a.ground.Length; c++)
        {
            var p = At(c);
            float h = CastleIsleRock.Height(p), d = CastleIsleRock.Inland(p);
            a.ground[c] = Mathf.RoundToInt(h * 100f) * 655;
            a.holds[c] = h <= 0f ? 0 : Mathf.RoundToInt(CastleIsleRock.Smooth(8f, 40f, d) * 256f);
        }
        a.RainFrom(30, -100);
        streams = new StreamBeds(new LongAges(a), 2600.0);
        var whole = streams.Whole();
        high = new float[whole.Length];
        for (int c = 0; c < whole.Length; c++) high[c] = whole[c] / 65536f;
    }

    public static Vector2 At(int c) => new((c % Wide - Wide / 2) * Cell, (c / Wide - Wide / 2) * Cell);

    public float Height(Vector2 p)
    {
        float x = Mathf.Clamp(p.x / Cell + Wide / 2, 1f, Wide - 2.001f), y = Mathf.Clamp(p.y / Cell + Wide / 2, 1f, Wide - 2.001f);
        int i = (int)x, j = (int)y;
        x -= i;
        y -= j;
        float Row(int r) => Curve(high[r * Wide + i - 1], high[r * Wide + i], high[r * Wide + i + 1], high[r * Wide + i + (i + 2 < Wide ? 2 : 1)], x);
        return Curve(Row(j - 1), Row(j), Row(j + 1), Row(Math.Min(j + 2, Wide - 1)), y);
    }

    static float Curve(float a, float b, float c, float d, float t) => b + 0.5f * t * (c - a + t * (2f * a - 5f * b + 4f * c - d + t * (3f * (b - c) + d - a)));

    public Vector2 Station(StreamBed s, int k) => new(s.x[k] / 256f - Wide / 2 * Cell, s.y[k] / 256f - Wide / 2 * Cell);

    public float FromStreams(Vector2 p, int least)
    {
        float best = 1e9f;
        foreach (var s in streams.all)
            for (int k = 0; s.many > least && k < s.many; k += 2) best = Mathf.Min(best, (Station(s, k) - p).sqrMagnitude);
        return Mathf.Sqrt(best);
    }
}
