using System;
using System.Collections.Generic;
using UnityEngine;
using static CastleShape;

// How the castle island's places are laid out (#1823): which way a hall faces, which is where no way comes in; the pond with its two red bridges over an island, its stepping stones, lilies and boulders; the landing's jetty; stone lanterns along the ways, always beside the walking line; the granite that breaks through the ground; banners and benches in the castle's court.
public static class CastleSites
{
    public static Vector2 Free(CastleIslePlan plan, string name, Vector2 wish)
    {
        var q = plan.Of(name);
        var best = wish.normalized;
        float most = -9f;
        for (int k = 0; k < 48; k++)
        {
            float a = k * Mathf.PI / 24f, near = 9f;
            var d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            foreach (var w in plan.ways)
                foreach (float r in new[] { 5f, 8f, 11f }) near = Mathf.Min(near, w.Off(q.at + d * r, out _) - w.half);
            float score = Mathf.Min(near, 6f) + 1.6f * Vector2.Dot(d, wish.normalized);
            if (score <= most) continue;
            most = score;
            best = d;
        }
        return best;
    }

    public static Vector3 Foot(CastleIslePlan plan, string name, Vector2 toward, float far)
    {
        var q = plan.Of(name);
        var p = q.at + toward * far;
        return new Vector3(p.x, q.high, p.y);
    }

    public static float Faces(Vector2 look) => Mathf.Atan2(look.y, look.x) * Mathf.Rad2Deg + 90f;

    static Vector2 Shore(Vector2 way, float off)
    {
        float r = 5.5f;
        while (r < 30f && CastleIsleLand.PondOff(CastleIslePlan.PondAt + way * r) < off) r += 0.1f;
        return CastleIslePlan.PondAt + way * r;
    }

    public static readonly Vector2 West = new Vector2(-1f, -0.24f).normalized, East = new Vector2(1f, -0.2f).normalized, North = new Vector2(0.22f, 1f).normalized;

