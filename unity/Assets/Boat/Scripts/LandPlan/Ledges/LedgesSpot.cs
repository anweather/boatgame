// Where a pass through broken ledges (699) stands on an island: a hillside that already climbs as the pass does, with a crest above it from which the sea is seen and open ground falling away beyond. The island's own ground is asked on a coarse grid; every place and bearing is held against the pass's own ground round its rim, and the one that needs the least earth moved is taken. No dice: the same island gives the same place, or none. Meets is the ground once it stands there: the pass's own within, the island's outside, led into each other between.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class LedgesSpot
{
    public const float Step = 6f, Every = 12f, Bearings = 24f, MostOff = 4f, MeanOff = 2f, LeastHigh = 14f, Within = 19f, Beyond = 33f, SeesFor = 900f, SeesEvery = 9f, Eye = 1.6f;
    static readonly Vector2 Crest = new(27f, 36f), Seaward = new(0.86f, 0.51f);
    static readonly Vector2[] Rim = { new(0f, -12f), new(-14f, -12f), new(14f, -12f), new(-25f, -4f), new(26f, -4f), new(-27f, 12f), new(-22f, 30f), new(-4f, 42f), new(12f, 48f), new(35f, 10f), new(38f, 22f), new(27f, 36f), new(33f, 40f) };

    public Vector2 at;
    public float turn, level, off;

    public Vector2 World(Vector2 local)
    {
        float c = Mathf.Cos(turn), s = Mathf.Sin(turn);
        return at + new Vector2(local.x * c + local.y * s, local.y * c - local.x * s);
    }

    public Vector2 Local(Vector2 world)
    {
        float c = Mathf.Cos(turn), s = Mathf.Sin(turn);
        var d = world - at;
        return new Vector2(d.x * c - d.y * s, d.y * c + d.x * s);
    }

    sealed class Coarse
    {
        readonly float[] high;
        readonly float reach;
        readonly int wide;

        public Coarse(Func<Vector2, float> ground, float reach)
        {
            this.reach = reach;
            wide = Mathf.CeilToInt(2f * reach / Step) + 2;
            high = new float[wide * wide];
            for (int n = 0; n < high.Length; n++) high[n] = ground(new Vector2(n % wide, n / wide) * Step - Vector2.one * reach);
        }

        public float At(Vector2 p)
        {
            float x = (p.x + reach) / Step, y = (p.y + reach) / Step;
            if (x < 0f || y < 0f || x >= wide - 1 || y >= wide - 1) return -5f;
            int i = Mathf.FloorToInt(x), k = Mathf.FloorToInt(y), n = k * wide + i;
            return Mathf.Lerp(Mathf.Lerp(high[n], high[n + 1], x - i), Mathf.Lerp(high[n + wide], high[n + wide + 1], x - i), y - k);
        }
    }

    public static LedgesSpot Of(LedgesPass pass, Func<Vector2, float> ground, float reach, Func<Vector2, bool> free)
    {
        var island = new Coarse(ground, reach);
        var wants = new float[Rim.Length];
        for (int k = 0; k < Rim.Length; k++) wants[k] = pass.Bare(Rim[k]);
        LedgesSpot best = null;
        for (float y = -reach; y <= reach; y += Every)
            for (float x = -reach; x <= reach; x += Every)
                if (island.At(new Vector2(x, y)) > LeastHigh) best = Turned(island, wants, new Vector2(x, y), best, free);
        return best;
    }

    static LedgesSpot Turned(Coarse island, float[] wants, Vector2 crest, LedgesSpot best, Func<Vector2, bool> free)
    {
        for (int b = 0; b < Bearings; b++)
        {
            var spot = new LedgesSpot { turn = b * 2f * Mathf.PI / Bearings };
            spot.at = crest - spot.World(Crest);
            if (Fits(island, wants, spot) && (best == null || spot.off < best.off) && Clear(spot, free) && Sees(island, spot)) best = spot;
        }
        return best;
    }

    static bool Fits(Coarse island, float[] wants, LedgesSpot spot)
    {
        float sum = 0f, off = 0f;
        for (int k = 0; k < Rim.Length; k++)
        {
            float high = island.At(spot.World(Rim[k]));
            if (high < 3f) return false;
            sum += high - wants[k];
        }
        spot.level = sum / Rim.Length;
        for (int k = 0; k < Rim.Length; k++)
        {
            float by = Mathf.Abs(island.At(spot.World(Rim[k])) - wants[k] - spot.level);
            if (by > MostOff) return false;
            off += by;
        }
        spot.off = off / Rim.Length;
        return spot.off < MeanOff;
    }

    static bool Clear(LedgesSpot spot, Func<Vector2, bool> free)
    {
        foreach (var p in Rim)
            if (!free(spot.World(p))) return false;
        return free(spot.World(new Vector2(4f, 16f)));
    }

    static bool Sees(Coarse island, LedgesSpot spot)
    {
        for (int side = -1; side <= 1; side++)
        {
            float c = Mathf.Cos(side * 0.25f), s = Mathf.Sin(side * 0.25f), steepest = -9f;
            var way = new Vector2(Seaward.x * c - Seaward.y * s, Seaward.x * s + Seaward.y * c);
            Vector2 from = spot.World(Crest);
            float eye = spot.level + 10.2f + Eye;
            bool sea = false;
            for (float far = 10f; far < SeesFor && !sea; far += SeesEvery)
            {
                float high = island.At(spot.World(Crest + way * far)), rises = (Mathf.Max(high, 0f) - eye) / far;
                sea = high < -1f && rises > steepest;
                steepest = Mathf.Max(steepest, rises);
            }
            if (!sea) return false;
        }
        return true;
    }

    public float Share(LedgesPass pass, Vector2 world)
    {
        var p = Local(world);
        if ((p - new Vector2(4f, 16f)).sqrMagnitude > 90f * 90f) return 0f;
        float t = Mathf.Clamp01((Beyond - pass.Off(p)) / (Beyond - Within));
        return t * t * (3f - 2f * t);
    }

    public float Meets(LedgesPass pass, Vector2 world, float own)
    {
        float share = Share(pass, world);
        return share <= 0f ? own : Mathf.Lerp(own, level + pass.Ground(Local(world)), share);
    }
}
