using UnityEngine;

// What the sea has thrown up on the starting cay as paintings and shapes (#1700): a wreck's planks gone silver, each with its own grain, cracks, nail holes and the rust under them, sand blown over its weather side, and lumps of dead coral pitted and grey in the hollows; a plank is laid with one end and one edge under the sand.
public static class WreckPaint
{
    public const int Strips = 8, Silver = 4, Brown = 6;
    public const float StripWide = 0.27f, StripLong = 3.2f, CoralAcross = 1f;

    static float U(int a, int b, int salt) => 0.5f + 0.5f * KitNoise.Hash(a, b, salt);

    static Color Times(Color c, float by) => new(c.r * by, c.g * by, c.b * by, 1f);

    static float Ease(float from, float to, float x) => HullPaint.Ease(from, to, x);

    static float Weave(float u, float v, int around, int up, int salt) => HullPaint.Woven(u * around, v * up, around, up, salt);

    public static KitPainting Planks(string name)
    {
        Color At(float u, float v)
        {
            int k = Mathf.Min((int)(u * Strips), Strips - 1);
            float f = u * Strips - k, off = Mathf.Min(f, 1f - f) * StripWide, along = v * StripLong;
            float grain = Weave(u, v, Strips * 34, 14, 9801), fine = Weave(u, v, Strips * 90, 40, 9802), streak = Weave(u, v, Strips * 11, 5, 9803), patch = Weave(u, v, Strips * 3, 9, 9804);
            var own = k < Silver ? Color.Lerp(WreckPalette.SilverWood, WreckPalette.BrownWood, 0.3f * U(k, 1, 9805)) : k < Brown ? WreckPalette.BrownWood : WreckPalette.OldTar;
            var c = Color.Lerp(own, k < Silver ? WreckPalette.BrownWood : WreckPalette.SilverWood, Ease(0.45f, 0.85f, 0.6f * patch + 0.4f * streak) * 0.6f);
            c = Times(c, 0.62f + 0.4f * grain + 0.16f * fine + 0.18f * streak);
            float crack = Weave(u, v, Strips * 15, 3, 9806);
            c = Times(c, 1f - 0.65f * Ease(0.86f, 0.96f, crack) * Ease(0.35f, 0.6f, fine * 0.4f + patch * 0.6f));
            for (int row = 0; row < 5; row++)
                foreach (float side in new[] { 0.24f, 0.74f })
                {
                    int at = row * 2 + (side < 0.5f ? 0 : 1);
                    float dx = (f - side - 0.05f * (U(k, at, 9807) - 0.5f)) * StripWide, dy = along - (0.2f + 0.68f * row + 0.05f * U(k, at, 9808));
                    float hole = Mathf.Sqrt(dx * dx + dy * dy), run = Mathf.Abs(dx) + 0.12f * Mathf.Abs(dy);
                    c = Color.Lerp(c, Times(WreckPalette.Rust, 0.8f + 0.5f * grain), 0.5f * Ease(0.026f, 0.006f, run) * (0.4f + 0.6f * U(k, at, 9809)));
                    c = Color.Lerp(c, WreckPalette.NailHole, 0.92f * Ease(0.0105f, 0.0065f, hole));
                }
            c = Color.Lerp(c, Times(WreckPalette.SilverWood, 1.12f), 0.55f * Ease(0.03f, 0.008f, off) * Ease(0.25f, 0.6f, fine));
            float blown = Weave(u, v, Strips * 2, 7, 9810) * 0.6f + Weave(u, v, Strips * 6, 24, 9811) * 0.4f;
            float drift = Ease(0.5f, 0.06f, f + 0.7f * (blown - 0.42f));
            c = Color.Lerp(c, Times(WreckPalette.BlownSand, 0.9f + 0.16f * fine), Ease(0.35f, 0.65f, drift + 0.45f * (fine - 0.5f)));
            return c;
        }
        return new KitPainting(name, 1024, 1024, At);
    }

    public static KitPainting Coral(string name)
    {
        Color At(float u, float v)
        {
            float broad = Weave(u, v, 5, 5, 9821), middle = Weave(u, v, 15, 15, 9822), pits = Weave(u, v, 52, 52, 9823), fine = Weave(u, v, 128, 128, 9824);
            var c = Color.Lerp(WreckPalette.CoralWhite, WreckPalette.CoralGrey, Ease(0.35f, 0.75f, 0.55f * broad + 0.45f * middle));
            c = Times(c, 1f - 0.42f * Ease(0.55f, 0.85f, pits) * Ease(0.25f, 0.55f, middle));
            return Times(c, 0.86f + 0.22f * fine);
        }
        return new KitPainting(name, 512, 512, At, laying: new KitLaying(CoralAcross, CoralAcross));
    }

