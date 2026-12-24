using System.Collections.Generic;
using UnityEngine;

// The wind of a world's ring with one gap (brief 440) as the sea asks for it at a place, as CutWinds is for the islands cut in two: RingWind if the place lies in the ring or its gap, else the wind as it was.
public sealed class RingWinds
{
    public const float Reaches = 1300f;

    readonly RingIslesHanded isles;
    readonly Dictionary<RingIslesHanded.Isle, RingWind> made = new();

    public RingWinds(RingIslesHanded isles) => this.isles = isles;

    public RingWind By(int worldSeed, Vector2 at, out Vector2 local)
    {
        local = default;
        if (isles.Near(worldSeed, at, Reaches) is not { } isle) return null;
        local = World.Offset(isle.place.centre, at);
        lock (made) return made.TryGetValue(isle, out var known) ? known : made[isle] = new RingWind(isle.Shape);
    }

    public Vector3 At(int worldSeed, Vector3 at, Vector3 open, Vector3 here, double now)
    {
        if (By(worldSeed, new Vector2(at.x, at.z), out var local) is not { } wind) return here;
        var left = wind.At(local, new Vector2(open.x, open.z), new Vector2(here.x, here.z), now);
        return new Vector3(left.x, here.y, left.y);
    }
}
