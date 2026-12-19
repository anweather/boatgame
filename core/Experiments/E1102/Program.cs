using System;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

// Experiment #1102: are the bank's waves between 3.5 m and the peak left out of the drawn sea (the 64 highest) in a fresh wind
// and a gale, and would a fourth small-wave square of 160 m holding them fill the gap? `measure` prints the bank's slopes by
// length, drawn, faded at the list's edge or left out; `pictures <dir>` builds the trial square from the left-out waves and
// draws the sea from the deck and from 30 m up without and with it, and measures the folding (foam) both ways.
public static class E1102
{
    static readonly float[] Winds = { 2f, 3f, 4f, 5.05f };
    public const float Shortest = 3.5f, MidLongest = 40f, MidSize = 160f, SmallSize = 37f;
    public const int SquareN = 256;
    const double Time = 1000.0;

    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string what = args.Length > 0 ? args[0] : "measure";
        string dir = args.Length > 1 ? args[1] : ".";
        Directory.CreateDirectory(dir);
        var text = new StringBuilder();
        if (what == "measure" || what == "all") Measured(text);
        if (what == "pictures" || what == "all") Pictured(text, dir);
        Console.Write(text);
        File.WriteAllText(Path.Combine(dir, what + ".txt"), text.ToString());
        return 0;
    }

    public static SeaKnobs Knobs(float wind, int seed)
    {
        var k = SeaKnobs.Default;
        k.wind = wind;
        k.seed = seed;
        return k;
    }

    public static double CoxMunk(float wind) => 0.003 + 0.00512 * Knobs(wind, 1).Weather.WindSpeed;

    public static double SmallOctaves => Math.Log((Math.PI * SquareN / (2.0 * 1.45)) / (2.0 * Math.PI / Shortest), 2);

    static void Measured(StringBuilder t)
    {
        t.AppendLine("# The bank's slope variance (a^2 k^2 / 2 a wave) by length: drawn whole, lost at the list's edge (faded), left out");
        foreach (float wind in Winds)
        {
            var s = new BankSplit(Knobs(wind, 1));
            t.AppendLine();
            t.AppendLine($"## wind {wind:0.##} (speed {s.knobs.Weather.WindSpeed:0} m/s): Hs {s.sea.SignificantHeight:0.00} m, peak {s.peak:0} m, Q {s.sea.waves[0].q:0.00}, drawn {s.sea.drawn} (check of the drawn bank waves' energy against the game's: {s.check:0.0000})");
            int alive = 0, tenth = 0, drawnBank = 0;
            float most = 0f;
            for (int i = 0; i < SeaWaves.BankSize; i++) most = Mathf.Max(most, s.energy[i]);
            for (int i = 0; i < SeaWaves.BankSize; i++)
            {
                if (s.energy[i] > 0f) alive++;
                if (s.energy[i] > most * 1e-3f) tenth++;
                if (s.drawnA[i] > 0f) drawnBank++;
            }
            t.AppendLine($"bank waves with any energy {alive}, with over a thousandth of the highest's {tenth}, drawn {drawnBank}");
            t.AppendLine("band  length m | energy %  | slope var (1e-4) | drawn %  faded %  left out %");
            double all = 0;
            for (int i = 0; i < SeaWaves.BankSize; i++) all += s.energy[i];
            for (int b = 0; b < SeaWaves.Bands; b++)
            {
                var (e, sv, dr, fa, lo) = s.BandSums(b, 0f, 1e9f);
                if (sv <= 1e-9) continue;
                t.AppendLine($"{b,4}  {SeaWaves.BandLength(b),8:0.0} | {100 * e / all,7:0.00}  | {sv * 1e4,15:0.00}  | {100 * dr / sv,6:0.0}  {100 * fa / sv,6:0.0}  {100 * lo / sv,8:0.0}");
            }
            var (_, svIn, drIn, faIn, loIn) = s.Sums(Shortest, s.peak);
            var (_, svAll, drAll, _, _) = s.Sums(0f, 1e9f);
            var (_, svMid, _, faMid, loMid) = s.Sums(Shortest, MidLongest);
            double small = 0.85 * CoxMunk(wind);
            double perOctaveSmall = small / SmallOctaves;
            var (_, svJust, _, faJust, loJust) = s.Sums(Shortest, Shortest * 2f);
            t.AppendLine($"between {Shortest} m and the peak ({s.peak:0} m): slope variance {svIn * 1e4:0.0}e-4, left out or faded {100 * (faIn + loIn) / svIn:0.0}% ({(faIn + loIn) * 1e4:0.0}e-4)");
            t.AppendLine($"between {Shortest} and {MidLongest} m: left out or faded {(faMid + loMid) * 1e4:0.0}e-4 of {svMid * 1e4:0.0}e-4");
            t.AppendLine($"the whole drawn bank's slope variance {drAll * 1e4:0.0}e-4; the small waves' (0.85 Cox-Munk) {small * 1e4:0.0}e-4; the left-out mid waves are {100 * (faMid + loMid) / (drAll + small):0.0}% of what is drawn");
            t.AppendLine($"slope variance an octave: the small waves {perOctaveSmall * 1e4:0.0}e-4, the bank's octave above {Shortest} m {svJust * 1e4:0.0}e-4 of which drawn {(svJust - faJust - loJust) * 1e4:0.0}e-4");
        }
        t.AppendLine();
        t.AppendLine("# Over seeds 1 to 5: the share of the slope variance between 3.5 m and the peak left out or faded");
        foreach (float wind in Winds)
        {
            var line = new StringBuilder($"wind {wind,4:0.##}:");
            for (int seed = 1; seed <= 5; seed++)
            {
                var s = new BankSplit(Knobs(wind, seed));
                var (_, sv, _, fa, lo) = s.Sums(Shortest, s.peak);
                line.Append($" {100 * (fa + lo) / sv,5:0.0}%");
            }
            t.AppendLine(line.ToString());
        }
    }

    static void Pictured(StringBuilder t, string dir)
    {
        t.AppendLine();
        t.AppendLine("# The trial square (160 m, 256 x 256, the left-out bank waves from 3.5 to 40 m) and the folding");
        foreach (float wind in new[] { 3f, 4f, 5.05f })
        {
            var s = new BankSplit(Knobs(wind, 1));
            float q = s.sea.waves[0].q;
            var mid = MidSquare(s, Time);
            var small = SmallSquare(wind, Time);
            double smallRough = 0.85 * CoxMunk(wind) - small.slopeVariance + 0.15 * CoxMunk(wind);
            var (_, _, _, fa, lo) = s.Sums(Shortest, MidLongest);
            t.AppendLine();
            t.AppendLine($"## wind {wind:0.##}: Q {q:0.00}; trial square {mid.waves} waves, slope variance {mid.slopeVariance * 1e4:0.0}e-4 (the left-out bank's 3.5 to 40 m: {(fa + lo) * 1e4:0.0}e-4); the small first square's {small.slopeVariance * 1e4:0.0}e-4, the rest as roughness {smallRough * 1e4:0.0}e-4");
            var topUp = TopUpSquare(s, Time);
            t.AppendLine($"the top-up square (the small waves' slope an octave carried on from 3.5 m, tapering to nothing at 40 m, less what the bank draws there): {topUp.waves} waves, slope variance {topUp.slopeVariance * 1e4:0.0}e-4");
            var without = Folding(s.sea, null);
            var with = Folding(s.sea, mid);
            var withTop = Folding(s.sea, topUp);
            t.AppendLine($"folding under {Picture.FoldsUnder} (foam), 256 m at 0.5 m, a square's waves at the drawn waves' Q: without {100 * without.fold:0.00}%, with the left-out square {100 * with.fold:0.00}%, with the top-up {100 * withTop.fold:0.00}%");
            t.AppendLine($"slopes over 30 deg (drawn waves and a square, no small waves): without {100 * without.over30:0.00}%, left-out {100 * with.over30:0.00}%, top-up {100 * withTop.over30:0.00}%; slope variance without {without.mss * 1e4:0.0}e-4, left-out {with.mss * 1e4:0.0}e-4, top-up {withTop.mss * 1e4:0.0}e-4");
            foreach (var view in new[]
            {
                new SeaView { name = "deck", eyeUp = 4f, pitch = -11f, heading = 50f },
                new SeaView { name = "up30", eyeUp = 30f, pitch = -28f, heading = 50f },
            })
            {
                var a = Picture.Render(s.sea, Time, view, small, (float)smallRough, null, s.sea.SignificantHeight);
                var b = Picture.Render(s.sea, Time, view, small, (float)smallRough, mid, s.sea.SignificantHeight);
                var c = Picture.Render(s.sea, Time, view, small, (float)smallRough, topUp, s.sea.SignificantHeight);
                string name = $"wind{wind.ToString("0.##").Replace('.', '_')}-{view.name}";
                Picture.Png(Path.Combine(dir, name + "-leftout.png"), Picture.Beside(a, b, view.width, view.height), view.width * 2 + 8, view.height);
                Picture.Png(Path.Combine(dir, name + "-topup.png"), Picture.Beside(a, c, view.width, view.height), view.width * 2 + 8, view.height);
                t.AppendLine($"{name}: mean difference from the game's, the left-out square {Grey(a, b):0.00} grey levels, the top-up {Grey(a, c):0.00}");
            }
        }
    }

    static double Grey(float[] a, float[] b)
    {
        double diff = 0;
        for (int i = 0; i < a.Length; i++) diff += Math.Abs(Math.Pow(Math.Clamp(a[i], 0, 1), 1 / 2.2) - Math.Pow(Math.Clamp(b[i], 0, 1), 1 / 2.2));
        return 255 * diff / a.Length;
    }

    public static Square TopUpSquare(BankSplit s, double time)
    {
        double perOctaveSmall = 0.85 * CoxMunk(s.knobs.wind) / SmallOctaves;
        double bandOctaves = Math.Log(SeaWaves.BandLength(1) / SeaWaves.BandLength(0), 2);
        var bankPerOctave = new double[SeaWaves.OpenBands];
        for (int b = 0; b < SeaWaves.OpenBands; b++) bankPerOctave[b] = s.BandSums(b, 0f, 1e9f).drawn / bandOctaves;
        double Want(double length)
        {
            double taper = 1 - Math.Clamp(Math.Log(length / Shortest) / Math.Log(MidLongest / Shortest), 0, 1);
            int b = Math.Clamp((int)Math.Round(Math.Log(length / SeaWaves.BandLength(0)) / Math.Log(SeaWaves.BandLength(1) / SeaWaves.BandLength(0))), 0, SeaWaves.OpenBands - 1);
            return Math.Max(0, perOctaveSmall * taper - bankPerOctave[b]);
        }
        double dk = 2 * Math.PI / MidSize;
        var sq = Square.Make(MidSize, SquareN, (kx, kz) =>
        {
            double k = Math.Sqrt(kx * kx + kz * kz), length = 2 * Math.PI / k;
            if (length < Shortest || length > MidLongest) return 0;
            double along = kx / k;
            double spread = (0.15 + 0.85 * along * along * (along > 0 ? 1 : 0.1)) / 0.38375;
            double ringPoints = 2 * Math.PI * k * k * Math.Log(2) / (dk * dk);
            return Math.Sqrt(2 * Want(length) * spread / ringPoints) / k;
        }, s.sea.waves[0].q, time, s.knobs.seed, 61000);
        return sq;
    }

    public static Square MidSquare(BankSplit s, double time)
    {
        var w = s.knobs.Weather;
        float lp = s.peak, narrow = SeaWaves.WaysNarrowing(w.SeaStrength);
        double wind = Math.Atan2(w.windToward.y, w.windToward.x);
        var left = new double[SeaWaves.Bands];
        for (int i = 0; i < SeaWaves.OpenWaves; i++) left[SeaWaves.Band(i)] += s.energy[i] - s.drawnA[i] * s.drawnA[i];
        int n = SquareN;
        var weight = new double[SeaWaves.Bands];
        for (int iz = 0; iz < n; iz++)
            for (int ix = 0; ix < n; ix++)
            {
                int mx = ix < n / 2 ? ix : ix - n, mz = iz < n / 2 ? iz : iz - n;
                if (mx == 0 && mz == 0) continue;
                var (b, sp) = MidPlace(2 * Math.PI * mx / MidSize, 2 * Math.PI * mz / MidSize, lp, narrow, wind);
                if (b >= 0) weight[b] += sp;
            }
        var share = new double[SeaWaves.Bands];
        for (int b = 0; b < SeaWaves.OpenBands; b++)
        {
            double lo = Math.Max(SeaWaves.BandLength(b - 0.5f), Shortest), hi = Math.Min(SeaWaves.BandLength(b + 0.5f), MidLongest);
            double cover = hi > lo ? Math.Log(hi / lo) / Math.Log(SeaWaves.BandLength(b + 0.5f) / SeaWaves.BandLength(b - 0.5f)) : 0;
            share[b] = weight[b] > 0 ? Math.Max(0, left[b]) * cover / weight[b] : 0;
        }
        return Square.Make(MidSize, n, (kx, kz) =>
        {
            var (b, sp) = MidPlace(kx, kz, lp, narrow, wind);
            return b < 0 ? 0 : Math.Sqrt(share[b] * sp);
        }, s.sea.waves[0].q, time, s.knobs.seed, 51000);
    }

    static (int band, double spread) MidPlace(double kx, double kz, float lp, float narrow, double wind)
    {
        double k = Math.Sqrt(kx * kx + kz * kz), length = 2 * Math.PI / k;
        if (length < Shortest || length > MidLongest) return (-1, 0);
        int b = (int)Math.Round(Math.Log(length / SeaWaves.BandLength(0)) / Math.Log(SeaWaves.BandLength(1) / SeaWaves.BandLength(0)));
        if (b < 0 || b >= SeaWaves.OpenBands) return (-1, 0);
        double off = Math.Abs(Math.IEEERemainder(Math.Atan2(kz, kx) - wind, 2 * Math.PI));
        if (off >= Math.PI / 2) return (-1, 0);
        double x = Math.Clamp(length / lp, 0, 1);
        return (b, Math.Pow(Math.Cos(off), (2 + 4 * x) * narrow));
    }

    public static Square SmallSquare(float wind, double time)
    {
        double low = 2 * Math.PI / Shortest, high = Math.PI * SquareN / (2.0 * SmallSize);
        double dk = 2 * Math.PI / SmallSize;
        var sq = Square.Make(SmallSize, SquareN, (kx, kz) =>
        {
            double k = Math.Sqrt(kx * kx + kz * kz);
            if (k < low || k >= high) return 0;
            double along = kx / k;
            double spread = (0.15 + 0.85 * along * along * (along > 0 ? 1 : 0.1)) / 0.38375;
            double g = Math.Clamp((k - low) / (0.6 * low), 0, 1);
            double gentle = g * g * (3 - 2 * g);
            return Math.Sqrt(spread * gentle) / (k * k) * dk;
        }, 0f, time, 1, 7000);
        double target = 0.85 * CoxMunk(wind) * Math.Log(high / low, 2) / SmallOctaves;
        sq.Scale((float)Math.Sqrt(target / sq.slopeVariance));
        return sq;
    }

    static (double fold, double over30, double mss) Folding(SeaWaves sea, Square mid)
    {
        sea.Advance(Time);
        int n = 512;
        long folds = 0, steep = 0;
        double sum = 0;
        for (int iz = 0; iz < n; iz++)
            for (int ix = 0; ix < n; ix++)
            {
                double x0 = (ix - n / 2) * 0.5, z0 = (iz - n / 2) * 0.5;
                double hx = 0, hz = 0, jxx = 1, jxz = 0, jzz = 1;
                for (int i = 0; i < sea.drawn; i++)
                {
                    var w = sea.waves[i];
                    double f = w.k * (w.dir.x * x0 + w.dir.y * z0) - sea.phase[i];
                    double c = Math.Cos(f), si = Math.Sin(f), ak = w.a * w.k;
                    hx += ak * w.dir.x * c;
                    hz += ak * w.dir.y * c;
                    double fold = w.q * ak * si;
                    jxx -= fold * w.dir.x * w.dir.x;
                    jxz -= fold * w.dir.x * w.dir.y;
                    jzz -= fold * w.dir.y * w.dir.y;
                }
                if (mid != null)
                {
                    var m = mid.At(x0, z0);
                    hx += m.hx;
                    hz += m.hz;
                    jxx -= m.jxx;
                    jxz -= m.jxz;
                    jzz -= m.jzz;
                }
                double det = jxx * jzz - jxz * jxz;
                if (det < Picture.FoldsUnder) folds++;
                sum += hx * hx + hz * hz;
                if (det <= 0.05) { steep++; continue; }
                double gx = (jzz * hx - jxz * hz) / det, gz = (jxx * hz - jxz * hx) / det;
                if (Math.Sqrt(gx * gx + gz * gz) > Math.Tan(30 * Math.PI / 180)) steep++;
            }
        double all = (double)n * n;
        return (folds / all, steep / all, sum / all);
    }
}

