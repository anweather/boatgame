using UnityEngine;

// The forest island's waterfall and stream (B151), the half the core holds: the falls' shape made from the plan on the island's drawn heights, how far off it is drawn, and the drawn ground's height at a place (Drawn); raising and drawing it is WaterfallStep.cs.
public sealed partial class WaterfallStep : RaisingStep
{
    public sealed partial class Made
    {
        public FallsShape shape;
    }

    public const float DrawnWithin = 4000f;

    public static bool Hidden = CommandLine.Has("-no-falls");

    public override int MakeOrder => 25;
    public override int RaiseOrder => 55;
    public override int DrawRound => 1;

    public override void Make(RaisedIsland island)
    {
        if (island.plan.tall != null) island.Of<Made>().shape = FallsShape.Of(island.plan, (xz) => Drawn(island, xz));
        else if (island.plan.Grown != null) island.Of<Made>().shape = FallsShape.OfGrown(island.plan, (xz) => Drawn(island, xz));
        if (SteppedStreams.On && island.Of<Made>().shape is { } shape) SteppedStreams.Ribbon(shape, island.plan, (xz) => SteppedStreams.Drawn(island.fine, xz - island.plan.centre, Drawn(island, xz)));
    }

    public static float Drawn(RaisedIsland island, Vector2 xz)
    {
        if (island.heights == null) return island.plan.Height(xz);
        var local = xz - island.plan.centre;
        float fx = (local.x + island.plan.half) / island.step, fy = (local.y + island.plan.half) / island.step;
        int n = island.n;
        int i = Mathf.Clamp((int)fx, 0, n - 2), j = Mathf.Clamp((int)fy, 0, n - 2);
        float u = Mathf.Clamp01(fx - i), v = Mathf.Clamp01(fy - j);
        float a = island.heights[j * n + i], b = island.heights[j * n + i + 1], c = island.heights[(j + 1) * n + i], d = island.heights[(j + 1) * n + i + 1];
        return IslandPlan.Between(a, b, c, d, u, v);
    }
}
