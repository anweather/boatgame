// What is seen of each island by whoever flies at full pace (#1762): `ashorelaid.dll flies-past <seed> <key> [<pace, 360>] [<seconds at home first, 15>] [switches]` flies in real time from home over the island asked for (0: the forest island) and 5 km past it, the island maker's workers, the far shapes' own order (Far/FarShapes) and the raising's makers running as in play, and says for every island met within 1.5 km how long nothing of it was drawn where it should have been seen, and which of its shapes was drawn from 12 km, 5, 3 and 1 km and at its shore. The handing over on the game's own thread is not here: an island counts as standing Handing seconds after it is made.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public static partial class StandWait
{
    const float Handing = 2f, Passes = 1500f, PastIt = 5000f, FliesUp = 30f;
    static readonly float[] AskedAt = { 12000f, 5000f, 3000f, 1000f, 0f };

    sealed class Drawn
    {
        public IslandSeen plan, nextPlan;
        public Task<ForestFar.Shape> making, next;
        public int detail = -1;
        public bool wooded;
    }

    sealed class Met
    {
        public string name;
        public float nearest = float.MaxValue;
        public double unseen, stands = double.NaN;
        public readonly string[] shapes = new string[AskedAt.Length];
        public RaisedIsland island;
        public double made;
    }

    static readonly string[] Details = { "stand-in", "own", "coarse", "whole" };

    public static int FliesPast(int seed, int key, float pace, float atHome)
    {
        AsTheGame();
        Warmed(seed);
        IslandPlan.SeenFromAfar = Reach.LooksTo;
        IslandWorld.Use(new IslandWorld());
        var source = MadeIslands.Use(true);
        var world = IslandWorld.Current;
        var placed = source.PlacedIn(seed);
        (world.Home(seed), world.Wreck(seed), world.Forest(seed), world.Valley(seed)).ToString();
        var start = world.Home(seed).DockHead;
        var target = key == 0 ? world.ForestCentre(seed) : placed.First(p => p.key == key).centre;
        var way = (target - start).normalized;
        float all = (target - start).magnitude + PastIt;
        var far = new Dictionary<long, Drawn>();
        var met = new Dictionary<long, Met>();
        List<IslandSeen> wanted = new(), near = new();
        var plans = new List<IslandPlan>();
        Task<List<IslandSeen>> looking = null;
        var lookedFrom = new Vector2(float.MaxValue, 0f);
        int changes = -1;
        var going = new EyeGoing();
        (world.FocusSeed, world.FocusHeight) = (seed, FliesUp);
        double from = Now, was = from;
        while (true)
        {
            double t = Now - from, step = Now - was;
            was = Now;
            float gone = Mathf.Max(0f, (float)t - atHome) * pace;
            if (gone > all) break;
            var eye = start + way * gone;
            (world.Focus, world.Going) = (eye, going.Look(eye, t));
            if (looking is { IsCompleted: true })
            {
                wanted = looking.Result;
                looking = null;
            }
            if (looking == null && ((eye - lookedFrom).magnitude > 250f || changes != IslandsSeen.Changes))
            {
                (lookedFrom, changes) = (eye, IslandsSeen.Changes);
                looking = LowWork.Run(() =>
                {
                    var into = new List<IslandSeen>();
                    Reach.Wanted(seed, eye, FliesUp, new List<IslandSeen>(), into);
                    return into;
                });
            }
            FarMade(far, wanted, seed);
            IslandPlan.Near(seed, eye, Reach.BuildWithin + 100f, plans);
            var unmade = new List<Seen>();
            foreach (var plan in plans)
            {
                float away = (plan.centre - eye).magnitude - plan.half;
                if (away > Reach.BuildWithin || plan.outline || plan.coarse) continue;
                var m = Known(met, plan.centre, placed);
                m.island ??= new RaisedIsland(plan, seed);
                if (m.island.making is { IsCompleted: true })
                {
                    if (m.made == 0.0) m.made = t;
                    if (double.IsNaN(m.stands) && t - m.made > Handing) m.stands = t;
                    continue;
                }
                unmade.Add(new Seen { island = m.island });
            }
            BeginInTurn(unmade, eye, world.Going, from);
            if (gone > 0f) foreach (var p in wanted)
            {
                float away = (p.centre - eye).magnitude - p.half;
                var m = Known(met, p.centre, placed);
                m.nearest = Mathf.Min(m.nearest, away);
                bool has = far.TryGetValue(FarKeys.Of(p.centre), out var f) && f.detail >= 0, stands = !double.IsNaN(m.stands);
                if (!has && !stands && away < Reach.SeenTo(p, new Air(), FliesUp, p.Extent.peak)) m.unseen += step;
                string shown = stands ? "RAISED" : !has ? "NOTHING" : Details[f.detail] + (f.wooded ? "" : ", bare");
                for (int k = 0; k < AskedAt.Length; k++)
                    if (away <= AskedAt[k]) m.shapes[k] ??= shown;
            }
            Thread.Sleep(10);
        }
        Console.WriteLine($"\nfrom home over {key} and {PastIt / 1000f:0} km on, {all / 1000f:0.0} km at {pace:0} m/s after {atHome:0} s at home");
        Console.WriteLine("| island | passed at | nothing drawn | from 12 km | 5 km | 3 km | 1 km | its shore |\n|---|---|---|---|---|---|---|---|");
        foreach (var m in met.Values.Where(m => m.nearest < Passes).OrderBy(m => m.stands)) Console.WriteLine($"| {m.name} | {Mathf.Max(0f, m.nearest):0} m | {m.unseen:0.00} s | {string.Join(" | ", m.shapes.Select(s => s ?? "-"))} |");
        Console.WriteLine($"of {met.Count} islands in sight, {met.Values.Count(m => m.unseen > 0.1)} had nothing drawn for over 0.1 s, the longest {met.Values.Max(m => m.unseen):0.00} s");
        if (source.Failed != null) Console.WriteLine($"FAILED: {source.Failed}");
        MadeIslands.Stop();
        return 0;
    }

    static Met Known(Dictionary<long, Met> met, Vector2 centre, List<PlacedIsland> placed)
    {
        long key = FarKeys.Of(centre);
        if (met.TryGetValue(key, out var m)) return m;
        var p = placed.Find(o => World.Distance(o.centre, centre) < 2f);
        return met[key] = new Met { name = p != null ? $"{p.key} {p.recipe.biome.id}, {p.recipe.radius:0} m" : "one of the plan's own" };
    }

    static void FarMade(Dictionary<long, Drawn> far, List<IslandSeen> wanted, int seed)
    {
        int busy = 0, raised = 0;
        foreach (var f in far.Values)
        {
            if (f.making == null && f.next == null) continue;
            var task = f.making ?? f.next;
            if (!task.IsCompleted || raised >= 1)
            {
                busy++;
                continue;
            }
            raised++;
            if (f.next != null) f.plan = f.nextPlan;
            (f.detail, f.wooded) = (Math.Clamp(f.plan.FarDetail, 0, 3), task.Result.things is { Length: > 0 });
            f.making = f.next = null;
        }
        foreach (var p in wanted)
        {
            if (busy >= 2) break;
            long key = FarKeys.Of(p.centre);
            if (!far.TryGetValue(key, out var had))
            {
                far[key] = new Drawn { plan = p, making = LowWork.First(() => IslandFar.For(p, seed).Packed()) };
                busy++;
            }
            else if (p.FarDetail > had.plan.FarDetail && had.making == null && had.next == null)
            {
                var old = had.plan;
                had.nextPlan = p;
                had.next = LowWork.Run(() => FarGrown.From(IslandFar.For(old, seed), IslandFar.For(p, seed), p.half, IslandFar.DryFrom).Packed());
                busy++;
            }
        }
    }
}
