using System;
using System.Collections.Generic;

// A made island's own hills told once more in plain sums (#1770): what IslandShape gives before anything is laid, from the same recipe and the same grains of the seed, but with no sine of the machine's, so the ages that wear it begin from the same ground everywhere, to the bit. It agrees with IslandShape to a few centimetres (OldLandTests); the island itself stays IslandShape's, and only what the water took is taken from it. A big island's valleys are not told here.
public sealed class PlainHills
{
    readonly IslandRecipe r;
    readonly double cos, sin, noiseX, noiseY, ridgeX, ridgeY, bayX, bayY, bayRadius, radius, peak;
    readonly double[] beaches;
    readonly OldShore shore;
    readonly List<(double x, double y, double tall)> spires = new();

    public PlainHills(IslandRecipe recipe) : this(recipe, recipe.OldShore()) { }

    public PlainHills(IslandRecipe recipe, OldShore told)
    {
        r = recipe;
        shore = told;
        (radius, peak) = (recipe.radius, recipe.peak);
        (cos, sin) = (PlainSums.Cos(recipe.turn), PlainSums.Sin(recipe.turn));
        (noiseX, noiseY) = (P(100) * 5000.0, P(101) * 5000.0);
        double ridge = P(102) * PlainSums.Half, bay = P(103) * PlainSums.Turn;
        (ridgeX, ridgeY) = (PlainSums.Cos(ridge), PlainSums.Sin(ridge));
        bayRadius = radius * 0.62;
        (bayX, bayY) = (PlainSums.Cos(bay) * radius * 0.66, PlainSums.Sin(bay) * radius * 0.66);
        beaches = new double[recipe.beaches];
        for (int k = 0; k < beaches.Length; k++) beaches[k] = recipe.beachBearing + k * 360.0 / beaches.Length + (k == 0 ? 0.0 : (P(110 + k) - 0.5) * 40.0);
        if (recipe.form != Landform.Spires) return;
        int n = 4 + (int)Math.Floor(P(120) * 6.0);
        for (int k = 0; k < n; k++)
        {
            double a = P(121 + k * 3) * PlainSums.Turn, d = Math.Sqrt(P(122 + k * 3)) * 0.7;
            spires.Add((PlainSums.Cos(a) * d, PlainSums.Sin(a) * d, 0.45 + 0.55 * P(123 + k * 3)));
        }
    }

    double P(int k) => Seeded.Plan(r.seed, k);

    static double Smooth(double t) => t * t * (3.0 - 2.0 * t);

    double Noise(double x, double y)
    {
        x += noiseX;
        y += noiseY;
        int i = (int)Math.Floor(x), j = (int)Math.Floor(y);
        double u = Smooth(x - i), v = Smooth(y - j);
        double a = Seeded.Grain(r.seed, i, j) * 2.0 - 1.0, b = Seeded.Grain(r.seed, i + 1, j) * 2.0 - 1.0, c = Seeded.Grain(r.seed, i, j + 1) * 2.0 - 1.0, d = Seeded.Grain(r.seed, i + 1, j + 1) * 2.0 - 1.0;
        double low = a + (b - a) * u, high = c + (d - c) * u;
        return low + (high - low) * v;
    }

    double Fbm(double x, double y) => Noise(x, y) * 0.6 + Noise(x * 2.03 + 17.0, y * 2.03 + 5.0) * 0.3 + Noise(x * 4.1 + 3.0, y * 4.1 + 41.0) * 0.1;

    void Local(double x, double y, out double u, out double v)
    {
        u = x * cos + y * sin;
        v = y * cos - x * sin;
        if (r.form != Landform.Twins) u /= r.stretch;
    }

    double Ring(double x, double y, double across, double salt)
    {
        double off = Math.Sqrt(x * x + y * y), dx = off > 1e-3 ? x / off : 0.0, dy = off > 1e-3 ? y / off : 1.0;
        double bend = Fbm(dx * 1.4 + salt, dy * 1.4) + 0.35 * Noise(dx * 4.5, dy * 4.5 + salt);
        double shore = PlainSums.Edge(0.0, across * 0.7, off);
        return across * (1.0 + r.rough * bend * shore) - off - (r.coast > 0f ? Cove(dx, dy, across, salt) * shore : 0.0);
    }

