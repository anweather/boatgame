using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The experiment's drawn sheets: the table of storms dodged as shaded squares, and top-down tracks of a boat holding on and dodging under the rain's sweep.
public static class Pictures
{
    public sealed class Panel
    {
        public string title;
        public Func<Vector2, double, float> field;
        public double from;
        public Vector2 middle, decided;
        public List<Vector2> straight, dodge;
        public Vector2? then;
    }

    const int Side = 420, Head = 22;
    const float Metres = 60f, Sweep = 3600f, SweepStep = 60f, Contact = 900f;

    public static void Tracks(string path, List<Panel> panels, int across, int down)
    {
        var png = new Png(across * Side, down * (Side + Head));
        for (int y = 0; y < png.height; y++)
            for (int x = 0; x < png.width; x++) png.Set(x, y, 20, 24, 30);
        for (int k = 0; k < panels.Count; k++)
        {
            int ox = (k % across) * Side, oy = (k / across) * (Side + Head);
            Draw(png, panels[k], ox, oy);
        }
        png.Save(path);
    }

    static void Draw(Png png, Panel p, int ox, int oy)
    {
        var swept = new float[Side * Side];
        var now = new float[Side * Side];
        int samples = (int)(Sweep / SweepStep);
        Parallel.For(0, Side, py =>
        {
            for (int px = 0; px < Side; px++)
            {
                var at = Ground(p, px, py);
                int wet = 0;
                for (int s = 0; s <= samples; s++)
                    if (p.field(at, p.from + s * SweepStep) >= 0.5f) wet++;
                swept[py * Side + px] = (float)wet / samples;
                now[py * Side + px] = p.field(at, p.from + Contact);
            }
        });
        for (int py = 0; py < Side; py++)
            for (int px = 0; px < Side; px++)
            {
                float s = Mathf.Clamp01(swept[py * Side + px] * 4f), n = now[py * Side + px];
                byte r = (byte)Mathf.Lerp(Mathf.Lerp(28f, 90f, s), 40f, n >= 0.5f ? 1f : 0f);
                byte g = (byte)Mathf.Lerp(Mathf.Lerp(60f, 110f, s), 70f, n >= 0.5f ? 1f : 0f);
                byte b = (byte)Mathf.Lerp(Mathf.Lerp(96f, 140f, s), 200f, n >= 0.5f ? 1f : 0f);
                png.Set(ox + px, oy + Head + py, r, g, b);
            }
        Path(png, p, p.straight, ox, oy, 230, 70, 60, true);
        Path(png, p, p.dodge, ox, oy, 110, 240, 120, false);
        Mark(png, p, p.straight[0], ox, oy, 255, 255, 255);
        Mark(png, p, p.decided, ox, oy, 250, 220, 60);
        if (p.then.HasValue) Mark(png, p, p.then.Value, ox, oy, 120, 255, 255);
        Font.Write(png, ox + 6, oy + 6, p.title, 2, 230, 230, 230);
        Font.Write(png, ox + 6, oy + Head + Side - 14, "2 KM", 2, 160, 180, 200);
        for (int x = 0; x < (int)(2000f / Metres); x++) png.Set(ox + 40 + x, oy + Head + Side - 6, 160, 180, 200);
    }

    static Vector2 Ground(Panel p, int px, int py) => p.middle + new Vector2((px - Side / 2) * Metres, (Side / 2 - py) * Metres);

    static void Path(Png png, Panel p, List<Vector2> track, int ox, int oy, byte r, byte g, byte b, bool dashed)
    {
        for (int k = 1; k < track.Count; k++)
        {
            if (dashed && (k / 6) % 2 == 1) continue;
            var a = track[k - 1];
            var e = track[k];
            for (int s = 0; s <= 8; s++)
            {
                var q = Vector2.Lerp(a, e, s / 8f) - p.middle;
                int x = ox + Side / 2 + (int)Math.Round(q.x / Metres), y = oy + Head + Side / 2 - (int)Math.Round(q.y / Metres);
                if (x < ox || x >= ox + Side || y < oy + Head || y >= oy + Head + Side) continue;
                png.Set(x, y, r, g, b);
                png.Set(x + 1, y, r, g, b);
                png.Set(x, y + 1, r, g, b);
            }
        }
    }

    static void Mark(Png png, Panel p, Vector2 at, int ox, int oy, byte r, byte g, byte b)
    {
        var q = at - p.middle;
        int x = ox + Side / 2 + (int)Math.Round(q.x / Metres), y = oy + Head + Side / 2 - (int)Math.Round(q.y / Metres);
        for (int dy = -3; dy <= 3; dy++)
            for (int dx = -3; dx <= 3; dx++)
                if (x + dx >= ox && x + dx < ox + Side && y + dy >= oy + Head && y + dy < oy + Head + Side) png.Set(x + dx, y + dy, r, g, b);
    }

    public static void Shares(string path, string[] boats, float[] diameters, float[] drifts, float[] decisions, Func<string, float, float, float, float> disc, Func<string, float, float> today)
    {
        const int Cell = 70, Row = 22, Label = 190, Top = 30;
        int rows = boats.Length * (diameters.Length * drifts.Length + 2);
        var png = new Png(Label + Cell * decisions.Length + 10, Top + rows * Row + 10);
        for (int y = 0; y < png.height; y++)
            for (int x = 0; x < png.width; x++) png.Set(x, y, 245, 245, 240);
        for (int c = 0; c < decisions.Length; c++) Font.Write(png, Label + c * Cell + 8, 10, $"{decisions[c]} MIN", 2, 40, 40, 40);
        int row = 0;
        foreach (var boat in boats)
        {
            foreach (float d in diameters)
                foreach (float v in drifts)
                {
                    Font.Write(png, 6, Top + row * Row + 6, $"{boat} {d / 1000f} KM {v} M/S", 2, 40, 40, 40);
                    for (int c = 0; c < decisions.Length; c++) Square(png, Label + c * Cell, Top + row * Row, Cell, Row, disc(boat, d, v, decisions[c]));
                    row++;
                }
            Font.Write(png, 6, Top + row * Row + 6, $"{boat} TODAY", 2, 120, 40, 40);
            for (int c = 0; c < decisions.Length; c++) Square(png, Label + c * Cell, Top + row * Row, Cell, Row, today(boat, decisions[c]));
            row += 2;
        }
        png.Save(path);
    }

    static void Square(Png png, int x0, int y0, int w, int h, float share)
    {
        byte r = (byte)Mathf.Lerp(200f, 60f, share), g = (byte)Mathf.Lerp(70f, 170f, share), b = (byte)Mathf.Lerp(60f, 90f, share);
        for (int y = 1; y < h - 1; y++)
            for (int x = 1; x < w - 1; x++) png.Set(x0 + x, y0 + y, r, g, b);
        Font.Write(png, x0 + 18, y0 + 6, $"{Mathf.RoundToInt(share * 100f)}%", 2, 255, 255, 255);
    }
}
