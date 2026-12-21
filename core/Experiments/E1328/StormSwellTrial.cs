using UnityEngine;

// The trial's StormSwell.Wave: each band a few waves of nearby periods round the band's period instead of one, their spread narrowing with the distance the swell has come (dispersion sorts the periods as they travel, from a storm whose sea is about two cloud widths across), the band's energy shared among them so its height is unchanged; the middle wave keeps today's phase, its period a little off the band's by the seed so the sets are not all alike.
public static class StormSwellTrial
{
    public const int Parts = 3, FirstPartKey = 40;
    public const float Widest = 0.25f, Fetch = 2f * StormSwell.NearAt, MiddleRoams = 0.3f;
    public static readonly float[] EnergyShare = { 0.3f, 0.4f, 0.3f };

    public struct Part
    {
        public Vector2 toward;
        public float period, length, a, phase;
    }

    public static float Spread(float distance) => Widest * Fetch / (Fetch + Mathf.Max(distance, 0f));

    public static float Offset(int key, int band, int part) =>
        part == 0 ? -1f : part == Parts - 1 ? 1f : (Seeded.Short(key, FirstPartKey + band) * 2f - 1f) * MiddleRoams;

    public static float Period(float bandPeriod, float spread, float offset) => bandPeriod / (1f + spread * offset);

    public static Part Wave(int key, int band, Vector2 toward, Vector2 from, float height, float distance, int part)
    {
        float period = Period(StormSwell.BandPeriod[band], Spread(distance), Offset(key, band, part));
        float length = StormSwell.Length(period);
        double k = 2.0 * System.Math.PI / length;
        double start = part == Parts / 2 ? StormSwell.Phase(key, band) : Seeded.Short(key, FirstPartKey + 8 + band * Parts + part) * 6.2831853;
        double p = start + k * ((double)toward.x * from.x + (double)toward.y * from.y);
        p -= System.Math.Floor(p / (2.0 * System.Math.PI)) * (2.0 * System.Math.PI);
        return new Part { toward = toward, period = period, length = length, a = 0.5f * height * Mathf.Sqrt(EnergyShare[part]), phase = (float)p };
    }
}
