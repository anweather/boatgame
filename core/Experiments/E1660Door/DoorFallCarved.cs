// The Evening Door's fall carved into the ring's big shapes (#1707): the notch the stream has worn down to its edge, the sheer wall under it, the pool dug from where the water lands to the study's own pool, the dry floor behind and beside the water, all by the numbers the game lays its water by (DoorFall). Beside the fall the rock comes down to the pool, so no ground of the island's own stands in the wall, and where the shelf breaks off into the bay its bank is rock.
using UnityEngine;

public static class DoorFallCarved
{
    const float ChuteSteep = 2.55f, Shelf = 5f, NotchWide = 3f, WallWide = 11.5f, Rim = 8.3f;

    public static bool Near(Vector2 p) => DoorFall.Along(p) is var at && Mathf.Abs(at.x) < 60f && at.y > -46f && at.y < 75f;

    static float Chute(float into) => DoorFall.Edge.y + 0.3f * Mathf.Min(into, Shelf) + ChuteSteep * Mathf.Clamp(into - Shelf, 0f, 17.5f) + 0.35f * Mathf.Max(0f, into - Shelf - 17.5f);

    public static float Shaped(Vector2 p, float made)
    {
        if (!Near(p)) return made;
        var at = DoorFall.Along(p);
        float u = Mathf.Abs(at.x), into = -at.y;
        if (into > 0f && into < 44f)
        {
            float wander = 1.3f * Mathf.Sin(into / 5.5f) * Mathf.Clamp01(into / 6f), off = Mathf.Abs(at.x - wander), chute = Chute(into);
            if (into < 26f) made = Mathf.Max(made, chute + 5f * Mathf.Clamp01(u / 4f) - 5f * Mathf.Max(0f, u - 9f));
            made = Mathf.Min(made, chute + 2.1f * Mathf.Max(0f, off - NotchWide));
        }
        else if (into <= 0f)
        {
            float cut = DoorFall.Floor + 4f * Mathf.Max(0f, u - WallWide - 0.8f * Shaping.Noise(p.x / 6f, p.y / 6f, 1707));
            if (at.y < 24f) made = Mathf.Min(made, cut);
        }
        float pool = DoorFall.ToPool(p), way = DoorFall.ToWay(p);
        if (pool < 0f) made = Mathf.Min(made, DoorFall.PoolLevel - 2.4f * Mathf.Clamp01(-pool / 4f) - 0.2f);
        else if (pool < 18f && DoorFall.ToOutlet(p) > 4f) made = Mathf.Max(made, Mathf.Lerp(DoorFall.PoolLevel + 0.45f, Rim, pool / 2f) - 1.15f * Mathf.Max(0f, pool - 5f + 2.2f * Shaping.Noise(p.x / 7f, p.y / 7f, 1708)));
        if (way < 5f && pool > 0.5f && made > 5f && made < 22f && at.y > -12f || way < 3f && pool > 0f && DoorFall.ToPool(p) < 6f && at.y > 0f) made = Mathf.Lerp(Mathf.Clamp(made, 7.6f, Rim + 0.1f), made, Mathf.Clamp01((way - 2.2f) / 2.8f));
        return made;
    }

    public static bool Wall(Vector2 p, float height) => Near(p) && height > DoorFall.Floor + 3.5f && DoorFall.Along(p).y < 26f;

    public static float Tucked(DoorBig big, int k)
    {
        float least = big.now[k];
        int i = k % DoorBig.Side, j = k / DoorBig.Side;
        if (big.rocky[k] <= 2f || least < DoorFall.Floor + 1f || !Near(DoorBig.At(i, j))) return least;
        for (int b = -2; b <= 2; b++)
            for (int a = -2; a <= 2; a++)
                if (big.rocky[(j + b) * DoorBig.Side + i + a] <= 2f) least = Mathf.Min(least, big.now[(j + b) * DoorBig.Side + i + a]);
        return least;
    }

    public static float InWall(Vector3 p) => Near(new Vector2(p.x, p.z)) ? Mathf.Clamp01((p.y - DoorFall.Floor - 0.8f) / 2.5f) : 0f;

    public static float Kept(Vector2 p)
    {
        float kept = Mathf.Min(DoorFall.ToWay(p) - 2.4f, DoorFall.ToPool(p) - 1f);
        return DoorFall.Along(p) is var at && at.y < 1f && Mathf.Abs(at.x) < DoorFall.HollowHalf + 2f ? Mathf.Max(kept, 2f) : kept;
    }

    public static bool Bank(Vector2 p, float height, float steep) => p.x > 78f && p.x < 206f && p.y > 122f && p.y < 215f && height > -4f && DoorFall.ToPool(p) > 1.5f && (height < 7.6f && steep > 0.16f || height < 11f && steep > 0.2f || height < 6.6f && p.x < 172f);
}
