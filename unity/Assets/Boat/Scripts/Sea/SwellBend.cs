using System.Collections.Generic;
using UnityEngine;

// Islands bend the swell (B114): behind an island, downswell, a lee where the far swell is much lower, as long
// as the island is wide; to either side the swell bent round the island, a wave of its own turned in toward the
// lee, crossing the open swell (and in the far lee, each other), fading with distance. Plain sums of place: the
// far swell's waves are so many times as high (Lee), and each island adds two bent waves (Bent, one each side)
// whose height is a share of the swell's. The shader is handed the same few numbers an island (Pack).
public sealed class SwellBend
{
    public const int MostIslands = 3, NumbersPerIsland = 2;
    public const float LeeDepth = 0.85f, LeePerWidth = 16f, ShortestLee = 400f, LongestLee = 6000f;
    public const float BentShare = 0.5f, BentTurn = 30f, BentInLee = 0.3f, BentAside = 0.6f, BentFalls = 4f, ReachPerLee = 1.3f, LookFurther = 1000f;

    public struct Island
    {
        public Vector2 centre;
        public float width, lee, reach;
        public int seed;
    }

    public readonly Island[] islands = new Island[MostIslands];
    public int count;
    public Vector2 toward = Vector2.right;
    readonly List<IslandSeen> found = new List<IslandSeen>();
    readonly List<Island> sorted = new List<Island>();

    public static float HalfWidth(IslandSeen p, Vector2 toward)
    {
        var e = p.Extent;
        float outer = Mathf.Max(e.radius * (1f + e.rough * 0.5f), e.reefAt);
        var across = new Vector2(-toward.y, toward.x);
        var u = new Vector2(Mathf.Cos(e.turn), Mathf.Sin(e.turn));
        var v = new Vector2(-u.y, u.x);
        float a = outer * e.stretch * Vector2.Dot(u, across), b = outer * Vector2.Dot(v, across);
        return Mathf.Sqrt(a * a + b * b);
    }

    public static float LeeLength(float halfWidth) => Mathf.Clamp(LeePerWidth * halfWidth, ShortestLee, LongestLee);

    public static Island Of(IslandSeen p, Vector2 toward)
    {
        float w = HalfWidth(p, toward), lee = LeeLength(w);
        return new Island { centre = p.Extent.centre, width = w, lee = lee, reach = lee * ReachPerLee, seed = p.seed };
    }

    public static Vector2 Unit(Vector2 toward) => toward.sqrMagnitude > 1e-6f ? toward.normalized : Vector2.right;

    public void Find(int worldSeed, Vector2 view, Vector2 swellToward)
    {
        toward = Unit(swellToward);
        IslandsSeen.Near(worldSeed, view, LongestLee * ReachPerLee, found);
        sorted.Clear();
        foreach (var p in found)
        {
            var island = Of(p, toward);
            if ((island.centre - view).magnitude < island.reach + LookFurther) sorted.Add(island);
        }
        var at = view;
        var way = toward;
        sorted.Sort((x, y) => Rank(x, way, at).CompareTo(Rank(y, way, at)));
        count = Mathf.Min(sorted.Count, MostIslands);
        for (int i = 0; i < count; i++) islands[i] = sorted[i];
    }

    static float Rank(in Island island, Vector2 toward, Vector2 view)
    {
        bool felt = Lee(island, toward, view) < 1f || Bent(island, toward, view, 1f) + Bent(island, toward, view, -1f) > 0f;
        return (island.centre - view).magnitude / island.reach - (felt ? 10f : 0f);
    }

    public void Set(Vector2 swellToward, params Island[] these)
    {
        toward = Unit(swellToward);
        count = Mathf.Min(these.Length, MostIslands);
        for (int i = 0; i < count; i++) islands[i] = these[i];
    }

