using System.Collections.Generic;
using UnityEngine;

// The bone city's fishing hamlet (C96, the user: "Yes, with a dugout"): a hamlet on the hinterland's beach made of the city's own pieces, three to five kelp huts above its beach facing the sea, the fish landing walked out over the sand, a row of kelp racks and a drying line, a harpoon rack and a baleen chest by the landing's head, and the village's dugout canoe hauled up on the sand on two vertebra rollers, its outrigger's float to one side; in four layouts (Layouts), each laid either hand. Its frame: x along the shore, z up the beach from the water's edge (z = 0), the top of the beach at Beach. Plan gives the pieces in that frame, Make draws them as one recipe for the pictures, and play lays the huts and the landing as plots and the rest as the city's front pieces. The layout is any city's (C110): Piece asks the city's kit for each piece, its huts by role and the rest by settlement role (KitBuildings.Settlement), so a kit without one draws the missing look, never bone's.
public enum HamletPiece { Hut, Landing, Rack, Line, Harpoons, Chest, Dugout }

public readonly struct HamletPart
{
    public readonly HamletPiece piece;
    public readonly Vector2 at;
    public readonly float turn, frontage, depth;

    public HamletPart(HamletPiece piece, Vector2 at, float turn, float frontage, float depth)
    {
        this.piece = piece;
        this.at = at;
        this.turn = turn;
        this.frontage = frontage;
        this.depth = depth;
    }

    public Vector2 Facing => new Vector2(-Mathf.Sin(turn * Mathf.Deg2Rad), -Mathf.Cos(turn * Mathf.Deg2Rad));
}

public static class BoneHamlet
{
    public const string Name = "fishing hamlet", City = "bone";
    public const int Layouts = 4, Row = 0, Ring = 1, Lane = 2, Stepped = 3, FewestHuts = 3, MostHuts = 5, HutsFrom = 9400;
    public const float Wide = 40f, Deep = 34f, Beach = 13f, HutWide = 4f, HutDeep = 6f, LandingWide = 6f, LandingDeep = 12f;
    public const float RackWide = 5.6f, RackDeep = 1.6f, LineWide = 3.6f, LineDeep = 0.4f, DugoutLong = 5.5f, DugoutWide = 2.6f;
    public static readonly string[] LayoutNames = { "the huts in a row along the top of the beach, the landing below their middle", "the huts in a ring round the landing's head", "the huts either side of a lane up from the landing, the racks beside them", "the huts stepped up the slope, the landing at one end and the racks at the other" };

    public static int HutsOf(int seed) => FewestHuts + Mathf.FloorToInt(Seeded.Unit(seed, HutsFrom) * (MostHuts - FewestHuts + 0.999f));

    public static List<HamletPart> Plan(int layout, int seed)
    {
        layout = ((layout % Layouts) + Layouts) % Layouts;
        int huts = HutsOf(seed);
        var parts = new List<HamletPart>();
        void Hut(float x, float z, float turn) => parts.Add(new HamletPart(HamletPiece.Hut, new Vector2(x, z), turn, HutWide, HutDeep));
        void Rack(float x, float z, float turn) => parts.Add(new HamletPart(HamletPiece.Rack, new Vector2(x, z), turn, RackWide, RackDeep));
        void Landing(float x) => parts.Add(new HamletPart(HamletPiece.Landing, new Vector2(x, Beach - LandingDeep * 0.5f), 180f, LandingWide, LandingDeep));
        void Head(float x)
        {
            parts.Add(new HamletPart(HamletPiece.Harpoons, new Vector2(x + 4.5f, Beach + 1.6f), 0f, 1.8f, 0.6f));
            parts.Add(new HamletPart(HamletPiece.Chest, new Vector2(x - 4.2f, Beach + 1.4f), 0f, 0.9f, 0.6f));
        }
        void Dugout(float x, float z) => parts.Add(new HamletPart(HamletPiece.Dugout, new Vector2(x, z), 0f, DugoutWide, DugoutLong));
        void Line(float x, float z, float turn) => parts.Add(new HamletPart(HamletPiece.Line, new Vector2(x, z), turn, LineWide, LineDeep));
        switch (layout)
        {
            case Row:
            {
                float from = 6f, to = Wide - 6f;
                for (int k = 0; k < huts; k++) Hut(Mathf.Lerp(from, to, huts == 1 ? 0.5f : k / (huts - 1f)), 23f + (k % 2) * 1.5f, 0f);
                Landing(Wide * 0.5f);
                Head(Wide * 0.5f);
                Rack(6f, Beach + 3.5f, 0f);
                Rack(12.5f, Beach + 3.5f, 0f);
                Line(31f, Beach + 3.6f, 0f);
                Dugout(28f, 6.5f);
                break;
            }
            case Ring:
            {
                var centre = new Vector2(Wide * 0.5f, Beach + 4f);
                for (int k = 0; k < huts; k++)
                {
                    float spread = huts > 4 ? 75f : 65f, a = Mathf.Lerp(90f - spread, 90f + spread, huts == 1 ? 0.5f : k / (huts - 1f)) * Mathf.Deg2Rad;
                    var at = centre + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (huts > 4 ? 12.5f : 11.5f);
                    var toCentre = (centre - at).normalized;
                    Hut(at.x, at.y, Mathf.Atan2(-toCentre.x, -toCentre.y) * Mathf.Rad2Deg);
                }
                Landing(Wide * 0.5f);
                Head(Wide * 0.5f);
                Rack(3.5f, Beach + 6f, 90f);
                Rack(Wide - 3.5f, Beach + 6f, 90f);
                Line(8f, Beach + 0.6f, 0f);
                Dugout(11f, 6.5f);
                break;
            }
            case Lane:
            {
                float lane = 13f;
                for (int k = 0; k < huts; k++)
                {
                    bool left = k % 2 == 0;
                    Hut(left ? lane - 6f : lane + 6f, Beach + 4.5f + (k / 2) * 5.5f, left ? -90f : 90f);
                }
                Landing(lane);
                Head(lane);
                for (int k = 0; k < 3; k++) Rack(29f + (k % 2) * 6f, Beach + 4f + (k / 2) * 7f + (k % 2) * 2f, 90f);
                Line(30f, Beach + 1.6f, 0f);
                Dugout(26f, 6.5f);
                break;
            }
            default:
            {
                for (int k = 0; k < huts; k++) Hut(10.5f + k * 5.8f, Beach + 4.5f + k * 2.6f, 0f);
                Landing(Wide - 6f);
                Head(Wide - 6f);
                Rack(4f, Beach + 0.8f + RackDeep, 0f);
                Rack(4f, Beach - 1.2f, 0f);
                Line(5f, 26f, 0f);
                Dugout(22f, 6f);
                break;
            }
        }
        return parts;
    }

