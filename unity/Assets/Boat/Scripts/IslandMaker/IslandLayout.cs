using System.Collections.Generic;
using UnityEngine;

// Where the islands are (D33, D63): the sea is cut into seascapes by a broad pattern from the seed that wraps with the world, ranked so each holds its share: open ocean, where a square seldom holds an island, a lone landmark; scattered seas, two in five holding one; big lands, one big island to a square; and archipelagos, where a square holds a cluster of three to seven islands a few hundred metres to a few kilometres apart round a main one, most of them small, most sharing its biome. Islands keep their land apart, and clear of the hand-made ones the caller names. The squares round home are scattered seas. The sizes are given last, by IslandSizes.
public enum Seascape
{
    Open,
    Scattered,
    Archipelago,
    BigLands,
}

public sealed class PlacedIsland
{
    public int key, i, j, k;
    public Vector2 centre;
    public Seascape sea;
    public IslandRecipe recipe, asPlaced;
    public bool resized;
    public Vector2? asLaid;

    public Vector2 Laid => asLaid ?? centre;

    public Vector2Int StandsIn => asLaid == null ? new Vector2Int(i, j) : new Vector2Int(Mathf.FloorToInt(World.Wrap(centre.x) / IslandRecipe.Square + 0.5f), Mathf.FloorToInt(centre.y / IslandRecipe.Square + 0.5f));
}

public static class IslandLayout
{
    public const float OpenShare = 0.55f, CrowdedShare = 0.1f, ArchipelagoShare = 0.03f, BigLandsShare = CrowdedShare - ArchipelagoShare, OpenHolds = 0.05f, ScatteredHolds = 0.4f, PatternKm = 80f, Wander = 1000f, Apart = 250f;
    public const int FewestInCluster = 3, MostInCluster = 7;

    public static System.Action<int, List<PlacedIsland>, IList<Vector3>> Moved => IslandChains.On ? IslandChains.Lay : null;

    static readonly Dictionary<int, Dictionary<Vector2Int, Seascape>> seas = new();

    public static Seascape SeaOf(int worldSeed, int i, int j) => Seas(worldSeed).TryGetValue(new Vector2Int(i, j), out var s) ? s : Seascape.Open;

    static bool InTheCanoesReach(Vector2Int at) => World.Distance(WorldSites.Middle(at), World.HomeCentre) < WorldSites.HomeCityWithinKm * 1000f + IslandRecipe.Square * 0.5f;

    static float Pattern(int worldSeed, int i, int j)
    {
        float cell = PatternKm * 1000f;
        int period = Mathf.Max(1, Mathf.RoundToInt(World.Around / cell));
        cell = World.Around / period;
        float fx = (i * IslandRecipe.Square - World.West) / cell, fz = j * IslandRecipe.Square / cell;
        int ix = Mathf.FloorToInt(fx), iz = Mathf.FloorToInt(fz);
        float tx = fx - ix, tz = fz - iz;
        tx = tx * tx * (3f - 2f * tx);
        tz = tz * tz * (3f - 2f * tz);
        float V(int a, int b) => Seeded.Unit(worldSeed, IslandRecipe.Key(((a % period) + period) % period, b), 81);
        float broad = Mathf.Lerp(Mathf.Lerp(V(ix, iz), V(ix + 1, iz), tx), Mathf.Lerp(V(ix, iz + 1), V(ix + 1, iz + 1), tx), tz);
        return broad + 0.25f * (Seeded.Unit(worldSeed, IslandRecipe.Key(i, j), 82) - 0.5f);
    }

    static Dictionary<Vector2Int, Seascape> Seas(int worldSeed)
    {
        lock (seas)
        {
            if (seas.TryGetValue(worldSeed, out var known)) return known;
            var all = new List<(Vector2Int at, float v)>();
            int west = -World.SquaresAround / 2, south = -World.SquaresNorthSouth / 2;
            for (int j = south; j < south + World.SquaresNorthSouth; j++)
                for (int i = west; i < west + World.SquaresAround; i++) all.Add((new Vector2Int(i, j), Pattern(worldSeed, i, j)));
            all.Sort((a, b) => a.v.CompareTo(b.v));
            var made = new Dictionary<Vector2Int, Seascape>();
            for (int n = 0; n < all.Count; n++)
            {
                float rank = n / (float)all.Count;
                var at = all[n].at;
                made[at] = Mathf.Abs(at.x) <= 1 && Mathf.Abs(at.y) <= 1 ? Seascape.Scattered : rank < OpenShare ? Seascape.Open : rank >= 1f - ArchipelagoShare ? Seascape.Archipelago : rank >= 1f - CrowdedShare ? (InTheCanoesReach(at) ? Seascape.Archipelago : Seascape.BigLands) : Seascape.Scattered;
            }
            seas[worldSeed] = made;
            return made;
        }
    }

