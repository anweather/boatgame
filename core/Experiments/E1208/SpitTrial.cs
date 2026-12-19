// IslandShape's Height and GroundAt copied for #1208 with what the sea lays down added on top: a spit of sand trailing off the island's downwind point (from the belt wind at its place), curved back at its tip and ringed by a shelf of shallow water, and a bar of sand across the strait between a twin island's two lobes, awash at its middle; every number from the island's seed.
using System.Collections.Generic;
using UnityEngine;

public sealed class Sandbank
{
    public readonly List<Vector2> spine = new();
    public readonly List<float> top = new(), half = new();
    public Vector2 low, high;
    public float length;

    public void Close(float shelf)
    {
        low = high = spine[0];
        float most = 0f;
        foreach (var h in half) most = Mathf.Max(most, h);
        foreach (var p in spine)
        {
            low = Vector2.Min(low, p);
            high = Vector2.Max(high, p);
        }
        low -= Vector2.one * (most + shelf);
        high += Vector2.one * (most + shelf);
        for (int k = 1; k < spine.Count; k++) length += (spine[k] - spine[k - 1]).magnitude;
    }

    public float Height(Vector2 p, float slope)
    {
        if (p.x < low.x || p.y < low.y || p.x > high.x || p.y > high.y) return float.NegativeInfinity;
        float best = float.NegativeInfinity;
        for (int k = 0; k < spine.Count - 1; k++)
        {
            var a = spine[k];
            var ab = spine[k + 1] - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
            float d = (p - (a + ab * t)).magnitude;
            float crest = Mathf.Lerp(top[k], top[k + 1], t), hw = Mathf.Lerp(half[k], half[k + 1], t);
            float x = d - hw;
            float h = x <= 0f ? crest - SpitTrial.Crown * (d / hw) * (d / hw) : crest - SpitTrial.Crown - slope * x - SpitTrial.Steep * Mathf.Max(0f, x - SpitTrial.Shelf);
            best = Mathf.Max(best, h);
        }
        return best;
    }
}

public sealed class SpitTrial
{
    public const float Crown = 0.3f, Slope = 0.06f, Shelf = 50f, Steep = 0.25f, Margin = 220f, LeeLook = 45f, LeeInland = 8f, LowestRoot = 0.2f, HighestRoot = 0.6f, TipTop = -0.15f, TipWidth = 0.6f, InLagoon = 0.7f, Fillet = 0.8f;
    public static readonly Vector2 Long = new Vector2(0.2f, 0.8f), Curl = new Vector2(20f, 60f), BarEnds = new Vector2(0.2f, 0.4f), BarMiddle = new Vector2(-0.3f, 0.1f);

    public readonly IslandShape shape;
    public readonly IslandRecipe recipe;
    public readonly Vector2 wind;
    public Sandbank spit, bar;
    public Vector2 lee;
    public string why = "";

    public SpitTrial(IslandShape shape, Vector2 windToward, bool spits, bool bars)
    {
        this.shape = shape;
        recipe = shape.recipe;
        wind = windToward.normalized;
        if (spits) LaySpit();
        if (bars && recipe.form == Landform.Twins) LayBar();
    }

    float P(int k) => Seeded.Plan(recipe.seed, k);

    void LaySpit()
    {
        float best = float.NegativeInfinity;
        bool found = false;
        float downwind = IslandShape.Bearing(wind);
        for (float b = -LeeLook; b <= LeeLook; b += 2f)
        {
            var way = IslandShape.Compass(downwind + b);
            if (!ShoreOn(way, out var at)) continue;
            var inland = at - way * LeeInland;
            float h = shape.Height(inland);
            var g = shape.GroundAt(inland);
            if (h > 2.6f || (g != IslandGround.Beach && g != IslandGround.Low)) continue;
            float score = Vector2.Dot(at, wind) * Mathf.Cos(b * Mathf.Deg2Rad);
            if (score > best)
            {
                best = score;
                lee = at;
                found = true;
            }
        }
        if (!found)
        {
            why = "no low shore within 45 degrees of downwind";
            return;
        }
        float length = Mathf.Lerp(Long.x, Long.y, P(160)) * recipe.radius;
        if (recipe.reef != ReefKind.None) length = Mathf.Min(length, recipe.reefOut * InLagoon);
        float curl = Mathf.Lerp(Curl.x, Curl.y, P(161)) * (P(162) < 0.5f ? 1f : -1f);
        float rootTop = Mathf.Lerp(LowestRoot, HighestRoot, P(163));
        float width = Mathf.Clamp(recipe.radius * 0.1f, 5f, 25f);
        spit = new Sandbank();
        var p = lee - wind * Mathf.Min(15f, length * 0.2f);
        var dir = wind;
        int n = 24;
        float stepLen = (length + Mathf.Min(15f, length * 0.2f)) / n;
        for (int k = 0; k <= n; k++)
        {
            float t = (float)k / n;
            spit.spine.Add(p);
            spit.top.Add(Mathf.Lerp(rootTop, TipTop, t * t));
            spit.half.Add(Mathf.Lerp(width, width * TipWidth, t));
            if (t >= 0.6f)
            {
                float turn = curl / (n * 0.4f) * Mathf.Deg2Rad;
                dir = new Vector2(dir.x * Mathf.Cos(turn) - dir.y * Mathf.Sin(turn), dir.x * Mathf.Sin(turn) + dir.y * Mathf.Cos(turn));
            }
            p += dir * stepLen;
        }
        spit.Close(Margin);
    }

