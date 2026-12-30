using UnityEngine;

// Where a hand goes on what it holds (B208): each grip is a bar (the tiller, an oar's loom, a paddle's shaft), a line (the sheet, the halyard, the anchor's line) or a carried thing; a hand takes the bar or the line at its nearest point to the shoulder, slides along a line hand over hand as it is worked, and a body steps toward a grip past its arm's reach, leans down to one below it, and swings with an oar through its stroke, half as far as the oar's loom goes (Sway; the user, 24 December: "a little bit too much"), the arms bending and stretching for the rest, for which it stands a little closer to it (AtRest).
public static class Grips
{
    public enum Kind { Bar, Line, Carried }

    public const float CarryBelow = 0.3f, CarryAhead = 0.32f, CarryOver = 0.12f, BailDip = 0.2f;

    public const float AlongTheTiller = 0.4f;

    public static float HandleSize(float length) => Mathf.Clamp(length / 6f, 0.7f, 1.6f);

    public const float Reach = 0.6f, Stroke = 0.45f, MostLean = 0.45f, LeanReach = 0.6f, Sway = 0.5f, RowsCloser = 0.1f;

    public static float AtRest(Grip g, float reach) => g == Grip.Oar ? reach - RowsCloser : reach;

    public static float Lean(float shoulderHigh, float handHigh, float reach) => Mathf.Clamp(shoulderHigh - handHigh - reach * LeanReach, 0f, MostLean);

    public static Kind Of(Grip g) => g switch
    {
        Grip.Tiller => Kind.Bar,
        Grip.Oar => Kind.Bar,
        Grip.Sheet => Kind.Line,
        Grip.Halyard => Kind.Line,
        Grip.Anchor => Kind.Line,
        Grip.Bucket => Kind.Carried,
        Grip.Spar => Kind.Carried,
        Grip.Horn => Kind.Carried,
        Grip.Painter => Kind.Carried,
        Grip.Peg => Kind.Bar,
        Grip.RailPeg => Kind.Carried,
        Grip.Hatch => Kind.Bar,
        Grip.Rowing => Kind.Bar,
        Grip.HarpoonGun => Kind.Bar,
        _ => throw new System.ArgumentOutOfRangeException(nameof(g), g, "a grip with no place for the hand"),
    };

    public static Vector3 Nearest(Vector3 a, Vector3 b, Vector3 to)
    {
        var ab = b - a;
        float l = ab.sqrMagnitude;
        if (l < 1e-8f) return a;
        return a + ab * Mathf.Clamp01(Vector3.Dot(to - a, ab) / l);
    }

    public static Vector3 Runs(Vector3 a, Vector3 b, Vector3 hangs) => (b - a).sqrMagnitude < 1e-6f ? hangs : (b - a).normalized;

    public static float Hauled(float worked) => (0.5f - Mathf.Repeat(worked / Stroke, 1f)) * Stroke;

    public static Vector3 Hand(Kind kind, Vector3 a, Vector3 b, Vector3 shoulder, float worked, float reach = Reach, bool ropeToTheHand = false)
    {
        var at = Nearest(a, b, shoulder);
        if (kind != Kind.Line) return at;
        var toLine = at - shoulder;
        if (ropeToTheHand && toLine.magnitude > reach) return shoulder + toLine.normalized * reach;
        var ab = b - a;
        float l = ab.magnitude;
        if (l < 1e-4f) return at;
        var dir = ab / l;
        float near = Vector3.Dot(at - a, dir), s = Mathf.Clamp(near + Hauled(worked), 0f, l);
        if ((a + dir * s - shoulder).magnitude > reach && (at - shoulder).magnitude <= reach)
        {
            float lo = near, hi = s;
            for (int i = 0; i < 12; i++)
            {
                float mid = (lo + hi) * 0.5f;
                if ((a + dir * mid - shoulder).magnitude <= reach) lo = mid;
                else hi = mid;
            }
            s = lo;
        }
        return a + dir * s;
    }

    public static Vector3 HandOf(Kind kind, Vector3 a, Vector3 b, Vector3 shoulder, float worked, float reach, float gives)
    {
        var at = Nearest(a, b, shoulder);
        if (kind != Kind.Line || (at - shoulder).magnitude <= reach) return Hand(kind, a, b, shoulder, worked, reach);
        float most = reach + gives;
        return (at - shoulder).magnitude <= most ? at : Hand(kind, a, b, shoulder, worked, most, true);
    }

    public const float MostFollowed = 0.35f;

    public static Vector3 Followed(Vector3 shoulder, Vector3 hand, float reach)
    {
        var d = hand - shoulder;
        if (d.sqrMagnitude <= reach * reach) return Vector3.zero;
        var flat = new Vector3(d.x, 0f, d.z);
        float f = flat.magnitude;
        if (f < 1e-4f) return Vector3.zero;
        float within = Mathf.Sqrt(Mathf.Max(0f, reach * reach - d.y * d.y));
        return flat / f * Mathf.Min(f - within, MostFollowed);
    }

    public static Vector3 Step(Vector3 shoulder, Vector3 hand, float reach = Reach)
    {
        var d = hand - shoulder;
        float over = d.magnitude - reach;
        if (over <= 0f) return Vector3.zero;
        var flat = new Vector3(d.x, 0f, d.z);
        float f = flat.magnitude;
        return f < 1e-4f ? Vector3.zero : flat / f * Mathf.Min(over, f);
    }
}
