using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The chalk city's harbour quarter laid fresh on its own ground (docs/design/studies/city-from-ground/quarters/chalk/plan.md): the quay in the dredged harbour; the shipyard in its cut of white rock beside it, her slip climbing from the water; Fleece Street up the dry valley to the wool market with the Bourne running down it in a stone channel; the Climb on round its bend to the hall yard and the great wool hall on the brow; Thread Lane, the narrowest, between Fleece Street and the shipwrights' Rows; Cloth Street round the green on the west; the Cut Stair up the rock to the harbour watch; the bank and its white ditch round the land side with its gates; the Horse Path up to the white horse. Every choice is written here or a fixed hash of the place, never a seed. One plan, five keys more for the ship's five states on the slip.
public static class ChalkQuarter
{
    public const string Key = "chalk-quarter", BareKey = "chalk-downs";
    public const string Quay = "the Quay", Fleece = "Fleece Street", Climb = "the Climb", Cloth = "Cloth Street", Thread = "Thread Lane", Rows = "Adze Row", YardLane = "Yard Lane", Fishers = "Fishers' Steps", GreenLane = "Green Lane", CutStair = "the Cut Stair", Brow = "Brow Path", Watch = "Watch Path", MillPath = "Mill Path", ChipSteps = "Chip Steps", GreenGap = "Green Gap", GateLane = "Gate Lane", HorsePath = "the Horse Path";
    public const string Harbour = "Harbour Square", MarketHill = "the Wool Market", HallYard = "Hall Yard", ClothGreen = "Cloth Green", RowsGreen = "Chip Green", DownGate = "Down Gate", MillGate = "Mill Gate";
    public const string TheHall = "the wool hall", TheLoft = "the mould loft", TheTar = "the tar house", TheSmithy = "the yard smithy", TheLooms = "the loom house", TheDyes = "the dye house", TheStore = "the long store", TheInn = "the Fleece and Anchor", TheMill = "the windmill", TheWatch = "the harbour watch";
    public const int States = 5, Standing = 2;

    public static string KeyOf(int state) => state == Standing ? Key : $"{Key}-{state}";

    static readonly Lazy<ChalkQuarterPlan> plan = new(Make);

    public static ChalkQuarterPlan Plan => plan.Value;

    static MadePlace Built(int state) => new(KeyOf(state), () => Settlement(state), () => Drawn(state), Kit)
    {
        people = () => Plan.People, folk = hour => ChalkQuarterFolk.At(hour, state), ways = Walked, ship = ChalkShip.Stands(state), dress = PersonDress.Tunic, groundFine = 190f, sheer = true,
    };

    static IEnumerable<(string, Vector2[], float)> Walked() => Plan.ways.Select(w => (w.name, w.line, w.half)).Concat(Plan.squares.Concat(Plan.greens).Select(q => (q.name, new[] { q.at - new Vector2(0f, q.reach.y - 1f), q.at + new Vector2(0f, q.reach.y - 1f) }, q.reach.x)));

    static readonly PlaceKit Kit = new(ChalkQuarterKit.Kinds, ChalkQuarterKit.Make, ChalkQuarterKit.Said, ChalkQuarterKit.Features);

    public static readonly MadePlace[] Places = { Built(Standing), Built(1), Built(3), Built(4), Built(5) };

