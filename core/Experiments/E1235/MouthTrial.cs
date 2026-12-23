// Experiment #1235: a made island's river mouth as the waves would leave it, laid over a settled IslandShape's own ground. Beaten by the waves, a spit of sand from the upwind side across the mouth, the river turned behind it and out at its tip, a flat pond behind the bar; sheltered, a small fan as the grown home's deltas. Every number from the island's seed and the belt's wind.
using System.Collections.Generic;
using UnityEngine;

public enum MouthKind { Straight, Spit, Fan }

public sealed class MouthTrial
{
    public const float BeatenFrom = 0.35f, BehindReef = 0.2f, PondUp = 0.2f, Bank = 0.6f, FrontSlope = 0.12f, BackSlope = 0.3f, CrestHalf = 1.2f, CrestOut = 3f;
    public const float FanWidths = 5f, FanTop = 0.6f, FanFall = 1.4f, FanToReef = 0.5f, CliffMost = 0.5f, GapNear = 60f, LowBank = 0.5f, BankWide = 3f, Wall = 4f;

    public readonly IslandShape shape;
    public readonly MouthKind kind;
    public readonly string why = "";
    public readonly Vector2 mouth, seaward, along, wind;
    public readonly float width, facing, share, reefAway = float.NaN, opening = float.NaN, length, crest, fan;
    public readonly bool pass;
    public readonly List<Vector2> channel = new();
    public readonly Vector2 pondAt;
    public readonly float pondLong, pondWide;
    readonly float grade, reach, scale;
    readonly int seed;

    public float Beaten => share * Mathf.Max(0f, facing);

    float P(int k) => Seeded.Plan(seed, 1235 + k);

    public MouthTrial(IslandShape shape, Vector2 wind, float scale = 1f)
    {
        this.shape = shape;
        this.scale = scale;
        this.wind = wind;
        seed = shape.recipe.seed;
        var river = shape.rivers[0].plan.river;
        int last = river.Count - 1;
        while (last > 1 && shape.Natural(river[last - 1].at) <= 0f) last--;
        Vector2 dry = river[last - 1].at, wet = river[last].at;
        for (int k = 0; k < 20; k++)
        {
            var mid = (dry + wet) * 0.5f;
            if (shape.Natural(mid) > 0f) dry = mid;
            else wet = mid;
        }
        mouth = wet;
        width = 2f * river[last].halfWidth * scale;
        var uphill = new Vector2(Inland(mouth + new Vector2(4f, 0f)) - Inland(mouth - new Vector2(4f, 0f)), Inland(mouth + new Vector2(0f, 4f)) - Inland(mouth - new Vector2(0f, 4f))) / 8f;
        grade = Mathf.Max(uphill.magnitude, 0.2f);
        seaward = -uphill.normalized;
        along = new Vector2(-seaward.y, seaward.x);
        float drift = Vector2.Dot(wind, along);
        if (Mathf.Abs(drift) < 0.1f ? P(0) < 0.5f : drift < 0f) along = -along;
        facing = -Vector2.Dot(wind, seaward);
        share = Share(river, out reefAway, out opening, out pass);
        reach = 12f * width + 40f;
        if (shape.CliffAt(mouth, shape.BeachAt(mouth)) > CliffMost)
        {
            why = "cliffs at the mouth, no beach to move";
            return;
        }
        if (Beaten >= BeatenFrom)
        {
            kind = MouthKind.Spit;
            length = width * Mathf.Lerp(1f, 3f, P(1));
            crest = Mathf.Lerp(0.3f, 0.8f, P(2)) * scale;
            pondLong = (length + width) * 0.5f;
            pondWide = width * 0.8f;
            pondAt = new Vector2(length * 0.5f, -width * 1.1f);
            for (int k = 0; k < last; k++)
                if (Across(river[k].at) < -2.2f * width) channel.Add(river[k].at);
            var start = channel.Count > 0 ? At(channel[^1]) : new Vector2(0f, -2.2f * width);
            float back = -width * 0.5f - 0.5f, tip = width * 0.5f + length;
            foreach (var q in Bend(start, new Vector2(0f, pondAt.y), new Vector2(tip * 0.5f, back - width * 0.2f), new Vector2(tip, back), new Vector2(tip + width * 0.8f, back + width * 0.5f), new Vector2(tip + width, Skirt + 6f))) channel.Add(Place(q));
        }
        else
        {
            kind = MouthKind.Fan;
            fan = width * FanWidths * Mathf.Lerp(0.8f, 1.4f, P(3));
            if (!float.IsNaN(reefAway)) fan = Mathf.Min(fan, reefAway * FanToReef);
        }
    }

