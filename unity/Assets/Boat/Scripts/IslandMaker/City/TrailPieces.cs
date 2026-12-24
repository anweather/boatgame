using System;
using UnityEngine;

// What a trail to a view is made of (D36), each laid in a recipe's own metres on the ground handed in: the start (two stones and a rag on a stick), a trunk with somebody's days cut in it, stumps where trees were taken out of the way of the view, the seat that faces it with a cairn at its side, and what stands far off to be seen from there: the raft on the reef.
public static class TrailPieces
{
    public const string Start = "the start of a trail", Days = "a trunk with days cut in it", Stumps = "stumps", Beside = "what grows beside the trail", View = "the seat with a view", Wreck = "the raft on the reef", Stop = "something worth a stop", Beached = "the canoe on the shore";
    public const float SeatHigh = 0.44f, SeatHalf = 1.05f, RaftLong = 15f, MastHigh = 12f, CanoeLong = 8.5f, RaftDeck = 0.72f, CanoeThwart = 0.415f, CanoeUp = 0.12f;

    public static Quaternion RaftLies(float turn, float heel) => Quaternion.Euler(0f, turn, 0f) * Quaternion.Euler(-5f, 0f, heel);

    static float U(int seed, int k, int salt) => HomeParts.U(seed, k, salt);

    public static void Sign(KitRecipe r, Func<float, float, float, Vector3> on, Vector2 at, float way, int seed, string rag)
    {
        r.Begin(KitPart.Post, CityLooks.HullBleached);
        Vector3 along = HomeParts.Way(way), side = HomeParts.Way(way + 90f);
        Vector3 P(float s, float a, float up) => on(at.x + side.x * s + along.x * a, at.y + side.z * s + along.z * a, up);
        foreach (float s in new[] { -1f, 1f })
        {
            HomeParts.Stone(r, P(s * 1.05f, 0.1f * s, 0.2f), new Vector3(0.44f, 0.3f + 0.06f * U(seed, (int)s + 2, 9101), 0.38f), 40f * s + 90f * U(seed, 3, 9101), seed + 7 + (int)s, CityLooks.OldCoral);
            HomeParts.Stone(r, P(s * 1.3f, 0.42f, 0.1f), new Vector3(0.2f, 0.17f, 0.18f), 70f, seed + 11 + (int)s, CityLooks.Coral);
        }
        Vector3 foot = P(1.05f, -0.42f, -0.4f), head = P(1.2f, -0.5f, 2.35f);
        HomeParts.Bar(r, CityLooks.HullBleached, foot, head, 0.075f);
        var tie = Vector3.Lerp(foot, head, 0.95f);
        for (int k = 0; k < 3; k++) r.Add(SolidShape.Round, rag, tie + Vector3.down * (0.05f * k), new Vector3(0.13f, 0.055f, 0.13f), Quaternion.identity);
        Cloth(new Grown(r), tie, side * -1f + along * 0.35f, 0.85f, 0.3f, rag, seed);
        Cloth(new Grown(r), tie + Vector3.down * 0.06f, side * -1f + along * 0.7f, 0.55f, 0.16f, rag, seed + 1);
    }

    public static void Cloth(Grown g, Vector3 at, Vector3 way, float length, float wide, string look, int seed)
    {
        way = way.normalized;
        var side = Vector3.Cross(Vector3.up, way);
        g.Leaf(16, 5, (i, j) =>
        {
            float t = i / 16f, v = j / 5f - 0.5f, ragged = i == 16 ? 0.09f * (U(seed, j, 9103) - 0.5f) * length : 0f;
            return at + way * (length * t * 0.93f + ragged) + Vector3.down * (length * 0.3f * t * t + v * wide * (1f - 0.35f * t)) + side * ((0.09f * length * Mathf.Sin(6.5f * t + 1.6f * v + seed) + 0.035f * length * Mathf.Sin(17f * t - 3f * v + seed)) * Mathf.Sqrt(t));
        }, look);
    }

