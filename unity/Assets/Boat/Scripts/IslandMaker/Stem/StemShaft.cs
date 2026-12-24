// The way up an island on a stem (StemIsle, brief 420): the crack one brings a raft into, the shaft with its ledge winding round it, the hole through the land, and the line a body goes by them, from the shingle to the hole's edge.
using UnityEngine;

public sealed partial class StemIsle
{
    public float ShaftWide(float y, Vector2 way) => ShaftIn + 0.9f * N(way.x * 2f, y / 14f, way.y * 2f, 322) + 0.5f * N(way.x * 5f, y / 5f, way.y * 5f, 323);

    public float Lit(Vector3 p)
    {
        if (Shaft(p) < -1.6f) return 1f;
        float r = new Vector2(p.x, p.z).magnitude, sky = Mathf.Clamp01((p.y - 4f) / mouth), sea = r > ShaftIn + LedgeWide ? Mathf.Exp((r - stem) / 9f) : 0f;
        return Mathf.Clamp01(0.16f + 0.75f * sky * sky + sea);
    }

    public float LedgeAt(Vector2 q, float y)
    {
        float turn = Mathf.Repeat(handed * (Mathf.Atan2(q.y, q.x) - startAngle) / Turn, 1f), n = Mathf.Clamp(Mathf.Floor((y - ShoreHigh) / pitch - turn), 0f, Mathf.Ceil(turns));
        return ShoreHigh + (n + turn) * pitch;
    }

    float Shaft(Vector3 p)
    {
        var q = new Vector2(p.x, p.z);
        float r = q.magnitude;
        if (r > ShaftIn + LedgeWide + 8f && Vector2.Dot(q, crackWay) < 0f) return NoRock;
        var way = r > 0.3f ? q / r : Vector2.up;
        float air = NoRock;
        if (r < ShaftIn + LedgeWide + 8f)
        {
            float along = Vector2.Dot(q, crackWay), floor = along > 1.5f ? CrackDeep : Mathf.Lerp(ShoreHigh, CrackDeep, Mathf.InverseLerp(-3f, 1.5f, along));
            float tube = Mathf.Min(ShaftWide(p.y, way) - r, p.y - floor - 0.25f * N(p.x / 2.5f, 0f, p.z / 2.5f, 324)), outside = ShaftIn + LedgeWide + 0.6f * N(way.x * 4f, p.y / 9f, way.y * 4f, 325);
            float head = LedgeHigh + 1.2f * N(p.x / 5f, 0f, p.z / 5f, 327) - 0.45f * Mathf.Max(0f, r - ShaftIn - 1.5f), uneven = 0.07f * N(p.x / 1.7f, 0f, p.z / 1.7f, 326);
            air = tube;
            float early = handed * (Mathf.Repeat(Mathf.Atan2(q.y, q.x) - startAngle + Mathf.PI, Turn) - Mathf.PI), up_ = p.y - ShoreHigh - 0.5f * uneven;
            air = Mathf.Max(air, Mathf.Min(Mathf.Min(outside - r, up_), Mathf.Min(LedgeHigh - up_, Mathf.Min(early + 0.42f, 0.02f - early) * r)));
            for (int above = 0; above < 2; above++)
            {
                float ledge = LedgeAt(q, p.y + above * pitch) + uneven, over = p.y - ledge;
                if (ledge < mouth + 0.5f) air = Mathf.Max(air, Mathf.Min(Mathf.Min(outside - r, over), head - over));
            }
        }
        float down = Vector2.Dot(q, crackWay), aside = q.x * crackWay.y - q.y * crackWay.x;
        if (down > 0f)
        {
            float bends = 1.1f * N(down / 16f, p.y / 26f, 0f, 328), up = Mathf.Clamp01((p.y - 5f) / (CrackHigh - 5f)), wide = (CrackHalf + 0.03f * down) * (1f - Mathf.Pow(up, 1.5f)) - 0.4f + 0.7f * Mathf.Abs(N(down / 5f, p.y / 8f, 0f, 329));
            float crack = Mathf.Min(wide - Mathf.Abs(aside - bends), Mathf.Min(p.y - CrackDeep, CrackHigh - p.y));
            if (r < ShaftIn + LedgeWide + 3f) crack = Mathf.Min(crack, Mathf.Max(BridgeUnder - p.y, p.y - ShoreHigh - 0.5f * pitch - 1.4f));
            air = Mathf.Max(air, crack);
        }
        return air;
    }

    float Hole(Vector3 p)
    {
        var q = new Vector2(p.x, p.z) - hole;
        float r = q.magnitude;
        if (r > 40f || p.y < 14f) return NoRock;
        var way = r > 0.3f ? q / r : Vector2.up;
        float flares = 7f * Mathf.Clamp01((holeTop - 3f - p.y) / 40f);
        return HoleWide + flares * (0.75f + 0.5f * N(way.x, 0f, way.y, 330)) + 1.4f * N(way.x * 2.2f, p.y / 17f, way.y * 2.2f, 331) - 0.9f * Mathf.Clamp01((p.y - holeTop + 4f) / 3f) + 0.8f * N(way.x * 2f, Mathf.Floor(p.y / 4.1f) * 2.7f, way.y * 2f, 332) - r;
    }

    public Vector3 Moored => new(hole.x + crackWay.x * 3f, 0f, hole.y + crackWay.y * 3f);

    void Ways()
    {
        way.Add(new Vector3(crackWay.x * (stem + 6f), 0f, crackWay.y * (stem + 6f)));
        way.Add(new Vector3(crackWay.x * 6f, 0f, crackWay.y * 6f));
        way.Add(new Vector3(-crackWay.x * 6f, ShoreHigh, -crackWay.y * 6f));
        int steps = Mathf.CeilToInt(turns * 40f);
        for (int k = 0; k <= steps; k++)
        {
            float t = turns * k / steps, a = startAngle + handed * t * Turn, off = ShaftIn + LedgeWide * 0.55f;
            way.Add(new Vector3(Mathf.Cos(a) * off, ShoreHigh + t * pitch, Mathf.Sin(a) * off));
        }
        var from = new Vector2(way[^1].x, way[^1].z);
        var outOf = from.normalized;
        trail.Add(from);
        trail.Add(outOf * (ShaftIn + LedgeWide + 9f));
        var spot = Spot2;
        float a0 = Mathf.Atan2(outOf.y, outOf.x), a1 = Mathf.Atan2(spot.y, spot.x), by = Mathf.Repeat(a1 - a0 + Mathf.PI, Turn) - Mathf.PI;
        for (int k = 1; k <= 10; k++)
        {
            float t = k / 10f, a = a0 + by * t, off = Mathf.Lerp(ShaftIn + LedgeWide + 9f, spot.magnitude, t * t);
            trail.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * off);
        }
    }

    public Vector2 Spot2 => hole + new Vector2(-crackWay.y, crackWay.x) * (HoleWide + 10.5f);

    public Vector3 Spot
    {
        get
        {
            var way_ = (hole - Spot2).normalized;
            var at = Spot2;
            for (int k = 0; k < 60; k++)
            {
                var next = at + way_ * 0.25f;
                if (FloorAt(next, holeTop + 3f) < FloorAt(at, holeTop + 3f) - 0.3f) break;
                at = next;
            }
            return new Vector3(at.x, FloorAt(at, holeTop + 3f), at.y);
        }
    }
}
