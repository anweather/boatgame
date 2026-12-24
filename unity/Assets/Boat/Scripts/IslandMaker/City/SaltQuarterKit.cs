using System;
using UnityEngine;
using static SaltCourtHouses;
using static SaltGates;
using static SaltWorkhouses;

// The kinds of building of the white salt city's landing quarter (docs/design/studies/city-from-ground/quarters/salt/kinds.md), each a building kit recipe made from the settlement plan's building, beside the old SaltKit and using none of it: the court house (blank to the street, a passage that shows a tree and a blue pool, rooms round the court, a stair to the roof, a wind tower breathing into the room behind the great arch), the market shop and the inn (the same house turned out to the square through arches), the raker's vault, the salt works (salting house, boiling house, glass house, barn), the gate between two wind towers, the sweet cistern under its blue dome and the great salt store (SaltStore).
public static class SaltQuarterKit
{
    public const string Id = SaltParts.Id, House = "court house", Vault = "raker's vault", Shop = "market arcade", Works = "salt works", Gate = "wind gate", Cistern = "sweet cistern", Store = "great salt store";
    public static readonly string[] Kinds = { House, Vault, Shop, Works, Gate, Cistern, Store };
    public const string Salting = "salting house", Boiling = "boiling house", GlassHouse = "glass house", Barn = "salt barn", SeaGate = "sea gate", LandGate = "land gate";
    public const float Ceiling = 3f, Roof = 3.3f;

    public static bool Has(string kit) => Array.IndexOf(Kinds, kit) >= 0;

    public static bool Tall(SettlementBuilding h) => h.eaves > 4f;

    public static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below = null)
    {
        var role = h.kit switch { Store => BuildingRole.Great, House => BuildingRole.House, Vault => BuildingRole.PoorHouse, _ => BuildingRole.Works };
        var r = new KitRecipe(Id, h.kit, role, h.kit != House && h.kit != Vault, h.wide, h.deep, h.seed) { floor = 0f };
        switch (h.kit)
        {
            case House or Shop: CourtHouse(r, h); break;
            case Vault: RakersVault(r, h); break;
            case Works when h.household.use == Salting: SaltingHouse(r, h); break;
            case Works when h.household.use == Boiling: BoilingHouse(r, h); break;
            case Works when h.household.use == GlassHouse: GlassWorks(r, h); break;
            case Works: BarnOf(r, h); break;
            case Gate when h.household.use == SeaGate: SeaGateOf(r, h); break;
            case Gate: LandGateOf(r, h); break;
            case Cistern: CisternOf(r, h); break;
            case Store: SaltStore.Make(r, h); break;
            default: throw new ArgumentException($"the salt quarter has no kind {h.kit}: one of {string.Join(", ", Kinds)}");
        }
        SaltLight.Of(r, h);
        return r;
    }

    public static string[] Features(SettlementBuilding h)
    {
        string With(bool has, string what) => (has ? "+" : "-") + what;
        return new[] { h.household.use, With(Tall(h), "tall"), With(h.wide > 11.4f, "wide"), With(h.mirrored, "mirrored"), h.household.standing.ToString() };
    }

    public static string Said(SettlementBuilding h) => h.kit is House or Shop ? $"{h.household.name}: {(Tall(h) ? "an upper floor over the back" : "a sleeping roof")}, {h.wide:0.0} by {h.deep:0.0} m" : h.household.name;

    public const float CisternDeep = 0.8f;

    public static void Leaf(KitRecipe r, float mid, float wide, float high, float wall, bool pair = false) => SaltFloors.Leaf(r, mid, wide, high, wall, pair);

    public static void Slab(KitRecipe r, float x0, float z0, float x1, float z1, float y0, float y1, string look, params (float x0, float z0, float x1, float z1)[] gaps) => SaltFloors.Slab(r, x0, z0, x1, z1, y0, y1, look, gaps);

    public static void Joists(KitRecipe r, float x0, float x1, float z0, float z1, float y, bool acrossX, int seed) => SaltFloors.Joists(r, x0, x1, z0, z1, y, acrossX, seed);

    public static void Paved(KitRecipe r, float x0, float z0, float x1, float z1, float y, int seed, string a, string b, float tile = 0.62f) => SaltFloors.Paved(r, x0, z0, x1, z1, y, seed, a, b, tile);

    public static float VaultDoor(int seed, float wide) => SaltWorkhouses.VaultDoor(seed, wide);
}