    static ChalkQuarterPlan Make()
    {
        var p = new ChalkQuarterPlan();
        void Way(string name, ChalkRank rank, float half, params (float, float, float)[] points) => p.ways.Add(new ChalkWay(name, rank, half, points));
        Way(Quay, ChalkRank.Quay, 4.6f, (269f, 218.6f, 1.7f), (290f, 218.6f, 1.7f), (315f, 218.6f, 1.7f), (333.5f, 218.8f, 1.7f));
        Way(Fleece, ChalkRank.Main, 3.7f, (298f, 226f, 1.8f), (297.4f, 238f, 2.7f), (291f, 251f, 4.2f), (283f, 265f, 5.9f), (280f, 279f, 7.4f), (282.5f, 298f, 9.1f));
        Way(Climb, ChalkRank.Main, 3.2f, (296f, 322f, 10.3f), (306f, 335f, 12f), (311f, 350f, 13.9f), (306.5f, 365f, 15.8f), (303f, 380f, 17.7f), (310f, 395f, 19.8f), (324f, 407f, 22f), (341f, 418f, 24f));
        Way(Cloth, ChalkRank.Street, 2.5f, (270f, 311f, 9.7f), (254f, 312f, 11.2f), (238f, 319f, 13f), (227f, 332f, 14.8f), (221f, 350f, 16.6f), (226f, 367f, 18.1f), (240f, 380f, 19f), (260f, 386f, 19.2f), (282f, 384f, 18.6f), (302f, 380.5f, 17.7f));
        Way(GreenLane, ChalkRank.Lane, 1.25f, (275f, 323f, 10.3f), (268f, 333f, 12f), (264f, 345f, 14f), (264f, 358f, 15.7f), (262f, 372f, 17.6f), (260f, 385f, 19.2f));
        Way(Fishers, ChalkRank.Lane, 1.4f, (271f, 219f, 1.7f), (263f, 228f, 2.6f), (257f, 241f, 4.6f), (254.5f, 257f, 7f), (257f, 273f, 9f), (263f, 288f, 9.6f), (273.5f, 301.5f, 9.6f));
        Way(Thread, ChalkRank.Lane, 0.95f, (282f, 268.6f, 6.3f), (291f, 270.6f, 6.4f), (303f, 269f, 6.3f), (315f, 271f, 6.3f), (327f, 270f, 6.3f), (337f, 272f, 6.2f));
        Way(YardLane, ChalkRank.Street, 2.4f, (332f, 219.5f, 1.7f), (336f, 230f, 2.1f), (341f, 244f, 2.9f), (352f, 256.5f, 4.1f), (367f, 262.5f, 5.4f), (383f, 260f, 6.3f), (393f, 252f, 6.7f));
        Way(Rows, ChalkRank.Lane, 1.6f, (342f, 246f, 3f), (340.5f, 258f, 4.6f), (337.5f, 271f, 6.2f), (331f, 285f, 7.9f), (320f, 298f, 9.2f), (305f, 309f, 9.8f));
        Way(CutStair, ChalkRank.Stair, 1.1f, (391f, 252f, 6.7f), (400f, 259f, 7.4f), (410f, 268f, 11.6f), (417f, 279f, 16f), (420f, 290f, 18.9f));
        Way(Brow, ChalkRank.Path, 1.1f, (420f, 290f, 18.9f), (416f, 312f, 20f), (406f, 340f, 21.6f), (392f, 368f, 22.8f), (374f, 392f, 23.6f), (354.5f, 415f, 24.1f));
        Way(Watch, ChalkRank.Path, 1.1f, (420f, 290f, 18.9f), (428f, 264f, 18.8f), (431f, 234f, 18.2f), (436f, 206f, 17f), (438f, 184f, 15.8f));
        Way(ChipSteps, ChalkRank.Stair, 1f, (366f, 263.5f, 5.4f), (367.4f, 269.5f, 6.9f), (361.5f, 275.5f, 8.1f));
        Way(GreenGap, ChalkRank.Lane, 1f, (264f, 351f, 14.8f), (259.5f, 350.4f, 15.2f), (255f, 350f, 15.3f));
        Way(MillPath, ChalkRank.Path, 1f, (406f, 340f, 21.6f), (424f, 350f, 22.3f), (444f, 356f, 22.6f), (462f, 358f, 22.8f), (478f, 360f, 23f));
        Way(GateLane, ChalkRank.Street, 1.9f, (346f, 434f, 24.2f), (341f, 449f, 25f), (338f, 463f, 25.8f), (333f, 475f, 26.6f));
        var climb = new[] { new Vector2(333f, 475f), new Vector2(336.5f, 481f), new Vector2(344f, 492f), new Vector2(350f, 504f), new Vector2(356f, 516f), new Vector2(361f, 531f), new Vector2(364.5f, 540.5f), new Vector2(360f, 545f), new Vector2(348f, 541f), new Vector2(339f, 538f), new Vector2(330f, 535f), new Vector2(320f, 532.5f), new Vector2(310f, 533f), new Vector2(303f, 535f) };
        Way(HorsePath, ChalkRank.Path, 0.9f, climb.Select((c, i) => (c.x, c.y, Mathf.Min(ChalkQuarterGround.Bare(c.x, c.y), 26.6f + 0.42f * Mathf.Max(0f, Enumerable.Range(0, i).Sum(k => Vector2.Distance(climb[k], climb[k + 1])) - 6f)))).ToArray());

        p.squares.Add(new ChalkSquare(Harbour, new Vector2(299f, 226.5f), new Vector2(9.5f, 7f), 1.8f, new Vector2(0f, 0.012f)));
        p.squares.Add(new ChalkSquare(MarketHill, new Vector2(286.5f, 310.5f), new Vector2(16.5f, 13.4f), 9.75f, new Vector2(0.004f, 0.045f)));
        p.squares.Add(new ChalkSquare(HallYard, new Vector2(350f, 425f), new Vector2(12.5f, 12f), 24.2f, new Vector2(0.01f, 0f)));
        p.greens.Add(new ChalkSquare(ClothGreen, new Vector2(247f, 347f), new Vector2(12.5f, 15f), 15.4f, new Vector2(-0.03f, 0.06f)));
        p.greens.Add(new ChalkSquare(RowsGreen, new Vector2(361f, 281f), new Vector2(12f, 8f), 8.6f, new Vector2(0.03f, 0.09f)));

        void At(string kit, string use, string name, string way, Vector2 front, Vector2 faces, float level, float wide, float deep, float eaves, float rise, string wall, Standing standing, int people, bool sideOn, bool mirrored)
        {
            faces = faces.normalized;
            var at = front - faces * (deep * 0.5f);
            int seed = 5003 + Mathf.RoundToInt(at.x * 11f) * 37 + Mathf.RoundToInt(at.y * 5f);
            var household = new SettlementHousehold(use, name, people > 0, use is "fisher" or "net maker" ? CottageTrade.Fisher : use == "shepherd" ? CottageTrade.Farmer : CottageTrade.Woodman, standing, people);
            p.buildings.Add(new ChalkQuarterPlan.House(new SettlementBuilding(at, faces, wide, deep, level + ChalkQuarterPlan.FloorOver, eaves, rise, wall, ChalkParts.Straw, false, true, seed, household, VillageWalling.Limewash, kit, mirrored, sideOn), way, people));
        }
        void On(string way, float s, int side, string kit, string use, string name, float wide, float deep, float eaves, float rise, string wall, Standing standing, int people, bool sideOn = false, bool mirrored = false, float back = 0.22f)
        {
            var w = p.Way(way);
            var (at, along, level) = w.At(s);
            var n = new Vector2(-along.y, along.x) * side;
            At(kit, use, name, way, at + n * (w.half + back), -n, level, wide, deep, eaves, rise, wall, standing, people, sideOn, mirrored);
        }
        const string House = ChalkQuarterKit.House, Cottage = ChalkQuarterKit.Cottage, Store = ChalkQuarterKit.Store, Works = ChalkQuarterKit.Works, Loft = ChalkQuarterKit.Loft;
        const Standing High = global::Standing.High, Mid = global::Standing.Middle, Low = global::Standing.Low;
        const string Chequer = "chequer", Flint = "flint", Bands = "bands", Limed = "limed", Diaper = "diaper";
        void Facing(string square, float degrees, string kit, string use, string name, float wide, float deep, float eaves, float rise, string wall, Standing standing, int people, bool sideOn = false, bool mirrored = false, float past = 0.4f, float turn = 0f)
        {
            var s = p.Square(square);
            var front = s.Edge(degrees, past);
            float a = (degrees + turn) * Mathf.Deg2Rad;
            At(kit, use, name, square, front, new Vector2(-Mathf.Sin(a), -Mathf.Cos(a)), s.Level(front), wide, deep, eaves, rise, wall, standing, people, sideOn, mirrored);
        }

        On(Quay, 13.4f, 1, House, "inn", TheInn, 12.8f, 9.6f, 5.3f, 6.4f, Chequer, High, 5, true);
        On(Quay, 3.9f, 1, Cottage, "fisher", "the fishwife's", 5.4f, 5.6f, 2.5f, 4f, Limed, Mid, 3, true);
        On(Quay, 44.6f, 1, House, "chandler", "the chandler's", 7f, 11f, 7.6f, 5.8f, Flint, Mid, 4);
        On(Quay, 55f, 1, Store, "store", TheStore, 11f, 17f, 6.2f, 7f, "boards", High, 0);

        On(Fleece, 17.5f, 1, House, "cider maker", "the cider house", 8.6f, 8.2f, 4.9f, 5.6f, Bands, Mid, 4, true);
        On(Fleece, 26.6f, 1, House, "cooper", "the cooper's", 6.8f, 10.4f, 5.2f, 5.6f, Flint, Mid, 5, false, true);
        On(Fleece, 35.2f, 1, House, "candle maker", "the candle maker's", 6.4f, 9.6f, 7.5f, 5.3f, Chequer, Mid, 3);
        On(Fleece, 53f, 1, House, "tailor", "the tailor's", 7f, 10f, 5.2f, 5.7f, Limed, Mid, 4, false, true);
        On(Fleece, 21.5f, -1, House, "baker", "the baker's", 7.6f, 10.8f, 5.2f, 6f, Diaper, Mid, 5);
        On(Fleece, 30.6f, -1, House, "glover", "the glover's", 6.6f, 11f, 7.5f, 5.4f, Bands, Mid, 4);
        On(Fleece, 53.4f, -1, House, "carter", "the carter's", 7.2f, 9.6f, 5f, 5.8f, Flint, Mid, 6, false, true);

        Facing(MarketHill, 1f, Works, "loom house", TheLooms, 14f, 9.4f, 5.6f, 6.2f, Limed, High, 0, true);
        Facing(MarketHill, 66f, House, "smith", "the smith's", 7.6f, 9.4f, 5f, 5.8f, Flint, Mid, 5);
        Facing(MarketHill, 143f, House, "cheesemonger", "the cheesemonger's", 7.2f, 9.4f, 5.2f, 5.8f, Chequer, Mid, 4, false, true);
        On(Fleece, 62.6f, 1, House, "wool grader", "the wool grader's", 6.4f, 9.4f, 7.5f, 5.6f, Diaper, High, 4);
        Facing(MarketHill, 290f, House, "herb woman", "the herb woman's", 6f, 8.6f, 5f, 5.2f, Limed, Mid, 2, false, true, 0.9f);

        On(Climb, 16.2f, -1, House, "shipmaster", "the shipmaster's", 7.2f, 10.6f, 7.7f, 6f, Chequer, High, 4);
        On(Climb, 25.4f, -1, House, "wool merchant", "the wool merchant's", 8.4f, 11.6f, 7.9f, 6.8f, Diaper, High, 6);
        On(Climb, 36.4f, -1, House, "master framer", "the master framer's", 7f, 11f, 7.6f, 5.8f, Bands, High, 5, false, true);
        On(Climb, 38.6f, 1, House, "bell keeper", "the bell keeper's", 6.4f, 9f, 5.2f, 5.4f, Limed, Mid, 2);
        On(Climb, 48f, 1, House, "map maker", "the map maker's", 6.2f, 9.4f, 7.6f, 5.4f, Flint, High, 1, false, true);
        On(Climb, 75f, 1, House, "old captain", "the old captain's", 7.4f, 9.4f, 5.2f, 6f, Chequer, High, 2);
        On(Climb, 67.5f, -1, House, "cloth merchant", "the cloth merchant's", 7.8f, 11.4f, 7.8f, 6.4f, Flint, High, 5, false, false, 0.5f);

        On(Cloth, 12f, 1, Cottage, "spinner", "the spinner sisters'", 7f, 5.8f, 2.6f, 4.2f, Limed, Mid, 3, true);
        On(Cloth, 30f, 1, House, "weaver", "the weaver's", 6.8f, 9.4f, 5.2f, 5.6f, Bands, Mid, 6);
        On(Cloth, 56f, 1, Cottage, "shearer", "the shearer's", 7.4f, 6f, 2.6f, 4.3f, Flint, Mid, 5, true, true);
        On(Cloth, 75f, 1, Cottage, "shepherd", "the shepherd's", 6.8f, 5.8f, 2.5f, 4.2f, Limed, Mid, 5, true);
        On(Cloth, 100f, 1, House, "midwife", "the midwife's", 6.6f, 9f, 5f, 5.4f, Chequer, Mid, 3, false, true);
        On(Cloth, 121f, 1, Cottage, "horse scourer", "the horse-scourer's", 7f, 5.8f, 2.6f, 4.2f, Bands, Mid, 4, true);

        On(Fishers, 17f, 1, Cottage, "fisher", "the ferryman's", 6.6f, 5.6f, 2.45f, 4f, Limed, Mid, 4, true);
        On(Fishers, 28f, 1, Cottage, "net maker", "the net maker's", 7.2f, 5.8f, 2.5f, 4.2f, Flint, Mid, 4, true, true);
        On(Fishers, 41f, 1, Cottage, "fisher", "the crabber's", 6.4f, 5.6f, 2.45f, 4f, Limed, Low, 5, true);
        On(Fishers, 62f, 1, Cottage, "lamp lighter", "the lamp lighter's", 6f, 5.6f, 2.5f, 4.1f, Bands, Mid, 2, true, true);

        On(Rows, 12f, 1, Cottage, "sawyer", "the sawyer's", 7f, 5.6f, 2.45f, 4.1f, Limed, Low, 6, true);
        On(Rows, 35.5f, 1, Cottage, "apprentices", "the apprentices'", 7.6f, 6f, 2.6f, 4.3f, Flint, Low, 5, true, true);
        On(Rows, 33.6f, -1, Cottage, "caulker", "the caulker's", 6.6f, 5.6f, 2.45f, 4f, Limed, Low, 5, true);
        On(Rows, 47f, -1, Works, "dye house", TheDyes, 11.6f, 8.6f, 4.8f, 5.6f, Bands, Mid, 0, true, true);
        On(YardLane, 43f, 1, Cottage, "steam box man", "the steam-box man's", 6.8f, 5.6f, 2.45f, 4.1f, Flint, Low, 4, true);
        On(YardLane, 52.4f, 1, Cottage, "trenail maker", "the trenail maker's", 6.6f, 5.6f, 2.5f, 4.1f, Limed, Low, 4, true, true);
        On(Thread, 21f, 1, Cottage, "thread seller", "the thread seller's", 5.6f, 5.2f, 2.5f, 3.9f, Bands, Mid, 2, true, false, 0.4f);
        On(Thread, 28f, -1, Cottage, "rope walker", "the rope walker's", 6.4f, 5.4f, 2.45f, 4f, Limed, Low, 4, true, true, 0.12f);

        Vector2 left = ChalkQuarterGround.SlipLeft, up = ChalkQuarterGround.SlipUp;
        void InYard(string kit, string use, string name, float u, float v, Vector2 faces, float wide, float deep, float eaves, float rise, string wall, bool sideOn)
        {
            var front = ChalkQuarterGround.OnSlip(u, v);
            At(kit, use, name, YardLane, front, faces, ChalkQuarterGround.SlipLevel(u) + 0.1f, wide, deep, eaves, rise, wall, Low, 0, sideOn, false);
        }
        InYard(Loft, "mould loft", TheLoft, 44.5f, 17f, -left, 22f, 12f, 5f, 8.2f, "boards", true);
        InYard(ChalkQuarterKit.Shed, "tar house", TheTar, 9.5f, 14.4f, -left, 7.4f, 6.4f, 3f, 4.4f, Flint, true);
        InYard(ChalkQuarterKit.Shed, "yard smithy", TheSmithy, 22f, 21f, -left, 8.6f, 7f, 3.1f, 4.8f, Flint, true);

        var hall = p.Square(HallYard);
        At(ChalkQuarterKit.Hall, "wool hall", TheHall, HallYard, new Vector2(364f, 431f), new Vector2(-0.985f, -0.17f), 24.4f, 21f, 54f, 9.6f, 17.5f, Diaper, High, 0, false, false);
        At(ChalkQuarterKit.Mill, "windmill", TheMill, MillPath, new Vector2(446f, 359.2f), new Vector2(0.1f, -1f), 22.9f, 9f, 9f, 9f, 3f, "boards", Mid, 0, false, false);
        At(ChalkQuarterKit.Tower, "watch", TheWatch, Watch, new Vector2(438f, 182.4f), new Vector2(0f, 1f), 15.8f, 6.6f, 6.6f, 10.5f, 4f, Bands, Mid, 0, false, false);

        p.bank = SettlementSums.Curve(new Vector2[]
        {
            new(462f, 160f), new(466f, 200f), new(470f, 250f), new(472f, 300f), new(470f, 360f), new(462f, 412f), new(446f, 454f), new(410f, 480f), new(368f, 486f), new(334f, 474f), new(296f, 446f), new(258f, 420f), new(224f, 402f), new(200f, 376f), new(192f, 336f), new(196f, 290f), new(200f, 240f), new(200f, 200f), new(198f, 172f),
        }, 6);
        p.towers.AddRange(new[] { p.bank[0], p.bank[^1], new Vector2(471f, 296f), new Vector2(436f, 463f), new Vector2(206f, 384f), new Vector2(200f, 262f) });
        return p;
    }

