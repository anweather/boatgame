using UnityEngine;

// The city of lashed hulks (C31, the owner's second bizarre city, 2026-11-26): wrecked hulls lashed into a raft city round a moored flagship, its streets planks that move. Each hulk is a real hull's shape (Lines: the ship's, the longship's and the motor canoe's lines as HullPlan gives them, sampled at nine stations; CityBuildingsTests holds them to HullPlan), cut down, patched and roofed, in the kit's own looks (worn and tarred planks, fresh planks for the patches, rope, sail and cloth); the flagship with her great cabin and her deck's stalls, the great hull's fish market, the middling hull with its deckhouse, the upturned small hull, the half-sunk hull of the poor, the deckhouse shop, the boardwalk span, the gangway, the mooring pile and the lantern mast. A hulk rides as one body at its waterline; a span or gangway is hinged at one end and rests free on the other; a pile stands fixed. Its furniture: hammocks, sea chests, a capstan as a table, lanterns on hooks, net racks, hatch-cover stalls, a galley stove, a thwart bench, a water cask, and its signs: a carved figurehead over a tarred board whose letters are painted white.
public sealed class KitHullLines
{
    public readonly string name;
    public readonly float length, beam, depth, sheer;
    public readonly float[] half, height;

    public KitHullLines(string name, float length, float beam, float depth, float sheer, float[] half, float[] height)
    {
        this.name = name;
        this.length = length;
        this.beam = beam;
        this.depth = depth;
        this.sheer = sheer;
        this.half = half;
        this.height = height;
    }

    public const int Stations = 9;

    public static float U(int i) => i / 4f - 1f;

    public float Z(int i) => U(i) * length * 0.5f;

    public float Top(int i) => sheer * U(i) * U(i);

    public float Bottom(int i) => Top(i) - height[i];

    public float HalfWidth(int i) => half[i] * beam * 0.5f;
}

public static class HulkKit
{
    const string Id = "hulks";
    const string Worn = CityLooks.WornPlank, Tar = CityLooks.Tarred, Fresh = CityLooks.FreshPlank, Rope = CityLooks.Rope, Canvas = CityLooks.SailLook, Cloth = CityLooks.Cloth, Stone = CityLooks.Stone;
    public const int Strakes = 5;
    public const float PlankThick = 0.08f, Bulwark = 0.9f, StreetAbove = 0.5f, WaterShare = 0.55f, Margin = 1.2f, LandingDeep = 0.6f;

    public static readonly KitHullLines Ship = new KitHullLines("ship", 28f, 7f, 4.6f, 0.4f,
        new[] { 0.58f, 0.788f, 0.915f, 0.982f, 1f, 0.966f, 0.838f, 0.58f, 0f },
        new[] { 2.99f, 3.694f, 4.198f, 4.499f, 4.6f, 4.499f, 4.198f, 3.694f, 2.99f });

    public static readonly KitHullLines Longship = new KitHullLines("longship", 14f, 3.2f, 1.05f, 0.5f,
        new[] { 0f, 0.529f, 0.814f, 0.96f, 1f, 0.96f, 0.814f, 0.529f, 0f },
        new[] { 0.682f, 0.843f, 0.958f, 1.027f, 1.05f, 1.027f, 0.958f, 0.843f, 0.682f });

    public static readonly KitHullLines MotorCanoe = new KitHullLines("motor canoe", 5.5f, 1.15f, 0.5f, 0.2f,
        new[] { 0f, 0.607f, 0.85f, 0.968f, 1f, 0.968f, 0.85f, 0.607f, 0f },
        new[] { 0.325f, 0.402f, 0.456f, 0.489f, 0.5f, 0.489f, 0.456f, 0.402f, 0.325f });

    public static readonly KitHullLines[] Lines = { Ship, Longship, MotorCanoe };

