using System.Collections.Generic;
using UnityEngine;

// The bones that lay on a shore before any people (#1794): old whales come ashore to die, tail to the sea and head inland, each a spine Length long, gently bent, and pairs of ribs across it that stand higher than any house, widest at its middle. The land holds them (Stranded, by the island's seed, apart from one another, on the gentler shore); a city reads them as it reads its streams: the harbour by the tail of one is worth more, its main street runs between the ribs, nobody builds on a rib's foot.
public sealed class GreatWhale
{
    public readonly struct RibPair
    {
        public readonly Vector2 at, way;
        public readonly float half, high;

        public RibPair(Vector2 at, Vector2 way, float half, float high) => (this.at, this.way, this.half, this.high) = (at, way, half, high);

        public Vector2 Across => new(way.y, -way.x);

        public Vector2 Foot(int hand) => at + Across * (half * hand);
    }

    public const float Step = 4f, RibEvery = 13f, FirstRib = 0.12f, LastRib = 0.9f, Narrow = 7.6f, Broad = 15.5f, Head = 9.5f, Rises = 1.12f, FootRound = 1f, Apart = 230f, Bends = 0.0022f, LeastLong = 215f, MostLong = 265f, FromTheSea = 26f, Steepest = 0.16f, WidestAt = 0.52f;

    public readonly List<Vector2> spine = new();
    public readonly List<RibPair> ribs = new();
    public readonly float length;

    GreatWhale(Vector2 tail, Vector2 way, float length, float bend)
    {
        this.length = length;
        var at = tail;
        for (float s = 0f; s <= length; s += Step)
        {
            spine.Add(at);
            float a = bend * Step;
            way = new Vector2(way.x * Mathf.Cos(a) - way.y * Mathf.Sin(a), way.x * Mathf.Sin(a) + way.y * Mathf.Cos(a));
            at += way * Step;
        }
        for (float s = length * FirstRib; s <= length * LastRib; s += RibEvery)
        {
            float half = Half(s / length);
            ribs.Add(new RibPair(At(s / length), Way(s / length), half, half * Rises + 2.5f));
        }
    }

    static float Half(float t) => t < WidestAt ? Mathf.Lerp(Narrow, Broad, Mathf.SmoothStep(0f, 1f, t / WidestAt)) : Mathf.Lerp(Broad, Head, Mathf.SmoothStep(0f, 1f, (t - WidestAt) / (1f - WidestAt)));

    public Vector2 At(float t)
    {
        float k = Mathf.Clamp01(t) * (spine.Count - 1);
        int i = Mathf.Min((int)k, spine.Count - 2);
        return Vector2.Lerp(spine[i], spine[i + 1], k - i);
    }

    public Vector2 Way(float t)
    {
        int i = Mathf.Clamp((int)(Mathf.Clamp01(t) * (spine.Count - 1)), 0, spine.Count - 2);
        return (spine[i + 1] - spine[i]).normalized;
    }

    public Vector2 Tail => spine[0];

    public bool OnAFoot(Vector2 p, float past)
    {
        foreach (var r in ribs)
            if ((r.Foot(1) - p).magnitude < FootRound + past || (r.Foot(-1) - p).magnitude < FootRound + past) return true;
        return false;
    }

    public static List<GreatWhale> Stranded(LandField land, IslandShape shape, int most)
    {
        var all = new List<GreatWhale>();
        float reach = shape.recipe.OwnLandReach;
        int seed = shape.recipe.seed;
        for (int k = 0; k < 72 && all.Count < most; k++)
        {
            float a = (k * 0.618034f + Seeded.Unit(seed, k, 1820)) * Mathf.PI * 2f;
            var outward = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            float off = reach;
            while (off > 40f && land[outward * off] < 1.5f) off -= 4f;
            var tail = outward * (off - FromTheSea);
            float turned = (Seeded.Unit(seed, k, 1821) - 0.5f) * 1.5f;
            var way = new Vector2(-outward.x * Mathf.Cos(turned) + outward.y * Mathf.Sin(turned), -outward.x * Mathf.Sin(turned) - outward.y * Mathf.Cos(turned));
            var one = new GreatWhale(tail, way, Mathf.Lerp(LeastLong, MostLong, Seeded.Unit(seed, k, 1822)), (Seeded.Unit(seed, k, 1823) - 0.5f) * 2f * Bends);
            if (Lies(land, one) && all.TrueForAll(o => (o.At(0.5f) - one.At(0.5f)).magnitude > Apart)) all.Add(one);
        }
        return all;
    }

    static bool Lies(LandField land, GreatWhale w)
    {
        for (int k = 0; k < w.spine.Count; k++)
        {
            if (land[w.spine[k]] < 1.6f || k >= 6 && Mathf.Abs(land[w.spine[k]] - land[w.spine[k - 6]]) > Steepest * Step * 6f) return false;
        }
        return true;
    }
}
