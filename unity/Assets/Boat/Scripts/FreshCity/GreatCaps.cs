using System.Collections.Generic;
using UnityEngine;

// The great caps that stood on the land before any people (#1794): a mushroom comes up where the ground is wet but not flooded, in the lee, in a hollow, on ground the water left as it was; the better the place, the older and greater the cap and the more room it keeps round it. The land grows them (Grown, by the island's seed); a city reads them as it reads its streams: no way and no house through a stem, a lane round each, the greatest of them the hall. Told as one stem of the second level (GreatStem), as the hand-made town's are, so the same shapes are drawn.
public sealed class GreatCap
{
    public const float Every = 7f, Closest = 30f, Farthest = 38f, LowestGround = 2.4f, Steepest = 0.24f, WetAt = 20f, WetTo = 75f, OldBy = 3f, FromAStream = 5.5f, LaneOff = GreatStem.LaneOff, KeepsWays = 9.2f, Foot = 1.55f, OffAFoot = 0.5f, Bare = 0.42f;

    public readonly GreatStem tree;
    public readonly float worth;

    GreatCap(GreatStem tree, float worth) => (this.tree, this.worth) = (tree, worth);

    public Vector2 At => tree.at;

    public float Round => tree.round;

    public static List<GreatCap> Grown(LandRead read, int most)
    {
        var land = read.land.worn;
        int seed = read.land.shape.recipe.seed;
        var places = new List<(float worth, Vector2 at)>();
        float reach = read.land.shape.recipe.OwnLandReach;
        for (float y = -reach; y <= reach; y += Every)
            for (float x = -reach; x <= reach; x += Every)
            {
                int i = Mathf.RoundToInt(x), j = Mathf.RoundToInt(y);
                var p = new Vector2(x + (Seeded.Unit(seed, i, j, 1851) - 0.5f) * Every, y + (Seeded.Unit(seed, i, j, 1852) - 0.5f) * Every);
                if (!Takes(read, p)) continue;
                float worth = Worth(read, p) + 0.35f * Seeded.Unit(seed, i, j, 1853);
                if (worth > Bare) places.Add((worth, p));
            }
        places.Sort((a, b) => a.worth != b.worth ? b.worth.CompareTo(a.worth) : a.at.x != b.at.x ? a.at.x.CompareTo(b.at.x) : a.at.y.CompareTo(b.at.y));
        var all = new List<GreatCap>();
        foreach (var (worth, at) in places)
        {
            if (all.Count >= most) break;
            float room = Mathf.Lerp(Farthest, Closest, Mathf.Clamp01(worth / 1.7f));
            if (all.TrueForAll(o => (o.At - at).magnitude > room)) all.Add(new GreatCap(Stood(at, worth, seed, all.Count), worth));
        }
        return all;
    }

    static bool Takes(LandRead read, Vector2 p)
    {
        if (!read.Dry(p) || read.land.worn[p] < LowestGround || read.toStream[p] < FromAStream) return false;
        return read.slope[p] < Steepest && read.smooth.Uphill(p, 10f).magnitude < Steepest;
    }

    static float Worth(LandRead read, Vector2 p)
    {
        float wet = Mathf.Clamp01(1f - Mathf.Abs(read.toStream[p] - WetAt) / WetTo), hollow = Mathf.Clamp01(-read.ridge[p] / 5f), old = Mathf.Clamp01(1f - Mathf.Abs(read.land.worn[p] - read.land.hills[p]) / OldBy);
        return wet * 0.7f + read.shelter[p] * 0.4f + hollow * 0.3f + old * 0.3f - read.slope[p] * 1.2f;
    }

    static GreatStem Stood(Vector2 at, float worth, int seed, int k)
    {
        float U(int salt) => Seeded.Unit(seed, k, salt);
        float old = Mathf.Clamp01(worth / 1.9f * 0.75f + U(1854) * 0.35f), high = Mathf.Lerp(16.5f, 26.5f, old) + 2f * U(1855), turned = U(1856) * Mathf.PI * 2f, leans = Mathf.Lerp(0.6f, 2.6f, U(1857));
        return new GreatStem { name = $"cap {k + 1}", at = at, round = Mathf.Lerp(1.7f, 2.6f, old), high = high, reach = Mathf.Lerp(15f, 24.5f, old), dome = Mathf.Lerp(6.5f, 11f, old), lean = new Vector2(Mathf.Cos(turned), Mathf.Sin(turned)) * leans };
    }

    public static GreatCap Nearest(List<GreatCap> all, Vector2 p, out float off)
    {
        GreatCap best = null;
        off = float.MaxValue;
        foreach (var c in all)
            if ((c.At - p).magnitude - c.Round is var d && d < off) (off, best) = (d, c);
        return best;
    }

    public static float Off(List<GreatCap> all, Vector2 p)
    {
        Nearest(all, p, out float off);
        return off;
    }

    public static float Shade(List<GreatCap> all, Vector2 p, float within)
    {
        float sum = 0f;
        foreach (var c in all) sum += Mathf.Clamp01(1f - (c.At - p).magnitude / within);
        return sum;
    }
}