    public static readonly KitCity City = new KitCity(Id, "any", "shipgraveyard", "the city of lashed hulks", "letters painted white on a tarred board; the flagship's name carved across her stern",
        new[]
        {
            new KitType("flagship", BuildingRole.Great, true, 30f, 8.5f, Flagship, "the great building: the moored flagship, cut down to her deck, her deck the market's stalls under a stump mast of lanterns, her great cabin aft the hall"),
            new KitType("great hull", BuildingRole.Market, true, 30f, 8.5f, GreatHull, "a great hull beside the flagship cut to a flat deck under old sails: the fish market"),
            new KitType("middling hull", BuildingRole.House, false, 15f, 4.7f, MiddlingHull, "a longship's hull patched and lashed, a deckhouse of worn planks on her, tarred roof, a gangway from the plank street"),
            new KitType("small hull", BuildingRole.House, false, 7f, 4f, SmallHull, "a canoe's hull turned over on trestles on a mud bank or a hulk's deck, a bed under it"),
            new KitType("half-sunk hull", BuildingRole.House, false, 15f, 4.7f, HalfSunk, "the poor's: a longship sunk to her deck in the shallows, her stern broken, a sail spread over what is left"),
            new KitType("deckhouse", BuildingRole.Shop, true, 15f, 4.7f, Deckhouse, "a deckhouse built along a longship's hull, open as the chandler's: nets, rope and lamps, a figurehead for its sign"),
            new KitType("boardwalk", BuildingRole.Street, false, 6f, 1.6f, Boardwalk, "a plank span between two hulls, hinged on one and resting on the other: the street that moves"),
            new KitType("gangway", BuildingRole.Street, false, 1.2f, 4f, Gangway, "a cleated plank from the street up a hull's side, hinged at its top"),
            new KitType("mooring pile", BuildingRole.Street, false, 1f, 1f, Pile, "a tarred pile driven in the shallows, lashed round with rope; it does not move"),
            new KitType("lantern mast", BuildingRole.Street, false, 3f, 1f, LanternMast, "a stump mast on a hull with a yard of lanterns, lit at night along the streets"),
        },
        new[]
        {
            KitType.Piece(FurnitureKind.Bed, "hammock", 2.2f, 0.9f, Berths, "berths in a hull: two plank bunks one over the other between four posts, each with its lee board so a sleeper stays in when the hulk works, a sailcloth mattress on each; lie"),
            KitType.Piece(FurnitureKind.Store, "sea chest", 1f, 0.6f, SeaChest, "a tarred sea chest wider at its foot than its lid so it will not tip, rope beckets at its ends, a seat as well; sit"),
            KitType.Piece(FurnitureKind.Seat, "rope coil", 0.7f, 0.7f, RopeCoil, "a hawser flaked down in a flat coil and sat on, as every hulk has one to spare; sit"),
            KitType.Piece(FurnitureKind.Table, "capstan table", 1.4f, 1.4f, CapstanTable, "a capstan's drum with a round of planks laid on it and its bars still in their holes: the table"),
            KitType.Piece(FurnitureKind.Lamp, "lantern hook", 1f, 0.4f, LanternHook, "a lantern swung from a short yard on a post, its glass of oiled sailcloth, swinging as the hulk works"),
            KitType.Piece("", "net rack", 2.4f, 0.6f, NetRack, "two posts and a bar hung with net",
                "along every hulk's rail and on the flagship's deck by the fish market", "pull a net down with both hands to mend or to take out; hang a wet one up to dry"),
            KitType.Piece(FurnitureKind.MarketStall, "hatch stall", 2f, 1.2f, HatchStall, "a hatch cover laid on two kegs, a scrap of sail hung from a boom on one post over it: the stall"),
            KitType.Piece(FurnitureKind.Hearth, "galley stove", 1.2f, 0.9f, GalleyStove, "a ship's caboose: a fire on hearthstones in a tarred box of sand, under a tarred hood on four posts, its pipe up through the deck above"),
            KitType.Piece(FurnitureKind.Seat, "thwart bench", 1.8f, 0.5f, ThwartBench, "a boat's thwart laid on two kegs; sit"),
            KitType.Piece(FurnitureKind.Water, "water cask", 0.9f, 0.9f, WaterCask, "a cask lying in chocks under a funnel of sail on two posts that catches the rain"),
            KitType.Piece(FurnitureKind.Sign, "sign", 1.4f, 0.6f, SignPiece, "a carved figurehead at the end of a spar run out slanting from a bitt, a tarred board with white letters hung under the spar"),
            KitType.Piece("", "bilge pump", 2.4f, 0.6f, BilgePump, "a pump's barrel up through the deck with a long rocking beam across its head and a handle at each end: two must work it",
                "by every hulk's main hatch and amidships on the flagship", "take a handle with both hands while someone takes the other and rock it; a hulk lying low with water at her scuppers is the sign she needs it"),
            KitType.Piece("", "fender bitts", 1.6f, 0.6f, FenderBitts, "two bitts at a hull's edge with a great rope fender hung between them on two lines, where two hulks grind together",
                "at both ends of every boardwalk and along the flagship's sides", "haul a line with both hands to raise or lower the fender to where the hulls touch, and make it fast on its bitt"),
        });

    public static float Hull(KitRecipe r, KitHullLines h, float x0, float zc, float cut, bool flip = false, float lift = 0f, int brokenAft = -1, float gapX = -1f)
    {
        float Y(float y) => flip ? lift - y : y + h.depth + lift;
        float X(int i) => x0 + (h.Z(i) + h.length * 0.5f);
        float top = Mathf.Min(h.depth, cut);
        r.Begin(KitPart.Plank, Tar);
        for (int i = 0; i + 1 < KitHullLines.Stations; i++)
        {
            for (int k = 0; k < Strakes; k++)
            {
                float f0 = (k + 0.5f) / Strakes;
                float Height(int s) => h.Bottom(s) + (Mathf.Min(h.Top(s), top - h.depth) - h.Bottom(s)) * f0;
                float Width(int s) => h.HalfWidth(s) * (0.55f + 0.45f * f0);
                if (i < brokenAft && k >= Strakes - 2) continue;
                float rowHigh = (Mathf.Min(h.Top(i), top - h.depth) - h.Bottom(i)) / Strakes + 0.02f;
                string look = k < 2 ? Tar : (Seeded.Unit(r.seed, i, k) < 0.15f ? Fresh : Worn);
                for (int side = -1; side <= 1; side += 2)
                {
                    var a = new Vector3(X(i), Y(Height(i)), zc + side * Width(i));
                    var b = new Vector3(X(i + 1), Y(Height(i + 1)), zc + side * Width(i + 1));
                    Plank(r, look, a, b, rowHigh);
                }
            }
        }
        float deck = Y(flip ? h.Bottom(4) : top - h.depth);
        if (!flip)
        {
            r.Begin(KitPart.Decking, Worn);
            for (int i = 0; i + 1 < KitHullLines.Stations; i++)
            {
                float hw = Mathf.Min(h.HalfWidth(i), h.HalfWidth(i + 1)) - PlankThick;
                if (hw < 0.2f || i < brokenAft) continue;
                r.Box(Worn, new Vector3(X(i), deck - PlankThick, zc - hw), new Vector3(X(i + 1), deck, zc + hw));
            }
            if (brokenAft < 0)
            {
                r.Begin(KitPart.Plank, Worn);
                for (int i = 0; i + 1 < KitHullLines.Stations; i++)
                    for (int side = -1; side <= 1; side += 2)
                    {
                        if (side < 0 && gapX >= 0f && gapX > X(i) - 0.6f && gapX < X(i + 1) + 0.6f) continue;
                        var a = new Vector3(X(i), deck + Bulwark * 0.5f, zc + side * (h.HalfWidth(i) - PlankThick));
                        var b = new Vector3(X(i + 1), deck + Bulwark * 0.5f, zc + side * (h.HalfWidth(i + 1) - PlankThick));
                        if (h.HalfWidth(i) + h.HalfWidth(i + 1) > 0.4f) Plank(r, Worn, a, b, Bulwark);
                    }
            }
            int patches = 1 + Mathf.FloorToInt(Seeded.Unit(r.seed, 41) * 3f);
            r.Begin(KitPart.Panel, Canvas);
            for (int p = 0; p < patches; p++)
            {
                int i = 2 + Mathf.FloorToInt(Seeded.Unit(r.seed, 42, p) * 4f);
                float y = Y(h.Bottom(i) + h.height[i] * 0.7f);
                float hw = h.HalfWidth(i) + PlankThick * 0.6f;
                r.Box(p % 2 == 0 ? Canvas : Fresh, new Vector3(X(i) + 0.3f, y - 0.25f, zc - hw - 0.02f), new Vector3(X(i) + 1.3f, y + 0.25f, zc - hw + 0.02f));
            }
        }
        return deck;
    }

