using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Chem;
using UnityEngine;

// #1426 on the valley isle itself: a grass hillside found from the isle file's heights (a meadow at its foot, grass the whole way up), a fire lit along a short line across the slope at its foot and one 90 m up it, a minute, today and with the upslope share, in calm air and in a wind blowing up the hill, measured along the hill and pictured over its shaded relief.
public static class Isle
{
    const int Ticks = 360, Climb = 60, Below = 30, View = 240, Reach = 220;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public sealed class Site
    {
        public (int x, int y) foot, top;
        public Vector2 up;
        public float degrees;
    }

    public static Vector2 Uphill(IsleFileGround g, int x, int y, out float rise)
    {
        float gx = (g.HeightOf(x + 3, y) - g.HeightOf(x - 3, y)) / (6 * g.cell);
        float gy = (g.HeightOf(x, y + 3) - g.HeightOf(x, y - 3)) / (6 * g.cell);
        rise = Mathf.Sqrt(gx * gx + gy * gy);
        return rise > 0 ? new Vector2(gx, gy) / rise : Vector2.zero;
    }

    static bool Grass(ValleyCells v, int x, int y) => x > 4 && y > 4 && x < v.W - 5 && y < v.H - 5 && ValleyCells.IsGrass(v.At(x, y).terrain);

    public static Site Find(ValleyCells v)
    {
        var g = v.ground;
        Site best = null;
        float bestScore = float.MinValue;
        for (int y = 40; y < v.H - 40; y += 4)
            for (int x = 40; x < v.W - 40; x += 4)
            {
                if (!Grass(v, x, y)) continue;
                var up = Uphill(g, x, y, out float rise);
                if (rise < 0.05f) continue;
                bool ok = true;
                for (int s = -Below; s <= Climb + Below && ok; s += 2)
                    for (int w = -6; w <= 6 && ok; w += 3)
                    {
                        int px = x + Mathf.RoundToInt(up.x * s - up.y * w), py = y + Mathf.RoundToInt(up.y * s + up.x * w);
                        ok = Grass(v, px, py);
                    }
                if (!ok) continue;
                int tx = x + Mathf.RoundToInt(up.x * Climb), ty = y + Mathf.RoundToInt(up.y * Climb);
                float deg = Mathf.Atan((g.HeightOf(tx, ty) - g.HeightOf(x, y)) / (Climb * g.cell)) * Mathf.Rad2Deg;
                float score = -Mathf.Abs(deg - 14f);
                if (deg < 8f || score <= bestScore) continue;
                bestScore = score;
                best = new Site { foot = (x, y), top = (tx, ty), up = up, degrees = deg };
            }
        return best ?? throw new InvalidOperationException("no grass hillside");
    }

    sealed class Fire
    {
        public string name;
        public double up, down;
        public int burnt;
        public bool[,] seen;
        public (int x, int y) lit;
    }

    static Fire Burn(Rules rules, ValleyCells valley, Site site, (int x, int y) lit, double gain, Vector2 wind, string name)
    {
        var v = new ValleyChemistry(rules, valley);
        var here = new[] { v.MetresOf(lit.x, lit.y) };
        v.Wind = wind;
        var slope = new SlopeTrial(v.world, valley.ground.HeightOf, valley.ground.cell, gain);
        v.Step(here);
        for (int k = -2; k <= 2; k++) v.Light(lit.x + Mathf.RoundToInt(-site.up.y * 3 * k), lit.y + Mathf.RoundToInt(site.up.x * 3 * k));
        for (int t = 1; t < Ticks; t++)
        {
            slope.BeforeTick();
            v.Step(here);
        }
        if (v.Rng != ValleyChemistry.Seed) throw new InvalidOperationException("the dice' stream was drawn from");
        var f = new Fire { name = name, seen = new bool[View, View], lit = lit };
        var made = new Cell();
        int ox = (site.foot.x + site.top.x) / 2 - View / 2, oy = (site.foot.y + site.top.y) / 2 - View / 2;
        for (int y = Math.Max(0, lit.y - Reach); y <= Math.Min(valley.H - 1, lit.y + Reach); y++)
            for (int x = Math.Max(0, lit.x - Reach); x <= Math.Min(valley.W - 1, lit.x + Reach); x++)
            {
                var c = v.world.At(x, y);
                valley.Make(x, y, made);
                if (c.Fire <= 0 && c.T == made.T) continue;
                f.burnt++;
                double along = (x - lit.x) * site.up.x + (y - lit.y) * site.up.y;
                f.up = Math.Max(f.up, along);
                f.down = Math.Max(f.down, -along);
                if (x - ox >= 0 && y - oy >= 0 && x - ox < View && y - oy < View) f.seen[x - ox, y - oy] = true;
            }
        return f;
    }