    float Skirt => (CrestOut + CrestHalf) * scale + crest / FrontSlope;

    static IEnumerable<Vector2> Bend(params Vector2[] at)
    {
        for (int k = 0; k < at.Length - 1; k++)
        {
            Vector2 a = at[Mathf.Max(0, k - 1)], b = at[k], c = at[k + 1], d = at[Mathf.Min(at.Length - 1, k + 2)];
            for (int s = 1; s <= 8; s++)
            {
                float t = s / 8f;
                yield return 0.5f * (b * 2f + (c - a) * t + (a * 2f - b * 5f + c * 4f - d) * (t * t) + (b * 3f - a - c * 3f + d) * (t * t * t));
            }
        }
    }

    float Share(List<RiverPoint> river, out float away, out float open, out bool byPass)
    {
        away = open = float.NaN;
        byPass = false;
        if (shape.recipe.reef == ReefKind.None) return 1f;
        float given = shape.riverPass;
        shape.riverPass = float.NaN;
        var line = river.ConvertAll(r => r.at);
        shape.ReefOffMouth(line, out var at);
        shape.riverPass = given;
        if (at == line[^1]) return 1f;
        away = (at - mouth).magnitude;
        float gap = Mathf.Abs(Mathf.DeltaAngle(IslandShape.Bearing(at), shape.beachBearings[0])) * Mathf.Deg2Rad * at.magnitude;
        if (gap < GapNear) open = away + gap;
        if (!float.IsNaN(given))
        {
            open = away;
            byPass = true;
        }
        return float.IsNaN(open) ? BehindReef : BehindReef + (1f - BehindReef) * Mathf.Sqrt(IslandShape.GapWidth / (IslandShape.GapWidth + open));
    }

    float Inland(Vector2 p)
    {
        shape.Natural(p, out float inland, out _);
        return inland;
    }

    public float Across(Vector2 p) => (Inland(mouth) - Inland(p)) / grade;

    Vector2 At(Vector2 p) => new(Vector2.Dot(p - mouth, along), Across(p));

    public Vector2 Place(Vector2 q)
    {
        var p = mouth + along * q.x + seaward * q.y;
        for (int k = 0; k < 6; k++) p += seaward * (q.y - Across(p));
        return p;
    }

    public bool Touches(Vector2 p) => kind != MouthKind.Straight && (p - mouth).sqrMagnitude < reach * reach;

    float Sand(Vector2 q)
    {
        float root = -3f * width, tip = width * 0.5f + length;
        float to = Mathf.Clamp(q.x, root, tip), past = Mathf.Abs(q.x - to);
        float top = crest * (1f - 0.35f * IslandShape.Edge(tip * 0.5f, tip, to));
        float crestAt = Mathf.Lerp(-CrestHalf * scale, CrestOut * scale, IslandShape.Edge(root, -width * 0.5f, to));
        float off = q.y - crestAt, side = Mathf.Max(0f, Mathf.Abs(off) - CrestHalf * scale);
        float down = Mathf.Sqrt(side * side + past * past);
        return top - down * (off > 0f ? FrontSlope : BackSlope);
    }

    float InPond(Vector2 q) => new Vector2((q.x - pondAt.x) / pondLong, (q.y - pondAt.y) / pondWide).magnitude;

