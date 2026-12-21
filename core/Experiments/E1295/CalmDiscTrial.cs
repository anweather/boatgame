using System.Collections.Generic;
using UnityEngine;

// The trial calm (#1295): a calm as a drifting disc of still air, 2 to 8 km across, drifting under 1 m/s with the steering wind, its water glassy to a sharp edge, settling over its whole disc in 4 minutes and lasting 30 to 90; one on each site of its own lattice in each of the calm's periods, and one behind every other middling or great storm, born where the storm's rain was as it faded and drifting on along its track.
public static class CalmDiscTrial
{
    public const float LeastAcross = 2000f, MostAcross = 8000f, LeastLife = 1800f, MostLife = 5400f, Settles = 240f;
    public const float LeastDrift = 0.3f, MostDrift = 0.9f, Veer = 30f, TrailDrift = 0.5f, TrailShare = 0.5f;
    public const float GlassEdge = 40f, WindInside = 100f, WindOutside = 300f;

    public struct Disc
    {
        public Vector2 born, velocity;
        public double start;
        public float life, radius;
        public bool trailing;

        public readonly Vector2 Centre(double t) => born + velocity * (float)(t - start);

        public readonly float Level(double t)
        {
            float u = (float)(t - start);
            if (u <= 0f || u >= life) return 0f;
            return S(0f, Settles, u) * S(life, life - Settles, u);
        }

        public readonly float RadiusAt(double t) => Level(t) > 0f ? radius : 0f;

        public readonly bool Alive(double t) => t > start && t < start + life;
    }

    public static float Spacing = 14000f;

    public static double Period(PaceSettings pace) => Calm.Period(pace);

    public static void Own(int seed, PaceSettings pace, Vector2 around, float reach, double from, double to, List<Disc> into)
    {
        float row = Spacing * 0.8660254f;
        double period = Period(pace);
        var way = WeatherCells.Steering(seed);
        long j0 = (long)System.Math.Floor((around.y - reach) / row) - 1, j1 = (long)System.Math.Floor((around.y + reach) / row) + 1;
        for (long j = j0; j <= j1; j++)
        {
            long i0 = (long)System.Math.Floor((around.x - reach) / Spacing - j * 0.5) - 1, i1 = (long)System.Math.Floor((around.x + reach) / Spacing - j * 0.5) + 1;
            for (long i = i0; i <= i1; i++)
            {
                var site = new Vector2((float)((i + j * 0.5) * Spacing), (float)(j * row));
                double phase = (((i - j) % 3 + 3) % 3) / 3.0;
                long g0 = (long)System.Math.Floor((from - MostLife) / period - phase), g1 = (long)System.Math.Floor(to / period - phase);
                for (long g = g0; g <= g1; g++)
                {
                    float life = Mathf.Lerp(LeastLife, MostLife, Seeded.Calm(seed, i, j, g, 21));
                    double start = (g + phase) * period + Seeded.Calm(seed, i, j, g, 22) * period;
                    if (start + life < from || start > to) continue;
                    var at = site + new Vector2(Seeded.Calm(seed, i, j, g, 23) - 0.5f, Seeded.Calm(seed, i, j, g, 24) - 0.5f) * 0.6f * Spacing;
                    float turn = (Seeded.Calm(seed, i, j, g, 25) - 0.5f) * 2f * Veer * Mathf.Deg2Rad;
                    var drift = Turn(way, turn) * Mathf.Lerp(LeastDrift, MostDrift, Seeded.Calm(seed, i, j, g, 26));
                    float radius = 0.5f * Mathf.Lerp(LeastAcross, MostAcross, Seeded.Calm(seed, i, j, g, 27));
                    if ((at + drift * (life * 0.5f) - around).magnitude > reach + radius + MostDrift * life * 0.5f) continue;
                    into.Add(new Disc { born = at, velocity = drift, start = start, life = life, radius = radius });
                }
            }
        }
    }

    public static void Trailing(int seed, PaceSettings pace, Vector2 around, float reach, double from, double to, List<Disc> into)
    {
        var seen = new HashSet<(int, long)>();
        var s = new WeatherCells.Systems();
        for (double t = from - MostLife; t <= to; t += 120.0)
        {
            Storms.Gather(seed, pace.Weather(t), pace, around, reach, s);
            for (int k = 0; k < Storms.Count(s); k++)
            {
                var site = s.sites[k];
                if (site.size < 1f / 3f || site.storm <= 0f && site.towers <= 0f) continue;
                var track = site.to - site.from;
                if (track.magnitude < 100f) continue;
                if (!seen.Add((site.key, (long)site.overheadAt))) continue;
                if (Seeded.Calm(seed, site.key, (long)site.overheadAt, 0, 31) >= TrailShare) continue;
                double start = site.overheadAt + track.magnitude / Storms.Speed(site.size);
                float life = Mathf.Lerp(LeastLife, MostLife, Seeded.Calm(seed, site.key, (long)site.overheadAt, 0, 32));
                if (start + life < from || start > to) continue;
                if ((site.to - around).magnitude > reach) continue;
                float radius = 0.5f * Mathf.Lerp(LeastAcross, MostAcross, Mathf.Clamp01((site.size - 1f / 3f) / (2f / 3f) * 0.6f + 0.4f * Seeded.Calm(seed, site.key, (long)site.overheadAt, 0, 33)));
                into.Add(new Disc { born = site.to, velocity = track.normalized * TrailDrift, start = start, life = life, radius = radius, trailing = true });
            }
        }
    }

    public static float Wind(List<Disc> discs, Vector2 p, double t)
    {
        float f = 1f;
        foreach (var d in discs)
        {
            float r = d.RadiusAt(t);
            if (r <= 0f) continue;
            float dist = (p - d.Centre(t)).magnitude;
            if (dist > r + WindOutside) continue;
            f = Mathf.Min(f, 1f - d.Level(t) * (1f - S(r - WindInside, r + WindOutside, dist)));
        }
        return f;
    }

    public static float Glass(List<Disc> discs, Vector2 p, double t)
    {
        float g = 0f;
        foreach (var d in discs)
        {
            float r = d.RadiusAt(t);
            if (r <= 0f) continue;
            float dist = (p - d.Centre(t)).magnitude;
            g = Mathf.Max(g, d.Level(t) * S(r + GlassEdge, r - GlassEdge, dist));
        }
        return g;
    }

    public static Vector2 Turn(Vector2 v, float a)
    {
        float c = Mathf.Cos(a), s = Mathf.Sin(a);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }

    public static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
