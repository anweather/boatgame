using System.Collections.Generic;
using UnityEngine;

// An ordinary island's own plants (#202, -island-plants), the half the core holds: laid by its kind's rules round its rocks and palms once those stand (IslandPlanting), the ground shaded under its trees, and the pieces put in squares for the drawing; raising and drawing them is IslandPlantsStep.cs. The grown home island planted as six places (-home-planted, HomePlanted) is laid the same way, its ground coloured by place. An island nobody handed a planting (IslandPlan.planted) has none, and PlantsStep plants it as before.
public sealed partial class IslandPlantsStep : RaisingStep
{
    public sealed partial class Made
    {
        public IslandPlanting planting;
        public IslandPlantStand.Laid laid;
        public WoodVoices wood;
        public WalkedRound walkedRound;
        public List<PlantedPiece> tall;
        public List<Vector3> solid;
        public IWildWood wild;
        public LeafSheet? sheet;
        public PlantSquares low;
        public NearSquares<LowSquare> lowNear;
        public NearSquares<List<PlantedPiece>> trunksNear;
    }

    public sealed class LowSquare
    {
        public IslandPlantStand.Laid laid;
        public WoodVoices wood;
    }

    public const float LowWithin = PlantSquares.Near + 40f, LowTill = LowWithin + 200f, TrunksWide = 64f, TrunksWithin = 130f, TrunksTill = 220f, RockRoom = 0.42f;
    public const int SolidIslandTrees = 4;

    public override int MakeOrder => 45;
    public override int RaiseOrder => 75;
    public override int DrawRound => 1;

    public static bool Plants(IslandPlan plan) => plan.planted != null && (plan.made != null || plan.planted.home != null) && PlantRules.Of(plan.planted.biome) != null;

    public static bool Home(IslandPlan plan) => plan.planted?.home != null;

    public override void Make(RaisedIsland island)
    {
        var plan = island.plan;
        if (!Plants(plan)) return;
        var g = island.Of<Made>();
        var solid = new List<Vector3>();
        var rocks = island.Of<RocksStep.Made>().rocks;
        if (rocks != null)
            foreach (var r in rocks.rocks) solid.Add(new Vector3(r.at.x, r.at.z, Mathf.Max(r.size.x, r.size.z) * RockRoom));
        var palms = island.Of<PalmsStep.Made>().palms;
        foreach (var p in palms) solid.Add(new Vector3(p.at.x, p.at.z, HomePlanted.PalmRoom));
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        g.wild = plan.planted.wild?.Invoke(solid, rock != null ? p => rock.Changed(p.x, p.y) : null);
        g.wild?.Clear(plan.planted);
        g.planting = IslandPlanting.Kept(plan, island.heights, island.n, island.step, solid, laid => BrokenCliffsStep.Seat(island, laid), island.Kept);
        if (plan.planted.walls && rock is IslandCliffs walls) g.planting.pieces.AddRange(WallGrowth.On(walls.cliffs));
        if (rock is IslandCliffs { cliffs: { Faced: true } } faced) g.planting.pieces.AddRange(FaceGrowth.Trees(faced.cliffs));
        if (JoinedRock.GorgeIn(rock) is { } gorge) GorgeGrowth.Grow(gorge, g.planting.pieces);
        g.wild?.Grown(g.planting.pieces, g.planting.Height);
        g.planting.pieces.TrimExcess();
        g.planting.shade.TrimExcess();
        g.tall = g.planting.pieces.FindAll(p => p.stem > 0f);
        island.standing.AddRange(g.tall.ConvertAll(p => p.Local));
        g.walkedRound = new WalkedRound(g.tall, g.planting.pieces, g.planting.squares, (x, z) => Low(island, x, z, WalkedRound.Lies));
        g.solid = solid;
        var shade = PalmGroves.Shade(palms);
        shade.AddRange(g.planting.shade);
        if (shade.Count > 0) island.shade = PalmPlan.Map(shade);
        if (Home(plan)) plan.planted.home.Coloured(island.layers, g.planting.Height);
        g.wood = WoodVoices.OfIsland(g.planting.pieces);
        g.sheet = CutLeaves.On ? IslandLeaves.Of(plan.planted.biome, plan.planted.living != null) : null;
        g.low = g.planting.squares;
        g.laid = IslandPlantStand.Lay(g.low == null ? g.planting.pieces : g.planting.pieces.FindAll(p => !DrawnNear(p)), island.Centre, g.sheet);
        IslandPlantStand.Prepare(g.planting.pieces, g.sheet);
        if (g.low == null) return;
        g.tall.TrimExcess();
        var trunks = new PiecesBySquare(g.tall, TrunksWide);
        g.trunksNear = new NearSquares<List<PlantedPiece>>(TrunksWide, TrunksWithin, TrunksTill, plan.half, trunks.In);
        g.lowNear = new NearSquares<LowSquare>(PlantSquares.Wide, LowWithin, LowTill, plan.half, (x, z) => LowIn(island, trunks, x, z));
    }

    public static (WoodVoices wood, List<PalmGroves.Palm> palms)? HeardOnceMade(RaisedIsland island) => island.making is { IsCompletedSuccessfully: true } ? (island.Of<Made>().wood, island.Of<PalmsStep.Made>().palms) : null;

    public static void LetGo(RaisedIsland island)
    {
        var g = island.Of<Made>();
        (g.laid, g.planting) = (null, null);
        g.low?.Raised(island.standing);
    }

    static bool DrawnNear(PlantedPiece p) => p.stem > 0f && IslandPlantShapes.LevelsOf(p.kind).far <= PlantSquares.Near;

    static LowSquare LowIn(RaisedIsland island, PiecesBySquare trunks, int x, int z)
    {
        var pieces = Low(island, x, z);
        var wood = WoodVoices.From(pieces);
        const int each = (int)(PlantSquares.Wide / TrunksWide);
        for (int k = 0; k < each * each; k++)
            if (trunks.In(x * each + k % each, z * each + k / each) is { } here) pieces.AddRange(here.FindAll(DrawnNear));
        if (pieces.Count == 0) return null;
        var sheet = island.Of<Made>().sheet;
        IslandPlantStand.Prepare(pieces, sheet);
        return new LowSquare { laid = IslandPlantStand.Lay(pieces, island.Centre, sheet), wood = wood };
    }

    public static List<PlantedPiece> Low(RaisedIsland island, int x, int z, System.Predicate<IslandPlant> only = null)
    {
        var g = island.Of<Made>();
        var pieces = g.low.Low(x, z, only);
        BrokenCliffsStep.Seat(island, pieces);
        if (g.wild != null) pieces.RemoveAll(g.wild.Refuses);
        return pieces;
    }

    public static IslandPlantStand.Laid WholeLaid(RaisedIsland island) => island.Of<Made>().planting == null ? null : IslandPlantStand.Lay(Whole(island), default, island.Of<Made>().sheet);

    public static List<PlantedPiece> Whole(RaisedIsland island)
    {
        var g = island.Of<Made>();
        return g.low == null ? new List<PlantedPiece>(g.planting.pieces) : g.low.InEverySquare((x, z) => Low(island, x, z), g.planting.pieces);
    }
}
