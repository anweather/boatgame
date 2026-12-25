using UnityEngine;

// One mate over the side (#1687) while the boat goes her own way (Paths), the last of it bent toward where the mate now is, as far as she has come back: they swim for her, or for what was thrown and hold on to it, and leave it when she lies quiet near them. Lost by the game's own rule (WashUpPlan), but that a hand on the float stops the count. A float on a line made fast aboard trails the boat, and the one holding it is hauled in when she goes slowly enough.
public enum Thrown { Nothing, Float, Line }

public struct Case
{
    public bool ship;
    public float wind, off, after, swims, reaches, line, grips, leavesFor, quietBelow;
    public By back;
    public Thrown thrown;
}

public struct Told
{
    public bool aboard, lost;
    public float seconds, heldAt, passed, apart;
}

public sealed class Fall
{
    public const float Dt = 0.1f, HaulsIn = 0.5f, HauledBelow = 1.5f, HeldBelow = 3f, GrabsBelow = 2f, LeavesNear = 12f, HandReach = 0.6f, SecondThrow = 30f, Throw = 25f;

    readonly Case c;
    readonly Vector2[] path;
    readonly float beside, climbs;
    Vector2 mate, floats;
    float adrift, heldAt = -1f, furthest, nearest, back;
    float passed = -1f, apart;
    bool left, thrown, holding, slipped;

    public Fall(Case c, Vector2[] path)
    {
        this.c = c;
        this.path = path;
        beside = Paths.Beside(c.ship);
        climbs = SailorDeeds.ClimbNeeds(!c.ship, 2.5f, 5f, c.wind);
    }

    Vector2 At(float t)
    {
        if (c.back != By.Lying) return Sailed(t);
        var course = path[1] / Paths.Every;
        return t <= c.after ? course * t : Sailed(t - c.after + 5f) + course * (c.after - 5f);
    }

    Vector2 Sailed(float t)
    {
        float at = Mathf.Max(t, 0f) / Paths.Every;
        int k = Mathf.Min((int)at, path.Length - 2);
        return path[k] + (path[k + 1] - path[k]) * (at - k);
    }

    float Back(float out_, float t)
    {
        if (c.back == By.Lying || t < c.after) return 0f;
        if (out_ > furthest) furthest = nearest = out_;
        nearest = Mathf.Min(nearest, out_);
        back = Mathf.Max(back, 1f - nearest / Mathf.Max(furthest, 1f));
        return back;
    }

    public Told Play()
    {
        for (float t = 0f; t < Paths.For; t += Dt)
        {
            float going = ((At(t + 0.5f) - At(t)) / 0.5f).magnitude;
            var boat = At(t) + mate * Back(At(t).magnitude, t);
            float gap = (boat - mate).magnitude;
            left |= gap > beside;
            apart = gap;
            if (passed < 0f && t > c.after + SecondThrow && gap <= Throw) passed = t;
            if (left && gap <= beside && going <= GrabsBelow) return new Told { aboard = true, seconds = t + climbs, heldAt = heldAt, passed = passed, apart = apart };
            if (c.thrown != Thrown.Nothing && !thrown && t >= c.after)
            {
                thrown = true;
                floats = boat + (mate - boat).normalized * Mathf.Min(gap, c.reaches);
            }
            if (thrown && c.thrown == Thrown.Line) Trails(boat, going);
            bool wantsBoat = !thrown || slipped || gap < LeavesNear || gap < c.leavesFor && going < c.quietBelow && c.thrown == Thrown.Float;
            if (wantsBoat && c.thrown == Thrown.Float) holding = false;
            if (holding) mate = floats;
            else Swims(wantsBoat ? boat : floats, !wantsBoat, t);
            adrift = holding ? 0f : WashUpPlan.Tick(adrift, true, WashUpPlan.FarFromAll((boat - mate).magnitude, false), Dt);
            if (WashUpPlan.IsLost(adrift)) return new Told { lost = true, seconds = t, heldAt = heldAt, passed = passed, apart = apart };
        }
        return new Told { seconds = Paths.For, heldAt = heldAt, passed = passed, apart = apart };
    }

    void Swims(Vector2 to, bool toFloat, float t)
    {
        var d = to - mate;
        float step = c.swims * (1f - WashUpPlan.Slowest * WashUpPlan.Weariness(adrift)) * Dt;
        if (toFloat && d.magnitude <= HandReach + step)
        {
            holding = true;
            if (heldAt < 0f) heldAt = t;
            return;
        }
        mate += d.normalized * Mathf.Min(step, d.magnitude);
    }

    void Trails(Vector2 boat, float going)
    {
        var d = floats - boat;
        float far = d.magnitude;
        bool taut = far > c.line;
        if (holding && taut && going > c.grips)
        {
            holding = false;
            slipped = true;
        }
        if (holding && going < HauledBelow) far -= HaulsIn * Dt;
        floats = boat + d.normalized * Mathf.Min(far, c.line);
    }
}
