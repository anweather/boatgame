using System.Collections.Generic;
using UnityEngine;

// The ground under the game as whoever stands, sails or listens asks it: which world this is, how high the land is, whose island lies here and whether what is near has been raised. Whoever raises the islands answers for itself (Land's Islands), so a rule that only asks never names what raises them, and a test may put a ground of its own here.
public interface IGroundHere
{
    int Seed { get; }
    bool Ready { get; }
    bool Standing { get; }
    IEnumerable<IslandPlan> Plans { get; }
    float HeightAt(Vector2 xz);
    IslandPlan PlanAt(Vector2 xz);
    bool ShowsNear(IslandPlan plan);
}

public static class GroundHere
{
    public const int FirstSeed = 1;
    public const float NoGround = -100f;

    public static IGroundHere Now { get; set; }

    public static int Seed => Now?.Seed ?? FirstSeed;
    public static float HeightAt(Vector3 at) => Now?.HeightAt(new Vector2(at.x, at.z)) ?? NoGround;
}