    public static void Pond(CastleShape s, CastleIsleLand land, List<(Vector3, float)> lamps)
    {
        float y = CastleIslePlan.PondHigh;
        Vector3 At(Vector2 p, float high) => new(p.x, high, p.y);
        CastleSmall.Arch(s, At(Shore(West, 1.3f), y), At(CastleIslePlan.Islet + West * 4.1f, y), 1.05f, 1.15f);
        CastleSmall.Arch(s, At(CastleIslePlan.Islet + East * 4.1f, y), At(Shore(East, 1.3f), y), 1.05f, 1.15f);
        Vector2 from = CastleIslePlan.Islet + North * 5.2f, to = Shore(North, -0.2f);
        int n = Mathf.RoundToInt((to - from).magnitude / 0.74f);
        for (int k = 0; k <= n; k++)
        {
            var p = Vector2.Lerp(from, to, k / (float)n) + new Vector2(0.22f * Mathf.Sin(k * 2.1f), 0f);
            CastleSmall.Stepping(s, At(p, CastleIslePlan.WaterHigh + 0.16f), 0.4f, 900 + k);
        }
        for (int k = 0; k < 74; k++)
        {
            float a = k * 2f * Mathf.PI / 74f + 0.06f * Seeded.Unit(CastleIsleRock.Seed, k, 231);
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            if (Vector2.Dot(way, West) > 0.985f || Vector2.Dot(way, East) > 0.985f || Vector2.Dot(way, North) > 0.985f) continue;
            float size = Mathf.Lerp(0.28f, 0.62f, Mathf.Pow(Seeded.Unit(CastleIsleRock.Seed, k, 233), 2.2f)) * (k % 11 == 4 ? 1.7f : 1f);
            var p = Shore(way, 0.35f);
            CastleSmall.Boulder(s, At(p, CastleIslePlan.WaterHigh + 0.12f), V(size * 1.25f, size * 0.85f, size), 700 + k, CastleColours.Granite * (0.8f + 0.25f * Seeded.Unit(CastleIsleRock.Seed, k, 235)));
        }
        for (int k = 0; k < 22; k++)
        {
            float a = k * 2f * Mathf.PI / 22f + 0.1f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            if (Mathf.Abs(Vector2.Dot(way, West)) > 0.93f || Vector2.Dot(way, North) > 0.93f || Vector2.Dot(way, East) > 0.93f) continue;
            CastleSmall.Boulder(s, At(CastleIslePlan.Islet + way * 5f, CastleIslePlan.WaterHigh + 0.1f), V(0.5f, 0.42f, 0.4f), 800 + k, CastleColours.Granite * 0.9f);
        }
        s.Frame(Vector3.zero);
        foreach (var (a, off) in new[] { (0.7f, -1.6f), (2.35f, -2f), (4.35f, -1.8f), (5.1f, -2.6f) })
            for (int k = 0; k < 13; k++)
            {
                float b = a + 0.16f * (Seeded.Unit(CastleIsleRock.Seed, k, (int)(a * 10f)) - 0.5f) * 2f, r = 0.16f + 0.17f * Seeded.Unit(CastleIsleRock.Seed, k, 241), turned = k * 1.7f;
                var p = Shore(new Vector2(Mathf.Cos(b), Mathf.Sin(b)), off - 1.5f * Seeded.Unit(CastleIsleRock.Seed, k, 243));
                var mid = At(p, CastleIslePlan.WaterHigh + 0.015f + 0.002f * k);
                for (int i = 0; i < 9; i++)
                {
                    float t0 = turned + 0.25f + i * 5.8f / 9f, t1 = turned + 0.25f + (i + 1) * 5.8f / 9f;
                    s.Triangle(mid, mid + V(Mathf.Cos(t0), 0.03f, Mathf.Sin(t0)) * r, mid + V(Mathf.Cos(t1), 0.03f, Mathf.Sin(t1)) * r, CastleStuff.Moss, new Color(0.28f, 0.42f, 0.20f), Vector3.up);
                }
                if (k % 4 != 1) continue;
                for (int i = 0; i < 8; i++)
                {
                    float t = i * Mathf.PI / 4f;
                    Vector3 o = V(Mathf.Cos(t), 0f, Mathf.Sin(t)), l = V(-o.z, 0f, o.x) * 0.03f;
                    s.Triangle(mid + l + V(0f, 0.02f, 0f), mid - l + V(0f, 0.02f, 0f), mid + o * 0.1f + V(0f, 0.1f, 0f), CastleStuff.Plaster, new Color(0.96f, 0.80f, 0.84f), o + Vector3.up);
                }
            }
        foreach (var way in new[] { new Vector2(-0.75f, 0.66f), new Vector2(0.5f, -0.87f), new Vector2(0.93f, 0.4f) }) CastleSmall.Lantern(s, At(Shore(way.normalized, 1.9f), y), 20f, lamps);
        CastleSmall.Lantern(s, At(CastleIslePlan.Islet + new Vector2(-1.9f, 2.5f), y), 0f, lamps);
        CastleSmall.Bench(s, At(Shore(new Vector2(-0.5f, -0.86f).normalized, 2.8f), y), Faces(new Vector2(0.5f, 0.86f)));
        CastleSmall.Bench(s, At(Shore(new Vector2(0.62f, 0.78f).normalized, 2.8f), y), Faces(new Vector2(-0.62f, -0.78f)));
    }

