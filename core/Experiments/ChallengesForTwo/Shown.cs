using UnityEngine;

// What a challenge asks to be drawn, as numbers: boxes, balls, posts and cones, sixteen numbers each (place, three axes, colour, glow). The page and Unity draw them; neither decides anything.
public sealed class Shown
{
    public const int Box = 0, Ball = 1, Post = 2, Cone = 3, Kinds = 4, Numbers = 16, Most = 900;

    public readonly float[][] shapes = new float[Kinds][];
    public readonly int[] many = new int[Kinds];
    public float glow;

    public Shown()
    {
        for (int k = 0; k < Kinds; k++) shapes[k] = new float[Most * Numbers];
    }

    public void Clears()
    {
        for (int k = 0; k < Kinds; k++) many[k] = 0;
        glow = 0f;
    }

    public void Puts(int kind, Vector3 at, Vector3 x, Vector3 y, Vector3 z, Color c)
    {
        if (many[kind] >= Most) return;
        float[] a = shapes[kind];
        int n = many[kind]++ * Numbers;
        a[n] = at.x;
        a[n + 1] = at.y;
        a[n + 2] = at.z;
        a[n + 3] = x.x;
        a[n + 4] = x.y;
        a[n + 5] = x.z;
        a[n + 6] = y.x;
        a[n + 7] = y.y;
        a[n + 8] = y.z;
        a[n + 9] = z.x;
        a[n + 10] = z.y;
        a[n + 11] = z.z;
        a[n + 12] = c.r;
        a[n + 13] = c.g;
        a[n + 14] = c.b;
        a[n + 15] = glow;
    }

    public void Grows(int kind, int from, Vector3 about, float by)
    {
        float[] a = shapes[kind];
        for (int n = from * Numbers; n < many[kind] * Numbers; n += Numbers)
        {
            a[n] = about.x + (a[n] - about.x) * by;
            a[n + 1] = about.y + (a[n + 1] - about.y) * by;
            a[n + 2] = about.z + (a[n + 2] - about.z) * by;
            for (int k = 3; k < 12; k++) a[n + k] *= by;
        }
    }

    public void Turned(int kind, Vector3 at, Vector3 size, float yaw, float pitch, float roll, Color c)
    {
        float sy = Mathf.Sin(yaw), cy = Mathf.Cos(yaw), sp = Mathf.Sin(pitch), cp = Mathf.Cos(pitch), sr = Mathf.Sin(roll), cr = Mathf.Cos(roll);
        Vector3 ahead = new Vector3(sy * cp, sp, cy * cp), aside = new Vector3(cy, 0f, -sy), up = Vector3.Cross(ahead, aside);
        Vector3 x = aside * cr + up * sr, y = up * cr - aside * sr;
        Puts(kind, at, x * size.x, y * size.y, ahead * size.z, c);
    }

    public void Boxed(Vector3 at, Vector3 size, float yaw, Color c) => Turned(Box, at, size, yaw, 0f, 0f, c);

    public void Balled(Vector3 at, float across, Color c) => Puts(Ball, at, new Vector3(across, 0f, 0f), new Vector3(0f, across, 0f), new Vector3(0f, 0f, across), c);

    public void Long(int kind, Vector3 from, Vector3 to, float across, Color c)
    {
        Vector3 y = to - from;
        float length = y.magnitude;
        if (length < 0.001f) return;
        Vector3 other = Mathf.Abs(y.y) > 0.9f * length ? new Vector3(1f, 0f, 0f) : new Vector3(0f, 1f, 0f);
        Vector3 x = Vector3.Cross(y, other).normalized, z = Vector3.Cross(x, y).normalized;
        Puts(kind, (from + to) * 0.5f, x * across, y, z * across, c);
    }

    public void Bar(Vector3 from, Vector3 to, float across, Color c) => Long(Post, from, to, across, c);

    public void Rope(Vector3 from, Vector3 to, float sag, float across, Color c)
    {
        const int Parts = 8;
        Vector3 was = from;
        for (int i = 1; i <= Parts; i++)
        {
            float t = i / (float)Parts;
            Vector3 now = from + (to - from) * t;
            now.y -= sag * 4f * t * (1f - t);
            Bar(was, now, across, c);
            was = now;
        }
    }
}
