// How open the ground is to the sky (experiment #1536, off by default; -sky-openness turns it on), the half the core holds: the switch, the step's place among the raising steps, and each island's openness map made from its ground's heights off the main thread (SkyOpenness); off, it is not one of the raising steps at all. Handing the map to the ground's, rocks' and grass's shaders is SkyOpenStep.cs.
public sealed partial class SkyOpenStep : RaisingStep
{
    public const string Flag = "-sky-openness";

    public static bool On { get; } = CommandLine.Has(Flag);

    public sealed partial class Made
    {
        public SkyOpenness.Map map;
    }

    public override bool Taken => On;
    public override int MakeOrder => 80;
    public override int RaiseOrder => 45;

    public override void Make(RaisedIsland island)
    {
        if (!On || island.heights == null) return;
        island.Of<Made>().map = SkyOpenness.Make(island.heights, island.n, island.step, island.plan.half);
    }
}
