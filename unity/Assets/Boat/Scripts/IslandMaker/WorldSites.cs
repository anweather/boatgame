using System.Collections.Generic;
using UnityEngine;

// Which islands may hold a great site, over the whole world (D27). Five great cities stand round the world, one in each fifth of it east to west and turn about north and south of the middle, each on the island nearest its mark, a large island before a medium one up to 30 km nearer, and one always on the back of a sleeping giant (the giant city, the user's wish); then every other island that would be a destination keeps its great site only if no island in a neighbouring square already has one (two squares round a city), taken in an order fixed by the seed, so great sites spread evenly. The cities are joined by sea lanes, each city to its two nearest, and traders sail each lane on a timetable from the seed: where a trader is is a sum of the time.
public enum SiteGrant
{
    Own,
    None,
    Great,
    City,
}

public sealed class SeaLane
{
    public Vector2Int from, to;
    public float km;
    public int traders;
}

public sealed class WorldSites
{
    public const int Cities = 5, CityClear = 2, GreatClear = 1;
    public const float LargeIsWorth = 30000f;
    public const string GiantBiome = "giant";
    public const float GiantRoomIsWorth = 80f;
    public const float TraderMetresASecond = 3f, DwellSeconds = 6f * 3600f;

    public readonly int worldSeed;
    public readonly Dictionary<Vector2Int, SiteGrant> grants = new();
    public readonly List<Vector2Int> cities = new();
    public readonly List<SeaLane> lanes = new();

    WorldSites(int worldSeed) => this.worldSeed = worldSeed;

    public SiteGrant GrantOf(int i, int j) => grants.TryGetValue(new Vector2Int(i, j), out var g) ? g : SiteGrant.None;

    public static Vector2 Middle(Vector2Int square) => new Vector2(square.x * IslandRecipe.Square, square.y * IslandRecipe.Square);

    public static int Apart(Vector2Int a, Vector2Int b)
    {
        int dx = Mathf.Abs(a.x - b.x) % World.SquaresAround;
        dx = Mathf.Min(dx, World.SquaresAround - dx);
        return Mathf.Max(dx, Mathf.Abs(a.y - b.y));
    }

