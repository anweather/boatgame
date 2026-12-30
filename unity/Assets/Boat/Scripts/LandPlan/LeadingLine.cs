using System.Collections.Generic;
using UnityEngine;

// Two marks in line (#1782, leading marks), as plain sums: a low one near the water and a tall one behind it; from anywhere on the line through both the two stand one over the other, and the line runs on out to sea as the way in. How far apart they stand to an eye (Apart, degrees, plus when the near one is to the right of the far one), when that is in line, which way the raft must go to bring them together (Steer: toward the near one), which way whoever carries the far one must go as the raft sees it (Carry), how far off the line a place is, which of the marks standing about belong together (Pairs), and which pairs a crew knows of (Known: one is found by somebody near it while both stand, and forgotten by somebody there when it stands no more; until then the crew has it as it was last seen).
public readonly struct LeadingLine
{
    public const float InLineWithin = 0.12f, NearestApart = 6f, FarthestApart = 160f;

    public readonly Vector2 near, far;

    public LeadingLine(Vector2 near, Vector2 far)
    {
        this.near = near;
        this.far = far;
    }

    public Vector2 Seaward => (near - far).normalized;

    public float Between => (near - far).magnitude;

    static float Bearing(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;

    public float Apart(Vector2 eye) => Mathf.DeltaAngle(Bearing(far - eye), Bearing(near - eye));

    public bool Before(Vector2 eye) => Vector2.Dot(eye - near, Seaward) > 0f;

    public bool InLine(Vector2 eye) => Before(eye) && Mathf.Abs(Apart(eye)) <= InLineWithin;

    public int Steer(Vector2 eye) => !Before(eye) || InLine(eye) ? 0 : Apart(eye) > 0f ? 1 : -1;

    public int Carry(Vector2 eye) => Steer(eye);

    public float Aside(Vector2 at)
    {
        var way = Seaward;
        var off = at - near;
        return off.x * way.y - off.y * way.x;
    }

    public Vector2 At(float seaward) => near + Seaward * seaward;

    public float AsideAsSeen(float seaward, float apart) => seaward * (seaward + Between) / Between * apart * Mathf.Deg2Rad;

    bool SeenBy(IReadOnlyList<Vector2> eyes, float within)
    {
        foreach (var eye in eyes)
            if (World.Distance(eye, near) < within || World.Distance(eye, far) < within) return true;
        return false;
    }

    static Vector2 Whole(Vector2 at) => new(Mathf.RoundToInt(at.x), Mathf.RoundToInt(at.y));

    static bool Has(List<LeadingLine> lines, LeadingLine one)
    {
        foreach (var l in lines)
            if (l.near == one.near && l.far == one.far) return true;
        return false;
    }

    public static bool Known(List<LeadingLine> known, IReadOnlyList<LeadingLine> standing, IReadOnlyList<Vector2> eyes, float within)
    {
        var now = new List<LeadingLine>();
        foreach (var l in known)
            if (!l.SeenBy(eyes, within)) now.Add(l);
        foreach (var l in standing)
        {
            var whole = new LeadingLine(Whole(l.near), Whole(l.far));
            if (l.SeenBy(eyes, within) && !Has(now, whole)) now.Add(whole);
        }
        bool same = now.Count == known.Count;
        for (int i = 0; same && i < now.Count; i++) same = Has(known, now[i]);
        if (same) return false;
        known.Clear();
        known.AddRange(now);
        return true;
    }

    public static List<LeadingLine> Pairs(IReadOnlyList<Vector2> stones, IReadOnlyList<Vector2> poles)
    {
        var could = new List<(float apart, int stone, int pole)>();
        for (int s = 0; s < stones.Count; s++)
            for (int p = 0; p < poles.Count; p++)
            {
                float apart = (stones[s] - poles[p]).magnitude;
                if (apart >= NearestApart && apart <= FarthestApart) could.Add((apart, s, p));
            }
        could.Sort((a, b) => a.apart != b.apart ? a.apart.CompareTo(b.apart) : a.stone != b.stone ? a.stone.CompareTo(b.stone) : a.pole.CompareTo(b.pole));
        var pairs = new List<LeadingLine>();
        var used = new HashSet<int>();
        foreach (var (_, s, p) in could)
        {
            if (used.Contains(s) || used.Contains(~p)) continue;
            used.Add(s);
            used.Add(~p);
            pairs.Add(new LeadingLine(stones[s], poles[p]));
        }
        return pairs;
    }
}
