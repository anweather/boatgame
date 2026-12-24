using System.Collections.Generic;
using UnityEngine;

// What the rain has taken out of a sleeping hill (brief 407): the holes, the valleys that run down into the greatest of them and no farther, and the springs at its foot where the same water comes out. All of it by the hill's own seed.
public sealed partial class SleepingHill
{
    float Worn(Vector2 p)
    {
        float deep = 0f;
        if (near.TryGetValue(Key(p), out var some))
            foreach (int k in some)
            {
                var s = sinks[k];
                float off = (p - s.at).magnitude / s.reach * (1f + 0.16f * Grain(p, s.reach * 0.7f, 71));
                if (off >= 1.35f) continue;
                float bowl = 1f - Eased(0.12f, 1.05f, off);
                deep = Mathf.Max(deep, s.deep * bowl);
            }
        if (!nearValleys.TryGetValue(Key(p), out var ways)) return deep;
        foreach (int k in ways)
        {
            var v = valleys[k];
            float off = Off(v.line, p, out float along), wide = v.half * (0.55f + 0.7f * along);
            if (off >= wide) continue;
            deep = Mathf.Max(deep, v.deep * Eased(0f, 0.3f, along) * (0.35f + 0.65f * along) * (1f - Eased(0.1f, 1f, off / wide)));
        }
        return deep;
    }

    public static float Off(Vector2[] line, Vector2 p, out float along)
    {
        float least = float.MaxValue, whole = 0f, at = 0f, run = 0f;
        for (int k = 1; k < line.Length; k++) whole += (line[k] - line[k - 1]).magnitude;
        for (int k = 1; k < line.Length; k++)
        {
            var ab = line[k] - line[k - 1];
            float t = Mathf.Clamp01(Vector2.Dot(p - line[k - 1], ab) / ab.sqrMagnitude), off = (p - line[k - 1] - ab * t).magnitude;
            if (off < least) (least, at) = (off, run + ab.magnitude * t);
            run += ab.magnitude;
        }
        along = at / whole;
        return least;
    }

    static long Key(Vector2 p) => ((long)Mathf.FloorToInt(p.x / Bucket) << 32) ^ (uint)Mathf.FloorToInt(p.y / Bucket);

    static void Into(Dictionary<long, List<int>> into, int what, Vector2 at, float within)
    {
        for (float y = at.y - within; y <= at.y + within + Bucket; y += Bucket)
            for (float x = at.x - within; x <= at.x + within + Bucket; x += Bucket)
            {
                long key = Key(new Vector2(x, y));
                if (!into.TryGetValue(key, out var some)) into[key] = some = new List<int>();
                if (!some.Contains(what)) some.Add(what);
            }
    }

    void Sinks()
    {
        int wanted = size == HillSize.Great ? 46 : size == HillSize.Middle ? 24 : 13, swallow = size == HillSize.Great ? 4 : size == HillSize.Middle ? 3 : 2;
        for (int k = 0; k < 900 && sinks.Count < wanted; k++)
        {
            float a = Seeded.Unit(seed, 4071, 3 * k) * 2f - 1f, b = Seeded.Unit(seed, 4071, 3 * k + 1) * 2f - 1f, c = Seeded.Unit(seed, 4071, 3 * k + 2);
            var p = middle + Turned(new Vector2(a * halfLong, b * halfWide));
            bool great = sinks.Count < swallow;
            float inland = Inland(p), u = inland / halfWide, wide = great ? Mathf.Lerp(62f, 88f, c) : Mathf.Lerp(20f, 54f, c * c);
            if (u < (great ? 0.56f : 0.52f)) continue;
            if (LakeOff(p) < wide * 1.7f + LakeRim * 2f || cape != null && cape.Keeps(p, wide * 1.5f)) continue;
            if (Falls(p) || Falls(p + Turned(new Vector2(wide * 2f, 0f))) || Falls(p - Turned(new Vector2(wide * 2f, 0f))) || Falls(p + Turned(new Vector2(0f, wide * 2f))) || Falls(p - Turned(new Vector2(0f, wide * 2f)))) continue;
            float clear = great ? 620f : 0f;
            if (sinks.Exists(s => (s.at - p).magnitude < Mathf.Max(clear, (s.reach + wide) * 1.35f))) continue;
            float deep = Mathf.Max(wide * Mathf.Lerp(0.34f, 0.5f, Seeded.Unit(seed, 4072, k)), Whole(p, out _) - Rim(p, wide * 1.45f) + 5f + 0.08f * wide);
            if (deep > wide * 0.95f) continue;
            sinks.Add(new HillSink(p, wide, deep, great));
        }
    }

