// What the valley isle's river adds to the wait until the isle stands (#1756): `ashorelaid.dll river-wait`: its ground read and dressed and every raising step made, without the river and with it, twice each, the slower steps by name; and the triangles it brings. `river-wait <seed> <key> ...`: the same for ordinary islands (IslandRivers), a line each.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

public static class RiverWait
{
    public static void Say()
    {
        UnderfootLook.On = true;
        CutLeaves.On = true;
        for (int round = 0; round < 2; round++)
            foreach (bool river in new[] { false, true })
            {
                var clock = Stopwatch.StartNew();
                var world = new IslandWorld();
                ValleyIsleDress.HandIn(world, "unity/Assets/StreamingAssets/ValleyIsle", river);
                double read = clock.Elapsed.TotalSeconds;
                var island = new RaisedIsland(world.Valley(1), 1);
                var steps = new List<(string name, double seconds)>();
                foreach (var step in RaisingStep.ByMake)
                {
                    double from = clock.Elapsed.TotalSeconds;
                    step.Make(island);
                    steps.Add((step.GetType().Name, clock.Elapsed.TotalSeconds - from));
                }
                Console.WriteLine(FormattableString.Invariant($"{(river ? "with the river" : "without")}: {clock.Elapsed.TotalSeconds:0.00} s in all, {read:0.00} read and dressed; {string.Join(", ", steps.OrderByDescending(s => s.seconds).Take(7).Select(s => $"{s.name} {s.seconds:0.00}"))}"));
                if (!river || round == 0) continue;
                var g = RiverWhole.Of(island);
                Console.WriteLine($"the bed and banks {island.Of<GroundStep.Made>().skin.tris.Length / 3} triangles; the water {g.all.water.Sum(p => p.tris.Count) / 3} in {g.all.water.Count} pieces; stones, wood and rock {string.Join(", ", g.all.laid.Select(l => l.Sum(p => p.tris.Count) / 3))} at the three finenesses; {g.all.grown.Count} plants");
            }
    }

    public static void Held(int seed, IEnumerable<int> keys)
    {
        foreach (int key in keys)
        {
            var source = MadeIslands.Use();
            (source.Only, source.rivered) = (key, true);
            var placed = source.PlacedIn(seed).First(p => p.key == key);
            var into = new List<IslandPlan>();
            source.In(seed, placed.i, placed.j, into);
            if (RiverGround.In(into[0].made) is not { } ground) continue;
            var river = new RiverNear(ground.land, UnityEngine.Color.black);
            var clock = Stopwatch.StartNew();
            var made = river.Begin().Result;
            double first = clock.Elapsed.TotalSeconds;
            var all = made.Whole();
            var steps = ground.land.courses[0].steps;
            var eye = new UnityEngine.Vector3(steps[steps.Length / 2].at.x, 2f, steps[steps.Length / 2].at.y);
            clock.Restart();
            long held = 0, most = 0;
            double near = 0;
            for (int quiet = 0; quiet < 3;)
            {
                river.Look(eye);
                System.Threading.SpinWait.SpinUntil(() => river.Working == 0);
                quiet++;
                while (river.Take(out var laid))
                {
                    int tris = (laid.things?.tris.Count ?? laid.water.tris.Count) / 3;
                    (held, most, quiet) = (held + tris, Math.Max(most, tris), 0);
                    if (laid.key.kind == RiverKey.Solid) near = clock.Elapsed.TotalSeconds;
                }
            }
            long whole = all.laid.Sum(l => l.Sum(p => (long)p.tris.Count)) / 3 + all.water.Sum(p => (long)p.tris.Count) / 3;
            Console.WriteLine(FormattableString.Invariant($"{seed} {key}: the whole river {whole / 1000} thousand triangles, held half way up it {held / 1000}, the largest square {most / 1000.0:0.0}; known {first:0.00} s after the island stands, all to stand on within 194 m by {first + near:0.00}, all else by {first + clock.Elapsed.TotalSeconds:0.00}"));
        }
    }

    public static void Ordinary(int seed, IEnumerable<int> keys, int rounds = 2)
    {
        UnderfootLook.On = CutLeaves.On = IslandPlantsSwitch.On = true;
        foreach (int key in keys)
        {
            var least = new Dictionary<(bool, string), double>();
            string more = "";
            for (int round = 0; round < rounds * 2; round++)
            {
                bool river = round % 2 == 1;
                IslandWorld.Use(new IslandWorld());
                var source = MadeIslands.Use();
                source.Only = key;
                source.rivered = source.brooked = river;
                var placed = source.PlacedIn(seed).First(p => p.key == key);
                source.SettledOf(seed, placed);
                GC.Collect();
                double all = 0;
                void Took(string name, Action work)
                {
                    var clock = Stopwatch.StartNew();
                    work();
                    double seconds = clock.Elapsed.TotalSeconds;
                    all += seconds;
                    Least(name, seconds);
                }
                void Least(string name, double seconds) => least[(river, name)] = least.TryGetValue((river, name), out double was) ? Math.Min(was, seconds) : seconds;
                var into = new List<IslandPlan>();
                Took("plan", () => source.In(seed, placed.i, placed.j, into));
                var island = new RaisedIsland(into[0], seed);
                foreach (var step in RaisingStep.ByMake) Took(step.GetType().Name, () => step.Make(island));
                Least("all", all);
                if (river) more = $"{RiverGround.In(into[0].made)?.land.courses.Sum(c => c.Length) ?? 0:0} m of river, {(into[0].made as BrookGround)?.land.brooks.Sum(b => b.Length) ?? 0:0} m of brook";
            }
            var steps = least.Keys.Where(k => k.Item1 && k.Item2 != "all").Select(k => (k.Item2, least[k] - least.GetValueOrDefault((false, k.Item2)))).OrderByDescending(s => s.Item2).Take(6);
            Console.WriteLine(FormattableString.Invariant($"{seed} {key}: {least[(false, "all")]:0.00} s without, {least[(true, "all")]:0.00} with, {least[(true, "all")] - least[(false, "all")]:0.00} more; {more}; {string.Join(", ", steps.Select(s => FormattableString.Invariant($"{s.Item1} {s.Item2:0.00}")))}"));
        }
    }
}
