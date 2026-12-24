// A great city's plan rules, the plan's own data by its shape (C104; the study docs/design/studies/city-kind/, round 3): for each CityLayout, its streets' half widths by rank (8, 6 and 3 m for every shape, C94), its places (a well made a shrine, a yard inside each gate, a fire by the inn's door), its wall (a WallStyle, or none), the terrace it cuts its ground in, the roles it lays from its city's kit, and (C112, chalk's) its lanes' half width, the squares it opens where squareArms or more arms of streets of squareRank or above meet (squareArm metres of radius an arm, CitySquares), and the floors of a house whose plot holds it whole (tallFloors); and (C114, chalk's) a tall house only on a plot at least tallDepth deep and, with tallMiddleOnly, of middle standing (the high quarter's and the poor's stay low), the homes on a square's edge made the kit's workshops (edgeTrades) with the homes lost made up by up to mostHouseholds households a home, every home's front within buildingLine of a street's or a square's edge and its floor within doorStep of the street at its door, and a square no wider than keeps its ground within squareRise and levelled at one height, stepped squareStep a step where its ground stands farther off; and (C118, chalk's) its town core, the ground within rowCore of the market's edge, laid in blocks before its houses (TownCore: lanes blockEvery apart, cross lanes at the blocks' ends blockLong apart, rows wall to wall along both sides), whose lanes CityRows measures as corridors; and (C122, every kind's) its landmarks, the building types its people give directions by (its guide's voice.json), beside its great building, which CitySights reads from its streets, and the one CityLandmarks lays again where too many of its streets see none (second; none for chalk, whose two windmills the user ruled, nor for the bone city, the giant's and the hulks'); a town laid after a city takes its widths and terrace but none of its places or wall (ForTown), as before; a kit's Must and the plan's lays are held to each other by CityKindsTests. Held by its own catalog, which the island cache keeps by place (KeptGraph.Catalogs), so a plan's rules are never copied. C123 (chalk's): its street order (mainStreet, street, lane: CityStreetOrder, each with its width, its floor and what fronts it), the main street wider than any other (MainHalf). C125 (chalk's): each quarter's look (CityQuarterLook: its houses' floors, how far apart its homes stand and what fills the gap, its lanes' half width, and the things that dress its streets), so a player dropped anywhere knows the quarter; C126 (chalk's): each quarter's edge piece and its rank (CityQuarterLook.edge, edgeRank; EdgeBetween two quarters gives the higher's) and the piece where the ground steps across a divide (edgeStep), so a player crossing from one quarter to the next sees an edge.
public enum StreetFloor
{
    ByRank,
    Set,
    Packed,
    Track,
}

public enum StreetFronts
{
    Any,
    Shops,
    Homes,
}

public sealed class CityStreetOrder
{
    public readonly string name, floorWord;
    public readonly float half;
    public readonly StreetFloor floor;
    public readonly StreetFronts fronts;

    public CityStreetOrder(string name, float half, StreetFloor floor, string floorWord, StreetFronts fronts)
    {
        this.name = name;
        this.half = half;
        this.floor = floor;
        this.floorWord = floorWord;
        this.fronts = fronts;
    }
}

public sealed class CityQuarterLook
{
    public readonly string kind, gap, edge;
    public readonly int floors, edgeRank;
    public readonly float apart, laneHalf, dressEvery, dressWithin;
    public readonly string[] dressing;
    public readonly CityZone? dressBy;

    public CityQuarterLook(string kind, int floors = 0, float apart = 0f, string gap = null, float laneHalf = 0f, float dressEvery = 0f, CityZone? dressBy = null, float dressWithin = 0f, string edge = null, int edgeRank = 0, params string[] dressing)
    {
        this.edge = edge;
        this.edgeRank = edgeRank;
        this.dressBy = dressBy;
        this.dressWithin = dressWithin;
        this.kind = kind;
        this.floors = floors;
        this.apart = apart;
        this.gap = gap;
        this.laneHalf = laneHalf;
        this.dressEvery = dressEvery;
        this.dressing = dressing;
    }

    public bool Dressed => dressEvery > 0f && dressing.Length > 0;

    public bool Edged => edge != null;
}

public sealed class CityPlanRules
{
    public readonly CityLayout layout;
    public readonly float majorHalf, minorHalf, laneHalf, terrace, squareArm, tallDepth, buildingLine, doorStep, squareRise, squareStep, rowCore, blockEvery, blockLong;
    public readonly bool wellShrine, gateYards, innFire, edgeTrades, tallMiddleOnly;
    public readonly int squareArms, tallFloors, mostHouseholds;
    public readonly RoadRank squareRank;
    public readonly WallStyle wall;
    public readonly BuildingRole[] lays;
    public readonly CityStreetOrder mainStreet, street, lane;
    public readonly CityQuarterLook[] quarters;
    public readonly string edgeStep;
    public readonly string[] landmarks;
    public readonly string second;

