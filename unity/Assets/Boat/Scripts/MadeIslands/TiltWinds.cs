using System.Collections.Generic;
using UnityEngine;

// The wind of all a world's tilted islands (brief 441) as the game asks for it at a place: the nearest one's LipWind if the place lies on its meadow or before its edge, else the wind as it was. At gives the wind along the ground and the water; Up how fast the air rises there, which a wing hangs in. An island never asked for before is not worked out for the sake of a wind far from it.
public sealed class TiltWinds
{
    public const float Reaches = 1600f;

    readonly TiltIslesHanded isles;
    readonly Dictionary<TiltIslesHanded.Isle, LipWind> made = new();

    public TiltWinds(TiltIslesHanded isles) => this.isles = isles;

    public LipWind By(int worldSeed, Vector2 at, out Vector2 local)
    {
        foreach (var isle in isles.Of(worldSeed))
        {
            local = World.Offset(isle.place.centre, at);
            if (local.sqrMagnitude > Reaches * Reaches) continue;
            lock (made) return made.TryGetValue(isle, out var known) ? known : made[isle] = new LipWind(isle.Shape);
        }
        local = default;
        return null;
    }

    Vector3 Air(int worldSeed, Vector3 at, Vector3 here)
    {
        if (By(worldSeed, new Vector2(at.x, at.z), out var local) is not { } wind) return new Vector3(here.x, 0f, here.z);
        return wind.At(new Vector3(local.x, at.y, local.y), new Vector2(here.x, here.z));
    }

    public Vector3 At(int worldSeed, Vector3 at, Vector3 here)
    {
        var air = Air(worldSeed, at, here);
        return new Vector3(air.x, here.y, air.z);
    }

    public float Up(int worldSeed, Vector3 at, Vector3 here) => Air(worldSeed, at, here).y;
}
