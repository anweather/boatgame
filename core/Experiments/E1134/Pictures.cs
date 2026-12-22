// E1134's drawn pictures: each case's sail over one roll, the sums above and the cloth below, shaded from the leeward quarter with three of its rows seen from above as the mast sees them; and its middle row's sideways motion against time, where folds travelling aft show as slanting stripes.
using System;
using UnityEngine;

public static class Pictures
{
    const int CellW = 250, ShadeH = 300, SectionH = 150, Frames = 6;
    static readonly Vector3 Light = new Vector3(0.4f, 0.8f, 0.45f).normalized;

    public static void Strip(Run[] runs, string stem)
    {
        foreach (var run in runs) Strip(run, $"{stem}-{run.rig.name}.png", 8f);
    }

    public static void Strip(Run run, string path, float from, int frames = Frames, float every = Rig.RollPeriod / Frames)
    {
        int cellH = ShadeH + SectionH;
        var png = new E1134Png(frames * CellW, 2 * cellH + 6);
        Fill(png, 0, 0, png.width, png.height, 0.13f, 0.15f, 0.18f);
        for (int row = 0; row < 2; row++)
            for (int k = 0; k < frames; k++)
            {
                int f = run.Frame(from + k * every);
                Cell(png, run, row == 1, f, k * CellW, row * (cellH + 6));
            }
        png.Save(path);
    }

    public static void Clip(Run run, string path, float from, float seconds, int perSecond = 15)
    {
        var frames = new System.Collections.Generic.List<E1134Png>();
        for (int k = 0; k < seconds * perSecond; k++)
        {
            var png = new E1134Png(2 * CellW, ShadeH);
            Fill(png, 0, 0, png.width, png.height, 0.13f, 0.15f, 0.18f);
            int f = run.Frame(from + k / (float)perSecond);
            Cell(png, run, false, f, 0, 0, false);
            Cell(png, run, true, f, CellW, 0, false);
            frames.Add(png);
        }
        E1134Png.SaveMoving(path, frames, perSecond);
    }

