using System;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

// Experiment #1103: does JONSWAP's spread of the wind sea's energy over wavelength (gamma 3.3) read any different from the
// game's hand-made one at the same height, peak and spread of ways? `measure` checks the copied shape is the game's to the bit,
// then prints both seas' numbers (SeaLook's Measure: steepness, folding, crests, a buoy's waves and sets) at winds 2, 3, 4 and
// 5.05 over seeds; `pictures <dir>` draws the two shapes (an SVG) and both seas from the deck and from 30 m up.
public static class E1103
{
    static readonly float[] Winds = { 2f, 3f, 4f, 5.05f };
    const double Time = 1000.0;
    const int Seeds = 3;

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

    static SeaKnobs Knobs(float wind, int seed)
    {
        var k = SeaKnobs.Default;
        k.wind = wind;
        k.seed = seed;
        return k;
    }

    static void Measured(StringBuilder t)
    {
        int same = 0, all = 0;
        foreach (float wind in new[] { 0.5f, 1f, 2f, 3f, 4f, 4.5f, 5f, 5.05f, 6f })
            for (int seed = 1; seed <= 4; seed++)
            {
                var knobs = Knobs(wind, seed);
                var sea = StormSea.Build(knobs);
                var a = new float[SeaWaves.BankSize];
                var b = new float[SeaWaves.BankSize];
                StormSea.Energies(sea, knobs.Weather, knobs, a);
                StormSeaTrial.Energies(sea, knobs.Weather, knobs, b, SeaShape.Ours);
                all++;
                bool bits = true;
                for (int i = 0; i < a.Length; i++) bits &= BitConverter.SingleToInt32Bits(a[i]) == BitConverter.SingleToInt32Bits(b[i]);
                if (bits) same++;
            }
        t.AppendLine($"# The copied shape at Ours against the game's StormSea.Energies: {same} of {all} seas the same to the bit");
        t.AppendLine();
        t.AppendLine("# Ours | JONSWAP, seed 1 (buoys: 4 places, 30 min each)");
        t.AppendLine("wind | Hs m      | Q         | >30 deg       | fold (foam)   | crest run, wavelengths | waves m long | highest third m | highest/third | period s  | steepest H/L  | over 1.5 third | set waves | lull waves | set+lull");
        foreach (float wind in Winds)
        {
            var o = Numbers(Knobs(wind, 1), SeaShape.Ours);
            var j = Numbers(Knobs(wind, 1), SeaShape.Jonswap);
            t.AppendLine($"{wind,4:0.##} | {o.f.hs,4:0.00} {j.f.hs,4:0.00} | {o.f.q,4:0.00} {j.f.q,4:0.00} | {o.f.over30,5:P1} {j.f.over30,5:P1} | {o.f.foldShare,5:P1} {j.f.foldShare,5:P1} | {o.f.crestRun / o.f.waveLength,4:0.0} {j.f.crestRun / j.f.waveLength,4:0.0} | {o.f.waveLength,4:0} {j.f.waveLength,4:0} | {o.b.third,4:0.0} {j.b.third,4:0.0} | {o.b.mostOverThird,4:0.00} {j.b.mostOverThird,4:0.00} | {o.b.period,4:0.0} {j.b.period,4:0.0} | {o.b.steepest,5:0.000} {j.b.steepest,5:0.000} | {o.b.bigShare,5:P1} {j.b.bigShare,5:P1} | {o.b.setWaves,4:0.0} {j.b.setWaves,4:0.0} | {o.b.lullWaves,4:0.0} {j.b.lullWaves,4:0.0} | {o.b.groupWaves,4:0.0} {j.b.groupWaves,4:0.0}");
        }
        t.AppendLine();
        t.AppendLine($"# Means over seeds 1 to {Seeds}, Ours | JONSWAP");
        t.AppendLine("wind | fold (foam)   | >30 deg       | crest run, wavelengths | highest/third | set waves | lull waves | set+lull  | drawn energy: under 0.7 peak, 0.7-1.4, over 1.4");
        foreach (float wind in Winds)
        {
            double[] o = new double[7], j = new double[7];
            double[] eo = new double[3], ej = new double[3];
            for (int seed = 1; seed <= Seeds; seed++)
            {
                Add(o, eo, Numbers(Knobs(wind, seed), SeaShape.Ours));
                Add(j, ej, Numbers(Knobs(wind, seed), SeaShape.Jonswap));
            }
            for (int i = 0; i < 7; i++)
            {
                o[i] /= Seeds;
                j[i] /= Seeds;
            }
            t.AppendLine($"{wind,4:0.##} | {o[0],5:P1} {j[0],5:P1} | {o[1],5:P1} {j[1],5:P1} | {o[2],4:0.0} {j[2],4:0.0} | {o[3],4:0.00} {j[3],4:0.00} | {o[4],4:0.0} {j[4],4:0.0} | {o[5],4:0.0} {j[5],4:0.0} | {o[6],4:0.0} {j[6],4:0.0} | {Shares(eo)} | {Shares(ej)}");
        }
    }

