// Experiment #1104's console program: a 6 m timber log adrift on the core's open sea, held at its middle as Flotsam is now beside sampled at three points, its pitch against the sea's slope under it, its drift against the water's orbit, the cost of ten, a tow behind a boat, and the side-on pictures.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

public static class Program
{
    const int Seed = 1104;
    const float Dt = CoreBody.PhysicsStep, Settle = 10f, Watched = 60f;
    const float Mass = 240f, Radius = 0.3f, Length = 6f;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    sealed class Case
    {
        public string name, key;
        public SeaWeather weather;
        public float yaw;
    }

    sealed class Track
    {
        public readonly List<float> t = new List<float>(), pitch = new List<float>(), slope = new List<float>(), heave = new List<float>(), sea = new List<float>(), along = new List<float>(), flow = new List<float>();
        public readonly List<(float t, Vector3 c, Vector3 f)> frames = new List<(float, Vector3, Vector3)>();
    }

    public static void Main(string[] args)
    {
        string outDir = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(outDir);
        var cases = new[]
        {
            new Case { name = "a 1.5 m swell, 60 m long, the log lying along its travel", key = "swell", weather = new SeaWeather { windStrength = 0f, swellHeight = 1.5f, swellLength = 60f, swellToward = new Vector2(1f, 0f) }, yaw = 90f },
            new Case { name = "the 1.5 m swell under a strong wind's sea (level 3), the log turned " + Turned().ToString("0", Inv) + " degrees off the swell", key = "windsea", weather = new SeaWeather { windStrength = 3f, swellHeight = 1.5f, swellLength = 60f, swellToward = new Vector2(1f, 0f), windToward = new Vector2(Mathf.Cos(0.5f), Mathf.Sin(0.5f)) }, yaw = 90f - Turned() },
        };
        var report = new StringBuilder();
        foreach (var c in cases)
        {
            var sea = SeaOf(c.weather);
            var held = Run(sea, c, false);
            sea = SeaOf(c.weather);
            var sampled = Run(sea, c, true);
            report.AppendLine("## " + c.name);
            report.AppendLine(Line("held at its middle (now)", held));
            report.AppendLine(Line("sampled at three points (trial)", sampled));
            report.AppendLine(string.Format(Inv, "sea slope along the log: rms {0:0.00} deg, most {1:0.00} deg; sea height rms {2:0.00} m", Rms(held.slope), Most(held.slope), Rms(held.sea)));
            report.AppendLine();
            File.WriteAllText(Path.Combine(outDir, c.key + "-film.svg"), Film(SeaOf(c.weather), held, sampled, c));
            File.WriteAllText(Path.Combine(outDir, c.key + "-pitch.svg"), Plot(held, sampled));
        }
        report.AppendLine("## Cost, ten logs afloat");
        report.AppendLine(Cost(cases[1].weather));
        report.AppendLine();
        report.AppendLine("## Towed astern");
        var (heldTow, sampledTow, svg) = Towed(cases[0].weather);
        report.AppendLine(heldTow);
        report.AppendLine(sampledTow);
        File.WriteAllText(Path.Combine(outDir, "tow.svg"), svg);
        File.WriteAllText(Path.Combine(outDir, "numbers.md"), report.ToString());
        System.Console.Write(report.ToString());
    }

    static float Turned() => 20f + 40f * Seeded.Unit(Seed, 1);

    static OpenSea SeaOf(SeaWeather w)
    {
        var waves = new SeaWaves();
        waves.Build(Seed, w);
        return new OpenSea(waves);
    }

    static FlotsamTrial Log(OpenSea sea, bool sampled, float yaw, Vector3 at)
    {
        sea.waves.Advance(0.0);
        sea.now = 0.0;
        at.y = sea.HeightAt(at);
        return new FlotsamTrial(sampled, Mass, Radius, Length, at, Quaternion.Euler(0f, yaw, 0f));
    }

    static Track Run(OpenSea sea, Case c, bool sampled)
    {
        var log = Log(sea, sampled, c.yaw, Vector3.zero);
        var track = new Track();
        int steps = Mathf.RoundToInt((Settle + Watched) / Dt);
        double time = 0.0;
        for (int s = 0; s < steps; s++)
        {
            sea.waves.Advance(time);
            sea.now = time;
            log.Step(sea);
            log.body.Integrate(Dt);
            time += Dt;
            if (time < Settle) continue;
            sea.waves.Advance(time);
            var f = log.body.Forward;
            var c0 = log.body.WorldCenterOfMass;
            var a = new Vector3(f.x, 0f, f.z).normalized;
            float slope = (sea.HeightAt(c0 + a * (Length * 0.5f)) - sea.HeightAt(c0 - a * (Length * 0.5f))) / Length;
            var (h, v) = sea.waves.Sample(new Vector2(c0.x, c0.z));
            track.t.Add((float)time);
            track.pitch.Add(Mathf.Asin(Mathf.Clamp(f.y, -1f, 1f)) * Mathf.Rad2Deg);
            track.slope.Add(Mathf.Atan(slope) * Mathf.Rad2Deg);
            track.heave.Add(c0.y);
            track.sea.Add(h);
            track.along.Add(log.body.velocity.x);
            track.flow.Add(v.x);
            if (s % 8 == 0) track.frames.Add(((float)time, c0, f));
        }
        return track;
    }