public sealed class BankSplit
{
    public readonly SeaKnobs knobs;
    public readonly SeaWaves sea;
    public readonly float[] energy = new float[SeaWaves.BankSize];
    public readonly float[] drawnA = new float[SeaWaves.BankSize];
    public readonly float peak;
    public readonly double check;

    public BankSplit(SeaKnobs knobs)
    {
        this.knobs = knobs;
        sea = StormSea.Build(knobs);
        peak = StormSea.PeakLength(knobs);
        StormSea.Energies(sea, knobs.Weather, knobs, energy);
        int swell = knobs.swellHeight > 0.01f ? 3 : 0;
        int room = SeaWaves.MaxDrawn - swell;
        var keys = new float[SeaWaves.BankSize];
        var order = new int[SeaWaves.BankSize];
        for (int i = 0; i < keys.Length; i++)
        {
            keys[i] = -energy[i];
            order[i] = i;
        }
        Array.Sort(keys, order);
        float cut = Mathf.Sqrt(Mathf.Max(0f, -keys[room]));
        double mine = 0, theirs = 0;
        for (int n = 0; n < room; n++)
        {
            float a = Mathf.Sqrt(Mathf.Max(0f, -keys[n]));
            a *= cut <= 0f ? 1f : Mathf.Clamp01((a - cut) / cut);
            if (a < 1e-4f) break;
            drawnA[order[n]] = a;
            mine += a * a;
        }
        for (int i = swell; i < sea.drawn; i++) theirs += sea.waves[i].a * sea.waves[i].a;
        check = theirs > 0 ? mine / theirs : 1;
    }

