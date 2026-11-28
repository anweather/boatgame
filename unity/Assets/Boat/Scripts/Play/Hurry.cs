using System;
using UnityEngine;

// Hurrying a passage (B131): when every player aboard is sitting, the whole game eases up to Top times as fast; anyone standing or leaving, or a reason the crew must act (a warning sign, land ahead, the hull touching, tipping, water coming aboard), drops it back to once over a second, and a reason holds it there until the crew stands and sits again; dawn and dusk pass without a stop (C67, the owner's answer "No stops at dawn and dusk": the light's turning is no reason at all; LightTurns only counts the dawns and dusks a passage passes, core/World/Passage). Frames that each carry more than a quarter second of the world for half a second of real time (a machine that cannot keep up, so the waves would jump) ease the top down by half a step, to twice as fast at the least, until the crew stands (B195). How it shows (B176): from the game's multiplier alone, the wake and the wind lines stretch and every sound lifts a little in pitch. The bodies do not race (B220): a body seated on a hurried boat moves at the plain pace, what its hands work (an oar's stroke, a line hauled hand over hand) shown falling behind the hurried world by all but a share of it, and caught up again over half a second once the hurry ends. Pure arithmetic, built and tested in the core; Hurrying finds the reasons in play.
public sealed class Hurry
{
    public enum Why { None, Standing, Left, Warning, Land, Touched, Tipped, Water }

    public const float Top = 4f, Rises = 4f, Falls = 1f;
    public const float FrameCarries = 0.25f, SlowFor = 0.5f, EasesBy = 0.5f, Least = 2f;
    public const float TipsAt = 20f, WaterAt = 0.02f, Shallow = -2f, AheadLeast = 150f, AheadFor = 60f, AheadStep = 10f;
    public const float Dawn = 6f, Dusk = 18f;
    public const float StretchBy = 0.5f, LiftBy = 0.04f, MostLift = 1.25f;
    public const float CatchesUp = CrewSums.CatchesUp;

    public float Times { get; private set; } = 1f;
    public Why Stopped { get; private set; }
    public bool Held { get; private set; }
    public float Most { get; private set; } = Top;
    public bool Hurrying => Times > 1f;

    float slow;

    public bool Step(int players, int aboard, int seated, Why reason, float realSeconds)
    {
        bool all = players > 0 && aboard >= players && seated >= players;
        float was = Times;
        float to = 1f;
        if (!all)
        {
            if (Times > 1f) Stopped = aboard < players ? Why.Left : Why.Standing;
            Held = false;
            Most = Top;
            slow = 0f;
        }
        else if (StopsFor(reason))
        {
            if (Times > 1f && !Held) Stopped = reason;
            Held = true;
        }
        else if (!Held)
        {
            EaseForTheFrame(realSeconds);
            to = Most;
        }
        float by = (Top - 1f) * realSeconds / (to > Times ? Rises : Falls);
        Times = to > Times ? Mathf.Min(to, Times + by) : Mathf.Max(to, Times - by);
        return was > 1f && Times <= 1f;
    }

    void EaseForTheFrame(float realSeconds)
    {
        if (Times <= 1f || realSeconds * Times <= FrameCarries)
        {
            slow = 0f;
            return;
        }
        slow += realSeconds;
        if (slow < SlowFor) return;
        Most = Mathf.Max(Least, Mathf.Min(Most, Times) - EasesBy);
        slow = 0f;
    }

    public static bool StopsFor(Why reason) => reason != Why.None;

    public static float Ahead(float speed) => AheadLeast + speed * AheadFor;

    public static bool LandAhead(Func<Vector2, float> height, Vector2 at, Vector2 heading, float speed)
    {
        if (heading.sqrMagnitude < 1e-6f) return false;
        heading.Normalize();
        float far = Ahead(speed);
        for (float d = 0f; d <= far; d += AheadStep)
            if (height(at + heading * d) > Shallow) return true;
        return false;
    }

    public static bool Tipped(float angle) => angle > TipsAt;

    public static float Stretch(float times) => 1f + Mathf.Max(0f, times - 1f) * StretchBy;

    public static float Lift(float times) => Mathf.Min(MostLift, 1f + Mathf.Max(0f, times - 1f) * LiftBy);

    public static float BodyPace(float times) => CrewSums.BodyPace(times);

    public static float Behind(float behind, float step, float cycle, float times, float realSeconds) => CrewSums.Behind(behind, step, cycle, times, realSeconds);

    public static bool LightTurns(float hourWas, float hour)
    {
        if (hourWas < 0f) return false;
        return Crosses(hourWas, hour, Dawn) || Crosses(hourWas, hour, Dusk);
    }

    static bool Crosses(float from, float to, float mark)
    {
        if (to >= from) return from < mark && to >= mark;
        return from < mark || to >= mark;
    }
}
