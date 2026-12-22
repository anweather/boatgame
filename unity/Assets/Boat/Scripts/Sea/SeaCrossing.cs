using UnityEngine;

// How crossed the sea is at a place (#1520, behind -rogues-crossed): of the long waves' energy (each wave at least LongFrom of the sea's mean length), the share running more than OffDegrees off the main sea's way, the main sea the way with the most energy within GatherDegrees of it and the other the same among the waves off it; the rogue's way where seas cross is the bisector of the two. At, for a place the view may be far from, works out the sea the weather ahead raises there with its far swell and the storms' swell, as the sea near the view is made.
public static class SeaCrossing
{
    public const float LongFrom = 0.5f, OffDegrees = 30f, GatherDegrees = 15f, CrossedFrom = 0.25f;

    public readonly struct Crossing
    {
        public readonly float share;
        public readonly Vector2 main, other;

        public Crossing(float share, Vector2 main, Vector2 other)
        {
            this.share = share;
            this.main = main;
            this.other = other;
        }

        public bool Crossed => share >= CrossedFrom;

        public float Between => Vector2.Angle(main, other);

        public Vector2 Bisector
        {
            get
            {
                var sum = main + other;
                return sum.sqrMagnitude > 1e-6f ? sum.normalized : main;
            }
        }
    }

    public sealed class Ahead
    {
        public readonly SeaWaves waves = new();
        public readonly StormSwell storms = new();
        public readonly float[] energy = new float[SeaWaves.BankSize], scratch = new float[SeaWaves.BankSize];
        public readonly WeatherCells.Systems systems = new();
        internal readonly float[] e = new float[SeaWaves.MaxDrawn];
        internal readonly bool[] off = new bool[SeaWaves.MaxDrawn];
    }

    public static Crossing At(int seed, Vector2 place, double world, PaceSettings pace, Ahead a)
    {
        SeaOfWeatherAhead.Sea(seed, place, world, pace, a.waves, a.energy, a.scratch, a.systems);
        var m = WeatherAhead.At(seed, place, world, pace, 0f, 15f, a.systems);
        var felt = new SeaWeather { windStrength = m.strength, seaBelow = m.strength - m.seaStrength, windToward = m.wind.sqrMagnitude > 0.01f ? m.wind.normalized : Vector2.right };
        double weather = pace.Weather(world);
        felt = SeaWaves.WithFarSwell(felt, seed, weather, StormSwell.Strength(pace));
        a.storms.Find(seed, weather, pace, place, false);
        a.waves.storms = a.storms.count > 0 ? a.storms : null;
        a.waves.bend = null;
        a.waves.Set(a.energy, felt);
        return Of(a.waves, place, a.e, a.off);
    }

    public static Crossing Of(SeaWaves sea, Vector2 world) => Of(sea, world, new float[SeaWaves.MaxDrawn], new bool[SeaWaves.MaxDrawn]);

    static Crossing Of(SeaWaves sea, Vector2 world, float[] e, bool[] off)
    {
        var waves = sea.waves;
        int n = sea.drawn;
        float total = 0f, lengths = 0f;
        for (int i = 0; i < n; i++)
        {
            e[i] = waves[i].a * waves[i].a * sea.Share(i, world);
            total += e[i];
            lengths += e[i] * Length(waves[i]);
        }
        if (total <= 1e-9f) return new Crossing(0f, Vector2.right, Vector2.right);
        float shortest = LongFrom * lengths / total;
        for (int i = 0; i < n; i++)
            if (Length(waves[i]) < shortest) e[i] = 0f;
        for (int i = 0; i < n; i++) off[i] = false;
        var main = Strongest(waves, e, off, n);
        float longTotal = 0f, offTotal = 0f;
        for (int i = 0; i < n; i++)
        {
            longTotal += e[i];
            bool across = e[i] > 0f && Vector2.Angle(waves[i].dir, main) > OffDegrees;
            if (across) offTotal += e[i];
            off[i] = !across;
        }
        var other = offTotal > 1e-9f ? Strongest(waves, e, off, n) : main;
        return new Crossing(longTotal > 1e-9f ? offTotal / longTotal : 0f, main, other);
    }

    static float Length(in SeaWaves.Wave w) => w.k > 1e-6f ? 2f * Mathf.PI / w.k : 0f;

    static Vector2 Strongest(System.ReadOnlySpan<SeaWaves.Wave> waves, float[] e, bool[] left, int n)
    {
        int best = -1;
        float most = -1f;
        for (int i = 0; i < n; i++)
        {
            if (left[i] || e[i] <= 0f) continue;
            float near = 0f;
            for (int j = 0; j < n; j++)
                if (!left[j] && Vector2.Angle(waves[i].dir, waves[j].dir) <= GatherDegrees) near += e[j];
            if (near > most)
            {
                most = near;
                best = i;
            }
        }
        if (best < 0) return Vector2.right;
        var sum = Vector2.zero;
        for (int j = 0; j < n; j++)
            if (!left[j] && Vector2.Angle(waves[best].dir, waves[j].dir) <= GatherDegrees) sum += waves[j].dir * e[j];
        return sum.sqrMagnitude > 1e-12f ? sum.normalized : waves[best].dir;
    }
}
