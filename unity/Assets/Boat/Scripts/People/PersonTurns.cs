using UnityEngine;

// PersonTurns as plain sums for a person's bones: two mixed the short way round, a turn about an axis in radians, the least turn from one way to another laid over a turn, a turn's share about one axis, and a person's own seeded picks.
public static class PersonTurns
{
    public static float Dot(Quaternion a, Quaternion b) => a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w;

    public static Quaternion Whole(Quaternion q)
    {
        float n = Mathf.Sqrt(Dot(q, q));
        return n < 1e-9f ? Quaternion.identity : new Quaternion(q.x / n, q.y / n, q.z / n, q.w / n);
    }

    public static Quaternion Mix(Quaternion a, Quaternion b, float u)
    {
        float s = Dot(a, b) < 0f ? -u : u, k = 1f - u;
        return Whole(new Quaternion(a.x * k + b.x * s, a.y * k + b.y * s, a.z * k + b.z * s, a.w * k + b.w * s));
    }

    public static Quaternion About(Vector3 axis, float radians)
    {
        float s = Mathf.Sin(radians * 0.5f);
        return new Quaternion(axis.x * s, axis.y * s, axis.z * s, Mathf.Cos(radians * 0.5f));
    }

    public static Quaternion Undone(Quaternion q) => new Quaternion(-q.x, -q.y, -q.z, q.w);

    public static float Between(Quaternion a, Quaternion b) => 2f * Mathf.Acos(Mathf.Min(1f, Mathf.Abs(Dot(a, b))));

    public static float TwistAbout(Quaternion q, Vector3 axis)
    {
        float t = 2f * Mathf.Atan2(q.x * axis.x + q.y * axis.y + q.z * axis.z, q.w);
        if (t > Mathf.PI) t -= 2f * Mathf.PI;
        if (t < -Mathf.PI) t += 2f * Mathf.PI;
        return t;
    }

    public static Quaternion Onto(Vector3 along, Vector3 palm)
    {
        var f = along.normalized;
        return Quaternion.LookRotation(f, Vector3.ProjectOnPlane(palm, f).normalized);
    }

    public static float Soft(float x)
    {
        x = Mathf.Clamp01(x);
        return x * x * (3f - 2f * x);
    }

    public static float Toward(float rate, float dt) => Mathf.Min(1f, rate * dt);
}

public sealed class PersonPicks
{
    readonly int seed;
    int taken;

    public PersonPicks(int seed) => this.seed = seed;

    public PersonPicks(int seed, int salt) : this(unchecked(seed * 31 + salt)) { }

    public float Unit() => Seeded.Unit(seed, taken++);

    public float Between(float a, float b) => a + (b - a) * Unit();

    public int Whole(int from, int before) => from + (int)(Unit() * (before - from));

    public float Bell()
    {
        float r = Mathf.Sqrt(-2f * Mathf.Log(1f - Unit() * 0.999999f));
        return r * Mathf.Cos(2f * Mathf.PI * Unit());
    }
}
