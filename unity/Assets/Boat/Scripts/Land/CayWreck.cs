using System;
using System.Collections.Generic;
using UnityEngine;

// The ship the crew came on, as the sea left her on the made cay's rubble bar (CayPlan.Wreck, -cay-made): keel, stem and sternpost, her ribs open to the sky on the weather side and broken short on the lee, the strakes the sea has not yet had, a corner of her deck, half a transom and her rudder; her mast still stepped, leaning the way the wind goes, which is toward the smoke, with one yard hanging and on it the rag of her sail with half an orange sun, the landmark. Bow to the beach, heeled to the lee. The rag is a recipe of its own, so it may swing on its yard.
public static class CayWreck
{
    public const float Long = 15f, HalfBeam = 2.75f, Tall = 2.75f, Heel = 29f, MastLong = 12.4f, YardUp = 9.3f, YardHalf = 3.3f, RagDrop = 5.2f;
    public const float Lee = -1f;
    public const int Ribs = 12, Strakes = 11;
    const string Tar = CityLooks.HullOldTar, Oak = CityLooks.ShipOakDark, Old = CityLooks.OldPlank, Grey = CityLooks.HullBleached, Weed = CityLooks.HullWeed, Red = CityLooks.OldRed, Canvas = CityLooks.OldSail, Sun = CityLooks.SunMark;

    public readonly struct Stands
    {
        public readonly Vector3 at;
        public readonly Quaternion turn;

        public Stands(Vector3 at, Quaternion turn)
        {
            this.at = at;
            this.turn = turn;
        }

        public Vector3 In(float x, float y, float z) => at + turn * new Vector3(x, y, z);

        public Vector3 In(Vector3 p) => at + turn * p;
    }

    public static Stands Where(CayLaid c)
    {
        var s = CayPlan.Wreck;
        var at = c.On(s.side, s.ahead);
        at.y = Mathf.Max(at.y, -0.9f) - 0.25f;
        return new Stands(at, Quaternion.Euler(0f, c.cay.Bearing(s.turn), 0f) * Quaternion.Euler(3.5f, 0f, Heel));
    }

