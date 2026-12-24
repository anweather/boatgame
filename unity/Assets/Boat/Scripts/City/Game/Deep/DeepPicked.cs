using UnityEngine;

// What of the city under the sea is drawn from an eye, and how fine (briefs 329 and 361): a piece whose boxes the table of sight says no line reaches is not drawn; rock and houses at the fineness their distance asks; a small thing near, far, as a speck, or not at all by its size. The same distances as its page's; at low detail each line where a thing goes plainer is drawn in (StandIns), and where it is let go stays. Distances are the eye's to the piece's box, in metres.
public static class DeepPicked
{
    public const float Far = 84f, RockNear = 8.5f, HomeNear = 5.6f, HomeMid = 15f, ClothTo = 52f, RodsTo = 72f, BellTo = 60f, ShadeTo = 70f, Thing = 4.2f, ThingsTo = 58.8f, Steps = 14f, LowSteps = 10f;
    public const int Near = 0, Farther = 1, Speck = 2, Not = 3;

    public static float Off(Vector3 eye, Vector3 lo, Vector3 hi)
    {
        float x = Mathf.Max(lo.x - eye.x, 0f, eye.x - hi.x), y = Mathf.Max(lo.y - eye.y, 0f, eye.y - hi.y), z = Mathf.Max(lo.z - eye.z, 0f, eye.z - hi.z);
        return Mathf.Sqrt(x * x + y * y + z * z);
    }

    public static bool Drawn(DeepPart part, bool alone, float off, bool low)
    {
        if (off > Far) return false;
        float seen = StandIns.Seen(off, low);
        if (alone) return part == DeepPart.RockFar || part == DeepPart.HomeMid == seen < HomeMid;
        return part switch
        {
            DeepPart.Rock => seen < RockNear,
            DeepPart.RockFar => true,
            DeepPart.Home => seen < HomeNear,
            DeepPart.HomeMid => seen >= HomeNear && seen < HomeMid,
            DeepPart.HomeFar => seen >= HomeMid,
            DeepPart.Rods => off < RodsTo,
            DeepPart.Bell => off < BellTo,
            DeepPart.Ship => true,
            _ => off < ClothTo,
        };
    }

    public static bool Shades(DeepPart part, float off, bool low) => off < StandIns.To(ShadeTo, low) && part is DeepPart.Cloth or DeepPart.Rods or DeepPart.Ship;

    public static bool Kelp(string shape) => shape == "kelp";

    public static bool Swims(string shape) => shape.EndsWith("fish");

    public static float Big(string shape) => Kelp(shape) ? 4f : shape == "lamp" ? 3f : 1f;

    public static float BoxTo(float big) => Mathf.Min(ThingsTo, 12f + 67.2f * big);

    public static int Level(Vector3 to, float size, int number, bool kelp, float big, bool low)
    {
        float y = kelp ? Mathf.Max(0f, Mathf.Abs(to.y + size * 0.5f) - size * 0.5f) : to.y, d = Mathf.Sqrt(to.x * to.x + y * y + to.z * to.z);
        if (d > Mathf.Min(ThingsTo, 9f + size * 26f * big)) return Not;
        if (big == 1f && size < 1.3f && (number % 2 == 1 && d > 19f || number % 4 == 2 && d > 32f)) return Not;
        float by = StandIns.To(Thing, low) * (0.6f + 0.4f * size) * (kelp ? 0.6f : 1f);
        return d < by ? Near : d < by * (size > 1.2f ? 4.5f : 2.6f) || big > 1f ? Farther : Speck;
    }

    public const float FolkRound = 1.4f, KelpApart = 24f;

    public static float Reaches(float round, float size, bool kelp) => size * (round + (kelp ? 1.1f : 0.2f)) + 0.8f;

    public static float Round(System.Collections.Generic.IReadOnlyList<Vector3> at)
    {
        float most = 0f;
        for (int i = 0; i < at.Count; i++) most = Mathf.Max(most, at[i].magnitude);
        return most;
    }

    public static float Form(string shape) => (shape.EndsWith("0") || shape.EndsWith("1") ? shape.Substring(0, shape.Length - 1) : shape) switch
    {
        "brain" => 1f, "staghorn" or "anemone" or "star" => 2f, "table" => 3f, "lettuce" or "wrap" => 4f, "sponge" => 5f, "fan" => 6f, "jar" or "shell" or "basket" or "bladder" or "float" => 7f, _ => 0f,
    };

    public static float Kind(string shape) => Kelp(shape) ? 1f : shape == "lamp" ? 2f : Swims(shape) ? 3f : 0f;

    public static Matrix4x4 Stood(in DeepOne o, bool kelp)
    {
        Vector3 up = kelp ? Vector3.up : new Vector3(o.lean.x, o.lean.y, o.lean.z).normalized, side = (Mathf.Abs(up.y) > 0.99f ? Vector3.right : Vector3.Cross(Vector3.up, up)).normalized, fore = Vector3.Cross(side, up);
        float c = Mathf.Cos(o.lean.w), s = Mathf.Sin(o.lean.w), size = o.at.w;
        Vector3 x = (side * c + fore * s) * size, y = up * size, z = (fore * c - side * s) * size;
        return new Matrix4x4 { m00 = x.x, m10 = x.y, m20 = x.z, m01 = y.x, m11 = y.y, m21 = y.z, m02 = z.x, m12 = z.y, m22 = z.z, m03 = o.at.x, m13 = o.at.y, m23 = o.at.z, m33 = 1f };
    }
}

public struct DeepWithin
{
    Vector3 low, high;
    bool any;

    public Vector3 Middle => (low + high) * 0.5f;
    public Vector3 Size => high - low;

    public void Take(Vector3 at, float round)
    {
        Vector3 lo = at - Vector3.one * round, hi = at + Vector3.one * round;
        (low, high, any) = any ? (Vector3.Min(low, lo), Vector3.Max(high, hi), true) : (lo, hi, true);
    }

    public bool Apart(Vector3 at, float most) => any && DeepPicked.Off(at, low, high) > most;

    public void Clear() => any = false;
}
