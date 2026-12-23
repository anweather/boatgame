using System.Collections.Generic;
using UnityEngine;

// The wind's shadow behind a tall island (experiment #1183; off unless -wind-shadow, the wind unchanged): downwind of its high ground the wind falls to Lowest of itself by FullFrom island heights, holds to EasesFrom and is back by BackBy, as wide as the land across the wind; at the shadow's edges the gusts swing harder and the wind turns in toward the lee. Plain sums of place from the island's plan and the wind's way; Sea finds the few islands near the view, and the sails, the pennant and the wind's lines feel it through Sea.WindAt.
public sealed class WindShadow
{
    public const string Flag = "-wind-shadow";
    public const int MostIslands = 4;
    public const float Lowest = 0.33f, FullFrom = 4f, EasesFrom = 10f, BackBy = 25f, LeastHeight = 8f;
    public const float EdgeShare = 0.3f, EdgeGusts = 1.5f, EdgeTurn = 20f, LeastGust = 0.35f, LookFurther = 1500f, LookAround = 10000f;

    public static bool On = CommandLine.Has(Flag);

    public struct Island
    {
        public Vector2 centre, along;
        public float length, width, height;
        public int seed;
    }

    public struct Felt
    {
        public float share, edge, turn;

        public static Felt Open => new Felt { share = 1f };
    }

    public readonly Island[] islands = new Island[MostIslands];
    public int count;
    readonly List<IslandSeen> found = new List<IslandSeen>();
    readonly List<Island> sorted = new List<Island>();

    public static Island Of(IslandSeen p)
    {
        var e = p.Extent;
        float land = e.radius * (1f + e.rough * 0.5f);
        return new Island { centre = e.centre, along = new Vector2(Mathf.Cos(e.turn), Mathf.Sin(e.turn)), length = land * e.stretch, width = land, height = e.peak, seed = p.seed };
    }

    public static float HalfWidth(in Island island, Vector2 toward)
    {
        var across = new Vector2(-toward.y, toward.x);
        float a = island.length * Vector2.Dot(island.along, across), b = island.width * (island.along.x * across.y - island.along.y * across.x);
        return Mathf.Sqrt(a * a + b * b);
    }

    public static float Widest(in Island island) => Mathf.Max(island.length, island.width);

    public static bool Casts(in Island island) => island.height >= LeastHeight && Widest(island) > 0f;

    public static float Length(in Island island) => BackBy * island.height;

    public void Find(int worldSeed, Vector2 view)
    {
        IslandsSeen.Near(worldSeed, view, LookAround, found);
        sorted.Clear();
        foreach (var p in found)
        {
            var island = Of(p);
            if (Casts(island) && (island.centre - view).magnitude < Length(island) + Widest(island) + LookFurther) sorted.Add(island);
        }
        var at = view;
        sorted.Sort((x, y) => ((x.centre - at).magnitude - Length(x)).CompareTo((y.centre - at).magnitude - Length(y)));
        count = Mathf.Min(sorted.Count, MostIslands);
        for (int i = 0; i < count; i++) islands[i] = sorted[i];
    }

    public void Set(params Island[] these)
    {
        count = Mathf.Min(these.Length, MostIslands);
        for (int i = 0; i < count; i++) islands[i] = these[i];
    }

    public static Felt At(in Island island, Vector2 toward, Vector2 xz)
    {
        if (!Casts(island) || toward.sqrMagnitude < 1e-8f) return Felt.Open;
        var t = toward.normalized;
        var across = new Vector2(-t.y, t.x);
        var d = xz - island.centre;
        float heights = Vector2.Dot(d, t) / island.height, aside = Vector2.Dot(d, across);
        float along = S(0f, FullFrom, heights) * (1f - S(EasesFrom, BackBy, heights));
        if (along <= 0f) return Felt.Open;
        float half = HalfWidth(island, t), soft = Mathf.Max(EdgeShare * half, 1f);
        float inside = 1f - S(half - soft, half + soft, Mathf.Abs(aside));
        float edge = 4f * inside * (1f - inside) * along;
        return new Felt
        {
            share = 1f - (1f - Lowest) * along * inside,
            edge = edge,
            turn = Mathf.Sign(aside) * EdgeTurn * edge,
        };
    }

    public Felt At(Vector2 toward, Vector2 xz)
    {
        var felt = Felt.Open;
        for (int i = 0; i < count; i++)
        {
            var one = At(islands[i], toward, xz);
            if (one.share < felt.share) felt.share = one.share;
            if (one.edge > felt.edge)
            {
                felt.edge = one.edge;
                felt.turn = one.turn;
            }
        }
        return felt;
    }

    public static float Gust(float gust, float edge) => Mathf.Clamp(1f + (gust - 1f) * (1f + EdgeGusts * edge), LeastGust, WindGusts.MostOfTheWind);

    public static Vector3 Apply(Vector3 wind, float gust, Felt felt)
    {
        if (felt.share >= 1f && felt.edge <= 0f) return wind * gust;
        return Quaternion.Euler(0f, felt.turn, 0f) * wind * (felt.share * Gust(gust, felt.edge));
    }

    public Vector3 WindAt(Vector3 wind, float gust, Vector3 at) => Apply(wind, gust, At(new Vector2(wind.x, wind.z), new Vector2(at.x, at.z)));

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