    float ToChannel(Vector2 p, out float level)
    {
        float best = float.MaxValue;
        int at = 1;
        for (int k = 1; k < channel.Count; k++)
        {
            var ab = channel[k] - channel[k - 1];
            float t = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - channel[k - 1], ab) / ab.sqrMagnitude) : 0f;
            float d = (channel[k - 1] + ab * t - p).sqrMagnitude;
            if (d >= best) continue;
            best = d;
            at = k;
        }
        level = PondUp * (1f - IslandShape.Edge(channel.Count - 24, channel.Count - 8, at));
        return Mathf.Sqrt(best);
    }

    public float Height(Vector2 p) => Height(p, shape.Height(p), out _);

    public float Height(Vector2 p, float h, out IslandGround? ground)
    {
        ground = null;
        if (!Touches(p)) return h;
        var q = At(p);
        if (kind == MouthKind.Fan)
        {
            float laid = Fan(p, q, h);
            if (laid > h) ground = laid > 0f ? IslandGround.Beach : IslandGround.Shallows;
            return Mathf.Max(h, laid);
        }
        float sand = Sand(q);
        float was = h;
        if (sand > h)
        {
            h = sand;
            ground = h > 0f ? IslandGround.Beach : h > -4f ? IslandGround.Shallows : IslandGround.Deep;
        }
        float d = ToChannel(p, out float level), half = width * 0.5f;
        float inPond = InPond(q);
        if (q.y < -2.2f * width) return d <= half + LowBank && h < PondUp && was >= 0f ? PondUp : h;
        float cut = level + Up(d - half);
        if (inPond < 1.6f) cut = Mathf.Min(cut, PondUp + Up((inPond - 1f) * pondWide));
        bool wet = d <= half + LowBank || inPond <= 1f || (q.y < 0f && Mathf.Abs(q.x) < width);
        if (cut < h || (h < level && wet && was >= 0f))
        {
            h = Mathf.Max(Mathf.Min(cut, h), inPond <= 1f && d > half ? PondUp : level);
            if (h <= PondUp + 0.01f) ground = IslandGround.River;
            else if (h < 0.9f) ground = IslandGround.Beach;
        }
        return h;
    }

    static float Up(float past) => Mathf.Clamp(past, 0f, BankWide) * Bank + Mathf.Max(0f, past - BankWide) * Wall;

    float Fan(Vector2 p, Vector2 q, float h)
    {
        float k = Mathf.Clamp01(q.y / fan);
        if (q.y < -fan * 0.4f) return h;
        float spread = fan * (0.35f + 0.55f * k);
        float r = Mathf.Sqrt(Mathf.Pow(Mathf.Max(0f, q.y) / fan, 2f) + Mathf.Pow(q.x / spread, 2f)) + shape.Noise(p * (4.5f / fan)) * 0.35f;
        float lobe = (1f - IslandShape.Edge(0.55f, 1.05f, r)) * IslandShape.Edge(-4f, 2f, q.y);
        if (lobe <= 0f) return h;
        float top = FanTop - FanFall * k + shape.Noise(p * (8.1f / fan)) * 0.2f;
        float half = width * 0.5f;
        top = Mathf.Min(top, Mathf.Max(0f, Mathf.Abs(q.x) - half) * Bank + Mathf.Min(0f, top));
        return top > h ? Mathf.Lerp(h, top, lobe) : h;
    }

    public IslandGround GroundAt(Vector2 p, float step = 2f)
    {
        float h = Height(p, shape.Height(p), out var laid);
        if (!laid.HasValue && (h < 0f || h == shape.Height(p))) return shape.GroundAt(p);
        if (laid == IslandGround.Shallows || laid == IslandGround.Deep || laid == IslandGround.River) return laid.Value;
        float gx = Height(p + new Vector2(step, 0f)) - Height(p - new Vector2(step, 0f)), gz = Height(p + new Vector2(0f, step)) - Height(p - new Vector2(0f, step));
        float slope = Mathf.Sqrt(gx * gx + gz * gz) / (2f * step);
        if (!laid.HasValue) return h <= PondUp + 0.01f ? IslandGround.River : shape.LandAt(p, h, slope, shape.BeachAt(p));
        return slope > IslandShape.CliffSlope ? IslandGround.Cliff : laid.Value;
    }
}
