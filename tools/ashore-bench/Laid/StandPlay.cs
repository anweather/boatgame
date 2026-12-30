// The wait for one island as the game's own order brings it (brief 561, StandWait): the island maker's worker and the raising's makers run as in play, the eye before it, and what stood in its way is said.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public static partial class StandWait
{
    const float FliesAt = 60f, FliesFrom = 6000f, Before = 150f;

    sealed class Seen
    {
        public RaisedIsland island;
        public double known, begun, made;
        public float away;
        public string name;
    }

    const int WarmedOn = 536936480;

    static void Warmed(int seed)
    {
        for (int round = 0; round < 2; round++)
        {
            IslandWorld.Use(new IslandWorld());
            var source = MadeIslands.Use();
            source.Only = WarmedOn;
            var p = source.PlacedIn(seed).First(o => o.key == WarmedOn);
            var into = new List<IslandPlan>();
            source.In(seed, p.i, p.j, into);
            var island = new RaisedIsland(into[0], seed);
            foreach (var step in RaisingStep.ByMake) step.Make(island);
        }
    }

    public static int Play(int seed, int key, bool flown)
    {
        AsTheGame();
        Warmed(seed);
        IslandPlan.SeenFromAfar = Reach.LooksTo;
        IslandWorld.Use(new IslandWorld());
        var source = MadeIslands.Use(true);
        var target = source.PlacedIn(seed).First(o => o.key == key);
        var world = IslandWorld.Current;
        var shore = target.centre + new Vector2(target.recipe.Reach + Before, 0f);
        var seen = new Dictionary<int, Seen>();
        var near = new List<IslandPlan>();
        int turn = 0;
        source.PlacedIn(seed);
        (world.Home(seed), world.Wreck(seed), world.Forest(seed), world.Valley(seed)).ToString();
        double from = Now;
        var going = new EyeGoing();
        world.FocusSeed = seed;
        world.FocusHeight = 20f;
        while (Now - from < 240.0)
        {
            double t = Now - from;
            var eye = shore + new Vector2(flown ? Mathf.Max(0f, FliesFrom - (float)t * FliesAt) : 0f, 0f);
            world.Focus = eye;
            world.Going = going.Look(eye, t);
            if (turn++ % 60 == 0) IslandPlan.Near(seed, eye, Reach.TallSeenTo, near);
            IslandPlan.Near(seed, eye, Reach.BuildWithin + 100f, near);
            foreach (var plan in near)
            {
                if ((plan.centre - eye).magnitude - plan.half > Reach.BuildWithin || plan.outline || plan.coarse || seen.ContainsKey(plan.seed)) continue;
                var s = seen[plan.seed] = new Seen { island = new RaisedIsland(plan, seed), known = t, away = (plan.centre - eye).magnitude - plan.half, name = source.PlacedIn(seed).FirstOrDefault(o => o.recipe.seed == plan.seed) is { } p ? $"{p.key} {p.recipe.biome.id}" : "one of the plan's own" };
            }
            BeginInTurn(seen.Values.Where(s => s.island.making is not { IsCompleted: true }).ToList(), eye, world.Going, from);
            if (seen.TryGetValue(target.recipe.seed, out var it) && it.island.making.IsCompleted) break;
            Thread.Sleep(16);
        }
        Console.WriteLine($"\n{key} {target.recipe.biome.id}, {(flown ? "flown to" : "come before it at once")}:");
        foreach (var s in seen.Values.OrderBy(s => s.known))
            Console.WriteLine($"  {s.name}: {s.away:0} m off, known whole {s.known:0.0} s, its making begun {s.begun:0.0}, made {(s.made > 0 ? s.made.ToString("0.0") : "not yet")}");
        Console.WriteLine($"  {source.TookSaid(seed, key, from)}");
        Console.WriteLine($"  {source.JobsSaid(from, Now)}");
        if (source.Failed != null) Console.WriteLine($"  FAILED: {source.Failed}");
        MadeIslands.Stop();
        return 0;
    }

    static void BeginInTurn(List<Seen> unmade, Vector2 eye, Vector2 pace, double from)
    {
        var turns = unmade.ConvertAll(s => (WhoComesFirst.Rank(s.island.plan.centre - eye, s.island.plan.half, pace), s.island.making != null));
        IslandWorld.Current.Unmade = MakingTurns.Nearest(turns);
        for (int k = 0; k < unmade.Count; k++)
        {
            var s = unmade[k];
            if (!MakingTurns.Due(turns, k, IslandWorld.ForTwo)) continue;
            void Make()
            {
                s.begun = Now - from;
                RaisingStep.MakeAll(s.island, () => Now);
                s.made = Now - from;
            }
            s.island.making = MakingTurns.Before(turns, k) == 0 ? LowWork.First(Make) : LowWork.Run(Make);
        }
    }
}