    public static List<PlacedIsland> All(int worldSeed, IList<Vector3> avoid = null) => All(worldSeed, avoid, Moved);

    public static List<PlacedIsland> All(int worldSeed, IList<Vector3> avoid, System.Action<int, List<PlacedIsland>, IList<Vector3>> moved)
    {
        var placed = new List<PlacedIsland>();
        int west = -World.SquaresAround / 2, south = -World.SquaresNorthSouth / 2;
        for (int j = south; j < south + World.SquaresNorthSouth; j++)
            for (int i = west; i < west + World.SquaresAround; i++) In(worldSeed, i, j, avoid, placed);
        var given = IslandSizes.Given(worldSeed, placed, avoid);
        moved?.Invoke(worldSeed, given, avoid);
        return given;
    }

    static void In(int worldSeed, int i, int j, IList<Vector3> avoid, List<PlacedIsland> into)
    {
        if (i == 0 && j == 0) return;
        var sea = SeaOf(worldSeed, i, j);
        int square = IslandRecipe.Key(i, j);
        float U(int k) => Seeded.Unit(worldSeed, square, 90 + k);
        var middle = new Vector2(i * IslandRecipe.Square, j * IslandRecipe.Square);
        var mine = new List<PlacedIsland>();
        bool Clear(Vector2 at, float reach)
        {
            foreach (var o in mine)
                if ((o.centre - at).magnitude < o.recipe.LandReach + reach + Apart) return false;
            if (avoid != null)
                foreach (var a in avoid)
                    if (World.Distance(new Vector2(a.x, a.y), at) < a.z + reach + Apart) return false;
            float edge = IslandRecipe.Square * 0.5f - reach - Apart * 0.5f;
            var off = at - middle;
            return Mathf.Abs(off.x) <= edge && Mathf.Abs(off.y) <= edge;
        }
        if (sea != Seascape.Archipelago && sea != Seascape.BigLands)
        {
            if (U(0) >= (sea == Seascape.Open ? OpenHolds : ScatteredHolds)) return;
            var r = IslandRecipe.Roll(worldSeed, i, j);
            for (int t = 0; t < 6; t++)
            {
                var at = middle + new Vector2((U(1 + t * 2) - 0.5f) * 2f * Wander, (U(2 + t * 2) - 0.5f) * 2f * Wander);
                if (!Clear(at, r.LandReach)) continue;
                mine.Add(new PlacedIsland { key = square * 16, i = i, j = j, k = 0, centre = at, sea = sea, recipe = r });
                break;
            }
            into.AddRange(mine);
            return;
        }
        int want = FewestInCluster + (int)(U(20) * (MostInCluster - FewestInCluster + 1));
        float family = U(21);
        var hub = middle + new Vector2((U(22) - 0.5f) * Wander, (U(23) - 0.5f) * Wander);
        for (int k = 0; k < want; k++)
        {
            var scale = k == 0 ? (U(30) < 0.6f ? IslandScale.Medium : IslandScale.Large) : U(30 + k) < 0.45f ? IslandScale.Islet : U(30 + k) < 0.85f ? IslandScale.Small : IslandScale.Medium;
            var r = IslandRecipe.Roll(worldSeed, i, j, k, scale, U(40 + k) < 0.7f ? family : -1f);
            for (int t = 0; t < 12; t++)
            {
                float a = U(50 + k * 13 + t) * Mathf.PI * 2f, d = k == 0 ? 0f : Mathf.Lerp(400f, 2600f, U(60 + k * 13 + t));
                var at = hub + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * d;
                if (!Clear(at, r.LandReach)) continue;
                mine.Add(new PlacedIsland { key = square * 16 + k, i = i, j = j, k = k, centre = at, sea = sea, recipe = r });
                break;
            }
        }
        into.AddRange(mine);
    }
}