    public static void Tally(KitRecipe r, Func<float, float, float, Vector3> on, Vector2 at, float faces, int days, int seed)
    {
        r.Begin(KitPart.Post, CityLooks.TreeBark);
        var g = new Grown(r);
        Vector3 face = HomeParts.Way(faces), side = HomeParts.Way(faces + 90f), foot = on(at.x, at.y, -0.3f);
        Vector3 Mid(float up) => foot + Vector3.up * up - face * (0.05f * up + 0.022f * up * up) + side * (0.03f * up);
        float Round(float up) => 0.3f - 0.014f * up + 0.16f * Mathf.Exp(-2.2f * up);
        const float high = 8.2f;
        g.Tube(new[] { Mid(0f), Mid(0.5f), Mid(1f), Mid(1.6f), Mid(2.4f), Mid(3.4f), Mid(4.8f), Mid(6.4f), Mid(high) }, t => Round(high * t), 22, (_, j) => j % 2 == 0 ? CityLooks.Drift : CityLooks.GreyLog);
        for (int k = 0; k < 13; k++) HomeParts.Blade(g, k % 4 == 0 ? CityLooks.LeafLight : CityLooks.Leaf, Mid(high), (HomeParts.Way(360f * k / 13f + 9f * U(seed, k, 9107)) + Vector3.up * (0.55f - 0.5f * (k % 3) * 0.5f)).normalized, 2.9f + 0.6f * U(seed, k, 9109), 0.62f, 1.5f, 5);
        for (int k = 0; k < days; k++)
        {
            int row = k / 7, col = k % 7;
            float up = 1.78f - 0.115f * row, a = (col - 3f) * 9.5f;
            var out_ = Quaternion.AngleAxis(a, Vector3.up) * face;
            var p = Mid(up) + out_ * (Round(up) - 0.012f);
            bool last = col == 6;
            r.Add(SolidShape.Box, last ? CityLooks.OldRed : CityLooks.DarkWood, p, new Vector3(0.008f + 0.004f * U(seed, k, 9112), 0.08f + 0.022f * U(seed, k, 9111), 0.026f), Quaternion.LookRotation(out_, Vector3.up) * Quaternion.Euler(0f, 0f, 16f * (U(seed, k, 9113) - 0.5f)));
        }
        var knot = Mid(2.12f) + face * (Round(2.12f) + 0.06f);
        for (int k = 0; k < 4; k++) g.Tube(Turned(Mid(2.17f + 0.035f * k), Round(2.17f) + 0.015f), _ => 0.018f, 4, (_, _) => CloverKnot.Cord, null, false);
        CloverKnot.Tie(g, knot, Quaternion.LookRotation(face, Vector3.up), 0.11f);
    }

    static Vector3[] Turned(Vector3 middle, float round)
    {
        var line = new Vector3[13];
        for (int k = 0; k <= 12; k++) line[k] = middle + HomeParts.Way(30f * k) * round;
        return line;
    }

    public static void WorthAStop(KitRecipe r, Func<float, float, float, Vector3> on, Vector2 at, int kind, int seed, string rag)
    {
        r.Begin(KitPart.Post, CityLooks.TreeBark);
        if (kind == 0)
        {
            HomeParts.Fire(r, on(at.x, at.y, 0f), 1.1f, seed % 1000, false);
            HomeParts.Bar(r, CityLooks.GreyLog, on(at.x - 1.1f, at.y + 0.9f, 0.16f), on(at.x + 0.8f, at.y + 1.3f, 0.16f), 0.3f);
            for (int k = 0; k < 9; k++) r.Add(SolidShape.Dome, k % 3 == 0 ? CityLooks.OldCoral : CityLooks.Coral, on(at.x + 0.9f + 0.16f * (k % 3), at.y - 0.5f + 0.17f * (k / 3), 0.02f), new Vector3(0.14f, 0.07f, 0.12f), Quaternion.Euler(0f, 50f * k, 0f));
        }
        else if (kind == 1)
        {
            HomeParts.Stone(r, on(at.x, at.y, 0.75f), new Vector3(0.42f, 1.15f, 0.34f), 25f, seed % 1000, CityLooks.Damp);
            for (int k = 0; k < 3; k++) r.Add(SolidShape.Round, rag, on(at.x, at.y, 1.08f + 0.055f * k), new Vector3(0.9f, 0.05f, 0.74f), Quaternion.Euler(0f, 25f, 0f));
            for (int k = 0; k < 11; k++) HomeParts.Stone(r, on(at.x + 0.95f * Mathf.Sin(0.571f * k), at.y + 0.95f * Mathf.Cos(0.571f * k), 0.05f), new Vector3(0.14f, 0.11f, 0.12f), 40f * k, k, CityLooks.Coral);
        }
        else
        {
            for (int k = 0; k < 5; k++) HomeParts.Stone(r, on(at.x + 0.52f * Mathf.Sin(1.257f * k), at.y + 0.52f * Mathf.Cos(1.257f * k), 0.16f), new Vector3(0.36f, 0.3f, 0.3f), 72f * k, seed % 1000 + k, CityLooks.Damp);
            r.Add(SolidShape.Round, CityLooks.Tidepool, on(at.x, at.y, 0.27f), new Vector3(0.78f, 0.03f, 0.78f), Quaternion.identity);
            r.Add(SolidShape.Dome, CityLooks.TreeBark, on(at.x + 0.5f, at.y + 0.1f, 0.5f), new Vector3(0.17f, 0.12f, 0.17f), Quaternion.Euler(180f, 0f, 0f));
            for (int k = 0; k < 6; k++) HomeParts.Fern(r, on(at.x + 1f * Mathf.Sin(1.05f * k), at.y + 1f * Mathf.Cos(1.05f * k), 0f), 0.6f, seed % 1000 + k);
        }
    }