    static string Shares(double[] e)
    {
        double s = e[0] + e[1] + e[2];
        return $"{e[0] / s,4:P0} {e[1] / s,4:P0} {e[2] / s,4:P0}";
    }

    struct Seen
    {
        public FieldLook f;
        public BuoyLook b;
        public double[] bands;
    }

    static void Add(double[] into, double[] energy, Seen s)
    {
        into[0] += s.f.foldShare;
        into[1] += s.f.over30;
        into[2] += s.f.crestRun / s.f.waveLength;
        into[3] += s.b.mostOverThird;
        into[4] += s.b.setWaves;
        into[5] += s.b.lullWaves;
        into[6] += s.b.groupWaves;
        for (int i = 0; i < 3; i++) energy[i] += s.bands[i];
    }

    static Seen Numbers(SeaKnobs knobs, SeaShape shape)
    {
        var sea = StormSeaTrial.Build(knobs, shape);
        float lp = StormSea.PeakLength(knobs);
        var bands = new double[3];
        int swell = knobs.swellHeight > 0.01f ? 3 : 0;
        for (int i = swell; i < sea.drawn; i++)
        {
            float x = 2f * Mathf.PI / sea.waves[i].k / lp, e = sea.waves[i].a * sea.waves[i].a;
            bands[x < 0.7f ? 0 : x <= 1.4f ? 1 : 2] += e;
        }
        return new Seen { f = Measure.Field(sea, Time, 512f, 1f), b = Measure.Buoy(sea, Time, 30f), bands = bands };
    }

    static void Pictured(StringBuilder t, string dir)
    {
        File.WriteAllText(Path.Combine(dir, "shapes.svg"), ShapesSvg());
        t.AppendLine();
        t.AppendLine("# Pictures: left the game's shape, right JONSWAP, the same seed, time and view");
        foreach (float wind in new[] { 3f, 4f, 5.05f })
        {
            var knobs = Knobs(wind, 1);
            var ours = StormSeaTrial.Build(knobs, SeaShape.Ours);
            var jons = StormSeaTrial.Build(knobs, SeaShape.Jonswap);
            var small = SmallSquare(wind, Time);
            double rough = CoxMunk(wind) - small.slopeVariance;
            foreach (var view in new[]
            {
                new SeaView { name = "deck", eyeUp = 4f, pitch = -11f, heading = 50f },
                new SeaView { name = "up30", eyeUp = 30f, pitch = -28f, heading = 50f },
            })
            {
                var a = Picture.Render(ours, Time, view, small, (float)rough, null, ours.SignificantHeight);
                var b = Picture.Render(jons, Time, view, small, (float)rough, null, jons.SignificantHeight);
                string name = $"wind{wind.ToString("0.##").Replace('.', '_')}-{view.name}.png";
                Picture.Png(Path.Combine(dir, name), Picture.Beside(a, b, view.width, view.height), view.width * 2 + 8, view.height);
                double diff = 0;
                for (int i = 0; i < a.Length; i++) diff += Math.Abs(Math.Pow(Math.Clamp(a[i], 0, 1), 1 / 2.2) - Math.Pow(Math.Clamp(b[i], 0, 1), 1 / 2.2));
                t.AppendLine($"{name}: mean difference {255 * diff / a.Length:0.0} grey levels");
            }
        }
    }

