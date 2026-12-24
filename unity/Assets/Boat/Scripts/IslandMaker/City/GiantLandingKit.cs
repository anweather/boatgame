using System;
using UnityEngine;
using static GiantLandingCommons;
using static GiantLandingHomes;

// The giant landing's own kinds of building (docs/design/studies/city-from-ground/quarters/giant/, the guide docs/design/cities/giant/architecture.md), each a building kit recipe made from the settlement plan's building and the slope under it, entered by a real door and standing on padded posts, never on the hide: the girth house (woven weed walls on a raft of poles under a shell of shed scales; four forms), the flank hut (four forms: a lean-to under a weed mat, and GiantHuts' turned scale, hung basket and shaggy tent), the inn (a banded shell behind a porch), the pontoon store (a ridge tent of weed mat on crossed poles), the blowhole well-house (a ring of lashed frames holding a spout-guard of scales) and the brow house (the long hall in seven bands across the brow, its floor the hide, its eye of scales over the giant's own).
public static class GiantLandingKit
{
    public const string Id = "giant-landing", GirthHouse = "lashed girth house", FlankHut = "lashed flank hut", BrowHouse = "eye-watch hall", WellHouse = "ringed blowhole", Inn = "lashed inn", Store = "weed tent store";
    public static readonly string[] Kinds = { GirthHouse, FlankHut, BrowHouse, WellHouse, Inn, Store };
    public const float FloorTop = 0.02f, LeafHigh = 1.99f, DoorHigh = 2.08f;

    public static bool Has(string kit) => Array.IndexOf(Kinds, kit) >= 0;

    public static int Form(SettlementBuilding h) => (h.lean ? 1 : 0) + (h.chimney ? 2 : 0);

    public static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below = null)
    {
        var role = h.kit switch { BrowHouse => BuildingRole.Great, GirthHouse => BuildingRole.House, FlankHut => BuildingRole.PoorHouse, Inn => BuildingRole.Shop, _ => BuildingRole.Works };
        var r = new KitRecipe(Id, h.kit, role, h.kit == WellHouse, h.wide, h.deep, h.seed) { floor = FloorTop };
        Func<Vector2, float> ground = below ?? (_ => h.kit is BrowHouse or WellHouse ? -0.06f : -0.6f);
        switch (h.kit)
        {
            case GirthHouse: House(r, h, ground); break;
            case FlankHut: Hut(r, h, ground); break;
            case Inn: InnOf(r, h, ground); break;
            case Store: Tent(r, h, ground); break;
            case WellHouse: Well(r, h, ground); break;
            case BrowHouse: Brow(r, h, ground); break;
            default: throw new ArgumentException($"the giant landing has no kind {h.kit}: one of {string.Join(", ", Kinds)}");
        }
        return r;
    }

    public static string[] Features(SettlementBuilding h) => new[] { "form" + Form(h), (h.lean ? "+" : "-") + "banded", (h.chimney ? "+" : "-") + "crested", h.household.standing.ToString(), h.wide > 5.1f ? "wide" : "narrow" };

    public static string Said(SettlementBuilding h) => h.kit != GirthHouse ? h.household.name : $"{h.household.name}: {Form(h) switch { 0 => "a plain hood", 1 => "a shell in two bands", 2 => "a hood with a crest of scales", _ => "two bands and a crest, a weed awning beside" }}";

    public static float OffSteps(SettlementBuilding b, Vector2 p, Func<Vector2, float> height) => GiantLandingShell.OffSteps(b, p, height);

    public static void Drum(Grown g, Vector3 foot, float size) => GiantLandingCommons.Drum(g, foot, size);
}