    public static void Stump(KitRecipe r, Func<float, float, float, Vector3> on, Vector2 at, int seed)
    {
        float high = 0.3f + 0.28f * U(seed, 1, 9121), wide = 0.42f + 0.1f * U(seed, 2, 9121);
        var foot = on(at.x, at.y, -0.25f);
        r.Begin(KitPart.Post, CityLooks.TreeBark);
        HomeParts.Bar(r, CityLooks.TreeBark, foot, foot + Vector3.up * (high + 0.25f), wide);
        r.Add(SolidShape.Round, CityLooks.HomeStraw, foot + Vector3.up * (high + 0.262f), new Vector3(wide * 0.93f, 0.025f, wide * 0.93f), Quaternion.Euler(8f, 90f * U(seed, 3, 9121), 0f));
        for (int k = 0; k < 3; k++) HomeParts.Fern(r, on(at.x + 0.42f * Mathf.Sin(2f * k + seed), at.y + 0.42f * Mathf.Cos(2f * k + seed), -0.02f), 0.4f, seed * 3 + k);
    }

    public static void Growth(KitRecipe r, Func<float, float, float, Vector3> on, Vector2 at, int seed)
    {
        r.Begin(KitPart.Tub, CityLooks.TreeBark);
        float kind = U(seed, 1, 9161);
        if (kind < 0.55f) HomeParts.Fern(r, on(at.x, at.y, -0.02f), 0.75f + 0.45f * U(seed, 2, 9161), seed);
        else if (kind < 0.85f) HomeParts.Bush(r, on(at.x, at.y, 0f), new Vector3(1.5f, 1.25f + 0.5f * U(seed, 2, 9161), 1.4f), CityLooks.Coral, seed);
        else HomeParts.Taro(r, on(at.x, at.y, 0f), 1f + 0.3f * U(seed, 2, 9161), seed);
    }

    public static void Seat(KitRecipe r, Func<float, float, float, Vector3> on, Vector2 at, float faces, int seed, string plank, string stone)
    {
        Vector3 face = HomeParts.Way(faces), side = HomeParts.Way(faces + 90f), middle = on(at.x, at.y, 0f);
        Vector3 P(float s, float a) => new(at.x + side.x * s + face.x * a, 0f, at.y + side.z * s + face.z * a);
        Vector3 G(float s, float a, float up) => on(P(s, a).x, P(s, a).z, up);
        r.Begin(KitPart.Plank, plank);
        float top = middle.y + SeatHigh;
        foreach (float s in new[] { -0.72f, 0.72f })
        {
            var g = G(s, 0f, 0f);
            float under = top - 0.06f - g.y;
            HomeParts.Stone(r, new Vector3(g.x, g.y + under * 0.45f, g.z), new Vector3(0.27f, under * 0.56f, 0.3f), 30f * s, seed + 21 + (int)(3f * s), stone);
        }
        Vector3 a0 = middle + side * -SeatHalf, b0 = middle + side * SeatHalf;
        a0.y = b0.y = top - 0.035f;
        StiltParts.Slat(r, plank, a0, b0, 0.4f, 0.07f, Vector3.up);
        StiltParts.Slat(r, CityLooks.DarkWood, Vector3.Lerp(a0, b0, 0.03f) + Vector3.up * 0.002f - face * 0.13f, Vector3.Lerp(a0, b0, 0.97f) + Vector3.up * 0.002f - face * 0.13f, 0.035f, 0.074f, Vector3.up);
        for (int k = 0; k < 7; k++) r.Add(SolidShape.Round, CityLooks.OldRope, Vector3.Lerp(a0, b0, 0.08f + 0.14f * k) + Vector3.up * 0.036f - face * 0.13f, new Vector3(0.05f, 0.012f, 0.05f), Quaternion.identity);
        r.Rest(new Vector3(middle.x, top, middle.z), faces, RestPose.Seat, 2);
        float up = 0f;
        for (int k = 0; k < 6; k++)
        {
            float wide = 0.36f - 0.045f * k, thick = 0.13f - 0.012f * k;
            HomeParts.Stone(r, G(1.95f + 0.03f * Mathf.Sin(3f * k), 0.25f, up + thick), new Vector3(wide, thick, wide * 0.85f), 50f * k + 80f * U(seed, k, 9131), seed + 31 + k, k == 5 ? CityLooks.OldCoral : stone);
            up += thick * 1.72f;
        }
    }

