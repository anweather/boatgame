using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// Experiment #1662: a thousand partings over ten worlds (a hundred places a world within 37 km of home where the game would wash a sailor up), by day, by night and in fog, on the raft and on the ship, as it is and with each thing that might bring friends together; two boats that lose each other; how much driftwood lies where they wake; and a map of one parting. Run with a folder to write in, and a number of places a world; with "sits" after them only the thousand partings where everybody sits down together (#1667).
public static class Program
{
    static readonly Way[] Ways =
    {
        new() { name = "as it is" },
        new() { name = "a driftwood fire", fire = true },
        new() { name = "a torch swung", torch = true },
        new() { name = "the boat's horn, a shout back", horn = true },
        new() { name = "the horn, a horn ashore back", answered = true },
        new() { name = "waking nearest the boat", nearer = true },
        new() { name = "the passage hurried", hurry = true },
        new() { name = "a mark: under the highest hill", mark = true },
        new() { name = "fire and hurry", fire = true, hurry = true },
        new() { name = "horn and hurry", horn = true, hurry = true },
        new() { name = "fire, horn and hurry", fire = true, horn = true, hurry = true },
        new() { name = "all but the mark", fire = true, torch = true, answered = true, nearer = true, hurry = true },
        new() { name = "went straight there: as it is", straight = true },
        new() { name = "straight, a fire", straight = true, fire = true },
        new() { name = "straight, hurried", straight = true, hurry = true },
        new() { name = "straight, fire and hurry", straight = true, fire = true, hurry = true },
        new() { name = "fire and hurry at 8 times", fire = true, hurry = true, quick = true },
        new() { name = "straight, fire, hurry at 8 times", straight = true, fire = true, hurry = true, quick = true },
    };

    static readonly (string, AskBoat, Light)[] Cases =
    {
        ("raft, day", AskBoat.Raft, Light.Day), ("raft, night", AskBoat.Raft, Light.Night), ("raft, fog", AskBoat.Raft, Light.Fog),
        ("ship, day", AskBoat.Ship, Light.Day), ("ship, night", AskBoat.Ship, Light.Night), ("ship, fog", AskBoat.Ship, Light.Fog),
    };

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1662";
        int places = args.Length > 1 ? int.Parse(args[1]) : 100;
        Directory.CreateDirectory(folder);
        if (args.Contains("sits"))
        {
            Sits(folder, places);
            return;
        }
        using var file = new StreamWriter(Path.Combine(folder, "measure.txt")) { NewLine = "\n" };
        void Say(string s) { Console.WriteLine(s); file.WriteLine(s); }

        IslandWorld.Current.GrowHome(true);
        var all = Places(places);
        var ways = all.Select(p => (p.on.shore[p.at] - p.lostAt).magnitude).ToArray();
        Say($"{all.Count} partings, ten worlds, seeds 1 to 10. From where they went under to the beach they wake on, metres: middle {Of(ways, 0.5f):0}, nine in ten within {Of(ways, 0.9f):0}, furthest {ways.Max():0}");
        Say($"Another island within a quarter of the same distance: {100f * all.Count(p => p.coasts.Count(c => c.Away(p.lostAt) < 1.25f * p.on.Away(p.lostAt)) > 1) / all.Count:0}%");
        Say($"Seen, metres (day / night / fog): a sailor {Searching.Seen(1.8f, false, false):0} / {Searching.Seen(1.8f, true, false):0} / {Searching.Seen(1.8f, false, true):0}; the raft {Searching.Seen(Searching.High(AskBoat.Raft), false, false):0} / {Searching.Seen(Searching.High(AskBoat.Raft), true, false):0} / 40; the ship {Searching.Seen(Searching.High(AskBoat.Ship), false, false):0} / {Searching.Seen(Searching.High(AskBoat.Ship), true, false):0} / 40; a torch {Searching.TorchSeen(false, false):0} / {Searching.TorchSeen(true, false):0} / {Searching.TorchSeen(true, true):0}; the fire {Searching.FireSeen(false, false, false):0} (with weed on it {Searching.FireSeen(false, false, true):0}) / {Searching.FireSeen(true, false, false):0} / {Searching.FireSeen(true, true, false):0}");

