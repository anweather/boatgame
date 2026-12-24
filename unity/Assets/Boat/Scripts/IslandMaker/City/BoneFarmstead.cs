using System.Collections.Generic;
using UnityEngine;

// The bone city's farmstead (C96, the user: "Yes, city pieces"): a holding on the hinterland made of the city's own pieces, a loft rib house, a single kelp hut as its store, a yard wall of whole vertebrae round a yard and a garden patch of beach rye and sea kale beside it, in four layouts (Layouts), each laid either hand; its road comes in at its front (z = 0), its yard's gate on the road's side. Plan gives the pieces in the farmstead's own frame (x across its front, z in from the road), Make draws them as one recipe for the pictures, and play lays the house and the hut as plots and the rest as the city's front pieces. The layout is any city's (C110): Piece asks the city's kit for each piece, its house and poor house by role and the rest by settlement role (KitBuildings.Settlement), so a kit without one draws the missing look, never bone's.
public enum FarmPiece { House, Store, Wall, Rye, Kale }

public readonly struct FarmPart
{
    public readonly FarmPiece piece;
    public readonly Vector2 at;
    public readonly float turn, frontage, depth;

    public FarmPart(FarmPiece piece, Vector2 at, float turn, float frontage, float depth)
    {
        this.piece = piece;
        this.at = at;
        this.turn = turn;
        this.frontage = frontage;
        this.depth = depth;
    }

    public Vector2 Facing => new Vector2(-Mathf.Sin(turn * Mathf.Deg2Rad), -Mathf.Cos(turn * Mathf.Deg2Rad));
}

public static class BoneFarmstead
{
    public const string Name = "farmstead", City = "bone";
    public const int Layouts = 4, Row = 0, Ell = 1, Court = 2, Apart = 3;
    public const float Wide = 26f, Deep = 28f, HouseWide = 5f, HouseDeep = 9f, HutWide = 4f, HutDeep = 6f;
    public const float WallLongest = 4f, Gate = 3f, WallClear = 0.6f, RyeApart = 0.7f, RowsApart = 1.1f, BedIn = 0.5f;
    public static readonly string[] LayoutNames = { "house and store side by side behind the yard", "the house end-on to the yard's side, the store at its back, the garden behind the house", "a walled court, the house at its back, the store by the gate", "garden by the road, the yard behind it" };

    public static bool Fits(int blueprint, float frontage, float depth) => true;

    struct Rect
    {
        public float x0, z0, x1, z1;
        public Rect(float x0, float z0, float x1, float z1) { this.x0 = x0; this.z0 = z0; this.x1 = x1; this.z1 = z1; }
        public bool Holds(Vector2 p, float pad) => p.x > x0 - pad && p.x < x1 + pad && p.y > z0 - pad && p.y < z1 + pad;
    }

    public static List<FarmPart> Plan(int layout, int seed)
    {
        layout = ((layout % Layouts) + Layouts) % Layouts;
        var parts = new List<FarmPart>();
        Rect yard, garden;
        Rect? second = null;
        FarmPart house, store;
        char gateSide = 'f';
        switch (layout)
        {
            case Row:
                yard = new Rect(1f, 2f, 17f, 13f);
                house = new FarmPart(FarmPiece.House, new Vector2(6f, 13f + HouseDeep * 0.5f + 0.3f), 0f, HouseWide, HouseDeep);
                store = new FarmPart(FarmPiece.Store, new Vector2(13f, 13f + HutDeep * 0.5f + 0.3f), 0f, HutWide, HutDeep);
                garden = new Rect(19f, 2f, 25f, 22f);
                break;
            case Ell:
                yard = new Rect(10f, 2f, 22f, 14f);
                house = new FarmPart(FarmPiece.House, new Vector2(10f - HouseDeep * 0.5f - 0.3f, 8f), -90f, HouseWide, HouseDeep);
                store = new FarmPart(FarmPiece.Store, new Vector2(18f, 14f + HutDeep * 0.5f + 0.3f), 0f, HutWide, HutDeep);
                garden = new Rect(1f, 15f, 13f, 24f);
                break;
            case Court:
                yard = new Rect(1f, 2f, 21f, 15f);
                house = new FarmPart(FarmPiece.House, new Vector2(11f, 15f + HouseDeep * 0.5f + 0.3f), 0f, HouseWide, HouseDeep);
                store = new FarmPart(FarmPiece.Store, new Vector2(1f + HutDeep * 0.5f + 0.6f, 7f), -90f, HutWide, HutDeep);
                garden = new Rect(17f, 17f, 25f, 25f);
                break;
            default:
                garden = new Rect(1f, 1f, 11.5f, 7f);
                second = new Rect(14.5f, 1f, 25f, 7f);
                yard = new Rect(10.5f, 10f, 23f, 21f);
                house = new FarmPart(FarmPiece.House, new Vector2(10.5f - HouseDeep * 0.5f - 0.3f, 15.5f), -90f, HouseWide, HouseDeep);
                store = new FarmPart(FarmPiece.Store, new Vector2(18f, 21f + HutDeep * 0.5f + 0.3f), 0f, HutWide, HutDeep);
                break;
        }
        parts.Add(house);
        parts.Add(store);
        var built = new List<Rect> { Footprint(house), Footprint(store) };
        Walls(parts, yard, gateSide, built);
        Garden(parts, garden, seed);
        if (second.HasValue) Garden(parts, second.Value, seed + 1);
        return parts;
    }