    public static int BlueprintOf(KitRecipe r) => r.variant.tall * 2 + r.variant.extra;

    public static void Make(KitRecipe r)
    {
        foreach (var p in Plan(BlueprintOf(r), r.seed))
        {
            var piece = Piece(r.city, p, r.seed);
            if (piece != null) r.Place(piece, p.at.x, p.at.y, p.turn, 0f);
        }
        r.Shut("a hamlet in the open: each of its huts is entered on its own, its landing walked out onto from the beach");
    }

    public static readonly Dictionary<HamletPiece, SettlementRole> Roles = new()
    {
        [HamletPiece.Landing] = SettlementRole.Landing,
        [HamletPiece.Rack] = SettlementRole.Rack,
        [HamletPiece.Line] = SettlementRole.Line,
        [HamletPiece.Harpoons] = SettlementRole.Tools,
        [HamletPiece.Chest] = SettlementRole.Chest,
        [HamletPiece.Dugout] = SettlementRole.Boat,
    };

    public static KitRecipe Piece(string city, HamletPart p, int seed)
    {
        int s = seed * 31 + Mathf.RoundToInt(p.at.x * 7f) * 131 + Mathf.RoundToInt(p.at.y * 7f);
        if (p.piece == HamletPiece.Hut)
        {
            var hut = KitBuildings.HomeOf(city, BuildingRole.PoorHouse);
            return hut != null ? KitBlueprints.Make(city, hut, p.frontage, p.depth, s, BoneCityHuts.SingleHut) : null;
        }
        return Roles.TryGetValue(p.piece, out var role) ? KitBuildings.Settlement(city, role, p.frontage, p.depth, s) : null;
    }

    public static readonly KitType DugoutKind = KitType.Piece("boat", "dugout canoe", DugoutWide, DugoutLong, Dugout, "the village's dugout canoe hauled up on the sand above the tide, bow up the beach, on two vertebra rollers, its outrigger's float on two booms to one side");

    static void Dugout(KitRecipe r)
    {
        const string Hull = CityLooks.Tarred, Roller = "bone.vertebra", Boom = "bone.rib";
        float cx = 0.55f, keel = 0.2f, n = 9f;
        foreach (float z in new[] { 1.4f, 4.1f })
        {
            r.Begin(KitPart.Footing, Roller);
            r.Add(SolidShape.Round, Roller, new Vector3(cx, 0.1f, z), new Vector3(0.2f, 1.1f, 0.2f), Quaternion.Euler(0f, 0f, 90f), 10);
        }
        r.Begin(KitPart.Tub, Hull);
        for (int i = 0; i < n; i++)
        {
            float t = (i + 0.5f) / n, along = Mathf.Lerp(0.15f, DugoutLong - 0.15f, t), full = Mathf.Sin(t * Mathf.PI);
            float beam = 0.8f * Mathf.Pow(full, 0.45f), sheer = 0.42f + 0.18f * Mathf.Pow(Mathf.Abs(t - 0.5f) * 2f, 3f);
            float each = (DugoutLong - 0.3f) / n + 0.02f;
            r.Add(SolidShape.Box, Hull, new Vector3(cx, keel + 0.04f, along), new Vector3(Mathf.Max(0.12f, beam * 0.7f), 0.08f, each), Quaternion.identity);
            foreach (float side in new[] { -1f, 1f })
                r.Add(SolidShape.Box, Hull, new Vector3(cx + side * Mathf.Max(0.06f, beam * 0.5f - 0.04f), keel + sheer * 0.5f, along), new Vector3(0.08f, sheer, each), Quaternion.Euler(0f, 0f, -side * 8f));
        }
        r.Begin(KitPart.Beam, Boom);
        foreach (float z in new[] { 1.8f, 3.7f })
            r.Add(SolidShape.Box, Boom, new Vector3(1.45f, keel + 0.5f, z), new Vector3(1.9f, 0.07f, 0.07f), Quaternion.Euler(0f, 0f, -6f));
        r.Begin(KitPart.Tub, Hull);
        r.Add(SolidShape.Round, Hull, new Vector3(2.35f, keel + 0.12f, DugoutLong * 0.5f), new Vector3(0.18f, 3.2f, 0.18f), Quaternion.Euler(90f, 0f, 0f), 10);
        r.Shut("a boat hauled up on the sand: walked round, not entered");
    }

    public static readonly KitType Kind = new KitType(Name, BuildingRole.House, true, Wide, Deep, Make, "a fishing hamlet of the city's own pieces on the hinterland's beach: kelp huts above it, the fish landing over the sand, kelp racks and a drying line, a harpoon rack and a baleen chest, the village's dugout canoe hauled up");
}
