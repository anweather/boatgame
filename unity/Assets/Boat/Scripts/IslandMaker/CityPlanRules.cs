// A great city's plan rules, the plan's own data by its shape (C104; the study docs/design/studies/city-kind/, round 3): for each CityLayout, its streets' half widths by rank (8, 6 and 3 m for every shape, C94), its places (a well made a shrine, a yard inside each gate, a fire by the inn's door), its wall (a WallStyle, or none), the terrace it cuts its ground in, the roles it lays from its city's kit, and (C112, chalk's) its lanes' half width, the squares it opens where squareArms or more arms of streets of squareRank or above meet (squareArm metres of radius an arm, CitySquares), and the floors of a house whose plot holds it whole (tallFloors); a town laid after a city takes its widths and terrace but none of its places or wall (ForTown), as before; a kit's Must and the plan's lays are held to each other by CityKindsTests. Held by its own catalog, which the island cache keeps by place (KeptGraph.Catalogs), so a plan's rules are never copied.
public sealed class CityPlanRules
{
    public readonly CityLayout layout;
    public readonly float majorHalf, minorHalf, laneHalf, terrace, squareArm;
    public readonly bool wellShrine, gateYards, innFire;
    public readonly int squareArms, tallFloors;
    public readonly RoadRank squareRank;
    public readonly WallStyle wall;
    public readonly BuildingRole[] lays;

    public CityPlanRules(CityLayout layout, float terrace = 0f, bool wellShrine = false, bool gateYards = false, bool innFire = false, WallStyle wall = null, float laneHalf = 1.5f, int squareArms = 0, RoadRank squareRank = RoadRank.Minor, float squareArm = 0f, int tallFloors = 0)
    {
        this.layout = layout;
        majorHalf = 4f;
        minorHalf = 3f;
        this.laneHalf = laneHalf;
        this.squareArms = squareArms;
        this.squareRank = squareRank;
        this.squareArm = squareArm;
        this.tallFloors = tallFloors;
        this.terrace = terrace;
        this.wellShrine = wellShrine;
        this.gateYards = gateYards;
        this.innFire = innFire;
        this.wall = wall;
        lays = new[] { BuildingRole.House, BuildingRole.PoorHouse, BuildingRole.Great, BuildingRole.Shipyard, BuildingRole.Works, BuildingRole.Shop, BuildingRole.Store, BuildingRole.Sacred };
    }

    public float HalfOf(RoadRank rank) => rank == RoadRank.Major ? majorHalf : rank == RoadRank.Minor ? minorHalf : laneHalf;

    public static readonly CityPlanRules[] All =
    {
        new CityPlanRules(CityLayout.StreetAndPlots, terrace: 10f, innFire: true, wall: CityWalls.Chalk, laneHalf: Chalk.LaneHalf, squareArms: Chalk.SquareArms, squareRank: RoadRank.Minor, squareArm: Chalk.SquareArm, tallFloors: Chalk.TallFloors),
        new CityPlanRules(CityLayout.ContourTerraces, terrace: 4.5f),
        new CityPlanRules(CityLayout.DikesAndPans),
        new CityPlanRules(CityLayout.SpineAndRibs, terrace: 3f, wellShrine: true, gateYards: true, wall: CityWalls.Bone),
        new CityPlanRules(CityLayout.Girths),
        new CityPlanRules(CityLayout.StiltRings, innFire: true),
        new CityPlanRules(CityLayout.CapsAndBridges),
        new CityPlanRules(CityLayout.CliffGalleries, terrace: 6f, innFire: true),
        new CityPlanRules(CityLayout.Hulks),
    };

    public static CityPlanRules Of(CityLayout layout) => All[(int)layout];

    public static CityPlanRules ForTown(CityPlanRules city) => new CityPlanRules(city.layout, city.terrace, laneHalf: city.laneHalf);

    public bool Squares => squareArms > 0;

    static class Chalk
    {
        public const float LaneHalf = 1.2f, SquareArm = 3f;
        public const int SquareArms = 3, TallFloors = 3;
    }
}
