// Experiment #1694's trials: the landings chosen, the moments left at, every raft left there run through its half hour side by side on one sea, and a line for each.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public static class Trials
{
    const float Dt = 2f * CoreBody.PhysicsStep;
    public static readonly string[] Whens = { "any", "night", "blow" };

    public static void Run(string folder, int landings, float minutes, Left[] only = null)
    {
        Directory.CreateDirectory(folder);
        double began = Spent();
        var spots = Spots(landings);
        Console.WriteLine($"{spots.Count} landings on {spots.Select(s => s.beach.isle).Distinct().Count()} islands, {(Spent() - began):0} s of the processors' time");
        var jobs = new List<(Spot spot, string when, bool tide)>();
        foreach (var s in spots)
            foreach (var w in Whens)
                foreach (bool tide in new[] { false, true }) jobs.Add((s, w, tide));
        var lines = new string[jobs.Count][];
        int done = 0;
        Parallel.For(0, jobs.Count, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, k =>
        {
            lines[k] = One(jobs[k].spot, jobs[k].when, jobs[k].tide, minutes, only);
            int d = Interlocked.Increment(ref done);
            if (d % 40 == 0) Console.WriteLine($"{d} of {jobs.Count}, {(Spent() - began):0} s of the processors' time");
        });
        File.WriteAllText(Path.Combine(folder, "landings.csv"), Heading + "\n" + string.Join("\n", lines.SelectMany(l => l)) + "\n");
        if (only == null) Docks(folder);
        Console.WriteLine($"{jobs.Count} trials, {(Spent() - began):0} s of the processors' time");
    }

    public sealed class Spot
    {
        public Beach beach;
        public string side;
        public int number;
    }

    public static List<Spot> Spots(int most)
    {
        var o = new List<Spot>();
        int each = Mathf.CeilToInt(most / 6f);
        foreach (int seed in new[] { 1, 2, 3 })
            foreach (var isle in Isle.Of(seed, each))
            {
                var swell = Swells.Far(seed, PaceSettings.Default.Weather(3600.0)).toward;
                var ranked = isle.beaches.OrderBy(b => b.Open(swell)).ToList();
                if (o.Count + 2 > most) break;
                o.Add(new Spot { beach = ranked[0], side = "lee", number = o.Count });
                o.Add(new Spot { beach = ranked[^1], side = "open", number = o.Count });
            }
        return o;
    }

    public static double Blow(int seed, Vector2 place, double from)
    {
        var s = new WeatherCells.Systems();
        double at = from;
        float most = 0f;
        for (double t = from; t < from + 6 * 3600.0; t += 30.0)
        {
            float level = WeatherAhead.At(seed, place, t, PaceSettings.Default, 0f, 15f, s).strength;
            if (level <= most + 0.05f) continue;
            most = level;
            at = t;
        }
        return System.Math.Max(from, at - 600.0);
    }

    public static double Begins(Spot spot, string when)
    {
        var pace = PaceSettings.Default;
        int seed = spot.beach.isle.seed;
        double any = 600.0 + 14400.0 * Seeded.Unit(seed, spot.number, 16940);
        if (when == "any") return any;
        if (when == "blow")
        {
            return Blow(seed, spot.beach.shore, any);
        }
        double day = pace.DaySeconds;
        for (double t = any; t < any + day; t += 5.0)
            if (Mathf.Abs(pace.HourAt(t, 0f, spot.beach.shore) - 19f) < 0.1f) return t;
        return any;
    }

    public const string Heading = "landing,seed,kind,bearing,side,reef,slope,when,tide,left,begins,hour,wind0,windoff,hs,surf,grounded,away5,away15,away30,away_night,deep5,deep15,deep30,deep_night,soon_deep,soon_far,most,tipped,mast,first_moved,first_wet,first_lift,windoff_gone,hs_gone,tide_gone,stone_moved,dragged,x,z,landed_in,strand,offland";

    static Left[] Ways(Left[] only, string when, bool tide) => only ?? ((when, tide) switch
    {
        ("any", false) => new[] { Left.Sand, Left.SandSail, Left.SandSailBefore },
        ("blow", false) => new[] { Left.Sand, Left.SandSail },
        ("blow", true) or ("night", false) => new[] { Left.Sand },
        _ => new[] { Left.Sand, Left.High },
    });

    static string[] One(Spot spot, string when, bool tide, float minutes, Left[] only)
    {
        var beach = spot.beach;
        var isle = beach.isle;
        const double lands = 90.0;
        double begins = Begins(spot, when);
        var skies = new Skies(isle.seed, beach.shore, begins - lands - 20.0, minutes * 60.0 + lands + 40.0);
        var sea = new ShoreSea(skies, isle.bed, beach.shore, tide, TideTrial.RangeOf(isle.plan, false));
        double t = begins - lands;
        sea.Advance(t, beach.shore);
        var rafts = new List<LeftRaft>();
        var ways = new List<Left>();
        LeftRaft Made()
        {
            var r = new LeftRaft(isle, sea, skies) { out_ = beach.out_ };
            rafts.Add(r);
            return r;
        }
        float waterline = 0f;
        while (waterline > -30f && isle.Height(beach.shore + beach.out_ * waterline) < sea.level) waterline -= 0.25f;
        while (waterline < 30f && isle.Height(beach.shore + beach.out_ * waterline) > sea.level) waterline += 0.25f;
        var edge = beach.shore + beach.out_ * waterline;
        foreach (var way in Ways(only, when, tide))
        {
            var r = Made();
            r.Lie(edge + beach.out_ * 14f, -beach.out_);
            r.Boarded(2f);
            r.Row(1f);
            r.bringTo = edge - beach.out_ * 2f;
            ways.Add(way);
        }
        var deep = beach.Deep(3f, 200f);
        var wind = skies.WindAt(t, new Vector3(edge.x, 0f, edge.y));
        var down = new Vector2(wind.x, wind.z).normalized;
        if (only == null && !tide && when != "night" && deep is { } d)
        {
            var r = Made();
            r.Lie(d + down * 8f, -down);
            r.OnStone(d, 10f);
            ways.Add(Left.Stone);
        }
        for (; t < begins; t += Dt)
        {
            sea.Advance(t, beach.shore);
            foreach (var r in rafts) r.Tick(t, Dt);
        }
        for (int k = 0; k < rafts.Count; k++)
        {
            if (ways[k] == Left.High && rafts[k].landedIn >= 0f) rafts[k].HaulUp(3f);
            if (ways[k] == Left.WashedUp) rafts[k].WashUp(isle.plan, beach.shore + beach.out_ * 500f);
            rafts[k].Leave(ways[k]);
        }
        float hs = sea.SignificantHeight, surf = sea.SurfHeightAt(edge + beach.out_ * 15f), wind0 = wind.magnitude;
        int steps = (int)(minutes * 60f / Dt);
        for (int i = 1; i <= steps; i++)
        {
            sea.Advance(t, beach.shore);
            foreach (var r in rafts)
            {
                r.Tick(t, Dt);
                r.Watch(i * Dt, Dt);
                if (i == (int)(300f / Dt)) r.Read(0);
                if (i == (int)(900f / Dt)) r.Read(1);
                if (i == (int)(660f / Dt)) r.Read(3);
                if (i == steps) r.Read(2);
            }
            t += Dt;
        }
        float hour = PaceSettings.Default.HourAt(begins, 0f, beach.shore);
        return rafts.Select(r => string.Join(",", new object[]
        {
            spot.number, isle.seed, isle.plan.kind, beach.bearing, spot.side, isle.plan.reefAt > 0f ? 1 : 0, F(1f / beach.slope), when, tide ? 1 : 0, r.how, begins.ToString("0"), F(hour), F(wind0), F(r.windOffFirst), F(hs), F(surf), r.grounded,
            F(r.awayAt[0]), F(r.awayAt[1]), F(r.awayAt[2]), F(r.awayAt[3]), F(r.deepAt[0]), F(r.deepAt[1]), F(r.deepAt[2]), F(r.deepAt[3]), F(r.soonDeep), F(r.soonFar), F(r.most), F(r.tipped), F(r.mast), F(r.firstMoved), F(r.firstWet), F(r.firstLift), F(r.windOffGone), F(r.hsGone), F(r.tideGone), F(r.stoneMoved), F(r.dragged), F(r.At.x - isle.plan.centre.x), F(r.At.y - isle.plan.centre.y), F(r.landedIn), r.body.Touching > 2 ? 1 : 0, F(FromLand(isle, r.At)),
        })).ToArray();
    }

    static float FromLand(Isle isle, Vector2 at)
    {
        for (float r = 0f; r < 700f; r += 10f)
            for (int b = 0; b < 360; b += 15)
                if (isle.Height(at + IslandPlan.Compass(b) * r) > -LeftRaft.Wades) return r;
        return 700f;
    }

    public static void Docks(string folder)
    {
        var jobs = new List<(int seed, string when)>();
        foreach (int seed in new[] { 1, 2, 3 }) foreach (var w in Whens) jobs.Add((seed, w));
        var lines = new string[jobs.Count];
        Parallel.For(0, jobs.Count, k =>
        {
            var (seed, when) = jobs[k];
            var home = new Isle(seed, IslandPlan.Home(seed));
            var head = home.plan.DockHead;
            var way = (home.plan.DockHead - home.plan.dockFrom).normalized;
            var spot = new Spot { beach = new Beach { isle = home, shore = head, out_ = way }, number = seed };
            double begins = Begins(spot, when), t = begins;
            var skies = new Skies(seed, head, begins - 20.0, 1840.0);
            var sea = new ShoreSea(skies, home.bed, head, false, 0f);
            sea.Advance(t, head);
            var raft = new LeftRaft(home, sea, skies) { out_ = way };
            raft.Lie(head + way * 4f, -way);
            raft.Tied(new Vector3(head.x, 1.2f, head.y), 4f);
            raft.Leave(Left.Dock);
            float hs = sea.SignificantHeight;
            for (int i = 1; i <= (int)(1800f / Dt); i++)
            {
                sea.Advance(t, head);
                raft.Tick(t, Dt);
                raft.Watch(i * Dt, Dt);
                t += Dt;
            }
            lines[k] = $"seed {seed}, {when}: hs {hs:0.0} m, wind {skies.WindAt(t, raft.body.position).magnitude:0.0} m/s at the end; most {raft.most:0.0} m from where she lay, {(raft.At - head).magnitude:0.0} m from her post at the end, tipped {raft.tipped:0} degrees";
        });
        File.WriteAllLines(Path.Combine(folder, "dock.txt"), lines);
        foreach (var l in lines) Console.WriteLine(l);
    }

    public static double Spent() => Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;

    static string F(float v) => v.ToString("0.##");
}
