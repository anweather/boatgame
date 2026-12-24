using System.Collections.Generic;
using UnityEngine;

// What moves about an island on a stem (brief 420), in the Evening Door's own falls and birds (BlownFalls, CliffBirds: their corners, sums and shaders): thin sheets of water that leave the brim, come apart, blow with the wind and end as rain on the sea, with a pale ring of spray where they strike; one thread down the shaft; swallows and white birds about the brim, the hole and the ceiling, none larger than life.
public static class StemAir
{
    public const float Leaves = 1.6f, Pulls = 9.81f, Fastest = 19f, RowEvery = 0.12f, Step = 0.02f, ShaftFrom = 0.93f, ShaftSpreads = 9f, Heavier = 46f, FliesWide = 34f, Sits = 0.3f;
    public const int Flock = 1500, Drips = 520, RainFalls = 5, RainThreads = 6;

    static float U(int seed, int k, int what) => Seeded.Unit(seed, 4200 + k, what);

    public static BlownFalls.Piece Water(StemIsle isle)
    {
        var p = new BlownFalls.Piece();
        int key = 0;
        foreach (var lip in isle.lips)
        {
            var aside = new Vector2(-lip.outward.y, lip.outward.x);
            int threads = Mathf.Max(3, Mathf.RoundToInt(lip.wide / 1.1f));
            for (int k = 0; k < threads; k++)
            {
                float across = ((k + 0.5f) / threads - 0.5f) * lip.wide + 0.9f * (U(isle.seed, key, 1) - 0.5f);
                var from = new Vector2(lip.at.x, lip.at.z) + aside * across;
                while (isle.Inside(from) < 1.5f && isle.Inside(from - lip.outward * 0.5f) > isle.Inside(from)) from -= lip.outward * 0.5f;
                while (isle.Rock(new Vector3(from.x, lip.at.y - 1.5f, from.y)) > -0.5f && from.magnitude < isle.reach + 30f) from += lip.outward * 0.5f;
                Thread(p, new Vector3(from.x, lip.at.y - 1.2f * U(isle.seed, key, 2), from.y), lip.outward, k % 2 == 0, ref key);
            }
        }
        AfterRain(p, isle, ref key);
        var in_ = IslandShape.Compass(isle.crackBearing + 100f * isle.handed);
        var top = in_ * (StemIsle.ShaftIn - 1.6f);
        var beside = new Vector2(-in_.y, in_.x);
        for (int k = -1; k <= 1; k++) Thread(p, new Vector3(top.x + 0.55f * k * beside.x, isle.mouth * ShaftFrom - 1.3f * Mathf.Abs(k), top.y + 0.55f * k * beside.y), -in_ * 0.1f + beside * (0.12f * k), false, ref key, 1f);
        return p;
    }

    static void AfterRain(BlownFalls.Piece p, StemIsle isle, ref int key)
    {
        for (int k = 0; k < Drips + RainFalls * RainThreads; k++)
        {
            bool falls = k >= Drips;
            int fall = (k - Drips) / RainThreads;
            float bearing = falls ? 360f * (fall + 0.7f * U(isle.seed, 500 + fall, 1)) / RainFalls + 0.35f * ((k - Drips) % RainThreads) : 360f * (k + U(isle.seed, k, 3)) / Drips;
            var way = IslandShape.Compass(bearing);
            float off = isle.reach + 10f;
            while (off > isle.stem && isle.Inside(way * off) < 0f) off -= 1f;
            if (off < isle.stem + 25f) continue;
            float high = falls ? isle.Top(way * (off - 2f)) - 2f : isle.Under(way * off) + 3f;
            while (isle.Rock(new Vector3(way.x * off, high - 1.5f, way.y * off)) > -0.5f && off < isle.reach + 30f) off += 0.7f;
            Thread(p, new Vector3(way.x * off, high, way.y * off), way * (falls ? 1f : 0.15f), false, ref key, 0f, falls ? 0.18f + 0.09f * fall : BrimWet.Thin + Mathf.Lerp(0.03f, 0.75f, U(isle.seed, k, 4)), falls ? RowEvery * 2f : RowEvery * 4f);
        }
    }

