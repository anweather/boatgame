using System.Collections.Generic;
using UnityEngine;

// The walls of a fresh city's ground that nothing else stood (#1794): where the banks are laid (FreshBanks) and a step people dug is still too steep for grass, because a street, a house or another wall leaves a bank no room, the step is gathered into one upright face and a wall holds it, along the step as far as it is steep and no farther from a street, a house or a square than people walk (Among): the hill above, dug or not, is the hill's own. Living rock is left bare.
public sealed class LastWalls
{
    public const float Steep = 1.45f, Eases = 0.6f, Uphill = 1.25f, Downhill = 1.5f, WallHolds = 1.3f, OffAWall = 1f, Joins = 2.4f, HouseClear = 0.3f, SquareClear = 0.5f, Least = 1.35f, Shows = 0.75f, Walk = 0.5f, Fine = 0.25f, Dry = 1.7f, Dug = 0.05f, Among = 3f, Tallest = SteppedWalls.Highest;
    public const string Name = "the last wall";
    public const int Longest = 160, Shortest = 5, Alone = 8, Evened = 4, Beyond = 2;

    readonly Levelled level;
    readonly LandField ground;
    readonly List<SquareOblong> houses;
    readonly List<EarthRun> stood = new();

    public LastWalls(Levelled level, List<FreshPlot> plots)
    {
        this.level = level;
        ground = level.ground;
        houses = plots.ConvertAll(p => new SquareOblong(p.at, p.front, p.wide, p.deep));
        for (int o = 0; o < ground.v.Length; o++)
            if (Mathf.Abs(ground.v[o] - level.before.v[o]) > Dug && Asks(ground.At(o))) Stand(ground.At(o));
        foreach (var r in stood)
            if (Holds(r) < Shows) level.runs.Remove(r);
    }

    Vector2 Up(Vector2 p) => Rise(ground, p);

    static Vector2 Rise(LandField of, Vector2 p) => new(of[p + Vector2.right * Walk] - of[p - Vector2.right * Walk], of[p + Vector2.up * Walk] - of[p - Vector2.up * Walk]);

    bool Asks(Vector2 p) => ground.Holds(p + Vector2.one * 4f) && ground.Holds(p - Vector2.one * 4f) && ground[p] > Dry && Up(p).magnitude is var by && by > Steep && by > Rise(level.before, p).magnitude * 1.1f && !level.InAWall(p, WallHolds) && Clear(p) && WhereTheyLive(p);

    bool Clear(Vector2 p)
    {
        if (level.OnAWay(p)) return false;
        foreach (var h in houses)
            if ((h.mid - p).sqrMagnitude < 900f && h.Off(p) < HouseClear) return false;
        return !level.courts.Exists(c => c.Off(p) < SquareClear) && !level.corners.Exists(c => c.Off(p) < SquareClear);
    }

    bool WhereTheyLive(Vector2 p) => level.ways.Exists(w => w.Within(p, w.half + Among)) || level.courts.Exists(c => c.Reaches(p, Among)) || level.corners.Exists(c => c.Reaches(p, Among)) || houses.Exists(h => (h.mid - p).sqrMagnitude < 2500f && h.Off(p) < Among);

    float Eased(Vector2 p, Vector2 way, float most)
    {
        float t = Fine;
        while (t < most && Up(p + way * t).magnitude > Eases && Clear(p + way * t) && !level.InAWall(p + way * (t + Fine), OffAWall)) t += Fine;
        return t;
    }

    void Stand(Vector2 from)
    {
        var line = new List<Vector2> { from };
        foreach (int hand in new[] { 1, -1 })
        {
            var p = from;
            int past = 0;
            for (int k = 0; k < Longest && past < Beyond; k++)
            {
                var up = Up(p).normalized;
                p = Steepest(p + new Vector2(up.y, -up.x) * (hand * Walk));
                if (!Clear(p) || !ground.Holds(p + Vector2.one * 4f) || !ground.Holds(p - Vector2.one * 4f) || ground[p] < Dry || line.Exists(q => (q - p).sqrMagnitude < Walk * Walk * 0.25f)) break;
                past = Up(p).magnitude > Steep && !level.InAWall(p, WallHolds) && WhereTheyLive(p) ? 0 : past + 1;
                if (hand > 0) line.Add(p);
                else line.Insert(0, p);
            }
        }
        if (line.Count >= Alone || line.Count >= Shortest && (level.InAWall(line[0], Joins) || level.InAWall(line[^1], Joins))) Hold(line);
    }

