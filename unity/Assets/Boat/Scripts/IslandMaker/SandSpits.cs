using System.Collections.Generic;
using UnityEngine;

// What the sea lays down round a made island (experiment #1208, off by default; -sand-spits): a low spit of sand trailing off the island's downwind point by the steady belt wind at its place, curved back at its tip, and on a twin island a sandbar across the strait between its two lobes, awash at its middle, each ringed by a shelf of pale shallow water. Every number is from the island's seed. IslandShape lays it over its own ground when its recipe carries a sand wind.
public sealed class Sandbank
{
    public const float Crown = 0.3f, Slope = 0.06f, Shelf = 50f, Steep = 0.25f;

    public readonly List<Vector2> spine = new();
    public readonly List<float> top = new(), half = new();
    public Vector2 low, high;
    public float length, widest, highest;

    public void Close()
    {
        low = high = spine[0];
        highest = float.NegativeInfinity;
        for (int k = 0; k < spine.Count; k++)
        {
            low = Vector2.Min(low, spine[k]);
            high = Vector2.Max(high, spine[k]);
            widest = Mathf.Max(widest, half[k]);
            highest = Mathf.Max(highest, top[k]);
            if (k > 0) length += (spine[k] - spine[k - 1]).magnitude;
        }
    }

    static float Fall(float past) => Slope * past + Steep * Mathf.Max(0f, past - Shelf);

    public float Height(Vector2 p, float over)
    {
        var out_ = Vector2.Max(Vector2.Max(low - p, p - high), Vector2.zero);
        if (highest - Fall(Mathf.Max(0f, out_.magnitude - widest)) <= over) return float.NegativeInfinity;
        float best = float.NegativeInfinity;
        for (int k = 0; k < spine.Count - 1; k++)
        {
            var a = spine[k];
            var ab = spine[k + 1] - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
            float d = (p - (a + ab * t)).magnitude;
            float crest = Mathf.Lerp(top[k], top[k + 1], t), wide = Mathf.Lerp(half[k], half[k + 1], t);
            float h = d <= wide ? crest - Crown * (d / wide) * (d / wide) : crest - Crown - Fall(d - wide);
            best = Mathf.Max(best, h);
        }
        return best;
    }
}

public sealed class SandSpits
{
    public const string Flag = "-sand-spits";
    public static readonly bool On = CommandLine.Has(Flag);

    public const float LargestRadius = 300f, LeeLook = 45f, LeeInland = 8f, HighestRoot = 2.6f, LowestTop = 0.2f, HighestTop = 0.6f, TipTop = -0.15f, TipWidth = 0.6f, InLagoon = 0.7f, Fillet = 0.8f, SandDown = -1.5f, InsideReach = 100f, ShoalFrom = 12f;
    public const int Steps = 24;
    public static readonly Vector2 Long = new Vector2(0.2f, 0.8f), Curl = new Vector2(20f, 60f), BarEnds = new Vector2(0.2f, 0.4f), BarMiddle = new Vector2(-0.3f, 0.1f);

    public readonly Sandbank spit, bar;
    public readonly Vector2 wind, lee;

    public static bool Suits(IslandRecipe r) => !r.Grown && (r.radius <= LargestRadius || r.form == Landform.Twins);

    public SandSpits(IslandShape shape)
    {
        wind = shape.recipe.SandWind.normalized;
        if (shape.recipe.radius <= LargestRadius) spit = LaySpit(shape, out lee);
        if (shape.recipe.form == Landform.Twins) bar = LayBar(shape);
    }

    public bool Any => spit != null || bar != null;

    static float P(IslandShape shape, int k) => Seeded.Plan(shape.recipe.seed, k);

    static bool InTheReefsGap(IslandShape shape, Sandbank bank)
    {
        if (shape.recipe.reef == ReefKind.None) return false;
        var way = IslandShape.Compass(shape.beachBearings[0]);
        if (!ShoreOn(shape, way, out var shore)) return false;
        float from = shore.magnitude;
        for (int k = 0; k < bank.spine.Count; k++)
        {
            var p = bank.spine[k];
            if (Vector2.Dot(p, way) < from - bank.half[k] - ShoalFrom) continue;
            if (Mathf.Abs(p.x * way.y - p.y * way.x) < IslandShape.GapWidth * 0.5f + bank.half[k] + ShoalFrom) return true;
        }
        return false;
    }