    double Cove(double dx, double dy, double across, double salt)
    {
        double every = across / r.CoveAcross, v = Noise(dx * every + salt + 211.0, dy * every + 83.0);
        return r.coast * across * (PlainSums.Edge(IslandRecipe.CoveFrom, IslandRecipe.CoveWhole, v) - IslandRecipe.CoveOut * PlainSums.Edge(IslandRecipe.CoveFrom, IslandRecipe.CoveWhole, -v));
    }

    public double Inland(double x, double y, out double size)
    {
        Local(x, y, out double u, out double v);
        size = radius;
        if (r.form == Landform.Twins)
        {
            double off = radius * r.stretch * 0.42;
            size = radius * 0.56;
            return Math.Max(Ring(u + off, v, radius * 0.62, 3.0), Ring(u - off, v, radius * 0.5, 9.0));
        }
        if (r.form == Landform.Valleys) return Ring(u, v, radius, 0.0) - Bays(u, v, out _) * PlainSums.Edge(0.0, radius * 0.7, Math.Sqrt(u * u + v * v));
        if (r.form != Landform.Crescent) return Ring(u, v, radius, 0.0);
        size = radius * 0.38;
        return Math.Min(Ring(u, v, radius, 0.0), Math.Sqrt((u - bayX) * (u - bayX) + (v - bayY) * (v - bayY)) - bayRadius);
    }

    double Bays(double u, double v, out double deep)
    {
        double off = Math.Sqrt(u * u + v * v), dx = off > 1e-3 ? u / off : 0.0, dy = off > 1e-3 ? v / off : 1.0;
        deep = PlainSums.Edge(0.4, 1.0, 0.5 + 0.5 * Noise(dx * (radius / IslandShape.BayAcross) + 31.0, dy * (radius / IslandShape.BayAcross) + 7.0));
        return r.bays * Math.Min(IslandShape.BayDeep, radius * IslandShape.BayDeepOfRadius) * deep + IslandShape.CoveDeep * (0.5 + 0.5 * Noise(dx * (radius / IslandShape.CoveAcross) + 19.0, dy * (radius / IslandShape.CoveAcross) + 71.0));
    }

    public double InABay(double x, double y)
    {
        Local(x, y, out double u, out double v);
        Bays(u, v, out double deep);
        return deep;
    }

    double Raised(double x, double y, double inland, double size)
    {
        double u = Math.Max(0.0, Math.Min(1.0, inland / size)), h;
        Local(x, y, out double a, out double b);
        switch (r.form)
        {
            case Landform.Ridge:
                double across = Math.Abs(b * ridgeX - a * ridgeY) / radius;
                h = peak * PlainSums.Pow(u, 0.8) * PlainSums.Exp(-across * across * 3.0);
                break;
            case Landform.Caldera:
                double rim = (u - 0.45) / 0.2;
                h = peak * PlainSums.Exp(-rim * rim);
                if (u > 0.6) h -= (u - 0.6) * peak * 1.6;
                break;
            case Landform.Mesa:
                h = peak * (0.45 * PlainSums.Edge(0.12, 0.2, u) + 0.55 * PlainSums.Edge(0.42, 0.5, u + 0.08 * Noise(a / 60.0, b / 60.0)));
                break;
            case Landform.Spires:
                h = peak * 0.12 * PlainSums.Edge(0.0, 1.0, u);
                foreach (var s in spires)
                {
                    double dx = (a / radius - s.x) / 0.07, dy = (b / radius - s.y) / 0.07;
                    h = Math.Max(h, peak * s.tall * PlainSums.Exp(-dx * dx - dy * dy) * PlainSums.Edge(0.0, 0.15, u));
                }
                break;
            case Landform.Shelf:
                h = peak * PlainSums.Edge(0.0, 0.35, u);
                break;
            case Landform.Rolling:
                double swell = 0.5 + 0.5 * Fbm(a / (radius * 0.28) + 41.0, b / (radius * 0.28) + 7.0), knolls = 0.5 + 0.5 * Noise(a / (radius * 0.12) + 3.0, b / (radius * 0.12) + 88.0);
                h = peak * PlainSums.Edge(0.0, 0.22, u) * (0.25 + 0.55 * swell * swell + 0.2 * knolls);
                break;
            case Landform.Twins:
                h = peak * PlainSums.Edge(0.0, 1.0, u) * (a < 0.0 ? 1.0 : 0.7);
                break;
            default:
                h = peak * PlainSums.Edge(0.0, 1.0, u);
                break;
        }
        return h + peak * 0.1 * Fbm(a / 40.0, b / 40.0) * u;
    }

