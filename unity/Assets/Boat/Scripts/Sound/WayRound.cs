using System;
using UnityEngine;

// How much of a sound something solid takes that stands between it and the ears (-ears): by how much longer the sound's way is round the nearest edge of the thing, over it or past either side, so that a post, a crate or a lying trunk takes next to nothing and only what is wide takes what a wall does; and never at once, for ears that walk past the edge of a thing hear the sound come out from behind it.
public static class WayRound
{
    public const float Wall = 0.8f, ShadeHz = 500f, DulledHz = 1500f;
    static readonly float[] aside = { 0.35f, 1f, 2.2f };

    public static float Metres(Vector3 ear, Vector3 at, Vector3 struck, Func<Vector3, Vector3, bool> blocked)
    {
        var way = at - ear;
        float straight = way.magnitude;
        if (straight < 0.01f) return 0f;
        var side = Vector3.Cross(Vector3.up, way);
        side = side.sqrMagnitude > 1e-6f ? side.normalized : Vector3.right;
        foreach (float off in aside)
        {
            for (int k = 0; k < 3; k++)
            {
                var past = struck + (k == 0 ? Vector3.up : k == 1 ? side : -side) * off;
                if (blocked(ear, past) || blocked(past, at)) continue;
                return Mathf.Min((past - ear).magnitude + (at - past).magnitude - straight, Wall);
            }
        }
        return Wall;
    }

    public static float Eased(float from, float to, float dt) => Mathf.Lerp(from, to, EarPlace.Share(dt));

    public static float Share(float metres) => Mathf.Clamp01(metres / Wall);

    public static float Gain(float metres) => Mathf.Pow(10f, -Farness.ShadowDb(metres, ShadeHz) / 20f);

    public static float Hz(float metres) => Farness.OpenHz * Mathf.Pow(DulledHz / Farness.OpenHz, Share(metres));
}