        foreach (var (name, boat, light) in Cases)
        {
            Say("");
            Say($"{name}: minutes apart (middle, nine in ten, more than 8, never in {Searching.Evening:0} min); minutes with nothing to go by (middle)");
            foreach (var way in Ways) Say(Row(way, Run(all, boat, light, way)));
            if (boat == AskBoat.Raft && light == Light.Day)
            {
                var foul = new Way { name = "as it is, rowed against the wind", againstTheWind = 0.67f };
                Say(Row(foul, Run(all, boat, light, foul)));
                foul = new Way { name = "fire and hurry, against the wind", againstTheWind = 0.67f, fire = true, hurry = true };
                Say(Row(foul, Run(all, boat, light, foul)));
            }
        }

        var near = all.Where(p => World.Distance(p.lostAt, World.HomeCentre) < 12000f).ToList();
        Say("");
        Say($"Only the {near.Count} within 12 km of home, raft by day: {Row(Ways[0], Run(near, AskBoat.Raft, Light.Day, Ways[0]))}");
        foreach (float wrong in new[] { 0.01f, 0.5f })
            Say($"The crew's guess of which shore is nearest off by up to {wrong * 100f:0}%, raft by day: {Row(Ways[0], Run(all, AskBoat.Raft, Light.Day, new Way { name = "as it is", wrongGuess = wrong }))}");

        Say("");
        Say("Two boats that lose each other 300 m apart: minutes apart (middle, nine in ten), minutes with nothing to go by, never");
        foreach (var boat in new[] { AskBoat.Raft, AskBoat.Ship })
            foreach (bool fog in new[] { true, false })
                foreach (float on in new[] { 5f, 10f, 20f })
                    foreach (var (what, torch, horn, stay) in new[] { ("as it is", false, false, false), ("a torch up", true, false, false), ("the horn blown", false, true, false), ("both lie still", false, false, true) })
                    {
                        if (stay && on > 5f) continue;
                        var found = Enumerable.Range(0, 1000).Select(n => Rafts.Play(1 + n % 10, n, boat, fog, on, torch, horn, stay)).ToArray();
                        Say($"  {boat} {(fog ? "fog" : "night")} sailed on {on,2:0} min, {what,-15} {Of(found.Select(o => o.minutes).ToArray(), 0.5f),5:0.0} {Of(found.Select(o => o.minutes).ToArray(), 0.9f),5:0.0}  {Of(found.Select(o => o.nothing).ToArray(), 0.5f),5:0.0}  {100f * found.Count(o => !o.met) / found.Length:0}%");
                    }