    static float Wide(float z) => HalfBeam * Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(z < 0f ? z / 8.6f : z / 7.7f), 2.4f)), 0.62f);

    static float High(float z) => Tall + 0.017f * z * z;

    public static Vector3 Skin(float side, float t, float z)
    {
        float a = t * Mathf.PI * 0.5f;
        return new Vector3(side * Wide(z) * Mathf.Pow(Mathf.Sin(a), 0.72f), 0.12f + High(z) * Mathf.Pow(1f - Mathf.Cos(a), 0.86f) + 0.05f * Mathf.Max(0f, Mathf.Abs(z) - 4f), z);
    }

    static float RibZ(int k) => Mathf.Lerp(-6.7f, 6.5f, k / (Ribs - 1f));

    static float RibTo(CayLaid c, int k, bool lee) => lee ? k is 6 or 7 ? 0.3f : k % 3 == 1 ? 0.52f + 0.1f * c.U() : 0.74f + 0.26f * c.U() : k is 4 ? 0.66f : k is 9 ? 0.8f : 1.1f - 0.16f * c.U();

    static bool Kept(bool lee, int strake, int cell, int cells)
    {
        float z = cell / (float)cells;
        if (lee)
        {
            if (z > 0.52f && z < 0.72f && strake > 2) return false;
            return strake <= 5 + (int)(2.6f * Mathf.Sin(z * 7.3f)) && !(strake == 4 && z > 0.2f && z < 0.34f);
        }
        if (strake <= 2) return !(strake == 2 && z > 0.3f && z < 0.5f);
        if (strake is 3 or 4) return z < 0.38f - 0.06f * strake + 0.1f || z > 0.7f + 0.04f * strake;
        if (strake == 9) return z > 0.44f;
        if (strake == 10) return z > 0.6f && z < 0.96f;
        return strake is 7 or 8 ? z < 0.36f || strake == 8 && z > 0.52f && z < 0.8f : strake == 6 ? z < 0.2f : z < 0.1f;
    }

    public static CayLaid Hull(CayPlan cay, Func<Vector2, float> high, int seed)
    {
        var c = new CayLaid(cay, high, seed * 31 + 1);
        var w = Where(c);
        var g = c.g;
        void Beam(string look, Vector3 a, Vector3 b, float wide, float tall) => RigShapes.Beam(g, look, w.In(a), w.In(b), wide, tall);
        for (float z = -7f; z < 6f; z += 3.25f) Beam(Tar, new Vector3(0f, 0f, z), new Vector3(0f, 0f, z + 3.25f), 0.26f, 0.34f);
        Vector3 Stem(float t) => new(0f, 4.7f * t, 6f + 2.1f * Mathf.Sin(t * Mathf.PI * 0.5f));
        for (int i = 0; i < 6; i++) Beam(i > 3 ? Grey : Tar, Stem(i / 6f), Stem((i + 1) / 6f), 0.24f, 0.36f);
        Beam(Tar, new Vector3(0f, 0f, -7f), new Vector3(0f, 3.4f, -7.7f), 0.24f, 0.3f);
        for (int k = 0; k < Ribs; k++)
            foreach (bool lee in new[] { true, false })
            {
                float z = RibZ(k), to = RibTo(c, k, lee), side = lee ? Lee : -Lee;
                const int parts = 7;
                Vector3 In(float t) => Skin(side, t, z) * 1f - new Vector3(side * 0.09f, -0.02f, 0f);
                for (int i = 0; i < parts; i++)
                {
                    float a = to * i / parts, b = to * (i + 1f) / parts;
                    if (Mathf.Min(1f, a) >= 1f) continue;
                    Beam(b > 0.72f ? Grey : b > 0.34f ? Oak : Weed, In(a), In(b), 0.23f - 0.05f * a, 0.27f - 0.09f * a);
                }
                if (to < 0.95f)
                {
                    var tip = In(to);
                    c.Out(w.In(tip + new Vector3(0.05f, 0f, 0.07f)), w.In(tip + new Vector3(-0.05f, 0f, 0.07f)), w.In(tip + new Vector3(0f, 0.38f, 0f)), w.In(tip - Vector3.forward), Grey);
                    c.Out(w.In(tip + new Vector3(0.05f, 0f, -0.07f)), w.In(tip + new Vector3(-0.05f, 0f, -0.07f)), w.In(tip + new Vector3(0f, 0.3f, 0f)), w.In(tip + Vector3.forward), Grey);
                }
            }
        const int cells = 22;
        foreach (bool lee in new[] { true, false })
            for (int s = 0; s < Strakes; s++)
            {
                float t0 = (s + 0.04f) / Strakes, t1 = (s + 0.98f) / Strakes, side = lee ? Lee : -Lee;
                string look = s == 9 ? Red : s < 3 ? Weed : (s * 5 + (lee ? 1 : 0)) % 4 == 0 ? Old : (s * 3) % 5 == 1 ? Oak : Tar;
                float Z(int i) => Mathf.Lerp(-7.1f, 6.7f, i / (float)cells);
                int strake = s;
                foreach (bool turned in new[] { false, true })
                    g.Sheet(cells, 1, (i, j) => w.In(Skin(side, j == 0 ? t0 : t1, Z(i)) + new Vector3(side * (turned ? 0f : 0.045f), 0f, 0f)), (_, _) => look, false, turned == lee, (i, _) => !Kept(lee, strake, i, cells));
            }
        for (int k = 0; k < 4; k++)
        {
            float z = -6.2f + 1.05f * k, y = 2.25f;
            Beam(Oak, new Vector3(Wide(z) * 0.93f, y, z), new Vector3(-Wide(z) * (k == 3 ? 0.2f : 0.84f), y, z), 0.16f, 0.18f);
        }
        for (int k = 0; k < 8; k++)
        {
            float x = 1.6f - 0.34f * k, from = -6.6f + 0.15f * c.U(), to = k > 5 ? -4.9f - 0.6f * c.U() : -2.6f - 1.1f * c.U();
            Beam(k % 3 == 0 ? Grey : Old, new Vector3(x, 2.37f, from), new Vector3(x, 2.37f, to), 0.3f, 0.05f);
        }
        for (int k = 0; k < 6; k++)
        {
            if (k == 3) continue;
            float y = 1.25f + 0.33f * k, half = Mathf.Lerp(1.05f, 1.75f, k / 5f);
            Beam(k == 5 ? Red : k % 2 == 0 ? Tar : Old, new Vector3(-half, y, -7.15f - 0.07f * k), new Vector3(k == 2 ? 0.3f : half, y, -7.15f - 0.07f * k), 0.07f, 0.3f);
        }
        Beam(Oak, new Vector3(0f, 0.1f, -7.75f), new Vector3(0f, 2.7f, -8.15f), 0.1f, 0.75f);
        var foot = new Vector3(0f, 0.35f, 1.1f);
        var head = MastHead();
        RigShapes.Spar(g, w.In(foot), w.In(Vector3.Lerp(foot, head, 0.5f)), 0.34f, 0.29f, Oak, 9);
        RigShapes.Spar(g, w.In(Vector3.Lerp(foot, head, 0.5f)), w.In(head), 0.29f, 0.17f, Grey, 9);
        RigShapes.Spar(g, w.In(head), w.In(head + (head - foot).normalized * 0.3f), 0.26f, 0.2f, Tar, 8);
        foreach (float z in new[] { -0.6f, 0.5f, 1.6f }) RigShapes.Line(g, w.In(Skin(-Lee, 0.96f, z)), w.In(head), 0.12f, 0.05f, 6);
        RigShapes.Line(g, w.In(head), w.In(Stem(0.98f)), 0.9f, 0.05f, 9);
        var loose = w.In(head);
        RigShapes.Line(g, loose, loose + new Vector3(0.3f, -4.2f, 0.2f), 0f, 0.045f, 5, CityLooks.OldRope);
        var (a0, b0) = YardEnds();
        g.Tube(new[] { w.In(a0), w.In((a0 + b0) * 0.5f), w.In(b0) }, t => 0.105f - 0.045f * Mathf.Abs(2f * t - 1f), 7, (_, _) => Grey);
        c.Turns(w.In((a0 + b0) * 0.5f), w.In(head) - w.In(foot), 0.14f, 0.05f, 4, CityLooks.OldRope);
        for (int k = 0; k < 3; k++)
        {
            var q = w.turn * Quaternion.Euler(0f, 0f, 0f);
            c.Solid("the hull", w.In(new Vector3(k == 1 ? 0.7f : 0f, 0.45f, -4.6f + 4.6f * k)), new Vector3(k == 1 ? 2.1f : 3.2f, 0.9f, 4.5f), q);
        }
        foreach (float z in new[] { -4.4f, 0f, 4.2f }) c.Solid("the hull's weather side", w.In((Skin(-Lee, 0.4f, z) + Skin(-Lee, 0.95f, z)) * 0.5f), new Vector3(0.6f, 2.4f, 4.2f), w.turn);
        c.Solid("the hull's lee side", w.In(Skin(Lee, 0.55f, -4f)), new Vector3(0.5f, 1.5f, 5f), w.turn);
        c.Solid("the mast", w.In(Vector3.Lerp(foot, head, 0.25f)), new Vector3(0.34f, MastLong * 0.5f, 0.34f), w.turn * Quaternion.FromToRotation(Vector3.up, (head - foot).normalized));
        return c;
    }

    public static Vector3 MastHead() => new Vector3(0f, 0.35f, 1.1f) + new Vector3(-0.02f, 1f, -0.09f).normalized * MastLong;

    public static (Vector3 a, Vector3 b) YardEnds()
    {
        var at = Vector3.Lerp(new Vector3(0f, 0.35f, 1.1f), MastHead(), YardUp / MastLong) + new Vector3(0f, 0f, 0.25f);
        var way = Quaternion.Euler(0f, 14f, 0f) * Quaternion.Euler(0f, 0f, -30f) * Vector3.right;
        return (at - way * YardHalf, at + way * YardHalf);
    }

    static float Hem(float u) => (u <= SunAt ? 0.84f + 0.1f * Mathf.Sin(u * 9f + 0.5f) : Mathf.Lerp(0.3f, 0.16f, (u - SunAt) * 3f)) + 0.07f * Mathf.Sin(u * 31f) + 0.05f * Mathf.Sin(u * 57f + 1f);

    public const float SunAt = 0.56f, SunRound = 1.35f, SunDown = 2.2f;

    public static CayLaid Rag(CayPlan cay, Func<Vector2, float> high, int seed)
    {
        var c = new CayLaid(cay, high, seed * 31 + 2);
        var w = Where(c);
        var (a, b) = YardEnds();
        Vector3 from = w.In(a), to = w.In(b), wind = c.Way(0f), along = (to - from).normalized;
        const int across = 30, down = 16;
        float Drop(float u) => RagDrop * Mathf.Clamp(Hem(u), 0.12f, 1f);
        Vector3 Cloth(float u, float below)
        {
            float v = below / RagDrop, belly = 0.75f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, v * 1.15f)) + 0.65f * v * v + 0.16f * v * Mathf.Sin(u * 17f + v * 6f);
            return Vector3.Lerp(from, to, Mathf.Lerp(0.05f, 0.94f, u)) - Vector3.up * below + wind * (belly + 0.06f) + along * (0.12f * v * Mathf.Sin(v * 7f + u * 9f));
        }
        Vector3 At(int i, int j) => Cloth(i / (float)across, Drop(i / (float)across) * j / down);
        string Look(int i, int j) => i is 7 or 15 or 23 ? CityLooks.TanSail : Canvas;
        bool Torn(int i, int j) => (i - 25) * (i - 25) + (j - 8) * (j - 8) * 0.5f < 3.2f || i == 5 && j > 10 || i == 11 && j > 13;
        c.g.Sheet(across, down, At, Look, false, false, Torn);
        c.g.Sheet(across, down, (i, j) => At(i, j) - wind * 0.03f, Look, false, true, Torn);
        const int rays = 28;
        Vector3 Disc(int i, int j, float off)
        {
            float a = Mathf.PI * (0.5f + i / (float)rays), r = SunRound * j / 5f, u = SunAt + Mathf.Cos(a) * r / (YardHalf * 1.78f), below = SunDown - Mathf.Sin(a) * r;
            u -= 0.012f * Mathf.Abs(Mathf.Sin(below * 9f)) * Mathf.Clamp01(1f + Mathf.Cos(a) * 3f);
            return Cloth(u, Mathf.Min(below, Drop(u) - 0.02f)) + wind * off;
        }
        c.g.Sheet(rays, 5, (i, j) => Disc(i, j, 0.035f), (_, _) => Sun);
        c.g.Sheet(rays, 5, (i, j) => Disc(i, j, -0.065f), (_, _) => Sun, false, true);
        for (int k = 0; k <= 8; k++) c.Turns(Vector3.Lerp(from, to, Mathf.Lerp(0.06f, 0.93f, k / 8f)), along, 0.085f, 0.03f, 1, CityLooks.Rope);
        return c;
    }
}
