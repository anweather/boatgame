using System;
using UnityEngine;

// Hurrying a passage (B131): when every player aboard is sitting, the whole game eases up to Top times as fast; anyone standing or leaving, or a reason the crew must act (a warning sign, land ahead, the hull touching, tipping, water coming aboard), drops it back to once over a second, and a reason holds it there until the crew stands and sits again; dawn and dusk pass without a stop (C67, the owner's answer "No stops at dawn and dusk": Light is no reason a hurry stops for). Only real dangers stop it (C70, the owner's answer "Only real dangers"): a storm coming on, land or shoals close ahead, drifting ice, the ice wall or a whirlpool's pull ahead (Ice, Wall, Whirlpool, B496: DangerAhead, the land's own look ahead), a cast iceberg or rogue wave ahead (Ice, Rogue, R46: the sea's list, SeaDangers), another boat close, the hull touching, tipping (past TipsAt on a raft's awash deck, TipsAtHull in a hull with sides: where a deck begins to slide one off, C72), water coming aboard (WaterTroubles: a fiftieth of what the hull holds before she floats awash, a fifth of the tenth her crew keeps her under when bailing, and at least WaterAt; B351: before, WaterAt alone, a bucket or two for the ship), something breaking aboard; an ordinary weather's sign, a change of wind or the light's turning is told and passes (Tell: each once as it begins while hurried, from where it stood when the hurry began; the hour jumping more than LightStepMost at once, a crew machine's clock catching the host's, tells nothing; C72). Its top on open sea is OpenSea (C70: "8x on open sea", no land within OpenFrom nor a boat within BoatSlows), easing to Top within NearFrom of land or BoatSlows of a boat, and land within Ahead stops it; the caller gives each frame's top by TopFor, and a caller that gives none keeps Top as before. Frames that each carry more than a quarter second of the world for half a second of real time (a machine that cannot keep up, so the waves would jump) ease the top down by half a step, to twice as fast at the least (B195); ComesBackAfter seconds of frames that would carry no more than a quarter second at half a step more bring it back up that half step (C72: a burst of long frames as an island is raised no longer holds it down for the rest of the passage, while a machine that cannot keep up stays where it can). How it shows (B176): from the game's multiplier alone, the wake and the wind lines stretch and every sound lifts a little in pitch. The bodies do not race (B220): a body seated on a hurried boat moves at the plain pace, what its hands work (an oar's stroke, a line hauled hand over hand) shown falling behind the hurried world by all but a share of it, and caught up again over half a second once the hurry ends. Pure arithmetic, built and tested in the core; Hurrying finds the reasons in play.
public sealed class Hurry
{
    public enum Why { None, Standing, Left, Warning, Land, Touched, Tipped, Water, Light, Storm, Boat, Breaking, Sign, Wind, Ice, Wall, Whirlpool, Rogue, Adrift, Ashore }

    public const float Top = 4f, OpenSea = 8f, Rises = 4f, Falls = 1f;
    public const float OpenLeast = 2000f, OpenFor = 600f, NearLeast = 1000f, NearFor = 300f, BoatStops = 200f, BoatSlows = 1000f;
    public const int NearRays = 16;
    public const float NearStep = 50f, WindLevelTold = 1f, WindTurnTold = 45f, LightStepMost = 1f;
    public const float FrameCarries = 0.25f, SlowFor = 0.5f, EasesBy = 0.5f, Least = 2f, ComesBackAfter = 5f;
    public const float TipsAt = 20f, TipsAtHull = 30f, WaterAt = 0.02f, Shallow = -2f, AheadLeast = 150f, AheadFor = 60f, AheadStep = 10f;
    public const float Dawn = 6f, Dusk = 18f;
    public const float StretchBy = HurryStretch.By, LiftBy = 0.04f, MostLift = 1.25f;
    public const float CatchesUp = CrewSums.CatchesUp;

    public float Times { get; private set; } = 1f;
    public Why Stopped { get; private set; }
    public bool Held { get; private set; }
    public float Ceiling { get; private set; } = Top;
    public float Most => Mathf.Min(eased, Ceiling);
    public bool Hurrying => Times > 1f;

    float slow, fits, eased = OpenSea, reached = Top;
    bool signTold;
    float levelTold = float.NaN, fromTold, hourTold = -1f;

    public float LevelTold => levelTold;

    public float FromTold => fromTold;

    public Why Tell(bool hurried, bool sign, float level, float from, float hour)
    {
        if (!hurried || float.IsNaN(levelTold))
        {
            levelTold = hurried ? level : float.NaN;
            fromTold = from;
            hourTold = hurried ? hour : -1f;
            signTold = sign;
            return Why.None;
        }
        if (sign && !signTold)
        {
            signTold = true;
            return Why.Sign;
        }
        signTold = sign;
        bool light = Mathf.Repeat(hour - hourTold, 24f) <= LightStepMost && LightTurns(hourTold, hour);
        hourTold = hour;
        if (light) return Why.Light;
        if (!WindTurned(levelTold, fromTold, level, from)) return Why.None;
        levelTold = level;
        fromTold = from;
        return Why.Wind;
    }

