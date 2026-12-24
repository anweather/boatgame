using UnityEngine;

// The wind at an edge that ends in the air (brief 441), first the tilted island's (any other as an ILip), a plain sum of the open wind and the edge, no chance in it (D2). A wind that meets the cliff goes up it: before the edge stands a band of rising air as wide as the cliff is high; over the meadow the wind follows the ground, grows with every step toward the lip and is strongest there; one or two steps behind the lip whoever lies down lies under it; close before the wall, under the lip, it turns over on itself, so that a light thing first falls and then is taken. A wind from the land, or along the edge, does none of this. Its signs: the grass lies flat toward the land, and birds hang in one line along the edge. Any measure of speed in is the same measure out.
public sealed class LipWind
{
    public const float SquareFrom = 0.15f, SquareWhole = 0.62f, Lowest = 30f, Whole = 90f;
    public const float Rises = 0.72f, StrongAt = 1.55f, GrowsOver = 380f, StillHigh = 0.75f, StillTo = 7f, StillLeft = 0.12f, RisesBehind = 22f, FollowsTo = 25f;
    public const float TurnsWithin = 8f, TurnsOver = 20f, TurnsOut = 0.3f, SlackAtTheFoot = 0.15f;

    readonly ILip edge;

    public LipWind(ILip edge) => this.edge = edge;

    static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    public float Square(Vector2 at, Vector2 open)
    {
        if (open.sqrMagnitude < 1e-8f) return 0f;
        return Smooth(SquareFrom, SquareWhole, -Vector2.Dot(open.normalized, edge.Outward(at))) * Smooth(Lowest, Whole, edge.LipOver(at));
    }

    public Vector3 At(Vector3 at, Vector2 open)
    {
        var flat = new Vector2(at.x, at.z);
        float behind = edge.Behind(flat), high = edge.LipOver(flat);
        var here = new Vector3(open.x, 0f, open.y);
        if (behind > GrowsOver || -behind > 1.1f * high) return here;
        float square = Square(flat, open), blows = open.magnitude;
        if (square <= 0f) return here;
        return Vector3.Lerp(here, behind >= 0f ? OnTheMeadow(at, open, blows, behind, high) : Before(at, open, blows, -behind, high), square);
    }

    Vector3 OnTheMeadow(Vector3 at, Vector2 open, float blows, float behind, float high)
    {
        float over = at.y - edge.TopAt(new Vector2(at.x, at.z)), near = 1f - Smooth(0f, GrowsOver, behind);
        float still = (1f - Smooth(0.6f * StillHigh, StillHigh, over)) * (1f - Smooth(0.6f * StillTo, StillTo, behind)) * Smooth(0f, 0.6f, behind);
        var goes = open * (Mathf.Lerp(1f, StrongAt, near * near) * Mathf.Lerp(1f, StillLeft, still));
        float up = blows * Rises * (1f - Smooth(0f, RisesBehind, behind)) * Smooth(0.6f, 3f, over) * (1f - Smooth(0.4f * high, 1.3f * high, over));
        return new Vector3(goes.x, up + Climbs(at, goes, over, behind), goes.y);
    }

    float Climbs(Vector3 at, Vector2 goes, float over, float behind)
    {
        const float ahead = 12f;
        Vector2 here = new(at.x, at.z), inland = -edge.Outward(here), from = here + inland * Mathf.Max(0f, 2f - behind);
        float slope = (edge.TopAt(from + inland * ahead) - edge.TopAt(from)) / ahead;
        return Vector2.Dot(goes, inland) * Mathf.Clamp(slope, -0.5f, 0.3f) * (1f - Smooth(FollowsTo, 5f * FollowsTo, over));
    }

    Vector3 Before(Vector3 at, Vector2 open, float blows, float before, float high)
    {
        float over = at.y - high, across = 1f - Smooth(0.45f * high, 1.05f * high, before), tall = over < 0f ? Smooth(0f, 0.45f * high, at.y) : 1f - Smooth(0.4f * high, 1.3f * high, over);
        float under = 1f - Smooth(-0.1f, 0.9f, over), turns = under * (1f - Smooth(0.5f * TurnsWithin, TurnsWithin, before)) * (1f - Smooth(0.6f * TurnsOver, TurnsOver, -over));
        var goes = open * Mathf.Lerp(Mathf.Lerp(StrongAt, 1f, Smooth(0f, high, before)), Mathf.Lerp(SlackAtTheFoot, 1f, Smooth(0f, high, before)), under);
        goes += edge.Outward(new Vector2(at.x, at.z)) * (blows * (TurnsOut + SlackAtTheFoot) * turns);
        float up = blows * Rises * across * tall * Mathf.Lerp(1f, 0.03f, turns);
        return new Vector3(goes.x, up, goes.y);
    }

    public Vector2 GrassLies(Vector2 at, Vector2 open)
    {
        var air = At(new Vector3(at.x, edge.TopAt(at) + 1.2f, at.y), open);
        return new Vector2(air.x, air.z);
    }

    public const float FlatFrom = 4f, FlatWhole = 14f;

    public float GrassFlat(Vector2 at, Vector2 open) => Smooth(FlatFrom, FlatWhole, GrassLies(at, open).magnitude);
}
