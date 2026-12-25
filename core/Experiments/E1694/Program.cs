// Experiment #1694: would the raft still be there when a crew comes back from walking an island? The game's own raft left at the landings of wild islands, in the weather that comes there, today and with #1509's trial tide. dotnet run --project core/Experiments/E1694 -c Release -- check | run <folder> [landings] [minutes] [ways of leaving her, by commas] | ship [islands a seed] | adrift <landings> <hours> | winds
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class Program
{
    const float Dt = CoreBody.PhysicsStep;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static void Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = Inv;
        if (args.Length == 0 || args[0] == "check") Check();
        else if (args[0] == "winds") Winds();
        else if (args[0] == "adrift") Adrift.Say(int.Parse(args[1]), float.Parse(args[2], Inv));
        else if (args[0] == "ship") ShipLies.Say(args.Length > 1 ? int.Parse(args[1]) : 30);
        else Trials.Run(args[1], args.Length > 2 ? int.Parse(args[2]) : 40, args.Length > 3 ? float.Parse(args[3], Inv) : 30f, args.Length > 4 ? Array.ConvertAll(args[4].Split(','), Enum.Parse<Left>) : null);
    }

    static void Winds()
    {
        var all = new ConcurrentBag<string>();
        Parallel.ForEach(new[] { 1, 2, 3 }.SelectMany(seed => Isle.Of(seed, 4)), isle =>
        {
            var s = new WeatherCells.Systems();
            var levels = new List<float>();
            var storm = 0f;
            for (double t = 600.0; t < 12 * 3600.0; t += 60.0)
            {
                var m = WeatherAhead.At(isle.seed, isle.plan.centre, t, PaceSettings.Default, 0f, 15f, s);
                levels.Add(m.strength);
                storm = Mathf.Max(storm, m.storm);
            }
            levels.Sort();
            float Q(float q) => levels[(int)(q * (levels.Count - 1))];
            all.Add($"seed {isle.seed} {isle.plan.kind} at {isle.plan.centre.x:0}, {isle.plan.centre.y:0}: wind level half the time under {Q(0.5f):0.0}, nine in ten {Q(0.9f):0.0}, 99 in 100 {Q(0.99f):0.0}, most {Q(1f):0.0}; storm {storm:0.00}; hardest blow in 6 hours at {Trials.Blow(isle.seed, isle.plan.centre, 600.0):0} s of the processors' time");
        });
        foreach (var l in all.OrderBy(x => x)) Console.WriteLine(l);
    }

    static void Check()
    {
        double began = Trials.Spent();
        var home = new Isle(1, IslandPlan.Home(1));
        var wreck = new Isle(1, IslandPlan.Wreck(1));
        Console.WriteLine($"home beaches {home.beaches.Count}, wreck {wreck.beaches.Count}, {(Trials.Spent() - began) * 1000.0:0} ms");
        foreach (var isle in new[] { home, wreck })
            foreach (var beach in isle.beaches.Take(2)) OffAgain(isle, beach);
        began = Trials.Spent();
        var skies = new Skies(1, home.plan.centre, 31.0, 600.0);
        Console.WriteLine($"skies of 10 minutes {(Trials.Spent() - began) * 1000.0:0} ms");
        Alike(home, skies);
    }

    static void OffAgain(Isle isle, Beach beach)
    {
        var skies = new Skies(1, beach.shore, 31.0, 120.0);
        var sea = new ShoreSea(skies, isle.bed, beach.shore, false, 0f);
        double t = 31.0;
        sea.Advance(t, beach.shore);
        var raft = new LeftRaft(isle, sea, skies) { out_ = beach.out_ };
        raft.Lie(beach.shore + beach.out_ * 16f, -beach.out_);
        raft.Boarded(2.5f);
        raft.Row(1f);
        void Go(float seconds, Func<bool> done)
        {
            for (float s = 0f; s < seconds && !done(); s += Dt)
            {
                sea.Advance(t, beach.shore);
                raft.Tick(t, Dt);
                t += Dt;
            }
        }
        double began = t;
        Go(20f, () => t - began > 4.0 && raft.body.velocity.magnitude < 0.1f);
        float ran = Vector2.Dot(beach.shore + beach.out_ * 16f - raft.At, beach.out_);
        int touching = raft.body.Touching;
        raft.Row(-1f);
        double back = t;
        Go(40f, () => raft.body.Touching == 0 && Vector2.Dot(raft.body.velocity.x * Vector2.right + raft.body.velocity.z * Vector2.up, beach.out_) > 0.3f && t - back > 0.5);
        Console.WriteLine($"{isle.plan.kind} bearing {beach.bearing:0}, slope 1 in {1f / beach.slope:0}, hs {sea.SignificantHeight:0.00} m, surf {sea.SurfHeightAt(beach.shore + beach.out_ * 15f):0.00}: ran {ran:0.0} m in {back - began:0.0} s, {touching} points on the sand; rowed astern she is off in {t - back:0.0} s");
    }

    static void Alike(Isle isle, Skies skies)
    {
        var gale = new Skies(1, isle.plan.centre, Trials.Blow(1, isle.plan.centre, 600.0) + 400.0, 200.0);
        foreach (var sky in new[] { skies, gale })
            foreach (float off in new[] { 60f, 6f })
                foreach (var beach in new[] { isle.beaches[0], isle.beaches[^1] })
                    foreach (var (slow, dt) in new[] { (true, Dt), (false, Dt), (false, Dt * 2f) })
                    {
                        double began = Trials.Spent();
                        var sea = new ShoreSea(sky, isle.bed, beach.shore, false, 0f) { everyCorner = slow, surges = !slow };
                        double t = sky.from;
                        sea.Advance(t, beach.shore);
                        var raft = new LeftRaft(isle, sea, sky, slow ? false : null) { out_ = beach.out_ };
                        raft.Lie(beach.shore + beach.out_ * off, -beach.out_);
                        raft.Leave(Left.Sand);
                        int steps = (int)(100f / dt);
                        for (int i = 0; i < steps; i++)
                        {
                            sea.Advance(t, beach.shore);
                            raft.Tick(t, dt);
                            t += dt;
                        }
                        Console.WriteLine($"wind {sky.WindAt(t, raft.body.position).magnitude:0} m/s, hs {sea.SignificantHeight:0.0} m, {off} m off, {(slow ? "as the game asks" : dt > Dt ? "quick, half the steps" : "quick")}: after 100 s she went {(raft.At - raft.leftAt).x:0.00}, {(raft.At - raft.leftAt).y:0.00} m; {(Trials.Spent() - began) * 1e6 / steps:0} us a step");
                    }
    }
}
