using System.Collections.Generic;
using UnityEngine;

// The walls and floors of the island cut in two (brief 421, CutIsle): the table's tilted and stepped top, the shore with its coves and its skirts of fallen rock, how wide the cut stands at every height with the beach's room and the pinch that holds the stone, the ravine, the side valleys, and what is left standing of the table before the shore.
public sealed partial class CutIsle
{
    static float Bump(float x) => Mathf.Exp(-x * x);

    static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    public float LevelAt(float x, float y) => y + Dip * x;

    public float TopAt(Vector2 p)
    {
        float low = 0.12f * wideHalf, past = Mathf.Max(0f, p.x - low);
        float h = high - Dip * p.x - 0.24f * past + 5f * Lumps(p.x / 190f, 0f, p.y / 190f, 1) + 1.6f * Lumps(p.x / 47f, 0f, p.y / 47f, 2);
        float bed = LevelAt(p.x, h) / 15f + 0.35f * Lumps(p.x / 130f, 0f, p.y / 130f, 3), whole = Mathf.Floor(bed), up = bed - whole;
        float share = 0.8f * Mathf.Clamp01(past / 60f);
        return h + share * 15f * (whole + Smooth(0.3f, 0.75f, up) - bed) - Terraced(p);
    }

    float Terraced(Vector2 p)
    {
        float far = p.magnitude;
        if (far < 60f) return 0f;
        var way = p / far;
        float much = Mathf.Clamp01(0.25f + 1.9f * Lumps(way.x * 1.9f, 8f, way.y * 1.9f, 26)), wide = 60f + 150f * much, off = Off(p) + 14f * Lumps(p.x / 60f, 8f, p.y / 60f, 27);
        return much * (30f * (1f - Smooth(wide - 14f, wide, off)) + 28f * (1f - Smooth(0.5f * wide - 12f, 0.5f * wide, off)));
    }

    public float ShoreAt(Vector2 way)
    {
        float u = Vector2.Dot(way, across) / wideHalf, v = Vector2.Dot(way, along) / longHalf;
        float round = 1f / Mathf.Pow(Mathf.Pow(Mathf.Abs(u), 2.8f) + Mathf.Pow(Mathf.Abs(v), 2.8f), 1f / 2.8f);
        float edge = 0.97f + 0.17f * Lumps(way.x * 1.7f, 1f, way.y * 1.7f, 4) + 0.12f * Lumps(way.x * 4.4f, 1f, way.y * 4.4f, 5) + 0.04f * Lumps(way.x * 11f, 1f, way.y * 11f, 6);
        return round * edge;
    }

    public float Off(Vector2 p)
    {
        float far = p.magnitude;
        return far < 1f ? wideHalf : (ShoreAt(p / far) - far) * 0.92f;
    }

    float Outline(Vector2 p, float y)
    {
        float up = Mathf.Max(LevelAt(p.x, y), 0f), unit = up / 58f, whole = Mathf.Floor(unit), part = unit - whole;
        float stepped = 5.5f * Mathf.Min(whole + Smooth(0f, 0.22f, part), 6f) + 5f * Smooth(0.72f, 0.95f, part) - 5.5f * Smooth(0.95f, 1f, part);
        return Off(p) - 0.05f * y - stepped - 8f * Mathf.Abs(Lumps(p.x / 44f, y / 170f, p.y / 44f, 25));
    }

    float TalusAt(Vector2 p, float off)
    {
        float tall = 40f + 74f * Lumps(p.x / 150f, 2f, p.y / 150f, 7) + 14f * Lumps(p.x / 43f, 2f, p.y / 43f, 8);
        var (u, v) = In(p);
        tall -= 110f * (1f - Smooth(24f, 125f, Mathf.Abs(u - Mid(v))));
        float cone = Mathf.Max(tall, -30f) + Talus * Mathf.Min(off, 0f);
        float lumps = cone > -4f ? 2.4f * Lumps(p.x / 13f, 0f, p.y / 13f, 9) + 1.1f * Lumps(p.x / 6f, 0f, p.y / 6f, 10) : 0f;
        float shelf = -4f + SeaFalls * Mathf.Min(off + 24f, 0f);
        return Mathf.Max(Mathf.Max(cone + lumps, shelf), -Deep);
    }

    public const float StraightAloft = 0.55f;

    public float MidAt(float v, float y) => Mid(v) * (1f - StraightAloft * Smooth(4f, 95f, y));