    public static string Run(ValleyCells valley, double gain, string outDir, string rulesFolder)
    {
        var site = Find(valley);
        var o = new StringBuilder();
        var g = valley.ground;
        o.AppendLine(string.Format(Inv, "## On the valley isle: a grass hillside at cells ({0}, {1}) to ({2}, {3}), {4:0.0} degrees over {5:0} m, {6:0} m to {7:0} m high; a minute ({8} ticks) of fire lit on a line of five 3 x 3 across the slope, measured along the hill (cells)", site.foot.x, site.foot.y, site.top.x, site.top.y, site.degrees, Climb * g.cell, g.HeightOf(site.foot.x, site.foot.y), g.HeightOf(site.top.x, site.top.y), Ticks));
        o.AppendLine();
        o.AppendLine("| fire | up the hill | down the hill | cells burnt |");
        o.AppendLine("|---|---|---|---|");
        var upWind = new Vector2(site.up.x, -site.up.y) * 6f;
        var fires = new List<Fire>();
        foreach (var (lit, where) in new[] { (site.foot, "lit at the foot"), (site.top, "lit 90 m up") })
            foreach (var (w, wname) in new[] { (Vector2.zero, "still"), (upWind, "6 m/s up the hill") })
                foreach (var (gn, gname) in new[] { (0.0, "today"), (gain, "with the slope") })
                {
                    var f = Burn(ValleyChemistry.ReadRules(rulesFolder), valley, site, lit, gn, w, $"{where}, {wname}, {gname}");
                    fires.Add(f);
                    o.AppendLine(string.Format(Inv, "| {0} | {1:0} | {2:0} | {3} |", f.name, f.up, f.down, f.burnt));
                    Console.Error.WriteLine(f.name);
                }
        Pictures.Isle(Path.Combine(outDir, "isle-hill.png"), g, site, (site.foot.x + site.top.x) / 2 - View / 2, (site.foot.y + site.top.y) / 2 - View / 2, View,
            fires.Where(f => f.name.Contains("still")).Select(f => (f.name, f.seen, f.lit)).ToList());
        Pictures.Isle(Path.Combine(outDir, "isle-hill-wind.png"), g, site, (site.foot.x + site.top.x) / 2 - View / 2, (site.foot.y + site.top.y) / 2 - View / 2, View,
            fires.Where(f => !f.name.Contains("still")).Select(f => (f.name, f.seen, f.lit)).ToList());
        o.AppendLine();
        o.AppendLine(Slopes(valley));
        return o.ToString();
    }

    static string Slopes(ValleyCells v)
    {
        var g = v.ground;
        int[] bands = new int[5];
        int all = 0;
        for (int y = 8; y < v.H - 8; y += 2)
            for (int x = 8; x < v.W - 8; x += 2)
            {
                if (!ValleyCells.IsGrass(v.At(x, y).terrain)) continue;
                Uphill(g, x, y, out float rise);
                float deg = Mathf.Atan(rise) * Mathf.Rad2Deg;
                bands[deg < 5 ? 0 : deg < 10 ? 1 : deg < 15 ? 2 : deg < 20 ? 3 : 4]++;
                all++;
            }
        return string.Format(Inv, "The isle's grass by slope: under 5 degrees {0:0}%, 5 to 10 {1:0}%, 10 to 15 {2:0}%, 15 to 20 {3:0}%, over 20 {4:0}%.", 100.0 * bands[0] / all, 100.0 * bands[1] / all, 100.0 * bands[2] / all, 100.0 * bands[3] / all, 100.0 * bands[4] / all);
    }
}