    public static void Raft(KitRecipe r, Vector3 at, float turn, float heel, float flies, int seed, string flag, bool signed = true)
    {
        var by = RaftLies(turn, heel);
        Vector3 P(float x, float y, float z) => at + by * new Vector3(x, y, z);
        r.Begin(KitPart.Plank, CityLooks.HullBleached);
        var g = new Grown(r);
        for (int k = 0; k < 7; k++)
        {
            float x = -2.55f + 0.85f * k, back = -RaftLong * (0.44f + 0.05f * U(seed, k, 9141)), front = RaftLong * (0.5f - 0.035f * Mathf.Abs(k - 3f));
            if (k == 5) back *= 0.35f;
            string look = k % 3 == 1 ? CityLooks.GreyLog : CityLooks.HullBleached;
            g.Tube(new[] { P(x, 0f, back), P(x, 0f, back * 0.3f), P(x, 0f, front * 0.45f), P(x * 0.86f, 0.35f, front * 0.78f), P(x * 0.62f, 1.25f, front) }, t => 0.42f - 0.12f * t * t, 9, (_, _) => look);
        }
        foreach (float z in new[] { -4.6f, -1.6f, 1.6f, 4.2f }) HomeParts.Bar(r, CityLooks.TreeBark, P(-3.2f, 0.48f, z), P(3.2f, 0.48f, z + 0.12f), 0.26f);
        r.Add(SolidShape.Box, CityLooks.GreyLog, P(0f, 0.28f, -0.5f), new Vector3(5.2f, 0.24f, 8.8f), by);
        for (int k = 0; k < 13; k++)
            if (k is not (3 or 7 or 8)) StiltParts.Slat(r, k % 2 == 0 ? CityLooks.HomeGrey : CityLooks.Drift, P(-2.5f, 0.68f, -4.2f + 0.62f * k), P(2.5f + 0.3f * (U(seed, k, 9143) - 0.5f), 0.68f, -4.2f + 0.62f * k), 0.5f, 0.06f, by * Vector3.up);
        Vector3 head = P(0.15f, MastHigh, 1.1f);
        foreach (float s in new[] { -1f, 1f }) HomeParts.Bar(r, CityLooks.HullBleached, P(s * 2.7f, 0.3f, 1.5f), head + by * new Vector3(-s * 0.35f, 0.9f, 0f), 0.34f);
        foreach (float up in new[] { 0.36f, 0.56f, 0.76f }) HomeParts.Bar(r, CityLooks.TreeBark, P(-2.7f * (1f - up), MastHigh * up, 1.4f), P(2.7f * (1f - up), MastHigh * up, 1.4f), 0.16f);
        Vector3 y0 = P(-4.1f, MastHigh * 0.8f, 1.7f), y1 = P(3.5f, MastHigh * 0.9f, 1.8f);
        HomeParts.Bar(r, CityLooks.Drift, y0, y1, 0.2f);
        for (int k = 0; k < 5; k++)
        {
            float t = 0.06f + 0.2f * k, long_ = k == 1 ? 5.4f : 1.4f + 2.6f * U(seed, k, 9147);
            var from = Vector3.Lerp(y0, y1, t);
            var along = (y1 - y0).normalized;
            float wide = 1.15f + 0.3f * U(seed, k, 9149);
            int n = k;
            g.Leaf(3, 7, (i, j) => from + along * (wide * i / 3f * (1f - 0.35f * j / 7f)) + Vector3.down * (long_ * j / 7f * (1f - 0.14f * (i % 2))) + by * new Vector3(0f, 0f, 0.5f * Mathf.Sin(0.6f * j + n) * j / 7f), k % 2 == 0 ? CityLooks.OldSail : CityLooks.OldPlait);
        }
        HomeParts.Bar(r, CityLooks.Drift, head, P(0.15f, MastHigh + 3f, 1.1f), 0.14f);
        Cloth(g, P(0.15f, MastHigh + 2.4f, 1.1f), HomeParts.Way(flies), 7.5f, 1.7f, flag, seed);
        foreach (var (x, z) in new[] { (-2.9f, 6f), (2.9f, 6f), (-2.9f, -5.6f) }) HomeParts.Bar(r, CityLooks.OldRope, head, P(x, 0.7f, z), 0.06f, SolidShape.Box);
        for (int k = 0; k < 4; k++)
        {
            float z = -4.9f + 1f * k;
            var hoop = new Vector3[9];
            for (int i = 0; i <= 8; i++) hoop[i] = P(-1.7f * Mathf.Cos(Mathf.PI * i / 8f), 0.7f + 1.75f * Mathf.Sin(Mathf.PI * i / 8f), z);
            if (k != 1) g.Tube(hoop, _ => 0.055f, 5, (_, _) => CityLooks.TreeBark);
        }
        g.Leaf(6, 3, (i, j) => P(-1.76f * Mathf.Cos(Mathf.PI * i / 9f), 0.72f + 1.82f * Mathf.Sin(Mathf.PI * i / 9f), -4.95f + 0.95f * j - 0.25f * (i % 2) * (j == 3 ? 1f : 0f)), CityLooks.Thatch);
        HomeParts.Bar(r, CityLooks.Pandanus, P(-1.1f, 0.86f, -4.6f), P(0.5f, 0.86f, -4.7f), 0.28f);
        HomeParts.Jar(r, P(1f, 0.7f, -3.3f), 0.42f, 0.55f, CityLooks.OldCoral, seed);
        HomeParts.Basket(r, P(-0.9f, 0.7f, -3.2f), 0.5f, 0.34f, CityLooks.Coral, seed + 1);
        if (signed)
        {
            Sunboard(r, P(0f, 0.7f, 2.1f), by, seed);
            WhoseSheWas(r, g, P, by, seed);
        }
        for (int k = 0; k < 16; k++)
        {
            float a = 22.5f * k;
            var p = at + HomeParts.Way(a) * (3.2f + 4.2f * Mathf.Abs(Mathf.Cos((a - turn) * Mathf.Deg2Rad)) + U(seed, k, 9151));
            HomeParts.Stone(r, new Vector3(p.x, at.y - 0.48f + 0.32f * U(seed, k, 9153), p.z), new Vector3(0.5f + 0.7f * U(seed, k, 9155), 0.45f, 0.5f + 0.5f * U(seed, k, 9157)), 31f * k, seed + 50 + k, k % 3 == 0 ? CityLooks.OldCoral : CityLooks.Damp);
        }
    }

