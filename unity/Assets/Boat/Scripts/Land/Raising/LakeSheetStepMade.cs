// The face of a planted isle's lakes (#1770, LakeSheet), the half the core holds: worked out off the main thread with the island; its mesh and its drawing are LakeSheetStep.cs. An isle without such lakes has none and costs nothing.
public sealed partial class LakeSheetStep : RaisingStep
{
    public sealed partial class Made
    {
        public LakeSheet sheet;
    }

    public override int MakeOrder => 28;
    public override int RaiseOrder => 59;
    public override int DrawRound => 1;

    public override void Make(RaisedIsland island)
    {
        if (island.plan.planted is { lakes: true } && island.plan.made is RiverGround river) island.Of<Made>().sheet = LakeSheet.Of(river.land);
    }
}
