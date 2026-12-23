using System;
using System.Collections.Generic;

// The sheet of #1442: the seconds of smoke before the catch, by the share of a burning patch's heat that crosses, for the ship beside a burning raft and a hut beside a burning hut, against the thirty seconds a crew needs.
public static class Chart
{
    const int W = 760, H = 420, X0 = 70, Y0 = 350, PW = 650, PH = 280;
    const float MostSeconds = 90f;

    static void Fill(Png png, int x0, int y0, int w, int h, (byte r, byte g, byte b) c)
    {
        for (int y = y0; y < y0 + h; y++)
            for (int x = x0; x < x0 + w; x++) png.Set(x, y, c.r, c.g, c.b);
    }

    public static void Smoke(string path, float[] shares, List<(string name, (byte r, byte g, byte b) colour, float[] seconds)> lines)
    {
        var png = new Png(W, H);
        Fill(png, 0, 0, W, H, (248, 247, 242));
        Font.Write(png, 10, 10, "SECONDS OF SMOKE BEFORE THE CATCH (NO MARK: NEVER CATCHES)", 2, 30, 30, 30);
        float from = MathF.Log(shares[0]), over = MathF.Log(shares[^1]) - from;
        int X(float share) => X0 + 10 + (int)((MathF.Log(share) - from) / over * (PW - 30));
        int Y(float s) => Y0 - (int)(MathF.Min(s, MostSeconds) / MostSeconds * PH);
        for (int s = 0; s <= 90; s += 15)
        {
            Fill(png, X0, Y(s), PW, 1, (215, 215, 210));
            Font.Write(png, 36, Y(s) - 4, s.ToString(), 2, 90, 90, 90);
        }
        for (int x = 0; x < PW; x += 12) Fill(png, X0 + x, Y(30f), 6, 2, (60, 140, 60));
        Font.Write(png, X0 + 6, Y(30f) + 6, "A CREW NEEDS 30", 2, 60, 140, 60);
        for (int i = 0; i < shares.Length; i += 2) Font.Write(png, X(shares[i]) - 14, Y0 + 10, shares[i].ToString("0.###"), 2, 90, 90, 90);
        Font.Write(png, X0 + 150, Y0 + 32, "THE SHARE OF ITS HEAT THAT CROSSES", 2, 90, 90, 90);
        for (int l = 0; l < lines.Count; l++)
        {
            var (name, c, seconds) = lines[l];
            Font.Write(png, X0 + 6, 34 + l * 14, name, 2, c.r, c.g, c.b);
            for (int i = 0; i < shares.Length; i++)
            {
                if (float.IsNaN(seconds[i])) continue;
                Fill(png, X(shares[i]) - 4, Y(seconds[i]) - 4, 9, 9, c);
                if (i == 0 || float.IsNaN(seconds[i - 1])) continue;
                int x0 = X(shares[i - 1]), x1 = X(shares[i]), y0 = Y(seconds[i - 1]), y1 = Y(seconds[i]);
                for (int k = 0; k <= 200; k++) Fill(png, x0 + (x1 - x0) * k / 200 - 1, y0 + (y1 - y0) * k / 200 - 1, 3, 3, c);
            }
        }
        png.Save(path);
    }
}
