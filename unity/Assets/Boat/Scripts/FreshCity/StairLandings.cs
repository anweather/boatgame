using System.Collections.Generic;
using UnityEngine;

// The landings of a fresh city's climbing ways (#1794, brief 606): where a street or a lane comes to one from the side, the climbing way lies level for as far as the other is broad, and climbs a little more between two such places; else one side of the street that comes would end against a step. Where that is more than who goes there can take the way climbs through as before.
public static class StairLandings
{
    public const float Tilts = 0.12f, Spare = 0.3f, Comes = 1f, Aslant = 0.8f, StairEvens = 0.14f, CartEvens = 0.05f, NearAnEnd = 0.5f, SameHeight = 0.3f, Between = 0.7f, Narrowest = 0.3f, OtherHeight = 1.5f, ByAStreet = 3f, StepLeast = 0.2f, Bend = 22f, AtABend = 0.6f;

    public static void All(Levelled level)
    {
        if (level.OnBoards || LashedGround.Of(level.Recipe)) return;
        foreach (var w in level.ways)
            if (Joins(level, w) is { Count: > 0 } joins) Lie(w, joins);
    }

    public static bool OnALedge(Levelled level, Vector2 at) => level.ways.Exists(w => w.Within(at, w.half + ByAStreet) && w.Nearest(at, out float y) >= 0f && Mathf.Abs(y - level.ground[at]) < StepLeast) || level.CourtAt(at, ByAStreet) != null;

    static List<(float from, float to, float y)> Joins(Levelled level, FreshWay w)
    {
        var joins = new List<(float from, float to, float y)>();
        var gone = Gone(w);
        foreach (var o in level.ways)
        {
            if (o == w) continue;
            float least = float.MaxValue, at = 0f, comes = 0f;
            for (int k = 0; k <= o.line.Count; k++)
            {
                bool on = k < o.line.Count && w.Within(o.Flat(k), w.half + Comes);
                if (on && w.Nearest(o.Flat(k), out _, out int stretch, out float share) is var off && off < least && Across(w, stretch, o, k) && Climbs(w, stretch)) (least, at, comes) = (off, Mathf.Lerp(gone[stretch - 1], gone[stretch], share), o.line[k].y);
                if (on || least == float.MaxValue) continue;
                var p = At(w, gone, at);
                if (level.CourtAt(p, 1.5f) == null && !level.corners.Exists(c => c.Off(p) < 1.5f) && level.read.land.worn[p] - Stood(w, gone, at).y < MainWays.DeepestCut) joins.Add((at - o.half - Spare, at + o.half + Spare, Mathf.Abs(comes - Stood(w, gone, at).y) < OtherHeight ? comes : Stood(w, gone, at).y));
                least = float.MaxValue;
            }
        }
        if (level.Recipe.ground.rock && !w.landed)
            for (int k = 1; k < w.line.Count - 1; k++)
                if (Bends(w, k) && level.CourtAt(w.Flat(k), 1.5f) == null) joins.Add((gone[k] - w.half * AtABend, gone[k] + w.half * AtABend, w.line[k].y));
        joins.Sort((a, b) => a.from.CompareTo(b.from));
        for (int k = joins.Count - 1; k > 0; k--)
        {
            var (low, high) = (joins[k - 1], joins[k]);
            float apart = Mathf.Abs(high.y - low.y);
            if (high.from - low.to >= apart / Between) continue;
            if (apart < SameHeight)
            {
                joins[k - 1] = (low.from, Mathf.Max(low.to, high.to), low.y);
                joins.RemoveAt(k);
                continue;
            }
            float less = (apart / Between - (high.from - low.to)) * 0.5f, lowMid = (low.from + low.to) * 0.5f, highMid = (high.from + high.to) * 0.5f;
            joins[k - 1] = (low.from, Mathf.Max(lowMid + Narrowest, low.to - less), low.y);
            joins[k] = (Mathf.Min(highMid - Narrowest, high.from + less), high.to, high.y);
            if (joins[k].from < joins[k - 1].to + Narrowest) joins.RemoveAt(k);
        }
        return joins;
    }