    public static void Bowl(Grown g, Vector3 at, float wide) =>
        HomeParts.Lathe(g, at, new[] { new Vector2(0.35f, 0f), new Vector2(0.75f, 0.14f), new Vector2(1f, 0.55f), new Vector2(0.93f, 0.55f), new Vector2(0.66f, 0.2f), new Vector2(0f, 0.12f) }, wide, 18, CityLooks.DarkWood);

    static void WhoseSheWas(KitRecipe r, Grown g, Func<float, float, float, Vector3> P, Quaternion by, int seed)
    {
        var bowl = P(1.05f, 0.72f, -1.75f);
        Bowl(g, bowl, 0.15f);
        HomeParts.Bar(r, CityLooks.OldBone, bowl + by * new Vector3(-0.05f, 0.05f, 0.02f), bowl + by * new Vector3(0.2f, 0.13f, 0.06f), 0.02f);
        for (int turn = 0; turn < 4; turn++)
        {
            var hank = new Vector3[25];
            for (int k = 0; k <= 24; k++)
            {
                float a = 2f * Mathf.PI * k / 24f, s = 0.46f - 0.05f * turn + 0.05f * U(seed, k % 24 + 30 * turn, 9159);
                hank[k] = P(-1.75f + s * Mathf.Cos(a), 0.745f + 0.035f * turn, -0.55f + 0.8f * s * Mathf.Sin(a));
            }
            g.Tube(hank, _ => 0.024f, 6, (_, _) => CityLooks.OldRope, null, false);
        }
        var over = new Vector3[37];
        for (int k = 0; k <= 36; k++)
        {
            float t = k / 36f;
            over[k] = P(-1.42f + 0.2f * Mathf.Sin(9.5f * t) + 0.07f * Mathf.Sin(23f * t + 1f), 0.79f - 0.045f * Mathf.Min(1f, 5f * t), -0.3f + 3.2f * t);
        }
        g.Tube(over, _ => 0.024f, 6, (_, _) => CityLooks.OldRope);
        for (int k = 0; k < 7; k++) g.Tube(new[] { over[^1], over[^1] + by * new Vector3(0.1f * (U(seed, k, 9160) - 0.5f), 0.02f * U(seed, k, 9162), 0.1f), over[^1] + by * new Vector3(0.34f * (U(seed, k, 9160) - 0.5f), 0.005f, 0.2f + 0.1f * U(seed, k, 9164)) }, t => 0.008f - 0.005f * t, 4, (_, _) => CityLooks.Rope);
    }