    Vector2 Steepest(Vector2 p)
    {
        var up = Up(p).normalized;
        var best = p;
        float most = Up(p).magnitude;
        foreach (float t in new[] { -Fine, Fine })
            if (Up(p + up * t).magnitude is var by && by > most) (most, best) = (by, p + up * t);
        return best;
    }

    void Hold(List<Vector2> line)
    {
        int n = line.Count;
        float[] tops = new float[n], feet = new float[n];
        var mids = new Vector2[n];
        for (int k = 0; k < n; k++)
        {
            var up = Up(line[k]).normalized;
            float behind = Eased(line[k], up, Uphill), before = Eased(line[k], -up, Downhill);
            (tops[k], feet[k], mids[k]) = (ground[line[k] + up * behind], ground[line[k] - up * before], line[k] + up * ((behind - before) * 0.5f));
        }
        for (int pass = 0; pass < Evened; pass++)
        {
            Even(tops);
            Even(feet);
            for (int k = 1; k < n - 1; k++) mids[k] = (mids[k - 1] + mids[k] * 2f + mids[k + 1]) * 0.25f;
        }
        var run = new EarthRun { name = Name, street = false, face = false };
        float held = 0f;
        for (int k = 0; k < n; k++)
        {
            feet[k] = Mathf.Max(feet[k], tops[k] - Tallest);
            held += (tops[k] - feet[k]) / n;
            var along = (mids[Mathf.Min(n - 1, k + 1)] - mids[Mathf.Max(0, k - 1)]).normalized;
            var down = new Vector2(along.y, -along.x);
            if (Vector2.Dot(down, Up(line[k])) > 0f) down = -down;
            run.line.Add(new Vector3(mids[k].x, tops[k], mids[k].y));
            run.outward.Add(down);
        }
        if (held < Least) return;
        for (int k = 0; k < n; k++) Gathered(run, k, feet[k]);
        if (Turns(run))
        {
            run.line.Reverse();
            run.outward.Reverse();
        }
        level.runs.Add(run);
        stood.Add(run);
    }

    float Holds(EarthRun r)
    {
        float sum = 0f;
        for (int k = 0; k < r.line.Count; k++) sum += r.line[k].y - ground[new Vector2(r.line[k].x, r.line[k].z) + r.outward[k] * Levelled.FootAt];
        return sum / r.line.Count;
    }

    static bool Turns(EarthRun r)
    {
        int k = r.line.Count / 2;
        Vector2 along = new(r.line[k].x - r.line[k - 1].x, r.line[k].z - r.line[k - 1].z);
        return along.x * r.outward[k].y - along.y * r.outward[k].x > 0f;
    }

    static void Even(float[] v)
    {
        for (int k = 1; k < v.Length - 1; k++) v[k] = (v[k - 1] + v[k] * 2f + v[k + 1]) * 0.25f;
    }

    void Gathered(EarthRun run, int k, float foot)
    {
        Vector2 on = new(run.line[k].x, run.line[k].z), down = run.outward[k], side = new(down.y, -down.x);
        for (float along = -Fine; along <= Fine; along += Fine)
        {
            for (float t = Fine; t <= Downhill; t += Fine) Set(on + down * t + side * along, foot, false);
            for (float t = Fine; t <= Uphill; t += Fine) Set(on - down * t + side * along, run.line[k].y, true);
        }
    }

    void Set(Vector2 p, float y, bool up)
    {
        if (!Clear(p) || level.InAWall(p, OffAWall)) return;
        int c = ground.CellOf(p);
        ground.v[c] = up ? Mathf.Max(ground.v[c], y) : Mathf.Min(ground.v[c], y);
    }
}
