// The forest island's old shrine beside the waterfall (B154), the half the core holds: its plan made on the island's drawn heights, the size of its carved pictures and its order among the steps; its stones' looks and raising it are OldShrineStep.cs.
public sealed partial class OldShrineStep : RaisingStep
{
    public sealed partial class Made
    {
        public OldShrine shrine;
    }

    public const int PictureWide = 160, PictureHigh = 213;
    public const float Dark = 0.62f;

    public static bool Hidden = CommandLine.Has("-no-shrine");

    public override int MakeOrder => 26;
    public override int RaiseOrder => 56;

    public override void Make(RaisedIsland island)
    {
        if (island.plan.tall == null) return;
        island.Of<Made>().shrine = OldShrine.Of(island.plan, xz => WaterfallStep.Drawn(island, xz));
    }
}
