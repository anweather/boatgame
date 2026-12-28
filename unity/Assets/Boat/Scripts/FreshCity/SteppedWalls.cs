using System.Collections.Generic;
using UnityEngine;

// No wall of a fresh city stands higher than people build in one (#1794): where the drop is more than Highest the wall is parted into two or three, each set back behind a ledge Ledge metres broad that is planted. The upper one goes back into the hill or the lower one comes forward, whichever has room: never onto a street, a square or a house. Where there is room for neither the wall stays whole and is told (tall).
public sealed class SteppedWalls
{
    public const float Highest = 3f, Ledge = 1.9f, Slack = 0.1f, Eases = 0.9f, Apart = 1.3f, PlantEvery = 0.55f, BeforeIt = 1.2f, BehindIt = 0.3f, Foot = 1f, WallThick = 0.8f, StillThere = 0.12f, HillSlope = 0.67f;
    public const int Times = 3, ShortestLedge = 3, Beside = 2;

    readonly Levelled level;
    readonly System.Func<Vector2, bool> built;
    public readonly List<Vector3> planted = new();
    public float tall, stepped;
    readonly HashSet<int> ledges;

    public SteppedWalls(Levelled level, System.Func<Vector2, bool> built, SteppedWalls before = null)
    {
        this.level = level;
        this.built = built;
        ledges = before?.ledges ?? new HashSet<int>();
        if (before != null) planted.AddRange(before.planted);
        for (int time = 0; time < Times; time++)
            foreach (var run in level.runs.ToArray()) Parted(run);
        foreach (var run in level.runs) tall += TooHigh(run);
        planted.RemoveAll(p => Mathf.Abs(level.ground[Flat(p)] - p.y) > StillThere);
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    float High(EarthRun r, int k) => r.line[k].y - level.ground[Flat(r.line[k]) + r.outward[k] * Foot];

    float TooHigh(EarthRun r)
    {
        float sum = 0f;
        for (int k = 1; k < r.line.Count; k++)
            if (High(r, k) > Highest + Slack * 3f) sum += (Flat(r.line[k]) - Flat(r.line[k - 1])).magnitude;
        return sum;
    }

    public bool OnALedge(Vector2 p) => ledges.Contains(level.ground.CellOf(p));

    bool Free(Vector2 p) => level.ground.Holds(p) && !level.OnAWay(p) && !built(p) && level.owner[level.ground.CellOf(p)] is < 1000 or >= 2000 && level.before[p] > 0.4f && !ledges.Contains(level.ground.CellOf(p));

    float Room(EarthRun r, int k, float hand)
    {
        float keeps = hand > 0f ? BeforeIt : BehindIt;
        for (float t = 0.4f; t <= Ledge + keeps; t += 0.2f)
            if (!Free(Flat(r.line[k]) + r.outward[k] * (hand * t))) return Mathf.Max(0f, t - 0.2f - keeps);
        return Ledge;
    }

    void Parted(EarthRun r)
    {
        int n = r.line.Count;
        float[] high = new float[n], back = new float[n], fore = new float[n];
        for (int k = 0; k < n; k++) high[k] = High(r, k);
        for (int k = 0; k < n; k++)
        {
            bool asks = false;
            for (int o = Mathf.Max(0, k - Beside); o <= Mathf.Min(n - 1, k + Beside); o++) asks |= high[o] > Highest + Slack;
            if (!asks) continue;
            back[k] = Room(r, k, -1f);
            fore[k] = Mathf.Min(Ledge - back[k], Room(r, k, 1f));
            if (back[k] + fore[k] < Apart) back[k] = fore[k] = 0f;
        }
        Eased(back);
        Eased(fore);
        for (int k = 0; k < n; k++)
        {
            if (back[k] + fore[k] < Apart) continue;
            int from = k;
            while (k + 1 < n && back[k + 1] + fore[k + 1] >= Apart) k++;
            if (k - from + 1 >= ShortestLedge) Laid(r, from, k, high, back, fore);
            else for (int j = from; j <= k; j++) back[j] = fore[j] = 0f;
        }
        for (int k = 0; k < n; k++)
        {
            if (back[k] <= 0f) continue;
            var p = Flat(r.line[k]) - r.outward[k] * back[k];
            r.line[k] = new Vector3(p.x, r.line[k].y, p.y);
        }
    }

    static void Eased(float[] shift)
    {
        for (int k = 1; k < shift.Length; k++) shift[k] = Mathf.Min(shift[k], shift[k - 1] + Eases);
        for (int k = shift.Length - 2; k >= 0; k--) shift[k] = Mathf.Min(shift[k], shift[k + 1] + Eases);
    }

    void Laid(EarthRun r, int from, int to, float[] high, float[] back, float[] fore)
    {
        var lower = new EarthRun { name = r.name, street = false, face = false };
        var tops = new float[to - from + 1];
        float most = 0f;
        for (int k = from; k <= to; k++) most = Mathf.Max(most, high[k]);
        int steps = Mathf.Max(2, Mathf.CeilToInt((most - Slack) / Highest));
        for (int k = from; k <= to; k++) tops[k - from] = r.line[k].y - Mathf.Min(Mathf.Max(high[k], 0.8f) / steps, Highest);
        for (int pass = 0; pass < 6; pass++)
            for (int k = 0; k < tops.Length; k++) tops[k] = (tops[Mathf.Max(0, k - 1)] + tops[k] * 2f + tops[Mathf.Min(tops.Length - 1, k + 1)]) * 0.25f;
        for (int k = from; k <= to; k++)
        {
            var p = Flat(r.line[k]) + r.outward[k] * fore[k];
            lower.line.Add(new Vector3(p.x, tops[k - from], p.y));
            lower.outward.Add(r.outward[k]);
        }
        int own = level.NextPad();
        var laid = new List<int>();
        for (int k = from; k < to; k++)
        {
            float far = (Flat(r.line[k + 1]) - Flat(r.line[k])).magnitude;
            for (float t = 0f; t < 1f; t += 0.2f / Mathf.Max(0.2f, far))
            {
                Vector2 on = Vector2.Lerp(Flat(r.line[k]), Flat(r.line[k + 1]), t), way = Vector2.Lerp(r.outward[k], r.outward[k + 1], t).normalized;
                float b = Mathf.Lerp(back[k], back[k + 1], t), f = Mathf.Lerp(fore[k], fore[k + 1], t), y = Mathf.Lerp(tops[k - from], tops[k - from + 1], t), top = Mathf.Lerp(r.line[k].y, r.line[k + 1].y, t);
                for (float off = -b; off <= f + 0.1f; off += 0.2f) Set(on + way * off, y, own, laid);
                for (float past = 0.1f; past < 1.6f; past += 0.25f) Under(on - way * (b + past), top + past * HillSlope);
            }
            stepped += far;
        }
        for (int k = from; k <= to; k++)
            for (float t = 0f; t < 1f; t += PlantEvery)
            {
                if (k == to && t > 0f) break;
                int next = Mathf.Min(to, k + 1);
                float b = Mathf.Lerp(back[k], back[next], t), f = Mathf.Lerp(fore[k], fore[next], t), across = Mathf.Lerp(-b + WallThick + 0.15f, f - 0.2f, Seeded.Unit(1801, Mathf.RoundToInt(r.line[k].x * 8f), Mathf.RoundToInt(r.line[k].z * 8f), Mathf.RoundToInt(t * 9f)));
                var at = Vector2.Lerp(Flat(r.line[k]), Flat(r.line[next]), t) + r.outward[k] * across;
                planted.Add(new Vector3(at.x, Mathf.Lerp(tops[k - from], tops[next - from], t), at.y));
            }
        foreach (int c in laid) ledges.Add(c);
        level.runs.Add(lower);
        if (level.held.Contains(r)) level.held.Add(lower);
    }

    void Set(Vector2 p, float y, int own, List<int> laid)
    {
        int c = level.ground.CellOf(p);
        if (!Free(p)) return;
        level.ground.v[c] = y;
        level.owner[c] = own;
        laid.Add(c);
    }

    void Under(Vector2 p, float most)
    {
        int c = level.ground.CellOf(p);
        if (level.owner[c] < 0) level.ground.v[c] = Mathf.Min(level.ground.v[c], most);
    }
}