    Sandbank LaySpit(IslandShape shape, out Vector2 root)
    {
        var recipe = shape.recipe;
        float best = float.NegativeInfinity, downwind = IslandShape.Bearing(wind);
        root = Vector2.zero;
        for (float b = -LeeLook; b <= LeeLook; b += 2f)
        {
            var way = IslandShape.Compass(downwind + b);
            if (!ShoreOn(shape, way, out var at)) continue;
            var inland = at - way * LeeInland;
            var ground = shape.GroundAt(inland);
            if (shape.Height(inland) > HighestRoot || (ground != IslandGround.Beach && ground != IslandGround.Low)) continue;
            float score = Vector2.Dot(at, wind) * Mathf.Cos(b * Mathf.Deg2Rad);
            if (score <= best) continue;
            best = score;
            root = at;
        }
        if (float.IsNegativeInfinity(best)) return null;
        float length = Mathf.Lerp(Long.x, Long.y, P(shape, 160)) * recipe.radius;
        if (recipe.reef != ReefKind.None) length = Mathf.Min(length, recipe.reefOut * InLagoon);
        length = Mathf.Min(length, recipe.Reach - InsideReach - root.magnitude);
        if (length <= 0f) return null;
        float curl = Mathf.Lerp(Curl.x, Curl.y, P(shape, 161)) * (P(shape, 162) < 0.5f ? 1f : -1f);
        float rootTop = Mathf.Lerp(LowestTop, HighestTop, P(shape, 163)), width = Mathf.Clamp(recipe.radius * 0.1f, 5f, 25f);
        float into = Mathf.Min(15f, length * 0.2f), step = (length + into) / Steps, turn = curl / (Steps * 0.4f) * Mathf.Deg2Rad;
        var bank = new Sandbank();
        var p = root - wind * into;
        var dir = wind;
        for (int k = 0; k <= Steps; k++)
        {
            float t = (float)k / Steps;
            bank.spine.Add(p);
            bank.top.Add(Mathf.Lerp(rootTop, TipTop, t * t));
            bank.half.Add(Mathf.Lerp(width, width * TipWidth, t));
            if (t >= 0.6f) dir = new Vector2(dir.x * Mathf.Cos(turn) - dir.y * Mathf.Sin(turn), dir.x * Mathf.Sin(turn) + dir.y * Mathf.Cos(turn));
            p += dir * step;
        }
        bank.Close();
        return InTheReefsGap(shape, bank) ? null : bank;
    }

    static bool ShoreOn(IslandShape shape, Vector2 way, out Vector2 at)
    {
        for (float t = shape.recipe.Reach; t > 0f; t -= 1f)
            if (shape.Height(way * t) > 0f)
            {
                at = way * t;
                return true;
            }
        at = Vector2.zero;
        return false;
    }

    Sandbank LayBar(IslandShape shape)
    {
        var recipe = shape.recipe;
        var axis = new Vector2(Mathf.Cos(recipe.turn), Mathf.Sin(recipe.turn));
        float off = recipe.radius * recipe.stretch * 0.42f;
        Vector2 a = -axis * off, b = axis * off;
        float from = -1f, to = -1f;
        int steps = Mathf.CeilToInt((b - a).magnitude);
        bool wasLand = true;
        for (int k = 0; k <= steps; k++)
        {
            bool land = shape.Height(Vector2.Lerp(a, b, (float)k / steps)) > 0f;
            if (wasLand && !land && from < 0f) from = (float)k / steps;
            if (!wasLand && land) to = (float)k / steps;
            wasLand = land;
        }
        if (from < 0f || to <= from) return null;
        Vector2 start = Vector2.Lerp(a, b, from - 0.02f), end = Vector2.Lerp(a, b, to + 0.02f);
        float gap = (end - start).magnitude, width = Mathf.Clamp(gap * 0.12f, 6f, 30f);
        var side = new Vector2(-axis.y, axis.x);
        if (Vector2.Dot(wind, side) < 0f) side = -side;
        float ends = Mathf.Lerp(BarEnds.x, BarEnds.y, P(shape, 170)), middle = Mathf.Lerp(BarMiddle.x, BarMiddle.y, P(shape, 171));
        var bank = new Sandbank();
        for (int k = 0; k <= Steps; k++)
        {
            float t = (float)k / Steps, bow = Mathf.Sin(Mathf.PI * t);
            bank.spine.Add(Vector2.Lerp(start, end, t) + side * gap * 0.15f * bow);
            bank.top.Add(Mathf.Lerp(ends, middle, bow));
            bank.half.Add(width);
        }
        bank.Close();
        return InTheReefsGap(shape, bank) ? null : bank;
    }

    public float Laid(Vector2 p, float over)
    {
        float h = float.NegativeInfinity;
        if (spit != null) h = spit.Height(p, over);
        if (bar != null) h = Mathf.Max(h, bar.Height(p, over));
        return h;
    }

    public float Over(Vector2 p, float own, ref float inland, ref bool lake)
    {
        float laid = Laid(p, own - Fillet);
        if (laid <= own - Fillet) return own;
        float near = Mathf.Max(Fillet - Mathf.Abs(own - laid), 0f), h = Mathf.Max(own, laid) + near * near / (4f * Fillet);
        if (h >= 0f && inland <= 0f) inland = Mathf.Max(0.01f, h / Sandbank.Slope);
        if (h >= IslandShape.LandFloor) lake = false;
        return h;
    }

    public float Beach(Vector2 p, float own) => own < 1f && Laid(p, SandDown) > SandDown ? 1f : own;
}