    public CityPlanRules(CityLayout layout, float terrace = 0f, bool wellShrine = false, bool gateYards = false, bool innFire = false, WallStyle wall = null, float laneHalf = 1.5f, int squareArms = 0, RoadRank squareRank = RoadRank.Minor, float squareArm = 0f, int tallFloors = 0, float tallDepth = 0f, bool tallMiddleOnly = false, bool edgeTrades = false, int mostHouseholds = 1, float buildingLine = 0f, float doorStep = 0f, float squareRise = 0f, float squareStep = 0f, float rowCore = 0f, float blockEvery = 0f, float blockLong = 0f, CityStreetOrder[] order = null, CityQuarterLook[] quarters = null, string edgeStep = null, string[] landmarks = null, string second = null)
    {
        this.second = second;
        this.landmarks = landmarks ?? System.Array.Empty<string>();
        this.edgeStep = edgeStep;
        this.layout = layout;
        majorHalf = 4f;
        minorHalf = 3f;
        this.laneHalf = laneHalf;
        this.squareArms = squareArms;
        this.squareRank = squareRank;
        this.squareArm = squareArm;
        this.tallFloors = tallFloors;
        this.tallDepth = tallDepth;
        this.tallMiddleOnly = tallMiddleOnly;
        this.edgeTrades = edgeTrades;
        this.mostHouseholds = mostHouseholds;
        this.buildingLine = buildingLine;
        this.doorStep = doorStep;
        this.squareRise = squareRise;
        this.squareStep = squareStep;
        this.rowCore = rowCore;
        this.blockEvery = blockEvery;
        this.blockLong = blockLong;
        this.terrace = terrace;
        this.wellShrine = wellShrine;
        this.gateYards = gateYards;
        this.innFire = innFire;
        this.wall = wall;
        if (order != null)
        {
            mainStreet = order[0];
            street = order[1];
            lane = order[2];
        }
        this.quarters = quarters ?? System.Array.Empty<CityQuarterLook>();
        lays = new[] { BuildingRole.House, BuildingRole.PoorHouse, BuildingRole.Great, BuildingRole.Shipyard, BuildingRole.Works, BuildingRole.Shop, BuildingRole.Store, BuildingRole.Sacred };
    }

    public float HalfOf(RoadRank rank) => rank == RoadRank.Major ? majorHalf : rank == RoadRank.Minor ? minorHalf : laneHalf;

    public System.Collections.Generic.IEnumerable<float> HalvesOf(CityStreet s, string quarter)
    {
        yield return HalfOf(s.rank);
        if (Ordered && s.main) yield return MainHalf;
        if (s.rank == RoadRank.Lane) yield return LaneHalfIn(quarter);
    }

    public static readonly CityPlanRules[] All =
    {
        new CityPlanRules(CityLayout.StreetAndPlots, terrace: 10f, innFire: true, wall: CityWallStyles.Chalk, laneHalf: Chalk.LaneHalf, squareArms: Chalk.SquareArms, squareRank: RoadRank.Minor, squareArm: Chalk.SquareArm, tallFloors: Chalk.TallFloors, tallDepth: Chalk.TallDepth, tallMiddleOnly: true, edgeTrades: true, mostHouseholds: Chalk.MostHouseholds, buildingLine: Chalk.BuildingLine, doorStep: Chalk.DoorStep, squareRise: Chalk.SquareRise, squareStep: Chalk.SquareStep, rowCore: Chalk.RowCore, blockEvery: Chalk.BlockEvery, blockLong: Chalk.BlockLong, order: Chalk.Order, quarters: Chalk.Quarters, edgeStep: Chalk.Step, landmarks: new[] { "windmill", "shipyard slip" }),
        new CityPlanRules(CityLayout.ContourTerraces, terrace: 4.5f, landmarks: new[] { "plume watchtower" }, second: "plume watchtower"),
        new CityPlanRules(CityLayout.DikesAndPans, landmarks: new[] { "glass kiln", "brine boiler", "cistern tower" }, second: "cistern tower"),
        new CityPlanRules(CityLayout.SpineAndRibs, terrace: 3f, wellShrine: true, gateYards: true, wall: CityWallStyles.Bone, landmarks: new[] { "spine slip", "try-works" }),
        new CityPlanRules(CityLayout.Girths, landmarks: new[] { "blowhole well-house", "scale-curing racks", "goat pen", "sea-burial stair" }),
        new CityPlanRules(CityLayout.StiltRings, innFire: true, landmarks: new[] { "smokehouse", "canoe yards", "burial island", "spoke bell" }, second: "spoke bell"),
        new CityPlanRules(CityLayout.CapsAndBridges, landmarks: new[] { "cap tower" }, second: "cap tower"),
        new CityPlanRules(CityLayout.CliffGalleries, terrace: 6f, innFire: true, landmarks: new[] { "rope lift house", "sky burial ledge" }, second: "rope lift house"),
        new CityPlanRules(CityLayout.Hulks, landmarks: new[] { "breaking yard", "drowned bell", "tar boiler" }),
    };

