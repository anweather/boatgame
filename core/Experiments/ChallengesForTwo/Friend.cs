using UnityEngine;

// The friend who plays when nobody sits at the other keys: how slow to answer and how often wrong, fixed by a seed so that a run can be run again.
public sealed class Friend
{
    public readonly float slow, wrong;
    readonly int seed;
    int heard, hears;
    float since;

    public Friend(int seed)
    {
        this.seed = seed;
        slow = 0.15f + 0.4f * Share(seed, 1);
        wrong = 0.05f + 0.25f * Share(seed, 2);
    }

    public static float Share(int a, int b)
    {
        float v = Mathf.Sin(a * 12.9898f + b * 78.233f + 3.1f) * 437.5453f;
        return v - Mathf.Floor(v);
    }

    public bool Wrong(int time) => Share(seed + 7, time + 11) < wrong;

    public float Own(int which) => Share(seed + 31, which + 5);

    public int Hears(int said, float dt)
    {
        if (said != hears)
        {
            hears = said;
            since = 0f;
        }
        since += dt;
        if (since >= slow) heard = hears;
        return heard;
    }

    public static void Looks(ref Wish w, Body b, Vector3 at)
    {
        Vector3 d = at - b.Eyes;
        float flat = Mathf.Sqrt(d.x * d.x + d.z * d.z);
        if (flat > 0.15f) w.turn = Turn(b.yaw, Mathf.Atan2(d.x, d.z));
        w.look = Mathf.Clamp(Mathf.Atan2(d.y, Mathf.Max(0.3f, flat)) - b.pitch, -2f * Challenge.Tick, 2f * Challenge.Tick);
    }

    public static float Turn(float from, float to)
    {
        float d = Mathf.Repeat(to - from + Mathf.PI, Mathf.PI * 2f) - Mathf.PI;
        return Mathf.Clamp(d, -5f * Challenge.Tick, 5f * Challenge.Tick);
    }

    public static bool Goes(ref Wish w, Body b, Vector3 to, float near, float most = 1f)
    {
        Vector3 d = to - b.at;
        d.y = 0f;
        float m = d.magnitude;
        if (m < near) return true;
        d = d / m * Mathf.Min(most, 0.25f + m);
        w.ahead = Mathf.Clamp(Vector3.Dot(d, b.Ahead), -1f, 1f);
        w.aside = Mathf.Clamp(Vector3.Dot(d, b.Aside), -1f, 1f);
        return false;
    }

    public static bool Walks(ref Wish w, Body b, Vector3 to, float near, float most = 1f)
    {
        bool there = Goes(ref w, b, to, near, most);
        if (!there) Looks(ref w, b, new Vector3(to.x, b.Eyes.y - 0.2f, to.z));
        return there;
    }
}