    public static SettlementPlan Settlement(int state = Standing)
    {
        var p = Plan;
        var v = new SettlementPlan(KeyOf(state));
        foreach (var b in p.buildings) v.buildings.Add(b.building);
        foreach (var w in p.ways) v.ways.Add((w.line, w.half));
        v.pieces.AddRange(ChalkQuarterWorks.Of(p, ChalkGround.Height, state));
        return v;
    }

    static readonly ChalkQuarterGround ChalkGround = new(Key, () => Plan);

    public static float HeightAt(float x, float z) => ChalkGround.Height(x, z);

    public static WorkedGround Drawn(int state = Standing)
    {
        SettlementPlan drawn = null;
        return new WorkedGround(KeyOf(state), ChalkGround, _ => Array.Empty<EarthPad>(), null, (_, h) => QuarterPieces.Village(drawn ??= TestGroundVillages.Plan(KeyOf(state)), h, KeyOf(state)));
    }

    public static List<string> Clashes(ChalkQuarterPlan plan)
    {
        var found = new List<string>();
        for (int i = 0; i < plan.buildings.Count; i++)
        {
            var b = plan.buildings[i].building;
            Vector2 a = b.Across * (b.wide * 0.5f), f = b.front * (b.deep * 0.5f);
            for (int j = i + 1; j < plan.buildings.Count; j++)
            {
                float into = 0f;
                for (float u = -1f; u <= 1.001f; u += 0.1f)
                    for (float t = -1f; t <= 1.001f; t += 0.1f) into = Mathf.Max(into, 0.35f - ChalkQuarterPlan.Outside(plan.buildings[j].building, b.at + a * u + f * t));
                if (into > 0f) found.Add($"{b.household.name} and {plan.buildings[j].building.household.name}, {into:0.0} m");
            }
            foreach (var w in plan.ways)
            {
                float into = 0f;
                for (float u = -1f; u <= 1.001f; u += 0.05f)
                    for (float t = -1f; t <= 1.001f; t += 0.05f) into = Mathf.Max(into, w.half - w.Nearest(b.at + a * u + f * t, out _));
                if (into > 0.12f) found.Add($"{b.household.name} stands {into:0.00} m into {w.name}");
            }
            foreach (var s in plan.squares.Concat(plan.greens))
            {
                float into = 0f;
                for (float u = -1f; u <= 1.001f; u += 0.1f)
                    for (float t = -1f; t <= 1.001f; t += 0.1f) into = Mathf.Max(into, -s.Off(b.at + a * u + f * t));
                if (into > 0.3f) found.Add($"{b.household.name} stands {into:0.00} m into {s.name}");
            }
        }
        return found;
    }
}
