using UnityEngine;

// What a body on its feet stands on, and what is over its head, in the open (24 December: running down to the beach a jump under the sail walk put the user on top of its sail). The look down for the ground begins well over the head, so that a body is never lost under a slope; what it meets there is only ground when nothing but solid lies between it and the feet: whatever is as high as the lowest thing the feet can look up at from below (Overhead: a sail, a roof's lining, a limb) is overhead, and the look goes on under it. What is overhead stops the head: one walks in under it only where Head fits (Fits), and a jump ends at it (Stopped). What stands on the ground, a boat, a woodpile, a boulder, still counts to its top, and is not walked through. What the world knows of its solids is handed in (Solids): the game's colliders by Sailor, a village's boxes and shapes by the walks tried without the game (core/Islands/HomeFeet).
public static class GroundUnder
{
    public const float Over = 0.6f, FeelsFrom = 0.3f, Head = 1.6f, Under = 0.02f, Nothing = -1000f, Open = 1000f;

    public abstract class Solids
    {
        public abstract int Down(Vector3 from);

        public abstract float Top(int i);

        public abstract float Below(int i, Vector3 from);

        public abstract float Overhead(Vector3 from, float far);

        public virtual bool Skips(int i, float top, float feet) => false;
    }

    public static float Of(Solids world, Vector3 feet, float from, out int on, out float ceiling)
    {
        int n = world.Down(new Vector3(feet.x, feet.y + from, feet.z));
        float best = Nothing, highest = Nothing;
        on = -1;
        ceiling = Open;
        for (int i = 0; i < n; i++)
            if (!world.Skips(i, world.Top(i), feet.y)) highest = Mathf.Max(highest, world.Top(i));
        if (highest > feet.y + Over) ceiling = world.Overhead(feet + Vector3.up * FeelsFrom, highest - feet.y - FeelsFrom);
        for (int i = 0; i < n; i++)
        {
            float top = world.Top(i);
            if (world.Skips(i, top, feet.y)) continue;
            if (top >= ceiling) top = world.Below(i, new Vector3(feet.x, ceiling - Under, feet.z));
            if (top <= best) continue;
            best = top;
            on = i;
        }
        return best;
    }

    public static bool Fits(float ground, float feet, float ceiling, float ceilingHere) => ceiling - Mathf.Max(ground, feet) >= Head || ceiling >= ceilingHere;

    public static bool Stopped(Solids world, BodyState s, float climbs)
    {
        if (!s.inAir || s.rise <= 0f) return false;
        if (world.Overhead(s.at + Vector3.up * FeelsFrom, Head - FeelsFrom + Mathf.Max(climbs, 0f)) >= Open) return false;
        s.rise = 0f;
        return true;
    }
}
