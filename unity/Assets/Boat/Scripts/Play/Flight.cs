using System;
using UnityEngine;

// Flying about, a debug way of getting places (B243, B317): the move goes where you look, jump held rises, rest held sinks, the run goes faster; nothing is in the way, not the sea and not the land. High enough over the sea or the ground, whichever is under one (HighOver, 25 m), the longer the move is held the faster it goes, up to Top (B317, the user: "at least 3 to 5 times faster" over the open ocean; over land too since 24 December, the islands having grown), never so fast that ground that stands in the flight's own way (within ClearOf under it) is nearer than ClearAhead seconds, and easing back to the plain pace low down. The right hand boosts up to BoostBy times that pace, near land and low over the sea too, the view widening; the left brakes to a hover; the view banks a little into a turn (#1530, for fun). An island that is not raised yet is only its far shape, and that is hollow: over one the flight is carried up its slope (OverUnraised), never into it (#1762). Plain C#, built in the core.
public static class Flight
{
    public const float Speed = 12f, Fast = 60f;
    public const float Top = 360f, Builds = 6f, ClearAhead = 2.5f, LowOver = 3f, HighOver = 25f, Eases = 0.5f, Shallow = -2f, AheadStep = 20f;
    public const float BoostBy = 3f, Boosting = 0.05f, BrakeEases = 0.08f, HoverBelow = 0.25f, Widens = 8f, BankPer = 0.05f, BankMost = 6f, BankEases = 0.35f, ClearOf = 12f;

    public static Vector3 Way(float yaw, float pitch, Vector2 move, bool rise, bool sink)
    {
        var look = Quaternion.Euler(pitch, yaw, 0f);
        var way = look * new Vector3(move.x, 0f, move.y) + Vector3.up * ((rise ? 1f : 0f) - (sink ? 1f : 0f));
        return Vector3.ClampMagnitude(way, 1f);
    }

    public static Vector3 Step(Vector3 at, float yaw, float pitch, Vector2 move, bool rise, bool sink, bool fast, float dt) =>
        at + Way(yaw, pitch, move, rise, sink) * ((fast ? Fast : Speed) * dt);

    public static float Plain(bool fast) => fast ? Fast : Speed;

    public static float Most(bool fast, float landAhead, float over)
    {
        float plain = Plain(fast);
        float open = Mathf.InverseLerp(LowOver, HighOver, over);
        float byLand = landAhead / ClearAhead;
        return Mathf.Max(plain, Mathf.Min(Mathf.Lerp(plain, Top, open), byLand));
    }

    public static float Wanted(float held, bool fast, float landAhead, float over)
    {
        float plain = Plain(fast);
        float k = Mathf.Clamp01(held / Builds);
        return Mathf.Lerp(plain, Most(fast, landAhead, over), k * k);
    }

    public static float Eased(float now, float wanted, float dt) => Eased(now, wanted, dt, 0f);

    public static float Eased(float now, float wanted, float dt, float brake) =>
        wanted >= now ? wanted : Toward(now, wanted, dt, Mathf.Lerp(Eases, BrakeEases, Mathf.Clamp01(brake)));

    public static float Toward(float now, float wanted, float dt, float eases) => Mathf.Lerp(now, wanted, 1f - Mathf.Exp(-dt / eases));

    public static float Boosted(float pace, float boost) => pace * Mathf.Lerp(1f, BoostBy, Mathf.Clamp01(boost));

    public static float Braked(float pace, float brake) => pace * (1f - Mathf.Clamp01(brake));

    public static float Pace(float now, float held, bool fast, float landAhead, float over, float boost, float brake, float dt)
    {
        float wanted = Braked(Boosted(Wanted(held, fast, boost > Boosting ? float.MaxValue : landAhead, over), boost), brake);
        float next = Eased(now, wanted, dt, brake);
        return wanted <= 0f && next < HoverBelow ? 0f : next;
    }

    public static float Widen(float boost) => Widens * Mathf.Clamp01(boost);

    public static float Bank(float yawPerSecond) => Mathf.Clamp(-yawPerSecond * BankPer, -BankMost, BankMost);

    public static float Over(float at, float sea, float ground) => at - Mathf.Max(sea, ground);

    public static float OverEased(float now, float over, float dt) => over <= now ? over : Toward(now, over, dt, Eases);

    static bool InTheWay(float ground, float flies) => ground > Shallow && ground > flies - ClearOf;

    public static float LandAhead(Func<Vector2, float> height, Vector2 at, Vector2 heading, float far, float flies, float climbs)
    {
        if (InTheWay(height(at), flies)) return 0f;
        if (heading.sqrMagnitude < 1e-6f) return far;
        heading.Normalize();
        for (float d = AheadStep; d <= far; d += AheadStep)
            if (InTheWay(height(at + heading * d), flies + climbs * d)) return d;
        return far;
    }

    public const float OverBareLand = 4f, StepOver = 6f, ClimbsAtLeast = 120f;

    public static float ClearsUnraised(float ground) => ground > Shallow ? ground + OverBareLand : float.NegativeInfinity;

    public static Vector3 OverUnraised(Vector3 from, Vector3 to, Func<Vector2, float> clears, float dt)
    {
        var way = to - from;
        float climbs = Mathf.Max(ClimbsAtLeast * dt, way.magnitude), most = from.y + Mathf.Max(way.y, 0f) + climbs;
        int steps = Mathf.Max(1, Mathf.CeilToInt(new Vector2(way.x, way.z).magnitude / StepOver));
        var at = from;
        for (int k = 0; k <= steps; k++)
        {
            var next = k == 0 ? from : at + way / steps;
            next.y = Mathf.Max(next.y, clears(new Vector2(next.x, next.z)));
            if (next.y > most) return new Vector3(at.x, most, at.z);
            at = next;
        }
        return at;
    }

    public static float Wind(float speed) => Mathf.Clamp01(speed / Top);
}

public sealed class Alighting
{
    public bool Asked { get; private set; }
    public float Waited { get; private set; }

    public void Ask() => Asked = true;

    public void Over()
    {
        Asked = false;
        Waited = 0f;
    }

    public bool Comes(bool noLandYet, float dt)
    {
        if (!Asked) return false;
        if (!noLandYet) return true;
        Waited += dt;
        return false;
    }
}