    static string Line(string who, Track k) => string.Format(Inv,
        "{0}: pitch rms {1:0.00} deg; pitch against the slope under it r = {2:0.00}, left over rms {3:0.00} deg; heave against the sea r = {4:0.00}; along-swell speed rms {5:0.00} m/s against the water's {6:0.00} m/s, r = {7:0.00}; net drift {8:0.00} m in {9:0} s",
        who, Rms(k.pitch), Correlation(k.pitch, k.slope), RmsDiff(k.pitch, k.slope), Correlation(k.heave, k.sea), Rms(k.along), Rms(k.flow), Correlation(k.along, k.flow), k.frames[k.frames.Count - 1].c.x - k.frames[0].c.x, Watched);

    static string Cost(SeaWeather w)
    {
        var lines = new StringBuilder();
        double Spent(bool sampled, bool stepped)
        {
            var sea = SeaOf(w);
            var logs = new List<FlotsamTrial>();
            for (int i = 0; i < 10; i++) logs.Add(Log(sea, sampled, 360f * Seeded.Unit(Seed, 10 + i), new Vector3(30f * Seeded.Short(Seed, 20 + i), 0f, 30f * Seeded.Short(Seed, 40 + i))));
            var self = System.Diagnostics.Process.GetCurrentProcess();
            var before = self.TotalProcessorTime;
            double time = 0.0;
            for (int s = 0; s < CostSteps; s++)
            {
                sea.waves.Advance(time);
                sea.now = time;
                if (stepped) foreach (var l in logs) l.Step(sea);
                foreach (var l in logs) l.body.Integrate(Dt);
                time += Dt;
            }
            self.Refresh();
            return (self.TotalProcessorTime - before).TotalMilliseconds * 1000.0 / CostSteps;
        }
        for (int round = 0; round < 2; round++)
        {
            double bare = Spent(false, false), held = Spent(false, true) - bare, sampled = Spent(true, true) - bare;
            foreach (var (who, us) in new[] { ("held", held), ("sampled", sampled) })
                lines.AppendLine(string.Format(Inv, "{0}: {1:0.0} us a step for ten logs ({2:0.00} us a log), {3:0.000} ms a second of play at 80 steps a second", who, us, us / 10.0, us * 80.0 / 1000.0));
        }
        return lines.ToString().TrimEnd();
    }

    const int CostSteps = 40000;

    static (string, string, string) Towed(SeaWeather w)
    {
        var results = new List<(string, List<float>)>();
        foreach (bool sampled in new[] { false, true })
        {
            var sea = SeaOf(w);
            float speed = 1.5f;
            var stern = new Vector3(0f, 0f, 0f);
            var log = Log(sea, sampled, 90f, new Vector3(-(Haul.TowLine + Length * 0.5f), 0f, 0f));
            var pulls = new List<float>();
            double time = 0.0;
            int steps = Mathf.RoundToInt((Settle + Watched) / Dt);
            for (int s = 0; s < steps; s++)
            {
                sea.waves.Advance(time);
                sea.now = time;
                stern.x = speed * (float)time;
                stern.y = sea.HeightAt(stern) + 0.3f;
                var sternVelocity = new Vector3(speed, 0f, 0f);
                var tied = log.body.TransformPoint(new Vector3(0f, 0f, 0.5f * Length));
                var to = stern - tied;
                float apart = to.magnitude;
                var dir = to / apart;
                float opening = Vector3.Dot(sternVelocity - log.body.GetPointVelocity(tied), dir);
                float pull = Haul.LinePull(apart, opening);
                if (pull > 0f) log.body.AddForceAtPosition(dir * pull, tied);
                log.Step(sea);
                log.body.Integrate(Dt);
                time += Dt;
                if (time >= Settle) pulls.Add(pull);
            }
            results.Add((sampled ? "sampled" : "held", pulls));
        }
        string Said((string who, List<float> p) r)
        {
            float mean = Mean(r.p), rms = 0f, slack = 0f;
            foreach (var x in r.p) { rms += (x - mean) * (x - mean); if (x <= 0f) slack++; }
            return string.Format(Inv, "{0}: the pull on the stern {1:0} N on the mean, its swing (sd) {2:0} N, most {3:0} N, slack {4:0}% of the time", r.who, mean, Mathf.Sqrt(rms / r.p.Count), Most(r.p), 100f * slack / r.p.Count);
        }
        return (Said(results[0]), Said(results[1]), TowPlot(results[0].Item2, results[1].Item2));
    }

