using UnityEngine;

// The city of lashed hulks (C31, the owner's second bizarre city, 2026-11-26; every type its own recipe, C36): wrecked hulls lashed into a raft city round a moored flagship, its streets planks that move. Each hulk is a real hull's shape (Lines: the ship's, the longship's and the motor canoe's lines as HullPlan gives them, sampled at nine stations; CityBuildingsTests holds them to HullPlan), lying along its plot from its stern at the street to its bow at the water, cut down, patched and dressed for its trade in the kit's own looks (worn and tarred planks, fresh planks for the patches, rope, sail and cloth). The types: the flagship with her great cabin aft, the stalls in her waist, her masts of lanterns and her hawsers to two piles; the breaking yard, a floating dock of four hulks moored either side of the ship's room, her cradle and shores, its head deck of salvaged plank, spars, rope and iron under sheer legs; the great hull housed over as the store under a cargo derrick; the middling hull with its deckhouse; the half-sunk hull of the poor under a sail; the inn with its sterncastle and lantern mast; the four shop hulls (the chandler under a tent of sail, the salvage seller under sheer legs hung with an anchor, the rope maker's rope walk, the fishmonger's outboard racks of fish); the works on half hulls (the tar boiler's copper and stack, the smokehouse's slatted tower) and on a raft of canoes (the net loft under an upturned hull); the fish landing's stage with its canoes drawn up; the drowned bell's gate and its ring of piles round a sunk bow; the fish market on two lashed longships; the upturned small hull, the boardwalk span, the gangway, the mooring pile and the lantern mast. A hulk rides as one body at its waterline; a span or gangway is hinged at one end and rests free on the other; a pile stands fixed, and so do what is beached or sunk. Its furniture: berths, sea chests, a capstan as a table, lanterns on hooks, net racks, hatch-cover stalls, a galley stove, a thwart bench, a water cask, and its signs: a carved figurehead over a tarred board whose letters are painted white.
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
    public const float PlankThick = 0.08f, Bulwark = 0.9f, StreetAbove = 0.5f, WaterShare = 0.55f, LandingDeep = 0.6f, SternAt = 1.2f;
    public const float YardHead = 7f, YardRoom = 30f, DockFloor = 0.25f, KeelBlock = 0.65f;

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
            new KitType("middling hull", BuildingRole.House, false, 8f, 26f, MiddlingHull, "a longship's hull patched and lashed on two piles, a deckhouse of worn planks along her waist under a tarred roof, a plank from the street to her stern") { floors = 2, berth = "longship" },
            new KitType("half-sunk hull", BuildingRole.PoorHouse, false, 7f, 20f, HalfSunk, "the poor's: a longship sunk to her deck in the shallows, her stern broken, a sail spread over a ridge rope on what is left") { berth = "longship" },
            new KitType("small hull", BuildingRole.House, false, 7f, 4f, SmallHull, "a canoe's hull turned over on trestles on a mud bank or a hulk's deck, a bed under it") { laid = false },
            new KitType("flagship", BuildingRole.Great, true, 14f, 50f, Flagship, "the great building: the moored flagship cut down to her deck, her great cabin aft the hall under a railed poop, the market's stalls in her waist under two stump masts of lanterns, her bowsprit and two hawsers out to piles") { floors = 3, berth = "ship" },
            new KitType("breaking yard", BuildingRole.Shipyard, false, 16f, 50f, BreakingYard, "the yard: a floating dock of four longship hulks moored two and two either side of the ship's room, her keel blocks on its sunk plank floor and her shores from their decks, a head deck at the street of salvaged plank, spars, rope and iron under sheer legs, a boom of baulks at the water end") { berth = "ship" },
            new KitType("great hull", BuildingRole.Store, false, 12f, 36f, GreatHull, "the store: a great hull cut low and housed over its whole waist by a tarred shed, its cargo hatch and casks forward under a derrick, a lighter moored alongside") { floors = 2, berth = "ship" },
            new KitType("tar boiler", BuildingRole.Works, false, 6f, 10f, TarBoiler, "the fore half of a broken longship, bulkheaded at the cut: a tar copper on a firebox of stones with a tall stack, a swape to ladle it, barrels of tar, a raft of casks lashed alongside") { smoky = true, berth = "longship" },
            new KitType("smokehouse", BuildingRole.Works, false, 6f, 10f, Smokehouse, "the fore half of a broken longship under a tall tarred smoke tower with a slatted head, firewood aft and a rack of fish forward") { trade = "fisher", smoky = true, berth = "longship" },
            new KitType("net loft", BuildingRole.Works, false, 6f, 10f, NetLoft, "a raft decked across two canoes, four posts carrying a loft floor and over it the fore half of a longship turned over as the roof, nets hung to dry along the loft's sides") { floors = 2, trade = "net maker", noisy = true, berth = "motor canoe" },
            new KitType("drowned bell", BuildingRole.Sacred, false, 10f, 10f, DrownedBell, "the sacred water: a gate of two tarred piles at the street with the ship's bell hung under its yard, a plank walk to a ring of piles roped together round a sunk bow, her broken mast leaning") { berth = "longship" },
            new KitType("fish market", BuildingRole.Market, true, 12f, 16f, FishMarket, "the market: two longships lashed side by side and decked across as one stage, hatch stalls along its edges under sails on posts"),
            new KitType("boardwalk", BuildingRole.Street, false, 6f, 1.6f, Boardwalk, "a plank span between two hulls, hinged on one and resting on the other: the street that moves"),
            new KitType("gangway", BuildingRole.Street, false, 1.2f, 4f, Gangway, "a cleated plank from the street up a hull's side, hinged at its top"),
            new KitType("mooring pile", BuildingRole.Street, false, 1f, 1f, Pile, "a tarred pile driven in the shallows, lashed round with rope; it does not move"),
            new KitType("lantern mast", BuildingRole.Street, false, 3f, 1f, LanternMast, "a stump mast on a hull with a yard of lanterns, lit at night along the streets"),
            new KitType("chandler", BuildingRole.Shop, true, 6f, 16f, Chandler, "the chandlery: a longship under a tent of old sail from mast to mast, wider than her sides, lanterns hung from its ridge, nets and chests beneath") { sign = "a sail", word = "chandlery", berth = "longship" },
            new KitType("salvage seller", BuildingRole.Shop, true, 6f, 16f, SalvageSeller, "the salvage hull: a longship with a low counter house aft, anchors and a heap of iron on her deck, sheer legs over her bow with an anchor in the tackle, a wreck's canoe sunk alongside") { sign = "an anchor", word = "salvage hull", berth = "longship" },
            new KitType("rope maker", BuildingRole.Shop, true, 6f, 16f, RopeMaker, "the rope hull: a longship as a rope walk, spreader posts along her deck carrying the strands overhead from her stern to the twisting wheel at her bow and on to a tarred pile ahead, coils flaked on deck") { sign = "a knot", word = "rope hull", berth = "longship" },
            new KitType("fishmonger", BuildingRole.Shop, true, 6f, 16f, Fishmonger, "the fish hull: a longship with drying racks along her sides and poles run out over the water hung with split fish, a counter under an awning at her stern") { sign = "a fish", word = "fish hull", berth = "longship" },
            new KitType("inn", BuildingRole.Shop, true, 8f, 26f, Inn, "the inn: a longship with a sterncastle of two storeys, its upper oversailing her sides on knees, a lantern mast amidships and a sail over the tables on her foredeck") { floors = 2, zone = CityZone.Waterfront, sign = "a lantern", word = "inn", berth = "longship" },
            new KitType("fish landing", BuildingRole.Works, false, 6f, 12f, FishLanding, "a low stage on piles at the street with a gutting table and baskets, a ramp of planks down to the shore and two canoes drawn up on it") { zone = CityZone.Waterfront, trade = "fisher", water = true, wades = true, berth = "motor canoe" },
            new KitType("workshop", BuildingRole.Works, false, 8f, 26f, WorkshopHull, "a longship's hull opened as a workshop: her deck cleared for the work, a canvas awning on worn-plank posts over its middle, a bench along her side, salvaged plank racked under the awning, a tar pot on a stone hearth and sheer legs over her bow to lift what is worked") { floors = 2, berth = "longship" },
        },
        new[]
        {
            KitType.Piece(FurnitureKind.Bed, "berths", 2.2f, 0.9f, Berths, "berths in a hull: two plank bunks one over the other between four posts, each with its lee board so a sleeper stays in when the hulk works, a sailcloth mattress on each; lie"),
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

    public static float Hull(KitRecipe r, KitHullLines h, float xc, float z0, float cut, bool flip = false, float lift = 0f, int brokenAft = -1, int from = 0, int strakes = Strakes, int gapAt = -1, bool rail = true, bool alongZ = true)
    {
        float Y(float y) => flip ? lift - y : y + h.depth + lift;
        float A(int i) => z0 + h.Z(i) - h.Z(from);
        Vector3 P(float along, float y, float across) => alongZ ? new Vector3(xc + across, y, along) : new Vector3(along, y, xc + across);
        void Slab(string look, Vector3 a, Vector3 b) => r.Box(look, Vector3.Min(a, b), Vector3.Max(a, b));
        float top = Mathf.Min(h.depth, cut);
        r.Begin(KitPart.Plank, Tar);
        for (int i = from; i + 1 < KitHullLines.Stations; i++)
        {
            for (int k = 0; k < strakes; k++)
            {
                float f0 = (k + 0.5f) / strakes;
                float Height(int s) => h.Bottom(s) + (Mathf.Min(h.Top(s), top - h.depth) - h.Bottom(s)) * f0;
                float Width(int s) => h.HalfWidth(s) * (0.55f + 0.45f * f0);
                if (i < brokenAft && k >= strakes - 2) continue;
                float rowHigh = (Mathf.Min(h.Top(i), top - h.depth) - h.Bottom(i)) / strakes + 0.02f;
                string look = k * Strakes < 2 * strakes ? Tar : (Seeded.Unit(r.seed, i, k) < 0.15f ? Fresh : Worn);
                for (int side = -1; side <= 1; side += 2)
                    Plank(r, look, P(A(i), Y(Height(i)), side * Width(i)), P(A(i + 1), Y(Height(i + 1)), side * Width(i + 1)), rowHigh);
            }
        }
        float deck = Y(flip ? h.Bottom(4) : top - h.depth);
        if (flip) return deck;
        if (from > 0)
        {
            float hw = h.HalfWidth(from) - PlankThick;
            Slab(Fresh, P(A(from), Y(h.Bottom(from)) + 0.1f, -hw), P(A(from) + PlankThick, deck, hw));
        }
        r.Begin(KitPart.Decking, Worn);
        for (int i = from; i + 1 < KitHullLines.Stations; i++)
        {
            float hw = Mathf.Min(h.HalfWidth(i), h.HalfWidth(i + 1)) - PlankThick;
            if (hw < 0.2f || i < brokenAft) continue;
            Slab(Worn, P(A(i), deck - PlankThick, -hw), P(A(i + 1), deck, hw));
        }
        if (brokenAft < 0 && rail)
        {
            r.Begin(KitPart.Plank, Worn);
            for (int i = from; i + 1 < KitHullLines.Stations; i++)
            {
                if (i == gapAt || h.HalfWidth(i) + h.HalfWidth(i + 1) <= 0.4f) continue;
                for (int side = -1; side <= 1; side += 2)
                    Plank(r, Worn, P(A(i), deck + Bulwark * 0.5f, side * (h.HalfWidth(i) - PlankThick)), P(A(i + 1), deck + Bulwark * 0.5f, side * (h.HalfWidth(i + 1) - PlankThick)), Bulwark);
            }
        }
        int patches = 1 + Mathf.FloorToInt(Seeded.Unit(r.seed, 41) * 3f);
        r.Begin(KitPart.Panel, Canvas);
        for (int p = 0; p < patches; p++)
        {
            int i = Mathf.Clamp(2 + Mathf.FloorToInt(Seeded.Unit(r.seed, 42, p) * 4f), from, KitHullLines.Stations - 2);
            float y = Y(h.Bottom(i) + h.height[i] * 0.7f);
            float hw = h.HalfWidth(i) + PlankThick * 0.6f, run = Mathf.Min(1.3f, A(i + 1) - A(i));
            Slab(p % 2 == 0 ? Canvas : Fresh, P(A(i) + 0.3f * run / 1.3f, y - 0.25f, -hw - 0.02f), P(A(i) + run, y + 0.25f, -hw + 0.02f));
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

    static float Boarded(KitHullLines h, int from) => h.half[from] < 0.3f ? h.Z(from + 1) - h.Z(from) : 0.3f;

    static void Landing(KitRecipe r, float x, float wide, float level)
    {
        KitParts.Post(r, Tar, new Vector3(x - wide * 0.5f, 0f, 0.15f), level, 0.22f);
        KitParts.Post(r, Tar, new Vector3(x + wide * 0.5f, 0f, 0.15f), level, 0.22f);
        KitParts.Decking(r, Worn, new Vector3(x - wide * 0.5f - 0.1f, level - 0.06f, 0.05f), wide + 0.2f, LandingDeep - 0.05f, 0.06f, 0.3f, true);
    }

    static void Gangplank(KitRecipe r, float x, float wide, float z0, float z1, float y0, float y1)
    {
        float lo = Mathf.Min(y0, y1), hi = Mathf.Max(y0, y1);
        if (hi - lo < 0.15f) KitParts.Decking(r, Worn, new Vector3(x - wide * 0.5f, hi - 0.06f, z0), wide, z1 - z0, 0.06f, 0.3f, true);
        else KitParts.Stair(r, Worn, null, new Vector3(x - wide * 0.5f, lo, z0), wide, z1 - z0, lo, hi, true, y1 > y0);
    }

    static float Afloat(KitRecipe r, KitHullLines h, float xc, float zs, float cut, float lift, int from = 0, int strakes = Strakes)
    {
        float deck = Hull(r, h, xc, zs, cut, false, lift, -1, from, strakes, from);
        r.waterline = lift + h.depth * WaterShare;
        float street = r.waterline + StreetAbove, on = zs + Boarded(h, from);
        Landing(r, xc, 1.4f, street);
        Gangplank(r, xc, 0.9f, LandingDeep, on, street, deck);
        r.floor = deck;
        r.Door(xc, 0.9f, 2f, on - 0.15f, deck);
        return deck;
    }

    static void Lantern(KitRecipe r, Vector3 at)
    {
        KitParts.Beam(r, Rope, at, at - new Vector3(0f, 0.3f, 0f), 0.015f);
        r.Begin(KitPart.Tub, Canvas);
        r.Add(SolidShape.Round, Canvas, at - new Vector3(0f, 0.45f, 0f), new Vector3(0.2f, 0.3f, 0.2f), Quaternion.identity);
    }

    static void Shore(KitRecipe r, Vector3 foot, Vector3 head) => KitParts.Beam(r, Worn, foot, head, 0.16f);

    static void Flagship(KitRecipe r)
    {
        var h = Ship;
        float xc = r.frontage * 0.5f, zs = SternAt;
        float deck = Afloat(r, h, xc, zs, h.depth * 0.8f, 0f);
        float hw = h.HalfWidth(1) - 0.4f, cw = hw * 2f, x0 = xc - hw, c0 = zs + 1.2f, c1 = zs + 7.5f, high = 2.4f;
        KitParts.Wall(r, Worn, null, null, new Vector3(x0, deck, c0), true, cw, high, 0.12f, 0f, new KitOpening(hw - 0.6f, 1.2f, 2f), new KitOpening(0.5f, 0.7f, 0.6f, 1.1f), new KitOpening(cw - 1.2f, 0.7f, 0.6f, 1.1f));
        KitParts.Wall(r, Worn, null, null, new Vector3(x0, deck, c1 - 0.12f), true, cw, high, 0.12f, 0f, new KitOpening(hw - 0.6f, 1.2f, 2f));
        KitParts.Wall(r, Worn, null, null, new Vector3(x0, deck, c0 + 0.12f), false, c1 - c0 - 0.24f, high, 0.12f, 0f, new KitOpening(1f, 0.8f, 0.8f, 1f), new KitOpening(3.6f, 0.8f, 0.8f, 1f));
        KitParts.Wall(r, Worn, null, null, new Vector3(x0 + cw - 0.12f, deck, c0 + 0.12f), false, c1 - c0 - 0.24f, high, 0.12f, 0f, new KitOpening(1f, 0.8f, 0.8f, 1f), new KitOpening(3.6f, 0.8f, 0.8f, 1f));
        KitParts.FlatRoof(r, Tar, Worn, new Vector3(x0 - 0.1f, deck + high, c0 - 0.1f), cw + 0.2f, c1 - c0 + 0.2f, 0.12f, 0.9f, 0.08f);
        foreach (float s in new[] { -1f, 1f })
        {
            KitParts.Post(r, Worn, new Vector3(xc + s * 1.7f, deck, zs + 0.5f), 3.2f, 0.12f);
            Lantern(r, new Vector3(xc + s * 1.7f, deck + 3.1f, zs + 0.75f));
        }
        float main = zs + 15f, fore = zs + 22f;
        KitParts.Post(r, Worn, new Vector3(xc, deck, main), 9f, 0.5f);
        KitParts.Beam(r, Worn, new Vector3(xc - 4.5f, deck + 8.2f, main), new Vector3(xc + 4.5f, deck + 8.2f, main), 0.2f);
        KitParts.Post(r, Worn, new Vector3(xc, deck, fore), 5.5f, 0.4f);
        KitParts.Beam(r, Worn, new Vector3(xc - 3f, deck + 5f, fore), new Vector3(xc + 3f, deck + 5f, fore), 0.16f);
        foreach (float s in new[] { -1f, 1f })
        {
            Lantern(r, new Vector3(xc + s * 4.3f, deck + 8.1f, main));
            Lantern(r, new Vector3(xc + s * 2.8f, deck + 4.9f, fore));
        }
        float bow = zs + h.length;
        KitParts.Beam(r, Worn, new Vector3(xc, deck + 0.5f, bow - 1f), new Vector3(xc, deck + 2.4f, bow + 5f), 0.3f);
        float piles = bow + 10f;
        foreach (float s in new[] { -1f, 1f })
        {
            KitParts.Post(r, Tar, new Vector3(xc + s * 3.2f, 0f, piles), 4.6f, 0.45f);
            KitParts.Lashing(r, new Vector3(xc + s * 3.2f, 4.1f, piles), 0.45f);
            KitParts.Beam(r, Rope, new Vector3(xc + s * 0.9f, deck + 0.3f, bow - 2.5f), new Vector3(xc + s * 3.2f, 4.1f, piles), 0.06f);
        }
        KitBuildings.Inner(r, Worn, null, x0, c0, cw, c1 - c0, 0.12f, 0f);
        float mid = (c0 + c1) * 0.5f;
        r.Place(KitBuildings.Furniture(Id, "capstan table"), xc, mid + 0.6f, 0f);
        r.Place(KitBuildings.Furniture(Id, "thwart bench"), xc, mid - 0.9f, 0f);
        r.Place(KitBuildings.Furniture(Id, "sea chest"), x0 + 0.5f, c0 + 1.6f, 90f);
        r.Place(KitBuildings.Furniture(Id, "sea chest"), x0 + cw - 0.5f, c0 + 1.6f, 270f);
        r.Place(KitBuildings.Furniture(Id, "galley stove"), x0 + 0.85f, c1 - 0.65f, 0f);
        r.Place(KitBuildings.Furniture(Id, "lantern hook"), x0 + cw - 0.7f, c1 - 0.4f, 0f);
        var stall = KitBuildings.Furniture(Id, "hatch stall");
        for (float z = c1 + 2.2f; z < fore + 1f; z += 3f)
        {
            if (Mathf.Abs(z - main) < 1.6f || Mathf.Abs(z - fore) < 1.6f) continue;
            r.Place(stall, xc - 1.9f, z, 90f);
            r.Place(stall, xc + 1.9f, z, 270f);
        }
        r.Place(KitBuildings.Furniture(Id, "water cask"), xc, fore + 2.2f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, bow));
        r.Block(SolidShape.Box, Worn, new Vector3(x0, deck, c0), new Vector3(x0 + cw, deck + high + 1f, c1));
        r.Block(SolidShape.Round, Worn, new Vector3(xc - 0.25f, deck, main - 0.25f), new Vector3(xc + 0.25f, deck + 9f, main + 0.25f));
    }

    static void BreakingYard(KitRecipe r)
    {
        var h = Longship;
        var need = KitRecipe.ShipNeeds;
        float w = r.frontage, xc = w * 0.5f, x0 = xc - need.x * 0.5f, x1 = xc + need.x * 0.5f;
        float z0 = YardHead, z1 = z0 + YardRoom, keel = DockFloor + KeelBlock;
        r.waterline = h.depth * WaterShare;
        float street = r.waterline + StreetAbove;
        float hulkX = x0 - 0.9f - h.HalfWidth(4);
        foreach (float s in new[] { -1f, 1f })
        {
            float hx = xc + s * (xc - hulkX);
            for (int n = 0; n < 2; n++)
            {
                float hz = z0 + 0.5f + n * (h.length + 0.6f);
                float deck = Hull(r, h, hx, hz, h.depth, false, 0f, -1, 0, 3, -1);
                float inner = xc + s * (need.x * 0.5f + 0.12f);
                for (int k = 1; k <= 3; k++)
                {
                    float z = hz + h.length * k / 4f;
                    Shore(r, new Vector3(hx + (inner - hx) * 0.45f, deck, z), new Vector3(inner, 3.2f, z));
                }
                KitParts.Lashing(r, new Vector3(hx, deck + 0.3f, hz + h.length + 0.3f), 0.25f, false);
            }
        }
        KitParts.Decking(r, Worn, new Vector3(x0 - 0.8f, 0f, z0), need.x + 1.6f, YardRoom, DockFloor, 0.6f, true);
        r.Begin(KitPart.Footing, Fresh);
        for (float z = z0 + 1f; z < z1 - 0.5f; z += 2f)
        {
            r.Box(Tar, new Vector3(xc - 0.45f, DockFloor, z - 0.35f), new Vector3(xc + 0.45f, DockFloor + KeelBlock * 0.5f, z + 0.35f));
            r.Box(Fresh, new Vector3(xc - 0.35f, DockFloor + KeelBlock * 0.5f, z - 0.3f), new Vector3(xc + 0.35f, keel, z + 0.3f));
        }
        for (float z = z0 + 4f; z < z1 - 3f; z += 6f)
            foreach (float s in new[] { -1f, 1f })
                Shore(r, new Vector3(xc + s * (need.x * 0.5f + 0.7f), DockFloor, z), new Vector3(xc + s * (need.x * 0.5f + 0.12f), 1.8f, z));
        r.ShipOn(new Vector3(x0, keel, z0), new Vector3(x1, keel + need.y, z1));
        float headTo = z0 - 0.6f;
        KitParts.Decking(r, Worn, new Vector3(0.2f, street - 0.08f, 0.05f), w - 0.4f, headTo - 0.05f, 0.08f, 0.35f, false);
        foreach (float x in new[] { 0.4f, w - 0.4f })
            foreach (float z in new[] { 0.4f, headTo - 0.3f })
                KitParts.Post(r, Tar, new Vector3(x, 0f, z), street - 0.08f, 0.3f);
        r.floor = street;
        r.Door(xc, 1.4f, 2.2f, 0.3f, street);
        for (int layer = 0; layer < 4; layer++)
            KitParts.Decking(r, layer % 2 == 0 ? Worn : Fresh, new Vector3(0.6f, street + layer * 0.14f, 1.4f), 2.8f, 3.2f, 0.12f, 0.4f, layer % 2 == 0);
        r.Begin(KitPart.Beam, Worn);
        for (int k = 0; k < 5; k++)
        {
            float y = street + 0.12f + (k % 3) * 0.24f, x = w - 0.9f - (k % 2) * 0.35f - (k / 3) * 0.7f;
            r.Add(SolidShape.Round, k % 2 == 0 ? Worn : Tar, new Vector3(x, y, 3.4f), new Vector3(0.24f, 4.6f, 0.24f), Quaternion.Euler(90f, 0f, 0f));
        }
        r.Place(KitBuildings.Furniture(Id, "rope coil"), xc - 2.2f, 1.6f, 0f, street);
        r.Place(KitBuildings.Furniture(Id, "rope coil"), xc + 2.3f, 1.4f, 0f, street);
        KitParts.Footing(r, Stone, new Vector3(xc + 2.4f, street, 4.8f), 0.4f, 0.3f, r.seed);
        float legs = headTo - 0.3f, apex = street + 7f;
        foreach (float s in new[] { -1f, 1f })
        {
            KitParts.Beam(r, Worn, new Vector3(xc + s * 2.6f, street, legs - 0.6f), new Vector3(xc, apex, legs), 0.26f);
            KitParts.Beam(r, Rope, new Vector3(xc, apex, legs), new Vector3(xc + s * 3.2f, street, 1.2f), 0.03f);
        }
        KitParts.Lashing(r, new Vector3(xc, apex - 0.1f, legs), 0.3f);
        KitParts.Beam(r, Rope, new Vector3(xc, apex - 0.2f, legs), new Vector3(xc, street + 2.4f, legs), 0.04f);
        r.Begin(KitPart.Beam, Tar);
        for (float x = 0.5f; x < w - 0.5f; x += 0.55f)
            r.Add(SolidShape.Round, Tar, new Vector3(x, 0.3f, z1 + 1.2f), new Vector3(0.45f, 2f, 0.45f), Quaternion.Euler(90f, 0f, 0f));
        KitParts.Beam(r, Rope, new Vector3(0.4f, 0.55f, z1 + 1.2f), new Vector3(w - 0.4f, 0.55f, z1 + 1.2f), 0.04f);
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(hulkX - h.HalfWidth(4), 0f, z0 + 0.5f), new Vector3(hulkX + h.HalfWidth(4), h.depth, z0 + 0.5f + 2f * h.length + 0.6f));
        r.Block(SolidShape.Box, Tar, new Vector3(w - hulkX - h.HalfWidth(4), 0f, z0 + 0.5f), new Vector3(w - hulkX + h.HalfWidth(4), h.depth, z0 + 0.5f + 2f * h.length + 0.6f));
        r.Block(SolidShape.Box, Worn, new Vector3(0.2f, 0f, 0.05f), new Vector3(w - 0.2f, street + 0.6f, headTo));
    }

    static void GreatHull(KitRecipe r)
    {
        var h = Ship;
        float xc = r.frontage * 0.5f, zs = SternAt;
        float deck = Afloat(r, h, xc, zs, h.depth * 0.62f, 0f);
        float hw = h.HalfWidth(2) - 0.5f, sw = hw * 2f, x0 = xc - hw, s0 = zs + 2.5f, s1 = zs + 20.5f, high = 2.6f;
        KitParts.Wall(r, Worn, null, null, new Vector3(x0, deck, s0), true, sw, high, 0.12f, 0f, new KitOpening(hw - 1f, 2f, 2.3f));
        KitParts.Wall(r, Worn, null, null, new Vector3(x0, deck, s1 - 0.12f), true, sw, high, 0.12f, 0f);
        foreach (float wx in new[] { x0, x0 + sw - 0.12f })
            KitParts.Wall(r, Worn, null, null, new Vector3(wx, deck, s0 + 0.12f), false, s1 - s0 - 0.24f, high, 0.12f, 0f, new KitOpening(3f, 1.2f, 0.9f, 1.2f), new KitOpening(8.5f, 1.2f, 0.9f, 1.2f), new KitOpening(14f, 1.2f, 0.9f, 1.2f));
        KitParts.ShingleRoof(r, Tar, Worn, new Vector3(x0 - 0.15f, deck + high, s0 - 0.15f), sw + 0.3f, s1 - s0 + 0.3f, 1.3f, true);
        float hatch = s1 + 2.2f;
        KitBuildings.Slab(r, KitPart.Plank, Worn, new Vector3(xc - 1.2f, deck, hatch - 1.1f), new Vector3(xc + 1.2f, deck + 0.45f, hatch + 1.1f));
        float mast = hatch + 2.6f;
        KitParts.Post(r, Worn, new Vector3(xc, deck, mast), 8f, 0.4f);
        KitParts.Beam(r, Fresh, new Vector3(xc, deck + 1.5f, mast - 0.2f), new Vector3(xc + 0.4f, deck + 5.6f, hatch), 0.18f);
        KitParts.Beam(r, Rope, new Vector3(xc, deck + 7.8f, mast), new Vector3(xc + 0.4f, deck + 5.6f, hatch), 0.03f);
        KitParts.Beam(r, Rope, new Vector3(xc + 0.4f, deck + 5.6f, hatch), new Vector3(xc + 0.4f, deck + 1.6f, hatch), 0.03f);
        foreach (float s in new[] { -1f, 1f })
        {
            for (int k = 0; k < 2; k++) KitParts.Tub(r, Worn, new Vector3(xc + s * 1.9f, deck, hatch - 0.8f + k * 1.1f), 0.8f, 1f);
            KitParts.Tub(r, Tar, new Vector3(xc + s * 1.9f, deck + 1f, hatch - 0.25f), 0.7f, 0.9f);
        }
        float lx = xc - h.beam * 0.5f - 0.2f - MotorCanoe.HalfWidth(4);
        if (lx - MotorCanoe.HalfWidth(4) > 0.05f)
        {
            Hull(r, MotorCanoe, lx, zs + 8f, MotorCanoe.depth, false, 0f, -1, 0, 2);
            KitParts.Beam(r, Rope, new Vector3(lx + 0.4f, 0.5f, zs + 9f), new Vector3(xc - h.beam * 0.5f + 0.2f, deck, zs + 9.5f), 0.03f);
        }
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length));
        r.Block(SolidShape.Box, Worn, new Vector3(x0, deck, s0), new Vector3(x0 + sw, deck + high, s1));
        r.Block(SolidShape.Prism, Tar, new Vector3(x0 - 0.15f, deck + high, s0 - 0.15f), new Vector3(x0 + sw + 0.15f, deck + high + 1.3f, s1 + 0.15f));
    }

    static void MiddlingHull(KitRecipe r)
    {
        var h = Longship;
        var v = r.variant;
        float xc = r.frontage * 0.5f, zs = SternAt, lift = 0.6f;
        float deck = Afloat(r, h, xc, zs, h.depth, lift);
        r.floor = 0f;
        KitParts.Post(r, Tar, new Vector3(xc, 0f, zs + 3f), lift, 0.3f);
        KitParts.Post(r, Tar, new Vector3(xc, 0f, zs + h.length - 3f), lift, 0.3f);
        float c0 = zs + 3.4f, c1 = zs + h.length - 3.4f, cw = 2f * h.HalfWidth(2) - 0.3f, x0 = xc - cw * 0.5f, high = v.tall == 1 ? 2.4f : 2f;
        float at = (c1 - c0) * (0.25f + 0.25f * v.door);
        KitParts.Wall(r, Worn, null, null, new Vector3(x0, deck, c0), true, cw, high, 0.1f, 0f, new KitOpening(cw * 0.5f - 0.45f, 0.9f, Mathf.Min(1.9f, high - 0.1f)));
        KitParts.Wall(r, Worn, null, null, new Vector3(x0, deck, c1 - 0.1f), true, cw, high, 0.1f, 0f);
        KitParts.Wall(r, Worn, null, null, new Vector3(x0, deck, c0 + 0.1f), false, c1 - c0 - 0.2f, high, 0.1f, 0f, new KitOpening(at, 0.7f, 0.6f, 1f));
        KitParts.Wall(r, Worn, null, null, new Vector3(x0 + cw - 0.1f, deck, c0 + 0.1f), false, c1 - c0 - 0.2f, high, 0.1f, 0f, new KitOpening(c1 - c0 - 1.4f - at * 0.5f, 0.7f, 0.6f, 1f));
        KitParts.ShingleRoof(r, Tar, Worn, new Vector3(x0 - 0.1f, deck + high, c0 - 0.1f), cw + 0.2f, c1 - c0 + 0.2f, 0.7f + 0.1f * v.age, true, 0.5f, 2);
        KitParts.Lashing(r, new Vector3(xc - h.HalfWidth(1), deck - 0.3f, zs + 1f), 0.2f);
        if (v.extra == 1)
        {
            r.Begin(KitPart.Panel, Canvas);
            r.Add(SolidShape.Box, Canvas, new Vector3(xc, deck + 1.6f, c1 + 0.8f), new Vector3(1.6f, 0.03f, 1.6f), Quaternion.Euler(12f, 0f, 0f));
            KitParts.Post(r, Worn, new Vector3(xc - 0.6f, deck, c1 + 1.4f), 1.4f, 0.08f);
            KitParts.Post(r, Worn, new Vector3(xc + 0.6f, deck, c1 + 1.4f), 1.4f, 0.08f);
        }
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, lift, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length));
        r.Block(SolidShape.Box, Worn, new Vector3(x0, deck, c0), new Vector3(x0 + cw, deck + high, c1));
        r.Block(SolidShape.Prism, Tar, new Vector3(x0, deck + high, c0), new Vector3(x0 + cw, deck + high + 0.8f, c1));
    }

    static void HalfSunk(KitRecipe r)
    {
        var h = Longship;
        var v = r.variant;
        float xc = r.frontage * 0.5f, zs = SternAt;
        int broken = 2 + v.extra;
        float deck = Hull(r, h, xc, zs, h.depth, false, 0f, broken);
        r.waterline = -1f;
        float on = zs + h.Z(broken) - h.Z(0) + 0.2f;
        Gangplank(r, xc, 0.8f, 0.1f, on, 0.35f, deck);
        r.Door(xc, 0.8f, 1.6f, Mathf.Min(on - 0.15f, r.depth * 0.38f), deck);
        float c0 = on + 0.8f + 0.4f * v.door, c1 = zs + h.length - 2.5f;
        foreach (float z in new[] { c0, c1 })
        {
            KitParts.Post(r, Worn, new Vector3(xc - 0.9f, deck, z), 1.8f, 0.08f);
            KitParts.Post(r, Worn, new Vector3(xc + 0.9f, deck, z), 1.8f, 0.08f);
        }
        KitParts.Beam(r, Rope, new Vector3(xc, deck + 1.8f, c0), new Vector3(xc, deck + 1.8f, c1), 0.03f);
        KitParts.ShingleRoof(r, Canvas, null, new Vector3(xc - 1.2f, deck, c0), 2.4f, c1 - c0, 1.8f, true);
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length));
        r.Block(SolidShape.Prism, Canvas, new Vector3(xc - 1.2f, deck, c0), new Vector3(xc + 1.2f, deck + 1.8f, c1));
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
        Hull(r, h, zc, x0, h.depth, true, lift, alongZ: false);
        float door = x0 + h.length * (0.3f + 0.2f * v.door);
        KitParts.Panel(r, Canvas, new Vector3(x0 + h.length * 0.15f, 0f, zc - 0.63f), new Vector3(door - 0.45f, lift, zc - 0.6f));
        KitParts.Panel(r, Canvas, new Vector3(door + 0.45f, 0f, zc - 0.63f), new Vector3(x0 + h.length * 0.85f, lift, zc - 0.6f));
        r.Begin(KitPart.Floor, Cloth);
        r.Box(Cloth, new Vector3(x0 + 1.2f, 0f, zc - 0.45f), new Vector3(x0 + h.length - 1.2f, 0.12f, zc + 0.45f));
        r.Door(door, 0.9f, lift, zc - 0.62f, 0f);
        if (v.extra == 1) r.Place(KitBuildings.Furniture(Id, "net rack"), x0 + h.length * 0.5f, 0.35f, 0f, 0f);
        r.Block(SolidShape.Prism, Tar, new Vector3(x0, 0f, zc - h.beam * 0.5f), new Vector3(x0 + h.length, lift + h.depth, zc + h.beam * 0.5f), 90f);
    }

    static void ShopSign(KitRecipe r, float xc, float deck, float z, string thing, SolidShape shape, Vector3 size, string word)
    {
        KitBuildings.Sign(r, Fresh, Tar, thing, new Vector3(xc + 0.55f, deck + 2.3f, z), 1f, shape, size);
        r.sign = word;
    }

    static void Inn(KitRecipe r)
    {
        var h = Longship;
        float xc = r.frontage * 0.5f, zs = SternAt;
        float deck = Afloat(r, h, xc, zs, h.depth, 0f);
        float on = zs + Boarded(h, 0), hw = h.HalfWidth(2) - 0.15f, c0 = on + 0.3f, c1 = zs + 6.5f, low = 2.3f;
        KitParts.Wall(r, Worn, null, null, new Vector3(xc - hw, deck, c0), true, hw * 2f, low, 0.1f, 0f, new KitOpening(hw - 0.5f, 1f, 2f));
        KitParts.Wall(r, Worn, null, null, new Vector3(xc - hw, deck, c1 - 0.1f), true, hw * 2f, low, 0.1f, 0f, new KitOpening(hw - 0.5f, 1f, 2f));
        foreach (float wx in new[] { xc - hw, xc + hw - 0.1f })
            KitParts.Wall(r, Worn, null, null, new Vector3(wx, deck, c0 + 0.1f), false, c1 - c0 - 0.2f, low, 0.1f, 0f, new KitOpening(1.2f, 0.7f, 0.6f, 1f));
        float up = deck + low, uw = Mathf.Min(4.6f, r.frontage - 0.6f), u0 = on - 0.2f, u1 = c1 + 0.6f, uhigh = 2.1f;
        KitBuildings.Slab(r, KitPart.FlatRoof, Worn, new Vector3(xc - uw * 0.5f, up, u0), new Vector3(xc + uw * 0.5f, up + 0.12f, u1));
        KitParts.Wall(r, Worn, null, null, new Vector3(xc - uw * 0.5f, up + 0.12f, u0), true, uw, uhigh, 0.1f, 0f, new KitOpening(0.6f, 0.8f, 0.8f, 0.9f), new KitOpening(uw - 1.4f, 0.8f, 0.8f, 0.9f));
        KitParts.Wall(r, Worn, null, null, new Vector3(xc - uw * 0.5f, up + 0.12f, u1 - 0.1f), true, uw, uhigh, 0.1f, 0f, new KitOpening(uw * 0.5f - 0.4f, 0.8f, 0.8f, 0.9f));
        foreach (float wx in new[] { xc - uw * 0.5f, xc + uw * 0.5f - 0.1f })
            KitParts.Wall(r, Worn, null, null, new Vector3(wx, up + 0.12f, u0 + 0.1f), false, u1 - u0 - 0.2f, uhigh, 0.1f, 0f, new KitOpening(1.5f, 0.8f, 0.8f, 0.9f));
        KitParts.ShingleRoof(r, Tar, Worn, new Vector3(xc - uw * 0.5f - 0.15f, up + 0.12f + uhigh, u0 - 0.15f), uw + 0.3f, u1 - u0 + 0.3f, 1.4f, false);
        foreach (float s in new[] { -1f, 1f })
            foreach (float z in new[] { c0 + 0.6f, c1 - 0.4f })
                KitParts.Beam(r, Worn, new Vector3(xc + s * (h.HalfWidth(2) - 0.05f), deck - 0.2f, z), new Vector3(xc + s * (uw * 0.5f - 0.15f), up - 0.05f, z), 0.12f);
        float mast = c1 + 1.2f, a0 = mast + 0.8f, a1 = zs + h.length - 3.2f;
        KitParts.Post(r, Worn, new Vector3(xc, deck, mast), 7f, 0.3f);
        KitParts.Beam(r, Worn, new Vector3(xc - 2.4f, deck + 6.5f, mast), new Vector3(xc + 2.4f, deck + 6.5f, mast), 0.12f);
        foreach (float s in new[] { -1f, 1f }) Lantern(r, new Vector3(xc + s * 2.2f, deck + 6.4f, mast));
        KitParts.Beam(r, Rope, new Vector3(xc, deck + 6.8f, mast), new Vector3(xc, deck + 2f, zs + h.length - 0.4f), 0.02f);
        foreach (float s in new[] { -1f, 1f })
            foreach (float z in new[] { a0, a1 })
                KitParts.Post(r, Worn, new Vector3(xc + s * 0.95f, deck, z), 2.3f, 0.08f);
        r.Begin(KitPart.Panel, Canvas);
        r.Add(SolidShape.Box, Canvas, new Vector3(xc, deck + 2.35f, (a0 + a1) * 0.5f), new Vector3(2.4f, 0.03f, a1 - a0 + 0.6f), Quaternion.identity);
        ShopSign(r, xc, deck, zs + 1.2f, Canvas, SolidShape.Round, new Vector3(0.3f, 0.45f, 0.3f), "a lantern");
        KitBuildings.Inner(r, Worn, null, xc - hw, c0, hw * 2f, a1 + 0.6f - c0, 0.1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "sea chest"), xc - hw + 0.45f, c0 + 1.6f, 90f);
        r.Place(KitBuildings.Furniture(Id, "lantern hook"), xc - hw + 0.6f, c1 - 0.35f, 0f);
        r.Place(KitBuildings.Furniture(Id, "capstan table"), xc, (a0 + a1) * 0.5f, 0f);
        r.Place(KitBuildings.Furniture(Id, "thwart bench"), xc, (a0 + a1) * 0.5f - 1.3f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length));
        r.Block(SolidShape.Box, Worn, new Vector3(xc - uw * 0.5f, deck, u0), new Vector3(xc + uw * 0.5f, up + uhigh, u1));
        r.Block(SolidShape.Round, Worn, new Vector3(xc - 0.15f, deck, mast - 0.15f), new Vector3(xc + 0.15f, deck + 7f, mast + 0.15f));
    }

    static void Chandler(KitRecipe r)
    {
        var h = Longship;
        float xc = r.frontage * 0.5f, zs = SternAt;
        float deck = Afloat(r, h, xc, zs, h.depth, 0f);
        float m0 = zs + 3f, m1 = zs + h.length - 2.6f, ridge = deck + 4f, half = Mathf.Min(2.7f, xc - 0.2f), eave = deck + 1.3f;
        KitParts.Post(r, Worn, new Vector3(xc, deck, m0), 4.3f, 0.22f);
        KitParts.Post(r, Worn, new Vector3(xc, deck, m1), 4.3f, 0.22f);
        KitParts.Beam(r, Rope, new Vector3(xc, ridge, m0), new Vector3(xc, ridge, m1), 0.04f);
        KitParts.ShingleRoof(r, Canvas, null, new Vector3(xc - half, eave, m0 - 0.4f), half * 2f, m1 - m0 + 0.8f, ridge - eave, true);
        foreach (float s in new[] { -1f, 1f })
        {
            KitParts.Beam(r, Rope, new Vector3(xc + s * half, eave, m0), new Vector3(xc + s * (h.HalfWidth(2) - 0.1f), deck + 0.9f, m0 + 0.6f), 0.02f);
            KitParts.Beam(r, Rope, new Vector3(xc + s * half, eave, m1), new Vector3(xc + s * (h.HalfWidth(6) - 0.1f), deck + 0.9f, m1 - 0.6f), 0.02f);
        }
        for (float z = m0 + 1.5f; z < m1 - 0.5f; z += 1.8f) Lantern(r, new Vector3(xc, ridge - 0.3f, z));
        ShopSign(r, xc, deck, zs + 0.9f, Canvas, SolidShape.Box, new Vector3(0.5f, 0.6f, 0.04f), "a sail");
        float f0 = zs + 3.5f, f1 = zs + 10.5f, fw = 2f * h.HalfWidth(2) - 0.3f;
        KitBuildings.Inner(r, Worn, null, xc - fw * 0.5f, f0, fw, f1 - f0, 0.1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "net rack"), xc + fw * 0.5f - 0.35f, (f0 + f1) * 0.5f, 270f);
        r.Place(KitBuildings.Furniture(Id, "sea chest"), xc - fw * 0.5f + 0.4f, f0 + 0.9f, 90f);
        r.Place(KitBuildings.Furniture(Id, "sea chest"), xc - fw * 0.5f + 0.4f, f1 - 1.2f, 90f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length));
        r.Block(SolidShape.Prism, Canvas, new Vector3(xc - half, eave, m0 - 0.4f), new Vector3(xc + half, ridge, m1 + 0.4f));
    }

    static void Anchor(KitRecipe r, Vector3 crown, float high, float lean)
    {
        var ring = crown + new Vector3(lean, high, 0f);
        KitParts.Beam(r, Stone, crown, ring, 0.1f, false);
        KitParts.Beam(r, Stone, ring + new Vector3(0f, -0.25f, -0.5f), ring + new Vector3(0f, -0.25f, 0.5f), 0.08f);
        KitParts.Beam(r, Stone, crown, crown + new Vector3(-0.4f, 0.35f, 0f), 0.09f, false);
        KitParts.Beam(r, Stone, crown, crown + new Vector3(0.4f, 0.35f, 0f), 0.09f, false);
    }

    static void SalvageSeller(KitRecipe r)
    {
        var h = Longship;
        float xc = r.frontage * 0.5f, zs = SternAt;
        float deck = Afloat(r, h, xc, zs, h.depth, 0f);
        float c0 = zs + 2.4f, c1 = zs + 5.6f, cw = 2f * h.HalfWidth(2) - 0.4f, high = 1.9f;
        KitParts.Wall(r, Tar, null, null, new Vector3(xc - cw * 0.5f, deck, c0), true, cw, high, 0.1f, 0f, new KitOpening(cw * 0.5f - 0.5f, 1f, 1.8f));
        KitParts.Wall(r, Tar, null, null, new Vector3(xc - cw * 0.5f, deck, c1 - 0.1f), true, cw, high, 0.1f, 0f, new KitOpening(cw * 0.5f - 0.5f, 1f, 1.8f));
        foreach (float wx in new[] { xc - cw * 0.5f, xc + cw * 0.5f - 0.1f })
            KitParts.Wall(r, Tar, null, null, new Vector3(wx, deck, c0 + 0.1f), false, c1 - c0 - 0.2f, high, 0.1f, 0f, new KitOpening(0.4f, 2.2f, 0.7f, 0.9f));
        KitParts.FlatRoof(r, Worn, null, new Vector3(xc - cw * 0.5f - 0.2f, deck + high, c0 - 0.2f), cw + 0.4f, c1 - c0 + 0.4f, 0.1f, 0f, 0f);
        float foot = zs + h.length - 4.2f, apex = zs + h.length + 0.4f, top = deck + 5.4f;
        foreach (float s in new[] { -1f, 1f })
            KitParts.Beam(r, Worn, new Vector3(xc + s * (h.HalfWidth(6) - 0.2f), deck, foot), new Vector3(xc, top, apex - 0.2f), 0.2f);
        KitParts.Lashing(r, new Vector3(xc, top - 0.1f, apex - 0.2f), 0.25f);
        KitParts.Beam(r, Rope, new Vector3(xc, top - 0.2f, apex - 0.2f), new Vector3(xc, deck + 2.6f, apex - 0.2f), 0.03f);
        Anchor(r, new Vector3(xc, deck + 1.2f, apex - 0.2f), 1.3f, 0f);
        Anchor(r, new Vector3(xc - 0.6f, deck, zs + 7.4f), 1.4f, -0.3f);
        Anchor(r, new Vector3(xc + 0.6f, deck, zs + 9f), 1.2f, 0.3f);
        KitParts.Footing(r, Stone, new Vector3(xc + 0.5f, deck, zs + 11f), 0.35f, 0.28f, r.seed, 7);
        float wx2 = xc + h.HalfWidth(4) + 0.1f + MotorCanoe.HalfWidth(4);
        if (wx2 + MotorCanoe.HalfWidth(4) < r.frontage - 0.05f) Hull(r, MotorCanoe, wx2, zs + 4f, MotorCanoe.depth * 0.6f, false, 0f, 4, 0, 2);
        ShopSign(r, xc, deck, zs + 0.9f, Stone, SolidShape.Prism, new Vector3(0.4f, 0.5f, 0.1f), "an anchor");
        KitBuildings.Inner(r, Worn, null, xc - cw * 0.5f, c0, cw, c1 - c0, 0.1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "sea chest"), xc - cw * 0.5f + 0.4f, c0 + 1.6f, 90f);
        r.Place(KitBuildings.Furniture(Id, "lantern hook"), xc + cw * 0.5f - 0.6f, c1 - 0.35f, 180f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length));
        r.Block(SolidShape.Box, Tar, new Vector3(xc - cw * 0.5f, deck, c0), new Vector3(xc + cw * 0.5f, deck + high, c1));
        r.Block(SolidShape.Pyramid, Worn, new Vector3(xc - h.HalfWidth(6), deck, foot), new Vector3(xc + h.HalfWidth(6), top, apex));
    }

    static void RopeMaker(KitRecipe r)
    {
        var h = Longship;
        float xc = r.frontage * 0.5f, zs = SternAt;
        float deck = Afloat(r, h, xc, zs, h.depth, 0f);
        float w0 = zs + 2.6f, w1 = zs + h.length - 2.4f, over = deck + 2.65f;
        for (float z = w0; z <= w1 + 0.01f; z += (w1 - w0) / 4f)
        {
            float hw = Mathf.Min(1f, h.HalfWidth(Mathf.Clamp(Mathf.RoundToInt((z - zs) / h.length * 8f), 1, 7)) - 0.3f);
            KitParts.Post(r, Worn, new Vector3(xc - hw, deck, z), 2.9f, 0.1f);
            KitParts.Post(r, Worn, new Vector3(xc + hw, deck, z), 2.9f, 0.1f);
            KitParts.Beam(r, Worn, new Vector3(xc - hw, deck + 2.8f, z), new Vector3(xc + hw, deck + 2.8f, z), 0.08f);
        }
        foreach (float dx in new[] { -0.35f, 0f, 0.35f })
            KitParts.Beam(r, Rope, new Vector3(xc + dx, over, w0), new Vector3(xc + dx, over, w1 + 0.6f), 0.03f);
        r.Begin(KitPart.Tub, Fresh);
        r.Add(SolidShape.Round, Fresh, new Vector3(xc, deck + 1.6f, w1 + 0.8f), new Vector3(1.3f, 0.12f, 1.3f), Quaternion.Euler(90f, 0f, 0f));
        KitParts.Post(r, Worn, new Vector3(xc, deck, w1 + 1f), 1.6f, 0.16f);
        var coil = KitBuildings.Furniture(Id, "rope coil");
        r.Place(coil, xc + 0.6f, w0 + 1.2f, 0f, deck);
        r.Place(coil, xc + 0.6f, w0 + 3.4f, 0f, deck);
        float pile = r.depth - 0.35f;
        KitParts.Post(r, Tar, new Vector3(xc, 0f, pile), deck + 2.6f, 0.4f);
        KitParts.Lashing(r, new Vector3(xc, deck + 2.3f, pile), 0.4f);
        KitParts.Beam(r, Rope, new Vector3(xc, deck + 2.3f, pile), new Vector3(xc, over, w1 + 0.6f), 0.05f);
        ShopSign(r, xc, deck, zs + 0.9f, Rope, SolidShape.Round, new Vector3(0.4f, 0.4f, 0.15f), "a knot");
        float f0 = zs + 3.5f, f1 = zs + 10.5f, fw = 2f * h.HalfWidth(2) - 0.3f;
        KitBuildings.Inner(r, Worn, null, xc - fw * 0.5f, f0, fw, f1 - f0, 0.1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "lantern hook"), xc - fw * 0.5f + 0.55f, f0 + 0.3f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length));
        r.Block(SolidShape.Box, Worn, new Vector3(xc - 1f, deck, w0), new Vector3(xc + 1f, deck + 2.9f, w1));
    }

    static void Fishmonger(KitRecipe r)
    {
        var h = Longship;
        float xc = r.frontage * 0.5f, zs = SternAt;
        float deck = Afloat(r, h, xc, zs, h.depth, 0f);
        float on = zs + Boarded(h, 0), k0 = on + 0.5f, k1 = on + 2.1f;
        KitBuildings.Slab(r, KitPart.Plank, Worn, new Vector3(xc + 0.2f, deck, k0), new Vector3(xc + 1f, deck + 0.9f, k1));
        foreach (float z in new[] { k0, k1 })
        {
            KitParts.Post(r, Worn, new Vector3(xc - 1f, deck, z), 2.4f, 0.08f);
            KitParts.Post(r, Worn, new Vector3(xc + 1f, deck, z), 2.4f, 0.08f);
        }
        r.Begin(KitPart.Panel, Canvas);
        r.Add(SolidShape.Box, Canvas, new Vector3(xc, deck + 2.45f, (k0 + k1) * 0.5f), new Vector3(2.4f, 0.03f, k1 - k0 + 0.6f), Quaternion.Euler(6f, 0f, 0f));
        float r0 = k1 + 1f, r1 = zs + h.length - 2.6f, reach = Mathf.Min(2.8f, xc - 0.1f);
        foreach (float s in new[] { -1f, 1f })
            KitParts.Screen(r, Worn, Cloth, new Vector3(xc + s * 1.05f - 0.05f, deck + 0.8f, r0), false, r1 - r0, 1.3f, 5, 2, 0.1f);
        for (float z = r0 + 0.5f; z < r1; z += 1.6f)
        {
            KitParts.Beam(r, Worn, new Vector3(xc - reach, deck + 2.1f, z), new Vector3(xc + reach, deck + 2.1f, z), 0.07f);
            r.Begin(KitPart.Panel, Fresh);
            foreach (float s in new[] { -1f, 1f })
                for (int k = 0; k < 2; k++)
                    r.Add(SolidShape.Dome, Fresh, new Vector3(xc + s * (reach - 0.25f - k * 0.45f), deck + 1.7f, z), new Vector3(0.18f, 0.55f, 0.08f), Quaternion.Euler(180f, 0f, 0f));
        }
        r.Place(KitBuildings.Furniture(Id, "water cask"), xc - 0.4f, r1 + 0.9f, 0f);
        ShopSign(r, xc, deck, zs + 0.9f, Fresh, SolidShape.Dome, new Vector3(0.2f, 0.55f, 0.1f), "a fish");
        float f0 = k1 + 0.2f, f1 = r1, fw = 2f * h.HalfWidth(2) - 0.3f;
        KitBuildings.Inner(r, Worn, null, xc - fw * 0.5f, on, fw, f1 - on, 0.1f, 0f);
        r.Place(KitBuildings.Furniture(Id, "thwart bench"), xc - 0.55f, (k0 + k1) * 0.5f, 270f);
        r.Place(KitBuildings.Furniture(Id, "lantern hook"), xc - 0.4f, f0 + 0.3f, 0f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length));
        r.Block(SolidShape.Box, Fresh, new Vector3(xc - reach, deck + 0.8f, r0), new Vector3(xc + reach, deck + 2.2f, r1));
    }

    static void TarBoiler(KitRecipe r)
    {
        var h = Longship;
        float xc = r.frontage * 0.5f, zs = 1f;
        float deck = Afloat(r, h, xc, zs, h.depth, 0f, 4);
        float fire = zs + 3.4f;
        KitBuildings.Slab(r, KitPart.Footing, Stone, new Vector3(xc - 0.8f, deck, fire - 0.8f), new Vector3(xc + 0.8f, deck + 0.6f, fire + 0.8f));
        KitParts.Tub(r, Tar, new Vector3(xc, deck + 0.6f, fire), 1.4f, 0.9f);
        KitParts.Post(r, Tar, new Vector3(xc, deck, fire + 1f), 4.2f, 0.32f);
        KitParts.Post(r, Worn, new Vector3(xc - 1.1f, deck, zs + 1.6f), 1.8f, 0.12f);
        KitParts.Beam(r, Fresh, new Vector3(xc - 1.2f, deck + 1.5f, zs + 1.2f), new Vector3(xc - 0.1f, deck + 2.1f, fire - 0.2f), 0.08f);
        KitParts.Beam(r, Rope, new Vector3(xc - 0.1f, deck + 2.1f, fire - 0.2f), new Vector3(xc - 0.1f, deck + 1.6f, fire - 0.2f), 0.02f);
        foreach (float s in new[] { -1f, 1f })
            foreach (float z in new[] { zs + 5.2f, zs + 6f })
                KitParts.Tub(r, Tar, new Vector3(xc + s * 0.5f, deck, z), 0.55f, 0.8f);
        float cx = xc + h.HalfWidth(4) + 0.45f;
        if (cx + 0.35f < r.frontage - 0.02f)
        {
            r.Begin(KitPart.Tub, Tar);
            for (int k = 0; k < 3; k++) r.Add(SolidShape.Round, k == 1 ? Worn : Tar, new Vector3(cx, 0.32f, zs + 1.2f + k * 1f), new Vector3(0.6f, 0.9f, 0.6f), Quaternion.Euler(90f, 0f, 0f));
            KitParts.Beam(r, Rope, new Vector3(cx, 0.62f, zs + 0.6f), new Vector3(cx, 0.62f, zs + 3.8f), 0.03f);
        }
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length * 0.5f));
        r.Block(SolidShape.Box, Stone, new Vector3(xc - 0.8f, deck, fire - 0.8f), new Vector3(xc + 0.8f, deck + 1.5f, fire + 0.8f));
        r.Block(SolidShape.Round, Tar, new Vector3(xc - 0.16f, deck, fire + 0.84f), new Vector3(xc + 0.16f, deck + 4.2f, fire + 1.16f));
    }

    static void Smokehouse(KitRecipe r)
    {
        var h = Longship;
        float xc = r.frontage * 0.5f, zs = 1f;
        float deck = Afloat(r, h, xc, zs, h.depth, 0f, 4);
        float tz = zs + 3.4f, tw = 2.4f, td = 2.6f, th = 4.6f;
        KitParts.Tower(r, Tar, Worn, new Vector3(xc, deck, tz), tw, td, th, TowerHead.Slats, 1.1f);
        KitBuildings.Slab(r, KitPart.Footing, Stone, new Vector3(xc - 0.5f, deck, tz - td * 0.5f - 0.5f), new Vector3(xc + 0.5f, deck + 0.4f, tz - td * 0.5f));
        r.Begin(KitPart.Beam, Worn);
        for (int k = 0; k < 6; k++)
            r.Add(SolidShape.Round, Worn, new Vector3(xc + 0.7f + (k % 3) * 0.12f, deck + 0.1f + (k / 3) * 0.18f, zs + 1.2f), new Vector3(0.16f, 1f, 0.16f), Quaternion.Euler(0f, 0f, 90f));
        KitParts.Screen(r, Worn, Fresh, new Vector3(xc - 0.9f, deck, zs + 5.6f), true, 1.8f, 1.5f, 4, 2, 0.1f);
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, 0f, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length * 0.5f));
        r.Block(SolidShape.Box, Tar, new Vector3(xc - tw * 0.5f, deck, tz - td * 0.5f), new Vector3(xc + tw * 0.5f, deck + th, tz + td * 0.5f));
    }

    static void NetLoft(KitRecipe r)
    {
        var c = MotorCanoe;
        float xc = r.frontage * 0.5f, zs = 1f, apart = Mathf.Min(1.6f, xc - c.HalfWidth(4) - 0.05f);
        foreach (float s in new[] { -1f, 1f }) Hull(r, c, xc + s * apart, zs, c.depth, false, 0f, -1, 0, 3, -1, false);
        r.waterline = c.depth * WaterShare;
        float raft = c.depth + 0.06f, street = r.waterline + StreetAbove, half = apart + c.HalfWidth(4);
        KitParts.Decking(r, Worn, new Vector3(xc - half, c.depth, zs + 0.3f), half * 2f, c.length - 0.6f, 0.06f, 0.35f, false);
        Landing(r, xc, 1.4f, street);
        Gangplank(r, xc, 0.9f, LandingDeep, zs + 0.3f, street, raft);
        r.floor = raft;
        r.Door(xc, 0.9f, 2f, zs + 0.5f, raft);
        float loft = raft + 2.3f, p0 = zs + 0.6f, p1 = zs + c.length - 0.9f, px = half - 0.2f;
        foreach (float s in new[] { -1f, 1f })
            foreach (float z in new[] { p0, p1 })
                KitParts.Post(r, Worn, new Vector3(xc + s * px, raft, z), 2.3f + 1.6f, 0.14f);
        KitParts.Decking(r, Worn, new Vector3(xc - px - 0.1f, loft, p0 - 0.1f), px * 2f + 0.2f, p1 - p0 + 0.2f, 0.06f, 0.35f, true);
        float eaves = loft + 1.6f;
        var l = Longship;
        float roofZ = Mathf.Min(zs, r.depth - l.length * 0.5f - 0.05f);
        Hull(r, l, xc, roofZ, l.depth, true, eaves, -1, 4, 3);
        foreach (float s in new[] { -1f, 1f })
            KitParts.Screen(r, null, Rope, new Vector3(xc + s * (px + 0.15f) - 0.05f, raft + 0.5f, p0 + 0.2f), false, p1 - p0 - 0.4f, loft - raft - 0.55f, 6, 3, 0.06f);
        r.floor = 0f;
        r.Block(SolidShape.Box, Worn, new Vector3(xc - half, 0f, zs), new Vector3(xc + half, loft, zs + c.length));
        r.Block(SolidShape.Prism, Tar, new Vector3(xc - l.HalfWidth(4), eaves, roofZ), new Vector3(xc + l.HalfWidth(4), eaves + l.depth, roofZ + l.length * 0.5f));
    }

    static void FishLanding(KitRecipe r)
    {
        var c = MotorCanoe;
        float w = r.frontage, stage = 0.5f, s1 = Mathf.Min(4.6f, r.depth * 0.38f);
        KitParts.Decking(r, Worn, new Vector3(0.2f, stage - 0.06f, 0.05f), w - 0.4f, s1 - 0.05f, 0.06f, 0.35f, false);
        foreach (float x in new[] { 0.35f, w - 0.35f })
            foreach (float z in new[] { 0.3f, s1 - 0.3f })
                KitParts.Post(r, Tar, new Vector3(x, 0f, z), stage + 0.4f, 0.2f);
        r.floor = stage;
        r.Door(w * 0.5f, 1.2f, 2f, 0.3f, stage);
        float ramp = 2.6f, slope = Mathf.Atan2(stage, ramp) * Mathf.Rad2Deg;
        r.Begin(KitPart.Decking, Worn);
        for (float x = 0.6f; x < w - 0.6f; x += 0.45f)
            r.Add(SolidShape.Box, Worn, new Vector3(x + 0.2f, stage * 0.5f, s1 + ramp * 0.5f), new Vector3(0.4f, 0.06f, Mathf.Sqrt(ramp * ramp + stage * stage)), Quaternion.Euler(slope, 0f, 0f));
        float cz = Mathf.Min(s1 + ramp + 0.2f, r.depth - c.length - 0.05f);
        foreach (float s in new[] { 0.28f, 0.72f })
            Hull(r, c, w * s, cz, c.depth, false, 0f, -1, 0, 3);
        r.waterline = -1f;
        KitBuildings.Slab(r, KitPart.Plank, Worn, new Vector3(0.6f, stage + 0.8f, 1.6f), new Vector3(2.4f, stage + 0.88f, 2.4f));
        foreach (float x in new[] { 0.7f, 2.3f })
            foreach (float z in new[] { 1.7f, 2.3f })
                KitParts.Post(r, Worn, new Vector3(x, stage, z), 0.8f, 0.08f);
        for (int k = 0; k < 3; k++) KitParts.Tub(r, Cloth, new Vector3(w - 0.8f - k * 0.6f, stage, 1.4f), 0.5f, 0.45f);
        r.Place(KitBuildings.Furniture(Id, "net rack"), w * 0.5f + 0.6f, s1 - 0.45f, 180f);
        r.floor = 0f;
        r.Block(SolidShape.Box, Worn, new Vector3(0.2f, 0f, 0.05f), new Vector3(w - 0.2f, stage + 1.6f, s1));
        r.Block(SolidShape.Box, Tar, new Vector3(w * 0.28f - c.HalfWidth(4), 0f, cz), new Vector3(w * 0.72f + c.HalfWidth(4), c.depth + 0.5f, cz + c.length));
    }

    static void DrownedBell(KitRecipe r)
    {
        float w = r.frontage, d = r.depth, xc = w * 0.5f, gz = 0.5f, gate = 3.4f;
        foreach (float s in new[] { -1f, 1f })
        {
            KitParts.Post(r, Tar, new Vector3(xc + s * 1.3f, 0f, gz), gate + 0.2f, 0.36f);
            KitParts.Lashing(r, new Vector3(xc + s * 1.3f, gate, gz), 0.36f);
        }
        KitParts.Beam(r, Worn, new Vector3(xc - 1.7f, gate, gz), new Vector3(xc + 1.7f, gate, gz), 0.2f);
        KitParts.Beam(r, Rope, new Vector3(xc, gate, gz), new Vector3(xc, gate - 0.35f, gz), 0.03f);
        r.Begin(KitPart.Tub, Stone);
        r.Add(SolidShape.Dome, Stone, new Vector3(xc, gate - 0.7f, gz), new Vector3(0.7f, 0.7f, 0.7f), Quaternion.identity);
        r.Add(SolidShape.Round, Stone, new Vector3(xc, gate - 1.05f, gz), new Vector3(0.8f, 0.08f, 0.8f), Quaternion.identity);
        r.Add(SolidShape.Round, Rope, new Vector3(xc, gate - 1.25f, gz), new Vector3(0.1f, 0.3f, 0.1f), Quaternion.identity);
        r.Door(xc, 1.4f, gate - 1.4f, 0.3f, 0f);
        float ring = Mathf.Min(w, d) * 0.36f, cz = d * 0.6f, walk = 0.25f;
        KitParts.Decking(r, Worn, new Vector3(xc - 0.6f, walk - 0.06f, gz + 0.4f), 1.2f, cz - ring - gz - 0.2f, 0.06f, 0.35f, true);
        KitBuildings.Slab(r, KitPart.Plank, Fresh, new Vector3(xc - 1.2f, walk - 0.06f, cz - ring - 0.1f), new Vector3(xc + 1.2f, walk, cz - ring + 0.7f));
        const int piles = 7;
        var last = Vector3.zero;
        for (int k = 0; k <= piles; k++)
        {
            float a = Mathf.PI * 2f * (k + 0.5f) / piles - Mathf.PI * 0.5f;
            var p = new Vector3(xc + Mathf.Cos(a) * ring, 0f, cz + Mathf.Sin(a) * ring);
            if (k < piles) KitParts.Post(r, Tar, p, 2.2f, 0.3f);
            if (k > 0) KitParts.Beam(r, Rope, last + Vector3.up * 1.9f, p + Vector3.up * 1.9f, 0.05f);
            last = p;
        }
        var l = Longship;
        float bz = cz - l.length * 0.375f * 0.5f;
        Hull(r, l, xc, bz, 0.45f, false, 0f, -1, 5, 2, -1, false);
        KitParts.Beam(r, Worn, new Vector3(xc, 0.45f, bz + 1.4f), new Vector3(xc + 0.8f, 2.9f, bz + 2.4f), 0.2f);
        r.waterline = -1f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - 1.7f, 0f, gz - 0.2f), new Vector3(xc + 1.7f, gate + 0.2f, gz + 0.2f));
        r.Block(SolidShape.Round, Tar, new Vector3(xc - ring, 0f, cz - ring), new Vector3(xc + ring, 2.2f, cz + ring));
    }

    static void FishMarket(KitRecipe r)
    {
        var h = Longship;
        float xc = r.frontage * 0.5f, zs = SternAt, apart = Mathf.Min(2.4f, xc - h.HalfWidth(4) - 0.1f);
        float deck = 0f;
        foreach (float s in new[] { -1f, 1f }) deck = Hull(r, h, xc + s * apart, zs, h.depth, false, 0f, -1, 0, 4, -1, false);
        r.waterline = h.depth * WaterShare;
        float street = r.waterline + StreetAbove, half = apart + 0.6f, st0 = zs + 0.4f, st1 = zs + h.length - 1.6f;
        KitParts.Decking(r, Worn, new Vector3(xc - half, deck, st0), half * 2f, st1 - st0, 0.08f, 0.4f, false);
        Landing(r, xc, 1.4f, street);
        Gangplank(r, xc, 1.2f, LandingDeep, st0, street, deck + 0.08f);
        r.floor = deck + 0.08f;
        r.Door(xc, 1.2f, 2.2f, st0 + 0.1f, r.floor);
        float a0 = st0 + 1.4f, a1 = st1 - 0.3f;
        foreach (float s in new[] { -1f, 1f })
        {
            foreach (float z in new[] { a0, (a0 + a1) * 0.5f, a1 })
                KitParts.Post(r, Worn, new Vector3(xc + s * (half - 0.1f), r.floor, z), 2.8f, 0.12f);
            r.Begin(KitPart.Panel, Canvas);
            r.Add(SolidShape.Box, Canvas, new Vector3(xc + s * (half - 0.9f), r.floor + 2.7f, (a0 + a1) * 0.5f), new Vector3(1.9f, 0.03f, a1 - a0 + 0.4f), Quaternion.Euler(0f, 0f, s * 10f));
        }
        KitBuildings.Inner(r, Worn, null, xc - half, st0, half * 2f, st1 - st0, 0.1f, 0f);
        var stall = KitBuildings.Furniture(Id, "hatch stall");
        for (float z = a0 + 0.6f; z < a1 - 0.8f; z += 2.6f)
        {
            r.Place(stall, xc - half + 0.75f, z, 90f);
            r.Place(stall, xc + half - 0.75f, z, 270f);
        }
        r.Place(KitBuildings.Furniture(Id, "net rack"), xc, st1 - 0.45f, 180f);
        r.Inside = false;
        r.floor = 0f;
        r.Block(SolidShape.Box, Tar, new Vector3(xc - apart - h.HalfWidth(4), 0f, zs), new Vector3(xc + apart + h.HalfWidth(4), deck, zs + h.length));
        r.Block(SolidShape.Box, Canvas, new Vector3(xc - half, deck, a0), new Vector3(xc + half, deck + 2.9f, a1));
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

    static void WorkshopHull(KitRecipe r)
    {
        var h = Longship;
        var v = r.variant;
        float xc = r.frontage * 0.5f, zs = SternAt, lift = 0.6f;
        float deck = Afloat(r, h, xc, zs, h.depth, lift);
        r.floor = 0f;
        KitParts.Post(r, Tar, new Vector3(xc, 0f, zs + 3f), lift, 0.3f);
        KitParts.Post(r, Tar, new Vector3(xc, 0f, zs + h.length - 3f), lift, 0.3f);
        float half = h.HalfWidth(2) - 0.3f, a0 = zs + h.length * 0.3f, a1 = zs + h.length * (v.extra == 1 ? 0.75f : 0.68f), high = v.tall == 1 ? 2.6f : 2.3f;
        foreach (float s in new[] { -1f, 1f })
            foreach (float z in new[] { a0, (a0 + a1) * 0.5f, a1 })
                KitParts.Post(r, Worn, new Vector3(xc + s * half, deck, z), high, 0.12f);
        r.Begin(KitPart.Panel, Canvas);
        r.Add(SolidShape.Prism, Canvas, new Vector3(xc, deck + high + 0.35f, (a0 + a1) * 0.5f), new Vector3(half * 2f + 0.4f, 0.7f, a1 - a0 + 0.4f), Quaternion.identity);
        KitParts.Plank(r, Worn, new Vector3(xc + half - 0.7f, deck + 0.8f, a0 + 0.4f), new Vector3(xc + half - 0.1f, deck + 0.88f, a1 - 0.4f));
        for (int i = 0; i < 3; i++)
        {
            float y = deck + 0.3f + i * 0.25f;
            KitParts.Beam(r, Fresh, new Vector3(xc - half + 0.4f, y, a0 + 0.5f), new Vector3(xc - half + 0.4f, y, a1 - 0.5f), 0.2f, false);
        }
        KitParts.Post(r, Stone, new Vector3(xc, deck, a1 + 1.4f), 0.4f, 1f);
        KitParts.Tub(r, Tar, new Vector3(xc, deck + 0.4f, a1 + 1.4f), 0.7f, 0.6f);
        KitParts.Lashing(r, new Vector3(xc - h.HalfWidth(1), deck - 0.3f, zs + 1f), 0.2f);
        float bow = zs + h.length - 2.5f, legs = 6.5f;
        var head = new Vector3(xc, deck + legs, bow + 1.2f);
        foreach (float s in new[] { -1f, 1f }) KitParts.Beam(r, Fresh, new Vector3(xc + s * (h.HalfWidth(KitHullLines.Stations - 2) - 0.2f), deck, bow), head, 0.18f);
        KitParts.Beam(r, Rope, head, head - new Vector3(0f, legs - 1.2f, 0f), 0.03f);
        r.Block(SolidShape.Box, Tar, new Vector3(xc - h.beam * 0.5f, lift, zs), new Vector3(xc + h.beam * 0.5f, deck, zs + h.length));
        r.Block(SolidShape.Prism, Canvas, new Vector3(xc - half, deck + high, a0), new Vector3(xc + half, deck + high + 0.7f, a1));
    }
}