    public static CityPlanRules Of(CityLayout layout) => All[(int)layout];

    public static CityPlanRules ForTown(CityPlanRules city) => new CityPlanRules(city.layout, city.terrace, laneHalf: city.laneHalf);

    public bool Squares => squareArms > 0;

    public bool Ordered => mainStreet != null;

    public float MainHalf => Ordered && mainStreet.half > 0f ? mainStreet.half : majorHalf;

    public CityStreetOrder OrderOf(CityStreet s) => !Ordered ? null : s.main ? mainStreet : s.rank == RoadRank.Lane || s.kind == CityStreetKind.Lane ? lane : street;

    public bool FrontsAtTheLine => buildingLine > 0f;

    public bool Blocks => blockEvery > 0f && rowCore > 0f;

    public bool Quartered => quarters.Length > 0;

    public bool Edged => System.Array.Exists(quarters, q => q.Edged);

    public CityQuarterLook LookOf(string kind)
    {
        foreach (var q in quarters)
            if (q.kind == kind) return q;
        return null;
    }

    public float LaneHalfIn(string kind)
    {
        var look = LookOf(kind);
        return look != null && look.laneHalf > 0f ? look.laneHalf : laneHalf;
    }

    public string EdgeBetween(string a, string b)
    {
        var la = LookOf(a);
        var lb = LookOf(b);
        if (a == b || la?.edge == null && lb?.edge == null) return null;
        if (la?.edge == null) return lb.edge;
        if (lb?.edge == null) return la.edge;
        return lb.edgeRank > la.edgeRank ? lb.edge : la.edge;
    }

    static class Chalk
    {
        public const float LaneHalf = 1.2f, SquareArm = 3f, TallDepth = 16f, BuildingLine = 2f, DoorStep = 0.5f, SquareRise = 2f, SquareStep = 0.5f, RowCore = 80f, BlockEvery = 35f, BlockLong = 110f;
        public const int SquareArms = 3, TallFloors = 3, MostHouseholds = 2;
        public const float MainHalf = 5f;

        public static readonly CityStreetOrder[] Order =
        {
            new("main street", MainHalf, StreetFloor.Set, "flint set in chalk", StreetFronts.Shops),
            new("street", 0f, StreetFloor.Packed, "packed chalk", StreetFronts.Homes),
            new("lane", LaneHalf, StreetFloor.Track, "chalk track", StreetFronts.Homes),
        };

        public const int PoorFloors = 2, HillFloors = 3;
        public const float PoorLaneHalf = 1f, PoorApart = 1f, HillApart = 9f, QuayDressEvery = 12f, WorksDressEvery = 18f, PoorDressEvery = 30f, WorkWithin = 30f, WaterWithin = 40f;

        public const string YardWall = "flint yard wall", Hedge = "quickset hedge", Step = "chalk step";

        public static readonly CityQuarterLook[] Quarters =
        {
            new("poor", floors: PoorFloors, apart: PoorApart, laneHalf: PoorLaneHalf, dressEvery: PoorDressEvery, edge: Hedge, edgeRank: 1, dressing: new[] { "water butt", "washing line" }),
            new("high", floors: HillFloors, apart: HillApart, gap: "an apple garth", edge: Hedge, edgeRank: 0),
            new("works", dressEvery: WorksDressEvery, dressBy: CityZone.Craft, dressWithin: WorkWithin, edge: YardWall, edgeRank: 3, dressing: new[] { "shed", "woodpile", "shed", "handcart" }),
            new("harbour", dressEvery: QuayDressEvery, dressBy: CityZone.Waterfront, dressWithin: WaterWithin, edge: YardWall, edgeRank: 4, dressing: new[] { "fish rack", "net rack", "boat drawn up" }),
            new("market", edge: Step, edgeRank: 2),
        };
    }
}
