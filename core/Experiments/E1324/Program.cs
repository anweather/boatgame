// E1324's console program: finds the belts' edge nearest home on seed 1, lays weed and drift in its slack, measures the belt's wind, the felt wind and the calms across it, how far each piece is noticed from a raft's deck, the ship's deck and the crow's nest, how many are in sight at each place on the way in, how far ahead of the dying wind the weed is first seen, and draws the chart and the views.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public static class Program
{
    public const int Seed = 1;
    public const float PersonEye = 1.62f, RaftEye = 1.9f, LeastSea = 1f, Speed = 1.7f;
    public static readonly float ShipDeckEye = ShipPlan.MainDeck - ShipPlan.Waterline + PersonEye, NestEye = ShipPlan.NestFloor - ShipPlan.Waterline + PersonEye;

    static readonly CultureInfo C = CultureInfo.InvariantCulture;
    static readonly Dictionary<(float, float), Sightline> lines = new();

    static WindBelts belts;
    static float edgeY, side;

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "docs/research/experiments/1324-slack-weed";
        Directory.CreateDirectory(folder);
        var pace = PaceSettings.Default;
        belts = new WindBelts(Seed, pace);
        var home = World.HomeCentre;
        Say($"belts: width {belts.width:0} m, offset {belts.offset:0} m, {belts.waves} waves round the world, edge at x=0 shifted {belts.Edge(0f):0} m; home ({home.x:0}, {home.y:0}) is {(belts.Trade(home) ? "trade" : "return")} belt, {belts.FromEdge(home):0} m from an edge");
        float baseY = belts.offset + belts.Edge(0f);
        int kNear = Mathf.RoundToInt((home.y - baseY) / belts.width);
        for (int k = kNear - 1; k <= kNear + 1; k++)
            Say($"  edge {k}: y = {baseY + k * belts.width:0} ({baseY + k * belts.width - home.y:+0;-0} m from home), south {(belts.Trade(new Vector2(0f, baseY + k * belts.width - 10f)) ? "trade" : "return")}, north {(belts.Trade(new Vector2(0f, baseY + k * belts.width + 10f)) ? "trade" : "return")}");
        float best = float.MaxValue;
        for (int k = kNear - 1; k <= kNear + 1; k++)
        {
            float y = baseY + k * belts.width;
            if (Mathf.Abs(y - home.y) < Mathf.Abs(best - home.y)) best = y;
        }
        edgeY = best;
        side = Mathf.Sign(home.y - edgeY);
        float heading = side > 0f ? 180f : 0f;
        Say($"chosen edge y = {edgeY:0}; the crew comes from home's side ({(side > 0f ? "north" : "south")}) heading {heading:0}; home waters share there (calms lengthened only past 6 to 12 km from home's latitude) {S(Fog.HomeWatersFrom, Fog.HomeWatersTo, Mathf.Abs(edgeY - home.y)):0.00}");
        Say($"eyes: raft {RaftEye:0.0} m (E1127), ship's main deck {ShipDeckEye:0.00} m, crow's nest {NestEye:0.00} m (ShipPlan.MainDeck, NestFloor over Waterline, plus a person's eye {PersonEye})");

        Say("\n## across the edge (x = 0), toward the edge from home's side; minus is past the edge");
        Say("| from the edge | belt wind level | felt wind level, mean (10% to 90%) of 48 hours | weed thickness (fade / held) | a calm lasts x |");
        Say("|---|---|---|---|---|");
        var weedA = new SlackWeed(Seed, belts, SlackWeed.Scattered);
        var weedB = new SlackWeed(Seed, belts, SlackWeed.Scattered, 1f, true);
        var felt = Felt(pace);
        foreach (float fe in new[] { 6000f, 4500f, 3500f, 3000f, 2500f, 2000f, 1500f, 1250f, 1000f, 750f, 500f, 375f, 250f, 0f, -750f, -1500f, -2500f })
        {
            var at = Place(fe);
            var f = felt[fe];
            Say($"| {fe / 1000f:+0.00;-0.00} km | {belts.BeltLevel(at):0.00} | {f.mean:0.00} ({f.lo:0.00} to {f.hi:0.00}) | {weedA.Thickness(at):0.00} / {weedB.Thickness(at):0.00} | {1f + Calm.LongerBy * Calm.Slack(Seed, at, pace):0.00} |");
        }
        float full = belts.BeltLevel(Place(6000f));
        float dies90 = Crossing(fe => belts.BeltLevel(Place(fe)) < 0.9f * full), dies50 = Crossing(fe => belts.BeltLevel(Place(fe)) < 0.5f * full), still = Crossing(fe => belts.BeltLevel(Place(fe)) < WindBelts.Still);
        float felt90 = Crossing(fe => Felt(pace, fe).mean < 0.9f * felt[6000f].mean, 250f);
        float weed10 = Crossing(fe => weedA.Thickness(Place(fe)) > 0.1f), weed50 = Crossing(fe => weedA.Thickness(Place(fe)) > 0.5f);
        float weedB10 = Crossing(fe => weedB.Thickness(Place(fe)) > 0.1f);
        Say($"belt wind {full:0.00} on the way in; it is down 10% at {dies90:0} m from the edge, half at {dies50:0} m, still (under {WindBelts.Still}) at {still:0} m; the mean felt wind is down 10% at {felt90:0} m");
        Say($"weed (fading) reaches a tenth of its thickest at {weed10:0} m, half at {weed50:0} m; held: a tenth at {weedB10:0} m");

        float other = baseY + (kNear - 1) * belts.width;
        if (Mathf.Abs(other - home.y) < Mathf.Abs(edgeY - home.y)) other = baseY + (kNear + 1) * belts.width;
        var lasts = new List<string>();
        foreach (float fe in new[] { 2500f, 1500f, 750f, 0f, -750f, -1500f }) lasts.Add($"{fe / 1000f:+0.0;-0.0} km x{1f + Calm.LongerBy * Calm.Slack(Seed, new Vector2(0f, other + fe), pace):0.00}");
        Say($"the other edge near home, y = {other:0} ({other - home.y:+0;-0} m from home): a calm lasts {string.Join(", ", lasts)}");
        var air = Sightline.Clear();
        Say("\n## the sea and how far one piece is noticed (one glance in ten), clear air");
        Say("| sea (wind level) | wave height (4 sd) | eye | mat 2 m | mat 5 m | mat 8 m | frond 2 m | coconut | plank 3 m | weed row 40 m |");
        Say("|---|---|---|---|---|---|---|---|---|---|");
        foreach (float lv in new[] { LeastSea, belts.tradeLevel, belts.returnLevel })
            foreach (float eye in new[] { RaftEye, ShipDeckEye, NestEye })
            {
                var sl = Line(lv, eye);
                string Of(DriftKind k, float len) => $"{sl.Reach(new Piece { kind = k, length = len, width = k.rows ? 2f : len * k.wide }, air):0} m";
                Say($"| {lv:0.0} | {sl.waveHeight:0.00} m | {eye:0.0} m | {Of(SlackWeed.Mat, 2f)} | {Of(SlackWeed.Mat, 5f)} | {Of(SlackWeed.Mat, 8f)} | {Of(SlackWeed.Frond, 2f)} | {Of(SlackWeed.Coconut, 0.28f)} | {Of(SlackWeed.Plank, 3f)} | {Of(SlackWeed.Row, 40f)} |");
            }
        Say("\nhow a 5 m weed mat looks (across x tall in pixels of the game's 60 degree view on 1080 rows; share of glances it clears the crests)");
        Say("| eye | sea | 100 m | 300 m | 600 m | 1000 m | 2000 m |");
        Say("|---|---|---|---|---|---|---|");
        foreach (float eye in new[] { RaftEye, ShipDeckEye, NestEye })
            foreach (float lv in new[] { LeastSea, full })
            {
                var sl = Line(lv, eye);
                var cells = new List<string>();
                foreach (float d in new[] { 100f, 300f, 600f, 1000f, 2000f })
                    cells.Add($"{Sightline.WidePixels(d, 5f * 0.71f):0.0} x {Sightline.TallPixels(d, 5f * 0.71f, SlackWeed.Mat.top, eye):0.00}, {sl.Shows(d, 5f * 0.71f, SlackWeed.Mat.top) * 100f:0}%");
                Say($"| {eye:0.0} m | {lv:0.0} | {string.Join(" | ", cells)} |");
            }

        var from = new Vector2(-3600f, Mathf.Min(edgeY - 9500f, edgeY + 9500f));
        var to = new Vector2(3600f, Mathf.Max(edgeY - 9500f, edgeY + 9500f));
        var looks = new[] { 4500f, 3000f, 2500f, 2000f, 1500f, 750f, 0f };
        var cases = new (string name, SlackWeed weed)[]
        {
            ("mats, fading, x1", weedA),
            ("mats, fading, x0.3", new SlackWeed(Seed, belts, SlackWeed.Scattered, 0.3f)),
            ("mats, held, x1", weedB),
            ("rows, fading, x1", new SlackWeed(Seed, belts, SlackWeed.InRows)),
        };
        var laid = new Dictionary<string, List<Piece>>();
        foreach (var (name, weed) in cases)
        {
            var pieces = laid[name] = weed.Lay(from, to);
            float cover = 0f;
            int near = 0;
            foreach (var p in pieces)
                if (Mathf.Abs(p.at.y - edgeY) < 250f) { cover += SlackWeed.Area(p); near++; }
            Say($"\n## {name}: {pieces.Count} pieces in 7.2 x 19 km; within 250 m of the edge {near / (7.2f * 0.5f):0} a km^2, covering {cover / (7.2e6f * 0.5f) * 100f:0.000}% of the sea");
            Say("| boat from the edge | pieces a km^2 here | within 1 km | noticed in a glance ahead (60 deg): raft / ship's deck / crow's nest | all round: raft / deck / nest | farthest noticed ahead, nest |");
            Say("|---|---|---|---|---|---|");
            foreach (float fe in looks)
            {
                var at = Place(fe);
                float lv = Mathf.Max(LeastSea, belts.BeltLevel(at));
                int here = 0, within = 0;
                foreach (var p in pieces)
                {
                    float d = (p.at - at).magnitude;
                    if (d < 564f) here++;
                    if (d < 1000f) within++;
                }
                var ahead = new float[3];
                var round = new float[3];
                float farthest = 0f;
                var eyes = new[] { RaftEye, ShipDeckEye, NestEye };
                for (int e = 0; e < 3; e++)
                {
                    var sl = Line(lv, eyes[e]);
                    foreach (var p in pieces)
                    {
                        float n = sl.Noticed(p, at, air, out float d, out float b);
                        if (n <= 0f) continue;
                        round[e] += n;
                        if (Mathf.Abs(Mathf.DeltaAngle(b, heading)) <= 30f)
                        {
                            ahead[e] += n;
                            if (e == 2 && n >= 0.1f) farthest = Mathf.Max(farthest, d);
                        }
                    }
                }
                Say($"| {fe / 1000f:0.00} km (sea {lv:0.0}) | {here:0} | {within} | {ahead[0]:0.0} / {ahead[1]:0.0} / {ahead[2]:0.0} | {round[0]:0.0} / {round[1]:0.0} / {round[2]:0.0} | {farthest:0} m |");
            }
            Say("first seen sailing in (100 m steps), where the boat is when a glance ahead notices one piece on average, and one in five glances:");
            foreach (var (eyeName, eye) in new[] { ("raft", RaftEye), ("ship's deck", ShipDeckEye), ("crow's nest", NestEye) })
            {
                float one = First(pieces, eye, heading, air, 1f), fifth = First(pieces, eye, heading, air, 0.2f);
                Say($"  {eyeName}: one a glance at {one:0} m from the edge ({one - dies90:+0;-0} m before the belt wind is down 10%, {(one - dies90) / Speed / 60f:0.0} min at {Speed} m/s; {one - felt90:+0;-0} m before the felt wind is down 10%); one in five at {fifth:0} m");
            }
        }

        var shown = laid["mats, fading, x1"];
        var marks = new[] { (Place(4500f), "4.5 KM"), (Place(1500f), "1.5 KM"), (Place(0f), "EDGE") };
        float nestReach = Line(LeastSea, NestEye).Reach(new Piece { kind = SlackWeed.Mat, length = 5f, width = 2.25f }, air);
        SlackChart.Draw(Path.Combine(folder, "chart.png"), belts, weedA, shown, edgeY, marks, nestReach, Seed, pace);
        SlackChart.Draw(Path.Combine(folder, "chart-rows.png"), belts, weedA, laid["rows, fading, x1"], edgeY, marks, nestReach, Seed, pace);
        Say($"\nchart rings: a 5 m mat noticed from the crow's nest to {nestReach:0} m");
        double t = 3600.0 * 7.0;
        var places = new (Vector2, float, float, string)[3];
        float[] at3 = { 4500f, 1500f, 0f };
        string[] names = { "3 KM BEFORE THE SLACK", "THE SLACK'S EDGE", "THE SLACK'S MIDDLE" };
        for (int i = 0; i < 3; i++) places[i] = (Place(at3[i]), heading, Mathf.Max(LeastSea, belts.BeltLevel(Place(at3[i]))), names[i]);
        SlackViews.Sheet(Path.Combine(folder, "view-deck.png"), Seed, shown, places, ShipDeckEye, t, air);
        SlackViews.Sheet(Path.Combine(folder, "view-nest.png"), Seed, shown, places, NestEye, t, air);
        SlackViews.Sheet(Path.Combine(folder, "view-nest-rows.png"), Seed, laid["rows, fading, x1"], places, NestEye, t, air);
    }

    static float First(List<Piece> pieces, float eye, float heading, Air air, float least)
    {
        for (float fe = 6000f; fe >= 0f; fe -= 100f)
        {
            var at = Place(fe);
            var sl = Line(Mathf.Max(LeastSea, belts.BeltLevel(at)), eye);
            float sum = 0f;
            foreach (var p in pieces)
            {
                float n = sl.Noticed(p, at, air, out _, out float b);
                if (n > 0f && Mathf.Abs(Mathf.DeltaAngle(b, heading)) <= 30f) sum += n;
            }
            if (sum >= least) return fe;
        }
        return 0f;
    }

    static Vector2 Place(float fromEdge) => new(0f, edgeY + side * fromEdge);

    static Sightline Line(float level, float eye)
    {
        level = Mathf.Round(level * 4f) / 4f;
        if (!lines.TryGetValue((level, eye), out var sl)) lines[(level, eye)] = sl = new Sightline(Seed, level, eye);
        return sl;
    }

    static float Crossing(Func<float, bool> past, float step = 10f)
    {
        for (float fe = 6000f; fe >= 0f; fe -= step)
            if (past(fe)) return fe;
        return 0f;
    }

    static readonly Dictionary<float, (float mean, float lo, float hi)> feltKept = new();

    static Dictionary<float, (float mean, float lo, float hi)> Felt(PaceSettings pace)
    {
        var all = new Dictionary<float, (float, float, float)>();
        foreach (float fe in new[] { 6000f, 4500f, 3500f, 3000f, 2500f, 2000f, 1500f, 1250f, 1000f, 750f, 500f, 375f, 250f, 0f, -750f, -1500f, -2500f }) all[fe] = Felt(pace, fe);
        return all;
    }

    static (float mean, float lo, float hi) Felt(PaceSettings pace, float fe)
    {
        if (feltKept.TryGetValue(fe, out var kept)) return kept;
        var s = new WeatherCells.Systems();
        var levels = new List<float>();
        for (int h = 0; h < 48; h++)
        {
            double weather = pace.Weather(3600.0 * (40 + h) * pace.DaySeconds / 86400.0);
            var at = Place(fe);
            WeatherCells.Now(Seed, weather, pace, at, s);
            levels.Add(WindBelts.LevelOf(WeatherCells.Wind(Seed, at, s).magnitude));
        }
        levels.Sort();
        float sum = 0f;
        foreach (var l in levels) sum += l;
        return feltKept[fe] = (sum / levels.Count, levels[levels.Count / 10], levels[levels.Count * 9 / 10]);
    }

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    static void Say(string line) => Console.WriteLine(line);
}
