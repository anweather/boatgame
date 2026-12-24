using UnityEngine;

// What moves about an island on a stem (brief 420), the half the core holds: its falls and its birds, laid from its rock on the island's worker. Nothing on any other island.
public sealed partial class StemAirStep : RaisingStep
{
    public sealed partial class Made
    {
        public BlownFalls.Piece falls;
        public CliffBirds.Piece birds;
    }

    public const float OutFrom = 5f, OutTo = 19.2f, Settles = 0.8f, StormKeepsIn = 0.45f, ShownWithin = 3200f, Blown = 60f;

    public override int MakeOrder => 27;
    public override int RaiseOrder => 57;
    public override int DrawRound => 1;

    public override void Make(RaisedIsland island)
    {
        if (island.Of<BrokenCliffsStep.Made>().rock is not IAiryRock rock) return;
        var g = island.Of<Made>();
        g.falls = rock.Falls();
        g.birds = CliffBirds.Laid(rock.Birds());
    }

    public static float Out(float hour, float storm) => storm > StormKeepsIn ? 0f : Mathf.Clamp01(Mathf.Min(hour - OutFrom, OutTo - hour) / Settles);
}
