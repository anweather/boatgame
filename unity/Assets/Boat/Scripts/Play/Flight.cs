using System;
using UnityEngine;

// Flying about, a debug way of getting places (B243, B317): the move goes where you look, jump held rises, rest held sinks, the run goes faster; nothing is in the way, not the sea and not the land. Over open sea, high enough, the longer the move is held the faster it goes, up to Top (B317, the user: "at least 3 to 5 times faster" over the open ocean), never so fast that land ahead is nearer than ClearAhead seconds, and easing back to the plain pace near the sea's surface or over land. Plain C#, built in the core.
public static class Flight
{
    public const float Speed = 12f, Fast = 60f;
    public const float Top = 360f, Builds = 6f, ClearAhead = 2.5f, LowOver = 3f, HighOver = 25f, Eases = 0.5f, Shallow = -2f, AheadStep = 20f;

    public static Vector3 Way(float yaw, float pitch, Vector2 move, bool rise, bool sink)
    {
        var look = Quaternion.Euler(pitch, yaw, 0f);
        var way = look * new Vector3(move.x, 0f, move.y) + Vector3.up * ((rise ? 1f : 0f) - (sink ? 1f : 0f));
        return Vector3.ClampMagnitude(way, 1f);
    }

    public static Vector3 Step(Vector3 at, float yaw, float pitch, Vector2 move, bool rise, bool sink, bool fast, float dt) =>
        at + Way(yaw, pitch, move, rise, sink) * ((fast ? Fast : Speed) * dt);

    public static float Plain(bool fast) => fast ? Fast : Speed;

    public static float Most(bool fast, float landAhead, float overSea)
    {
        float plain = Plain(fast);
        float open = Mathf.InverseLerp(LowOver, HighOver, overSea);
        float byLand = landAhead / ClearAhead;
        return Mathf.Max(plain, Mathf.Min(Mathf.Lerp(plain, Top, open), byLand));
    }

    public static float Wanted(float held, bool fast, float landAhead, float overSea)
    {
        float plain = Plain(fast);
        float k = Mathf.Clamp01(held / Builds);
        return Mathf.Lerp(plain, Most(fast, landAhead, overSea), k * k);
    }

    public static float Eased(float now, float wanted, float dt) =>
        wanted >= now ? wanted : Mathf.Lerp(now, wanted, 1f - Mathf.Exp(-dt / Eases));

    public static float LandAhead(Func<Vector2, float> height, Vector2 at, Vector2 heading, float far)
    {
        if (height(at) > Shallow) return 0f;
        if (heading.sqrMagnitude < 1e-6f) return far;
        heading.Normalize();
        for (float d = AheadStep; d <= far; d += AheadStep)
            if (height(at + heading * d) > Shallow) return d;
        return far;
    }

    public static float Wind(float speed) => Mathf.Clamp01(speed / Top);
}