    public static WorldSites Make(int worldSeed, System.Func<int, int, bool> holdsIsland)
    {
        var w = new WorldSites(worldSeed);
        var squares = new List<(Vector2Int at, IslandRecipe recipe, float key)>();
        int west = -World.SquaresAround / 2, south = -World.SquaresNorthSouth / 2;
        for (int j = south; j < south + World.SquaresNorthSouth; j++)
            for (int i = west; i < west + World.SquaresAround; i++)
            {
                if ((i == 0 && j == 0) || !holdsIsland(i, j)) continue;
                squares.Add((new Vector2Int(i, j), IslandRecipe.Roll(worldSeed, i, j), Seeded.Unit(worldSeed, IslandRecipe.Key(i, j), 61)));
            }
        float shift = Seeded.Unit(worldSeed, 7, 62);
        var marks = new List<Vector2>();
        for (int k = 0; k < Cities; k++)
        {
            float x = World.West + (k + 0.25f + 0.5f * shift) * World.Around / Cities;
            float y = (k % 2 == 0 ? 1f : -1f) * World.NorthSouth * (0.2f + 0.1f * Seeded.Unit(worldSeed, k, 63));
            marks.Add(new Vector2(x, y));
        }
        int giantMark = -1;
        float giantKm = float.MaxValue;
        Vector2Int giant = default;
        foreach (var s in squares)
        {
            if (s.recipe.biome.id != GiantBiome || SiteRules.SizeOf(s.recipe.EstimatedLand) < SiteSize.Small) continue;
            for (int k = 0; k < marks.Count; k++)
            {
                float km = World.Distance(marks[k], Middle(s.at)) - Mathf.Sqrt(s.recipe.EstimatedLand) * GiantRoomIsWorth;
                if (km < giantKm)
                {
                    giantKm = km;
                    giantMark = k;
                    giant = s.at;
                }
            }
        }
        if (giantMark >= 0)
        {
            w.cities.Add(giant);
            w.grants[giant] = SiteGrant.City;
        }
        for (int k = 0; k < Cities; k++)
        {
            if (k == giantMark) continue;
            var mark = marks[k];
            Vector2Int best = default;
            float bestKm = float.MaxValue;
            foreach (var s in squares)
            {
                var size = SiteRules.SizeOf(s.recipe.EstimatedLand);
                if (size < SiteSize.Medium) continue;
                bool crowded = false;
                foreach (var c in w.cities) crowded |= Apart(c, s.at) <= CityClear * 2;
                if (crowded) continue;
                float km = World.Distance(mark, Middle(s.at)) + (size == SiteSize.Large ? 0f : LargeIsWorth);
                if (km < bestKm)
                {
                    bestKm = km;
                    best = s.at;
                }
            }
            if (bestKm == float.MaxValue) continue;
            w.cities.Add(best);
            w.grants[best] = SiteGrant.City;
        }
        squares.Sort((a, b) => a.key.CompareTo(b.key));
        foreach (var s in squares)
        {
            if (w.grants.ContainsKey(s.at)) continue;
            if (SiteRules.ProfileOf(s.recipe) != IslandProfile.Destination)
            {
                w.grants[s.at] = SiteGrant.None;
                continue;
            }
            bool clear = true;
            foreach (var kv in w.grants)
            {
                if (kv.Value == SiteGrant.None) continue;
                int apart = Apart(kv.Key, s.at);
                if (apart <= GreatClear || (kv.Value == SiteGrant.City && apart <= CityClear)) clear = false;
            }
            w.grants[s.at] = clear ? SiteGrant.Great : SiteGrant.None;
        }
        w.Join();
        return w;
    }

    void Join()
    {
        var seen = new HashSet<(int, int)>();
        for (int a = 0; a < cities.Count; a++)
        {
            var near = new List<int>();
            for (int b = 0; b < cities.Count; b++)
                if (b != a) near.Add(b);
            near.Sort((x, y) => World.Distance(Middle(cities[a]), Middle(cities[x])).CompareTo(World.Distance(Middle(cities[a]), Middle(cities[y]))));
            for (int n = 0; n < Mathf.Min(2, near.Count); n++)
            {
                int b = near[n];
                var key = (Mathf.Min(a, b), Mathf.Max(a, b));
                if (!seen.Add(key)) continue;
                float km = World.Distance(Middle(cities[a]), Middle(cities[b])) / 1000f;
                lanes.Add(new SeaLane { from = cities[key.Item1], to = cities[key.Item2], km = km, traders = 1 + (int)(Seeded.Unit(worldSeed, key.Item1 * 8 + key.Item2, 64) * 2.99f) });
            }
        }
    }

    public float Round(SeaLane lane) => 2f * (lane.km * 1000f / TraderMetresASecond + DwellSeconds);

    public Vector2 TraderAt(SeaLane lane, int trader, double time, out bool docked)
    {
        float round = Round(lane);
        double phase = time / round + trader / (double)lane.traders + Seeded.Unit(worldSeed, lane.from.x * 97 + lane.to.x, 65 + lane.to.y);
        float t = (float)(phase - System.Math.Floor(phase)) * round;
        float sail = lane.km * 1000f / TraderMetresASecond;
        var a = Middle(lane.from);
        var b = World.Near(Middle(lane.to), a);
        docked = true;
        if (t < DwellSeconds) return World.Wrap(a);
        t -= DwellSeconds;
        docked = false;
        if (t < sail) return World.Wrap(Vector2.Lerp(a, b, t / sail));
        t -= sail;
        docked = true;
        if (t < DwellSeconds) return World.Wrap(b);
        t -= DwellSeconds;
        docked = false;
        return World.Wrap(Vector2.Lerp(b, a, t / sail));
    }
}