    public float Length(int i) => sea.TheBank.Lengths[i];

    public (double energy, double slope, double drawn, double faded, double left) BandSums(int band, float from, float to)
    {
        double e = 0, sv = 0, dr = 0, fa = 0, lo = 0;
        int start = SeaWaves.BandStart(band), ways = SeaWaves.BandWays(band);
        for (int i = start; i < start + ways; i++) Add(i, from, to, ref e, ref sv, ref dr, ref fa, ref lo);
        return (e, sv, dr, fa, lo);
    }

    public (double energy, double slope, double drawn, double faded, double left) Sums(float from, float to)
    {
        double e = 0, sv = 0, dr = 0, fa = 0, lo = 0;
        for (int i = 0; i < SeaWaves.BankSize; i++) Add(i, from, to, ref e, ref sv, ref dr, ref fa, ref lo);
        return (e, sv, dr, fa, lo);
    }

    void Add(int i, float from, float to, ref double e, ref double sv, ref double dr, ref double fa, ref double lo)
    {
        float length = Length(i);
        if (length < from || length > to || energy[i] <= 0f) return;
        double k = 2 * Math.PI / length, half = 0.5 * k * k;
        e += energy[i];
        sv += energy[i] * half;
        double d = drawnA[i] * drawnA[i];
        dr += d * half;
        if (drawnA[i] > 0f) fa += (energy[i] - d) * half;
        else lo += energy[i] * half;
    }
}