    public static void Landing(CastleShape s, CastleIsleLand land, List<(Vector3, float)> lamps)
    {
        var q = land.plan.Of("the landing");
        Vector2 from = q.at + new Vector2(-1.2f, -5.5f), way = new Vector2(-0.22f, -1f).normalized;
        s.Frame(new Vector3(from.x, 0f, from.y), Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg);
        s.Box(-1f, 26f, 0.86f, 1.02f, -1.3f, 1.3f, CastleStuff.Boards, CastleColours.Pale);
        s.Box(19f, 26f, 0.86f, 1.02f, -3.4f, -1.3f, CastleStuff.Boards, CastleColours.Pale);
        s.Box(-2.6f, -0.9f, 0.2f, 1.36f, -1.5f, 1.5f, CastleStuff.Rock, CastleColours.Granite, Sides.Lid);
        for (int k = 0; k <= 8; k++)
            foreach (float z in new[] { -1.25f, 1.25f })
            {
                bool high = k % 2 == 0;
                s.Post(k * 3.2f, z, -3.6f, high ? 1.75f : 0.9f, 0.13f, CastleStuff.Wood, CastleColours.Dark, 7, 0.12f, high);
            }
        Vector3 a = s.World(V(25.6f, 1.02f, 1.1f)), b = s.World(V(0f, 1.36f, -1.25f));
        CastleSmall.Lantern(s, b + V(0f, 0f, 0f) - new Vector3(way.x, 0f, way.y) * 2.4f + new Vector3(-way.y, 0f, way.x) * -1.6f + V(0f, 0.2f, 0f), 0f, lamps);
        CastleSmall.Hanging(s, a + V(0f, 1.05f, 0f), lamps, 0.2f);
        var square = land.plan.Of("the square");
        foreach (var d in new[] { new Vector2(-0.35f, 0.94f), new Vector2(0.95f, -0.3f) }) CastleSmall.Lantern(s, new Vector3(square.at.x + d.x * 7.4f, square.high, square.at.y + d.y * 7.4f), 0f, lamps);
        CastleSmall.Bench(s, new Vector3(square.at.x + 5.8f, square.high, square.at.y - 4.4f), Faces(new Vector2(-0.8f, 0.6f)));
        s.Frame(new Vector3(square.at.x + 2.4f, square.high, square.at.y + 5.6f), 12f);
        s.Box(-0.75f, 0.75f, -0.4f, 0.72f, -0.75f, 0.75f, CastleStuff.Stone, CastleColours.Granite);
        s.Quad(V(-0.55f, 0.735f, -0.55f), V(0.55f, 0.735f, -0.55f), V(0.55f, 0.735f, 0.55f), V(-0.55f, 0.735f, 0.55f), CastleStuff.Bronze, new Color(0.05f, 0.08f, 0.09f), Vector3.up);
        foreach (float x in new[] { -0.7f, 0.7f }) s.Box(x - 0.07f, x + 0.07f, 0.6f, 2.35f, -0.07f, 0.07f, CastleStuff.Wood, CastleColours.Dark);
        s.Crown(0f, 0f, 0.8f, 0.7f, 2.25f, 0.4f, 0.8f, CastleColours.Slate, CastleColours.Cedar, 0.06f, false, false);
    }

    public static void Lights(CastleShape s, CastleIsle isle)
    {
        var plan = isle.land.plan;
        foreach (var (name, every, first) in new[] { ("the low way", 17, 34), ("the cherry way", 19, 12), ("the pond's shore", 16, 12), ("the village street", 22, 24), ("the channel path", 30, 20) })
        {
            var w = plan.Way(name);
            int side = 1;
            for (int k = first; k < w.at.Length - 8; k += every)
            {
                side = -side;
                foreach (int e in new[] { side, -side })
                {
                    var p = w.Beside(k, e * (w.half + 0.55f));
                    bool taken = isle.Crossed(p) || Mathf.Abs(isle.land.Height(p) - w.high[k]) > 0.45f || isle.land.fields.Holds(p, 0.3f);
                    foreach (var o in plan.ways) if (o != w && o.Off(p, out _) < o.half + 0.5f) taken = true;
                    foreach (var q in plan.plots) if (q.Off(p) < 0.5f) taken = true;
                    if (taken) continue;
                    CastleSmall.Lantern(s, new Vector3(p.x, isle.land.Height(p), p.y), Mathf.Atan2(w.ahead[k].y, w.ahead[k].x) * Mathf.Rad2Deg, isle.lamps);
                    break;
                }
            }
        }
        foreach (string name in new[] { "the shrine", "the temple" })
        {
            var q = plan.Of(name);
            var d = Free(plan, name, name == "the shrine" ? new Vector2(-1f, 0.2f) : new Vector2(-1f, -0.4f));
            var l = new Vector2(-d.y, d.x);
            foreach (float e in new[] { -2.6f, 2.6f })
            {
                var p = q.at + d * 1.2f + l * e;
                bool taken = false;
                foreach (var w in plan.ways) if (w.Off(p, out _) < w.half + 0.4f) taken = true;
                if (!taken) CastleSmall.Lantern(s, new Vector3(p.x, q.high, p.y), Faces(-d), isle.lamps);
            }
        }
        var seat = plan.Of("the lookout");
        CastleSmall.Bench(s, new Vector3(seat.at.x, seat.high, seat.at.y - 4.6f), 180f);
        CastleSmall.Bench(s, new Vector3(seat.at.x + 3.6f, seat.high, seat.at.y - 3.4f), 218f);
    }