    static float Mean(List<float> a)
    {
        double s = 0;
        foreach (var x in a) s += x;
        return (float)(s / a.Count);
    }

    static float Rms(List<float> a)
    {
        float m = Mean(a);
        double s = 0;
        foreach (var x in a) s += (x - m) * (x - m);
        return (float)System.Math.Sqrt(s / a.Count);
    }

    static float Most(List<float> a)
    {
        float m = 0f;
        foreach (var x in a) m = Mathf.Max(m, Mathf.Abs(x));
        return m;
    }

    static float RmsDiff(List<float> a, List<float> b)
    {
        double s = 0;
        for (int i = 0; i < a.Count; i++) s += (a[i] - b[i]) * (a[i] - b[i]);
        return (float)System.Math.Sqrt(s / a.Count);
    }

    static float Correlation(List<float> a, List<float> b)
    {
        float ma = Mean(a), mb = Mean(b);
        double sab = 0, saa = 0, sbb = 0;
        for (int i = 0; i < a.Count; i++)
        {
            sab += (a[i] - ma) * (b[i] - mb);
            saa += (a[i] - ma) * (a[i] - ma);
            sbb += (b[i] - mb) * (b[i] - mb);
        }
        return saa > 1e-12 && sbb > 1e-12 ? (float)(sab / System.Math.Sqrt(saa * sbb)) : 0f;
    }

    static string F(float x) => x.ToString("0.##", Inv);

    static string Film(OpenSea sea, Track held, Track sampled, Case c)
    {
        const int frames = 8, w = 300, h = 150;
        const float scale = 20f, span = 15f;
        var svg = new StringBuilder();
        int width = 2 * w + 40, height = frames * (h + 10) + 50;
        svg.AppendLine($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{width}\" height=\"{height}\" font-family=\"sans-serif\" font-size=\"12\">");
        svg.AppendLine($"<rect width=\"{width}\" height=\"{height}\" fill=\"#f6f3ea\"/>");
        svg.AppendLine("<text x=\"20\" y=\"20\">held at its middle (now)</text>");
        svg.AppendLine($"<text x=\"{w + 30}\" y=\"20\">sampled at three points (trial)</text>");
        svg.AppendLine($"<text x=\"20\" y=\"36\" fill=\"#666\">side on, the swell running left to right, one frame every 0.8 s, no vertical stretch; 1 m = {F(scale)} px</text>");
        float t0 = held.frames[0].t + 20f;
        for (int k = 0; k < frames; k++)
        {
            float t = t0 + 0.8f * k;
            int top = 50 + k * (h + 10);
            for (int col = 0; col < 2; col++)
            {
                var tr = col == 0 ? held : sampled;
                var fr = Nearest(tr, t);
                int left = 20 + col * (w + 10);
                svg.AppendLine($"<rect x=\"{left}\" y=\"{top}\" width=\"{w}\" height=\"{h}\" fill=\"#dfe9ef\"/>");
                sea.waves.Advance(fr.t);
                sea.now = fr.t;
                var line = new StringBuilder();
                var a = new Vector3(fr.f.x, 0f, fr.f.z).normalized;
                for (int i = 0; i <= 60; i++)
                {
                    float s = -span * 0.5f + span * i / 60f;
                    var p = fr.c + a * s;
                    float y = sea.HeightAt(new Vector3(p.x, 0f, p.z)) - fr.c.y;
                    line.Append(string.Format(Inv, "{0:0.0},{1:0.0} ", left + w * 0.5f + s * scale, top + h * 0.5f - y * scale));
                }
                line.Append(string.Format(Inv, "{0},{1} {2},{1}", left + w, top + h, left));
                svg.AppendLine($"<polygon points=\"{line}\" fill=\"#3d6f8e\" opacity=\"0.85\"/>");
                float along = Mathf.Sqrt(fr.f.x * fr.f.x + fr.f.z * fr.f.z) * Length * 0.5f, up = fr.f.y * Length * 0.5f;
                svg.AppendLine(string.Format(Inv, "<line x1=\"{0:0.0}\" y1=\"{1:0.0}\" x2=\"{2:0.0}\" y2=\"{3:0.0}\" stroke=\"#7a4a22\" stroke-width=\"{4:0.0}\" stroke-linecap=\"round\"/>",
                    left + w * 0.5f - along * scale, top + h * 0.5f + up * scale, left + w * 0.5f + along * scale, top + h * 0.5f - up * scale, 2f * Radius * scale));
                svg.AppendLine(string.Format(Inv, "<text x=\"{0}\" y=\"{1}\" fill=\"#222\">{2:0.0} s, pitch {3:0.0} deg, slope {4:0.0} deg</text>", left + 6, top + 14, fr.t, Mathf.Asin(fr.f.y) * Mathf.Rad2Deg, SlopeAt(tr, fr.t)));
            }
        }
        svg.AppendLine("</svg>");
        return svg.ToString();
    }

