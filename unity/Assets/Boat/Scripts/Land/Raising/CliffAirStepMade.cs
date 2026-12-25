using UnityEngine;

// What moves before the Evening Door's cliffs (#1660), the half the core holds: its white birds and its thin falls, both made from its rock as laid, on the island's worker.
public sealed partial class CliffAirStep : RaisingStep
{
    public sealed partial class Made
    {
        public CliffBirds.Piece birds;
        public BlownFalls.Piece falls;
    }

    public const float OutFrom = 5f, OutTo = 19.2f, Settles = 0.8f, StormKeepsIn = 0.45f, TallestWave = 40f;

    public static readonly bool NoBirds = CommandLine.Has("-no-cliff-birds");

    public override int MakeOrder => 26;
    public override int RaiseOrder => 56;
    public override int DrawRound => 1;

    public override void Make(RaisedIsland island)
    {
        if (DoorRockHanded.Of(island.plan) is not { } rock) return;
        var g = island.Of<Made>();
        if (!NoBirds) g.birds = CliffBirds.Laid(CliffBirds.Of(rock));
        if (!WaterfallStep.Hidden) g.falls = BlownFalls.Of(rock);
    }

    public static float Out(float hour, float storm) => storm > StormKeepsIn ? 0f : Mathf.Clamp01(Mathf.Min(hour - OutFrom, OutTo - hour) / Settles);
}