        Say("");
        Driftwood(all, Say);
        MapSheet.Draw(Path.Combine(folder, "map.png"), all, Ways[0], Ways[8], Say);
    }

    static void Sits(string folder, int places)
    {
        IslandWorld.Current.GrowHome(true);
        var all = Places(places);
        using var file = new StreamWriter(Path.Combine(folder, "sit-together.txt")) { NewLine = "\n" };
        void Say(string s) { Console.WriteLine(s); file.WriteLine(s); }
        Say($"{all.Count} partings again, everybody sitting (#1667): the one ashore rubs a fire alight ({Searching.FireMade:0} s) and only then sits; land {SitTogether.Landfall:0} m off stops it, and {Searching.SitsAgain + Searching.Eases:0.0} s go before they have got up, sat down again and it runs");
        foreach (var (name, boat, light) in Cases)
        {
            Say($"{name}: minutes apart (middle, nine in ten, more than 8, never in {Searching.Evening:0} min); minutes with nothing to go by (middle)");
            foreach (var way in SittingWays) Say(Row(way, Run(all, boat, light, way)));
        }
    }

    static readonly Way[] SittingWays =
    {
        new() { name = "as it is" },
        new() { name = "they sit, turn back first", fire = true, hurry = true, quick = true, sits = true },
        new() { name = "they sit, go straight there", fire = true, hurry = true, quick = true, sits = true, straight = true },
        new() { name = "straight, up from land's sight on", fire = true, hurry = true, quick = true, sits = true, straight = true, staysUp = true },
    };

    static string Row(Way way, Outcome[] found)
    {
        var minutes = found.Select(o => o.minutes).ToArray();
        return $"  {way.name,-34} {Of(minutes, 0.5f),5:0.0} {Of(minutes, 0.9f),5:0.0} {100f * minutes.Count(m => m > 8f) / minutes.Length,4:0}% {100f * found.Count(o => !o.met) / found.Length,5:0.0}%   {Of(found.Select(o => o.nothing).ToArray(), 0.5f),5:0.0}";
    }

    public static Outcome[] Run(List<Parting> all, AskBoat boat, Light light, Way way)
    {
        var found = new Outcome[all.Count];
        Parallel.For(0, all.Count, i => found[i] = Searching.Play(all[i], boat, light, way));
        return found;
    }

    public static float Of(float[] of, float share)
    {
        var s = of.OrderBy(x => x).ToArray();
        return s[Mathf.Clamp(Mathf.RoundToInt(share * (s.Length - 1)), 0, s.Length - 1)];
    }

    static List<Parting> Places(int each)
    {
        var all = new List<Parting>();
        for (int seed = 1; seed <= 10; seed++)
        {
            int world = seed;
            var kept = new ConcurrentDictionary<Vector2, Lazy<Coast>>();
            Vector2 At(int n) => World.HomeCentre + Searching.Compass(Seeded.Unit(world, 1662, n, 101) * 360f) * (Mathf.Sqrt(Seeded.Unit(world, 1662, n, 100)) * 37000f);
            var open = Enumerable.Range(0, each * 2).Where(n => !WashUpPlan.ShallowsNear(world, At(n))).ToArray();
            var tries = new Parting[open.Length];
            Parallel.For(0, tries.Length, i =>
            {
                int n = open[i];
                var at = At(n);
                var plans = new List<IslandPlan>();
                IslandPlan.Near(world, at, 9000f, plans);
                var coasts = plans.Select(plan => kept.GetOrAdd(plan.centre, _ => new Lazy<Coast>(() => new Coast(plan))).Value).Where(c => c.any).ToList();
                if (coasts.Count == 0) return;
                var p = new Parting { seed = world, n = n, lostAt = at, coasts = coasts };
                p.sailedOn = at + Searching.Compass(p.Unit(9) * 360f) * 100f;
                (p.on, p.at) = Searching.NearestBeach(coasts, at);
                tries[i] = p;
            });
            all.AddRange(tries.Where(p => p != null).Take(each));
        }
        return all;
    }

    static void Driftwood(List<Parting> all, Action<string> say)
    {
        var some = all.GroupBy(p => (p.seed, p.on.plan.centre)).Select(g => g.First()).Where((p, i) => i % 6 == 0).Take(60).ToList();
        var third = new float[some.Count];
        Parallel.For(0, some.Count, i =>
        {
            var p = some[i];
            var heights = BeachPlants.Heights(p.on.plan, out int n, out float step);
            var spot = p.on.shore[p.at] - p.on.plan.Anchor;
            var wood = BeachPlants.Build(p.on.plan, heights, n, step, new List<Vector2>()).Where(b => b.kind == BeachPlants.Kind.Driftwood).Select(b => (b.Local - spot).magnitude).OrderBy(d => d).ToArray();
            third[i] = wood.Length < 3 ? float.PositiveInfinity : wood[2];
        });
        say($"Driftwood where they wake, {some.Count} beaches: the third nearest piece, middle {Of(third, 0.5f):0} m, nine in ten {Of(third, 0.9f):0} m; no three on the island: {third.Count(float.IsInfinity)}");
    }
}