    static string ShapesSvg()
    {
        const int W = 640, H = 360, L = 60, R = 20, T = 20, B = 50;
        double lo = Math.Log(0.1), hi = Math.Log(3.0);
        double Px(double x) => L + (Math.Log(x) - lo) / (hi - lo) * (W - L - R);
        var areas = new double[2];
        int steps = 400;
        for (int s = 0; s < 2; s++)
            for (int i = 0; i < steps; i++)
            {
                double x = Math.Exp(lo + (hi - lo) * (i + 0.5) / steps);
                areas[s] += StormSeaTrial.Shape((SeaShape)s, (float)x, 0.09f) * (hi - lo) / steps;
            }
        double top = 0;
        for (int s = 0; s < 2; s++)
            for (int i = 0; i <= steps; i++)
                top = Math.Max(top, StormSeaTrial.Shape((SeaShape)s, (float)Math.Exp(lo + (hi - lo) * i / steps), 0.09f) / areas[s]);
        double Py(double e) => T + (1 - e / top) * (H - T - B);
        var sb = new StringBuilder();
        sb.Append($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{W}\" height=\"{H}\" font-family=\"sans-serif\" font-size=\"12\">\n");
        sb.Append($"<rect width=\"{W}\" height=\"{H}\" fill=\"#ffffff\"/>\n");
        foreach (double x in new[] { 0.1, 0.2, 0.5, 1.0, 2.0, 3.0 })
        {
            sb.Append($"<line x1=\"{Px(x):0.0}\" y1=\"{T}\" x2=\"{Px(x):0.0}\" y2=\"{H - B}\" stroke=\"#e4e4e4\"/>\n");
            sb.Append($"<text x=\"{Px(x):0.0}\" y=\"{H - B + 16}\" text-anchor=\"middle\" fill=\"#444\">{x:0.0}</text>\n");
        }
        sb.Append($"<line x1=\"{L}\" y1=\"{H - B}\" x2=\"{W - R}\" y2=\"{H - B}\" stroke=\"#888\"/>\n");
        sb.Append($"<text x=\"{(L + W - R) / 2}\" y=\"{H - 12}\" text-anchor=\"middle\" fill=\"#222\">a wave's length over the peak's (log)</text>\n");
        sb.Append($"<text transform=\"translate(18,{(T + H - B) / 2}) rotate(-90)\" text-anchor=\"middle\" fill=\"#222\">a bank wave's energy, same total</text>\n");
        string[] colours = { "#2a6fb0", "#d0702a" };
        string[] names = { "ours: x^2.2, bell 0.09 above", "JONSWAP, gamma 3.3" };
        for (int s = 0; s < 2; s++)
        {
            sb.Append($"<polyline fill=\"none\" stroke=\"{colours[s]}\" stroke-width=\"2\" points=\"");
            for (int i = 0; i <= steps; i++)
            {
                double x = Math.Exp(lo + (hi - lo) * i / steps);
                sb.Append($"{Px(x):0.0},{Py(StormSeaTrial.Shape((SeaShape)s, (float)x, 0.09f) / areas[s]):0.0} ");
            }
            sb.Append("\"/>\n");
            sb.Append($"<line x1=\"{L + 20}\" y1=\"{T + 14 + 18 * s}\" x2=\"{L + 44}\" y2=\"{T + 14 + 18 * s}\" stroke=\"{colours[s]}\" stroke-width=\"2\"/>\n");
            sb.Append($"<text x=\"{L + 50}\" y=\"{T + 18 + 18 * s}\" fill=\"#222\">{names[s]}</text>\n");
        }
        sb.Append("</svg>\n");
        return sb.ToString();
    }

    static double CoxMunk(float wind) => 0.003 + 0.00512 * Knobs(wind, 1).Weather.WindSpeed;

    static Square SmallSquare(float wind, double time)
    {
        const float shortest = 3.5f, size = 37f;
        const int n = 256;
        double low = 2 * Math.PI / shortest, high = Math.PI * n / (2.0 * size), dk = 2 * Math.PI / size;
        double octaves = Math.Log((Math.PI * n / (2.0 * 1.45)) / low, 2);
        var sq = Square.Make(size, n, (kx, kz) =>
        {
            double k = Math.Sqrt(kx * kx + kz * kz);
            if (k < low || k >= high) return 0;
            double along = kx / k;
            double spread = (0.15 + 0.85 * along * along * (along > 0 ? 1 : 0.1)) / 0.38375;
            double g = Math.Clamp((k - low) / (0.6 * low), 0, 1);
            return Math.Sqrt(spread * g * g * (3 - 2 * g)) / (k * k) * dk;
        }, 0f, time, 1, 7000);
        sq.Scale((float)Math.Sqrt(0.85 * CoxMunk(wind) * Math.Log(high / low, 2) / octaves / sq.slopeVariance));
        return sq;
    }
}
