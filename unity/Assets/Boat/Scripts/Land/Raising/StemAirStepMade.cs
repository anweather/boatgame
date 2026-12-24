using UnityEngine;

// What moves about an island on a stem (brief 420), the half the core holds: its falls and its birds, laid from its rock on the island's worker. Nothing on any other island.
public sealed partial class StemAirStep : RaisingStep
{
    public sealed partial class Made
    {
        public BlownFalls.Piece falls;
        public CliffBirds.Piece birds;
        public OverheadHere overhead;
        public IAiryRock rock;
    }

    public const float OutFrom = 5f, OutTo = 19.2f, Settles = 0.8f, StormKeepsIn = 0.45f, ShownWithin = 3200f, Blown = 60f, AsksEvery = 4f;

    public override int MakeOrder => 27;
    public override int RaiseOrder => 57;
    public override int DrawRound => 1;

    public override void Make(RaisedIsland island)
    {
        if (island.Of<BrokenCliffsStep.Made>().rock is not IAiryRock rock) return;
        var g = island.Of<Made>();
        g.rock = rock;
        g.falls = rock.Falls();
        g.birds = CliffBirds.Laid(rock.Birds());
    }

    public static float WetAt(int seed, Vector2 place, double now, PaceSettings pace, float hourShift, float latitude)
    {
        var systems = new WeatherCells.Systems();
        double hour = pace.dayMinutes * 60.0 / 24.0;
        return BrimWet.Of(ago =>
        {
            var then = WeatherAhead.At(seed, World.Of(place), now - ago * hour, pace, hourShift, latitude, systems).local;
            return Mathf.Max(then.Rain, then.rainSheet);
        });
    }

    public static float Out(float hour, float storm) => storm > StormKeepsIn ? 0f : Mathf.Clamp01(Mathf.Min(hour - OutFrom, OutTo - hour) / Settles);
}

public sealed class OverheadHere : IOverhead
{
    readonly IAiryRock rock;
    readonly Vector3 middle;

    public OverheadHere(IAiryRock rock, Vector3 middle) => (this.rock, this.middle) = (rock, middle);

    public float Ceiling(Vector3 at) => rock.Ceiling(at - middle);
}
