using System;
using UnityEngine;
using static ChalkFloors;
using static ChalkHomes;
using static ChalkStores;

// The kinds of building of the chalk quarter (docs/design/cities/chalk/architecture.md; the study's kinds.md), each a building kit recipe made from the plan's building and the ground under it: the flint house (gable or long side to the street, two or three floors, its shop front if it has a trade, its upper floors out over the street), the row cottage (one low room and a loft under a deep thatch), the wool store (oak boards on sarsen staddles, its hoist over the street), the cloth works (a stone floor below and an open drying gallery above: the loom house and the dye house) and the wool hall; and the yard's and the edge's own: the mould loft, the open shed (tar house, smithy), the windmill and the watch tower. The front, z = 0, is on the street; y = 0 is the building's own floor. What stands in the rooms is ChalkRooms'. A building once made is kept and handed out again, never emptied: its key is all it is made from.
public static class ChalkQuarterKit
{
    public const string Id = "chalk", House = "flint house", Cottage = "row cottage", Store = "wool store", Works = "cloth works", Hall = "great wool hall", Loft = "mould loft", Shed = "yard shed", Mill = "post mill", Tower = "watch tower";
    public static readonly string[] Kinds = { House, Cottage, Store, Works, Hall, Loft, Shed, Mill, Tower };

    static readonly System.Collections.Concurrent.ConcurrentDictionary<string, KitRecipe> made = new();

    public static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below = null)
    {
        below ??= _ => -0.3f;
        float foot = 0f;
        for (int k = 0; k < 9; k++) foot = Mathf.Min(foot, below(new Vector2(h.wide * (k % 3) * 0.5f, h.deep * (k / 3) * 0.5f)));
        foot = Mathf.Floor((foot - 0.6f) * 4f) * 0.25f;
        string key = $"{h.household.name}|{h.at.x}|{h.at.y}|{h.floor}|{foot}|{h.kit == Mill && below(Vector2.zero) == -0.3f}";
        if (made.TryGetValue(key, out var kept)) return kept;
        var role = h.kit switch { Hall => BuildingRole.Great, House => BuildingRole.House, Cottage => BuildingRole.PoorHouse, _ => BuildingRole.Works };
        var r = new KitRecipe(Id, h.kit, role, h.kit is Hall or Loft or Shed, h.wide, h.deep, h.seed) { floor = 0f };
        switch (h.kit)
        {
            case House: HouseOf(r, h, foot); break;
            case Cottage: CottageOf(r, h, foot); break;
            case Store: StoreOf(r, h, foot); break;
            case Works: WorksOf(r, h, foot); break;
            case Hall: ChalkHall.Of(r, h, foot); break;
            case Loft: ChalkYardKit.LoftOf(r, h, foot); break;
            case Shed: ChalkYardKit.ShedOf(r, h, foot); break;
            case Mill: ChalkYardKit.MillOf(r, h, below); break;
            case Tower: ChalkYardKit.TowerOf(r, h, foot); break;
            default: throw new ArgumentException($"the chalk quarter has no kind {h.kit}: one of {string.Join(", ", Kinds)}");
        }
        foreach (var l in r.storeys) l.Windowed(w => w * 1.35f);
        _ = r.Leaves;
        made[key] = r;
        return r;
    }

    public static string[] Features(SettlementBuilding h)
    {
        string With(bool has, string what) => (has ? "+" : "-") + what;
        return new[] { h.household.use, With(h.eaves > 7f, "three floors"), With(h.sideOn, "side on"), With(Shops(h), "shop"), h.wall, h.household.standing.ToString(), With(h.mirrored, "mirrored") };
    }

    public static string Said(SettlementBuilding h) => h.kit is House or Cottage ? $"{h.household.name}: {(h.eaves > 7f ? "three floors" : h.kit == House ? "two floors" : "a room and a loft")}, {(h.sideOn ? "long side" : "gable")} to the street, {h.wall}" : h.household.name;
}
