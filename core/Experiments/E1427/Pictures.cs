using System;
using System.Collections.Generic;
using UnityEngine;

// The sheets of #1427: the grass's water through a day for each weather, with the dry and lush lines it crosses; and the broad meadow's grass (dry, plain, lush) with two minutes' burn over it, at dawn after fog, as today, and at 16:00.
public static class Pictures
{
    public static void Days(string path, List<(string name, float[] m)> days, float mean)
    {
        const int W = 760, H = 420, X0 = 60, Y0 = 360, PW = 670, PH = 300;
        const float Most = 36f;
        var png = new Png(W, H);
        Fill(png, 0, 0, W, H, 248, 247, 242);
        Font.Write(png, 10, 10, "FINE GRASS WATER BY THE HOUR (%)", 2, 30, 30, 30);
        for (int p = 0; p <= 35; p += 5)
        {
            int y = Y0 - (int)(p / Most * PH);
            Fill(png, X0, y, PW, 1, 215, 215, 210);
            Font.Write(png, 24, y - 4, p.ToString(), 2, 90, 90, 90);
        }
        for (int h = 0; h <= 24; h += 3)
        {
            int x = X0 + h * PW / 24;
            Font.Write(png, x - 8, Y0 + 8, h.ToString("00"), 2, 90, 90, 90);
        }
        int meanY = Y0 - (int)(mean / Most * PH);
        for (int x = X0; x < X0 + PW; x += 8) Fill(png, x, meanY, 4, 1, 90, 90, 90);
        byte[][] colours = { new byte[] { 220, 130, 30 }, new byte[] { 90, 120, 200 }, new byte[] { 60, 150, 90 } };
        for (int k = days.Count - 1; k >= 0; k--)
        {
            var m = days[k].m;
            for (int i = 0; i < m.Length; i++)
            {
                int x = X0 + i * PW / m.Length, y = Y0 - (int)(m[i] / Most * PH);
                Fill(png, x, y - 1, 2, 3, colours[k][0], colours[k][1], colours[k][2]);
            }
            Fill(png, X0 + 10 + k * 230, 36, 12, 12, colours[k][0], colours[k][1], colours[k][2]);
            Font.Write(png, X0 + 28 + k * 230, 38, days[k].name.Replace(":", "."), 2, 40, 40, 40);
        }
        Font.Write(png, X0 + PW - 120, meanY - 14, "TODAY S MEAN", 2, 90, 90, 90);
        png.Save(path);
    }

    public static void Meadows(string path, (string name, string[,] grass, bool[,] seen)[] panels)
    {
        int n = panels[0].grass.GetLength(0), head = 22;
        var png = new Png(panels.Length * (n + 8), n + head + 24);
        Fill(png, 0, 0, png.width, png.height, 248, 247, 242);
        for (int p = 0; p < panels.Length; p++)
        {
            int ox = p * (n + 8);
            Font.Write(png, ox + 4, 5, panels[p].name, 2, 30, 30, 30);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    string g = panels[p].grass[x, y];
                    Vector3 c = g == ValleyCells.DryGrass ? new Vector3(200, 185, 90) : g == ValleyCells.Grass ? new Vector3(120, 165, 70) : g == ValleyCells.LushGrass ? new Vector3(55, 120, 50) : g == "brush" ? new Vector3(50, 80, 40) : g == "dirt" ? new Vector3(150, 120, 90) : g is "pit" or "river" ? new Vector3(60, 100, 160) : new Vector3(170, 165, 150);
                    if (panels[p].seen[x, y]) c = c * 0.18f + new Vector3(25, 20, 18);
                    png.Set(ox + x, head + y, (byte)c.x, (byte)c.y, (byte)c.z);
                }
        }
        int ly = head + n + 6;
        Fill(png, 6, ly, 12, 12, 200, 185, 90); Font.Write(png, 22, ly + 2, "DRY", 2, 40, 40, 40);
        Fill(png, 80, ly, 12, 12, 120, 165, 70); Font.Write(png, 96, ly + 2, "PLAIN", 2, 40, 40, 40);
        Fill(png, 170, ly, 12, 12, 55, 120, 50); Font.Write(png, 186, ly + 2, "LUSH", 2, 40, 40, 40);
        Fill(png, 250, ly, 12, 12, 30, 24, 22); Font.Write(png, 266, ly + 2, "BURNT IN 2 MIN", 2, 40, 40, 40);
        png.Save(path);
    }

    static void Fill(Png png, int x0, int y0, int w, int h, byte r, byte g, byte b)
    {
        for (int y = y0; y < y0 + h; y++)
            for (int x = x0; x < x0 + w; x++) png.Set(x, y, r, g, b);
    }
}
