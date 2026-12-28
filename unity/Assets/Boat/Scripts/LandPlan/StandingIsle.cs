using System;
using System.Collections.Generic;
using UnityEngine;

// An island with a ground of its own that stands in a world where a rule puts it (brief 407), told to the islands' world by whoever makes it: its middle, half its square, the grid's step, and its ground, made when it is first asked for. Whatever ordinary island lies too near gives way (Crowded).
public sealed class StandingIsle
{
    public const float Clear = 250f;

    public string key;
    public Vector2 centre;
    public float half, step, reach, peak;
    public int seed;
    public IslandSmoke smoke;
    public Lazy<IMadeGround> ground;
    public Func<IReadOnlyList<GroundOpening>> openings;

    public bool Crowded(IslandPlan p) => World.Distance(p.centre, centre) - p.half - reach < Clear;
}

public interface IStandingIsles
{
    IReadOnlyList<StandingIsle> In(int worldSeed);
}
