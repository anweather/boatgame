using UnityEngine;

// The table lays its cloth (brief 407): cloud that lies flat on a table mountain and pours over the rim on the side away from the wind, two to three hours of the world's clock before a hard wind stands there, and is torn away as that wind comes. Read from the weather the seed already holds (WeatherAhead) at the mountain's own place, a quarter of an hour at a time: no weather of its own and no roll. It is laid in dry air too, or the sign would fail a crew that has learnt it. Asked for once each quarter of an hour (Quarter) and blended between (Between), it looks at one new moment each time.
public sealed class TableCloth
{
    public const float Hard = 3f, FirstHours = 3f, WholeHours = 2.5f, TornFrom = 2.4f, LeastDown = 0.35f, MostDown = 0.6f, Fiercest = 5f;
    public const int AnHour = 4, Ahead = (int)(FirstHours * AnHour);

    public const int GroundTexels = 128;
    public const float GroundBlur = 55f;

    public static Vector2[] Ground(System.Func<Vector2, float> height, Vector2 middle, float half)
    {
        var up = new Vector2[GroundTexels * GroundTexels];
        for (int k = 0; k < up.Length; k++)
        {
            var at = middle + new Vector2((k % GroundTexels + 0.5f) / GroundTexels * 2f - 1f, (k / GroundTexels + 0.5f) / GroundTexels * 2f - 1f) * half;
            float most = float.MinValue, least = float.MaxValue, sum = 0f;
            for (int n = 0; n < 9; n++)
            {
                float h = height(at + new Vector2(n % 3 - 1, n / 3 - 1) * GroundBlur);
                (most, least, sum) = (Mathf.Max(most, h), Mathf.Min(least, h), sum + h);
            }
            up[k] = new Vector2(Mathf.Lerp(sum / 9f, most, 0.75f), least);
        }
        return up;
    }

    public struct Lying
    {
        public float amount, down, hours;
        public Vector2 toward;
    }

    readonly WeatherCells.Systems systems = new();
    readonly WeatherAhead.Moment[] moments = new WeatherAhead.Moment[Ahead + 1];
    readonly long[] quarters = new long[Ahead + 1];
    readonly int seed;
    readonly Vector2 place;
    readonly PaceSettings pace;
    readonly float hourShift, latitude;

    public TableCloth(int seed, Vector2 place, PaceSettings pace, float hourShift = 0f, float latitude = 0f)
    {
        (this.seed, this.place, this.pace, this.hourShift, this.latitude) = (seed, place, pace, hourShift, latitude);
        for (int k = 0; k < quarters.Length; k++) quarters[k] = long.MinValue;
    }

    public double QuarterSeconds => pace.DaySeconds / (24.0 * AnHour);

    public WeatherAhead.Moment MomentOf(long quarter)
    {
        int k = (int)((quarter % moments.Length + moments.Length) % moments.Length);
        if (quarters[k] == quarter) return moments[k];
        quarters[k] = quarter;
        using var exact = PlansAway.AtOnce();
        return moments[k] = WeatherAhead.At(seed, place, quarter * QuarterSeconds, pace, hourShift, latitude, systems);
    }

    public Lying Quarter(long quarter)
    {
        float now = MomentOf(quarter).strength;
        if (now >= Hard) return default;
        for (int k = 1; k <= Ahead; k++)
        {
            var then = MomentOf(quarter + k);
            if (then.strength >= Hard) return Of(k / (float)AnHour, now, then.strength, then.wind);
        }
        return default;
    }

    public static Lying Of(float hours, float now, float then, Vector2 wind) => new()
    {
        amount = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(FirstHours + 1f / AnHour, WholeHours, hours)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(TornFrom, Hard, now))),
        down = Mathf.Lerp(LeastDown, MostDown, Mathf.InverseLerp(Hard, Fiercest, then)),
        hours = hours,
        toward = wind.sqrMagnitude > 1e-4f ? wind.normalized : Vector2.right,
    };

    public Lying At(double world)
    {
        double at = world / QuarterSeconds;
        long quarter = (long)System.Math.Floor(at);
        return Between(Quarter(quarter), Quarter(quarter + 1), (float)(at - quarter));
    }

    public static Lying Between(Lying a, Lying b, float share)
    {
        if (a.amount <= 0f) a = new Lying { down = b.down, hours = b.hours, toward = b.toward };
        if (b.amount <= 0f) b = new Lying { down = a.down, hours = a.hours, toward = a.toward };
        var toward = Vector2.Lerp(a.toward, b.toward, share);
        return new Lying { amount = Mathf.Lerp(a.amount, b.amount, share), down = Mathf.Lerp(a.down, b.down, share), hours = Mathf.Lerp(a.hours, b.hours, share), toward = toward.sqrMagnitude > 1e-4f ? toward.normalized : b.toward };
    }
}
