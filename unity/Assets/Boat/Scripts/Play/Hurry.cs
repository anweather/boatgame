using System;
using UnityEngine;

// Hurrying a passage (B131): when every player aboard is sitting, the whole game eases up to Top times as fast; anyone standing or leaving, or a reason the crew must act (a warning sign, land ahead, the hull touching, tipping, water coming aboard, dawn or dusk), drops it back to once over a second, and a reason holds it there until the crew stands and sits again. How it shows (B176): from the game's multiplier alone, the wake and the wind lines stretch and every sound lifts a little in pitch. Pure arithmetic, built and tested in the core; Hurrying finds the reasons in play.
public sealed class Hurry
{
    public enum Why { None, Standing, Left, Warning, Land, Touched, Tipped, Water, Light }

    public const float Top = 4f, Rises = 4f, Falls = 1f;
    public const float TipsAt = 20f, WaterAt = 0.02f, Shallow = -2f, AheadLeast = 150f, AheadFor = 60f, AheadStep = 10f;
    public const float Dawn = 6f, Dusk = 18f;
    public const float StretchBy = 0.5f, LiftBy = 0.04f, MostLift = 1.25f;

    public float Times { get; private set; } = 1f;
    public Why Stopped { get; private set; }
    public bool Held { get; private set; }
    public bool Hurrying => Times > 1f;

    public bool Step(int players, int aboard, int seated, Why reason, float realSeconds)
    {
        bool all = players > 0 && aboard >= players && seated >= players;
        float was = Times;
        float to = 1f;
        if (!all)
        {
            if (Times > 1f) Stopped = aboard < players ? Why.Left : Why.Standing;
            Held = false;
        }
        else if (reason != Why.None)
        {
            if (Times > 1f && !Held) Stopped = reason;
            Held = true;
        }
        else if (!Held) to = Top;
        float by = (Top - 1f) * realSeconds / (to > Times ? Rises : Falls);
        Times = to > Times ? Mathf.Min(to, Times + by) : Mathf.Max(to, Times - by);
        return was > 1f && Times <= 1f;
    }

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