    public static void Canoe(KitRecipe r, Func<float, float, float, Vector3> on, Vector2 at, float turn, float length, int seed, string rag)
    {
        r.Begin(KitPart.Plank, CityLooks.TreeBark);
        HomeParts.Canoe(r, on(at.x, at.y, CanoeUp), turn, length, seed, rag, true);
        Vector3 bow = HomeParts.Way(turn) * (length * 0.5f), stake = on(at.x + bow.x * 1.5f, at.y + bow.z * 1.5f, -0.4f);
        HomeParts.Bar(r, CityLooks.HullBleached, stake, stake + new Vector3(0.05f, 1.3f, 0f), 0.09f);
        StiltParts.Line(r, on(at.x + bow.x * 0.95f, at.y + bow.z * 0.95f, 0.8f), stake + Vector3.up * 0.9f, 0.2f, 0.035f, 6);
    }

    static void Sunboard(KitRecipe r, Vector3 at, Quaternion by, int seed)
    {
        Vector3 P(float x, float y, float z) => at + by * new Vector3(x, y, z);
        StiltParts.Slat(r, CityLooks.DarkWood, P(-0.75f, 0.75f, 0f), P(0.75f, 0.75f, 0f), 1.3f, 0.07f, by * Vector3.forward);
        var g = new Grown(r);
        foreach (float z in new[] { 0.045f, -0.045f })
        {
            var arch = new Vector3[11];
            for (int i = 0; i <= 10; i++) arch[i] = P(-0.5f * Mathf.Cos(Mathf.PI * i / 10f), 0.42f + 0.72f * Mathf.Sin(Mathf.PI * i / 10f), z);
            g.Tube(arch, _ => 0.045f, 5, (_, _) => CityLooks.Coral);
            r.Add(SolidShape.Round, CityLooks.Saffron, P(0f, 0.55f, z), new Vector3(0.36f, 0.03f, 0.36f), by * Quaternion.Euler(90f, 0f, 0f));
            HomeParts.Bar(r, CityLooks.Coral, P(-0.68f, 0.36f, z), P(0.68f, 0.36f, z), 0.05f);
        }
        foreach (float s in new[] { -0.55f, 0.55f }) HomeParts.Bar(r, CityLooks.Drift, P(s, -0.02f, -0.75f), P(s, 1.05f, -0.03f), 0.07f);
        HomeParts.Bar(r, CityLooks.Drift, P(-0.85f, 0.06f, 0.02f), P(0.85f, 0.06f, 0.02f), 0.12f);
        CloverKnot.Tie(g, P(0.62f, 1.36f, 0.08f), by, 0.12f);
        _ = seed;
    }
}
