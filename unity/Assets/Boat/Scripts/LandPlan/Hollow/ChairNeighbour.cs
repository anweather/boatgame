// Whoever of the hollow brings the old one home when the Light is over and the crew has gone or stands idle (brief 373): somebody of the first street comes along it, gives an arm, takes the chair, walks them back to the quay at an old one's pace and goes in at their own door; they stand aside for anybody of the crew who does it. So the day ends right whatever the crew did, and nobody sees an old one put back by nothing.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class ChairNeighbour
{
    public enum Doing { Away, Comes, Fetches, Brings, Leaves }

    public const int Told = 7;
    public const float After = 45f, Near = 7f, Strolls = 1.25f, Stops = 1.3f, OffTheStreet = 9f, SetsShort = 0.25f, GivesUp = 200f;

    public static readonly Vector2[] Street = { new(-46f, 32.6f), new(-35f, 30f), new(-28.2f, 28.4f), new(-19f, 26.5f), new(-11f, 24f), new(-4f, 22.4f), new(6f, 20.6f), new(15f, 20.6f), new(22.6f, 20.4f) };

    public Doing doing;
    public Vector2 at = Street[0];
    public float yaw = 1.9f, high = HollowPlan.Quay, idle, busy;

    public bool here => doing != Doing.Away;

    public ChairOne One => new() { who = ChairKeeping.Neighbour, at = new Vector3(at.x, high, at.y), yaw = yaw };

    public void Tell(Action<int> i, Action<float> n)
    {
        i((int)doing);
        foreach (float v in new[] { at.x, at.y, yaw, high, idle, busy }) n(v);
    }

    public void Read(Func<int> i, Func<float> n)
    {
        doing = (Doing)Mathf.Clamp(i(), 0, (int)Doing.Leaves);
        at = new Vector2(n(), n());
        (yaw, high, idle, busy) = (n(), n(), n(), n());
    }

    public static float Along(Vector2 p, out Vector2 on)
    {
        float best = float.MaxValue, along = 0f, gone = 0f;
        on = Street[0];
        for (int k = 1; k < Street.Length; k++)
        {
            Vector2 a = Street[k - 1], b = Street[k] - a;
            float u = Mathf.Clamp01(Vector2.Dot(p - a, b) / b.sqrMagnitude), long_ = b.magnitude, off = (a + b * u - p).sqrMagnitude;
            if (off < best) (best, along, on) = (off, gone + u * long_, a + b * u);
            gone += long_;
        }
        return along;
    }

    static Vector2 At(float along)
    {
        for (int k = 1; k < Street.Length; k++)
        {
            float long_ = (Street[k] - Street[k - 1]).magnitude;
            if (along <= long_) return Vector2.Lerp(Street[k - 1], Street[k], along / long_);
            along -= long_;
        }
        return Street[^1];
    }

    bool Goes(float dt, Vector2 to, float pace, float near)
    {
        float mine = Along(at, out var on), theirs = Along(to, out var end);
        var next = (to - at).magnitude < 3f || Mathf.Abs(theirs - mine) < 1.2f ? to : (at - on).magnitude > 1f ? on : At(mine + Mathf.Clamp(theirs - mine, -1.5f, 1.5f));
        var way = next - at;
        float far = way.magnitude;
        if (far > 1e-3f)
        {
            float go = Mathf.Min(next == to ? Mathf.Max(0f, far - near) : far, pace * dt);
            at += way / far * go;
            yaw += HollowChair.Turn(yaw, Mathf.Atan2(way.x, way.y)) * Mathf.Min(1f, dt * 6f);
        }
        return (to - at).magnitude <= near + 0.02f;
    }

    static bool Busy(ChairKeeping k, List<ChairOne> crew)
    {
        if (k.sitter != ChairKeeping.Nobody || k.bearer >= 0 || k.other >= 0) return true;
        foreach (var o in crew)
            if (o.sits ? false : k.chair.holds && k.sleeve == o.who) return true;
        return false;
    }

    public void Step(ChairKeeping k, float dt, float seconds, List<ChairOne> crew)
    {
        bool late = seconds > HollowChair.Before + HollowChair.Lasts, wanted = late && !k.Home, theirs = Busy(k, crew);
        idle = wanted && !theirs ? idle + dt : 0f;
        busy = here ? busy + dt : 0f;
        var chair = new Vector2(k.chair.x, k.chair.z);
        Along(chair, out var on);
        if (doing == Doing.Away)
        {
            if (idle < After || (chair - on).magnitude > OffTheStreet) return;
            (doing, at, high, busy) = (Doing.Comes, Street[0], HollowPlan.Quay, 0f);
        }
        high = k.ground(new Vector3(at.x, high, at.y)) ?? high;
        if (doing != Doing.Leaves && (theirs || !late || busy > GivesUp && k.bearer != ChairKeeping.Neighbour)) Lets(k);
        else if (doing == Doing.Comes) Comes(k, dt, chair);
        else if (doing == Doing.Fetches) Fetches(k, dt, chair);
        else if (doing == Doing.Brings) Brings(k, dt);
        else if (Goes(dt, Street[0], Strolls, 0.1f)) doing = Doing.Away;
    }

    void Lets(ChairKeeping k)
    {
        bool held = k.chair.holds && k.sleeve >= 0;
        k.Opens(ChairKeeping.Neighbour);
        k.chair.holds = held;
        if (held) k.chair.moved = false;
        doing = Doing.Leaves;
        idle = 0f;
    }

    void Comes(ChairKeeping k, float dt, Vector2 chair)
    {
        var old = new Vector2(k.chair.oldX, k.chair.oldZ);
        if (!Goes(dt, old, Strolls, Stops)) return;
        yaw = Mathf.Atan2(old.x - at.x, old.y - at.y);
        var c = k.chair.old;
        if (c == ChairOld.Stands || k.Closes(One) == ChairHand.Arm) doing = Doing.Fetches;
    }

    void Fetches(ChairKeeping k, float dt, Vector2 chair)
    {
        if (k.chair.old == ChairOld.Rises) return;
        if (k.chair.old != ChairOld.Stands)
        {
            doing = Doing.Comes;
            return;
        }
        if (!Goes(dt, chair, Strolls, Stops)) return;
        yaw = Mathf.Atan2(chair.x - at.x, chair.y - at.y);
        if (k.Closes(One) == ChairHand.Chair) doing = Doing.Brings;
    }

    void Brings(ChairKeeping k, float dt)
    {
        if (k.bearer != ChairKeeping.Neighbour)
        {
            doing = Doing.Leaves;
            return;
        }
        if (!k.chair.holds)
        {
            var old = new Vector2(k.chair.oldX, k.chair.oldZ);
            Goes(dt, old, HollowChair.CarryPace, 0.9f);
            return;
        }
        var quay = new Vector2(ChairKeeping.QuayX, ChairKeeping.QuayZ);
        if (!Goes(dt, quay, HollowChair.CarryPace, HollowChair.SetsAhead + SetsShort)) return;
        k.SetHome();
        doing = Doing.Leaves;
    }
}
