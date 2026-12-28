using System.Collections.Generic;
using UnityEngine;

// How a body goes up and down a ladder with no button for it (D7), as plain rules over the ladders near it (ClimbLine): walking into one from before its foot takes it, and so does walking off the floor at its head, which turns one round on to it and goes on down until one stops; on it, the way one walks and the way one looks say up or down (looking down turns forward to down); it is climbed with one hand full, slower, and not with two; at the head and the foot one steps off on to the floor there; a jump lets go, a second thing taken lets go, and one falls. A rope over a gap (ClimbLine.Over) is taken from either end by walking out under it, with both hands empty; forward goes the way one set out, back goes back, however one looks. A ship's ladder is climbed by the same rules in the ship's own frame (ShipClimb.Line).
public sealed class LadderWalk
{
    public const float TakenWithin = 0.62f, Beside = 0.12f, Toward = 0.5f, Within = 0.55f, HeadReach = 0.75f, LooksDown = 32f, Starts = 0.3f, Pushes = 0.1f, AgainAfter = 0.35f, EndReach = 0.9f, OverPace = 0.62f;

    public enum Left { No, AtHead, AtFoot, LetGo }

    float since = AgainAfter;
    bool cameOffTheFloor, setOutFromHead;

    public LadderPace pace = new();

    public ClimbLine On { get; private set; }
    public bool Climbing { get; private set; }
    public float At { get; private set; }

    public Vector3 Feet => On.FeetAt(At);
    public Vector3 Faces => On.over && setOutFromHead ? -On.faces : On.faces;

    public static bool CanHold(int handsFull) => handsFull < 2;

    public bool Takes(IReadOnlyList<ClimbLine> near, Vector3 feet, Vector3 step, int handsFull, float dt)
    {
        since += dt;
        var way = new Vector3(step.x, 0f, step.z);
        if (Climbing || since < AgainAfter || !CanHold(handsFull) || way.sqrMagnitude < 1e-8f) return false;
        way = way.normalized;
        float best = float.MaxValue;
        foreach (var l in near)
        {
            if (l.over)
            {
                if (handsFull > 0 || !MetAtAnEnd(l, feet, way, out float off, out bool head) || off >= best) continue;
                (best, On, At, cameOffTheFloor, setOutFromHead) = (off, l, head ? l.Length : 0f, false, head);
                continue;
            }
            bool fromFoot = Met(l, feet, way, out float gap, out float t);
            if (!fromFoot && !MetAtHead(l, feet, way, out gap)) continue;
            if (gap >= best) continue;
            best = gap;
            On = l;
            At = fromFoot ? t : l.Length;
            cameOffTheFloor = !fromFoot;
        }
        Climbing = best < float.MaxValue;
        return Climbing;
    }

    static bool MetAtAnEnd(ClimbLine l, Vector3 feet, Vector3 way, out float gap, out bool head)
    {
        head = (feet - l.past).sqrMagnitude < (feet - l.before).sqrMagnitude;
        var to = (head ? l.past : l.before) - feet;
        float rise = Mathf.Abs(to.y);
        to.y = 0f;
        gap = to.magnitude;
        return rise < Within && gap < EndReach && Vector3.Dot(way, head ? -l.faces : l.faces) > Toward;
    }

    static bool Met(ClimbLine l, Vector3 feet, Vector3 way, out float gap, out float t)
    {
        t = l.LevelWith(feet);
        var to = l.On(t) - feet;
        to.y = 0f;
        gap = to.magnitude;
        if (feet.y < l.foot.y - 1f && feet.y < l.before.y - 0.2f || feet.y > l.head.y - Within) return false;
        float side = Mathf.Abs(Vector3.Dot(to, l.Side));
        return gap < TakenWithin && side < l.wide * 0.5f + Beside && Vector3.Dot(to, l.faces) > -0.05f && Vector3.Dot(way, l.faces) > Toward;
    }

    static bool MetAtHead(ClimbLine l, Vector3 feet, Vector3 way, out float gap)
    {
        var to = l.head - feet;
        float rise = Mathf.Abs(to.y);
        to.y = 0f;
        gap = to.magnitude;
        return rise < Within && gap < HeadReach && Mathf.Abs(Vector3.Dot(to, l.Side)) < l.wide * 0.5f + Beside && Vector3.Dot(to, l.faces) < 0.1f && Vector3.Dot(way, l.faces) < -Toward;
    }

    public static float Goes(float forward, float pitch) => Mathf.Abs(forward) < Pushes ? 0f : pitch > LooksDown ? -forward : forward;

    public static float Pace(LadderPace p, float goes, bool laden, float at)
    {
        float pace = laden ? p.upLaden : p.up;
        if (goes < 0f) pace *= p.downTimesAsFast;
        return p.pullsAtEachRung <= 0f ? pace : pace * (1f - p.pullsAtEachRung * Mathf.Cos(at / ClimbLine.Rung * 2f * Mathf.PI));
    }

    public void TakesHold(ClimbLine line, float at, bool offTheFloor)
    {
        On = line;
        At = Mathf.Clamp(at, 0f, line.Length);
        cameOffTheFloor = offTheFloor;
        Climbing = true;
    }

    public Left Climbs(float forward, float pitch, int handsFull, bool jumps, float dt)
    {
        if (!Climbing) return Left.No;
        if (jumps || !CanHold(handsFull) || On.over && handsFull > 0) return Off(Left.LetGo);
        if (On.over) return GoesOver(forward, dt);
        cameOffTheFloor &= Mathf.Abs(forward) >= Pushes;
        float goes = cameOffTheFloor ? -Mathf.Abs(forward) : Goes(forward, pitch);
        At += goes * Pace(pace, goes, handsFull > 0, At) * dt;
        if (goes > 0f && At >= On.Length && !On.EndsOnItsRungs) return Off(Left.AtHead);
        if (goes < 0f && (At <= 0f || Feet.y <= On.before.y && At < On.Length * 0.5f)) return Off(Left.AtFoot);
        At = Mathf.Clamp(At, 0f, On.Length);
        return Left.No;
    }

    Left GoesOver(float forward, float dt)
    {
        float goes = Mathf.Abs(forward) < Pushes ? 0f : setOutFromHead ? -forward : forward;
        At += goes * OverPace * Pace(pace, 1f, false, At) * dt;
        if (goes > 0f && At >= On.Length) return Off(Left.AtHead);
        if (goes < 0f && At <= 0f) return Off(Left.AtFoot);
        At = Mathf.Clamp(At, 0f, On.Length);
        return Left.No;
    }

    Left Off(Left how)
    {
        Climbing = false;
        since = 0f;
        At = Mathf.Clamp(At, 0f, On.Length);
        return how;
    }

    public Vector3 Onto(Left how) => how switch
    {
        Left.AtHead => On.past,
        Left.AtFoot => On.before,
        _ => Feet,
    };
}
