using UnityEngine;

// What frames the chart's sheet (H10): the border's teeth, the wind rose with the pole star at north, the knotted cord along the southern edge (a knot each day's sail of the crew's slowest boat, tied again at each redraw), the world's icy edges, and the marks where the sheet joins round the world.
internal static class ChartRim
{
    public static void Edges(Chart chart, ChartCanvas cv, System.Func<float, float> PY)
    {
        float reach = chart.settings.seaSeenMetres + chart.settings.seaCell;
        bool north = chart.whole, south = chart.whole;
        foreach (var k in chart.sea)
        {
            var c = Chart.CellOf(k);
            if ((c.y + 1) * chart.settings.seaCell >= World.North - reach) north = true;
            if (c.y * chart.settings.seaCell <= World.South + reach) south = true;
        }
        if (north) Wall(cv, PY(World.North), -1);
        if (south) Wall(cv, PY(World.South), 1);
    }

    static void Wall(ChartCanvas cv, float y, int inward)
    {
        if (y < -20f || y > cv.h + 20f) return;
        var look = cv.look;
        for (int x = 0; x < cv.w; x++)
        {
            float wy = y + 3f * Mathf.Sin(x * 0.07f) + 2f * ChartDrawing.Noise(x * 0.03f, 1f);
            cv.Dot(x, wy, 1.3f, 0.85f);
            for (int d = 1; d < 26; d++)
            {
                int py = Mathf.RoundToInt(wy) - inward * d;
                cv.Blend(x, py, look.fogR, look.fogG, look.fogB, 0.7f * (1f - d / 26f));
                if ((x + d * 2) % 7 == 0) cv.Ink(x, py, 0.25f * (1f - d / 26f));
            }
        }
    }

    public static void Border(ChartCanvas cv)
    {
        int b = cv.look.border;
        for (int y = 0; y < cv.h; y++)
            for (int x = 0; x < cv.w; x++)
            {
                int d = Mathf.Min(Mathf.Min(x, cv.w - 1 - x), Mathf.Min(y, cv.h - 1 - y));
                if (d > b) continue;
                if (d == 7 || d == 8 || d == b || d == b - 1) cv.Ink(x, y, 0.8f);
                else if (d > 9 && d < b - 1)
                {
                    int along = d == Mathf.Min(y, cv.h - 1 - y) ? x : y;
                    float f = (along % 16) / 16f;
                    float tooth = (1f - Mathf.Abs(2f * f - 1f)) * (b - 11);
                    if (d - 10 < tooth) cv.Ink(x, y, 0.55f);
                }
            }
    }

    public static void Rose(ChartCanvas cv)
    {
        int r = cv.look.roseRadius;
        float cx = cv.w - cv.look.border - r - 24, cy = cv.look.border + r + 40;
        for (int k = 0; k < 64; k++)
        {
            float a = k / 64f * 2f * Mathf.PI;
            cv.Dot(cx + Mathf.Cos(a) * r * 0.32f, cy + Mathf.Sin(a) * r * 0.32f, 0.8f, 0.8f);
        }
        for (int k = 15; k >= 0; k--)
        {
            float a = k * Mathf.PI / 8f;
            float len = k % 4 == 0 ? r : k % 2 == 0 ? r * 0.62f : r * 0.42f;
            var tip = new Vector2(cx + Mathf.Sin(a) * len, cy - Mathf.Cos(a) * len);
            float side = k % 4 == 0 ? 0.13f : 0.1f;
            var left = new Vector2(cx + Mathf.Sin(a - Mathf.PI / 2f) * r * side, cy - Mathf.Cos(a - Mathf.PI / 2f) * r * side);
            var right = new Vector2(cx + Mathf.Sin(a + Mathf.PI / 2f) * r * side, cy - Mathf.Cos(a + Mathf.PI / 2f) * r * side);
            var mid = new Vector2(cx, cy);
            cv.Triangle(left, tip, mid, k % 2 == 0 ? 0.85f : 0.5f, k == 0);
            cv.Triangle(mid, tip, right, k % 4 == 0 ? 0.25f : 0.2f);
            cv.Line(left.x, left.y, tip.x, tip.y, 1.1f, 0.9f);
            cv.Line(right.x, right.y, tip.x, tip.y, 1.1f, 0.9f);
        }
        float sx = cx, sy = cy - r - 12f;
        for (int k = 0; k < 4; k++)
        {
            float a = k * Mathf.PI / 4f;
            cv.Line(sx - Mathf.Cos(a) * 7f, sy - Mathf.Sin(a) * 7f, sx + Mathf.Cos(a) * 7f, sy + Mathf.Sin(a) * 7f, 1.3f, 0.9f, true);
        }
        cv.Dot(sx, sy, 2.2f, 0.95f, true);
    }

    public static void Cord(Chart chart, ChartCanvas cv, float mpp, ChartPicture picture)
    {
        var look = cv.look;
        float day = chart.span.daySail > 0f ? chart.span.daySail : chart.DaySail;
        float x0 = look.border + look.cordInset, x1 = cv.w - look.border - look.cordInset, y0 = cv.h - look.border - look.cordInset;
        float length = x1 - x0, spacing = day / mpp;
        for (float t = -10f; t <= length + 10f; t += 0.5f)
            cv.Dot(x0 + t, y0 + 1.2f * Mathf.Sin(t * 0.3f), 0.7f, 0.5f);
        cv.Line(x0 - 10f, y0, x0 - 16f, y0 - 6f, 1.2f, 0.7f);
        cv.Line(x1 + 10f, y0, x1 + 16f, y0 - 6f, 1.2f, 0.7f);
        int knots = Mathf.FloorToInt(length / spacing + 1e-4f);
        for (int k = 0; k <= knots; k++)
        {
            float x = x0 + k * spacing;
            bool big = look.bigKnotEvery > 0 && k > 0 && k % look.bigKnotEvery == 0;
            float r = big ? look.knot * 1.4f : look.knot;
            cv.Dot(x, y0, r, 0.95f);
            cv.Line(x, y0 - r, x + 1.5f, y0 - r - 4f, 1.2f, 0.8f);
        }
        picture.cordKnots = knots;
        picture.knotMetres = day;
        picture.cordMetres = length * mpp;
        picture.cordPixels = length;
    }

    public static void Joins(ChartCanvas cv)
    {
        float y = cv.h * 0.5f;
        foreach (var (x, dir) in new[] { (cv.look.border + 14f, -1f), (cv.w - cv.look.border - 14f, 1f) })
            for (int k = 0; k < 3; k++)
            {
                float yy = y + (k - 1) * 14f;
                cv.Line(x - 8f, yy - 4f * Mathf.Sin(k), x + 8f, yy + 4f * Mathf.Sin(k), 1.6f, 0.8f);
                cv.Line(x + 8f * dir, yy, x + 2f * dir, yy - 5f, 1.4f, 0.8f);
                cv.Line(x + 8f * dir, yy, x + 2f * dir, yy + 5f, 1.4f, 0.8f);
            }
    }
}
