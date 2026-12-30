using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Where two ways of a fresh city lie over each other they lie at one height (#1794, brief 606): the greater keeps its own, the lesser is as high as it from edge to edge, and what that moves is evened out along the lesser one, no steeper than who goes there can take (a join that asks for more is let go), so no lane begins to climb inside the street it leaves and no town's road runs a step under the city's. A town is handed the city's ways as greater ones.
public static class MeetingHeights
{
    public const float Past = 0.35f, Every = 0.25f, EvenedBy = 0.08f, OnAMainWay = 0.05f, Least = 0.03f, Straightly = 0.02f, Apart = 0.3f, Beside = 0.4f, OtherStorey = 5f, OnAFace = 0.6f, CartMost = StreetGrades.StepsFrom, StairMost = 0.76f;

    readonly struct Held
    {
        public readonly float at, by;

        public Held(float at, float by) => (this.at, this.by) = (at, by);
    }

    public static void WithLandings(Levelled level)
    {
        StairLandings.All(level);
        All(level, level.ways);
    }

    public static void All(Levelled level, IEnumerable<FreshWay> ways)
    {
        if (level.OnBoards || LashedGround.Of(level.Recipe)) return;
        var settled = new List<FreshWay>(level.CityWays);
        foreach (var w in ways.Select((w, k) => (w, k)).OrderBy(o => o.w.main ? 0 : 1).ThenByDescending(o => o.w.half).ThenBy(o => o.k).Select(o => o.w))
        {
            Meet(level, w, settled);
            settled.Add(w);
        }
    }

    static void Meet(Levelled level, FreshWay w, List<FreshWay> settled)
    {
        var line = new List<Vector3>();
        var on = new List<float>();
        for (int k = 1; k < w.line.Count; k++)
        {
            Vector2 a = w.Flat(k - 1), b = w.Flat(k), way = (b - a).normalized;
            int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / Every));
            float was = float.NaN;
            for (int j = 0; j <= n; j++)
            {
                var p = Vector3.Lerp(w.line[k - 1], w.line[k], j / (float)n);
                float y = Height(level, settled, w, p, way);
                bool turns = j > 0 && float.IsNaN(y) != float.IsNaN(was);
                if (turns && j > 1) Put(line, on, Vector3.Lerp(w.line[k - 1], w.line[k], (j - 1) / (float)n), was);
                if (turns || j == n || j == 0 && k == 1) Put(line, on, p, y);
                was = y;
            }
        }
        Settle(w, line, on, w.main ? OnAMainWay : EvenedBy);
    }

    public static void Settle(FreshWay w, List<Vector3> line, List<float> on, float evenedBy)
    {
        if (on.TrueForAll(y => float.IsNaN(y))) return;
        var moved = Evened(line, on, evenedBy);
        float most = w.kind == CityStreetKind.Lane || w.stair ? StairMost : CartMost;
        while (TooSteep(line, moved, most) is var k and > 0)
        {
            LetGo(on, moved, k);
            moved = Evened(line, on, evenedBy);
        }
        if (moved.TrueForAll(by => Mathf.Abs(by) < Least)) return;
        for (int k = 0; k < line.Count; k++) line[k] += Vector3.up * moved[k];
        for (int k = line.Count - 2; k > 0 && line.Count > w.line.Count; k--)
            if (SaysNothing(line[k - 1], line[k], line[k + 1])) line.RemoveAt(k);
        while (w.line.Count < line.Count) w.line.Add(default);
        for (int k = 0; k < line.Count; k++) w.line[k] = line[k];
    }

    static void Put(List<Vector3> line, List<float> on, Vector3 p, float y)
    {
        if (line.Count > 0 && new Vector2(line[line.Count - 1].x - p.x, line[line.Count - 1].z - p.z).magnitude < 0.02f) return;
        line.Add(p);
        on.Add(y);
    }

    static float Height(Levelled level, List<FreshWay> settled, FreshWay w, Vector3 at, Vector2 way)
    {
        var p = new Vector2(at.x, at.z);
        if (level.CourtAt(p, 1.5f) != null || level.corners.Exists(c => c.Off(p) < 1.5f)) return at.y;
        foreach (var o in settled)
        {
            if (!o.Within(p, o.half + w.half + Apart)) continue;
            float off = o.Nearest(p, out float y, out int k, out _);
            float along = Mathf.Abs(Vector2.Dot((o.Flat(k) - o.Flat(k - 1)).normalized, way));
            if (Mathf.Abs(y - at.y) < (level.Recipe.ground.rock ? OnAFace : OtherStorey) && off < o.half + Mathf.Max(Past, along > 1f - Beside ? w.half + Apart : 0f)) return y;
        }
        return float.NaN;
    }

    public static void Straight(FreshWay w, int from, int to, System.Func<Vector2, float> hill)
    {
        float all = 0f, steepest = 0f;
        for (int k = from + 1; k <= to; k++)
        {
            float run = Mathf.Max(0.1f, (w.Flat(k) - w.Flat(k - 1)).magnitude);
            all += run;
            steepest = Mathf.Max(steepest, Mathf.Abs(w.line[k].y - w.line[k - 1].y) / run);
        }
        float rise = w.line[to].y - w.line[from].y, even = Mathf.Abs(rise) / all;
        if (steepest < even * 1.15f + 0.02f || steepest < StreetGrades.StepsFrom * 0.5f) return;
        float gone = 0f, start = w.line[from].y;
        for (int k = from + 1; k < to; k++)
        {
            gone += (w.Flat(k) - w.Flat(k - 1)).magnitude;
            if (hill(w.Flat(k)) - (start + rise * gone / all) is var deep && deep > MainWays.DeepestCut && deep > hill(w.Flat(k)) - w.line[k].y + 0.5f) return;
        }
        gone = 0f;
        for (int k = from + 1; k < to; k++)
        {
            gone += (w.Flat(k) - w.Flat(k - 1)).magnitude;
            w.line[k] = new Vector3(w.line[k].x, start + rise * gone / all, w.line[k].z);
        }
    }

    static bool SaysNothing(Vector3 a, Vector3 p, Vector3 b)
    {
        var whole = b - a;
        float share = Mathf.Clamp01(Vector3.Dot(p - a, whole) / Mathf.Max(1e-6f, whole.sqrMagnitude));
        return whole.magnitude < MainWays.Every * 1.1f && (a + whole * share - p).magnitude < Straightly;
    }

    static int TooSteep(List<Vector3> line, List<float> moved, float most)
    {
        int worst = 0;
        float steepest = 0f;
        for (int k = 1; k < line.Count; k++)
        {
            float run = Mathf.Max(0.05f, new Vector2(line[k].x - line[k - 1].x, line[k].z - line[k - 1].z).magnitude), rise = line[k].y - line[k - 1].y;
            float past = Mathf.Abs(rise + moved[k] - moved[k - 1]) / run - Mathf.Max(most, Mathf.Abs(rise) / run + 1e-3f);
            if (past > steepest) (steepest, worst) = (past, k);
        }
        return worst;
    }

    static void LetGo(List<float> on, List<float> moved, int at)
    {
        int before = at - 1, after = at;
        while (before >= 0 && float.IsNaN(on[before])) before--;
        while (after < on.Count && float.IsNaN(on[after])) after++;
        int from = after == on.Count || before >= 0 && Mathf.Abs(moved[before]) >= Mathf.Abs(moved[after]) ? before : after;
        for (int k = from; k >= 0 && !float.IsNaN(on[k]) && (k == from || from != after); k--) on[k] = float.NaN;
        for (int k = from + 1; k < on.Count && !float.IsNaN(on[k]) && from == after; k++) on[k] = float.NaN;
    }

    static List<float> Evened(List<Vector3> line, List<float> on, float evenedBy)
    {
        int n = line.Count;
        var gone = new float[n];
        for (int k = 1; k < n; k++) gone[k] = gone[k - 1] + new Vector2(line[k].x - line[k - 1].x, line[k].z - line[k - 1].z).magnitude;
        var moved = new List<float>(new float[n]);
        for (int k = 0; k < n; k++)
        {
            if (!float.IsNaN(on[k]))
            {
                moved[k] = on[k] - line[k].y;
                continue;
            }
            int from = k - 1, to = k;
            while (to < n && float.IsNaN(on[to])) to++;
            Held? before = from < 0 ? null : new Held(gone[from], on[from] - line[from].y), after = to == n ? null : new Held(gone[to], on[to] - line[to].y);
            for (; k < to; k++) moved[k] = Between(before, after, gone[k], evenedBy);
            k = to - 1;
        }
        return moved;
    }

    static float Between(Held? before, Held? after, float at, float evenedBy)
    {
        if (before is { } a && after is { } b && (Mathf.Abs(a.by) + Mathf.Abs(b.by)) / evenedBy > b.at - a.at) return Mathf.Lerp(a.by, b.by, (at - a.at) / Mathf.Max(0.01f, b.at - a.at));
        return Fades(before, at, evenedBy) + Fades(after, at, evenedBy);
    }

    static float Fades(Held? held, float at, float evenedBy) => held is { } h ? Mathf.MoveTowards(h.by, 0f, Mathf.Abs(at - h.at) * evenedBy) : 0f;
}
