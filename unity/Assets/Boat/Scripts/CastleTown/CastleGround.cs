using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The ground as the castle town's people made it (#1824): streets levelled across, squares and the castle's ward levelled, moats and the boats' basin dug, the stream led. Heights on a grid of 2 m over the town; the untouched land beyond it.
public sealed class CastleGround
{
    public const float Cell = 2f, West = -480f, East = 580f, South = -320f, North = 320f;
    public const int Wide = 531, Deep = 321;
    public const float QuayTop = 2.1f, SquareLean = 0.55f, GradeStep = 3f;

    readonly CastlePlan plan;
    readonly CastleRecipe recipe;
    readonly float[] high = new float[Wide * Deep], soft = new float[Wide * Deep];
    readonly Dictionary<CastlePlan.Way, float[]> grades = new();

    public CastleGround(CastlePlan plan)
    {
        this.plan = plan;
        recipe = plan.recipe;
        Parallel.For(0, Deep, j =>
        {
            for (int i = 0; i < Wide; i++) soft[j * Wide + i] = Softened(Place(i, j));
        });
        foreach (var s in plan.squares) s.level = Smooth(s.Middle);
        foreach (var g in plan.gates) g.level = g.ofCastle ? recipe.castle.ground : Smooth(g.at + g.outward * (g.spans * 0.5f)) + (g.wet ? 0.4f : 0.2f);
        foreach (var w in plan.ways) grades[w] = Grade(w);
        StreamTop(0f);
        Parallel.For(0, Deep, j =>
        {
            for (int i = 0; i < Wide; i++) high[j * Wide + i] = Worked(Place(i, j));
        });
    }

    static Vector2 Place(int i, int j) => new(West + i * Cell, South + j * Cell);

    float Softened(Vector2 p)
    {
        float raw = plan.land.High(p), edge = Mathf.Clamp01(Mathf.Min(Mathf.Min(p.x - West, East - p.x), Mathf.Min(p.y - South, North - p.y)) / 40f), sum = 0f;
        if (edge <= 0f || plan.land.Inland(p) < 16f) return raw;
        for (int k = 0; k < 12; k++) sum += plan.land.High(p + new Vector2(Mathf.Cos(k * 0.5236f), Mathf.Sin(k * 0.5236f)) * (k % 2 == 0 ? 7f : 14f));
        return Mathf.Lerp(raw, sum / 12f, edge);
    }

    static float Asked(float[] of, Vector2 p)
    {
        float u = Mathf.Clamp((p.x - West) / Cell, 0f, Wide - 1.001f), v = Mathf.Clamp((p.y - South) / Cell, 0f, Deep - 1.001f);
        int i = (int)u, j = (int)v, k = j * Wide + i;
        float s = u - i, t = v - j;
        return Mathf.LerpUnclamped(Mathf.LerpUnclamped(of[k], of[k + 1], s), Mathf.LerpUnclamped(of[k + Wide], of[k + Wide + 1], s), t);
    }

    public static bool Near(Vector2 p) => p.x > West && p.x < East && p.y > South && p.y < North;

    public float High(Vector2 p) => Near(p) ? Asked(high, p) : plan.land.High(p);

    public float Smooth(Vector2 p) => Near(p) ? Asked(soft, p) : plan.land.High(p);

    public float At(int i, int j) => high[j * Wide + i];

