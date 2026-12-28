using System.Collections.Generic;
using UnityEngine;

// The wind of all a world's islands cut in two (brief 421) as the sea asks for it at a place: the nearest one's CutWind if the place lies in its cut or before its mouths, else the wind as it was. An island never asked for before is not worked out for the sake of a wind far from it.
public sealed class CutWinds
{
    public const float Reaches = 1500f;

    readonly CutIslesHanded isles;
    readonly Dictionary<CutIslesHanded.Isle, CutWind> made = new();

    public CutWinds(CutIslesHanded isles) => this.isles = isles;

    public CutWind By(int worldSeed, Vector2 at, out Vector2 local)
    {
        foreach (var isle in isles.Of(worldSeed))
        {
            local = World.Offset(isle.place.centre, at);
            if (local.sqrMagnitude > Reaches * Reaches) continue;
            lock (made) return made.TryGetValue(isle, out var known) ? known : made[isle] = new CutWind(isle.Shape);
        }
        local = default;
        return null;
    }

    public Vector3 At(int worldSeed, Vector3 at, Vector3 open, Vector3 here, double now)
    {
        if (By(worldSeed, new Vector2(at.x, at.z), out var local) is not { } wind) return here;
        var turned = wind.At(local, new Vector2(open.x, open.z), new Vector2(here.x, here.z), now);
        return new Vector3(turned.x, here.y, turned.y);
    }
}