    static void Cell(E1134Png png, Run run, bool isCloth, int f, int x0, int y0, bool sections = true)
    {
        var rig = run.RigOf(isCloth);
        var pts = run.Of(isCloth)[f];
        float t = run.times[f];
        Fill(png, x0 + 2, y0, CellW - 4, ShadeH, 0.62f, 0.72f, 0.82f);
        if (sections) Fill(png, x0 + 2, y0 + ShadeH, CellW - 4, SectionH - 2, 0.93f, 0.93f, 0.9f);
        var look = run.rig;
        Vector3 eye = (look.Across * 1f + look.Chord * 0.55f + Vector3.up * 0.3f).normalized, ahead = -eye;
        Vector3 right = Vector3.Cross(Vector3.up, ahead).normalized, up = Vector3.Cross(ahead, right);
        Vector3 centre = look.OnBoat(new Vector3(0f, Rig.Foot + Rig.Tall * 0.45f, -Rig.Luff - Rig.Wide * 0.5f));
        float scale = 108f;
        Vector3 To(Vector3 p) => new((p - centre).Dot(right) * scale + x0 + CellW / 2, -(p - centre).Dot(up) * scale + y0 + ShadeH / 2, (p - centre).Dot(ahead));
        Line(png, To(rig.RolledAt(new Vector3(0f, -0.1f, 2.6f), t)), To(rig.RolledAt(new Vector3(0f, -0.1f, -2.6f), t)), 0.35f, 0.25f, 0.15f, 2);
        Line(png, To(rig.RolledAt(new Vector3(0f, 0f, 0f), t)), To(rig.RolledAt(new Vector3(0f, Rig.Foot + Rig.Tall + 0.15f, 0f), t)), 0.3f, 0.2f, 0.12f, 2);
        if (rig.sheeted && isCloth) Line(png, To(rig.Cleat(t)), To(pts[ClothSail.Clew]), 0.2f, 0.2f, 0.2f, 1);
        var depth = new float[CellW * ShadeH];
        Array.Fill(depth, float.PositiveInfinity);
        for (int j = 0; j < SailShape.Up; j++)
            for (int i = 0; i < SailShape.Across; i++)
            {
                int a = ClothSail.At(i, j), b = ClothSail.At(i + 1, j), c = ClothSail.At(i, j + 1), d = ClothSail.At(i + 1, j + 1);
                Tri(png, depth, pts[a], pts[b], pts[c], To, ahead, x0, y0);
                Tri(png, depth, pts[b], pts[d], pts[c], To, ahead, x0, y0);
            }
        Line(png, To(rig.RolledAt(rig.OnBoat(Rig.Flat(0, SailShape.Up)), t)), To(rig.RolledAt(rig.OnBoat(Rig.Flat(SailShape.Across, SailShape.Up)), t)), 0.3f, 0.2f, 0.12f, 2);
        if (!sections) return;
        float sx = 150f;
        int cx = x0 + 22, cy = y0 + ShadeH + SectionH / 2;
        for (int i = 0; i < 6; i++) png.Set(cx + (int)(i * 0.2f * sx), cy, 0.6f, 0.6f, 0.6f);
        int[] rows = { 2, Run.Mid, SailShape.Up - 2 };
        float[][] tone = { new[] { 0.85f, 0.35f, 0.1f }, new[] { 0.15f, 0.45f, 0.8f }, new[] { 0.2f, 0.6f, 0.25f } };
        for (int r = 0; r < rows.Length; r++)
        {
            Vector3 last = default;
            for (int i = 0; i <= SailShape.Across; i++)
            {
                Vector3 p = Rig.Heeled(pts[ClothSail.At(i, rows[r])], -rig.Roll(t));
                var s = new Vector3(cx + Vector3.Dot(p, rig.Chord) * sx, cy - Vector3.Dot(p, rig.Across) * sx, 0f);
                if (i > 0) Line(png, last, s, tone[r][0], tone[r][1], tone[r][2], 2);
                last = s;
            }
        }
        png.Dot(cx, cy, 3, 0.3f, 0.2f, 0.12f);
    }

    static float Dot(this Vector3 a, Vector3 b) => Vector3.Dot(a, b);

    static void Tri(E1134Png png, float[] depth, Vector3 a, Vector3 b, Vector3 c, Func<Vector3, Vector3> to, Vector3 ahead, int x0, int y0)
    {
        Vector3 n = Vector3.Cross(b - a, c - a).normalized;
        float lit = 0.3f + 0.7f * Mathf.Abs(Vector3.Dot(n, Light));
        bool front = Vector3.Dot(n, ahead) < 0f;
        float r = front ? 0.95f : 0.78f, g = front ? 0.88f : 0.7f, bl = front ? 0.72f : 0.55f;
        Vector3 A = to(a), B = to(b), Cc = to(c);
        int minX = Math.Max(x0 + 2, (int)Mathf.Floor(Mathf.Min(A.x, Mathf.Min(B.x, Cc.x)))), maxX = Math.Min(x0 + CellW - 3, (int)Mathf.Ceil(Mathf.Max(A.x, Mathf.Max(B.x, Cc.x))));
        int minY = Math.Max(y0, (int)Mathf.Floor(Mathf.Min(A.y, Mathf.Min(B.y, Cc.y)))), maxY = Math.Min(y0 + ShadeH - 1, (int)Mathf.Ceil(Mathf.Max(A.y, Mathf.Max(B.y, Cc.y))));
        float area = (B.x - A.x) * (Cc.y - A.y) - (Cc.x - A.x) * (B.y - A.y);
        if (Mathf.Abs(area) < 1e-6f) return;
        for (int y = minY; y <= maxY; y++)
            for (int x = minX; x <= maxX; x++)
            {
                float px = x + 0.5f, py = y + 0.5f;
                float w0 = ((B.x - px) * (Cc.y - py) - (Cc.x - px) * (B.y - py)) / area;
                float w1 = ((Cc.x - px) * (A.y - py) - (A.x - px) * (Cc.y - py)) / area;
                float w2 = 1f - w0 - w1;
                if (w0 < 0f || w1 < 0f || w2 < 0f) continue;
                float z = w0 * A.z + w1 * B.z + w2 * Cc.z;
                int k = (y - y0) * CellW + (x - x0);
                if (z >= depth[k]) continue;
                depth[k] = z;
                png.Set(x, y, r * lit, g * lit, bl * lit);
            }
    }