    bool ShoreOn(Vector2 way, out Vector2 at)
    {
        for (float t = recipe.Reach; t > 0f; t -= 1f)
            if (shape.Height(way * t) > 0f)
            {
                at = way * t;
                return true;
            }
        at = Vector2.zero;
        return false;
    }

    void LayBar()
    {
        float c = Mathf.Cos(recipe.turn), s = Mathf.Sin(recipe.turn);
        var axis = new Vector2(c, s);
        float off = recipe.radius * recipe.stretch * 0.42f;
        var a = -axis * off;
        var b = axis * off;
        float from = -1f, to = -1f;
        int steps = Mathf.CeilToInt((b - a).magnitude);
        bool wasLand = true;
        for (int k = 0; k <= steps; k++)
        {
            var q = Vector2.Lerp(a, b, (float)k / steps);
            bool land = shape.Height(q) > 0f;
            if (wasLand && !land && from < 0f) from = (float)k / steps;
            if (!wasLand && land) to = (float)k / steps;
            wasLand = land;
        }
        if (from < 0f || to < 0f || to <= from)
        {
            why += (why.Length > 0 ? "; " : "") + "its lobes join";
            return;
        }
        var e1 = Vector2.Lerp(a, b, from - 0.02f);
        var e2 = Vector2.Lerp(a, b, to + 0.02f);
        float gap = (e2 - e1).magnitude;
        float sag = Vector2.Dot(wind, new Vector2(-axis.y, axis.x)) >= 0f ? 1f : -1f;
        var side = new Vector2(-axis.y, axis.x) * sag;
        float ends = Mathf.Lerp(BarEnds.x, BarEnds.y, P(170)), middle = Mathf.Lerp(BarMiddle.x, BarMiddle.y, P(171));
        float width = Mathf.Clamp(gap * 0.12f, 6f, 30f);
        bar = new Sandbank();
        int n = 24;
        for (int k = 0; k <= n; k++)
        {
            float t = (float)k / n, bow = Mathf.Sin(Mathf.PI * t);
            bar.spine.Add(Vector2.Lerp(e1, e2, t) + side * gap * 0.15f * bow);
            bar.top.Add(Mathf.Lerp(ends, middle, bow));
            bar.half.Add(width);
        }
        bar.Close(Margin);
    }

    public float Laid(Vector2 p)
    {
        float h = float.NegativeInfinity;
        if (spit != null) h = Mathf.Max(h, spit.Height(p, Slope));
        if (bar != null) h = Mathf.Max(h, bar.Height(p, Slope));
        return h;
    }

    public float Height(Vector2 p) => Joined(shape.Height(p), Laid(p));

    public static float Joined(float own, float laid)
    {
        float near = Mathf.Max(Fillet - Mathf.Abs(own - laid), 0f);
        return Mathf.Max(own, laid) + near * near / (4f * Fillet);
    }

    public IslandGround GroundAt(Vector2 p, float step = 2f)
    {
        float own = shape.Height(p, out float inland, out _), laid = Laid(p), h = Joined(own, laid);
        if (laid <= own - Fillet) return shape.GroundAt(p, step);
        if (h >= 0f) return own > 0f && laid <= own ? shape.GroundAt(p, step) : IslandGround.Beach;
        if (laid <= own) return shape.GroundAt(p, step);
        if (shape.ReefAt(p, inland) > 0.5f) return IslandGround.Reef;
        return laid > -4f ? IslandGround.Shallows : IslandGround.Deep;
    }
}
