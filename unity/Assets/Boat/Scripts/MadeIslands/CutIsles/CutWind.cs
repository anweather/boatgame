using UnityEngine;

// The wind in an island cut in two (brief 421), a plain sum of the open wind, the cut and the shared clock, no chance in it (D2), laid over the wind shadow the whole island casts (WindShadow): between the walls the wind runs along the cut, whichever of its two ways the open wind leans to, stronger where the cut is narrow, and leaves the far mouth as a tongue that widens and dies out; a wind square to the cut leaves it still, but for single gusts that fall over the upwind edge, cross the water and are gone, each seen beforehand as a dark patch on the water below the edge. The swell goes in with the wind and dies at the bend. Its signs, all readable from outside: the paws on the water at the mouth the wind leaves by, the way the grass lies along the rim, the birds that hang over it. Metres from the island's middle, the wind in the game's levels.
public sealed class CutWind
{
    public const float AlongFrom = 0.2f, AlongWhole = 0.62f, StillLeft = 0.1f, LeastSqueezed = 1.12f, MostSqueezed = 1.55f, WideMouth = 34f, Soft = 7f, TongueLong = 300f, DrawnInLong = 70f, Spreads = 0.17f, RuffledFrom = 1.08f;
    public const float FallsEvery = 46f, FallsRuns = 15f, WarnsFor = 4f, FallHalf = 24f, FallStrength = 0.75f, FallsAt = 1.6f, FallsWhole = 3f, SwellLeft = 0.06f, OverTheRim = 1.25f;

    readonly CutIsle isle;

    public CutWind(CutIsle isle) => this.isle = isle;

    static float Edge(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    public Vector2 WayAt(float v)
    {
        var way = isle.At(isle.Mid(v + 4f), v + 4f) - isle.At(isle.Mid(v - 4f), v - 4f);
        return way.normalized;
    }

    public float AlongShare(Vector2 wind) => wind.sqrMagnitude < 1e-8f ? 0f : Edge(AlongFrom, AlongWhole, Mathf.Abs(Vector2.Dot(wind.normalized, isle.along)));

    public float Wide(float v)
    {
        float held = Mathf.Clamp(v, -isle.longHalf, isle.longHalf), mid = isle.Mid(held);
        return 0.5f * (isle.HalfWide(mid + 1f, held, 4f) + isle.HalfWide(mid - 1f, held, 4f));
    }

    public float Squeezed(float v) => Mathf.Clamp(Mathf.Sqrt(WideMouth / Wide(v)), LeastSqueezed, MostSqueezed);

    public float InTheCut(Vector2 at, Vector2 wind)
    {
        var (u, v) = isle.In(at);
        float past = Mathf.Abs(v) - isle.longHalf, off = Mathf.Abs(u - isle.Mid(v));
        float wide = Wide(v) + Soft + Spreads * Mathf.Max(0f, past), share = 1f - Edge(wide - Soft, wide + Soft, off);
        if (past <= 0f) return share;
        bool leaves = Vector2.Dot(wind, isle.along) * v > 0f;
        return share * AlongShare(wind) * (1f - Edge(0f, leaves ? TongueLong : DrawnInLong, past));
    }

    public Vector2 At(Vector2 at, Vector2 open, Vector2 shadowed, double now)
    {
        float inside = InTheCut(at, open);
        if (inside <= 0f) return shadowed;
        var (_, v) = isle.In(at);
        float along = AlongShare(open), strong = open.magnitude;
        var through = WayAt(Mathf.Clamp(v, -isle.longHalf, isle.longHalf)) * (Mathf.Sign(Vector2.Dot(open, isle.along)) * strong * Squeezed(v));
        var between = Vector2.Lerp(open * StillLeft, through, along);
        between += (1f - along) * Fallen(at, open, now).gust * strong * FallStrength * open.normalized;
        return Vector2.Lerp(shadowed, between, inside);
    }

    public (float gust, float dark) Fallen(Vector2 at, Vector2 open, double now)
    {
        float strong = Edge(FallsAt, FallsWhole, open.magnitude);
        if (strong <= 0f || Mathf.Abs(isle.In(at).v) > isle.longHalf) return (0f, 0f);
        double slots = System.Math.Floor(now / FallsEvery);
        int slot = (int)(((long)slots % 100003L + 100003L) % 100003L);
        float t = (float)(now - slots * FallsEvery) - Seeded.Unit(isle.seed, slot, 0, 4211) * (FallsEvery - FallsRuns);
        if (t <= 0f || t >= FallsRuns) return (0f, 0f);
        float v = (2f * Seeded.Unit(isle.seed, slot, 0, 4212) - 1f) * 0.85f * isle.longHalf, near = 1f - Edge(0.5f * FallHalf, FallHalf, Mathf.Abs(isle.In(at).v - v));
        return (strong * near * Edge(WarnsFor, WarnsFor + 1.5f, t) * (1f - Edge(FallsRuns - 4f, FallsRuns, t)), strong * near * Edge(0f, 1f, t));
    }

    public float Share(Vector2 at, Vector2 open, double now) => open.sqrMagnitude < 1e-8f ? 1f : At(at, open, open, now).magnitude / open.magnitude;

    public bool Paws(Vector2 at, Vector2 open, double now) => Share(at, open, now) > RuffledFrom || Fallen(at, open, now).dark > 0.3f;

    public Vector2 MouthItLeavesBy(Vector2 open)
    {
        float v = Mathf.Sign(Vector2.Dot(open, isle.along)) * (isle.longHalf + 60f);
        return isle.At(isle.Mid(v), v);
    }

    public Vector2 GrassLies(Vector2 at, Vector2 open)
    {
        var (u, v) = isle.In(at);
        float high = isle.TopAt(at), off = Mathf.Abs(u - isle.MidAt(v, high)) - isle.HalfWide(u, v, high), near = 1f - Edge(4f, 40f, off);
        var turned = WayAt(Mathf.Clamp(v, -isle.longHalf, isle.longHalf)) * (Mathf.Sign(Vector2.Dot(open, isle.along)) * open.magnitude * OverTheRim);
        return Vector2.Lerp(open, turned, near * AlongShare(open));
    }

    public float BirdsHang(float v, Vector2 open)
    {
        float upwind = -Mathf.Sign(Vector2.Dot(open, isle.along)) * isle.longHalf * 0.8f;
        return Edge(0.8f, 2f, open.magnitude) * Mathf.Max(AlongShare(open) * (1f - Edge(60f, 200f, Mathf.Abs(v - upwind))), (1f - AlongShare(open)) * 0.5f);
    }

    public float Swell(Vector2 at, Vector2 toward)
    {
        if (toward.sqrMagnitude < 1e-8f) return 1f;
        var (u, v) = isle.In(at);
        if (Mathf.Abs(u - isle.Mid(v)) > Wide(v) + 20f || Mathf.Abs(v) > isle.longHalf) return 1f;
        float goes = Vector2.Dot(toward.normalized, isle.along), enters = -Mathf.Sign(goes) * isle.longHalf;
        return Mathf.Max(SwellLeft, Edge(AlongFrom, AlongWhole, Mathf.Abs(goes)) * (1f - Edge(0f, isle.longHalf, Mathf.Abs(v - enters))));
    }
}
