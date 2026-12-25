using UnityEngine;

// The chart's sheet while it is drawn (H10): its pixels as three floats each, blended with a colour, inked, dotted, lined and filled by triangles, in the look's ink or its red.
internal sealed class ChartCanvas
{
    public int w, h;
    public float[] c;
    public ChartLook look;
    public ChartRoom room;

    public void Blend(int x, int y, float r, float g, float b, float a)
    {
        if (x < 0 || y < 0 || x >= w || y >= h || a <= 0f) return;
        a = Mathf.Min(a, 1f);
        int k = (y * w + x) * 3;
        c[k] += (r - c[k]) * a;
        c[k + 1] += (g - c[k + 1]) * a;
        c[k + 2] += (b - c[k + 2]) * a;
    }

    public void Ink(int x, int y, float a) => Blend(x, y, look.inkR, look.inkG, look.inkB, a);

    public void Dot(float x, float y, float radius, float a, bool red = false)
    {
        int r = Mathf.CeilToInt(radius);
        for (int dy = -r; dy <= r; dy++)
            for (int dx = -r; dx <= r; dx++)
            {
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > radius + 0.5f) continue;
                float edge = Mathf.Clamp01(radius + 0.5f - d);
                int px = Mathf.RoundToInt(x) + dx, py = Mathf.RoundToInt(y) + dy;
                if (red) Blend(px, py, look.redR, look.redG, look.redB, a * edge);
                else Ink(px, py, a * edge);
            }
    }

    public void Line(float x0, float y0, float x1, float y1, float thick, float a, bool red = false)
    {
        float len = Mathf.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));
        int n = Mathf.Max(1, Mathf.CeilToInt(len * 2f));
        for (int k = 0; k <= n; k++)
        {
            float t = k / (float)n;
            Dot(x0 + (x1 - x0) * t, y0 + (y1 - y0) * t, thick * 0.5f, a * 0.5f, red);
        }
    }

    public void Triangle(Vector2 a, Vector2 b, Vector2 c2, float alpha, bool red = false)
    {
        int x0 = Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c2.x))), x1 = Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(b.x, c2.x)));
        int y0 = Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(b.y, c2.y))), y1 = Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(b.y, c2.y)));
        float area = (b.x - a.x) * (c2.y - a.y) - (b.y - a.y) * (c2.x - a.x);
        if (Mathf.Abs(area) < 1e-4f) return;
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                var p = new Vector2(x, y);
                float u = ((b.x - p.x) * (c2.y - p.y) - (b.y - p.y) * (c2.x - p.x)) / area;
                float v = ((c2.x - p.x) * (a.y - p.y) - (c2.y - p.y) * (a.x - p.x)) / area;
                if (u < 0f || v < 0f || u + v > 1f) continue;
                if (red) Blend(x, y, look.redR, look.redG, look.redB, alpha);
                else Ink(x, y, alpha);
            }
    }
}
