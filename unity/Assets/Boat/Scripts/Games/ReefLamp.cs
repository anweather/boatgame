// The lamp at thirty metres that is not ours. It goes along the wall by itself; when a bell has hung deep for a while it comes nearer, and pulls the bell's cord, once for each pull it last heard and never more than four; then it goes and stays over the deepest thing, and lights it. Who swims at it finds the dark, and sees it again farther off.
using UnityEngine;

public enum LampIs { Going, Comes, Pulls, Shows, Dark }

public sealed class ReefLamp
{
    public const int TooMany = 4;
    public const float Depth = 30f, Heeds = 24f, HeedsFor = 9f, ComesTo = 2.4f, GoesAt = 0.8f, Waits = 5f, PullEvery = 1.5f, Shy = 1.7f, DarkFor = 7f;

    public LampIs state;
    public Vector3 at = new Vector3(15f, -Depth, 2f);
    public float since, deep, light = 1f;
    public int pulls, heard = 3;
    public bool answered;

    static Vector3 Round(float now) => new Vector3(10f + 5f * Mathf.Sin(now * 0.061f), -Depth + 1.2f * Mathf.Sin(now * 0.13f), 2f + Mathf.Sin(now * 0.09f));

    void Turn(LampIs to)
    {
        state = to;
        since = 0f;
    }

    void Go(Vector3 to, float dt)
    {
        var way = to - at;
        float far = way.magnitude;
        at = far <= GoesAt * dt ? to : at + way * (GoesAt * dt / far);
    }

    public bool Step(float dt, float now, Vector3 bell, float rim, Vector3 thing, bool taken, float nearest)
    {
        since += dt;
        deep = rim > Heeds ? deep + dt : 0f;
        light = Mathf.MoveTowards(light, state == LampIs.Dark ? 0f : 1f, dt * 1.5f);
        if (state != LampIs.Dark && nearest < Shy) Turn(LampIs.Dark);
        switch (state)
        {
            case LampIs.Going:
                Go(Round(now), dt);
                if (deep > HeedsFor && !answered) Turn(LampIs.Comes);
                else if (deep > HeedsFor && answered && !taken) Turn(LampIs.Shows);
                return false;
            case LampIs.Comes:
                var beside = bell + new Vector3(ComesTo, 0.2f, 0.4f);
                Go(beside, dt);
                if (deep <= 0f) Turn(LampIs.Going);
                else if ((at - beside).magnitude < 0.3f && since > Waits)
                {
                    pulls = Mathf.Clamp(heard, 1, TooMany);
                    Turn(LampIs.Pulls);
                }
                return false;
            case LampIs.Pulls:
                if (since < PullEvery) return false;
                since = 0f;
                if (pulls-- > 0) return true;
                answered = true;
                Turn(LampIs.Shows);
                return false;
            case LampIs.Shows:
                Go(thing + new Vector3(0.6f, 2f, 0.9f), dt);
                if (taken || deep <= 0f && since > 20f) Turn(LampIs.Going);
                return false;
            default:
                if (since < DarkFor) return false;
                Turn(LampIs.Going);
                return false;
        }
    }
}
