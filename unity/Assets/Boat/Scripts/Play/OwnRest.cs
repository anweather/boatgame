using UnityEngine;

// One's own body sitting down, lying down and getting up (Rest has the poses and what each gives): what the rest key, a step or a jump makes of the pose (Settles, Rises), how far one can look round in it (Looks), and the eyes going down and back with it (Lowers). Whether there is an edge to sit on and room to lie is asked of whoever knows the place.
public static class OwnRest
{
    public const float LooksLevel = -5f;

    public static void LiesBack(BodyNumbers n, BodyState s)
    {
        float to = Mathf.Min(s.pitch, Rest.LieLooks);
        if (n.liesBackIn > 0f) s.tilts = to - s.pitch;
        else s.pitch = to;
    }

    public static void StandsUp(BodyNumbers n, BodyState s)
    {
        if (n.liesBackIn > 0f && s.pose == Rest.Pose.Lying) s.tilts = Mathf.Max(0f, LooksLevel - s.pitch);
        s.pose = Rest.Pose.Up;
        s.onEdge = false;
        s.restingAt = -1;
    }

    public static bool Rises(BodyNumbers n, BodyState s, bool jumps)
    {
        if (!jumps || s.pose == Rest.Pose.Up) return jumps;
        bool seated = Rest.Seated(s.pose);
        StandsUp(n, s);
        return !seated;
    }

    public static void Looks(BodyState s, Vector2 look)
    {
        s.yaw += look.x;
        if (s.pose == Rest.Pose.Lying || s.onEdge) s.yaw = Rest.Facing(s.yaw, s.bodyYaw);
        else s.bodyYaw = s.yaw;
        s.pitch = SailorDeeds.Pitched(s.pitch, look.y, s.pose == Rest.Pose.Lying);
    }

    public static bool Settles(BodyNumbers n, BodyState s, KnockedDown knocked, bool pressed, bool walking, bool running, bool free, bool canSit, System.Func<bool> sitsOnEdge, System.Func<bool> liesHere)
    {
        bool canLie = s.pose == Rest.Pose.Lying || pressed && s.pose == Rest.Pose.Sitting && liesHere();
        var next = knocked.Next(s.pose, pressed, walking, running, free, canSit, canLie);
        if (next == s.pose) return false;
        if (next == Rest.Pose.Sitting && !Rest.Seated(s.pose))
        {
            s.bodyYaw = s.yaw;
            s.onEdge = sitsOnEdge();
        }
        if (next == Rest.Pose.Lying) LiesBack(n, s);
        if (Rest.Seated(next)) s.pose = next;
        else StandsUp(n, s);
        s.pose = next;
        return true;
    }

    public static void Takes(BodyNumbers n, BodyState s, float facing, Rest.Pose pose, bool edge, int place)
    {
        s.bodyYaw = s.yaw = facing;
        s.pose = pose;
        s.onEdge = edge;
        s.restingAt = place;
        if (pose == Rest.Pose.Lying) LiesBack(n, s);
    }

    public static void Lowers(BodyNumbers n, BodyState s, float up, bool aboard, float lean, float dt, float swift = 1f)
    {
        float share = 1f - Mathf.Exp(-dt * swift / n.posesIn);
        s.restLowered = up - Rest.Eyes(s.pose, aboard, up);
        s.lowered = Mathf.Lerp(s.lowered, s.restLowered + lean, share);
        s.backBy = Mathf.Lerp(s.backBy, Rest.Back(s.pose), share);
        if (s.tilts == 0f || n.liesBackIn <= 0f) return;
        float by = Mathf.Abs(s.tilts) < 0.05f ? s.tilts : s.tilts * (1f - Mathf.Exp(-dt / n.liesBackIn));
        s.pitch += by;
        s.tilts -= by;
    }
}
