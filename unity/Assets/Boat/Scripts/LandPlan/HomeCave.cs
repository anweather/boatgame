using System;
using System.Collections.Generic;
using UnityEngine;

// The home island's cave (#211): its door found in the hillside beside the pool under the falls, on the ground as it is drawn, dry and with the most rock over the way in; two chambers behind it, in the island's own frame (from its middle).
public sealed class HomeCave
{
    public const float Dry = 0.35f, PoolClear = 0.6f, StreamClear = 1.5f, Least = 6f, Most = 16f, Search = 0.5f, WalkIn = 2f, WalkInRise = 0.8f, WalkInFall = 1.2f, DoorLean = 1.5f, AskOver = 0.5f;
    public const int Turns = 24;

    public readonly IslandPlan island;
    public readonly CaveDoor door;
    public readonly CavePlan plan;
    public readonly Vector3 pool;
    readonly Dictionary<int, float> nodes = new();
    readonly int n;
    readonly float step;

    public static HomeCave Of(IslandPlan island) => Of(island, CaveNumbers.Home, GrownHome.Shaped);

    public static HomeCave Of(IslandPlan island, CaveNumbers numbers, int seed)
    {
        if (island.Grown?.falls == null) return null;
        var cave = new HomeCave(island, numbers, seed);
        return cave.plan == null ? null : cave;
    }

    HomeCave(IslandPlan island, CaveNumbers numbers, int seed)
    {
        this.island = island;
        n = island.GridPoints(out step);
        var at = FallsShape.GrownPoolAt(island.Grown, out float level);
        pool = new Vector3(at.x - island.centre.x, level, at.y - island.centre.y);
        if (!FindDoor(numbers, out door)) return;
        plan = CavePlan.Lay(numbers, seed, door, Ground);
    }

    public float Drawn(Vector2 local) => island.DrawnAt(local + island.centre, n, step, nodes);

    public float Ground(Vector2 local) => Mathf.Min(Drawn(local), island.Height(local + island.centre));

    bool FindDoor(CaveNumbers numbers, out CaveDoor found)
    {
        found = default;
        float best = float.MinValue, half = numbers.doorWide * 0.5f;
        var middle = new Vector2(pool.x, pool.z);
        int across = Mathf.CeilToInt(Most / Search);
        for (int i = -across; i <= across; i++)
            for (int j = -across; j <= across; j++)
            {
                var off = new Vector2(i, j) * Search;
                if (off.magnitude < Least || off.magnitude > Most) continue;
                var at = middle + off;
                if (Drawn(at) < pool.y + Dry || Drawn(at) > pool.y + 6f) continue;
                for (int t = 0; t < Turns; t++)
                {
                    float a = t * Mathf.PI * 2f / Turns;
                    var door = new CaveDoor(new Vector3(at.x, 0f, at.y), new Vector2(Mathf.Cos(a), Mathf.Sin(a)));
                    float score = Score(door, numbers, half, middle, out float floor);
                    if (score <= best) continue;
                    best = score;
                    found = new CaveDoor(new Vector3(at.x, floor, at.y), door.inward);
                }
            }
        return best > float.MinValue;
    }

    float Score(CaveDoor door, CaveNumbers numbers, float half, Vector2 middle, out float floor)
    {
        float At(float x, float z) => Drawn(door.World(new Vector2(x, z)));
        float left = At(-half, 0f), right = At(half, 0f);
        floor = Mathf.Min(left, Mathf.Min(right, At(0f, 0f)));
        if (floor < pool.y + Dry || Mathf.Abs(left - right) > DoorLean) return float.MinValue;
        float over = float.MaxValue;
        for (float z = CavePlan.DoorFree; z <= 7f; z += 1f)
            for (float x = -half; x <= half; x += half) over = Mathf.Min(over, At(x, z) - floor - numbers.doorHigh);
        if (over < CavePlan.RockOver + AskOver) return float.MinValue;
        for (float z = 0.5f; z <= WalkIn; z += 0.5f)
        {
            float outside = At(0f, -z) - floor;
            if (outside > WalkInRise * z || outside < -WalkInFall * z) return float.MinValue;
        }
        foreach (float x in new[] { -half, 0f, half })
        {
            var foot = door.World(new Vector2(x, 0f));
            if ((foot - middle).magnitude < FallsShape.GrownPool + PoolClear) return float.MinValue;
            if (GrownHome.Nearest(island.Grown.falls, foot + island.centre, out _) < GrownHome.StreamHalf + StreamClear) return float.MinValue;
        }
        float face = At(0f, 1.5f) - floor, level = Mathf.Abs(At(0f, -WalkIn) - floor);
        return Mathf.Min(over, 6f) + 0.5f * Mathf.Min(face, 4f) - 1.5f * Mathf.Abs(left - right) - 0.6f * level - 0.35f * (new Vector2(door.at.x, door.at.z) - middle).magnitude;
    }
}