    public bool Step(int players, int aboard, int seated, Why reason, float realSeconds) => Step(players, aboard, seated, reason, realSeconds, Top);

    public bool Step(int players, int aboard, int seated, Why reason, float realSeconds, float top)
    {
        Ceiling = Mathf.Clamp(top, 1f, OpenSea);
        bool all = players > 0 && aboard >= players && seated >= players;
        float was = Times;
        float to = 1f;
        if (!all)
        {
            if (Times > 1f) Stopped = aboard < players ? Why.Left : Why.Standing;
            Held = false;
            eased = OpenSea;
            reached = Top;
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
        reached = Mathf.Max(reached, Mathf.Max(to, Times));
        float by = (reached - 1f) * realSeconds / (to > Times ? Rises : Falls);
        Times = to > Times ? Mathf.Min(to, Times + by) : Mathf.Max(to, Times - by);
        return was > 1f && Times <= 1f;
    }

    void EaseForTheFrame(float realSeconds)
    {
        if (Times <= 1f || realSeconds * Times <= FrameCarries)
        {
            slow = 0f;
            ComeBack(realSeconds);
            return;
        }
        fits = 0f;
        slow += realSeconds;
        if (slow < SlowFor) return;
        eased = Mathf.Max(Least, Mathf.Min(Most, Times) - EasesBy);
        slow = 0f;
    }

    void ComeBack(float realSeconds)
    {
        if (Times <= 1f || eased >= OpenSea || realSeconds * (eased + EasesBy) > FrameCarries)
        {
            fits = 0f;
            return;
        }
        fits += realSeconds;
        if (fits < ComesBackAfter) return;
        eased = Mathf.Min(OpenSea, eased + EasesBy);
        fits = 0f;
    }

    public static bool StopsFor(Why reason) => reason != Why.None && !Told(reason);

    public static bool Told(Why reason) => reason == Why.Light || reason == Why.Sign || reason == Why.Wind;

    public static float OpenFrom(float speed) => OpenLeast + Mathf.Max(0f, speed) * OpenFor;

    public static float NearFrom(float speed) => NearLeast + Mathf.Max(0f, speed) * NearFor;

    public static float TopFor(float landNear, float boatNear, float speed)
    {
        if (boatNear < BoatSlows) return Top;
        float open = OpenFrom(speed), near = NearFrom(speed);
        if (landNear >= open) return OpenSea;
        if (landNear <= near) return Top;
        return Mathf.Lerp(Top, OpenSea, (landNear - near) / (open - near));
    }

    public static bool BoatClose(float boatNear) => boatNear < BoatStops;

    public static float LandNear(Func<Vector2, float> height, Vector2 at, float far)
    {
        float nearest = float.PositiveInfinity;
        for (int k = 0; k < NearRays; k++)
        {
            float a = k * 2f * Mathf.PI / NearRays;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            for (float d = 0f; d <= Mathf.Min(far, nearest); d += NearStep)
                if (height(at + way * d) > Shallow)
                {
                    nearest = Mathf.Min(nearest, d);
                    break;
                }
        }
        return nearest;
    }

    public static bool WindTurned(float levelWas, float fromWas, float level, float from) =>
        Mathf.Abs(level - levelWas) >= WindLevelTold || Mathf.Abs(Mathf.DeltaAngle(fromWas, from)) >= WindTurnTold;

    public static float Ahead(float speed) => AheadLeast + speed * AheadFor;

    public static double NextLook(double world, float every) => (System.Math.Floor(world / every + 1e-6) + 1.0) * every;

    public static bool LandAhead(Func<Vector2, float> height, Vector2 at, Vector2 heading, float speed) =>
        DangerAhead(p => height(p) > Shallow ? Why.Land : Why.None, at, heading, speed) == Why.Land;

    public static Why DangerAhead(Func<Vector2, Why> danger, Vector2 at, Vector2 heading, float speed)
    {
        if (heading.sqrMagnitude < 1e-6f) return Why.None;
        heading.Normalize();
        float far = Ahead(speed);
        for (float d = 0f; d <= far; d += AheadStep)
        {
            var why = danger(at + heading * d);
            if (why != Why.None) return why;
        }
        return Why.None;
    }

    public static bool Tipped(float angle, bool awash = true) => angle > (awash ? TipsAt : TipsAtHull);

    public const float WaterShare = 0.02f;

    public static float WaterTroubles(float hold) => Mathf.Max(WaterAt, hold * WaterShare);

    public static float Stretch(float times) => HurryStretch.Of(times);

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
