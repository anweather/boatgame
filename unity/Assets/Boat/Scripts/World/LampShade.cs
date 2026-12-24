using UnityEngine;

// The soft shade a thing throws away from a lamp (-shade-by-lamplight, #1739), as plain sums, the same as in Shaders/LampShade.hlsl: a thing is a few plain shapes (a limb with a round end, a box), and a place is dark by the share of the lamp they hide from it. A lamp is taken as wide as Wide, so the shade is crisp where a thing stands and soft far behind it, and past Thins metres behind the thing it melts out. A shape lies a little within the thing itself, so that a thing never shades its own lit side.
public struct ShadeShape
{
    public Vector4 a, b, c;

    public readonly bool Box => c.w > 0f;

    public readonly Vector3 Middle => Box ? new Vector3(a.x, a.y, a.z) : new Vector3(a.x + b.x * 0.5f, a.y + b.y * 0.5f, a.z + b.z * 0.5f);

    public readonly float Round => Box ? Mathf.Sqrt(a.w * a.w + b.w * b.w + c.w * c.w) : a.w + new Vector3(b.x, b.y, b.z).magnitude * 0.5f;

    public readonly float Broad => Box ? Mathf.Sqrt(Mathf.Max(a.w * b.w, Mathf.Max(b.w * c.w, a.w * c.w))) : Mathf.Sqrt(a.w * (a.w + new Vector3(b.x, b.y, b.z).magnitude * 0.5f));

    public readonly float Foot => Box ? Lowest : Mathf.Min(a.y, a.y + b.y);

    public readonly float Lowest => Box ? a.y - Mathf.Abs(b.y) * a.w - Mathf.Abs(Vector3.Cross(new Vector3(c.x, c.y, c.z), new Vector3(b.x, b.y, b.z)).y) * b.w - Mathf.Abs(c.y) * c.w : Mathf.Min(a.y, a.y + b.y) - a.w;

    public readonly float Apart(Vector3 p)
    {
        var o = p - new Vector3(a.x, a.y, a.z);
        var along = new Vector3(b.x, b.y, b.z);
        if (!Box) return (o - along * Mathf.Clamp01(Vector3.Dot(o, along) / Mathf.Max(Vector3.Dot(along, along), 1e-6f))).magnitude - a.w;
        var other = new Vector3(c.x, c.y, c.z);
        float x = Mathf.Abs(Vector3.Dot(o, along)) - a.w, y = Mathf.Abs(Vector3.Dot(o, Vector3.Cross(other, along))) - b.w, z = Mathf.Abs(Vector3.Dot(o, other)) - c.w;
        return new Vector3(Mathf.Max(x, 0f), Mathf.Max(y, 0f), Mathf.Max(z, 0f)).magnitude + Mathf.Min(Mathf.Max(x, Mathf.Max(y, z)), 0f);
    }

    public static ShadeShape Limb(Vector3 from, Vector3 to, float round) => new() { a = new Vector4(from.x, from.y, from.z, round), b = new Vector4(to.x - from.x, to.y - from.y, to.z - from.z, 0f) };

    public static ShadeShape BoxOf(Vector3 middle, Vector3 half, Quaternion turn)
    {
        Vector3 x = turn * Vector3.right, z = turn * Vector3.forward;
        return new() { a = new Vector4(middle.x, middle.y, middle.z, half.x), b = new Vector4(x.x, x.y, x.z, half.y), c = new Vector4(z.x, z.y, z.z, half.z) };
    }

    public readonly ShadeShape Moved(Vector3 to, Quaternion turn)
    {
        var at = to + turn * new Vector3(a.x, a.y, a.z);
        Vector3 along = turn * new Vector3(b.x, b.y, b.z), other = turn * new Vector3(c.x, c.y, c.z);
        return new() { a = new Vector4(at.x, at.y, at.z, a.w), b = new Vector4(along.x, along.y, along.z, b.w), c = new Vector4(other.x, other.y, other.z, c.w) };
    }
}

public static class LampShade
{
    public const int Lamps = 4, Shapes = 8, Most = 3, Ways = 16;
    public const float Wide = 0.12f, Crispest = 0.012f, Thins = 5f, Darkest = 0.85f, Nears = 0.15f, AtFoot = 0.03f, FlatHalf = 0.05f, Meets = 0.5f, MeetsWithin = 0.12f, Same = 0.2f, Seen = 12f;

    public static Vector2 WayIn(Vector3 way)
    {
        float all = Mathf.Abs(way.x) + Mathf.Abs(way.y) + Mathf.Abs(way.z), x = way.x / all, z = way.z / all;
        if (way.y < 0f) (x, z) = ((1f - Mathf.Abs(z)) * (x < 0f ? -1f : 1f), (1f - Mathf.Abs(x)) * (z < 0f ? -1f : 1f));
        return new Vector2(x * 0.5f + 0.5f, z * 0.5f + 0.5f) * Ways;
    }