    static void Plank(KitRecipe r, string look, Vector3 a, Vector3 b, float high)
    {
        var d = b - a;
        float run = Mathf.Sqrt(d.x * d.x + d.z * d.z);
        float yaw = -Mathf.Atan2(d.z, d.x) * Mathf.Rad2Deg, pitch = Mathf.Atan2(d.y, run) * Mathf.Rad2Deg;
        r.Add(SolidShape.Box, look, (a + b) * 0.5f, new Vector3(d.magnitude + 0.04f, high, PlankThick), Quaternion.Euler(0f, yaw, pitch));
    }

    static void Landing(KitRecipe r, float x, float wide, float level)
    {
        KitParts.Post(r, Tar, new Vector3(x - wide * 0.5f, 0f, 0.15f), level, 0.22f);
        KitParts.Post(r, Tar, new Vector3(x + wide * 0.5f, 0f, 0.15f), level, 0.22f);
        KitParts.Decking(r, Worn, new Vector3(x - wide * 0.5f - 0.1f, level, 0.05f), wide + 0.2f, LandingDeep - 0.05f, 0.06f, 0.3f, false);
    }

    static void Gangway(KitRecipe r, float x, float from, float zFrom, float to, float zTo)
    {
        KitParts.Stair(r, Worn, null, new Vector3(x - 0.45f, from, zFrom), 0.9f, zTo - zFrom, from, to, true);
    }

