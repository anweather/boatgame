using UnityEngine;

// What of an island's near land is shown (#1647), the half the core holds: the heights its hills hide things by, near and far off, without the squares the fine ground or broken rock stands in, whose heights the grid does not say; choosing each square's shape and leaving out what a hill hides is LandShownStep.cs.
public sealed partial class LandShownStep : RaisingStep
{
    public sealed partial class Made
    {
        public HillsSeen hills;
    }

    public const int FarEvery = 4;

    public override int MakeOrder => 2;
    public override int RaiseOrder => 90;
    public override int DrawRound => -1;

    public override void Make(RaisedIsland island)
    {
        var plan = island.plan;
        var fine = island.fine;
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        System.Func<int, int, bool> cut = CliffsStep.RockOf(island) is { } forest ? forest.Holds : null;
        System.Func<int, int, bool> hole = fine == null && rock == null && cut == null ? null : (i, j) => fine != null && fine.Holds(i, j) || rock != null && rock.Hole(i, j) || cut != null && cut(i, j);
        island.Of<Made>().hills = new HillsSeen(new HillGround(island.heights, island.n, island.step, plan.half, hole), HillsSeen.Every(FarEvery, island.heights, island.n, island.step, plan.half, hole), island.Centre, SmallLevels.GroundNearTo(plan.half));
    }
}