    public static float Lee(in Island island, Vector2 toward, Vector2 xz)
    {
        var d = xz - island.centre;
        if (d.sqrMagnitude >= island.reach * island.reach) return 1f;
        float along = Vector2.Dot(d, toward), across = Mathf.Abs(toward.x * d.y - toward.y * d.x);
        float w = island.width, u = Mathf.Clamp01(along / island.lee);
        float behind = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.5f * w, 0.5f * w, along));
        float shadow = w * (1f - 0.5f * u), edge = 0.4f * w + 0.15f * Mathf.Max(along, 0f);
        float inside = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(shadow - edge, shadow + edge, across));
        return 1f - LeeDepth * (1f - u * u) * behind * inside;
    }

    public static float Bent(in Island island, Vector2 toward, Vector2 xz, float side)
    {
        var d = xz - island.centre;
        float r2 = d.sqrMagnitude;
        if (r2 >= island.reach * island.reach) return 0f;
        float along = Vector2.Dot(d, toward), across = side * (toward.x * d.y - toward.y * d.x);
        float r = Mathf.Sqrt(r2), w = island.width;
        float angle = Mathf.Atan2(across, along) * Mathf.Rad2Deg;
        float round = Mathf.InverseLerp(-30f, 10f, angle) * BentInLee + Mathf.InverseLerp(10f, 40f, angle) * (1f - BentInLee);
        round *= 1f - Mathf.InverseLerp(110f, 150f, angle);
        float reach = Mathf.Lerp(BentAside * island.lee, island.reach, Mathf.Clamp01(along / Mathf.Max(r, 1f)));
        float off = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.5f * w, w, r));
        float fall = 1f / (1f + Mathf.Max(r - w, 0f) / (BentFalls * w));
        float fade = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.5f * reach, reach, r));
        return BentShare * round * off * fall * fade;
    }

    public float Lee(Vector2 xz)
    {
        float lee = 1f;
        for (int i = 0; i < count; i++) lee *= Lee(islands[i], toward, xz);
        return lee;
    }

    public float Bent(int island, float side, Vector2 xz) => Bent(islands[island], toward, xz, side);

    public float Crossing(Vector2 xz)
    {
        float sum = 0f;
        for (int i = 0; i < count; i++)
        {
            float l = Bent(islands[i], toward, xz, 1f), r = Bent(islands[i], toward, xz, -1f);
            sum += l * l + r * r;
        }
        return Mathf.Sqrt(sum);
    }

    public static Vector2 BentToward(Vector2 toward, float side)
    {
        float t = BentTurn * Mathf.Deg2Rad, c = Mathf.Cos(t), s = Mathf.Sin(t);
        var across = new Vector2(-toward.y, toward.x);
        return toward * c - across * (side * s);
    }

    public static float BentPhase(in Island island, float side) => Seeded.Side(island.seed, side > 0f) * 6.2831853f;

    public const float OrdinaryWave = 0f, FarSwellWave = 1f;

    public static float BentWave(int island, float side) => 2f + 2f * island + (side > 0f ? 0f : 1f);

    public bool Same(SwellBend other)
    {
        if (other == null || other.count != count || other.toward != toward) return false;
        for (int i = 0; i < count; i++)
            if (other.islands[i].centre != islands[i].centre || other.islands[i].width != islands[i].width) return false;
        return true;
    }

    public void CopyFrom(SwellBend other)
    {
        toward = other.toward;
        count = other.count;
        for (int i = 0; i < count; i++) islands[i] = other.islands[i];
    }

    public float Share(float tag, Vector2 world)
    {
        if (tag < 0.5f) return 1f;
        if (tag < 1.5f) return Lee(world);
        int n = (int)(tag + 0.5f) - 2, island = n / 2;
        return island < count ? Bent(islands[island], toward, world, (n & 1) == 0 ? 1f : -1f) : 0f;
    }

    public (float swell, float crossing) Swell(float openHeight, Vector2 xz) => (openHeight * Lee(xz), openHeight * Crossing(xz));

    public void Pack(float[] into)
    {
        for (int i = 0; i < MostIslands; i++)
        {
            var island = i < count ? islands[i] : default;
            int at = i * NumbersPerIsland * 4;
            into[at] = island.centre.x;
            into[at + 1] = island.centre.y;
            into[at + 2] = island.width;
            into[at + 3] = island.lee;
            into[at + 4] = island.reach;
            into[at + 5] = i < count ? 1f : 0f;
            into[at + 6] = toward.x;
            into[at + 7] = toward.y;
        }
    }
}
