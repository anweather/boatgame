using System.Collections.Generic;
using UnityEngine;

// A stream led round the ship's yard (#1794): the yard is found after the streams have run, and where one ran under its floor the water came out against a wall. The ground beside the yard is read as if it lay further in, by as much as the stream reached in, less the farther out, so the stream and its bed bend round the yard and join themselves again; the yard's own floor is filled as its dry side lies. Where no stream comes near nothing changes.
public sealed class StreamRound
{
    public const float Band = 14f, Spare = 2.6f, Every = 1f, Whole = 3.5f, Fades = 8f, SeaBed = -0.4f, Edge = 0.3f, ThroughTheHead = 5f, Broader = 2.2f, LedWithin = 2f;
    static readonly Vector2[] Ways = { Vector2.up, Vector2.right, Vector2.down, Vector2.left };

    readonly Vector2 mid, front;
    readonly float wide, deep, inward, dryHand;
    readonly bool throughTheHead;
    readonly List<Vector2> bends = new(), cameFrom = new();
    StreamRuns led;

    StreamRound(Vector2 mid, Vector2 front, float wide, float deep, float inward, float dryHand, bool throughTheHead)
    {
        (this.mid, this.front) = (mid, front);
        (this.wide, this.deep, this.inward, this.dryHand, this.throughTheHead) = (wide, deep, inward, dryHand, throughTheHead);
    }

    Vector2 Side => new(front.y, -front.x);

    public static StreamRound Of(FirstGround ground, CityPlan plan)
    {
        var yard = plan.shipyard;
        if (yard == null || yard.type.floating || plan.theme.afloat) return null;
        var front = yard.front.normalized;
        float wide = yard.width * 0.5f, deep = yard.depth * 0.5f, most = 0f, hand = 0f;
        var side = new Vector2(front.y, -front.x);
        for (float y = -deep; y <= deep; y += Every)
            for (float x = -wide; x <= wide; x += Every)
            {
                var p = yard.at + front * y + side * x;
                if (!ground.Wet(p) || ground.Height(p) < SeaBed) continue;
                most = Mathf.Max(most, Mathf.Min(wide - Mathf.Abs(x), deep - Mathf.Abs(y)));
                hand += x;
            }
        if (hand == 0f) return null;
        float head = 0f;
        for (float x = -wide; x <= wide; x += Every)
            if (ground.Wet(yard.at + front * deep + side * x)) head += Every;
        var round = new StreamRound(yard.at, front, wide, deep, most + Spare, hand > 0f ? -1f : 1f, head >= ThroughTheHead);
        for (float y = -deep - Band; y <= deep + Band; y += Every)
            for (float x = -wide - Band; x <= wide + Band; x += Every)
            {
                var p = yard.at + front * y + side * x;
                if (round.Off(p, out var from) && ground.Wet(from) && ground.Height(from) > SeaBed) round.Bent(p, from);
            }
        return round;
    }

    void Bent(Vector2 p, Vector2 from)
    {
        bends.Add(p);
        cameFrom.Add(from);
    }

    public StreamRuns Led(StreamRuns runs) => led ??= bends.Count == 0 ? runs : runs.Moved(Led);

    Vector2 Led(Vector2 s)
    {
        if (!Within(s, Band)) return s;
        int nearest = 0;
        for (int k = 1; k < bends.Count; k++)
            if ((cameFrom[k] - s).sqrMagnitude < (cameFrom[nearest] - s).sqrMagnitude) nearest = k;
        return (cameFrom[nearest] - s).magnitude <= LedWithin ? bends[nearest] + s - cameFrom[nearest] : s;
    }

    bool Off(Vector2 p, out Vector2 from)
    {
        from = p;
        var d = p - mid;
        float x = Vector2.Dot(d, Side), y = Vector2.Dot(d, front);
        var on = new Vector2(Mathf.Clamp(x, -wide, wide), Mathf.Clamp(y, -deep, deep));
        var out_ = new Vector2(x, y) - on;
        float off = out_.magnitude;
        if (off <= 0f || off >= Band) return false;
        out_ /= off;
        float further = inward * (1f - off / Band) * Bends(-dryHand * out_.x, out_.y);
        if (further <= 0f) return false;
        from = p - (Side * out_.x + front * out_.y) * further;
        return true;
    }

    float Bends(float toTheWetSide, float toTheHead) => throughTheHead && toTheHead > 0f ? 1f - Mathf.Max(0f, -toTheWetSide) : Mathf.Max(0f, toTheWetSide);

    bool Within(Vector2 p, float past)
    {
        var d = p - mid;
        return Mathf.Abs(Vector2.Dot(d, Side)) <= wide + past && Mathf.Abs(Vector2.Dot(d, front)) <= deep + past;
    }

    float Near(Vector2 p)
    {
        float least = float.MaxValue;
        foreach (var b in bends) least = Mathf.Min(least, (b - p).sqrMagnitude);
        return 1f - IslandShape.Edge(Whole, Fades, Mathf.Sqrt(least));
    }

    public float Height(Vector2 p, System.Func<Vector2, float> ground)
    {
        float h = ground(p);
        if (!Within(p, Band)) return h;
        float share = Near(p);
        if (share <= 0f && !Within(p, 0f)) return h;
        if (Off(p, out var from)) return Mathf.Lerp(h, ground(from), share);
        if (!Within(p, 0f)) return h;
        return Mathf.Max(h, ground(mid + front * Vector2.Dot(p - mid, front) + Side * (dryHand * wide)));
    }

    public bool Wet(Vector2 p, System.Func<Vector2, bool> streams)
    {
        if (Within(p, Edge)) return false;
        if (!Off(p, out var from) || Near(p) <= 0f) return streams(p);
        if (streams(from)) return true;
        foreach (var way in Ways)
            if (streams(from + way * Broader)) return true;
        return false;
    }
}