    public static void Rocks(CastleShape s, CastleIsleLand land, Func<Vector2, float, bool> taken)
    {
        int put = 0;
        for (int k = 0; k < 5200 && put < 340; k++)
        {
            var p = new Vector2(Seeded.Unit(CastleIsleRock.Seed, k, 251) * 720f - 340f, Seeded.Unit(CastleIsleRock.Seed, k, 252) * 700f - 280f);
            float h = land.Height(p), inland = CastleIsleRock.Inland(p), tor = CastleIsleRock.Noise(p, 23f, 31), size = Mathf.Lerp(0.6f, 3.6f, Mathf.Pow(Seeded.Unit(CastleIsleRock.Seed, k, 253), 3f));
            bool ridge = h > 62f && tor > 0.05f, shore = h > -1.6f && h < 3.2f && inland < 12f && (p - new Vector2(-95f, -230f)).magnitude > 96f, slope = h > 12f && tor > 0.45f;
            if (!ridge && !shore && !slope || taken(p, size + 0.8f)) continue;
            put++;
            CastleSmall.Boulder(s, new Vector3(p.x, h + size * 0.12f, p.y), V(size * 1.2f, size * 0.85f, size), k, CastleColours.Granite * (0.82f + 0.22f * Seeded.Unit(CastleIsleRock.Seed, k, 254)));
        }
    }

    public static void Court(CastleShape s, List<(Vector3, float)> lamps)
    {
        var mid = CastleKeep.Middle;
        Vector3 At(float x, float z) => new(mid.x + x, CastleIslePlan.CourtHigh, mid.y + z);
        foreach (var (x, z) in new[] { (-19f, -3.4f), (-19f, 3.4f), (-15f, -3.4f), (-15f, 3.4f) }) CastleSmall.Banner(s, At(x, z), 90f);
        foreach (var (x, z) in new[] { (-16f, 11f), (-22f, -14f), (18f, -18f), (22f, 14f), (-6f, 22f), (4f, -24f) }) CastleSmall.Lantern(s, At(x, z), 0f, lamps);
        CastleSmall.Bench(s, At(-8f, -26f), 0f);
        CastleSmall.Bench(s, At(8f, 27f), 180f);
        s.Frame(At(16f, 24f));
        s.Box(-0.8f, 0.8f, -0.4f, 0.72f, -0.8f, 0.8f, CastleStuff.Stone, CastleColours.Granite);
        foreach (float x in new[] { -0.75f, 0.75f }) s.Box(x - 0.08f, x + 0.08f, 0.6f, 2.4f, -0.08f, 0.08f, CastleStuff.Wood, CastleColours.Dark);
        s.Crown(0f, 0f, 0.9f, 0.8f, 2.3f, 0.45f, 0.9f, CastleColours.Slate, CastleColours.Red, 0.08f, false, false);
        var gate = At(-CastleKeep.Court.x - 2.4f, CastleKeep.GateZ);
        foreach (float z in new[] { -4.4f, 4.4f }) CastleSmall.Banner(s, new Vector3(gate.x, CastleIslePlan.CourtHigh + CastleKeep.GateDown, gate.z + z), 90f);
    }
}