    public double Beach(double x, double y)
    {
        double bearing = PlainSums.Atan2(x, y) * 360.0 / PlainSums.Turn, most = 0.0;
        if (shore != null) return shore.Beach(bearing);
        foreach (double at in beaches)
        {
            double off = bearing - at;
            off = Math.Abs(off - 360.0 * Math.Floor(off / 360.0 + 0.5)) / (r.beachArc * 0.5);
            most = Math.Max(most, 1.0 - PlainSums.Edge(0.35, 1.0, off));
        }
        return most;
    }

    double Middle(double off)
    {
        double within = Math.Min(IslandShape.MiddleWithin, radius);
        return off >= within ? 0.0 : off * 4.0 <= within ? 360.0 : Math.Min(360.0, IslandShape.MiddleSpread * (within / off - 1.0));
    }

    public double CliffShare()
    {
        int many = 0;
        for (int b = 0; b < 360; b++)
            if (NoisyCliff(PlainSums.Sin(b * PlainSums.Turn / 360.0), PlainSums.Cos(b * PlainSums.Turn / 360.0)) > 0.5) many++;
        return many / 360.0;
    }

    double NoisyCliff(double wayX, double wayY) => PlainSums.Edge(-0.12, 0.12, r.cliffs - (Fbm(wayX * 2.2 + 61.0, wayY * 2.2 + 13.0) + 1.0) * 0.5);

    double Cliff(double x, double y)
    {
        double off = Math.Sqrt(x * x + y * y);
        if (off <= 0.0) return 0.0;
        if (shore != null) return shore.Cliff(PlainSums.Atan2(x, y) * 360.0 / PlainSums.Turn);
        return NoisyCliff(x / off, y / off);
    }

    public double Height(double x, double y, out double inland, out double beach)
    {
        inland = Inland(x, y, out double size);
        beach = 0.0;
        if (inland <= 0.0) return -1.0;
        double deep = r.coast > 0f ? Math.Min(IslandRecipe.HeadlandDeep, size * IslandRecipe.HeadlandDeepOfSize) : Math.Min(IslandShape.CliffDeep, size * 0.35), beachShare = 1.0 - PlainSums.Edge(IslandShape.BeachDeep, IslandShape.BeachDeep * 2.5, inland), cliffShare = 1.0 - PlainSums.Edge(deep * (r.coast > 0f ? IslandRecipe.HeadlandLevel : 0.5), deep, inland), h = Raised(x, y, inland, size);
        if (beachShare > 0.0 || cliffShare > 0.0) beach = Beach(x, y);
        if (beachShare > 0.0)
        {
            double sand = 0.35 + 0.055 * inland + Math.Max(0.0, inland - IslandShape.BeachDeep) * 0.5;
            h += (Math.Min(h, sand) - h) * beach * beachShare;
        }
        if (cliffShare > 0.0 && r.cliffs > 0f && beach < 1.0)
        {
            double wall = Math.Max(4.0, Math.Min(40.0, peak * 0.45)) * PlainSums.Edge(0.0, 5.0, inland);
            h += (Math.Max(h, wall) - h) * (r.coast > 0f && shore != null && inland > IslandRecipe.HeadlandFace ? shore.Headland(PlainSums.Atan2(x, y) * 360.0 / PlainSums.Turn, Math.Max((inland - IslandRecipe.HeadlandFace) / (deep - IslandRecipe.HeadlandFace) * IslandRecipe.HeadlandSpread, Middle(Math.Sqrt(x * x + y * y)) / IslandRecipe.HeadlandTaps)) : Cliff(x, y)) * (1.0 - beach) * cliffShare;
        }
        return h >= 0.25 || inland > 30.0 && h < -0.35 ? h : 0.25;
    }
}
