using System;
using UnityEngine;

// The roofs that make a Japanese castle look like one (#1823), copied from the user's tenshu.py: eaves that sweep down flat and rise at their corners, with a tiled hip over each corner and white boards beneath; the hipped roof with a gable in its top; the small gables on a long side, straight or curved like a brow; the gilded fish on the ridge.
public sealed partial class CastleShape
{
    public CastleIsleStuff roofing = CastleIsleStuff.Tile;
    CastleIsleStuff Brim => roofing == CastleIsleStuff.Thatch ? CastleIsleStuff.Thatch : CastleIsleStuff.Edge;

    static readonly float[] across = { -1f, -0.93f, -0.82f, -0.66f, -0.4f, 0f, 0.4f, 0.66f, 0.82f, 0.93f, 1f };
    static readonly float[] down = { 0f, 0.24f, 0.55f, 1f };

    Vector3 Side(int k, float n, float t, float y) => k switch { 0 => V(n, y, t), 1 => V(-t, y, n), 2 => V(-n, y, -t), _ => V(t, y, -n) };

    public void Eaves(float cx, float cz, float outA, float outB, float low, float inA, float inB, float high, float lift, Color tiles, Color trim, bool boards = true)
    {
        var mid = V(cx, 0f, cz);
        for (int k = 0; k < 4; k++)
        {
            bool turned = k % 2 == 1;
            float oa = turned ? outB : outA, ob = turned ? outA : outB, ia = turned ? inB : inA, ib = turned ? inA : inB, slope = Mathf.Sqrt((oa - ia) * (oa - ia) + (high - low) * (high - low));
            Vector3 P(float u, float v)
            {
                float w = Mathf.Abs(u), corner = 0.26f * w * w * w * w * w, n = oa + corner, t = u * (ob + corner);
                return mid + Side(k, n + (ia - n) * v, t + (u * ib - t) * v, low + (high - low) * Mathf.Pow(v, 1.28f) + lift * w * w * w * w * Mathf.Pow(1f - v, 1.6f));
            }
            var out_ = Side(k, 1f, 0f, 0f);
            Sheet(P, (u, v) => new Vector2(u * (ob + (ib - ob) * v), v * slope), tiles);
            for (int i = 0; i + 1 < across.Length; i++)
            {
                Vector3 a = P(across[i], 0f), b = P(across[i + 1], 0f), d = V(0f, -0.13f, 0f), e = V(0f, -0.26f, 0f), back = out_ * -0.12f;
                Quad(a + d, b + d, b, a, Brim, tiles, out_);
                Quad(a + e + back, b + e + back, b + d + back * 0.3f, a + d + back * 0.3f, CastleIsleStuff.Wood, trim, out_);
                if (!boards) continue;
                float t0 = across[i] * (ib + (ob - ib) * 0.1f), t1 = across[i + 1] * (ib + (ob - ib) * 0.1f), under = low + (high - low) * 0.05f - 0.16f;
                Quad(a + e + back, b + e + back, mid + Side(k, ia + 0.02f, t1, under), mid + Side(k, ia + 0.02f, t0, under), CastleIsleStuff.Boards, CastleColours.White * 0.92f, Vector3.down);
            }
            Hip(P);
            if (fine != null && boards) fine.Rafters(P, k, mid, ob, ib, ia, low + (high - low) * 0.05f - 0.16f);
        }
    }

    void Rafters(System.Func<float, float, Vector3> P, int k, Vector3 mid, float ob, float ib, float ia, float under)
    {
        const float Apart = 0.46f, Half = 0.055f, Deep = 0.12f;
        int many = Mathf.FloorToInt(2f * ob * 0.97f / Apart);
        for (int i = 0; i <= many; i++)
        {
            float t = (i / (float)many * 2f - 1f) * ob * 0.97f, u = t / ob, root = Mathf.Clamp(t, -ib - 0.3f, ib + 0.3f);
            Vector3 edge = P(u, 0f) + V(0f, -0.27f, 0f) - Side(k, 1f, 0f, 0f) * 0.16f, wall = mid + Side(k, ia + 0.02f, root, under - 0.01f), way = (edge - wall).normalized, side = Vector3.Cross(way, Vector3.up).normalized * Half, down = V(0f, -Deep, 0f);
            var c = CastleColours.Cedar * 1.15f;
            Quad(wall - side + down, wall + side + down, edge + side + down, edge - side + down, CastleIsleStuff.Wood, c, Vector3.down);
            Quad(wall - side, edge - side, edge - side + down, wall - side + down, CastleIsleStuff.Wood, c * 0.85f, -side);
            Quad(wall + side, edge + side, edge + side + down, wall + side + down, CastleIsleStuff.Wood, c * 0.85f, side);
            Quad(edge - side, edge + side, edge + side + down, edge - side + down, CastleIsleStuff.Plaster, CastleColours.White * 0.92f, way);
        }
    }

