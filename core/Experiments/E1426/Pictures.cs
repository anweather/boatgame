using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The sheets of #1426: the made hillside's burnt ground after a minute (uphill to the top of each panel), the up-to-down reach by slope against the bushfire rule of thumb, and the valley isle's hill in shaded relief with each fire's burnt ground.
public static class Pictures
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static void Hills(string path, (string name, bool[,] seen)[] panels)
    {
        int n = panels[0].seen.GetLength(0), head = 24;
        var png = new Png(panels.Length * (n + 10), n + head + 20);
        Fill(png, 0, 0, png.width, png.height, 248, 247, 242);
        for (int p = 0; p < panels.Length; p++)
        {
            int ox = p * (n + 10);
            Font.Write(png, ox + 4, 6, panels[p].name, 2, 30, 30, 30);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float shade = 1f - y / (float)n * 0.25f;
                    if (panels[p].seen[x, y]) png.Set(ox + x, head + y, 40, 30, 28);
                    else png.Set(ox + x, head + y, (byte)(110 * shade), (byte)(150 * shade), (byte)(70 * shade));
                }
            Fill(png, ox + n / 2 - 1, head + n / 2 - 1, 3, 3, 255, 140, 0);
            Font.Write(png, ox + 4, head + n + 4, "UP ^", 2, 30, 30, 30);
        }
        png.Save(path);
    }

    public static void Curve(string path, List<(float deg, double ratio, double upToday, double up, double down)> rows)
    {
        const int W = 640, H = 400, X0 = 60, Y0 = 340, PW = 540, PH = 280;
        const float MostDeg = 30f, MostRatio = 8f;
        var png = new Png(W, H);
        Fill(png, 0, 0, W, H, 248, 247, 242);
        Font.Write(png, 10, 10, "UP : DOWN REACH IN A MINUTE, BY SLOPE", 2, 30, 30, 30);
        for (int r = 0; r <= 8; r += 2)
        {
            int y = Y0 - (int)(r / MostRatio * PH);
            Fill(png, X0, y, PW, 1, 215, 215, 210);
            Font.Write(png, 20, y - 4, r + ":1", 2, 90, 90, 90);
        }
        for (int d = 0; d <= 30; d += 5)
        {
            int x = X0 + (int)(d / MostDeg * PW);
            Font.Write(png, x - 6, Y0 + 8, d.ToString(), 2, 90, 90, 90);
        }
        Font.Write(png, X0 + PW / 2 - 40, Y0 + 26, "DEGREES", 2, 90, 90, 90);
        for (int px = 0; px < PW; px++)
        {
            float deg = px / (float)PW * MostDeg;
            float rule = Mathf.Pow(2f, deg / 10f);
            int y = Y0 - (int)(rule / MostRatio * PH);
            if ((px / 6) % 2 == 0) Fill(png, X0 + px, y, 1, 2, 60, 140, 60);
        }
        Font.Write(png, X0 + 330, Y0 - (int)(Mathf.Pow(2f, 2.6f) / MostRatio * PH) - 22, "RULE: X2 EACH 10 DEG", 2, 60, 140, 60);
        for (int i = 1; i < rows.Count; i++)
        {
            for (int s = 0; s <= 40; s++)
            {
                float u = s / 40f;
                float deg = Mathf.Lerp(rows[i - 1].deg, rows[i].deg, u);
                float ratio = Mathf.Lerp((float)rows[i - 1].ratio, (float)rows[i].ratio, u);
                Fill(png, X0 + (int)(deg / MostDeg * PW), Y0 - (int)(ratio / MostRatio * PH), 3, 3, 200, 70, 50);
            }
        }
        foreach (var r in rows) Fill(png, X0 + (int)(r.deg / MostDeg * PW) - 3, Y0 - (int)((float)r.ratio / MostRatio * PH) - 3, 7, 7, 160, 40, 30);
        Font.Write(png, X0 + 10, 40, "WITH THE UPSLOPE SHARE", 2, 200, 70, 50);
        png.Save(path);
    }

    public static void Isle(string path, IsleFileGround g, Isle.Site site, int ox, int oy, int view, List<(string name, bool[,] seen, (int x, int y) lit)> fires)
    {
        const int Scale = 2, Head = 30;
        int pw = view * Scale;
        var png = new Png(fires.Count * (pw + 8), pw + Head);
        Fill(png, 0, 0, png.width, png.height, 248, 247, 242);
        for (int p = 0; p < fires.Count; p++)
        {
            int px0 = p * (pw + 8);
            string[] words = fires[p].name.ToUpperInvariant().Replace(",", "").Split(' ');
            string line1 = string.Join(" ", words, 0, Math.Min(4, words.Length)), line2 = words.Length > 4 ? string.Join(" ", words, 4, words.Length - 4) : "";
            Font.Write(png, px0 + 2, 2, line1, 2, 30, 30, 30);
            Font.Write(png, px0 + 2, 15, line2, 2, 30, 30, 30);
            for (int y = 0; y < view; y++)
                for (int x = 0; x < view; x++)
                {
                    int cx = ox + x, cy = oy + y;
                    float hx = g.HeightOf(cx + 1, cy) - g.HeightOf(cx - 1, cy), hy = g.HeightOf(cx, cy + 1) - g.HeightOf(cx, cy - 1);
                    float light = Mathf.Clamp01(0.6f - 0.25f * (hx - hy) / g.cell);
                    var look = g.LookOf(cx, cy);
                    Vector3 c = look == MadeLook.High ? new Vector3(60, 90, 45) : look == MadeLook.Cliff ? new Vector3(130, 125, 120) : look == MadeLook.Road ? new Vector3(150, 120, 90) : look is MadeLook.Lake or MadeLook.River or MadeLook.Sea ? new Vector3(60, 100, 160) : look == MadeLook.Beach ? new Vector3(210, 200, 150) : new Vector3(110, 160, 70);
                    c *= 0.55f + light;
                    bool contour = Mathf.FloorToInt(g.HeightOf(cx, cy) / 5f) != Mathf.FloorToInt(g.HeightOf(cx + 1, cy) / 5f) || Mathf.FloorToInt(g.HeightOf(cx, cy) / 5f) != Mathf.FloorToInt(g.HeightOf(cx, cy + 1) / 5f);
                    if (contour) c *= 0.7f;
                    if (fires[p].seen[x, y]) c = new Vector3(35, 28, 26);
                    Fill(png, px0 + x * Scale, Head + y * Scale, Scale, Scale, (byte)Mathf.Clamp(c.x, 0, 255), (byte)Mathf.Clamp(c.y, 0, 255), (byte)Mathf.Clamp(c.z, 0, 255));
                }
            var lit = fires[p].lit;
            Fill(png, px0 + (lit.x - ox) * Scale - 3, Head + (lit.y - oy) * Scale - 3, 7, 7, 255, 140, 0);
            Fill(png, px0 + (site.top.x - ox) * Scale - 2, Head + (site.top.y - oy) * Scale - 2, 5, 5, 255, 255, 255);
        }
        png.Save(path);
    }

    static void Fill(Png png, int x0, int y0, int w, int h, byte r, byte g, byte b)
    {
        for (int y = y0; y < y0 + h; y++)
            for (int x = x0; x < x0 + w; x++) png.Set(x, y, r, g, b);
    }
}
