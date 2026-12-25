// The experiment's drawn pictures: the two sails' tables, and speed and heel against the sheet.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

public sealed class Panel
{
    public readonly Png png;
    public readonly int x0, y0, w, h;
    public float xMin, xMax, yMin, yMax;

    public Panel(Png png, int x0, int y0, int w, int h, float xMin, float xMax, float yMin, float yMax)
    {
        this.png = png;
        this.x0 = x0;
        this.y0 = y0;
        this.w = w;
        this.h = h;
        this.xMin = xMin;
        this.xMax = xMax;
        this.yMin = yMin;
        this.yMax = yMax;
    }

    public int X(float x) => x0 + (int)Math.Round((x - xMin) / (xMax - xMin) * w);
    public int Y(float y) => y0 + h - (int)Math.Round((y - yMin) / (yMax - yMin) * h);

    public void Frame(float xStep, float yStep, string xFormat = "0", string yFormat = "0.0")
    {
        for (float x = (float)Math.Ceiling(xMin / xStep - 1e-4f) * xStep; x <= xMax + 1e-4f; x += xStep)
        {
            for (int y = y0; y <= y0 + h; y++) png.Set(X(x), y, 230, 230, 230);
            Font.Write(png, X(x) - 6, y0 + h + 6, x.ToString(xFormat, CultureInfo.InvariantCulture), 2, 90, 90, 90);
        }
        for (float y = yMin; y <= yMax + 1e-4f; y += yStep)
        {
            for (int x = x0; x <= x0 + w; x++) png.Set(x, Y(y), 230, 230, 230);
            string s = y.ToString(yFormat, CultureInfo.InvariantCulture);
            Font.Write(png, x0 - 8 * s.Length - 6, Y(y) - 5, s, 2, 90, 90, 90);
        }
        for (int x = x0; x <= x0 + w; x++)
        {
            png.Set(x, y0 + h, 60, 60, 60);
            png.Set(x, y0, 60, 60, 60);
        }
        for (int y = y0; y <= y0 + h; y++)
        {
            png.Set(x0, y, 60, 60, 60);
            png.Set(x0 + w, y, 60, 60, 60);
        }
    }

    public void Line(IList<(float x, float y)> pts, byte r, byte g, byte b, int thick = 2, bool dots = false)
    {
        for (int i = 1; i < pts.Count; i++) Segment(X(pts[i - 1].x), Y(pts[i - 1].y), X(pts[i].x), Y(pts[i].y), r, g, b, thick);
        if (dots) foreach (var p in pts) Dot(X(p.x), Y(p.y), r, g, b, thick + 2);
    }

    public void Dot(int cx, int cy, byte r, byte g, byte b, int rad)
    {
        for (int dy = -rad; dy <= rad; dy++)
            for (int dx = -rad; dx <= rad; dx++)
                if (dx * dx + dy * dy <= rad * rad && Inside(cx + dx, cy + dy)) png.Set(cx + dx, cy + dy, r, g, b);
    }

    public void Mark(float x, byte r, byte g, byte b)
    {
        for (int y = y0; y <= y0 + h; y += 2)
            for (int k = 0; k < 2; k++)
                if (Inside(X(x) + k, y)) png.Set(X(x) + k, y, r, g, b);
    }

    bool Inside(int x, int y) => x >= x0 && x <= x0 + w && y >= y0 && y <= y0 + h;

    void Segment(int ax, int ay, int bx, int by, byte r, byte g, byte b, int thick)
    {
        int steps = Math.Max(Math.Abs(bx - ax), Math.Abs(by - ay)) + 1;
        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            int x = (int)Math.Round(ax + (bx - ax) * t), y = (int)Math.Round(ay + (by - ay) * t);
            for (int dy = -thick / 2; dy <= thick / 2; dy++)
                for (int dx = -thick / 2; dx <= thick / 2; dx++)
                    if (Inside(x + dx, y + dy)) png.Set(x + dx, y + dy, r, g, b);
        }
    }
}

public sealed class Result
{
    public int boat;
    public float off, sheet, drives, trimAngle, knots, heel, heelMost, leeway, toWindward, lift, drag, alpha, boom;
    public string push, trim;
    public bool over;

    public static List<Result> Read(string path)
    {
        var list = new List<Result>();
        if (!File.Exists(path)) return list;
        var inv = CultureInfo.InvariantCulture;
        foreach (var line in File.ReadAllLines(path).Skip(1))
        {
            var c = line.Split(',');
            list.Add(new Result
            {
                boat = int.Parse(c[0], inv), off = float.Parse(c[1], inv), push = c[2], sheet = float.Parse(c[3], inv),
                drives = float.Parse(c[4], inv), trim = c[5], trimAngle = float.Parse(c[6], inv), knots = float.Parse(c[7], inv),
                heel = float.Parse(c[8], inv), heelMost = float.Parse(c[9], inv), leeway = float.Parse(c[10], inv),
                toWindward = float.Parse(c[11], inv), lift = float.Parse(c[12], inv), drag = float.Parse(c[13], inv),
                alpha = float.Parse(c[14], inv), boom = float.Parse(c[15], inv), over = c[16] == "1",
            });
        }
        return list;
    }
}

