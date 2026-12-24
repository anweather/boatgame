// Where a worn gorge's falls strike, for the ear (#203): kept while its island is held, told by the step that makes it, asked by whoever plays the falls' roar.
using System.Collections.Generic;
using UnityEngine;

public static class GorgeHeard
{
    static readonly Dictionary<long, Vector3> feet = new();

    public static void Tell(long island, Vector3 foot)
    {
        lock (feet) feet[island] = foot;
    }

    public static void Forget(long island)
    {
        lock (feet) feet.Remove(island);
    }

    public static bool Nearest(Vector3 ear, float within, out Vector3 foot)
    {
        foot = default;
        float least = within * within;
        lock (feet)
            foreach (var at in feet.Values)
            {
                float d = (at - ear).sqrMagnitude;
                if (d >= least) continue;
                least = d;
                foot = at;
            }
        return least < within * within;
    }
}
