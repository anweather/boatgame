using System.Collections.Generic;
using System.Text;
using UnityEngine;

// What a whole great city would cost to draw, reckoned from its recipes (C31): the ruled size taken as 300 buildings for 1,000 people over 600 m, spread evenly; one of each great building, market, yard and sacred ground, ShopsEach of each shop, WorksEach of each workplace and store, StreetEach of each street thing, the rest houses and poor houses, and StreetPieces of furniture a building in the streets. Walking in the market, the buildings within 150 m are drawn whole, the insides of those within 40 m and the street furniture within 60 m, merged by NearChunk squares into one draw for the city's painted looks in one atlas and one for its thatch; the rest as blocks, merged by quarter, one draw a quarter; from 2 km the city as a roof's quad a building raised into the island's far shape, with its great building and towers as blocks. Each step against its bar.
public static class KitCityCost
{
    public const int Buildings = 300, People = 1000, ShopsEach = 10, WorksEach = 6, StreetEach = 8, Quarters = 8, FarQuadTris = 2;
    public const float Across = 600f, NearWithin = 150f, InsideWithin = 40f, FurnitureWithin = 60f, LandmarkHigh = 12f, NearChunk = 60f, StreetPieces = 1f;
    public const int NearMaterials = 2, MiddleMaterials = 1, FarDraws = 3;
    public const int NearTrisBar = 150000, NearDrawsBar = 100, MiddleTrisBar = 20000, MiddleDrawsBar = 30, FarTrisBar = 2000, FarDrawsBar = 4;

    public sealed class Cost
    {
        public string city;
        public int houses, near, nearTris, nearDraws, middleTris, middleDraws, farTris, farDraws;
        public readonly Dictionary<string, int> counts = new();

        public bool Holds => nearTris <= NearTrisBar && nearDraws <= NearDrawsBar && middleTris <= MiddleTrisBar && middleDraws <= MiddleDrawsBar && farTris <= FarTrisBar && farDraws <= FarDrawsBar;
    }

    public static float Share(float within) => Mathf.Min(1f, within * within / (Across * Across * 0.25f));

    public static bool Dwelling(KitType t) => t.role == BuildingRole.House || t.role == BuildingRole.PoorHouse;

    public static int HouseTypes(KitCity c) => Mathf.Max(1, System.Array.FindAll(c.types, Dwelling).Length);

    public static float NearShare => Share(NearWithin);

    public static float InsideShare => Share(InsideWithin);

    public static int Count(KitType t) => t.role switch
    {
        BuildingRole.Great or BuildingRole.Market or BuildingRole.Shipyard or BuildingRole.Sacred => 1,
        BuildingRole.Store => WorksEach,
        BuildingRole.Shop => ShopsEach,
        BuildingRole.Works => WorksEach,
        BuildingRole.Street => StreetEach,
        _ => 0,
    };

    public static Cost For(KitCity c)
    {
        var cost = new Cost { city = c.id };
        int others = 0;
        foreach (var t in c.types)
            if (!Dwelling(t)) others += Count(t);
        cost.houses = Buildings - others;
        float nearShare = NearShare;
        double nearTris = 0, middleTris = 0;
        int farLandmarks = 0;
        foreach (var t in c.types)
        {
            int n = Dwelling(t) ? cost.houses / HouseTypes(c) : Count(t);
            cost.counts[t.name] = n;
            var r = KitBuildings.Make(c, t, 1);
            nearTris += n * (nearShare * r.OutsideTriangles + InsideShare * r.InsideTriangles);
            middleTris += n * (1f - nearShare) * r.BlockTriangles;
            r.Footprint(out _, out var top);
            if (t.role == BuildingRole.Great || top.y >= LandmarkHigh) farLandmarks += n * r.BlockTriangles;
        }
        float pieces = 0f;
        foreach (var f in c.furniture) pieces += KitBuildings.Furniture(c.id, f.name).NearTriangles;
        pieces /= Mathf.Max(1, c.furniture.Length);
        cost.near = Mathf.RoundToInt(Buildings * nearShare);
        nearTris += Buildings * Share(FurnitureWithin) * StreetPieces * pieces;
        cost.nearTris = Mathf.RoundToInt((float)(nearTris + middleTris));
        int chunks = Mathf.CeilToInt(Mathf.PI * NearWithin * NearWithin / (NearChunk * NearChunk));
        cost.nearDraws = chunks * NearMaterials + Quarters * MiddleMaterials;
        double allBlocks = 0;
        foreach (var t in c.types) allBlocks += (Dwelling(t) ? cost.houses / HouseTypes(c) : Count(t)) * KitBuildings.Make(c, t, 1).BlockTriangles;
        cost.middleTris = Mathf.RoundToInt((float)allBlocks);
        cost.middleDraws = Quarters * MiddleMaterials;
        cost.farTris = Buildings * FarQuadTris + farLandmarks;
        cost.farDraws = FarDraws;
        return cost;
    }

    public static string Table()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"A whole city at the ruled size, reckoned: {Buildings} buildings for {People} people over {Across:0} m, evenly spread; {ShopsEach} of each shop, {WorksEach} of each workplace, {StreetEach} of each street thing, the rest houses; {StreetPieces:0.#} street piece of furniture a building.");
        sb.AppendLine($"Walking in the market: the {NearShare * 100f:0}% within {NearWithin:0} m whole, the insides within {InsideWithin:0} m and the street's furniture within {FurnitureWithin:0} m ({NearMaterials} draws a {NearChunk:0} m square: the looks' atlas and the thatch), the rest as blocks ({Quarters} quarters, one draw each). From 600 m to 2 km: every building a block. From 2 km: a roof quad a building in the far shape, the great building and anything {LandmarkHigh:0} m high or more as blocks ({FarDraws} draws: the far mesh, the landmarks, the night's lights).");
        sb.AppendLine($"| City | Houses | Walking in the market: triangles (bar {NearTrisBar:N0}) | draws (bar {NearDrawsBar}) | All as blocks: triangles (bar {MiddleTrisBar:N0}) | draws (bar {MiddleDrawsBar}) | Far: triangles (bar {FarTrisBar:N0}) | draws (bar {FarDrawsBar}) | Holds |");
        sb.AppendLine("|---|---|---|---|---|---|---|---|---|");
        foreach (var c in KitBuildings.All)
        {
            var k = For(c);
            sb.AppendLine($"| {c.title} | {k.houses} | {k.nearTris:N0} | {k.nearDraws} | {k.middleTris:N0} | {k.middleDraws} | {k.farTris:N0} | {k.farDraws} | {(k.Holds ? "yes" : "no")} |");
        }
        return sb.ToString();
    }
}
