// The sums every grown shape of the city under the sea is made of (brief 316): how far a place lies from an egg, a rod, a ring or a plate, and how two of them grow together or are worn out of each other without an edge.
using UnityEngine;

public static class DeepSums
{
    public static float Join(float a, float b, float soft)
    {
        float h = Mathf.Max(soft - Mathf.Abs(a - b), 0f);
        return Mathf.Min(a, b) - h * h / (4f * soft);
    }

    public static float Both(float a, float b, float soft) => -Join(-a, -b, soft);

    public static float Without(float a, float b, float soft) => Both(a, -b, soft);

    public static float Egg(Vector3 p, Vector3 c, Vector3 r)
    {
        float x = (p.x - c.x) / r.x, y = (p.y - c.y) / r.y, z = (p.z - c.z) / r.z, k = Mathf.Sqrt(x * x + y * y + z * z);
        if (k < 0.05f) return -Mathf.Min(r.x, Mathf.Min(r.y, r.z)) * (1f - k);
        float gx = x / r.x, gy = y / r.y, gz = z / r.z;
        return k * (k - 1f) / Mathf.Sqrt(gx * gx + gy * gy + gz * gz);
    }

    public static float Along(Vector3 p, Vector3 a, Vector3 b)
    {
        var ab = b - a;
        return Mathf.Clamp01(Vector3.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
    }

    public static float Rod(Vector3 p, Vector3 a, Vector3 b, float ra, float rb)
    {
        float t = Along(p, a, b);
        return (p - a - (b - a) * t).magnitude - Mathf.Lerp(ra, rb, t);
    }

    public static float Ring(Vector3 p, Vector3 c, Vector3 way, float wide, float thick)
    {
        var d = p - c;
        float up = Vector3.Dot(d, way), out_ = Mathf.Sqrt(Mathf.Max(0f, d.sqrMagnitude - up * up)) - wide;
        return Mathf.Sqrt(up * up + out_ * out_) - thick;
    }

    public static float Plate(Vector3 p, Vector3 c, float wide, float thick)
    {
        float x = p.x - c.x, z = p.z - c.z, out_ = Mathf.Sqrt(x * x + z * z) - wide + thick, up = Mathf.Abs(p.y - c.y);
        float o = Mathf.Max(out_, 0f);
        return Mathf.Sqrt(o * o + up * up) - thick;
    }

    public static float Mottle(Vector3 p, float size, int salt) => GorgeNoise.At(p.x / size, p.y / size, p.z / size, salt);

    public static float Eased(float a, float b, float v)
    {
        float t = Mathf.Clamp01((v - a) / (b - a));
        return t * t * (3f - 2f * t);
    }
}
