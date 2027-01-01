using System.Collections.Generic;
using UnityEngine;

// Which islands of a world have the pass through broken ledges (704, -ledges-pass), and it given to them: of the wooded kinds with a hill high enough and no city, in an order of the world's own seed, the first Most whose hillside already climbs as the pass does with the sea seen from its crest and nobody living near (LedgesSpot). Asked once a world, on whichever worker first needs it. The island's planting keeps off the way and the faces.
public static class LedgesSites
{
    public const int Most = 2, Asks = 14;
    public const float Smallest = 90f, Lowest = 18f, OffHomes = 60f, OffWater = 16f, WayClear = 4.6f, FaceClear = 3.2f, TopClear = 5.5f, LooksEvery = 3f, LooksFor = 12f, SheerFrom = 0.7f;
    static readonly string[] Wooded = { "pines", "jungle", "bamboo", "moor", "downs", "palms", "thorn" };
    static readonly Dictionary<int, Dictionary<int, LedgesSpot>> chosen = new();

    public static List<PlacedIsland> Could(int seed, IReadOnlyList<PlacedIsland> placed, System.Func<PlacedIsland, bool> free)
    {
        var all = new List<PlacedIsland>();
        foreach (var p in placed)
            if (System.Array.IndexOf(Wooded, p.recipe.biome.id) >= 0 && p.recipe.radius >= Smallest && p.recipe.peak >= Lowest && free(p)) all.Add(p);
        float Rank(PlacedIsland p) => Seeded.Unit(seed, p.key, 7044);
        all.Sort((a, b) => Rank(a).CompareTo(Rank(b)) is var by && by != 0 ? by : a.key.CompareTo(b.key));
        return all;
    }

    public static IReadOnlyDictionary<int, LedgesSpot> In(MadeIslands source, int seed)
    {
        lock (chosen)
        {
            if (chosen.TryGetValue(seed, out var known)) return known;
            var found = new Dictionary<int, LedgesSpot>();
            if (IslandWorld.Current.Ledges is { } kept)
            {
                var pass = new LedgesPass(kept);
                var could = Could(seed, source.PlacedIn(seed), p => source.GrantOf(seed, p) != SiteGrant.City && !GreatFallSite.Is(source, seed, p));
                for (int k = 0; k < Mathf.Min(could.Count, Asks) && found.Count < Most; k++)
                    if (On(source, seed, could[k], pass) is { } spot) found[could[k].key] = spot;
            }
            return chosen[seed] = found;
        }
    }

    static LedgesSpot On(MadeIslands source, int seed, PlacedIsland p, LedgesPass pass)
    {
        var (shape, sites) = source.SettledOf(seed, p);
        bool Free(Vector2 at) => !Sheer(shape.Height, at) && !sites.sites.Exists(s => (s.at - at).magnitude < OffHomes) && !shape.rivers.Exists(r => r.plan.river.Exists(q => (q.at - at).sqrMagnitude < OffWater * OffWater));
        return LedgesSpot.Of(pass, shape.Height, p.recipe.Reach, Free);
    }

    static bool Sheer(System.Func<Vector2, float> height, Vector2 at)
    {
        for (int k = 0; k < 8; k++)
        {
            var way = new Vector2(Mathf.Cos(k * Mathf.PI / 4f), Mathf.Sin(k * Mathf.PI / 4f));
            float before = height(at);
            for (float off = LooksEvery; off <= LooksFor; off += LooksEvery)
            {
                float here = height(at + way * off);
                if (Mathf.Abs(here - before) > SheerFrom * LooksEvery) return true;
                before = here;
            }
        }
        return false;
    }

    public static LedgesSpot SpotOf(MadeIslands source, int seed, PlacedIsland p) => IslandWorld.Current.LedgesPasses && In(source, seed).TryGetValue(p.key, out var spot) ? spot : null;

    public static void Give(IslandPlan plan, LedgesSpot spot)
    {
        if (spot == null || IslandWorld.Current.Ledges is not { } kept) return;
        var land = new LedgesGround(plan.made, kept, new LedgesPass(kept), spot, plan.laid);
        plan.made = land;
        if (plan.planted is not { } planted) return;
        var way = land.Way(plan.seed);
        for (int k = 4; k < way.line.Count; k += 4) planted.Add(way.line[k - 4], way.line[k], WayClear);
        planted.rounds.Add(new PlantedIsland.Round { at = way.line[way.line.Count - 1], reach = TopClear });
        for (float x = -26f; x <= 26f; x += 4f) planted.rounds.Add(new PlantedIsland.Round { at = spot.World(new Vector2(x, 0.013f * x * x + 1.2f)), reach = FaceClear });
    }
}