    public float HalfWide(float u, float v, float y)
    {
        float hand = u > MidAt(v, y) ? 1f : -1f, ends = Mathf.Clamp01((Mathf.Abs(v) / longHalf - 0.62f) / 0.4f);
        float w = Narrowest + 1.9f * (1f + Lumps(v / 85f, 0f, 0f, 11)) + 11f * ends * ends;
        float up = Mathf.Max(y, 0f);
        w += 0.13f * up + Mathf.Clamp01(up / 40f) * (7.5f * Lumps(v / 120f, up / 70f, 5f * hand, 12) + 3f * Lumps(v / 45f, up / 28f, 9f * hand, 13));
        w -= 6f * Bump((LevelAt(At(u, v).x, y) - high + 9f) / 9f);
        w -= Mathf.Max(0f, w - 6.4f) * Mathf.Min(1f, 1.12f * Bump((v - stoneAt) / 34f) * Bump((y - stoneHigh + 7f) / 34f));
        if (hand == side)
        {
            float room = Mathf.Clamp01(1.25f - (v - beachAt) * (v - beachAt) / (BeachHalf * BeachHalf));
            w = Mathf.Max(w, Mathf.Sqrt(room) * (BeachIn + 2f) * (1f - 0.72f * Smooth(9f, 44f, y)));
        }
        return Mathf.Max(w, 6f);
    }

    public static float Notch(float y) => 1.9f * Bump((y - 0.9f) / 1.5f);

    float CutWall(Vector2 p, float y)
    {
        var (u, v) = In(p);
        if (Mathf.Abs(u - Mid(v)) > 260f) return NoWall;
        return (Mathf.Abs(u - MidAt(v, y)) - HalfWide(u, v, y)) * 0.95f - Notch(y);
    }

    public float RavineFloor(float s)
    {
        float from = levelFrom - Level, to = levelFrom + Level;
        return 3.6f + grade * (s < from ? s : s < to ? from : s - 2f * Level);
    }

    float CutFloor(Vector2 p)
    {
        var (u, v) = In(p);
        float o = (u - Mid(v)) * side, beach = Mathf.Abs(v - beachAt), bed = -ChannelDeep + 3f * Lumps(p.x / 40f, 0f, p.y / 40f, 14);
        if (beach > BeachHalf * 1.9f || o < -4f) return bed;
        float sand = o < 9f ? -0.4f - 0.95f * (9f - o) : o < BeachIn ? -0.4f + 0.16f * (o - 9f) : RavineFloor(ravine.Near(p).along);
        return Mathf.Lerp(sand, bed, o > BeachIn ? 0f : Smooth(BeachHalf * 1.2f, BeachHalf * 1.9f, beach));
    }

    float RavineWide(float y, float floor, float s)
    {
        float up = Mathf.Max(0f, y - floor);
        return RavineHalf + 2.5f * Lumps(s / 40f, 3f, 0f, 15) + 0.13f * up + 14f * Smooth(ravine.Length - 90f, ravine.Length, s);
    }

    Vector2 Worn(Vector2 p) => p + new Vector2(Lumps(p.x / 95f, 5f, p.y / 95f, 18), Lumps(p.x / 95f, 6f, p.y / 95f, 19)) * 30f + new Vector2(Lumps(p.x / 26f, 5f, p.y / 26f, 20), Lumps(p.x / 26f, 6f, p.y / 26f, 21)) * 7f;

    float ValleyFloor(int k, float s)
    {
        var line = valleys[k];
        float t = Mathf.Clamp01(s / line.Length), up = Mathf.Max(0f, t - 0.2f) / 0.8f;
        float rise = TopAt(line.Last) + 1f;
        return t < 0.2f ? -9f + 11f * t / 0.2f : 2f + (rise - 2f) * Mathf.Pow(up, k == 0 ? 1.15f : 1.45f);
    }

    float ValleyWide(int k, float y, float floor, float s)
    {
        float t = Mathf.Clamp01(s / valleys[k].Length), first = k == 0 ? 64f : 42f;
        return Mathf.Lerp(first, 13f, t) + 0.36f * Mathf.Max(0f, y - floor);
    }

