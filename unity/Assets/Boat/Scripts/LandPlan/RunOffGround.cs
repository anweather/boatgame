using System.Collections.Generic;
using UnityEngine;

// Where the rain comes down an island (#1748), found once from its ground: the thin falls of its cliffs' gullies, each with the ground that drains to its foot, and its streams from their heads to their mouths, a stream with no bed of its own seen only where it crosses the sand (seenFrom). Made by whoever knows the island's ground (IRunOffSource, the source of the islands), read by the rule (RunOff) and by the shapes drawn of it (RunOffShape).
public sealed class GullyFall
{
    public readonly List<Vector3> at = new();
    public Catchment drains;
    public int joins = -1;

    public float Drop => at[0].y - at[^1].y;
}

public sealed class GullyStream
{
    public readonly List<Vector3> at = new();
    public readonly List<float> half = new();
    public Catchment drains;
    public Vector2 mouth, seaward;
    public float slope;
    public int seenFrom;
    public bool bedless;

    public bool Seen => seenFrom < at.Count - 1;
}

public sealed class RunOffGround
{
    public const int MostFalls = 96, MostStreams = 12, Flows = 128;

    public readonly List<GullyFall> falls = new();
    public readonly List<GullyStream> streams = new();
    public float highest;
}

public interface IRunOffSource
{
    RunOffGround RunOff(IslandPlan plan);
}