    static void Flagship(KitRecipe r)
    {
        var h = Ship;
        float x0 = (r.frontage - h.length) * 0.5f, zc = Margin + h.beam * 0.5f;
        float hull = h.depth * 0.8f;
        float gangX = x0 + h.length * 0.55f;
        float deck = Hull(r, h, x0, zc, hull, false, 0f, -1, gangX);
        r.waterline = h.depth * WaterShare;
        float street = r.waterline + StreetAbove, side = zc - h.HalfWidth(4);
        Landing(r, gangX, 1.4f, street);
        Gangway(r, gangX, street, LandingDeep, deck, side);
        r.floor = deck;
        r.Door(gangX, 0.9f, 2f, side);
        float c0 = x0 + 3.6f, c1 = x0 + 10f, cw = 2f * (h.HalfWidth(1) - 0.3f), cz = zc - cw * 0.5f, high = 2.4f;
        KitParts.Wall(r, Worn, null, null, new Vector3(c0, deck, cz), true, c1 - c0, high, 0.12f, 0f, new KitOpening(1f, 0.9f, 0.8f, 1f), new KitOpening(3.5f, 0.9f, 0.8f, 1f));
        KitParts.Wall(r, Worn, null, null, new Vector3(c0, deck, cz + cw - 0.12f), true, c1 - c0, high, 0.12f, 0f, new KitOpening(1f, 0.9f, 0.8f, 1f), new KitOpening(3.5f, 0.9f, 0.8f, 1f));
        KitParts.Wall(r, Worn, null, null, new Vector3(c0, deck, cz + 0.12f), false, cw - 0.24f, high, 0.12f, 0f, new KitOpening(0.6f, 0.7f, 0.9f, 1f), new KitOpening(cw - 1.6f, 0.7f, 0.9f, 1f));
        KitParts.Wall(r, Worn, null, null, new Vector3(c1 - 0.12f, deck, cz + 0.12f), false, cw - 0.24f, high, 0.12f, 0f, new KitOpening(cw * 0.5f - 0.6f, 1.2f, 2f));
        KitParts.ShingleRoof(r, Tar, Worn, new Vector3(c0 - 0.1f, deck + high, cz - 0.1f), c1 - c0 + 0.2f, cw + 0.2f, 0.9f, false);
        KitParts.Post(r, Worn, new Vector3(x0 + h.length * 0.62f, deck, zc), 7f, 0.4f);
        KitParts.Beam(r, Worn, new Vector3(x0 + h.length * 0.62f - 3f, deck + 6.5f, zc), new Vector3(x0 + h.length * 0.62f + 3f, deck + 6.5f, zc), 0.18f);
        r.Begin(KitPart.Plank, Fresh);
        r.Add(SolidShape.Box, Fresh, new Vector3(x0 + 0.15f, deck - 0.6f, zc), new Vector3(0.06f, 0.5f, h.HalfWidth(0) * 1.4f), Quaternion.identity);
        KitBuildings.Inner(r, Worn, null, c0, cz, c1 - c0, cw, 0.12f, 0f);
        r.Place(KitBuildings.Furniture(Id, "capstan table"), (c0 + c1) * 0.5f - 0.6f, zc, 0f);
        r.Place(KitBuildings.Furniture(Id, "sea chest"), c0 + 0.8f, cz + 0.55f, 0f);
        r.Place(KitBuildings.Furniture(Id, "sea chest"), c0 + 0.8f, cz + cw - 0.55f, 180f);
        r.Place(KitBuildings.Furniture(Id, "thwart bench"), (c0 + c1) * 0.5f - 0.6f, cz + 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "lantern hook"), c1 - 0.6f, cz + 0.45f, 0f);
        r.Place(KitBuildings.Furniture(Id, "galley stove"), c0 + 0.8f, zc, 90f);
        var stall = KitBuildings.Furniture(Id, "hatch stall");
        for (float x = c1 + 2.5f; x < x0 + h.length * 0.85f; x += 3.2f)
        {
            if (Mathf.Abs(x - gangX) < 1.6f) continue;
            r.Place(stall, x, zc + 1.2f, 0f);
        }
        r.Place(KitBuildings.Furniture(Id, "water cask"), x0 + h.length * 0.7f, zc - 1.6f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(x0, 0f, zc - h.beam * 0.5f), new Vector3(x0 + h.length, deck, zc + h.beam * 0.5f));
        r.Block(SolidShape.Box, Worn, new Vector3(c0, deck, cz), new Vector3(c1, deck + high + 0.9f, cz + cw));
    }

    static void GreatHull(KitRecipe r)
    {
        var h = Ship;
        float x0 = (r.frontage - h.length) * 0.5f, zc = Margin + h.beam * 0.5f, gangX = x0 + h.length * 0.5f;
        float deck = Hull(r, h, x0, zc, h.depth * 0.7f, false, 0f, -1, gangX);
        r.waterline = h.depth * WaterShare;
        float street = r.waterline + StreetAbove, side = zc - h.HalfWidth(4);
        Landing(r, gangX, 1.4f, street);
        Gangway(r, gangX, street, LandingDeep, deck, side);
        r.floor = deck;
        r.Door(gangX, 0.9f, 2f, side);
        for (float x = x0 + 4f; x < x0 + h.length - 4f; x += 4.5f)
        {
            KitParts.Post(r, Worn, new Vector3(x, deck, zc - 1.6f), 2.6f, 0.14f);
            KitParts.Post(r, Worn, new Vector3(x, deck, zc + 1.6f), 2.6f, 0.14f);
        }
        r.Begin(KitPart.Panel, Canvas);
        r.Add(SolidShape.Box, Canvas, new Vector3(x0 + h.length * 0.5f, deck + 2.75f, zc), new Vector3(h.length - 7f, 0.03f, 3.6f), Quaternion.Euler(4f, 0f, 0f));
        r.Inside = true;
        KitParts.Floor(r, Worn, new Vector3(x0 + 4f, deck, zc - 1.4f), new Vector3(x0 + h.length - 4f, deck + 0.02f, zc + 1.4f));
        var stall = KitBuildings.Furniture(Id, "hatch stall");
        for (float x = x0 + 5.5f; x < x0 + h.length - 5f; x += 3f)
        {
            if (Mathf.Abs(x - gangX) < 1.8f) continue;
            r.Place(stall, x, zc + 1.6f, 0f);
        }
        r.Place(KitBuildings.Furniture(Id, "net rack"), x0 + 5.5f, zc - 1.3f, 0f);
        r.Place(KitBuildings.Furniture(Id, "water cask"), x0 + h.length - 6f, zc - 1.5f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(x0, 0f, zc - h.beam * 0.5f), new Vector3(x0 + h.length, deck, zc + h.beam * 0.5f));
        r.Block(SolidShape.Box, Canvas, new Vector3(x0 + 3.5f, deck + 2.6f, zc - 1.8f), new Vector3(x0 + h.length - 3.5f, deck + 2.9f, zc + 1.8f));
    }

    static void MiddlingHull(KitRecipe r)
    {
        var h = Longship;
        var v = r.variant;
        float x0 = (r.frontage - h.length) * 0.5f, zc = Margin + h.beam * 0.5f;
        float door = x0 + h.length * (0.35f + 0.15f * v.door);
        float deck = Hull(r, h, x0, zc, h.depth, false, 0.6f, -1, door);
        KitParts.Post(r, Tar, new Vector3(x0 + 2f, 0f, zc), 0.6f, 0.3f);
        KitParts.Post(r, Tar, new Vector3(x0 + h.length - 2f, 0f, zc), 0.6f, 0.3f);
        r.waterline = 0.6f + h.depth * WaterShare;
        float street = r.waterline + StreetAbove, side = zc - h.HalfWidth(4);
        Landing(r, door, 1.2f, street);
        Gangway(r, door, street, LandingDeep, deck, side);
        float c0 = x0 + 3f, c1 = x0 + h.length - 3f, cw = 2f * h.HalfWidth(2) - 0.3f, cz = zc - cw * 0.5f, high = v.tall == 1 ? 2.4f : 2f;
        float at = door - c0 - 0.45f;
        KitParts.Wall(r, Worn, null, null, new Vector3(c0, deck, cz), true, c1 - c0, high, 0.1f, 0f, new KitOpening(at, 0.9f, Mathf.Min(1.9f, high - 0.1f)), new KitOpening(at > 2f ? 0.6f : c1 - c0 - 1.4f, 0.7f, 0.6f, 1f));
        KitParts.Wall(r, Worn, null, null, new Vector3(c0, deck, cz + cw - 0.1f), true, c1 - c0, high, 0.1f, 0f);
        KitParts.Wall(r, Worn, null, null, new Vector3(c0, deck, cz + 0.1f), false, cw - 0.2f, high, 0.1f, 0f);
        KitParts.Wall(r, Worn, null, null, new Vector3(c1 - 0.1f, deck, cz + 0.1f), false, cw - 0.2f, high, 0.1f, 0f);
        r.Door(door, 0.9f, 1.9f, side, deck);
        KitParts.ShingleRoof(r, Tar, Worn, new Vector3(c0 - 0.1f, deck + high, cz - 0.1f), c1 - c0 + 0.2f, cw + 0.2f, 0.7f + 0.1f * v.age, false, 0.5f, 2);
        KitParts.Lashing(r, new Vector3(x0 + 1f, deck - 0.3f, zc - h.HalfWidth(1)), 0.2f, false);
        if (v.extra == 1)
        {
            r.Begin(KitPart.Panel, Canvas);
            r.Add(SolidShape.Box, Canvas, new Vector3(c1 + 1.2f, deck + 1.6f, zc), new Vector3(2.2f, 0.03f, cw), Quaternion.Euler(0f, 0f, -12f));
            KitParts.Post(r, Worn, new Vector3(c1 + 2.2f, deck, zc - cw * 0.4f), 1.4f, 0.08f);
            KitParts.Post(r, Worn, new Vector3(c1 + 2.2f, deck, zc + cw * 0.4f), 1.4f, 0.08f);
        }
        r.Block(SolidShape.Box, Tar, new Vector3(x0, 0.6f, zc - h.beam * 0.5f), new Vector3(x0 + h.length, deck, zc + h.beam * 0.5f));
        r.Block(SolidShape.Box, Worn, new Vector3(c0, deck, cz), new Vector3(c1, deck + high, cz + cw));
        r.Block(SolidShape.Prism, Tar, new Vector3(c0, deck + high, cz), new Vector3(c1, deck + high + 0.8f, cz + cw), 90f);
    }

    static void SmallHull(KitRecipe r)
    {
        var h = MotorCanoe;
        var v = r.variant;
        float x0 = (r.frontage - h.length) * 0.5f, zc = r.depth * 0.5f, lift = v.tall == 1 ? 1.4f : 1.1f;
        foreach (float x in new[] { x0 + 1f, x0 + h.length - 1f })
        {
            KitParts.Beam(r, Worn, new Vector3(x, 0f, zc - 0.7f), new Vector3(x, lift, zc), 0.08f);
            KitParts.Beam(r, Worn, new Vector3(x, 0f, zc + 0.7f), new Vector3(x, lift, zc), 0.08f);
            KitParts.Lashing(r, new Vector3(x, lift - 0.05f, zc), 0.1f, false);
        }
        Hull(r, h, x0, zc, h.depth, true, lift);
        float door = x0 + h.length * (0.3f + 0.2f * v.door);
        KitParts.Panel(r, Canvas, new Vector3(x0 + h.length * 0.15f, 0f, zc - 0.63f), new Vector3(door - 0.45f, lift, zc - 0.6f));
        KitParts.Panel(r, Canvas, new Vector3(door + 0.45f, 0f, zc - 0.63f), new Vector3(x0 + h.length * 0.85f, lift, zc - 0.6f));
        r.Begin(KitPart.Floor, Cloth);
        r.Box(Cloth, new Vector3(x0 + 1.2f, 0f, zc - 0.45f), new Vector3(x0 + h.length - 1.2f, 0.12f, zc + 0.45f));
        r.Door(door, 0.9f, lift, zc - 0.62f, 0f);
        if (v.extra == 1) r.Place(KitBuildings.Furniture(Id, "net rack"), x0 + h.length * 0.5f, 0.35f, 0f, 0f);
        r.Block(SolidShape.Prism, Tar, new Vector3(x0, 0f, zc - h.beam * 0.5f), new Vector3(x0 + h.length, lift + h.depth, zc + h.beam * 0.5f), 90f);
    }

    static void HalfSunk(KitRecipe r)
    {
        var h = Longship;
        var v = r.variant;
        float x0 = (r.frontage - h.length) * 0.5f, zc = Margin + h.beam * 0.5f;
        float deck = Hull(r, h, x0, zc, h.depth, false, 0f, 2 + v.extra);
        r.waterline = -1f;
        float door = x0 + h.length * (0.5f + 0.1f * v.door);
        float c0 = x0 + 5f, c1 = x0 + h.length - 3f;
        foreach (float x in new[] { c0, c1 })
        {
            KitParts.Post(r, Worn, new Vector3(x, deck, zc - 0.9f), 1.8f, 0.08f);
            KitParts.Post(r, Worn, new Vector3(x, deck, zc + 0.9f), 1.8f, 0.08f);
        }
        KitParts.Beam(r, Rope, new Vector3(c0, deck + 1.8f, zc), new Vector3(c1, deck + 1.8f, zc), 0.03f);
        KitParts.ShingleRoof(r, Canvas, null, new Vector3(c0, deck, zc - 1.2f), c1 - c0, 2.4f, 1.8f, false);
        Gangway(r, door, 0f, 0.3f, deck, zc - h.HalfWidth(4));
        r.Door(door, 0.8f, 1.6f, zc - h.HalfWidth(4), deck);
        r.Block(SolidShape.Box, Tar, new Vector3(x0, 0f, zc - h.beam * 0.5f), new Vector3(x0 + h.length, deck, zc + h.beam * 0.5f));
        r.Block(SolidShape.Prism, Canvas, new Vector3(c0, deck, zc - 1.2f), new Vector3(c1, deck + 1.8f, zc + 1.2f), 90f);
    }

    static void Deckhouse(KitRecipe r)
    {
        var h = Longship;
        float x0 = (r.frontage - h.length) * 0.5f, zc = Margin + h.beam * 0.5f, door = x0 + h.length * 0.5f;
        float deck = Hull(r, h, x0, zc, h.depth, false, 0.6f, -1, door);
        KitParts.Post(r, Tar, new Vector3(x0 + 2f, 0f, zc), 0.6f, 0.3f);
        KitParts.Post(r, Tar, new Vector3(x0 + h.length - 2f, 0f, zc), 0.6f, 0.3f);
        r.waterline = 0.6f + h.depth * WaterShare;
        float street = r.waterline + StreetAbove, side = zc - h.HalfWidth(4);
        Landing(r, door, 1.6f, street);
        Gangway(r, door, street, LandingDeep, deck, side);
        r.floor = deck;
        float c0 = x0 + 2.2f, c1 = x0 + h.length - 2.2f, cw = 2f * h.HalfWidth(2) - 0.3f, cz = zc - cw * 0.5f, high = 2.4f;
        KitParts.Wall(r, Worn, null, null, new Vector3(c0, deck, cz), true, c1 - c0, high, 0.1f, 0f, new KitOpening(door - c0 - 0.7f, 1.4f, 2f), new KitOpening(1f, 1.4f, 0.9f, 0.9f), new KitOpening(c1 - c0 - 2.4f, 1.4f, 0.9f, 0.9f));
        KitParts.Wall(r, Worn, null, null, new Vector3(c0, deck, cz + cw - 0.1f), true, c1 - c0, high, 0.1f, 0f);
        KitParts.Wall(r, Worn, null, null, new Vector3(c0, deck, cz + 0.1f), false, cw - 0.2f, high, 0.1f, 0f);
        KitParts.Wall(r, Worn, null, null, new Vector3(c1 - 0.1f, deck, cz + 0.1f), false, cw - 0.2f, high, 0.1f, 0f);
        r.Door(door, 1.4f, 2f, side);
        KitParts.ShingleRoof(r, Tar, Worn, new Vector3(c0 - 0.1f, deck + high, cz - 0.1f), c1 - c0 + 0.2f, cw + 0.2f, 0.8f, false);
        KitBuildings.Sign(r, Fresh, Tar, Fresh, new Vector3(door + 0.8f, deck + 2.2f, side - 0.3f), 1f, SolidShape.Dome, new Vector3(0.35f, 0.6f, 0.3f));
        r.sign = "a carved figurehead";
        KitBuildings.Inner(r, Worn, null, c0, cz, c1 - c0, cw, 0.1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "net rack"), c0 + 1.6f, cz + cw - 0.45f, 180f);
        r.Place(KitBuildings.Furniture(Id, "sea chest"), c1 - 1f, cz + cw - 0.45f, 180f);
        r.Place(KitBuildings.Furniture(Id, "capstan table"), c1 - 1.4f, zc - 0.1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "lantern hook"), c0 + 0.5f, cz + 0.4f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(x0, 0.6f, zc - h.beam * 0.5f), new Vector3(x0 + h.length, deck, zc + h.beam * 0.5f));
        r.Block(SolidShape.Box, Worn, new Vector3(c0, deck, cz), new Vector3(c1, deck + high, cz + cw));
    }

    static void Boardwalk(KitRecipe r)
    {
        float y = Longship.depth + 0.6f;
        KitParts.Bridge(r, Worn, Rope, Tar, 0.2f, r.frontage - 0.2f, 0.2f, r.depth - 0.4f, y, 0.05f, 0.06f);
        r.hinge = new KitHinge(new Vector3(0.3f, y, r.depth * 0.5f), Vector3.forward, new Vector3(r.frontage - 0.3f, y, r.depth * 0.5f));
        r.Block(SolidShape.Box, Worn, new Vector3(0.2f, y - 0.1f, 0.2f), new Vector3(r.frontage - 0.2f, y, r.depth - 0.2f));
    }

    static void Gangway(KitRecipe r)
    {
        float top = Longship.depth + 0.6f, foot = 0.4f;
        KitParts.Stair(r, Worn, null, new Vector3(0.15f, foot, 0.1f), r.frontage - 0.3f, r.depth - 0.2f, foot, top, true);
        KitParts.Beam(r, Rope, new Vector3(0.1f, foot + 0.9f, 0.1f), new Vector3(0.1f, top + 0.9f, r.depth - 0.1f), 0.03f);
        r.hinge = new KitHinge(new Vector3(r.frontage * 0.5f, top, r.depth - 0.1f), Vector3.right, new Vector3(r.frontage * 0.5f, foot, 0.1f));
        r.Block(SolidShape.Prism, Worn, new Vector3(0.1f, 0f, 0.1f), new Vector3(r.frontage - 0.1f, top, r.depth - 0.1f), 90f);
    }

    static void Pile(KitRecipe r)
    {
        float c = r.frontage * 0.5f;
        KitParts.Post(r, Tar, new Vector3(c, 0f, c), 3.2f, 0.4f);
        for (int k = 0; k < 3; k++) KitParts.Lashing(r, new Vector3(c, 1.8f + k * 0.25f, c), 0.4f);
        r.Block(SolidShape.Round, Tar, new Vector3(c - 0.2f, 0f, c - 0.2f), new Vector3(c + 0.2f, 3.2f, c + 0.2f));
    }

    static void LanternMast(KitRecipe r)
    {
        float c = r.frontage * 0.5f, z = r.depth * 0.5f, deck = Longship.depth + 0.6f;
        KitParts.Decking(r, Worn, new Vector3(0.2f, deck - 0.1f, 0.1f), r.frontage - 0.4f, r.depth - 0.2f, 0.08f, 0.3f, false);
        KitParts.Post(r, Worn, new Vector3(c, deck, z), 6f, 0.25f);
        KitParts.Beam(r, Worn, new Vector3(0.3f, deck + 5.6f, z), new Vector3(r.frontage - 0.3f, deck + 5.6f, z), 0.12f);
        r.Begin(KitPart.Tub, Canvas);
        foreach (float x in new[] { 0.4f, r.frontage - 0.4f })
            r.Add(SolidShape.Round, Canvas, new Vector3(x, deck + 5.25f, z), new Vector3(0.2f, 0.3f, 0.2f), Quaternion.identity);
        r.waterline = Longship.depth * WaterShare + 0.6f;
        r.Block(SolidShape.Box, Worn, new Vector3(c - 0.15f, deck, z - 0.15f), new Vector3(c + 0.15f, deck + 6f, z + 0.15f));
    }

    static void Berths(KitRecipe r)
    {
        foreach (float x in new[] { 0.06f, 2.14f })
            foreach (float z in new[] { 0.06f, 0.84f })
                KitParts.Post(r, Worn, new Vector3(x, 0f, z), 2f, 0.1f);
        foreach (float y in new[] { 0.35f, 1.3f })
        {
            KitParts.Decking(r, Worn, new Vector3(0.1f, y, 0.1f), 2f, 0.7f, 0.04f, 0.18f, true);
            KitParts.Plank(r, Fresh, new Vector3(0.1f, y, 0.04f), new Vector3(2.1f, y + 0.3f, 0.08f));
            KitBuildings.Slab(r, KitPart.Panel, Canvas, new Vector3(0.15f, y + 0.04f, 0.12f), new Vector3(2.05f, y + 0.14f, 0.78f));
        }
        r.Rest(new Vector3(1.1f, 0.49f, 0.45f), 90f, true);
        r.Rest(new Vector3(1.1f, 1.44f, 0.45f), 90f, true);
    }

    static void SeaChest(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Plank, Tar, new Vector3(0f, 0f, 0f), new Vector3(1f, 0.2f, 0.6f));
        KitBuildings.Slab(r, KitPart.Plank, Tar, new Vector3(0.05f, 0.2f, 0.05f), new Vector3(0.95f, 0.38f, 0.55f));
        KitBuildings.Slab(r, KitPart.Plank, Worn, new Vector3(0.1f, 0.38f, 0.1f), new Vector3(0.9f, 0.46f, 0.5f));
        KitParts.Arch(r, Rope, null, 0.15f, 0.45f, 0.01f, 0.02f, 0.2f, 0f, 0.1f, 0.02f, false);
        KitParts.Arch(r, Rope, null, 0.15f, 0.45f, 0.99f, 0.02f, 0.2f, 0f, 0.1f, 0.02f, false);
        r.Rest(new Vector3(0.5f, 0.46f, 0.3f), 180f, false, 2);
    }

    static void RopeCoil(KitRecipe r)
    {
        r.Begin(KitPart.Lashing, Rope);
        r.Add(SolidShape.Round, Rope, new Vector3(0.35f, 0.08f, 0.35f), new Vector3(0.68f, 0.16f, 0.68f), Quaternion.identity);
        r.Add(SolidShape.Round, Rope, new Vector3(0.35f, 0.22f, 0.35f), new Vector3(0.6f, 0.12f, 0.6f), Quaternion.identity);
        KitParts.Beam(r, Rope, new Vector3(0.62f, 0.26f, 0.35f), new Vector3(0.7f, 0f, 0.6f), 0.04f);
        r.Rest(new Vector3(0.35f, 0.28f, 0.35f), 180f, RestPose.Floor);
    }

    static void CapstanTable(KitRecipe r)
    {
        KitParts.Tub(r, Worn, new Vector3(0.7f, 0f, 0.7f), 0.6f, 0.68f);
        r.Begin(KitPart.Plank, Worn);
        r.Add(SolidShape.Round, Worn, new Vector3(0.7f, 0.72f, 0.7f), new Vector3(1.3f, 0.06f, 1.3f), Quaternion.identity);
        KitParts.Beam(r, Fresh, new Vector3(0.05f, 0.5f, 0.7f), new Vector3(1.35f, 0.5f, 0.7f), 0.06f);
        KitParts.Beam(r, Fresh, new Vector3(0.7f, 0.5f, 0.05f), new Vector3(0.7f, 0.5f, 1.35f), 0.06f);
    }

    static void LanternHook(KitRecipe r)
    {
        KitParts.Post(r, Worn, new Vector3(0.1f, 0f, 0.2f), 1.9f, 0.1f);
        KitParts.Beam(r, Fresh, new Vector3(0.1f, 1.7f, 0.2f), new Vector3(0.95f, 2.15f, 0.2f), 0.05f);
        KitParts.Beam(r, Rope, new Vector3(0.9f, 2.12f, 0.2f), new Vector3(0.9f, 1.7f, 0.2f), 0.015f);
        r.Begin(KitPart.Tub, Canvas);
        r.Add(SolidShape.Round, Canvas, new Vector3(0.88f, 1.55f, 0.2f), new Vector3(0.2f, 0.3f, 0.2f), Quaternion.identity);
    }

    static void NetRack(KitRecipe r)
    {
        KitParts.Post(r, Worn, new Vector3(0.1f, 0f, 0.3f), 1.8f, 0.1f);
        KitParts.Post(r, Worn, new Vector3(2.3f, 0f, 0.3f), 1.8f, 0.1f);
        KitParts.Beam(r, Worn, new Vector3(0.05f, 1.75f, 0.3f), new Vector3(2.35f, 1.75f, 0.3f), 0.08f);
        KitParts.Screen(r, null, Rope, new Vector3(0.2f, 0.4f, 0.27f), true, 2f, 1.3f, 8, 1, 0.06f);
    }

    static void HatchStall(KitRecipe r)
    {
        KitParts.Tub(r, Worn, new Vector3(0.4f, 0f, 0.5f), 0.45f, 0.75f);
        KitParts.Tub(r, Worn, new Vector3(1.6f, 0f, 0.5f), 0.45f, 0.75f);
        KitParts.Screen(r, Worn, Worn, new Vector3(0.05f, 0.75f, 0.1f), true, 1.9f, 0.06f, 6, 1, 0.8f);
        KitParts.Post(r, Worn, new Vector3(1.92f, 0f, 1.05f), 2.4f, 0.1f);
        KitParts.Beam(r, Fresh, new Vector3(1.92f, 2.3f, 1.05f), new Vector3(0.1f, 1.9f, 0.6f), 0.05f);
        r.Begin(KitPart.Panel, Canvas);
        r.Add(SolidShape.Box, Canvas, new Vector3(1f, 1.75f, 0.85f), new Vector3(1.7f, 0.9f, 0.02f), Quaternion.Euler(0f, 14f, 12f));
    }

    static void GalleyStove(KitRecipe r)
    {
        KitParts.Wall(r, Tar, null, null, new Vector3(0f, 0f, 0f), true, 1.2f, 0.3f, 0.9f, 0f);
        KitBuildings.Slab(r, KitPart.Floor, Stone, new Vector3(0.08f, 0.3f, 0.08f), new Vector3(1.12f, 0.34f, 0.82f));
        KitParts.Footing(r, Stone, new Vector3(0.6f, 0.34f, 0.45f), 0.22f, 0.14f, 5, 5);
        foreach (float x in new[] { 0.06f, 1.14f })
            foreach (float z in new[] { 0.06f, 0.84f })
                KitParts.Post(r, Worn, new Vector3(x, 0.3f, z), 1.1f, 0.06f);
        r.Begin(KitPart.ShingleRoof, Tar);
        r.Add(SolidShape.Prism, Tar, new Vector3(0.6f, 1.6f, 0.45f), new Vector3(1.2f, 0.4f, 0.9f), Quaternion.identity);
        KitParts.Post(r, Tar, new Vector3(0.6f, 1.75f, 0.45f), 0.6f, 0.14f);
    }

    static void ThwartBench(KitRecipe r)
    {
        KitParts.Tub(r, Worn, new Vector3(0.3f, 0f, 0.25f), 0.4f, 0.4f);
        KitParts.Tub(r, Worn, new Vector3(1.5f, 0f, 0.25f), 0.4f, 0.4f);
        KitParts.Plank(r, Fresh, new Vector3(0f, 0.4f, 0.03f), new Vector3(1.8f, 0.45f, 0.47f));
        r.Rest(new Vector3(0.9f, 0.45f, 0.25f), 180f, false, 2);
    }

    static void WaterCask(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Worn, new Vector3(0.1f, 0f, 0.15f), new Vector3(0.25f, 0.2f, 0.75f));
        KitBuildings.Slab(r, KitPart.Footing, Worn, new Vector3(0.65f, 0f, 0.15f), new Vector3(0.8f, 0.2f, 0.75f));
        r.Begin(KitPart.Tub, Worn);
        r.Add(SolidShape.Round, Worn, new Vector3(0.45f, 0.38f, 0.45f), new Vector3(0.55f, 0.8f, 0.55f), Quaternion.Euler(0f, 0f, 90f), KitCost.Of(SolidShape.Round) * 2);
        KitParts.Post(r, Worn, new Vector3(0.08f, 0f, 0.45f), 1.9f, 0.07f);
        KitParts.Post(r, Worn, new Vector3(0.82f, 0f, 0.45f), 1.9f, 0.07f);
        r.Begin(KitPart.Panel, Canvas);
        r.Add(SolidShape.Cone, Canvas, new Vector3(0.45f, 1.35f, 0.45f), new Vector3(0.8f, 0.7f, 0.8f), Quaternion.Euler(180f, 0f, 0f));
    }

    static void SignPiece(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Post, Tar, new Vector3(0.05f, 0f, 0.15f), new Vector3(0.35f, 0.9f, 0.45f));
        KitParts.Beam(r, Fresh, new Vector3(0.2f, 0.85f, 0.3f), new Vector3(1.2f, 1.75f, 0.3f), 0.08f);
        r.Begin(KitPart.Panel, Fresh);
        r.Add(SolidShape.Dome, Fresh, new Vector3(1.2f, 1.85f, 0.3f), new Vector3(0.3f, 0.45f, 0.3f), Quaternion.Euler(0f, 0f, -40f));
        KitParts.Beam(r, Rope, new Vector3(0.6f, 1.2f, 0.3f), new Vector3(0.6f, 0.9f, 0.3f), 0.015f);
        KitParts.Beam(r, Rope, new Vector3(1f, 1.55f, 0.3f), new Vector3(1f, 0.9f, 0.3f), 0.015f);
        KitParts.Plank(r, Tar, new Vector3(0.5f, 0.55f, 0.27f), new Vector3(1.1f, 0.9f, 0.33f));
        KitParts.Panel(r, Cloth, new Vector3(0.58f, 0.65f, 0.25f), new Vector3(1.02f, 0.8f, 0.27f));
    }

    static void BilgePump(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Plank, Worn, new Vector3(0.9f, 0f, 0.1f), new Vector3(1.5f, 0.06f, 0.5f));
        KitBuildings.Slab(r, KitPart.Tower, Tar, new Vector3(1.08f, 0.06f, 0.18f), new Vector3(1.32f, 1.15f, 0.42f));
        KitParts.Beam(r, Fresh, new Vector3(1.2f, 1.1f, 0.3f), new Vector3(1.5f, 0.75f, 0.3f), 0.08f);
        KitParts.Beam(r, Worn, new Vector3(0.1f, 1.28f, 0.3f), new Vector3(2.3f, 1.28f, 0.3f), 0.09f);
        KitParts.Beam(r, Worn, new Vector3(0.12f, 1.28f, 0.05f), new Vector3(0.12f, 1.28f, 0.55f), 0.05f);
        KitParts.Beam(r, Worn, new Vector3(2.28f, 1.28f, 0.05f), new Vector3(2.28f, 1.28f, 0.55f), 0.05f);
        KitParts.Lashing(r, new Vector3(1.2f, 1.28f, 0.3f), 0.1f, false);
    }

    static void FenderBitts(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Post, Tar, new Vector3(0.05f, 0f, 0.15f), new Vector3(0.3f, 0.75f, 0.4f));
        KitBuildings.Slab(r, KitPart.Post, Tar, new Vector3(1.3f, 0f, 0.15f), new Vector3(1.55f, 0.75f, 0.4f));
        KitParts.Beam(r, Rope, new Vector3(0.18f, 0.7f, 0.28f), new Vector3(0.45f, 0.35f, 0.1f), 0.02f);
        KitParts.Beam(r, Rope, new Vector3(1.42f, 0.7f, 0.28f), new Vector3(1.15f, 0.35f, 0.1f), 0.02f);
        r.Begin(KitPart.Lashing, Rope);
        r.Add(SolidShape.Round, Rope, new Vector3(0.8f, 0.3f, 0.15f), new Vector3(0.3f, 0.9f, 0.3f), Quaternion.Euler(0f, 0f, 90f));
    }
}