    Stack[] StacksAt()
    {
        var found = new List<Stack>();
        for (int k = 0; k < 16 && found.Count < 5; k++)
        {
            float to = U(40 + k) * 360f, round = Mathf.Lerp(13f, 34f, U(60 + k) * U(60 + k));
            var way = IslandShape.Compass(to);
            var at = way * (ShoreAt(way) + round + Mathf.Lerp(38f, 120f, U(80 + k)));
            var (u, v) = In(at);
            if (Mathf.Abs(u - Mid(v)) < 95f + round || Mathf.Abs(Mathf.DeltaAngle(to, landingBearing)) < 24f || found.Exists(o => (o.at - at).magnitude < o.round + round + 25f)) continue;
            found.Add(new Stack(at, round, Mathf.Clamp(TopAt(at) * Mathf.Lerp(0.3f, 0.8f, U(100 + k)), 30f, round * 6.5f)));
        }
        return found.ToArray();
    }

    Block[] BlocksAt()
    {
        var found = new List<Block>();
        for (int k = 0; k < 150 && found.Count < 46; k++)
        {
            float V(int c) => Seeded.Unit(seed, k, c, 4213);
            float v = (2f * V(0) - 1f) * longHalf * 0.97f, hand = V(1) < 0.5f ? 1f : -1f, big = Mathf.Lerp(1.6f, 6.2f, V(2) * V(2)), mid = Mid(v), wide = HalfWide(mid + hand, v, 1f);
            if (wide - 0.55f * big < Narrowest + 0.6f || Mathf.Abs(v - beachAt) < BeachHalf + 8f && hand == side) continue;
            var on = At(mid + hand * (wide + 0.3f), v);
            found.Add(new Block(new Vector3(on.x, Mathf.Lerp(-0.45f, 0.35f, V(3)) * big, on.y), new Vector3(big * Mathf.Lerp(0.55f, 0.85f, V(4)), big * Mathf.Lerp(0.4f, 0.65f, V(5)), big * Mathf.Lerp(0.6f, 1f, V(6))), V(7) * Mathf.PI, 0.6f * (V(8) - 0.5f)));
        }
        return found.ToArray();
    }

    public float Fallen(Vector3 p)
    {
        if (p.y > 9f || p.y < -9f) return -9f;
        var (u, v) = In(new Vector2(p.x, p.z));
        if (Mathf.Abs(v) > longHalf * 1.05f || Mathf.Abs(u - Mid(v)) > 60f) return -9f;
        float best = -9f;
        foreach (var o in blocks)
        {
            var q = p - o.at;
            if (Mathf.Abs(q.x) + Mathf.Abs(q.z) > 18f) continue;
            float c = Mathf.Cos(o.turn), s = Mathf.Sin(o.turn), x = q.x * c + q.z * s, z = q.z * c - q.x * s, y = q.y + o.tilt * x;
            float a = Mathf.Abs(x) - o.size.x, b = Mathf.Abs(y) - o.size.y, d = Mathf.Abs(z) - o.size.z, worn = 0.22f * o.size.y;
            float cut = Mathf.Max(a, Mathf.Max(b, d)), corner = (Mathf.Abs(x) / o.size.x + Mathf.Abs(y) / o.size.y + Mathf.Abs(z) / o.size.z - 2.25f) * worn * 1.6f;
            best = Mathf.Max(best, -Mathf.Max(cut, corner) + 0.18f * Lumps(p.x / 1.1f, p.y / 1.1f, p.z / 1.1f, 28));
        }
        return best;
    }

    public float Standing(Vector3 p, float most = 60f)
    {
        float best = -most;
        foreach (var o in stacks)
        {
            float x = p.x - o.at.x, z = p.z - o.at.y, off = Mathf.Sqrt(x * x + z * z);
            if (off > o.round * 1.6f + most) continue;
            float a = Mathf.Max(off, 0.1f), round = o.round * (1f + 0.3f * Lumps(o.at.x + 1.3f * x / a, 1f, o.at.y + 1.3f * z / a, 23));
            float wall = round - off - 0.09f * Mathf.Max(p.y, 0f) - 2.2f * Bump((p.y - 2f) / 3f), top = o.top - 0.5f * Mathf.Abs(x + 0.3f * o.round) - 0.25f * z + 5f * Lumps(p.x / 11f, 0f, p.z / 11f, 24) - p.y;
            if (Mathf.Abs(wall) < 14f && top > -4f) wall -= 0.55f * Set(p, Shore);
            best = Mathf.Max(best, Mathf.Min(wall, top));
        }
        return best;
    }
}
