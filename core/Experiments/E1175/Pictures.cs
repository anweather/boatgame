// The experiment's pictures: the yarns seen from above at three trims (eased, right, hauled in), and what the yarns read at each heading off the wind with the helm trimming.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Pictures
{
    static void Line(Png p, float x0, float y0, float x1, float y1, byte r, byte g, byte b, int thick = 1)
    {
        int n = Mathf.CeilToInt(Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0))) + 1;
        for (int i = 0; i <= n; i++)
        {
            float s = i / (float)n;
            int x = Mathf.RoundToInt(Mathf.Lerp(x0, x1, s)), y = Mathf.RoundToInt(Mathf.Lerp(y0, y1, s));
            for (int dx = -thick / 2; dx <= thick / 2; dx++)
                for (int dy = -thick / 2; dy <= thick / 2; dy++) p.Set(x + dx, y + dy, r, g, b);
        }
    }

    static void Fill(Png p, int x0, int y0, int x1, int y1, byte r, byte g, byte b)
    {
        for (int y = y0; y < y1; y++)
            for (int x = x0; x < x1; x++) p.Set(x, y, r, g, b);
    }

    public static void Draw(string folder)
    {
        Trims(Path.Combine(folder, "trims.png"));
        string heading = Path.Combine(folder, "heading.csv");
        if (File.Exists(heading)) Headings(heading, Path.Combine(folder, "heading.png"));
    }

    static void Trims(string path)
    {
        const int W = 360, H = 300, Scale = 900;
        var png = new Png(W * 3, H);
        Fill(png, 0, 0, png.width, png.height, 255, 255, 255);
        var trims = new[] { (4f, "EASED TOO FAR: ALPHA 4"), (20f, "RIGHT: ALPHA 20"), (40f, "HAULED IN: ALPHA 40") };
        var cloth = new Vector3[SailShape.Points];
        SailShape.Shape(cloth, false, 0.8f, 0f, 0.6f, 12.5f, 3f, 4f, 0.6f, 0f, false);
        var yarns = new Vector3[TellTales.Yarns * TellTales.Points];
        int row = TellTales.Rows[1];
        for (int k = 0; k < trims.Length; k++)
        {
            var (alpha, name) = trims[k];
            TellTales.All(cloth, yarns, true, 1f, TellTales.WindwardLift(alpha), TellTales.LeeLift(alpha), TellTales.Flow(8f), 3.7f);
            float ox = k * W + 30, oy = H * 0.5f;
            Vector2 At(Vector3 v) => new(ox + (-v.z) * Scale / 3f * 0.9f, oy + v.x * Scale / 3f * 0.9f);
            for (int i = 0; i < SailShape.Across; i++)
            {
                var a = At(cloth[row * (SailShape.Across + 1) + i]);
                var b = At(cloth[row * (SailShape.Across + 1) + i + 1]);
                if (a.x > ox + W - 40 || b.x > ox + W - 40) break;
                Line(png, a.x, a.y, b.x, b.y, 120, 120, 120, 3);
            }
            for (int f = 0; f < 2; f++)
            {
                int y = TellTales.Rows.Length / 2 * 2 + f;
                for (int s = 0; s < TellTales.Segments; s++)
                {
                    var a = At(yarns[y * TellTales.Points + s]);
                    var b = At(yarns[y * TellTales.Points + s + 1]);
                    if (f == 0) Line(png, a.x, a.y, b.x, b.y, 30, 90, 200, 3);
                    else Line(png, a.x, a.y, b.x, b.y, 210, 50, 40, 3);
                }
            }
            Font.Write(png, (int)ox, 12, name, 2, 0, 0, 0);
            Font.Write(png, (int)ox, H - 40, "BLUE WINDWARD FACE UP", 2, 30, 90, 200);
            Font.Write(png, (int)ox, H - 22, "RED LEE FACE. GREY CLOTH", 2, 210, 50, 40);
        }
        png.Save(path);
    }

    static void Headings(string csv, string path)
    {
        var inv = CultureInfo.InvariantCulture;
        var rows = File.ReadAllLines(csv).Skip(1).Select(l => l.Split(',')).Select(c => new
        {
            boat = int.Parse(c[0], inv),
            off = float.Parse(c[1], inv),
            toWindward = float.Parse(c[4], inv),
            streaming = float.Parse(c[8], inv),
            windward = float.Parse(c[9], inv),
            lee = float.Parse(c[10], inv),
        }).ToList();
        var boats = rows.Select(r => r.boat).Distinct().OrderBy(b => b).ToList();
        const int W = 860, Band = 120, Left = 150, Top = 30;
        var png = new Png(W, Top + boats.Count * (Band + 30) + 40);
        Fill(png, 0, 0, png.width, png.height, 255, 255, 255);
        float X(float off) => Left + (off - 30f) / 150f * (W - Left - 20);
        for (int i = 0; i < boats.Count; i++)
        {
            int y0 = Top + i * (Band + 30);
            var mine = rows.Where(r => r.boat == boats[i]).OrderBy(r => r.off).ToList();
            Font.Write(png, 8, y0 + Band / 2 - 5, Trials.Boats[boats[i]].ToUpperInvariant(), 2, 0, 0, 0);
            for (int j = 0; j < mine.Count; j++)
            {
                float a = j == 0 ? X(mine[j].off) : (X(mine[j - 1].off) + X(mine[j].off)) * 0.5f;
                float b = j == mine.Count - 1 ? X(mine[j].off) + 4 : (X(mine[j].off) + X(mine[j + 1].off)) * 0.5f;
                int w = (int)(mine[j].windward * Band), l = (int)(mine[j].lee * Band), s = (int)(mine[j].streaming * Band);
                Fill(png, (int)a, y0, (int)b - 1, y0 + w, 30, 90, 200);
                Fill(png, (int)a, y0 + w, (int)b - 1, y0 + w + s, 120, 190, 110);
                Fill(png, (int)a, y0 + w + s, (int)b - 1, y0 + w + s + l, 210, 50, 40);
            }
            var best = mine.OrderByDescending(r => r.toWindward).First();
            Line(png, X(best.off), y0 - 4, X(best.off), y0 + Band + 4, 0, 0, 0, 1);
        }
        int yb = png.height - 30;
        foreach (float off in new[] { 30f, 60f, 90f, 120f, 150f, 180f }) Font.Write(png, (int)X(off) - 8, yb, off.ToString(inv), 2, 0, 0, 0);
        Font.Write(png, Left, 8, "BLUE WINDWARD LIFTS. GREEN STREAMING. RED LEE LIFTS. WHITE SLACK. LINE: BEST TO WINDWARD", 2, 0, 0, 0);
        png.Save(path);
    }
}