    public static int CellOf(Vector3 way)
    {
        var at = WayIn(way);
        return Mathf.Clamp((int)at.x, 0, Ways - 1) + Ways * Mathf.Clamp((int)at.y, 0, Ways - 1);
    }

    public static Vector3 WayOut(float x, float z)
    {
        x = x / Ways * 2f - 1f;
        z = z / Ways * 2f - 1f;
        float y = 1f - Mathf.Abs(x) - Mathf.Abs(z);
        if (y < 0f) (x, z) = ((1f - Mathf.Abs(z)) * (x < 0f ? -1f : 1f), (1f - Mathf.Abs(x)) * (z < 0f ? -1f : 1f));
        return new Vector3(x, y, z).normalized;
    }

    static float Smooth(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t * (3f - 2f * t);
    }

    static float Hidden(float from, float to, float wide) => Mathf.Clamp01((Mathf.Min(to, wide) - Mathf.Max(from, -wide)) / (2f * wide));

    static float WideAt(float along, float far) => Mathf.Max(Wide * along / far, Crispest);

    public static float Left(Vector3 lamp, in ShadeShape s, Vector3 p)
    {
        var way = lamp - p;
        float far = way.magnitude;
        if (far < 1e-3f) return 1f;
        way /= far;
        var o = new Vector3(s.a.x, s.a.y, s.a.z) - p;
        float along, hides, out_;
        if (!s.Box)
        {
            var limb = new Vector3(s.b.x, s.b.y, s.b.z);
            float dd = Mathf.Max(Vector3.Dot(limb, limb), 1e-6f), da = Vector3.Dot(limb, way), oa = Vector3.Dot(o, way), od = Vector3.Dot(o, limb), under = dd - da * da;
            float k = Mathf.Clamp01((oa * da - od) / Mathf.Max(under, 1e-4f * dd));
            along = Mathf.Clamp(oa + k * da, 0f, far);
            var q = o + limb * k - way * along;
            float off = q.magnitude;
            hides = Hidden(off - s.a.w, off + s.a.w, WideAt(along, far));
            out_ = (o + limb * Mathf.Clamp01(-od / dd)).magnitude / s.a.w;
        }
        else
        {
            Vector3 x = new(s.b.x, s.b.y, s.b.z), z = new(s.c.x, s.c.y, s.c.z), y = Vector3.Cross(z, x), half = new(s.a.w, s.b.w, s.c.w);
            Vector3 l = new(Vector3.Dot(way, x), Vector3.Dot(way, y), Vector3.Dot(way, z)), at = new(Vector3.Dot(o, x), Vector3.Dot(o, y), Vector3.Dot(o, z)), a = new(Mathf.Abs(l.x), Mathf.Abs(l.y), Mathf.Abs(l.z));
            float oa = Vector3.Dot(at, l), deep = Vector3.Dot(a, half);
            along = Mathf.Clamp(Mathf.Clamp01((oa - deep) / Nears) * (oa - deep * 0.4f), 0f, far);
            float past = Mathf.Max(Edge(at.y * l.z - at.z * l.y, a.z * half.y + a.y * half.z, a.y, a.z), Mathf.Max(Edge(at.z * l.x - at.x * l.z, a.x * half.z + a.z * half.x, a.z, a.x), Edge(at.x * l.y - at.y * l.x, a.y * half.x + a.x * half.y, a.x, a.y)));
            float w = WideAt(along, far);
            hides = Mathf.Clamp01((w - past) / (2f * w)) * Mathf.Clamp01(Mathf.Min(Leaves(at.x, l.x, half.x), Mathf.Min(Leaves(at.y, l.y, half.y), Leaves(at.z, l.z, half.z))) / Crispest) * Mathf.Clamp01((far - oa + deep) / Crispest);
            out_ = Mathf.Max(Mathf.Abs(at.x) / half.x, Mathf.Max(Mathf.Abs(at.y) / half.y, Mathf.Abs(at.z) / half.z));
        }
        float left = 1f - Darkest * Smooth(hides) * Mathf.Max(Mathf.Clamp01((out_ - 0.9f) * 10f), Mathf.Clamp01((s.Foot + 2f * AtFoot - p.y) / AtFoot)) * Mathf.Clamp01(2f - 2f * along / Thins);
        float level = Mathf.Clamp01(1.5f - Mathf.Abs(p.y - s.Foot) / AtFoot) * (s.Box ? Mathf.Clamp01((s.b.w - FlatHalf) / AtFoot) : 1f);
        return left * (1f - Meets * level * (1f - Smooth(Mathf.Max(s.Apart(p), 0f) / MeetsWithin)));
    }

    static float Leaves(float at, float way, float half) => ((way < 0f ? -at : at) + half) / Mathf.Max(Mathf.Abs(way), 1e-4f);

    static float Edge(float off, float reaches, float a, float b)
    {
        float long_ = Mathf.Sqrt(a * a + b * b);
        return long_ < 0.02f ? -1e3f : (Mathf.Abs(off) - reaches) / long_;
    }
}
