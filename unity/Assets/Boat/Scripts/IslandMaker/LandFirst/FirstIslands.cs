using System;
using System.Collections.Generic;
using UnityEngine;

// Which island a great city made land first stands on (#1794): its recipe says what the land is like, and a fixed list of seeds is gone through in the same order for every player until one has room among its neighbours and takes a city with a slip for the ship; then the land that feeds it is grown behind it as behind every other city (CityIslands). What was planned to find that out is kept for whoever settles the island. No seed of the list takes one: null, and the city is today's.
public sealed class FirstTried
{
    public bool takes;
    public Vector2 shore, seaward;
    public float behind;
}

public static class FirstIslands
{
    public const int Turns = 12;

    public static string PrintOf(CityOrder order, IslandRecipe bare) => $"{LandFirst.By.PrintOf(order.theme)}/{bare.seed}/{bare.radius:R}/{order.key}/{order.weatherFrom.x:R},{order.weatherFrom.y:R}/{order.name}";

    static FirstTried Of(CityOrder order, int worldSeed, int turn)
    {
        string key = $"{LandFirst.By.PrintOf(order.theme)}/{worldSeed}/{order.key}/{turn}";
        return LandFirst.Memory.tried.GetOrAdd(key, _ => new Lazy<FirstTried>(() => Try(order, worldSeed, turn))).Value;
    }

    static FirstTried Try(CityOrder order, int worldSeed, int turn)
    {
        var recipe = LandFirst.By.Island(order.theme, worldSeed, order.key, turn);
        var laid = Whole(new IslandShape(recipe), order);
        if (laid == null) return new FirstTried();
        LandFirst.Memory.ready[PrintOf(order, recipe)] = laid;
        return new FirstTried { takes = true, shore = laid.plan.quay, seaward = laid.plan.seaward, behind = laid.townsBehind };
    }

    public static LaidFirst Laid(IslandShape bare, CityOrder order) => LandFirst.Memory.ready.TryRemove(PrintOf(order, bare.recipe), out var laid) ? laid : Whole(new IslandShape(bare.recipe), order);

    static LaidFirst Whole(IslandShape shape, CityOrder order)
    {
        var laid = LandFirst.By.Lay(shape, order);
        if (laid == null || laid.plan.ships != null) return laid;
        var on = new IslandShape(shape.recipe) { worn = laid.ground, beds = laid.beds };
        FittedOut.Finish(on, laid.plan, order.key);
        laid.works = new List<Earthwork>(on.works);
        return order.theme.shipyard && laid.plan.slip is not { Holds: true } ? null : laid;
    }

    public static void Ahead(List<CityOrder> cities, int worldSeed)
    {
        var unknown = cities.FindAll(c => !ChoicesKept.Holds(c.theme, KeyOf(c, worldSeed)));
        LowWork.For(0, unknown.Count, k => Of(unknown[k], worldSeed, 0));
    }

    static string KeyOf(CityOrder order, int worldSeed) => $"{order.theme.id}/{worldSeed}/{order.key}";

    public static List<string> Lines()
    {
        var said = new List<string>(LandFirst.Memory.lines.Values);
        said.Sort(StringComparer.Ordinal);
        return said;
    }

    public static IslandRecipe For(CityOrder order, int worldSeed, Vector2 centre, Vector2Int square, List<Vector3> room, string among)
    {
        string key = KeyOf(order, worldSeed), at = IslandsKept.Short(among);
        return LandFirst.Memory.chosen.GetOrAdd($"{key}/{at}/{LandFirst.By.PrintOf(order.theme)}", _ =>
        {
            var found = ChoicesKept.Of(order.theme, key, at, turn => LandFirst.By.Island(order.theme, worldSeed, order.key, turn), () => Choose(order, worldSeed, centre, square, room));
            LandFirst.Memory.lines[key] = ChoicesKept.Line(order.theme, key, at, found);
            return found;
        })?.recipe.Copied();
    }

    static FirstIsland Choose(CityOrder order, int worldSeed, Vector2 centre, Vector2Int square, List<Vector3> room)
    {
        for (int turn = 0; turn < Turns; turn++)
        {
            var recipe = LandFirst.By.Island(order.theme, worldSeed, order.key, turn);
            if (room.Exists(o => new Vector2(o.x, o.y).magnitude - o.z < recipe.LandReach)) continue;
            var t = Of(order, worldSeed, turn);
            if (!t.takes) continue;
            return new FirstIsland { turn = turn, recipe = CityIslands.Grows(order.theme) ? CityIslands.Outward(recipe, t.shore, t.seaward, centre, square, room, t.behind) : recipe };
        }
        return null;
    }
}