    static Rect Footprint(FarmPart p)
    {
        bool across = Mathf.Abs(Mathf.DeltaAngle(p.turn, 90f)) < 1f || Mathf.Abs(Mathf.DeltaAngle(p.turn, -90f)) < 1f;
        float hw = (across ? p.depth : p.frontage) * 0.5f, hd = (across ? p.frontage : p.depth) * 0.5f;
        return new Rect(p.at.x - hw, p.at.y - hd, p.at.x + hw, p.at.y + hd);
    }

    static void Walls(List<FarmPart> parts, Rect yard, char gateSide, List<Rect> built)
    {
        var corners = new[] { new Vector2(yard.x0, yard.z0), new Vector2(yard.x1, yard.z0), new Vector2(yard.x1, yard.z1), new Vector2(yard.x0, yard.z1) };
        for (int e = 0; e < 4; e++)
        {
            var a = corners[e];
            var b = corners[(e + 1) % 4];
            float length = (b - a).magnitude;
            var dir = (b - a) / length;
            float gateFrom = -1f, gateTo = -1f;
            if (e == 0 && gateSide == 'f')
            {
                gateFrom = length * 0.5f - Gate * 0.5f;
                gateTo = length * 0.5f + Gate * 0.5f;
            }
            float turn = e == 0 ? 0f : e == 1 ? -90f : e == 2 ? 180f : 90f;
            foreach (var (from, to) in Stretches(length, gateFrom, gateTo))
            {
                int n = Mathf.Max(1, Mathf.CeilToInt((to - from) / WallLongest));
                float each = (to - from) / n;
                for (int k = 0; k < n; k++)
                {
                    var mid = a + dir * (from + each * (k + 0.5f));
                    if (built.Exists(r => r.Holds(mid, WallClear))) continue;
                    parts.Add(new FarmPart(FarmPiece.Wall, mid, turn, each, 0.6f));
                }
            }
        }
    }

    static IEnumerable<(float, float)> Stretches(float length, float gateFrom, float gateTo)
    {
        if (gateFrom < 0f)
        {
            yield return (0f, length);
            yield break;
        }
        yield return (0f, gateFrom);
        yield return (gateTo, length);
    }

    static void Garden(List<FarmPart> parts, Rect g, int seed)
    {
        int row = 0;
        for (float z = g.z0 + BedIn; z <= g.z1 - BedIn; z += RowsApart, row++)
        {
            bool kale = row % 3 == 2;
            float apart = kale ? RyeApart * 1.6f : RyeApart;
            int k = 0;
            for (float x = g.x0 + BedIn; x <= g.x1 - BedIn; x += apart, k++)
            {
                if (Seeded.Unit(seed, 9100 + row * 97 + k) < 0.12f) continue;
                parts.Add(new FarmPart(kale ? FarmPiece.Kale : FarmPiece.Rye, new Vector2(x, z), 0f, kale ? 0.9f : 0.6f, kale ? 0.9f : 0.6f));
            }
        }
    }

    public static int BlueprintOf(KitRecipe r) => r.variant.tall * 2 + r.variant.extra;

    public static void Make(KitRecipe r)
    {
        int layout = BlueprintOf(r);
        foreach (var p in Plan(layout, r.seed))
        {
            var piece = Piece(r.city, p, r.seed);
            if (piece != null) r.Place(piece, p.at.x, p.at.y, p.turn, 0f);
        }
        r.Shut("a holding in the open: its house and its store are each entered on their own, its yard and garden walked into through the gate");
    }

    public static KitRecipe Piece(string city, FarmPart p, int seed)
    {
        int s = seed * 31 + Mathf.RoundToInt(p.at.x * 7f) * 131 + Mathf.RoundToInt(p.at.y * 7f);
        switch (p.piece)
        {
            case FarmPiece.House: return Home(city, BuildingRole.House, p, seed, BoneCityHouses.Loft);
            case FarmPiece.Store: return Home(city, BuildingRole.PoorHouse, p, seed + 1, BoneCityHuts.SingleHut);
            case FarmPiece.Wall: return KitBuildings.Settlement(city, SettlementRole.YardWall, p.frontage, p.depth, s);
            case FarmPiece.Rye: return KitBuildings.Settlement(city, SettlementRole.Crop, 0.6f, 0.6f, s);
            case FarmPiece.Kale: return KitBuildings.Settlement(city, SettlementRole.Greens, 0.9f, 0.9f, s);
        }
        return null;
    }

    static KitRecipe Home(string city, BuildingRole role, FarmPart p, int seed, int blueprint)
    {
        var type = KitBuildings.HomeOf(city, role);
        return type != null ? KitBlueprints.Make(city, type, p.frontage, p.depth, seed, blueprint) : null;
    }

    public static readonly KitType Kind = new KitType(Name, BuildingRole.House, true, Wide, Deep, Make, "a holding of the city's own pieces on the land outside the wall: a loft rib house, a kelp hut for its store, a yard wall of whole vertebrae round a yard with its gate to the road, a garden patch of beach rye and sea kale in rows");
}
