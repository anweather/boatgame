// The two ways' water and air for whoever asks the sea and the wind (CavesHere), where the hall stands in the world: the river's height with the small waves its white water throws up, its current and the draught, given in the world's own directions; the pools and the lake stand still. A hull's corner may lie a hand inside the rock and still floats, so a river reaches a little past its walls. Handed the shapes the game collides with, it is also where one walks as in a cave (DarkWalk): not outside the rock before the sea cave and the cove where the sea lies at their door, for there is the world's own ground and water, and the cave's shapes know of neither.
using System;
using UnityEngine;

public sealed class WaysHere : ICaveHere
{
    public const float Past = 2.5f, West = -170f, East = 442f, South = -160f, North = 175f, Lowest = -14f, Highest = 45f;

    public const float LedgeFrom = 308.5f, LakeFrom = 333f, LowerThan = 14f, Turned = -45f;

    public readonly HollowWays ways;
    public readonly ICaveRock shape;
    readonly Vector3 middle;
    readonly Func<double> now;

    public WaysHere(HollowWays ways, Vector3 middle, Func<double> now, ICaveRock shape = null) => (this.ways, this.middle, this.now, this.shape) = (ways, middle, now, shape);

    public Vector3 In(Vector3 world) => HollowWays.ToWays(world - middle);

    public Vector3 Out(Vector3 inTheWays) => HollowWays.ToHall(inTheWays) + middle;

    public bool Holds(Vector3 at)
    {
        var p = In(at);
        return p.x > West && p.x < East && p.y > Lowest && p.y < Highest && p.z > South && p.z < North;
    }

    public bool Walked(Vector3 at)
    {
        if (shape == null || !Holds(at)) return false;
        var p = In(at);
        return !(OpensOnTheSea && BeforeTheRock(p)) && (p.x < LedgeFrom || p.x < LakeFrom && p.y < LowerThan);
    }

    public const float RockFrom = -13f, CoveRockFrom = -124.5f, CoveNorth = -40f, AtTheSea = 1f;

    public static bool BeforeTheRock(Vector3 p) => p.x < RockFrom && p.z > CoveNorth || p.x < CoveRockFrom;

    public bool OpensOnTheSea => Mathf.Abs(middle.y + ways.whole.WaterAt(-30f, -1f, 0f)) < AtTheSea;

    public bool Water(Vector3 at, out float level, out Vector3 flow)
    {
        level = 0f;
        flow = Vector3.zero;
        var p = In(at);
        if (ways.run.At(p.x, p.y, p.z, out var here) && Mathf.Abs(here.off) < here.half + Past)
        {
            var current = ways.run.Current(p.x, p.y, p.z);
            level = middle.y + ways.run.Level(p.x, p.y, p.z) + ways.run.Wave(p.x, p.z, ways.run.White(p.x, p.y, p.z), (float)(now() % 3600.0));
            flow = HollowWays.TurnedToHall(new Vector3(current.x, 0f, current.y));
            return true;
        }
        float still = ways.whole.WaterAt(p.x, Mathf.Min(p.y, here.level), p.z);
        if (still <= PassageRock.Dry) still = ways.whole.WaterAt(p.x, p.y, p.z);
        if (still <= PassageRock.Dry) return false;
        level = middle.y + still;
        return true;
    }

    public Vector3 Air(Vector3 at)
    {
        var p = In(at);
        return HollowWays.TurnedToHall(ways.rock.Draught(p.x, p.y, p.z));
    }
}
