using System.Collections.Generic;
using UnityEngine;

// The islands' sizes (D63), given once the sea is laid out (D33) and its five cities' islands are known: a square of the big lands keeps one island of its cluster, made large, huge, broad or vast; a lone island anywhere else takes its class from the roll it already had, against shares with fewer islets and more of the big; an archipelago keeps its cluster as it was laid, and so do home's waters, the raft's reach round home (HomeWaters), where the first asks and the first voyages are paced. A city's island, and the one passed over for a city nearer home, is left as it was laid and has its square to itself, to grow in (CityIslands). An island made bigger stays where it stood but for what it needs to keep inside its square, off the hand-made islands and off the straight way from home to the nearest city, and takes the next class down until it does; it never holds a great city, so the cities stay where they were. A biome that carries no hills, and the sleeping giant, are never broad or vast.
public static class IslandSizes
{
    public const float WayClear = 400f, CityRoom = 3400f, HomeWaters = 12000f, VastApart = 14000f;
    public const int Salt = 95;

    static readonly (IslandScale scale, float below)[] Lone =
    {
        (IslandScale.Islet, 0.06f), (IslandScale.Small, 0.2f), (IslandScale.Medium, 0.46f), (IslandScale.Large, 0.73f), (IslandScale.Huge, 0.9f), (IslandScale.Broad, 0.97f), (IslandScale.Vast, 1f),
    };

    static readonly (IslandScale scale, float below)[] InBigLands =
    {
        (IslandScale.Large, 0.25f), (IslandScale.Huge, 0.55f), (IslandScale.Broad, 0.84f), (IslandScale.Vast, 1f),
    };

    static IslandScale Of((IslandScale scale, float below)[] shares, float roll)
    {
        foreach (var (scale, below) in shares)
            if (roll < below) return scale;
        return shares[shares.Length - 1].scale;
    }

    public static List<PlacedIsland> Given(int worldSeed, List<PlacedIsland> laid, IList<Vector3> avoid)
    {
        var (chosen, passedOver) = WorldSites.CitiesOf(worldSeed, laid);
        var cities = new HashSet<int>(chosen);
        var asLaid = new HashSet<int>(chosen) { passedOver };
        var alone = new HashSet<Vector2Int>();
        var home = World.HomeCentre;
        var port = home;
        float nearest = float.MaxValue;
        foreach (var p in laid)
        {
            if (asLaid.Contains(p.key)) alone.Add(new Vector2Int(p.i, p.j));
            if (!cities.Contains(p.key)) continue;
            float d = World.Distance(p.centre, home);
            if (d >= nearest) continue;
            nearest = d;
            port = home + World.Offset(home, p.centre);
        }
        var towns = new List<Vector3>(avoid ?? new List<Vector3>());
        foreach (var p in laid)
            if (cities.Contains(p.key)) towns.Add(new Vector3(p.centre.x, p.centre.y, CityRoom));
        var given = new List<PlacedIsland>();
        var vast = new List<Vector2>();
        foreach (var p in laid)
        {
            bool city = asLaid.Contains(p.key);
            if (!city && alone.Contains(new Vector2Int(p.i, p.j))) continue;
            if (!city && p.sea == Seascape.BigLands && p.k > 0) continue;
            given.Add(p);
            if (city || p.sea == Seascape.Archipelago || World.Distance(p.centre, home) < HomeWaters) continue;
            var want = p.sea == Seascape.BigLands ? Of(InBigLands, Seeded.Unit(worldSeed, p.key, Salt)) : Of(Lone, Seeded.Plan(p.recipe.seed, 20));
            Resize(p, want, towns, home, port, vast);
        }
        return given;
    }

    static void Resize(PlacedIsland p, IslandScale want, IList<Vector3> avoid, Vector2 home, Vector2 port, List<Vector2> vast)
    {
        if (IslandRecipe.Big(want) && !IslandValleys.Suits(p.recipe.biome)) want = IslandScale.Huge;
        for (; want > p.recipe.scale; want--)
        {
            if (want == IslandScale.Vast && vast.Exists(v => World.Distance(v, p.centre) < VastApart)) continue;
            var r = p.recipe.Resized(want);
            float reach = r.LandReach, room = IslandRecipe.Square * 0.5f - reach - IslandLayout.Apart * 0.5f;
            if (room < 0f) continue;
            var middle = WorldSites.Middle(new Vector2Int(p.i, p.j));
            var off = p.centre - middle;
            var at = middle + new Vector2(Mathf.Clamp(off.x, -room, room), Mathf.Clamp(off.y, -room, room));
            if (!Clear(at, reach, avoid, home, port)) continue;
            p.recipe = r;
            p.centre = at;
            p.resized = true;
            if (want == IslandScale.Vast) vast.Add(at);
            return;
        }
    }

    static bool Clear(Vector2 at, float reach, IList<Vector3> avoid, Vector2 home, Vector2 port)
    {
        foreach (var a in avoid)
            if (World.Distance(new Vector2(a.x, a.y), at) < a.z + reach + IslandLayout.Apart) return false;
        var way = port - home;
        var to = World.Offset(home, at);
        float t = way.sqrMagnitude > 1f ? Mathf.Clamp01(Vector2.Dot(to, way) / way.sqrMagnitude) : 0f;
        return (way * t - to).magnitude >= reach + WayClear;
    }
}