public static class Pictures
{
    static readonly (byte r, byte g, byte b) Flat = (200, 90, 40), Polar = (40, 100, 190), Ink = (30, 30, 30);

    static Png Blank(int w, int h)
    {
        var png = new Png(w, h);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++) png.Set(x, y, 255, 255, 255);
        return png;
    }

    static void Say(Png png, int x, int y, string s, (byte r, byte g, byte b) c, int scale = 2) => Font.Write(png, x, y, s, scale, c.r, c.g, c.b);

    public static void Draw(string folder)
    {
        Tables(folder);
        var sweep = Result.Read(Path.Combine(folder, "sweep.csv"));
        foreach (int boat in new[] { 0, 2 })
            if (sweep.Any(r => r.boat == boat)) Sweep(folder, sweep, boat);
        var speeds = Result.Read(Path.Combine(folder, "speeds.csv"));
        if (speeds.Count > 0) Speeds(folder, speeds);
        var angle = Result.Read(Path.Combine(folder, "angle.csv"));
        if (angle.Count > 0) Angles(folder, angle);
    }

    static void Angles(string folder, List<Result> all)
    {
        var offs = new[] { 40f, 60f, 90f };
        int pw = 300, ph = 240, gap = 80;
        var png = Blank(100 + offs.Length * (pw + gap), 720);
        Say(png, 20, 14, "SPEED (KNOTS) AGAINST THE ANGLE OF ATTACK THE SHEET IS TRIMMED TO (BESTSHEET IS 20)", Ink, 2);
        Say(png, 20, 36, "ORANGE: OURS (FLAT PLATE). BLUE: THE STALLING SAIL. TOP: THE RAFT. BOTTOM: THE VILLAGE CANOE.", Ink, 2);
        for (int row = 0; row < 2; row++)
        {
            int boat = row == 0 ? 0 : 2;
            for (int i = 0; i < offs.Length; i++)
            {
                int x0 = 90 + i * (pw + gap), y0 = 80 + row * (ph + 70);
                var p = new Panel(png, x0, y0, pw, ph, 8f, 30f, 0f, 12f);
                p.Frame(2f, 2f, "0", "0");
                Say(png, x0 + 6, y0 + 6, offs[i].ToString("0") + " OFF THE WIND", Ink);
                p.Mark(20f, 120, 120, 120);
                foreach (var (push, c) in new[] { ("Flat", Flat), ("Polar", Polar) })
                {
                    var r = all.Where(x => x.boat == boat && x.off == offs[i] && x.push == push).OrderBy(x => x.trimAngle).Select(x => (x.trimAngle, x.knots)).ToList();
                    p.Line(r, c.r, c.g, c.b, 2, true);
                }
            }
        }
        png.Save(Path.Combine(folder, "angle.png"));
    }

    static void Tables(string folder)
    {
        var canoe = new SailTrial(new Sail(BoatDesign.Canoe), SailPush.Polar);
        var raft = new SailTrial(new Sail(BoatDesign.Raft), SailPush.Polar);
        var png = Blank(1400, 560);
        Say(png, 20, 14, "THE TWO SAILS: LIFT AND DRAG AGAINST THE ANGLE OF ATTACK (DEGREES)", Ink, 3);
        var lift = new Panel(png, 90, 70, 560, 400, 0f, 90f, 0f, 1.6f);
        lift.Frame(10f, 0.2f);
        Say(png, 100, 76, "LIFT", Ink);
        var ratio = new Panel(png, 790, 70, 560, 400, 0f, 90f, 0f, 6f);
        ratio.Frame(10f, 1f, "0", "0");
        Say(png, 800, 76, "LIFT OVER DRAG", Ink);
        var fl = new List<(float, float)>();
        var fd = new List<(float, float)>();
        var fr = new List<(float, float)>();
        var pl = new List<(float, float)>();
        var pd = new List<(float, float)>();
        var pr = new List<(float, float)>();
        var ql = new List<(float, float)>();
        for (float a = 1f; a <= 90f; a += 1f)
        {
            var (l, d) = SailTrial.FlatOf(a, 1.3f);
            fl.Add((a, l));
            fd.Add((a, d));
            fr.Add((a, l / d));
            var (cl, cd) = canoe.PolarOf(a);
            pl.Add((a, cl));
            pd.Add((a, cd));
            pr.Add((a, cl / cd));
            ql.Add((a, raft.PolarOf(a).lift));
        }
        lift.Line(fl, Flat.r, Flat.g, Flat.b, 3);
        lift.Line(fd, Flat.r, Flat.g, Flat.b, 1);
        lift.Line(pl, Polar.r, Polar.g, Polar.b, 3);
        lift.Line(pd, Polar.r, Polar.g, Polar.b, 1);
        lift.Line(ql, 120, 160, 220, 1);
        ratio.Line(fr, Flat.r, Flat.g, Flat.b, 3);
        ratio.Line(pr, Polar.r, Polar.g, Polar.b, 3);
        lift.Mark(20f, 120, 120, 120);
        ratio.Mark(20f, 120, 120, 120);
        Say(png, 90, 510, "THICK: LIFT. THIN: DRAG. ORANGE: OURS (FLAT PLATE). BLUE: THE STALLING SAIL. PALE BLUE: ITS SQUARE SAIL (RAFT) LIFT.", Ink);
        Say(png, 90, 532, "DASHED: 20 DEGREES, WHERE BESTSHEET TRIMS.", Ink);
        png.Save(Path.Combine(folder, "tables.png"));
    }

    static void Sweep(string folder, List<Result> all, int boat)
    {
        var offs = new[] { 40f, 60f, 90f, 135f, 180f };
        var rows = all.Where(r => r.boat == boat).ToList();
        float top = (float)Math.Ceiling(rows.Max(r => r.knots) / 2f) * 2f;
        float heelTop = (float)Math.Ceiling(rows.Max(r => r.heel) / 2f) * 2f;
        int pw = 300, ph = 260, gap = 70;
        var png = Blank(80 + offs.Length * (pw + gap), 760);
        Say(png, 20, 14, (boat == 0 ? "THE RAFT" : "THE VILLAGE CANOE") + ": SPEED (KNOTS, TOP) AND HEEL (DEGREES, BOTTOM) AGAINST THE SHEET HELD (DEGREES OFF THE CENTRELINE)", Ink, 2);
        Say(png, 20, 36, "ORANGE: OURS (FLAT PLATE). BLUE: THE STALLING SAIL. LEFT IS HAULED IN, RIGHT IS LET OUT. A SECOND MINUTE AFTER A MINUTE SETTLING, FRESH WIND.", Ink, 2);
        for (int i = 0; i < offs.Length; i++)
        {
            int x0 = 80 + i * (pw + gap);
            float min = rows.Min(r => r.sheet);
            var sp = new Panel(png, x0, 90, pw, ph, min, 90f, 0f, top);
            sp.Frame(10f, top > 10 ? 2f : 1f, "0", "0");
            Say(png, x0 + 6, 96, offs[i].ToString("0") + " OFF THE WIND", Ink);
            var hp = new Panel(png, x0, 420, pw, ph, min, 90f, 0f, heelTop);
            hp.Frame(10f, heelTop > 10 ? 2f : 1f, "0", "0");
            foreach (var (push, c) in new[] { ("Flat", Flat), ("Polar", Polar) })
            {
                var r = rows.Where(x => x.off == offs[i] && x.push == push).OrderBy(x => x.sheet).ToList();
                if (r.Count == 0) continue;
                sp.Line(r.Select(x => (x.sheet, x.knots)).ToList(), c.r, c.g, c.b, 2, true);
                hp.Line(r.Select(x => (x.sheet, x.heel)).ToList(), c.r, c.g, c.b, 2, true);
                var best = r.OrderByDescending(x => x.knots).First();
                sp.Mark(best.sheet, c.r, c.g, c.b);
            }
        }
        png.Save(Path.Combine(folder, boat == 0 ? "sweep-raft.png" : "sweep-canoe.png"));
    }

    static void Speeds(string folder, List<Result> all)
    {
        var offs = new[] { 40f, 60f, 90f, 135f, 180f };
        int pw = 520, ph = 380;
        var png = Blank(1300, 560);
        Say(png, 20, 14, "SPEED (KNOTS) AGAINST THE HEADING OFF A FRESH WIND, THE SHEET BY BESTSHEET", Ink, 2);
        var shades = new (float drives, byte r, byte g, byte b)[] { (4f, 20, 60, 160), (3f, 50, 100, 190), (2f, 90, 140, 210), (1.5f, 130, 170, 225), (1f, 170, 200, 240) };
        for (int boat = 0, i = 0; boat <= 2; boat += 2, i++)
        {
            var rows = all.Where(r => r.boat == boat).ToList();
            if (rows.Count == 0) continue;
            int x0 = 90 + i * (pw + 120);
            var p = new Panel(png, x0, 70, pw, ph, 40f, 180f, 0f, 12f);
            p.Frame(20f, 2f, "0", "0");
            Say(png, x0 + 6, 76, boat == 0 ? "THE RAFT" : "THE VILLAGE CANOE", Ink);
            var flat = rows.Where(r => r.push == "Flat").OrderBy(r => r.off).Select(r => (r.off, r.knots)).ToList();
            p.Line(flat, Flat.r, Flat.g, Flat.b, 3, true);
            foreach (var s in shades)
            {
                var line = rows.Where(r => r.push == "Polar" && Math.Abs(r.drives - s.drives) < 0.01f).OrderBy(r => r.off).Select(r => (r.off, r.knots)).ToList();
                p.Line(line, s.r, s.g, s.b, 2, true);
            }
        }
        Say(png, 90, 500, "ORANGE: OURS, DRIVES 4. BLUES, DARK TO PALE: THE STALLING SAIL WITH DRIVES 4, 3, 2, 1.5 AND 1.", Ink);
        png.Save(Path.Combine(folder, "speeds.png"));
    }
}
