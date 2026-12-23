using System.Collections.Generic;
using UnityEngine;

// A panel of line curves on a Png, with its axes, grid, ticks and a key, for the experiment's lever curves.
public sealed class Plot
{
    public readonly struct Curve
    {
        public readonly string name;
        public readonly IReadOnlyList<Vector2> points;
        public readonly (byte r, byte g, byte b) colour;
        public readonly int thick;

        public Curve(string name, IReadOnlyList<Vector2> points, (byte, byte, byte) colour, int thick)
        {
            this.name = name;
            this.points = points;
            this.colour = colour;
            this.thick = thick;
        }
    }

    readonly Png png;
    readonly int left, top, width, height;
    readonly float x0, x1, y0, y1;

    public Plot(Png png, int left, int top, int width, int height, float x0, float x1, float y0, float y1)
    {
        this.png = png;
        this.left = left;
        this.top = top;
        this.width = width;
        this.height = height;
        this.x0 = x0;
        this.x1 = x1;
        this.y0 = y0;
        this.y1 = y1;
    }

    int Px(float x) => left + Mathf.RoundToInt((x - x0) / (x1 - x0) * width);
    int Py(float y) => top + height - Mathf.RoundToInt((y - y0) / (y1 - y0) * height);

    public void Frame(string title, string xName, string yName, float xStep, float yStep)
    {
        for (float x = x0; x <= x1 + 1e-3f; x += xStep)
        {
            Line(Px(x), top, Px(x), top + height, 225, 225, 225, 1);
            string s = x.ToString("0", System.Globalization.CultureInfo.InvariantCulture);
            Font.Write(png, Px(x) - s.Length * 4, top + height + 8, s, 2, 60, 60, 60);
        }
        for (float y = y0; y <= y1 + 1e-4f; y += yStep)
        {
            bool zero = Mathf.Abs(y) < 1e-4f;
            Line(left, Py(y), left + width, Py(y), zero ? (byte)90 : (byte)225, zero ? (byte)90 : (byte)225, zero ? (byte)90 : (byte)225, zero ? 2 : 1);
            string s = y.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
            Font.Write(png, left - 10 - s.Length * 8, Py(y) - 5, s, 2, 60, 60, 60);
        }
        Line(left, top, left, top + height, 60, 60, 60, 1);
        Line(left, top + height, left + width, top + height, 60, 60, 60, 1);
        Font.Write(png, left, top - 34, title, 3, 20, 20, 20);
        Font.Write(png, left + width / 2 - xName.Length * 4, top + height + 30, xName, 2, 60, 60, 60);
        Font.Write(png, left, top - 12, yName, 2, 60, 60, 60);
    }

    public void Draw(Curve c)
    {
        for (int i = 1; i < c.points.Count; i++)
            Line(Px(c.points[i - 1].x), Py(c.points[i - 1].y), Px(c.points[i].x), Py(c.points[i].y), c.colour.r, c.colour.g, c.colour.b, c.thick);
    }

    public void Key(IReadOnlyList<Curve> curves, int x, int y)
    {
        foreach (var c in curves)
        {
            Line(x, y + 5, x + 30, y + 5, c.colour.r, c.colour.g, c.colour.b, Mathf.Max(c.thick, 2));
            Font.Write(png, x + 38, y, c.name, 2, 30, 30, 30);
            y += 20;
        }
    }

    public void Mark(float x, float y, byte r, byte g, byte b)
    {
        int cx = Px(x), cy = Py(y);
        for (int dy = -4; dy <= 4; dy++)
            for (int dx = -4; dx <= 4; dx++)
                if (dx * dx + dy * dy <= 16) png.Set(cx + dx, cy + dy, r, g, b);
    }

    void Line(int xa, int ya, int xb, int yb, byte r, byte g, byte b, int thick)
    {
        int steps = System.Math.Max(System.Math.Max(System.Math.Abs(xb - xa), System.Math.Abs(yb - ya)), 1);
        int half = thick / 2;
        for (int i = 0; i <= steps; i++)
        {
            int x = xa + (xb - xa) * i / steps, y = ya + (yb - ya) * i / steps;
            for (int dy = -half; dy < thick - half; dy++)
                for (int dx = -half; dx < thick - half; dx++) png.Set(x + dx, y + dy, r, g, b);
        }
    }

    public static void Fill(Png png, int x, int y, int w, int h, byte r, byte g, byte b)
    {
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++) png.Set(x + i, y + j, r, g, b);
    }

    public static void Blank(Png png)
    {
        Fill(png, 0, 0, png.width, png.height, 255, 255, 255);
    }
}