    bool Falls(Vector2 p) => Lies(Straight(p), p) < 0.998f;

    void Valleys()
    {
        for (int k = 0; k < sinks.Count; k++)
        {
            var s = sinks[k];
            if (!s.swallows) continue;
            var line = new List<Vector2> { s.at };
            var at = s.at;
            float long_ = 0f, want = halfWide * Mathf.Lerp(0.34f, 0.5f, Seeded.Unit(seed, 4073, k));
            const float Step = 60f;
            while (long_ < want)
            {
                float e = 80f, dx = Inland(at + new Vector2(e, 0f)) - Inland(at - new Vector2(e, 0f)), dy = Inland(at + new Vector2(0f, e)) - Inland(at - new Vector2(0f, e));
                var up = new Vector2(dx, dy).normalized;
                float bend = 0.75f * Grain(at, 240f, 81 + k);
                up = new Vector2(up.x * Mathf.Cos(bend) - up.y * Mathf.Sin(bend), up.x * Mathf.Sin(bend) + up.y * Mathf.Cos(bend));
                at += up * Step;
                if (LakeOff(at) < 90f) break;
                line.Add(at);
                long_ += Step;
            }
            if (line.Count < 4) continue;
            var down = new Vector2[line.Count];
            for (int n = 0; n < down.Length; n++) down[n] = line[down.Length - 1 - n];
            var valley = new HillValley { line = down, deep = s.deep * 0.84f, half = s.reach * 1.15f, sink = k };
            valleys.Add(valley);
            foreach (var p in valley.line) Into(nearValleys, valleys.Count - 1, p, valley.half * 1.3f);
        }
    }

    void Springs()
    {
        foreach (var v in valleys)
        {
            var from = sinks[v.sink].at;
            var best = from;
            float most = float.MaxValue;
            for (int k = 0; k < 180; k++)
            {
                if (!Foot(from, k * Mathf.PI / 90f, out var foot, out float dear) || dear >= most) continue;
                (most, best) = (dear, foot);
            }
            var toSea = best;
            var out_ = (best - from).normalized;
            for (int k = 0; k < 80 && Inland(toSea) > 0f; k++) toSea += out_ * 4f;
            springs.Add(new HillSpring(best, toSea, v.sink));
        }
    }

    bool Foot(Vector2 from, float bearing, out Vector2 foot, out float dear)
    {
        var way = new Vector2(Mathf.Cos(bearing), Mathf.Sin(bearing));
        float off = 40f;
        while (off < halfWide * 1.4f && Inland(from + way * off) > 34f) off += 20f;
        foot = from + way * off;
        dear = off + 420f * CliffShare(foot) + 24f * Mathf.Max(0f, Height(foot) - 12f) + (cape != null && cape.Keeps(foot, 130f) ? 900f : 0f);
        foreach (var other in springs) if ((other.at - foot).magnitude < 260f) dear += 600f;
        return off < halfWide * 1.4f;
    }

    void Falls()
    {
        int wanted = size == HillSize.Great ? 7 : size == HillSize.Middle ? 4 : 3;
        for (int k = 0; k < 90 && falls.Count < wanted; k++)
        {
            float a = Seeded.Unit(seed, 4081, k) * 2f * Mathf.PI;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            float r = reach;
            while (r > 60f && Height(middle + way * r) < 0.86f * peak) r -= 3f;
            float foot = r;
            while (foot < reach && Height(middle + way * foot) > 0.67f * peak) foot += 3f;
            Vector2 lip = middle + way * r, below = middle + way * foot;
            if (foot - r > 110f || falls.Exists(f => (new Vector2(f.from.x, f.from.z) - lip).magnitude < 260f)) continue;
            falls.Add((new Vector3(lip.x, Height(lip), lip.y), new Vector3(below.x, Height(below), below.y)));
        }
    }

    public float SpringOff(Vector2 p)
    {
        float least = float.MaxValue;
        foreach (var s in springs)
        {
            var ab = s.toSea - s.at;
            float t = Mathf.Clamp01(Vector2.Dot(p - s.at, ab) / Mathf.Max(ab.sqrMagnitude, 1f));
            least = Mathf.Min(least, (p - s.at - ab * t).magnitude - 1.6f - 1.4f * t);
        }
        return least;
    }

    float Rim(Vector2 p, float reach)
    {
        float least = float.MaxValue;
        for (int k = 0; k < 24; k++) least = Mathf.Min(least, Whole(p + new Vector2(Mathf.Cos(k * Mathf.PI / 12f), Mathf.Sin(k * Mathf.PI / 12f)) * reach, out _));
        return least;
    }
}