    static (float t, Vector3 c, Vector3 f) Nearest(Track tr, float t)
    {
        var best = tr.frames[0];
        foreach (var f in tr.frames)
            if (Mathf.Abs(f.t - t) < Mathf.Abs(best.t - t)) best = f;
        return best;
    }

    static float SlopeAt(Track tr, float t)
    {
        int best = 0;
        for (int i = 0; i < tr.t.Count; i++)
            if (Mathf.Abs(tr.t[i] - t) < Mathf.Abs(tr.t[best] - t)) best = i;
        return tr.slope[best];
    }

    static string Plot(Track held, Track sampled)
    {
        const int w = 900, h = 260, left = 50, top = 30;
        float from = held.t[0], to = from + 30f, most = Mathf.Max(Most(held.slope), Mathf.Max(Most(sampled.pitch), Most(held.pitch))) * 1.15f + 0.1f;
        var svg = new StringBuilder();
        svg.AppendLine($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{w + left + 20}\" height=\"{h + top + 40}\" font-family=\"sans-serif\" font-size=\"12\">");
        svg.AppendLine($"<rect width=\"{w + left + 20}\" height=\"{h + top + 40}\" fill=\"#fff\"/>");
        svg.AppendLine($"<line x1=\"{left}\" y1=\"{top + h / 2}\" x2=\"{left + w}\" y2=\"{top + h / 2}\" stroke=\"#bbb\"/>");
        svg.AppendLine(string.Format(Inv, "<text x=\"4\" y=\"{0}\">{1:0.0} deg</text><text x=\"4\" y=\"{2}\">-{1:0.0}</text>", top + 4, most, top + h));
        svg.AppendLine($"<text x=\"{left}\" y=\"{top + h + 30}\">30 s after settling; blue: the sea's slope along the log; brown: the sampled log's pitch; grey: the held log's pitch</text>");
        void Series(Track tr, List<float> ys, string colour, float width)
        {
            var pts = new StringBuilder();
            for (int i = 0; i < tr.t.Count; i += 4)
            {
                if (tr.t[i] > to) break;
                pts.Append(string.Format(Inv, "{0:0.0},{1:0.0} ", left + (tr.t[i] - from) / (to - from) * w, top + h * 0.5f - ys[i] / most * h * 0.5f));
            }
            svg.AppendLine($"<polyline points=\"{pts}\" fill=\"none\" stroke=\"{colour}\" stroke-width=\"{F(width)}\"/>");
        }
        Series(held, held.slope, "#3d6f8e", 3f);
        Series(held, held.pitch, "#888", 2f);
        Series(sampled, sampled.pitch, "#7a4a22", 2f);
        svg.AppendLine("</svg>");
        return svg.ToString();
    }

    static string TowPlot(List<float> held, List<float> sampled)
    {
        const int w = 900, h = 220, left = 60, top = 20;
        int n = Mathf.Min(held.Count, Mathf.RoundToInt(30f / Dt));
        float most = Mathf.Max(Most(held), Most(sampled)) * 1.1f + 1f;
        var svg = new StringBuilder();
        svg.AppendLine($"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"{w + left + 20}\" height=\"{h + top + 40}\" font-family=\"sans-serif\" font-size=\"12\">");
        svg.AppendLine($"<rect width=\"{w + left + 20}\" height=\"{h + top + 40}\" fill=\"#fff\"/>");
        svg.AppendLine(string.Format(Inv, "<text x=\"4\" y=\"{0}\">{1:0} N</text><text x=\"4\" y=\"{2}\">0</text>", top + 4, most, top + h));
        svg.AppendLine($"<text x=\"{left}\" y=\"{top + h + 30}\">the tow line's pull, 30 s, the boat at 1.5 m/s down the swell; grey: held log; brown: sampled log</text>");
        void Series(List<float> ys, string colour)
        {
            var pts = new StringBuilder();
            for (int i = 0; i < n; i += 2) pts.Append(string.Format(Inv, "{0:0.0},{1:0.0} ", left + (float)i / n * w, top + h - ys[i] / most * h));
            svg.AppendLine($"<polyline points=\"{pts}\" fill=\"none\" stroke=\"{colour}\" stroke-width=\"1.5\"/>");
        }
        Series(held, "#888");
        Series(sampled, "#7a4a22");
        svg.AppendLine("</svg>");
        return svg.ToString();
    }
}