    void Sheet(System.Func<float, float, Vector3> P, System.Func<float, float, Vector2> laid, Color tiles)
    {
        int first = at.Count, wide = across.Length;
        for (int k = 0; k < down.Length * wide; k++)
        {
            float u = across[k % wide], v = down[k / wide];
            var n = Vector3.Cross(P(Mathf.Min(1f, u + 0.02f), v) - P(Mathf.Max(-1f, u - 0.02f), v), P(u, Mathf.Min(1f, v + 0.02f)) - P(u, Mathf.Max(0f, v - 0.02f)));
            Corner(P(u, v), n.y < 0f ? -n : n, laid(u, v), roofing, tiles);
        }
        for (int k = 0; k < (down.Length - 1) * wide; k++)
        {
            if (k % wide == wide - 1) continue;
            int p = first + k;
            Tri(p, p + 1, p + wide + 1);
            Tri(p, p + wide + 1, p + wide);
        }
    }

    void Hip(System.Func<float, float, Vector3> P)
    {
        var hip = new Vector3[5];
        var thick = new float[5];
        for (int i = 0; i < 5; i++)
        {
            hip[i] = P(1f, i * 0.25f) + V(0f, 0.09f, 0f);
            thick[i] = 0.17f;
        }
        hip[0] += (hip[0] - hip[1]).normalized * 0.12f + V(0f, 0.08f, 0f);
        Tube(hip, thick, 6, CastleIsleStuff.Ridge, CastleColours.Ridge, true);
    }

    public void Gable(Vector3 foot, float degrees, float half, float rise, float deep, bool brow, Color tiles, Color trim, bool gilded = true)
    {
        const int Many = 12;
        float r = degrees * Mathf.Deg2Rad;
        Vector3 d = V(Mathf.Cos(r), 0f, Mathf.Sin(r)), l = V(-d.z, 0f, d.x);
        float Up(float u)
        {
            float w = Mathf.Abs(u);
            return brow ? rise * (0.5f + 0.5f * Mathf.Cos(Mathf.PI * Mathf.Min(1f, w * 1.05f))) + 0.1f * w * w * w * w : rise * Mathf.Pow(1f - w, 1.22f) + 0.12f * Mathf.Pow(w, 6f);
        }
        Vector3 P(float u, float back, float more) => foot + l * (u * half * 1.13f) - d * back + V(0f, Up(u) + more, 0f);
        float run = 0f;
        for (int k = 0; k < Many; k++)
        {
            float a = k * 2f / Many - 1f, b = a + 2f / Many, o = 0.34f;
            var look = V(0f, 1f, 0f) + l * ((a + b) * 0.4f);
            float step = (P(b, 0f, 0f) - P(a, 0f, 0f)).magnitude;
            int first = at.Count;
            var n = Vector3.Cross(P(b, 0f, 0f) - P(a, 0f, 0f), d);
            if (n.y < 0f) n = -n;
            foreach (var (u, back, along) in new[] { (a, -o, run), (b, -o, run + step), (b, deep, run + step), (a, deep, run) }) Corner(P(u, back, 0.12f), n, new Vector2(back, along), roofing, tiles);
            Tri(first, first + 1, first + 2);
            Tri(first, first + 2, first + 3);
            run += step;
            Quad(P(a, -o, 0f), P(b, -o, 0f), P(b, -o, 0.12f), P(a, -o, 0.12f), Brim, tiles, d);
            Quad(P(a, -o + 0.05f, -0.24f), P(b, -o + 0.05f, -0.24f), P(b, -o + 0.05f, 0f), P(a, -o + 0.05f, 0f), CastleIsleStuff.Wood, trim, d);
            Quad(P(a, -o + 0.05f, -0.24f), P(b, -o + 0.05f, -0.24f), P(b, 0f, -0.2f), P(a, 0f, -0.2f), CastleIsleStuff.Boards, CastleColours.White * 0.9f, Vector3.down - look * 0.1f);
            Vector3 fa = foot + l * (a * half), fb = foot + l * (b * half);
            Quad(fa - V(0f, 0.4f, 0f), fb - V(0f, 0.4f, 0f), fb + V(0f, Up(b), 0f), fa + V(0f, Up(a), 0f), CastleIsleStuff.Plaster, CastleColours.White, d);
        }
        Tube(new[] { P(0f, -0.44f, 0.26f), P(0f, -0.1f, 0.2f), P(0f, deep, 0.2f) }, new[] { 0.17f, 0.15f, 0.15f }, 6, CastleIsleStuff.Ridge, CastleColours.Ridge, true);
        if (!gilded) return;
        float e = 0.17f * Mathf.Min(1.6f, rise);
        Vector3 g = P(0f, -0.31f, -0.2f);
        Vector3 G(float s, float h) => g + l * s + V(0f, h, 0f);
        Quad(G(0f, -3f * e), G(e, -1.7f * e), G(0.5f * e, -0.4f * e), G(-0.5f * e, -0.4f * e), CastleIsleStuff.Gold, CastleColours.Gold, d);
        Triangle(G(0f, -3f * e), G(-0.5f * e, -0.4f * e), G(-e, -1.7f * e), CastleIsleStuff.Gold, CastleColours.Gold, d);
    }