    public static float Ease(float from, float to, float x) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((x - from) / (to - from)));

    public static bool WetSide(CastleRecipe recipe, Vector2 at) => at.x > 300f;

    float Worked(Vector2 p)
    {
        float h = Asked(soft, p);
        h = Warded(p, Docked(p, h));
        h = Walked(p, h);
        h = Mathf.Lerp(Squared(p, h, 7f), h, OnMain(p));
        h = Ditched(p, h);
        return Streamed(p, h);
    }

    float OnMain(Vector2 p)
    {
        float most = 0f;
        foreach (var w in plan.ways)
            if (w.main) most = Mathf.Max(most, Ease(w.half + 5f, w.half, w.line.Off(p)));
        return most;
    }

    float Squared(Vector2 p, float h, float reach)
    {
        foreach (var s in plan.squares)
        {
            float off = CastleLine.Holds(s.ring, p) ? 0f : Round(s.ring, p);
            if (off < reach) h = Mathf.Lerp(Mathf.Lerp(s.level, Asked(soft, p), SquareLean), h, Ease(0.5f, reach, off));
        }
        return h;
    }

    static float Round(Vector2[] ring, Vector2 p)
    {
        float least = float.MaxValue;
        for (int k = 0; k < ring.Length; k++)
        {
            Vector2 a = ring[k], d = ring[(k + 1) % ring.Length] - a;
            least = Mathf.Min(least, (p - a - d * Mathf.Clamp01(Vector2.Dot(p - a, d) / d.sqrMagnitude)).magnitude);
        }
        return least;
    }

    float Docked(Vector2 p, float h)
    {
        if (p.x < 370f || Mathf.Abs(p.y) > 125f) return h;
        float level = Mathf.Lerp(h, p.x > 424f ? QuayTop : Mathf.Min(h, QuayTop + Mathf.Max(0f, 430f - p.x) * 0.13f), Ease(372f, 436f, p.x) * Ease(125f, 112f, Mathf.Abs(p.y)));
        var b = recipe.docks.basin;
        if (p.x > b[0] && p.x < 494f && p.y > b[1] && p.y < b[3]) return -2.8f;
        if (p.x > 489.5f) return Mathf.Min(h, -1.6f - Mathf.Clamp((p.x - 489f) * 0.06f, 0f, 3f));
        return level;
    }

    float Walked(Vector2 p, float h)
    {
        float most = 0f, sum = 0f, weight = 0f;
        foreach (var w in plan.ways)
        {
            float off = w.line.Off(p, out float metres, out _);
            if (off > w.half + Shoulder(w)) continue;
            float much = Ease(w.half + Shoulder(w), w.half - 0.2f, off);
            if (much <= 0f) continue;
            float strong = much * much * (w.main ? 9f : w.alley ? 0.4f : 1f);
            float level = Graded(w, metres);
            sum += level * strong;
            weight += strong;
            most = Mathf.Max(most, much);
        }
        return weight > 0f ? Mathf.Lerp(h, sum / weight, most) : h;
    }

    static float Shoulder(CastlePlan.Way w) => w.alley ? 1.6f : w.main ? 6f : 3.5f;

    float Graded(CastlePlan.Way w, float metres)
    {
        if (!grades.TryGetValue(w, out float[] made)) grades[w] = made = Grade(w);
        float t = Mathf.Clamp(metres / GradeStep, 0f, made.Length - 1.001f);
        return Mathf.Lerp(made[(int)t], made[(int)t + 1], t - (int)t);
    }

    float[] Grade(CastlePlan.Way w)
    {
        int many = Mathf.Max(2, Mathf.CeilToInt(w.line.Length / GradeStep) + 1);
        float step = w.line.Length / (many - 1), most = w.main ? 0.115f : w.track ? 0.27f : 0.17f;
        var made = new float[many];
        for (int k = 0; k < many; k++) made[k] = Along(w.line.At(Mathf.Min(k * GradeStep, w.line.Length)));
        for (int turn = 0; turn < 4000 && (turn < 30 || Steepest(made) > most * step); turn++)
            for (int k = 1; k < many - 1; k++) made[k] = Mathf.Lerp(made[k], (made[k - 1] + made[k + 1]) * 0.5f, 0.9f);
        return made;
    }

    static float Steepest(float[] of)
    {
        float most = 0f;
        for (int k = 1; k < of.Length; k++) most = Mathf.Max(most, Mathf.Abs(of[k] - of[k - 1]));
        return most;
    }

    float Along(Vector2 p) => Warded(p, Squared(p, Docked(p, Asked(soft, p)), 7f));

    float Warded(Vector2 p, float h)
    {
        if (p.x > -40f) return h;
        float off = plan.holdWall.Off(p);
        bool inside = plan.InHold(p) || p.x < plan.holdRing[0].x && Mathf.Abs(p.y) < plan.holdRing[0].y;
        float beyond = inside ? 0f : off;
        float inland = plan.land.Inland(p), keep = Ease(11f, 7f, inland);
        float level = Mathf.Lerp(recipe.castle.ground, h, Ease(14f, 44f, beyond));
        return Mathf.Lerp(level, Mathf.Min(h, level), keep);
    }

    public float DitchOut(Vector2 p, bool ofCastle)
    {
        var wall = ofCastle ? plan.holdWall : plan.townWall;
        if (CastleLine.Holds(wall.points, p)) return -1f;
        return wall.Off(p);
    }

    const float RampWide = 4.2f, RampSlope = 0.5f, RampFalls = 1.1f, RampLevel = 3f, RampClear = 9f, RampFromGate = 16f;

    float Ramped(Vector2 p, CastleLine wall, float fromTheBank, float deep)
    {
        if (fromTheBank > RampWide) return 0f;
        wall.Off(p, out float metres, out _);
        int side = 0;
        while (side + 2 < wall.along.Length && wall.along[side + 1] < metres) side++;
        float run = deep / RampSlope, from = wall.along[side] + RampClear, to = wall.along[side + 1] - RampClear;
        if (to - from < run + RampLevel + deep / RampFalls || side % 2 != 0) return 0f;
        foreach (var g in plan.gates)
            if ((g.at - wall.At((from + to) * 0.5f)).magnitude < (to - from) * 0.5f + RampFromGate) return 0f;
        return Mathf.Min(Mathf.Clamp01((metres - from) / run), Mathf.Clamp01(1f - (metres - from - run - RampLevel) * RampFalls / deep));
    }

    float Ditched(Vector2 p, float h)
    {
        float castle = DitchOut(p, true), from = 0.3f;
        bool front = p.x > plan.holdRing[0].x - 40f;
        if (castle > from && castle < recipe.castle.thick * 0.5f + 1.2f + recipe.castle.ditch && front) return Mathf.Lerp(Mathf.Min(h, recipe.castle.ground - recipe.castle.deep), h, Ramped(p, plan.holdWall, recipe.castle.thick * 0.5f + 1.2f + recipe.castle.ditch - castle, recipe.castle.deep));
        if (castle >= 0f && castle < 22f && front) return h;
        float town = DitchOut(p, false), near = 0.3f, wide = recipe.town.thick * 0.5f + 0.9f + recipe.town.ditch;
        if (town < 0f || town > wide + 26f) return h;
        plan.townWall.Off(p, out float metres, out _);
        Vector2 at = plan.townWall.At(metres);
        if (WetSide(recipe, at))
        {
            float bank = recipe.town.water + 1.1f;
            if (town > near && town < near + wide) return recipe.town.water - 2.2f;
            return town <= near ? Mathf.Max(h, bank) : Mathf.Lerp(bank, h, Ease(near + wide + 5f, near + wide + 24f, town));
        }
        return town > near && town < near + wide ? Mathf.Lerp(Mathf.Min(h, Asked(soft, at + (p - at).normalized * (near + wide * 0.6f)) - recipe.town.deep), h, Ramped(p, plan.townWall, near + wide - town, recipe.town.deep)) : h;
    }

    public const float StreamHalf = 1.9f;

    float Streamed(Vector2 p, float h)
    {
        var line = plan.land.stream;
        float off = line.Off(p, out float metres, out _);
        if (off > StreamHalf + 4f || plan.land.Inland(p) < 2f) return h;
        float bed = StreamTop(metres) - 0.55f;
        bool town = plan.InTown(p);
        return Mathf.Lerp(Mathf.Min(bed, h), h, Ease(StreamHalf + (town ? 0.1f : 0.3f), StreamHalf + (town ? 1.9f : 4f), off));
    }

    float[] tops;

    public float StreamTop(float metres)
    {
        var line = plan.land.stream;
        if (tops == null)
        {
            var made = new float[Mathf.CeilToInt(line.Length / 4f) + 2];
            float last = float.MaxValue;
            for (int k = 0; k < made.Length; k++)
            {
                Vector2 at = line.At(k * 4f);
                float top = Asked2(at) - (plan.InTown(at) ? 1.5f : 0.9f);
                if (DitchOut(at, false) is > 0f and < 14f && WetSide(recipe, at)) top = recipe.town.water;
                last = made[k] = Mathf.Max(-0.05f, Mathf.Min(last - 0.01f, top));
            }
            tops = made;
        }
        float t = Mathf.Clamp(metres / 4f, 0f, tops.Length - 1.001f);
        return Mathf.Lerp(tops[(int)t], tops[(int)t + 1], t - (int)t);
    }

    float Asked2(Vector2 p) => Near(p) ? Docked(p, Asked(soft, p)) : plan.land.High(p);

    public void UnderHouses(IEnumerable<CastlePlan.Plot> plots)
    {
        foreach (var plot in plots) Under(plot, (plot.wide + plot.deep) * 0.5f + 2f);
    }

    void Under(CastlePlan.Plot plot, float reach)
    {
        for (int j = Mathf.Max(0, Mathf.FloorToInt((plot.at.y - reach - South) / Cell)); j < Mathf.Min(Deep, (plot.at.y + reach - South) / Cell); j++)
            for (int i = Mathf.Max(0, Mathf.FloorToInt((plot.at.x - reach - West) / Cell)); i < Mathf.Min(Wide, (plot.at.x + reach - West) / Cell); i++)
                if (plot.Holds(Place(i, j), 0.1f)) high[j * Wide + i] = Mathf.Min(high[j * Wide + i], plot.floor - 0.12f);
    }
}
