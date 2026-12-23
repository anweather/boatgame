using UnityEngine;

// One's own body pushed and knocked over (KnockedDown says for how long, and who helps): a push staggers one over the ground and wears off, a knock lays one down where one stands, looking up. Being down is lying, as at rest; getting up is standing up.
public static class OwnFall
{
    public static void Pushed(BodyState s, Vector3 push, double now)
    {
        push.y = 0f;
        s.stagger += push;
        s.staggeredAt = now;
    }

    public static Vector3 Staggers(BodyState s, double now, float dt)
    {
        if (SailorDeeds.StaggerForgotten(now, s.staggeredAt)) s.stagger = Vector3.zero;
        var by = s.stagger;
        s.stagger = PlayerBlows.Eased(s.stagger, dt);
        return by;
    }

    public static void Lies(BodyState s)
    {
        s.bodyYaw = s.yaw;
        s.pitch = Mathf.Min(s.pitch, Rest.LieLooks);
        s.pose = Rest.Pose.Lying;
        s.onEdge = false;
        s.restingAt = -1;
    }
}
