// Where the three cities stand by the game's own rule (ThreeSites): `three-sites rule [worlds]` holds worlds 1 to 200 at both settings and says how often each rule was loosened and what stood then; `three-sites where <world> [far]` one world in numbers; `three-sites charts <folder> [worlds]` a chart a world and a setting; `three-sites seen <world> [far]` on how many days each is seen from where a crew is.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[PlaceTool("three-sites")]
public static class ThreeSitesTool
{
    public static int Run(string[] args)
    {
        string what = args.Length > 1 ? args[1] : "";
        bool far = args.Contains("far");
        if (what == "rule") return Rule(args.Length > 2 ? int.Parse(args[2]) : 200);
        if (what == "where") return Say(Where(ThreeCities.Of(int.Parse(args[2]), far)));
        Console.WriteLine("three-sites rule [worlds] | where <world> [far] | charts <folder> [worlds] | seen <world> [far]");
        return 1;
    }

    static int Say(string text)
    {
        Console.WriteLine(text);
        return 0;
    }

    static string Km(float metres) => $"{metres / 1000f:0.0}";

    static string Where(ThreeSites t)
    {
        var home = World.HomeCentre;
        string By(ThreeSite s) => s.Stands ? $"{Km(World.Distance(home, s.at))} km at {ThreeSites.Bearing(home, s.at):0}, way x{s.way:0.00}, shore {Km(t.world.Shore(s.at, s.insteadOf))}, {s.eased}, faces {s.faces:0}" : "nowhere";
        return $"{t.world.seed} {(t.far ? "far" : "near")}: peak {By(t.peak)}{(t.peak.insteadOf >= 0 ? ", in place of an island" : ", in empty sea")}, {ThreeSeen.Degrees(ThreeNumbers.PeakTop, World.Distance(home, t.peak.at), 1.7f, WorldShapes.Now.Radius):0.0} deg | hollow {By(t.hollow)} | deep {By(t.deep)} | {t.Sound()}";
    }

    static int Rule(int worlds)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        var all = new ThreeSites[worlds, 2];
        System.Threading.Tasks.Parallel.For(0, worlds, k =>
        {
            var world = ThreeCities.WorldOf(k + 1, PaceSettings.Default);
            all[k, 0] = new ThreeSites(world, false);
            all[k, 1] = new ThreeSites(world, true);
        });
        Console.WriteLine($"{worlds} worlds in {watch.Elapsed.TotalSeconds:0} s");
        for (int s = 0; s < 2; s++)
        {
            var t = Enumerable.Range(0, worlds).Select(k => all[k, s]).ToList();
            Console.WriteLine($"{(s == 0 ? "near" : "far")}: no city that builds ships {t.Count(x => !x.world.buildsShips)}; not sound {t.Count(x => x.Sound() != "")}");
            foreach (var (name, of) in new (string, Func<ThreeSites, ThreeSite>)[] { ("peak", x => x.peak), ("hollow", x => x.hollow), ("deep", x => x.deep) })
            {
                Console.WriteLine($"  {name}: " + string.Join(", ", t.GroupBy(x => of(x).eased).OrderBy(g => g.Key).Select(g => $"{g.Key} {g.Count()} ({string.Join(" ", g.Take(12).Select(x => x.world.seed))})")));
                var stands = t.Where(x => of(x).Stands).ToList();
                void Spread(string what, Func<ThreeSites, float> number)
                {
                    var n = stands.Select(number).OrderBy(v => v).ToList();
                    Console.WriteLine($"    {what}: {n[0]:0.00}, tenth {n[n.Count / 10]:0.00}, middle {n[n.Count / 2]:0.00}, ninetieth {n[n.Count * 9 / 10]:0.00}, most {n[^1]:0.00}");
                }
                Spread("km from home", x => World.Distance(World.HomeCentre, of(x).at) / 1000f);
                Spread("times the way", x => of(x).way);
                Spread("km to the nearest shore", x => x.world.Shore(of(x).at, of(x).insteadOf) / 1000f);
            }
        }
        return 0;
    }
}
