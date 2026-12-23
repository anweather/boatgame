using UnityEngine;

// A walk whose feet stay where they are put (K44): each foot's share of the stride, how long of it the foot is down, and from how far the body has gone along its trail, where each foot is on the ground and how high it is lifted. A foot down is at one place for the whole time the body passes over it; on the first and last step of a walk it goes from and to where the animal stands. Nothing is stepped: the same distance gives the same feet.
public sealed class Gait
{
    public float stride, down, lift;
    public float[] phase;
    public Vector2[] hip;

    public static readonly Gait LongNeck = new() { stride = 5.6f, down = 0.68f, lift = 0.9f, phase = new[] { 0f, 0.5f, 0.2f, 0.7f }, hip = new[] { new Vector2(-1.7f, -4f), new Vector2(1.7f, -4f), new Vector2(-1.6f, 4.8f), new Vector2(1.6f, 4.8f) } };

    public static readonly Gait RaptorTrot = new() { stride = 2f, down = 0.5f, lift = 0.24f, phase = new[] { 0f, 0.5f }, hip = new[] { new Vector2(-0.18f, 0.05f), new Vector2(0.18f, 0.05f) } };

    public static readonly Gait RaptorRush = new() { stride = 4.4f, down = 0.3f, lift = 0.4f, phase = new[] { 0f, 0.5f }, hip = new[] { new Vector2(-0.16f, 0.05f), new Vector2(0.16f, 0.05f) } };

    public struct Foot
    {
        public Vector2 at, heading;
        public float up;
        public bool down;
        public float sinceDown;
    }

    public const float Starts = 0.6f, Same = 0.03f;

    public Foot At(int foot, float gone, Trail trail, float turnOver)
    {
        var now = Going(foot, gone, trail, turnOver);
        float over = Mathf.Min(Starts * stride, trail.length * 0.5f), left = trail.length - gone;
        if (over <= 0f || gone >= over && left >= over) return now;
        bool first = gone < over;
        float t = Mathf.Clamp01((first ? gone : left) / over);
        var stands = Put(foot, first ? 0f : trail.length, trail, turnOver, out var way);
        float off = (Going(foot, first ? 0f : trail.length, trail, turnOver).at - stands).magnitude;
        if (off < Same) return now;
        float eased = Mathf.SmoothStep(0f, 1f, t);
        var lands = Going(foot, first ? over : trail.length - over, trail, turnOver);
        now.at = Vector2.Lerp(stands, lands.at, eased);
        now.heading = (way * (1f - eased) + lands.heading * eased).normalized;
        now.up = Mathf.Max(lands.up * eased, lift * 0.7f * Mathf.Sin(Mathf.PI * t) * Mathf.Clamp01(off / stride * 3f));
        now.down = false;
        return now;
    }

    Foot Going(int foot, float gone, Trail trail, float turnOver)
    {
        float u = gone / stride - phase[foot];
        int k = Mathf.FloorToInt(u);
        float f = u - k;
        float from = Mathf.Clamp((k + phase[foot] + down * 0.5f) * stride, 0f, trail.length), to = Mathf.Clamp((k + 1 + phase[foot] + down * 0.5f) * stride, 0f, trail.length);
        var a = Put(foot, from, trail, turnOver, out var wayA);
        if (f < down) return new Foot { at = a, heading = wayA, down = true, sinceDown = f * stride };
        var b = Put(foot, to, trail, turnOver, out var wayB);
        float t = (f - down) / (1f - down), eased = Mathf.SmoothStep(0f, 1f, t);
        return new Foot { at = Vector2.Lerp(a, b, eased), heading = (wayA * (1f - eased) + wayB * eased).normalized, up = lift * Mathf.Sin(Mathf.PI * t) * Mathf.Clamp01((to - from) / stride), sinceDown = f * stride };
    }

    Vector2 Put(int foot, float s, Trail trail, float turnOver, out Vector2 way)
    {
        way = trail.Heading(s, turnOver);
        return trail.At(s) + new Vector2(way.y, -way.x) * hip[foot].x + way * hip[foot].y;
    }
}