    public static bool Bends(FreshWay w, int k) => k > 0 && k < w.line.Count - 1 && (Climbs(w, k) || Climbs(w, k + 1)) && Vector2.Angle(w.Flat(k) - w.Flat(k - 1), w.Flat(k + 1) - w.Flat(k)) > Bend;

    public static bool ClimbsWithin(FreshWay w, Vector2 at, float y, float round)
    {
        for (int k = 1; k < w.line.Count; k++)
            for (float t = 0f; t <= 1f; t += 0.5f / Mathf.Max(0.5f, (w.Flat(k) - w.Flat(k - 1)).magnitude))
                if (Vector3.Lerp(w.line[k - 1], w.line[k], t) is var p && (new Vector2(p.x, p.z) - at).magnitude < round + w.half && Mathf.Abs(p.y - y) > StairRooms.SameHeight) return true;
        return false;
    }

    public static bool ClimbsBy(FreshWay w, int k) => k > 0 && Climbs(w, k) || k < w.line.Count - 1 && Climbs(w, k + 1);

    static bool Climbs(FreshWay w, int k) => Mathf.Abs(w.line[k].y - w.line[k - 1].y) > Tilts * (w.Flat(k) - w.Flat(k - 1)).magnitude;

    static bool Across(FreshWay w, int k, FreshWay o, int at)
    {
        int next = at + 1 < o.line.Count ? at + 1 : at;
        return Mathf.Abs(Vector2.Dot((w.Flat(k) - w.Flat(k - 1)).normalized, (o.Flat(next) - o.Flat(next - 1)).normalized)) < Aslant;
    }

    static float[] Gone(FreshWay w)
    {
        var gone = new float[w.line.Count];
        for (int k = 1; k < gone.Length; k++) gone[k] = gone[k - 1] + (w.Flat(k) - w.Flat(k - 1)).magnitude;
        return gone;
    }

    static Vector2 At(FreshWay w, float[] gone, float at) => Stood(w, gone, at) is var p ? new Vector2(p.x, p.z) : default;

    static Vector3 Stood(FreshWay w, float[] gone, float at)
    {
        int k = 1;
        while (k < gone.Length - 1 && gone[k] < at) k++;
        return Vector3.Lerp(w.line[k - 1], w.line[k], (at - gone[k - 1]) / Mathf.Max(0.01f, gone[k] - gone[k - 1]));
    }

    static void Lie(FreshWay w, List<(float from, float to, float y)> joins)
    {
        var gone = Gone(w);
        float whole = gone[gone.Length - 1];
        var line = new List<Vector3>();
        var on = new List<float>();
        void Put(Vector3 p, float y)
        {
            line.Add(p);
            on.Add(y);
        }
        int next = 0;
        foreach (var (from, to, level) in joins)
        {
            float low = from < NearAnEnd ? 0f : from, high = to > whole - NearAnEnd ? whole : to, y = low == 0f ? w.line[0].y : high == whole ? w.line[w.line.Count - 1].y : level;
            for (; next < gone.Length && gone[next] < low - 0.02f; next++) Put(w.line[next], next == 0 ? w.line[0].y : float.NaN);
            Put(Stood(w, gone, low), y);
            for (; next < gone.Length && gone[next] <= high + 0.02f; next++)
                if (gone[next] > low + 0.02f && gone[next] < high - 0.02f) Put(w.line[next], y);
            Put(Stood(w, gone, high), y);
        }
        for (; next < gone.Length; next++) Put(w.line[next], next == gone.Length - 1 ? w.line[next].y : float.NaN);
        MeetingHeights.Settle(w, line, on, w.kind == CityStreetKind.Lane || w.stair ? StairEvens : CartEvens);
    }
}