    public float Crown(float cx, float cz, float a, float b, float low, float over, float high, Color tiles, Color trim, float lift = 0.5f, bool fishes = false, bool gilded = true)
    {
        float inA = a * 0.86f, inB = b * 0.56f, step = high * 0.4f, top = low + high;
        Eaves(cx, cz, a + over, b + over, low, inA, inB, low + step, lift, tiles, trim);
        const int Many = 5;
        float end = inA + 0.42f;
        float High(float t) => low + step - 0.02f + (high - step) * Mathf.Pow(t, 1.18f);
        for (int s = -1; s <= 1; s += 2)
        {
            int first = at.Count;
            float run = 0f;
            for (int k = 0; k <= Many; k++)
            {
                float t = k / (float)Many, rise = High(t) - High(Mathf.Max(0f, t - 1f / Many));
                if (k > 0) run += Mathf.Sqrt(inB * inB / (Many * Many) + rise * rise);
                var n = V(0f, inB, s * (high - step) * 1.18f * Mathf.Pow(Mathf.Max(t, 0.05f), 0.18f));
                foreach (float x in new[] { -end, end }) Corner(V(cx + x, High(t) + 0.06f, cz + s * inB * 1.03f * (1f - t)), n, new Vector2(x, run), roofing, tiles);
            }
            for (int k = 0; k < Many; k++)
            {
                int p = first + k * 2;
                Tri(p, p + 1, p + 3);
                Tri(p, p + 3, p + 2);
                float t0 = k / (float)Many, t1 = (k + 1f) / Many, z0 = cz + s * inB * 1.03f * (1f - t0), z1 = cz + s * inB * 1.03f * (1f - t1), y0 = High(t0), y1 = High(t1), foot = low + step - 0.2f;
                foreach (int e in new[] { -1, 1 })
                {
                    float o = cx + e * end, i = cx + e * (inA - 0.05f);
                    Quad(V(o, y0 - 0.3f, z0), V(o, y1 - 0.3f, z1), V(o, y1 + 0.06f, z1), V(o, y0 + 0.06f, z0), CastleIsleStuff.Wood, trim, V(e, 0f, 0f));
                    Quad(V(i, foot, z0), V(i, foot, z1), V(i, y1, z1), V(i, y0, z0), CastleIsleStuff.Plaster, CastleColours.White, V(e, 0f, 0f));
                    Quad(V(i, y0 - 0.02f, z0), V(i, y1 - 0.02f, z1), V(o, y1 - 0.3f, z1), V(o, y0 - 0.3f, z0), CastleIsleStuff.Boards, CastleColours.White * 0.9f, Vector3.down);
                }
            }
        }
        Box(cx - end - 0.05f, cx + end + 0.05f, top, top + 0.42f, cz - 0.17f, cz + 0.17f, CastleIsleStuff.Ridge, CastleColours.Ridge, Sides.Lid, false);
        for (int e = -1; e <= 1; e += 2)
        {
            if (gilded)
            {
                float g = 0.2f * Mathf.Min(1.7f, high * 0.45f), x = cx + e * (end + 0.02f), y = top - 0.3f;
                Quad(V(x, y - 3f * g, cz), V(x, y - 1.7f * g, cz + g), V(x, y - 0.3f * g, cz + 0.5f * g), V(x, y - 0.3f * g, cz - 0.5f * g), CastleIsleStuff.Gold, CastleColours.Gold, V(e, 0f, 0f));
                Triangle(V(x, y - 3f * g, cz), V(x, y - 1.7f * g, cz - g), V(x, y - 0.3f * g, cz - 0.5f * g), CastleIsleStuff.Gold, CastleColours.Gold, V(e, 0f, 0f));
            }
            if (fishes) Fish(V(cx + e * (end - 0.5f), top + 0.38f, cz), -e);
        }
        return top + 0.42f;
    }

    void Fish(Vector3 p, float inward)
    {
        Tube(new[] { p, p + V(0.02f * inward, 0.45f, 0f), p + V(0.2f * inward, 0.92f, 0f), p + V(0.1f * inward, 1.35f, 0f), p + V(-0.22f * inward, 1.75f, 0f) }, new[] { 0.36f, 0.34f, 0.25f, 0.15f, 0.05f }, 7, CastleIsleStuff.Gold, CastleColours.Gold, true);
        for (int s = -1; s <= 1; s += 2) Quad(p + V(-0.1f * inward, 1.55f, 0f), p + V(-0.5f * inward, 2.15f, 0.22f * s), p + V(-0.12f * inward, 2.02f, 0.05f * s), p + V(0.3f * inward, 2.25f, 0.2f * s), CastleIsleStuff.Gold, CastleColours.Gold, V(0f, 0.2f, s));
    }
}