    public static void SpaceTime(Run[] runs, string path)
    {
        const int Px = 8, Gap = 14, Bar = 8;
        float seconds = 4f;
        int rowsH = (int)(seconds / Run.Dt) * 2;
        int blockW = (SailShape.Across + 1) * Px;
        int caseW = Bar + 4 + 4 * blockW + 3 * Gap / 2 + Gap;
        var png = new E1134Png(runs.Length * caseW + Gap, rowsH + 2 * Gap);
        Fill(png, 0, 0, png.width, png.height, 0.13f, 0.15f, 0.18f);
        for (int c = 0; c < runs.Length; c++)
        {
            var run = runs[c];
            int x = Gap + c * caseW;
            float[] starts = { 8f, 20f };
            for (int y = 0; y < rowsH; y++)
            {
                float roll = run.rig.Roll(starts[0] + y / 2 * Run.Dt) / Rig.RollDegrees;
                Fill(png, x, Gap + y, Bar, 1, 0.5f + 0.5f * Mathf.Max(roll, 0f), 0.5f, 0.5f + 0.5f * Mathf.Max(-roll, 0f));
            }
            x += Bar + 4;
            for (int w = 0; w < 2; w++)
                for (int s = 0; s < 2; s++)
                {
                    bool isCloth = s == 1;
                    var series = new float[SailShape.Across + 1][];
                    for (int i = 0; i <= SailShape.Across; i++)
                    {
                        series[i] = run.Side(isCloth, i, Run.Mid, starts[w], starts[w] + seconds);
                        float m = Run.Mean(series[i]);
                        for (int k = 0; k < series[i].Length; k++) series[i][k] -= m;
                    }
                    for (int i = 0; i <= SailShape.Across; i++)
                        for (int k = 0; k < series[i].Length && 2 * k + 1 < rowsH; k++)
                        {
                            float v = Mathf.Clamp(series[i][k] / 0.08f, -1f, 1f);
                            float r = v > 0 ? 1f - 0.1f * v : 1f + 0.85f * v, g = v > 0 ? 1f - 0.5f * v : 1f + 0.55f * v, b = v > 0 ? 1f - 0.9f * v : 1f + 0.15f * v;
                            Fill(png, x + i * Px, Gap + 2 * k, Px, 2, r, g, b);
                        }
                    x += blockW + (s == 0 ? Gap / 2 : Gap);
                }
        }
        png.Save(path);
    }

    static void Fill(E1134Png png, int x, int y, int w, int h, float r, float g, float b)
    {
        for (int yy = y; yy < y + h; yy++)
            for (int xx = x; xx < x + w; xx++) png.Set(xx, yy, r, g, b);
    }

    static void Line(E1134Png png, Vector3 a, Vector3 b, float r, float g, float bl, int thick)
    {
        int n = (int)Mathf.Max(Mathf.Abs(b.x - a.x), Mathf.Abs(b.y - a.y)) + 1;
        for (int k = 0; k <= n; k++)
        {
            float u = k / (float)n;
            int x = (int)(a.x + (b.x - a.x) * u), y = (int)(a.y + (b.y - a.y) * u);
            for (int dy = 0; dy < thick; dy++)
                for (int dx = 0; dx < thick; dx++) png.Set(x + dx, y + dy, r, g, bl);
        }
    }
}
