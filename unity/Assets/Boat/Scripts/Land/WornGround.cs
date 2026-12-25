using UnityEngine;

// Whether anything has been walked on in a square of an island's ground: a worn way's near map (PathNear) or the village's own ground (VillageGroundMap) says so there, or in a cell beside it, which is as far as the land's shader reads them. Either may be missing. UnderfootBare asks it.
public sealed class WornGround
{
    readonly PathNear path;
    readonly VillageGroundMap village;

    public WornGround(PathNear path, VillageGroundMap village)
    {
        this.path = path;
        this.village = village;
    }

    public bool Any(Vector2 lo, Vector2 hi)
    {
        if (path != null && path.Any(lo, hi)) return true;
        return village != null && village.Any(lo, hi);
    }
}
