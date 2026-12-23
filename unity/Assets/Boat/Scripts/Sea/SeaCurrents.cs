using System.Collections.Generic;
using UnityEngine;

// The sea's steady currents (W15's, in play since W18; the boats read them through SeaCurrentWaters): the sea's currents, fixed by the seed and the islands' places. A stream runs down the middle of each of W14's wind belts with the belt's wind, so the streams of two belts side by side run opposite ways; and between two islands whose shores lie close a channel current runs through the gap the way the nearer stream runs, faster the narrower the gap. Read at its edge by a line of foam, a change of the water's colour, and kelp and birds gathered along it.
public sealed class SeaCurrents
{
    public const float StreamSpeed = 0.9f, StreamHalf = 1500f, StreamFade = 1000f;
    public const float ChannelSpeed = 1.2f, ChannelGap = 4000f, ChannelNarrow = 1500f, LeastRadius = 150f;

    public sealed class Channel
    {
        public Vector2 a, b, way;
        public float ra, rb, gap, half, speed;
    }

    public readonly WindBelts belts;
    public readonly List<Channel> channels = new();

    public SeaCurrents(WindBelts belts, IEnumerable<(Vector2 centre, float radius)> islands)
    {
        this.belts = belts;
        var list = new List<(Vector2 centre, float radius)>();
        foreach (var p in islands)
            if (p.radius >= LeastRadius) list.Add(p);
        for (int i = 0; i < list.Count; i++)
            for (int j = i + 1; j < list.Count; j++)
            {
                var a = list[i];
                var b = list[j];
                float ra = a.radius, rb = b.radius, d = (b.centre - a.centre).magnitude;
                float gap = d - ra - rb;
                if (gap <= 0f || gap > ChannelGap) continue;
                var along = (b.centre - a.centre) / d;
                var across = new Vector2(-along.y, along.x);
                var middle = a.centre + along * (ra + gap * 0.5f);
                if (Vector2.Dot(StreamWay(middle), across) < 0f) across = -across;
                channels.Add(new Channel
                {
                    a = a.centre,
                    b = b.centre,
                    ra = ra,
                    rb = rb,
                    gap = gap,
                    way = across,
                    half = Mathf.Min(ra, rb) * 0.8f + gap * 0.5f,
                    speed = ChannelSpeed * Mathf.Clamp(ChannelNarrow / gap, 0.6f, 1.6f),
                });
            }
    }

    public Vector2 StreamWay(Vector2 at) => StreamWay(at.x, belts.Trade(at));

    Vector2 StreamWay(float x, bool trade)
    {
        const float e = 200f;
        float slope = (belts.Edge(x + e) - belts.Edge(x - e)) / (2f * e);
        var way = new Vector2(1f, slope).normalized;
        return trade ? -way : way;
    }

    public float StreamShare(Vector2 at) => ShareOff(FromMiddle(at, out _));

    float FromMiddle(Vector2 at, out int band)
    {
        float across = belts.Across(at);
        band = Mathf.FloorToInt(across);
        return Mathf.Abs(across - band - 0.5f) * belts.width;
    }

    static float ShareOff(float fromMiddle) => 1f - Mathf.SmoothStep(0f, 1f, (fromMiddle - StreamHalf) / StreamFade);

    public Vector2 Stream(Vector2 at)
    {
        float share = ShareOff(FromMiddle(at, out int band));
        return share <= 0f ? Vector2.zero : StreamWay(at.x, (band & 1) == 0) * StreamSpeed * share;
    }

    public bool StreamWithin(Vector2 at, float reach) => FromMiddle(at, out _) - reach * (1f + belts.Steepest) - 1f < StreamHalf + StreamFade;

    public float ChannelShare(Channel c, Vector2 at, out Vector2 way)
    {
        way = c.way;
        var d = c.b - c.a;
        float length = d.magnitude;
        var along = d / length;
        var off = at - c.a;
        float s = Vector2.Dot(off, along), lateral = Mathf.Abs(Vector2.Dot(off, new Vector2(-along.y, along.x)));
        float tail = c.gap * 0.3f;
        float inGap = Mathf.Min(Mathf.SmoothStep(0f, 1f, (s - c.ra + tail) / tail), Mathf.SmoothStep(0f, 1f, (length - c.rb + tail - s) / tail));
        float inWidth = 1f - Mathf.SmoothStep(0f, 1f, (lateral - c.half) / (0.5f * c.half));
        return Mathf.Clamp01(inGap) * Mathf.Clamp01(inWidth);
    }

    public Vector2 At(Vector2 at) => At(at, true);

    public Vector2 At(Vector2 at, bool streamNear)
    {
        var flow = streamNear ? Stream(at) : Vector2.zero;
        foreach (var c in channels)
        {
            if ((at - c.a).sqrMagnitude > (c.ra + c.gap + c.rb + c.half) * (c.ra + c.gap + c.rb + c.half)) continue;
            float share = ChannelShare(c, at, out var way);
            if (share > 0f) flow += way * c.speed * share;
        }
        return flow;
    }
}
