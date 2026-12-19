// A trial pack that herds instead of driving straight through: once a striking pack is near the school, its jacks circle the school's own middle a little below it, closing in, the way jacks and tuna hold a bait ball against the surface.
using UnityEngine;

public static class HerdTrial
{
    public const float Ring = 3.2f, Turn = 0.7f, Below = 1.2f;

    public static void Herd(SchoolBodies s, FishKind kind, Vector3 prey, float clock, float dt)
    {
        for (int i = 0; i < s.at.Length; i++)
        {
            float a = clock * Turn + i * Mathf.PI * 2f / s.at.Length;
            var place = prey + new Vector3(Mathf.Cos(a) * Ring, -Below, Mathf.Sin(a) * Ring);
            place.y = Mathf.Min(place.y, -0.9f);
            var v = Vector3.Lerp(s.going[i], (place - s.at[i]) * 2f, 1f - Mathf.Exp(-dt * 3f));
            float speed = v.magnitude;
            if (speed > kind.burst) v *= kind.burst / speed;
            s.going[i] = v;
            s.at[i] += v * dt;
        }
    }
}