    static void Thread(BlownFalls.Piece p, Vector3 at, Vector2 outward, bool puffs, ref int key, float still = 0f, float asks = 0f, float every = RowEvery)
    {
        float down = 0.6f, age = 0f, along = 0f, since = every;
        var way = new Vector3(outward.x, 0f, outward.y);
        var was = at;
        bool begun = false;
        while (true)
        {
            bool strikes = at.y <= 0f;
            if (since >= every || strikes)
            {
                along += (at - was).magnitude;
                was = at;
                int first = p.at.Count;
                for (int side = -1; side <= 1; side += 2)
                {
                    p.at.Add(at);
                    p.outward.Add(way);
                    p.corner.Add(new Vector4(side, along + 37f * key, 0f, Heavier));
                    p.more.Add(new Vector4(still > 0f ? Mathf.Min(age, ShaftSpreads) : age, Heavier, asks, still));
                }
                if (begun) p.tris.AddRange(new[] { first - 2, first, first - 1, first - 1, first, first + 1 });
                begun = true;
                since = 0f;
                if (puffs && age > 1.4f && !strikes) Puff(p, at, way, age, 1.1f + 0.8f * age, 1f, key * 97 + p.at.Count, still);
            }
            if (strikes) break;
            down = Mathf.Min(Fastest, down + Pulls * Step);
            at += (way * Leaves - Vector3.up * down) * Step;
            age += Step;
            since += Step;
        }
        at.y = 0.4f;
        for (int k = 0; k < (still > 0f || asks > 0f ? 0 : puffs ? 7 : 3); k++) Puff(p, at, way, age, 1.6f + 0.7f * age, 0f, key * 131 + k, still);
        key++;
    }

    static void Puff(BlownFalls.Piece p, Vector3 at, Vector3 outward, float age, float size, float blown, int key, float still)
    {
        int first = p.at.Count;
        for (int k = 0; k < 4; k++)
        {
            p.at.Add(at + new Vector3(U(7, key, 1) - 0.5f, 0.3f * U(7, key, 2), U(7, key, 3) - 0.5f) * size);
            p.outward.Add(outward);
            p.corner.Add(new Vector4(k % 2 * 2 - 1, k / 2 * 2 - 1, 1f + blown, size * (0.7f + 0.6f * U(7, key, 4))));
            p.more.Add(new Vector4(age, U(7, key, 5), 2.4f + 2.2f * U(7, key, 6), still));
        }
        p.tris.AddRange(new[] { first, first + 1, first + 2, first + 2, first + 1, first + 3 });
    }

    public static List<CliffBirds.Bird> Flying(StemIsle isle)
    {
        var all = new List<CliffBirds.Bird>();
        for (int k = 0; k < Flock; k++)
        {
            float V(int what) => U(isle.seed, 900 + k, what);
            bool swallow = k % 8 != 0;
            float bearing = swallow ? isle.crackBearing + 70f * (V(1) + V(2) - 1f) : isle.biteBearing + 150f * (V(1) + V(2) - 1f);
            var way = IslandShape.Compass(bearing);
            float off = swallow ? Mathf.Lerp(isle.stem + 14f, isle.stem + 95f, V(3)) : Edge(isle, way) + 4f + 16f * V(3);
            var at = way * off;
            float high = swallow ? isle.Under(at) - 3f - 26f * V(4) * V(5) : isle.low + 6f + 34f * V(4);
            if (high < 5f) continue;
            float wide = Mathf.Lerp(7f, FliesWide, V(6) * V(7));
            int rounds = Mathf.Max(1, Mathf.RoundToInt(CliffBirds.Period * CliffBirds.Speed * Mathf.Lerp(0.8f, 1.2f, V(8)) / (6.2832f * wide)));
            all.Add(new CliffBirds.Bird { middle = new Vector3(at.x, high, at.y), outward = new Vector3(way.x, 0f, way.y), wide = wide, phase = V(9), size = swallow ? -Mathf.Lerp(0.32f, 0.42f, V(10)) : -Mathf.Lerp(0.95f, 1.3f, V(10)), rounds = V(11) < 0.5f ? rounds : -rounds });
        }
        return all;
    }

    static float Edge(StemIsle isle, Vector2 way)
    {
        float off = isle.reach + 8f;
        while (off > isle.stem && isle.Inside(way * off) < 0f) off -= 3f;
        return off;
    }
}