    static void Side(GrownSkin g, Vector3[] p, Vector2[] uv, Vector3 way)
    {
        int first = g.vertices.Count;
        for (int k = 0; k < 4; k++)
        {
            g.vertices.Add(p[k]);
            g.normals.Add(way);
            GrownSkin.Lay(g.uvs, first + k, uv[k]);
        }
        bool turned = Vector3.Dot(Vector3.Cross(p[1] - p[0], p[2] - p[0]), way) < 0f;
        foreach (int k in turned ? new[] { 0, 2, 1, 0, 3, 2 } : new[] { 0, 1, 2, 0, 2, 3 }) g.triangles.Add(first + k);
    }

    static void Three(GrownSkin g, Vector3 a, Vector3 b, Vector3 c, Vector2 ua, Vector2 ub, Vector2 uc, Vector3 way)
    {
        int first = g.vertices.Count;
        foreach (var (p, uv) in new[] { (a, ua), (b, ub), (c, uc) })
        {
            g.vertices.Add(p);
            g.normals.Add(way);
            GrownSkin.Lay(g.uvs, g.vertices.Count - 1, uv);
        }
        bool turned = Vector3.Dot(Vector3.Cross(b - a, c - a), way) < 0f;
        g.triangles.Add(first);
        g.triangles.Add(first + (turned ? 2 : 1));
        g.triangles.Add(first + (turned ? 1 : 2));
    }

    static float Tooth(int k, int teeth, int strip) => k == 0 ? -0.5f : k == teeth ? 0.5f : -0.5f + (k + 0.7f * (U(k, strip, 9832) - 0.5f)) / teeth;

    public static void Plank(Grown grown, Vector3 centre, Quaternion turn, float wide, float thick, float length, int strip, float from, float[] torn)
    {
        var g = grown.Of(CityLooks.WreckPlank);
        Vector3 P(float x, float y, float z) => grown.Placed(centre + turn * new Vector3(x * wide, y * thick, z));
        Vector3 Way(Vector3 w) => grown.turn * (turn * w);
        Vector2 On(float x, float z) => new((strip + Mathf.Clamp(x + 0.5f, 0.01f, 0.99f)) / Strips, (from + z + length * 0.5f) / StripLong);
        float half = length * 0.5f;
        foreach (float y in new[] { 0.5f, -0.5f })
            Side(g, new[] { P(-0.5f, y, -half), P(0.5f, y, -half), P(0.5f, y, half), P(-0.5f, y, half) }, new[] { On(-0.5f, -half), On(0.5f, -half), On(0.5f, half), On(-0.5f, half) }, Way(new Vector3(0f, y, 0f).normalized));
        foreach (float x in new[] { 0.5f, -0.5f })
            Side(g, new[] { P(x, -0.5f, -half), P(x, 0.5f, -half), P(x, 0.5f, half), P(x, -0.5f, half) }, new[] { On(0.3f, -half), On(0.45f, -half), On(0.45f, half), On(0.3f, half) }, Way(new Vector3(x, 0f, 0f).normalized));
        Side(g, new[] { P(-0.5f, -0.5f, -half), P(0.5f, -0.5f, -half), P(0.5f, 0.5f, -half), P(-0.5f, 0.5f, -half) }, new[] { On(0f, -half), On(0.5f, -half), On(0.5f, -half + 0.05f), On(0f, -half + 0.05f) }, Way(Vector3.back));
        for (int k = 0; k < torn.Length; k++)
        {
            float x0 = Tooth(k, torn.Length, strip), x1 = Tooth(k + 1, torn.Length, strip), xm = Mathf.Lerp(x0, x1, 0.2f + 0.6f * U(k, strip, 9831)), end = half + torn[k];
            foreach (float y in new[] { 0.5f, -0.5f }) Three(g, P(x0, y, half), P(x1, y, half), P(xm, y * 0.3f, end), On(x0, half), On(x1, half), On(xm, end), Way(new Vector3(0f, y, 0.02f).normalized));
        }
    }
}
