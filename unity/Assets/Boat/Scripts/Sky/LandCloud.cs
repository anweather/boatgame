using System.Collections.Generic;
using UnityEngine;

// The cloud an island makes of its own by day, the sign of land from far off: only a truly high island (HighFrom, and not so narrow that the air goes round it) or a truly wide one (WideFrom) has one, and every other island none at all (Stands; the user, 2026-12-25: a cloud over a small island looks weird). Its foot is the day's own clouds' (Sky.cloudBase), it is never wider than its island (what is seen of it is SeenWide of its reach at most), higher the more the land lifts, a little down the island's own side of it, and no two are alike, by the island's seed. The sky's shaders draw it from these numbers (Sky.LandClouds, _CloudLand4) and are not asked otherwise; whoever promises a cloud over a shore asks Stands (KnownIsles).
public readonly struct LandCloud
{
    public const float HighFrom = 150f, HighWhole = 300f, WideFrom = 600f, WideWhole = 1000f, WarmTops = 0.75f, Least = 0.7f, PerRadius = 2.1f, LeastReach = 120f, SeenWide = 0.85f, NarrowFrom = 60f, NarrowTo = 150f, Aside = 0.45f, LandOfHalf = 0.6f;
    const int Salt = 9371;

    public readonly Vector2 aside;
    public readonly float reach, tops;

    public bool Any => tops > 0f;

    LandCloud(Vector2 aside, float reach, float tops)
    {
        this.aside = aside;
        this.reach = reach;
        this.tops = tops;
    }

    static float Grown(float v, float from, float whole) => v < from ? 0f : Mathf.Lerp(Least, 1f, Mathf.InverseLerp(from, whole, v));

    static float Lifts(float radius, float highest) => Mathf.Max(Grown(highest * Mathf.InverseLerp(NarrowFrom, NarrowTo, radius), HighFrom, HighWhole), Grown(radius, WideFrom, WideWhole) * WarmTops);

    public static bool Stands(float radius, float highest) => Lifts(radius, highest) > 0f;

    public static LandCloud Of(int seed, float radius, float highest, float mostTops, float mostReach)
    {
        float lifts = Lifts(radius, highest);
        if (lifts <= 0f) return default;
        float U(int k) => Seeded.Unit(seed, k, Salt);
        float reach = Mathf.Clamp(PerRadius * radius * Mathf.Lerp(0.85f, 1.1f, U(1)), LeastReach, mostReach), way = U(2) * Mathf.PI * 2f;
        return new LandCloud(new Vector2(Mathf.Cos(way), Mathf.Sin(way)) * (Mathf.Min(radius, reach) * Aside * U(3)), reach, mostTops * lifts * Mathf.Lerp(0.72f, 1f, U(4)));
    }

    public static float HighestOf(IslandSeen island) => Mathf.Max(island.peak, Mathf.Max(island.Tall ? island.TallHighest : 0f, island.Grown ? island.GrownHighest : 0f));

    public static float RadiusOf(IslandSeen island) => Mathf.Max(island.radius, island.Grown || island.Tall ? island.half * LandOfHalf : 0f);

    public static LandCloud Of(IslandSeen island, float mostTops, float mostReach) => Of(island.seed, RadiusOf(island), HighestOf(island), mostTops, mostReach);

    public static void Over(List<IslandSeen> lands, List<LandCloud> clouds, float mostTops, float mostReach)
    {
        clouds.Clear();
        for (int i = lands.Count - 1; i >= 0; i--)
            if (!Of(lands[i], mostTops, mostReach).Any) lands.RemoveAt(i);
        foreach (var land in lands) clouds.Add(Of(land, mostTops, mostReach));
    }

    public Vector4 Laid(Vector2 centre, float day) => new(centre.x + aside.x, centre.y + aside.y, 1f / (reach * reach), tops * day);
}
