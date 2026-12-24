using UnityEngine;

// One's own body going in head first: where the water is deep enough for it (DeepEnough), the leap out and up (Begins), the fall till the eyes are wet (Falls) and the glide under till the water has stopped one or the bed turns one up (Glides), the look going where the body goes. The water's height and the ground's are handed in.
public static class OwnDive
{
    public const float Deep = 1.5f, From = 1f, To = 3f, Every = 0.5f, Turns = 160f, HighestLook = -30f, LowestLook = 80f, Slow = 0.9f, OverTheBed = 1.1f;

    public enum Now { Goes, Lands, Swims }

    public static bool DeepEnough(System.Func<float, float> depthAhead)
    {
        for (float d = From; d <= To + 0.01f; d += Every)
            if (depthAhead(d) < Deep) return false;
        return true;
    }

    public static bool OffLand(BodyNumbers n, float pitch, bool goes) => n.divesLookingDown > 0f && goes && pitch >= n.divesLookingDown;

    public static void Begins(BodyNumbers n, BodyState s, Vector3 push, Vector3 outward)
    {
        s.diving = true;
        s.diveWet = false;
        s.rise = 0f;
        s.diveLook = s.pitch;
        s.diveSpeed = SailorSums.DiveSpeed(push, outward, n.diveOut, n.diveUp);
    }

    static float Highest(BodyNumbers n, BodyState s) => n.diveKeepsLook <= 0f || s.diveWet ? HighestLook : Mathf.Lerp(HighestLook, Mathf.Clamp(s.diveLook, HighestLook, LowestLook), n.diveKeepsLook);

    public static bool Falls(BodyNumbers n, BodyState s, float water, float dt)
    {
        bool wetNow = false;
        if (!s.diveWet)
        {
            s.diveSpeed += Vector3.down * (n.fallsBy * dt);
            wetNow = s.diveWet = s.at.y + n.eyesHigh <= water;
        }
        else s.diveSpeed *= Mathf.Exp(-dt * n.waterStops);
        s.at += s.diveSpeed * dt;
        return wetNow;
    }

    public static Now Glides(BodyNumbers n, BodyState s, float water, float ground, float dt)
    {
        if (!s.diveWet && ground > water && s.at.y <= ground)
        {
            s.diving = s.swimming = s.inAir = false;
            s.at.y = ground;
            s.rise = 0f;
            s.fly = Vector3.zero;
            return Now.Lands;
        }
        if (s.at.y < ground + 0.2f - n.eyesHigh + 0.9f)
        {
            s.at.y = ground + OverTheBed - n.eyesHigh;
            s.diveSpeed.y = Mathf.Max(s.diveSpeed.y, 0f);
        }
        float going = Mathf.Atan2(-s.diveSpeed.y, new Vector2(s.diveSpeed.x, s.diveSpeed.z).magnitude) * Mathf.Rad2Deg;
        s.pitch = Mathf.MoveTowards(s.pitch, Mathf.Clamp(going, Highest(n, s), LowestLook), Turns * dt);
        s.swimming = true;
        s.floatAt = water;
        s.under = Mathf.Max(0f, water + n.headAboveWater - (s.at.y + n.eyesHigh));
        if (!s.diveWet || s.diveSpeed.magnitude >= Slow) return Now.Goes;
        s.diving = false;
        return Now.Swims;
    }
}
