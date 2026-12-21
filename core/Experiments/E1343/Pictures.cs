using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The sheets of #1343's re-check: the share of glows that strike, as built and held, idle and acting, by the charge at the storm's heart; and how long the crew has from the glow to the strike, as built and held.
public static class Pictures
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static void Shares(string path, List<(bool held, float peak, double idle, double acting)> rows)
    {
        const int W = 760, H = 420, X0 = 70, Y0 = 360, Plot = 300;
        var png = new Png(W, H);
        Fill(png, 0, 0, W, H, 248, 247, 242);
        Font.Write(png, 10, 10, "SHARE OF GLOWS THAT STRIKE", 2, 30, 30, 30);
        for (int p = 0; p <= 100; p += 25)
        {
            int y = Y0 - p * Plot / 100;
            Fill(png, X0, y, W - X0 - 20, 1, 210, 210, 205);
            Font.Write(png, 20, y - 4, p + "%", 2, 90, 90, 90);
        }
        int aimIdle = Y0 - 67 * Plot / 100, aimAct = Y0 - 25 * Plot / 100;
        for (int x = X0; x < W - 20; x += 8) { Fill(png, x, aimIdle, 4, 2, 60, 140, 60); Fill(png, x, aimAct, 4, 2, 60, 60, 160); }
        Font.Write(png, X0 + 330, aimIdle - 14, "AIM IDLE >= 67%", 2, 60, 140, 60);
        Font.Write(png, X0 + 150, aimAct - 14, "AIM ACTING < 25%", 2, 60, 60, 160);
        int col = 0;
        foreach (var r in rows)
        {
            int x = X0 + 20 + col * 105 + (r.held ? 30 : 0);
            Bar(png, x, Y0, Plot, r.idle, 200, 70, 50);
            Bar(png, x + 32, Y0, Plot, r.acting, 70, 110, 200);
            Font.Write(png, x, Y0 + 8, (r.held ? "HELD " : "BUILT ") + r.peak.ToString("0.##", Inv), 2, 40, 40, 40);
            col++;
        }
        Fill(png, X0, 40, 12, 12, 200, 70, 50);
        Font.Write(png, X0 + 18, 42, "CREW IDLE", 2, 40, 40, 40);
        Fill(png, X0 + 160, 40, 12, 12, 70, 110, 200);
        Font.Write(png, X0 + 178, 42, "SAIL FURLED AT THE GLOW", 2, 40, 40, 40);
        Font.Write(png, X0, Y0 + 30, "CHARGE AT THE STORM S HEART", 2, 90, 90, 90);
        png.Save(path);
    }

    static void Bar(Png png, int x, int y0, int plot, double share, byte r, byte g, byte b)
    {
        int h = Mathf.RoundToInt((float)share * plot);
        Fill(png, x, y0 - h, 28, h, r, g, b);
    }

    public static void Waits(string path, List<double> built, List<double> held)
    {
        const int W = 760, H = 380, X0 = 60, Y0 = 320, Plot = 240, Bins = 30;
        const double Most = 2700;
        var png = new Png(W, H);
        Fill(png, 0, 0, W, H, 248, 247, 242);
        Font.Write(png, 10, 10, "FROM THE GLOW TO THE STRIKE  CHARGE 1  CREW IDLE", 2, 30, 30, 30);
        Hist(png, built, X0, Y0, Plot, Bins, Most, W - X0 - 20, 200, 70, 50);
        Hist(png, held, X0, Y0, Plot, Bins, Most, W - X0 - 20, 70, 110, 200);
        for (int m = 0; m <= 45; m += 5)
        {
            int x = X0 + (int)(m * 60 / Most * (W - X0 - 20));
            Fill(png, x, Y0, 1, 6, 60, 60, 60);
            Font.Write(png, x - 6, Y0 + 10, m + "M", 2, 60, 60, 60);
        }
        Fill(png, X0, 40, 12, 12, 200, 70, 50);
        Font.Write(png, X0 + 18, 42, "AS BUILT", 2, 40, 40, 40);
        Fill(png, X0 + 140, 40, 12, 12, 70, 110, 200);
        Font.Write(png, X0 + 158, 42, "HELD", 2, 40, 40, 40);
        png.Save(path);
    }

    static void Hist(Png png, List<double> v, int x0, int y0, int plot, int bins, double most, int width, byte r, byte g, byte b)
    {
        var n = new int[bins];
        foreach (double w in v) n[Mathf.Min(bins - 1, (int)(w / most * bins))]++;
        int top = 1;
        foreach (int c in n) top = Mathf.Max(top, c);
        int bw = width / bins;
        for (int i = 0; i < bins; i++)
        {
            int h = n[i] * plot / top;
            for (int y = y0 - h; y < y0; y++)
            {
                png.Set(x0 + i * bw, y, r, g, b);
                png.Set(x0 + i * bw + bw - 1, y, r, g, b);
            }
            Fill(png, x0 + i * bw, y0 - h, bw, 2, r, g, b);
        }
    }

    static void Fill(Png png, int x0, int y0, int w, int h, byte r, byte g, byte b)
    {
        for (int y = y0; y < y0 + h; y++)
            for (int x = x0; x < x0 + w; x++) png.Set(x, y, r, g, b);
    }
}
