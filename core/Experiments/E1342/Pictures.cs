using System.Collections.Generic;
using UnityEngine;

// The sheets of #1342: each case's strikes as a bar split into scorched, cracked and split, and a drawn side view of a mast with each of the three harms.
public static class Pictures
{
    static readonly byte[][] BandColour = { new byte[] { 230, 190, 70 }, new byte[] { 225, 120, 40 }, new byte[] { 190, 40, 40 } };

    public static void Bands(string path, List<(string glow, string name, int[] bands, int strikes, int seeds)> rows)
    {
        const int Label = 330, Bar = 520, Row = 26, Top = 50, Gap = 30;
        int height = Top + rows.Count * Row + 2 * Gap + 40;
        var png = new Png(Label + Bar + 160, height);
        Fill(png, 0, 0, png.width, png.height, 248, 247, 242);
        Font.Write(png, 10, 10, "STRIKE HARM BY BAND: SCORCHED / CRACKED / SPLIT", 2, 30, 30, 30);
        for (int b = 0; b < 3; b++)
        {
            Fill(png, 10 + b * 150, 30, 14, 12, BandColour[b][0], BandColour[b][1], BandColour[b][2]);
            Font.Write(png, 30 + b * 150, 32, b == 0 ? "SCORCHED" : b == 1 ? "CRACKED" : "SPLIT", 2, 30, 30, 30);
        }
        int y = Top, k = 0;
        string last = null;
        foreach (var r in rows)
        {
            if (r.glow != last)
            {
                y += last == null ? 4 : Gap;
                Font.Write(png, 10, y, "GLOW " + r.glow.Replace(",", "").Replace("#", ""), 2, 60, 60, 140);
                y += 18;
                last = r.glow;
            }
            Font.Write(png, 10, y + 6, r.name.Replace(",", ""), 2, 40, 40, 40);
            int x = Label;
            for (int b = 0; b < 3; b++)
            {
                int w = r.strikes == 0 ? 0 : Mathf.RoundToInt(Bar * r.bands[b] / (float)r.strikes);
                Fill(png, x, y + 2, w, Row - 6, BandColour[b][0], BandColour[b][1], BandColour[b][2]);
                x += w;
            }
            Font.Write(png, Label + Bar + 10, y + 6, (r.strikes / (float)r.seeds).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " A SESSION", 2, 40, 40, 40);
            y += Row;
            k++;
        }
        png.Save(path);
    }

    public static void Masts(string path)
    {
        const int Panel = 260, H = 420;
        var png = new Png(3 * Panel, H);
        Fill(png, 0, 0, png.width, H, 150, 175, 200);
        string[] names = { "SCORCHED", "CRACKED", "SPLIT" };
        for (int p = 0; p < 3; p++)
        {
            int ox = p * Panel, mx = ox + Panel / 2;
            Fill(png, ox, H - 60, Panel, 60, 90, 70, 50);
            Font.Write(png, ox + 70, 12, names[p], 3, 20, 20, 20);
            if (p < 2)
            {
                Fill(png, mx - 5, 60, 10, H - 120, 120, 85, 50);
                Fill(png, mx - 50, 110, 100, 6, 110, 80, 45);
                int sailBottom = p == 1 ? 210 : 300;
                for (int y = 116; y < sailBottom; y++)
                {
                    int half = 46 - (y - 116) / 12;
                    Fill(png, mx - half, y, 2 * half, 1, 235, 228, 210);
                }
                if (p == 0)
                {
                    Fill(png, mx - 6, 60, 12, 34, 25, 20, 18);
                    for (int y = 116; y < 132; y++) Fill(png, mx - 40 + (y % 3) * 8, y, 30, 1, 70, 60, 50);
                }
                else
                {
                    for (int y = 212; y < 330; y++)
                    {
                        int cx = mx - 2 + (int)(2 * Mathf.Sin(y * 0.35f));
                        Fill(png, cx, y, 2, 1, 30, 20, 12);
                    }
                    Fill(png, mx - 50, 205, 100, 4, 110, 80, 45);
                }
            }
            else
            {
                Fill(png, mx - 5, 210, 10, H - 270, 120, 85, 50);
                for (int y = 190; y < 212; y++) Fill(png, mx - 5 + (y % 4 < 2 ? 0 : 3), y, 4, 1, 120, 85, 50);
                for (int s = 0; s < 120; s++) Fill(png, mx + 10 + s, 200 + s, 9, 9, 120, 85, 50);
                for (int y = 300; y < 355; y++) Fill(png, mx - 90 + (y - 300), y, 70, 1, 235, 228, 210);
                Fill(png, mx - 6, 205, 12, 8, 25, 20, 18);
            }
        }
        png.Save(path);
    }

    static void Fill(Png png, int x0, int y0, int w, int h, byte r, byte g, byte b)
    {
        for (int y = y0; y < y0 + h; y++)
            for (int x = x0; x < x0 + w; x++) png.Set(x, y, r, g, b);
    }
}
