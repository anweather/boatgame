using UnityEngine;

// One's own body in the water: when it is deep enough to swim and when one stands again (Judges), and a step of swimming (Drifts, then each hull that pushes one off, Sinks, then what is overhead, Settles): carried by the water's own motion, afloat a moment behind the waves, down where one looks and swims, up again by oneself, and a breath that runs out. The water's height and depth, the hulls and the roof are handed in.
public static class OwnSwim
{
    public const float HullClear = 0.42f, Dived = 0.05f, RisesOut = 2.5f, Lost = 0.02f, RoofRoom = 0.4f;

    public enum Now { AsBefore, Swims, FellIn, Stands }

    public const float PastTheFace = 0.4f;

    public static bool Stops(BodyNumbers n, bool steepAhead, float groundPast, float water) => steepAhead && groundPast < water - n.swimsFromDeep;

    public static Now Judges(BodyNumbers n, BodyState s, float water, float ground, bool fresh, float dt)
    {
        bool was = s.swimming, aloft = SailorSums.Aloft(s.at.y, ground, water, n.headAboveWater, n.eyesHigh);
        s.settledWater = SailorSums.SettledWater(fresh, s.settledWater, water, dt, n.waterSettlesIn);
        s.swimming = SailorSums.Deep(water - ground, s.settledWater - ground, was, n.eyesHigh, n.swimsFromDeep, n.swimMargin) && (was || !aloft);
        bool fell = s.swimming && !was && s.inAir;
        if (fell)
        {
            s.under = SailorDeeds.UnderFromFall(s.rise);
            s.floatAt = water;
        }
        if (s.swimming) s.inAir = false;
        return s.swimming == was ? Now.AsBefore : fell ? Now.FellIn : was ? Now.Stands : Now.Swims;
    }

    public static void Drifts(BodyNumbers n, BodyState s, Vector3 flow, Vector3 steady, float dt) => s.at += SailorDeeds.Drifted(flow, steady, n.waterCarries, dt, s.under);

    public static void PushedOffBy(BodyState s, Vector3 off, float dt)
    {
        float gap = off.magnitude;
        if (gap >= HullClear) return;
        if (gap < Lost)
        {
            s.under += RisesOut * dt;
            return;
        }
        var push = SailorDeeds.PushedOff(off, gap, HullClear);
        s.at += SailorDeeds.Flat(push);
        if (push.y < 0f) s.under += -push.y;
    }

    public static float Sinks(BodyNumbers n, BodyState s, float pitch, float forward, float water, float depth, bool sinking, float held, float dt)
    {
        s.floatAt = SailorSums.Floated(s.floatAt, water, dt, n.swimCalm, n.headAboveWater);
        float down = SailorSums.SwimDown(pitch, forward, n.swimPace, s.under, s.breath, sinking, n.floatsUpBy, n.swimsDownAgainst), most = SailorSums.UnderAtMost(n.divesDeepest, depth);
        s.under = Mathf.Clamp(s.under + down * dt, 0f, most);
        if (held >= 0f)
        {
            s.under = Mathf.Clamp(held, 0f, most);
            s.breath = 1f;
        }
        return s.floatAt + n.headAboveWater - s.under;
    }

    public static void RoofAt(BodyState s, float over)
    {
        if (over < RoofRoom) s.under += SailorDeeds.RoofPush(over);
    }

    public static void Settles(BodyNumbers n, BodyState s, Vector3 step, float pitch, float forward, float dt)
    {
        s.breath = SailorSums.Breathed(s.breath, s.under, dt, n.breathLasts);
        if (s.under > 0f) s.at -= SailorDeeds.DivedBack(step, pitch, forward);
        s.at.y = SailorDeeds.SwimmingY(s.floatAt, n.headAboveWater, s.under, n.eyesHigh);
        s.stroke += SailorSums.Stroked(s.under, s.moving, dt);
    }

    public static void Eases(BodyNumbers n, BodyState s, bool changed, float dt)
    {
        if (n.waterEasesIn > 0f)
        {
            if (changed) s.eyesOff += s.eyeWas - s.at.y;
            s.eyesOff *= Mathf.Exp(-dt / n.waterEasesIn);
        }
        s.eyeWas = s.at.y;
    }

    public static void Dry(BodyState s, float water, float dt)
    {
        s.floatAt = water;
        s.under = 0f;
        s.breath = Mathf.Clamp01(s.breath + dt / 3f);
    }
}
