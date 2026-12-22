using System;

// Lines, dots and rings drawn into a Png for the experiment's pictures.
public static class Draw
{
    public static void Fill(Png png, int x0, int y0, int x1, int y1, byte r, byte g, byte b)
    {
        for (int y = Math.Max(0, y0); y < Math.Min(png.height, y1); y++)
            for (int x = Math.Max(0, x0); x < Math.Min(png.width, x1); x++)
                png.Set(x, y, r, g, b);
    }

    public static void Dot(Png png, double cx, double cy, double radius, byte r, byte g, byte b)
    {
        int reach = (int)Math.Ceiling(radius);
        for (int y = -reach; y <= reach; y++)
            for (int x = -reach; x <= reach; x++)
                if (x * x + y * y <= radius * radius) png.Set((int)Math.Round(cx) + x, (int)Math.Round(cy) + y, r, g, b);
    }

    public static void Line(Png png, double x0, double y0, double x1, double y1, double width, byte r, byte g, byte b, double dash = 0)
    {
        double length = Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));
        if (length > 20000) return;
        int steps = Math.Max(1, (int)Math.Ceiling(length * 2));
        for (int i = 0; i <= steps; i++)
        {
            double t = (double)i / steps;
            if (dash > 0 && (int)(t * length / dash) % 2 == 1) continue;
            Dot(png, x0 + (x1 - x0) * t, y0 + (y1 - y0) * t, width * 0.5, r, g, b);
        }
    }

    public static void Ring(Png png, double cx, double cy, double radius, byte r, byte g, byte b)
    {
        int steps = Math.Max(24, (int)(radius * 8));
        for (int i = 0; i < steps; i++)
        {
            double a = i * 2 * Math.PI / steps;
            png.Set((int)Math.Round(cx + Math.Cos(a) * radius), (int)Math.Round(cy + Math.Sin(a) * radius), r, g, b);
        }
    }
}
