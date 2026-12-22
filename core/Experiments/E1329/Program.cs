// #1329: the log raft's righting lever from upright to upside down in still water (nobody aboard, one and two kneeling on her middle, two on her high side; her beam 2.4, 3 and 3.5 m with the logs' weight added), the ship's beside it; and the raft adrift beam-on in the scripted run's forced storm (#1350) from its twelve starts with each beam and crew, the crest and its breaking at her weather edge logged as she flips over.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class Program
{
    const int Seed = QuickRun.Seed;
    const float Dt = CoreBody.PhysicsStep, RaftFor = 300f, Over = 90f, KeptWatching = 30f, EdgeIn = 0.3f, TwoApart = 0.5f;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly Vector3 StormAt = new Vector3(2600f, 0f, -2600f);
    static readonly float[] Beams = { 2.4f, 3f, 3.5f };

    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller => false;
        public float Steer => 0f;
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High { get; set; } = BoatWeight.CrewHigh;
    }

    enum Aboard { Nobody, OneMiddle, TwoMiddle, OneHigh, TwoHigh }

    static readonly Aboard[] Crews = { Aboard.Nobody, Aboard.OneMiddle, Aboard.TwoMiddle, Aboard.OneHigh, Aboard.TwoHigh };

    static int Count(Aboard a) => a == Aboard.Nobody ? 0 : a == Aboard.OneMiddle || a == Aboard.OneHigh ? 1 : 2;

    static bool OnEdge(Aboard a) => a == Aboard.OneHigh || a == Aboard.TwoHigh;

    static string Said(Aboard a, bool storm) => a switch
    {
        Aboard.Nobody => "nobody aboard",
        Aboard.OneMiddle => "one on her middle",
        Aboard.TwoMiddle => "two on her middle",
        Aboard.OneHigh => storm ? "one on her weather side" : "one on her high side",
        _ => storm ? "two on her weather side" : "two on her high side",
    };

    static BoatDesign Raft(float beam)
    {
        var d = BoatDesign.Raft;
        if (Mathf.Abs(beam - d.beam) < 1e-4f) return d;
        d.mass *= beam / d.beam;
        d.beam = beam;
        return BoatDesign.Finned(d);
    }

    static void Man(CoreBoat boat, Aboard a, float side)
    {
        int n = Count(a);
        float x = OnEdge(a) ? side * (boat.design.beam * 0.5f - EdgeIn) : 0f;
        for (int i = 0; i < n; i++) boat.crew.Add(new Hand { Place = new Vector3(x, 0f, n == 1 ? 0f : (i == 0 ? -TwoApart : TwoApart)) });
    }

    static OpenSea Still() => new OpenSea(new SeaWaves());

    static float Lever(CoreBoat boat, OpenSea still, float heel)
    {
        var b = new CoreBody { mass = boat.body.mass, centerOfMass = boat.body.centerOfMass, inertiaTensor = boat.body.inertiaTensor, rotation = Quaternion.Euler(0f, 0f, heel) };
        float weight = b.mass * HullWater.Gravity, lo = -20f, hi = 20f;
        for (int i = 0; i < 60; i++)
        {
            float mid = (lo + hi) * 0.5f;
            b.position = new Vector3(0f, mid, 0f);
            boat.water.Step(b, still, true, Dt);
            if (boat.water.ForceByKind[(int)HullWater.Kind.Held].y > weight) lo = mid;
            else hi = mid;
        }
        b.position = new Vector3(0f, (lo + hi) * 0.5f, 0f);
        boat.water.Step(b, still, true, Dt);
        return -boat.water.TorqueByKind[0].z / weight;
    }

    sealed class Curve
    {
        public string name;
        public float[] lever;
        public float mass, most, mostAt, gone, holdsOver, holdsOverAt, stiff, stiffOver;
    }

    static Curve CurveOf(string name, BoatDesign d, Aboard a)
    {
        var still = Still();
        var boat = new CoreBoat(d, still, Vector3.zero);
        Man(boat, a, 1f);
        boat.Weigh();
        var c = new Curve { name = name, lever = new float[181], mass = boat.body.mass, gone = 180f };
        for (int h = 0; h <= 180; h++) c.lever[h] = Lever(boat, still, h);
        for (int h = 1; h <= 180; h++)
        {
            if (c.lever[h] > c.most) { c.most = c.lever[h]; c.mostAt = h; }
            if (c.gone >= 180f && h < 180 && c.lever[h] <= 0f) c.gone = h - 1 + c.lever[h - 1] / (c.lever[h - 1] - c.lever[h]);
            if (-c.lever[h] > c.holdsOver) { c.holdsOver = -c.lever[h]; c.holdsOverAt = h; }
        }
        c.stiff = (c.lever[2] - c.lever[0]) / (2f * Mathf.Deg2Rad);
        c.stiffOver = (c.lever[178] - c.lever[180]) / (2f * Mathf.Deg2Rad);
        return c;
    }

    static float Tipped(CoreBody b)
    {
        var down = b.InverseTransformDirection(Vector3.down);
        float a = Mathf.Asin(Mathf.Clamp01(new Vector2(down.x, down.z).magnitude)) * Mathf.Rad2Deg;
        return down.y > 0f ? 180f - a : a;
    }

    static SeaWeather Storm(bool now)
    {
        QuickRun.SwellSaid(out var w);
        w.windToward = new Vector2(-0.6f, -0.8f);
        if (now) return ForcedStorm.Over(w);
        w.windStrength = 5.4f;
        w.gusts = 1f;
        w.swellHeight = 6f;
        w.swellLength = 260f;
        w.swellToward = w.windToward;
        return w;
    }

    static OpenSea SeaOf(SeaWeather w)
    {
        var waves = new SeaWaves();
        waves.Build(Seed, w);
        return new OpenSea(waves) { strength = w.windStrength };
    }

    sealed class Fate
    {
        public bool over, stayed, weatherUp;
        public float when, edge, lee, slope, breaking, mostBreakingBefore, mostEdgeBefore, heelBefore, mostHeel, mostEdge, mostBreaking;
    }

    static Fate Adrift(SeaWeather w, float beam, Aboard aboard, double start, bool sloped)
    {
        var sea = SeaOf(w);
        sea.waves.Advance(start);
        var wind = new Vector3(w.windToward.x, 0f, w.windToward.y).normalized;
        var boat = new CoreBoat(Raft(beam), sea, StormAt, Mathf.Atan2(wind.x, wind.z) * Mathf.Rad2Deg + 90f);
        Man(boat, aboard, Vector3.Dot(boat.body.Right, wind) > 0f ? -1f : 1f);
        boat.time = start;
        boat.LayOnSea();
        if (sloped) LayAlong(boat, sea);
        boat.wind = w.Wind;
        int ring = HullPlan.HalfSection * 2 + 1, stations = HullPlan.Stations + 1, mid = HullPlan.Stations / 2;
        int second = Mathf.RoundToInt(1f / Dt), three = 3 * second;
        var heels = new float[second];
        var edges = new float[three];
        var breaks = new float[three];
        var f = new Fate();
        float overAt = -1f;
        int n = 0;
        for (float t = 0f; t < RaftFor || overAt >= 0f && t < overAt + KeptWatching; t += Dt, n++)
        {
            if (overAt < 0f && t >= RaftFor) break;
            boat.Tick(Dt);
            float heel = Tipped(boat.body);
            bool starboardWeather = boat.body.InverseTransformDirection(wind).x < 0f;
            int weatherAt = starboardWeather ? ring - 1 : 0, leeAt = ring - 1 - weatherAt;
            float edge = 0f, lee = 0f, breaking = 0f;
            for (int s = 0; s < stations; s++)
            {
                int wv = s * ring + weatherAt, lv = s * ring + leeAt;
                edge += boat.water.DepthOf(wv) + boat.water.CornerOf(wv).y;
                lee += boat.water.DepthOf(lv) + boat.water.CornerOf(lv).y;
                breaking = Mathf.Max(breaking, boat.water.BreakingOf(wv));
            }
            edge /= stations;
            lee /= stations;
            if (overAt >= 0f)
            {
                f.stayed = heel > Over;
                continue;
            }
            f.mostHeel = Mathf.Max(f.mostHeel, heel);
            f.mostEdge = Mathf.Max(f.mostEdge, edge);
            f.mostBreaking = Mathf.Max(f.mostBreaking, breaking);
            if (heel > Over)
            {
                var wc = boat.water.CornerOf(mid * ring + weatherAt);
                var lc = boat.water.CornerOf(mid * ring + leeAt);
                float apart = new Vector2(wc.x - lc.x, wc.z - lc.z).magnitude;
                f.over = true;
                f.when = t;
                f.edge = edge;
                f.lee = lee;
                f.slope = Mathf.Atan2(edge - lee, Mathf.Max(apart, 0.05f)) * Mathf.Rad2Deg;
                f.breaking = breaking;
                f.heelBefore = heels[n % second];
                f.mostEdgeBefore = Mathf.Max(edge, edges.Max());
                f.mostBreakingBefore = Mathf.Max(breaking, breaks.Max());
                float weatherSide = starboardWeather ? 1f : -1f;
                f.weatherUp = boat.body.Right.y * weatherSide > 0f;
                f.stayed = true;
                overAt = t;
            }
            heels[n % second] = heel;
            edges[n % three] = edge;
            breaks[n % three] = breaking;
        }
        return f;
    }

    static void LayAlong(CoreBoat boat, OpenSea sea)
    {
        var b = boat.body;
        var at = b.position;
        Vector3 ahead = b.Forward * boat.design.length, beside = b.Right * boat.design.beam;
        var along = ahead + Vector3.up * (sea.HeightAt(at + ahead * 0.5f) - sea.HeightAt(at - ahead * 0.5f));
        var across = beside + Vector3.up * (sea.HeightAt(at + beside * 0.5f) - sea.HeightAt(at - beside * 0.5f));
        b.rotation = Quaternion.LookRotation(along, Vector3.Cross(along, across));
        var places = new[] { at };
        var height = new float[1];
        var flow = new Vector3[1];
        sea.SampleMany(places, 1, height, flow);
        b.velocity = flow[0];
    }

    static string Written(int j, Fate f) => string.Join(" ", new[] { j.ToString(Inv), f.over ? "1" : "0", f.stayed ? "1" : "0", f.weatherUp ? "1" : "0" }
        .Concat(new[] { f.when, f.edge, f.lee, f.slope, f.breaking, f.mostBreakingBefore, f.mostEdgeBefore, f.heelBefore, f.mostHeel, f.mostEdge, f.mostBreaking }.Select(x => x.ToString("R", Inv))).Concat(new[] { "." }));

    static Fate Read(string[] p)
    {
        float F(int i) => float.Parse(p[i], Inv);
        return new Fate
        {
            over = p[1] == "1", stayed = p[2] == "1", weatherUp = p[3] == "1",
            when = F(4), edge = F(5), lee = F(6), slope = F(7), breaking = F(8), mostBreakingBefore = F(9), mostEdgeBefore = F(10), heelBefore = F(11), mostHeel = F(12), mostEdge = F(13), mostBreaking = F(14),
        };
    }

    static string Clock(float t) => string.Format(Inv, "{0}:{1:00}", (int)(t / 60f), (int)t % 60);

    static readonly (byte, byte, byte)[] Colours =
    {
        (0, 114, 178), (213, 94, 0), (0, 158, 115), (204, 121, 167), (86, 86, 86),
    };

    static void Levers(string dir, StringBuilder o)
    {
        var raft = new List<Curve>();
        foreach (var a in new[] { Aboard.Nobody, Aboard.OneMiddle, Aboard.TwoMiddle, Aboard.TwoHigh })
            raft.Add(CurveOf("2.4 m " + Said(a, false), Raft(2.4f), a));
        var wider = new List<Curve>();
        foreach (float beam in new[] { 3f, 3.5f })
            foreach (var a in new[] { Aboard.Nobody, Aboard.TwoMiddle, Aboard.TwoHigh })
                wider.Add(CurveOf(string.Format(Inv, "{0:0.0} m ", beam) + Said(a, false), Raft(beam), a));
        var ship = CurveOf("the ship, nobody aboard", BoatDesign.Ship, Aboard.Nobody);

        o.AppendLine("## The righting lever in still water");
        o.AppendLine();
        o.AppendLine("| raft | mass with crew (kg) | stiffness upright (m a radian) | greatest lever (m) | at (deg) | lever vanishes at (deg) | greatest lever holding her over (m) | at (deg) | stiffness upside down (m a radian) |");
        o.AppendLine("|---|---|---|---|---|---|---|---|---|");
        foreach (var c in raft.Concat(wider).Append(ship))
            o.AppendLine(string.Format(Inv, "| {0} | {1:0} | {2:0.00} | {3:0.000} | {4:0} | {5:0.0} | {6:0.000} | {7:0} | {8:0.00} |", c.name, c.mass, c.stiff, c.most, c.mostAt, c.gone, c.holdsOver, c.holdsOverAt, c.stiffOver));
        o.AppendLine();
        o.AppendLine("Every 5 degrees (m; above 0 rights her, below 0 turns her on over):");
        o.AppendLine();
        var all = raft.Concat(wider).Append(ship).ToList();
        o.AppendLine("| heel (deg) | " + string.Join(" | ", all.Select(c => c.name)) + " |");
        o.AppendLine("|---|" + string.Concat(all.Select(_ => "---|")));
        for (int h = 0; h <= 180; h += 5)
            o.AppendLine(string.Format(Inv, "| {0} | ", h) + string.Join(" | ", all.Select(c => c.lever[h].ToString("0.000", Inv))) + " |");
        o.AppendLine();

        float top = Mathf.Ceil(Mathf.Max(all.Max(c => c.lever.Max()), 0.1f) * 5f) / 5f;
        float bottom = -Mathf.Ceil(Mathf.Max(all.Max(c => -c.lever.Min()), 0.1f) * 5f) / 5f;
        float raftTop = Mathf.Ceil(raft.Concat(wider).Max(c => c.lever.Max()) * 10f) / 10f;
        float raftBottom = -Mathf.Ceil(raft.Concat(wider).Max(c => -c.lever.Min()) * 10f) / 10f;
        var png = new Png(1640, 700);
        Plot.Blank(png);
        var left = new Plot(png, 90, 90, 640, 460, 0f, 180f, raftBottom, raftTop);
        left.Frame("THE 2.4 M RAFT BY HER CREW", "HEEL (DEG)", "LEVER (M)", 30f, 0.1f);
        var leftCurves = raft.Select((c, i) => new Plot.Curve(c.name.ToUpperInvariant(), Points(c), Colours[i], 3)).ToList();
        foreach (var c in leftCurves) left.Draw(c);
        foreach (var (c, i) in raft.Select((c, i) => (c, i))) left.Mark(c.gone, 0f, Colours[i].Item1, Colours[i].Item2, Colours[i].Item3);
        left.Key(leftCurves, 100, 600);
        var right = new Plot(png, 900, 90, 640, 460, 0f, 180f, raftBottom, raftTop);
        right.Frame("WIDER: 2.4 3 AND 3.5 M", "HEEL (DEG)", "LEVER (M)", 30f, 0.1f);
        var beamCurves = new List<Plot.Curve>();
        var byBeam = new[] { raft[0], raft[2], raft[3] }.Concat(wider).ToList();
        for (int i = 0; i < byBeam.Count; i++)
        {
            var col = Colours[i / 3];
            int thick = i % 3 == 0 ? 4 : i % 3 == 1 ? 2 : 1;
            beamCurves.Add(new Plot.Curve(byBeam[i].name.ToUpperInvariant(), Points(byBeam[i]), col, thick));
        }
        foreach (var c in beamCurves) right.Draw(c);
        right.Key(beamCurves.Where((_, i) => i % 3 != 2).ToList(), 910, 600);
        right.Key(beamCurves.Where((_, i) => i % 3 == 2).ToList(), 1290, 600);
        png.Save(Path.Combine(dir, "levers.png"));

        var sp = new Png(900, 640);
        Plot.Blank(sp);
        var both = new Plot(sp, 90, 90, 700, 440, 0f, 180f, bottom, top);
        both.Frame("THE RAFT BESIDE THE SHIP", "HEEL (DEG)", "LEVER (M)", 30f, 0.2f);
        var shipCurves = new List<Plot.Curve>
        {
            new Plot.Curve(raft[0].name.ToUpperInvariant(), Points(raft[0]), Colours[0], 3),
            new Plot.Curve(wider[3].name.ToUpperInvariant(), Points(wider[3]), Colours[2], 3),
            new Plot.Curve(ship.name.ToUpperInvariant(), Points(ship), Colours[4], 3),
        };
        foreach (var c in shipCurves) both.Draw(c);
        both.Key(shipCurves, 100, 570);
        sp.Save(Path.Combine(dir, "raft-and-ship.png"));
    }

    static List<Vector2> Points(Curve c) => Enumerable.Range(0, 181).Select(h => new Vector2(h, c.lever[h])).ToList();

    static void Storms(string dir, StringBuilder o, bool sloped, bool now)
    {
        var w = Storm(now);
        var starts = Enumerable.Range(0, 12).Select(k => QuickRun.TourClock + 600.0 + k * 97.0).ToArray();
        int runs = Beams.Length * Crews.Length * starts.Length;
        var fates = new Fate[runs];
        string name = (now ? "now" : "w30") + (sloped ? "-sloped" : "-level");
        string kept = Path.Combine(dir, "runs-" + name + ".txt");
        if (File.Exists(kept))
            foreach (var line in File.ReadAllLines(kept))
            {
                var p = line.Split(' ');
                if (p.Length == 16) fates[int.Parse(p[0], Inv)] = Read(p);
            }
        var gate = new object();
        var left = Enumerable.Range(0, runs).Where(j => fates[j] == null).ToArray();
        Parallel.For(0, left.Length, new ParallelOptions { MaxDegreeOfParallelism = System.Environment.ProcessorCount }, i =>
        {
            int j = left[i], k = j % starts.Length, c = j / starts.Length % Crews.Length, b = j / starts.Length / Crews.Length;
            var f = Adrift(w, Beams[b], Crews[c], starts[k], sloped);
            fates[j] = f;
            lock (gate)
            {
                File.AppendAllText(kept, Written(j, f) + "\n");
                System.Console.Error.WriteLine(string.Format(Inv, "run {0}: beam {1:0.0}, {2}, start {3}: {4}", j, Beams[b], Said(Crews[c], true), k + 1, f.over ? "over at " + Clock(f.when) : "rode it out"));
            }
        });
        Fate At(int b, int c, int k) => fates[(b * Crews.Length + c) * starts.Length + k];

        o.AppendLine("## Adrift beam-on in " + (now ? "the scripted run's storm since B515 (ForcedStorm: level 5.4, the sea a level under it, a 6 m swell 320 m long)" : "the scripted run's storm before B515 (level 5.4, the sea at it, a 6 m swell 260 m long)") + string.Format(Inv, ", Hs {0:0.0} m, five minutes from each of twelve starts, ", SeaOf(w).waves.SignificantHeight) + (sloped ? "laid along the sea's slope and moving with its water" : "laid level and still as #1350 laid her"));
        o.AppendLine();
        o.AppendLine("| beam (m) | crew | flipped over | stayed over 30 s on | most heel, median (deg) | the greatest crest at her weather edge, median (m) | the hardest breaking at her weather edge, median |");
        o.AppendLine("|---|---|---|---|---|---|---|");
        for (int b = 0; b < Beams.Length; b++)
            for (int c = 0; c < Crews.Length; c++)
            {
                var fs = Enumerable.Range(0, starts.Length).Select(k => At(b, c, k)).ToList();
                o.AppendLine(string.Format(Inv, "| {0:0.0} | {1} | {2} of {3} | {4} of {5} | {6:0} | {7:0.0} | {8:0.00} |", Beams[b], Said(Crews[c], true),
                    fs.Count(f => f.over), fs.Count, fs.Count(f => f.stayed), fs.Count(f => f.over), Median(fs.Select(f => f.mostHeel)), Median(fs.Select(f => f.mostEdge)), Median(fs.Select(f => f.mostBreaking))));
            }
        o.AppendLine();
        o.AppendLine("Every run that flipped over, at the moment her heel passed 90 degrees:");
        o.AppendLine();
        o.AppendLine("| beam (m) | crew | start | when (m:ss) | heel a second before (deg) | the sea at her weather edge (m) | at her lee edge (m) | the sea's slope across her (deg) | breaking at her weather edge | the most of it in the 3 s before | the highest crest at her weather edge in the 3 s before (m) | the greatest crest at her weather edge in the run before (m) | went over | stayed over |");
        o.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|");
        for (int b = 0; b < Beams.Length; b++)
            for (int c = 0; c < Crews.Length; c++)
                for (int k = 0; k < starts.Length; k++)
                {
                    var f = At(b, c, k);
                    if (!f.over) continue;
                    o.AppendLine(string.Format(Inv, "| {0:0.0} | {1} | {2} | {3} | {4:0} | {5:0.0} | {6:0.0} | {7:0} | {8:0.00} | {9:0.00} | {10:0.0} | {11:0.0} | {12} | {13} |", Beams[b], Said(Crews[c], true), k + 1, Clock(f.when), f.heelBefore, f.edge, f.lee, f.slope, f.breaking, f.mostBreakingBefore, f.mostEdgeBefore, f.mostEdge, f.weatherUp ? "weather side up" : "lee side up", f.stayed ? "yes" : "no, came back"));
                }
        o.AppendLine();

        int cell = 64, rowH = 30, labelW = 360, head = 70;
        var png = new Png(labelW + starts.Length * cell + 20, head + Beams.Length * Crews.Length * rowH + Beams.Length * 12 + 60);
        Plot.Blank(png);
        Font.Write(png, 10, 12, (now ? "THE SCRIPTED STORM SINCE B515" : "THE SCRIPTED STORM BEFORE B515") + (sloped ? ": LAID ALONG THE SEA" : ": LAID LEVEL AND STILL"), 3, 20, 20, 20);
        Font.Write(png, 10, 40, "RED: FLIPPED OVER AT M:SS (DARK: STAYED OVER)   GREEN TO GREY: RODE IT OUT  NUMBER = MOST HEEL", 2, 60, 60, 60);
        for (int k = 0; k < starts.Length; k++) Font.Write(png, labelW + k * cell + cell / 2 - 8, head - 14, "S" + (k + 1), 2, 60, 60, 60);
        int y = head;
        for (int b = 0; b < Beams.Length; b++)
        {
            for (int c = 0; c < Crews.Length; c++)
            {
                Font.Write(png, 10, y + 9, string.Format(Inv, "{0:0.0} M  {1}", Beams[b], Said(Crews[c], true).ToUpperInvariant()), 2, 30, 30, 30);
                for (int k = 0; k < starts.Length; k++)
                {
                    var f = At(b, c, k);
                    int x = labelW + k * cell;
                    string text;
                    if (f.over)
                    {
                        if (f.stayed) Plot.Fill(png, x + 1, y + 1, cell - 2, rowH - 2, 170, 30, 30);
                        else Plot.Fill(png, x + 1, y + 1, cell - 2, rowH - 2, 235, 120, 110);
                        text = Clock(f.when);
                        Font.Write(png, x + cell / 2 - text.Length * 4, y + 9, text, 2, 255, 255, 255);
                    }
                    else
                    {
                        float s = Mathf.Clamp01(f.mostHeel / 90f);
                        Plot.Fill(png, x + 1, y + 1, cell - 2, rowH - 2, (byte)(150 + 70 * s), (byte)(210 - 10 * s), (byte)(150 + 60 * s));
                        text = f.mostHeel.ToString("0", Inv);
                        Font.Write(png, x + cell / 2 - text.Length * 4, y + 9, text, 2, 30, 30, 30);
                    }
                }
                y += rowH;
            }
            y += 12;
        }
        png.Save(Path.Combine(dir, "storm-" + name + ".png"));
    }

    static float Median(IEnumerable<float> xs)
    {
        var s = xs.OrderBy(x => x).ToArray();
        return s.Length % 2 == 1 ? s[s.Length / 2] : 0.5f * (s[s.Length / 2 - 1] + s[s.Length / 2]);
    }

    public static void Main(string[] args)
    {
        string what = args.Length > 0 ? args[0] : "all";
        string dir = args.Length > 1 ? args[1] : ".";
        Directory.CreateDirectory(dir);
        var o = new StringBuilder();
        if (what == "all" || what == "lever") Levers(dir, o);
        if (what == "all" || what == "storm") Storms(dir, o, false, false);
        if (what == "all" || what == "storm-sloped") Storms(dir, o, true, false);
        if (what == "all" || what == "storm-now") Storms(dir, o, true, true);
        System.Console.Write(o.ToString());
    }
}
