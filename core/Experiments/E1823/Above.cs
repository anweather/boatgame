// The castle island drawn from above for its maker (#1823): shaded by a low sun from the north-west, coloured by height, with whatever lines and dots are laid over it.
using System;
using UnityEngine;

public static class Above
{
    public static Picture Of(Func<Vector2, float> h, float half, int size, Func<Vector2, float, float, Color> paint = null)
    {
        var p = new Picture(size, size);
        float m = 2f * half / size;
        System.Threading.Tasks.Parallel.For(0, size, y =>
        {
            for (int x = 0; x < size; x++)
            {
                var at = new Vector2((x + 0.5f) * m - half, half - (y + 0.5f) * m);
                float z = h(at), dx = (h(at + new Vector2(2f, 0f)) - z) * 0.5f, dy = (h(at + new Vector2(0f, 2f)) - z) * 0.5f, steep = Mathf.Sqrt(dx * dx + dy * dy);
                float lit = Mathf.Clamp01(0.55f + 0.6f * (dx - dy) / Mathf.Sqrt(1f + steep * steep));
                var c = z < 0f ? Color.Lerp(new Color(0.35f, 0.6f, 0.65f), new Color(0.1f, 0.25f, 0.4f), -z / 14f) : paint != null ? paint(at, z, steep) : z < 2f ? new Color(0.85f, 0.8f, 0.65f) : steep > 0.8f ? new Color(0.6f, 0.58f, 0.55f) : new Color(0.3f, 0.45f, 0.25f);
                if (z > 0f && Mathf.Repeat(z, 10f) < steep * m) c *= 0.75f;
                p.Set(x, y, c.r * lit * 1.3f, c.g * lit * 1.3f, c.b * lit * 1.3f);
            }
        });
        return p;
    }

    public static void Line(Picture p, float half, Vector2[] line, int r, Color c)
    {
        float m = 2f * half / p.width;
        for (int k = 1; k < line.Length; k++)
        {
            int n = Mathf.CeilToInt((line[k] - line[k - 1]).magnitude / m) + 1;
            for (int i = 0; i <= n; i++)
            {
                var at = Vector2.Lerp(line[k - 1], line[k], i / (float)n);
                p.Dot((int)((at.x + half) / m), (int)((half - at.y) / m), r, c.r, c.g, c.b);
            }
        }
    }
}
