// Every place of the play build asked whether it holds a player (brief 601). `ask <world>/<place> ... [--cell 0.25]` asks each and says what holds, `words` says what the game is started with, `islands <world>` lists a world's islands with their kinds, `riverbanks <world> <part> <of>` every island with a river, where its banks hang over cut rock (Hangs), `look <world>/<place> <x:z> ...` shows a place's rim and its columns close up, `way <world>/<place> <x:y:z> ...` a way out from a spot, step by step, `second <world>/<key> ...` how long the rock's second look takes, `hollows <world>/<key> ...` what would hold before the second look, `sweep <keys or all> <answers> [--part 1/4] [--wet]` every island of a list, a line each (IslandsAsked), `near <keys> <world> <most>` the nearest to home of a list's islands in one world, with their water (IslandsAsked), `making <world>/<key> ...` what it costs to make an island and have its rock look again, three times, `times <world>/<key> ...` what each part of asking one costs, `wayall <world>/<key> <x:y:z>` its laid ways and the way out from a spot over the whole island, `ledges <world>/<key> ...` each ledge out of its craters and what is open by it (LedgesAsked), `walls <world>/<key> ...` how many walls of rock its rivers have, `by <world>/<place> <x:z> ...` what stands by a spot, `raft <world>/<place> ...` where a raft goes in and not out, `heights <world>/<place> <x:z> ...` how high one stands round a spot, `why <world>/<key> <x:z> ...` why a spot holds (WhyHeld), `ways <world>/<place> ...` sends a body from every landing along every way and back (WaysWalked). The three cities kept in files are asked by name: peak-hanging, peak-crown, hollow.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class Program
{
    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        int by = Array.IndexOf(args, "--cell");
        float cell = by < 0 ? HeldAsked.Fine : float.Parse(args[by + 1]);
        var asked = by < 0 ? args : args.Take(by).ToArray();
        if (args[0] == "words") Console.WriteLine(string.Join(" ", CommandLine.Given));
        if (args[0] == "islands") Islands(int.Parse(args[1]));
        if (args[0] == "hangs") Hangs.Ask(int.Parse(args[1]), int.Parse(args[2]), int.Parse(args[3]), args.Skip(4).ToArray());
        if (args[0] == "riverbanks") Hangs.ByRivers(int.Parse(args[1]), int.Parse(args[2]), int.Parse(args[3]), args.Skip(4).ToArray());
        if (args[0] == "look") Look(asked[1], cell, asked.Skip(2).ToArray());
        if (args[0] == "way") Way(asked[1], cell, asked.Skip(2).ToArray());
        if (args[0] == "by") By(asked[1], cell, asked.Skip(2).ToArray());
        if (args[0] == "walls") foreach (string place in asked.Skip(1)) Walls(place);
        if (args[0] == "second") foreach (string place in asked.Skip(1)) Second(place);
        if (args[0] == "raft") foreach (string place in asked.Skip(1)) Raft(place);
        if (args[0] == "why") Console.WriteLine(WhyHeld.Said(asked[1], asked.Skip(2).Select(a => a.Split(':').Select(float.Parse).ToArray()).Select(v => new Vector2(v[0], v[1])).ToArray()));
        if (args[0] == "ways") foreach (string place in asked.Skip(1)) Ways(place);
        if (args[0] == "wayall") WayAll(asked[1], asked[2]);
        if (args[0] == "times") foreach (string place in asked.Skip(1)) Times(place);
        if (args[0] == "sweep") Sweep(args);
        if (args[0] == "hollows") foreach (string place in asked.Skip(1)) Hollows(place);
        if (args[0] == "heights") Heights(asked[1], asked.Skip(2).ToArray());
        if (args[0] == "stairs") foreach (string place in asked.Skip(1)) StairsWalked.Ask(int.Parse(place.Split('/')[0]), place.Split('/')[1]);
        if (args[0] == "ledges") foreach (string place in asked.Skip(1)) LedgesAsked.Ask(place);
        if (args[0] == "near") foreach (string line in IslandsAsked.Near(args[1], int.Parse(args[2]), int.Parse(args[3]))) Console.WriteLine(line);
        if (args[0] == "making") foreach (string place in asked.Skip(1)) Making(place);
        if (args[0] == "print") foreach (string place in asked.Skip(2)) Console.WriteLine(string.Join("\n", IslandPrints.Of(place, int.Parse(asked[1]))));
        if (args[0] == "falls") foreach (string place in asked.Skip(1)) Falls(place);
        if (args[0] == "ask") foreach (string place in asked.Skip(1)) Ask(place, cell);
    }

    static void Making(string place)
    {
        const int Again = 3;
        var w = place.Split('/');
        int world = int.Parse(w[0]);
        var (raised, looked) = (new List<double>(), new List<double>());
        for (int k = 0; k < Again; k++)
        {
            var plan = HeldAsked.Plan(world, w[1]);
            GC.Collect();
            double from = Spent();
            var island = HeldIsland.Raised(plan, world, false);
            raised.Add(Spent() - from);
            from = Spent();
            (island.Of<BrokenCliffsStep.Made>().rock as ILooksAgain)?.LookAgain();
            looked.Add(Spent() - from);
        }
        Console.WriteLine($"{place}: made in {string.Join(" ", raised.Select(s => $"{s:0.0}"))} s of work, looked again in {string.Join(" ", looked.Select(s => $"{s:0.0}"))} s of work");
        Console.Out.Flush();
    }

    static void Times(string place)
    {
        double spent = Spent();
        void Told(string what)
        {
            double now = Spent();
            Console.WriteLine($"  {what}: {now - spent:0.0} s of work");
            spent = now;
        }
        Console.WriteLine(place);
        var w = place.Split('/');
        int world = int.Parse(w[0]);
        var plan = HeldAsked.Plan(world, w[1]);
        Told("plan");
        var island = HeldIsland.Raised(plan, world, false);
        Told("raised");
        (island.Of<BrokenCliffsStep.Made>().rock as ILooksAgain)?.LookAgain();
        Told("second look");
        MadeWhole.Fill(island);
        var asked = HeldIsland.Asked(island, place, HeldAsked.Fine);
        Told("laid out");
        var held = new HeldWide(asked, HeldAsked.Fine);
        Told("walked");
        held.whole.NoWayUp();
        Told("shores");
    }

    static void WayAll(string place, string from)
    {
        var w = place.Split('/');
        int world = int.Parse(w[0]);
        var island = HeldIsland.Raised(HeldAsked.Plan(world, w[1]), world, false);
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        (rock as ILooksAgain)?.LookAgain();
        foreach (var way in BrokenCliffs.In(rock).WaysOut) Console.WriteLine($"laid {way.Count}: {string.Join(" ", way.Where((_, k) => k % 8 == 0 || k == way.Count - 1).Select(p => $"({p.x:0}, {p.y:0.0}, {p.z:0}) ground {BrokenCliffs.In(rock).Drawn(p.x, p.z):0.0};"))}");
        MadeWhole.Fill(island);
        var fine = HeldIsland.Asked(island, place, HeldAsked.Fine);
        foreach (var way in BrokenCliffs.In(rock).WaysOut) Console.WriteLine($"walked by itself: {LaidWays.Walked(fine, way)}");
        Console.Out.Flush();
        var v = from.Split(':').Select(float.Parse).ToArray();
        foreach (float cell in new[] { 0.5f, 0.25f })
            foreach (float by in new[] { 0f, 0.25f, 0.5f, 0.75f })
            {
                var a = HeldIsland.Asked(island, place, cell);
                a.lo -= Vector2.one * (by * cell);
                var h = new HeldPlaces(a);
                var way = h.WayOut(new Vector3(v[0], v[1], v[2])).Split('\n');
                Console.WriteLine($"cell {cell} by {by}: {way.Length} steps; {string.Join("; ", h.Places().Take(3).Select(p => $"{p.area:0} m2 {p.lo} {p.hi} {p.short_:0.0} {p.lip}"))}");
                if (by == 0f) Console.WriteLine(string.Join("\n", way.Where((_, k) => k % 12 == 0)));
                Console.Out.Flush();
            }
    }

    static void Sweep(string[] args)
    {
        int at = Array.IndexOf(args, "--part");
        var part = at < 0 ? new[] { 1, 1 } : args[at + 1].Split('/').Select(int.Parse).ToArray();
        IslandsAsked.Sweep(args[1], args[2], part[0], part[1], args.Contains("--wet"), Array.IndexOf(args, "--most") is var most && most > 0 ? int.Parse(args[most + 1]) : int.MaxValue);
    }

    static void Walls(string place)
    {
        var w = place.Split('/');
        var river = RiverGround.In(HeldAsked.Plan(int.Parse(w[0]), w[1]).made);
        Console.WriteLine($"{place}: {(river == null ? "no river" : $"{river.land.walls.Count} walls by its rivers")}");
    }

    public static double Spent() => System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;

    static void Second(string place)
    {
        var w = place.Split('/');
        int world = int.Parse(w[0]);
        var island = new RaisedIsland(HeldAsked.Plan(world, w[1]), world);
        IslandPlan.MakingBegins();
        try { RaisingStep.MakeAll(island, () => 0.0); }
        finally { IslandPlan.MakingEnds(); }
        double spent = Spent();
        (island.Of<BrokenCliffsStep.Made>().rock as ILooksAgain)?.LookAgain();
        Console.WriteLine($"{place}: the second look took {Spent() - spent:0.0} s of work");
        MadeWhole.Fill(island);
        Console.WriteLine(HeldAsked.Said(new HeldWide(HeldIsland.Asked(island, $"world {world}, {w[1]}", HeldAsked.Fine), HeldAsked.Fine)));
        Console.Out.Flush();
    }

    static void Hollows(string place)
    {
        double began = Spent();
        var w = place.Split('/');
        int world = int.Parse(w[0]);
        var island = HeldIsland.Raised(HeldAsked.Plan(world, w[1]), world, false);
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        double raised = Spent() - began;
        var h = new HeldPlaces(HeldIsland.Asked(island, place, HeldWide.CoarseCell));
        Console.WriteLine($"{place}: raised in {raised:0} s of work, walked in {Spent() - began - raised:0} s, {(rock == null ? "no rock" : "rock")}");
        foreach (var p in h.Places().Where(p => p.area > 4f).Take(12)) Console.WriteLine($"  {p.area:0} m2 at ({p.at.x:0}, {p.at.y:0.0}, {p.at.z:0}), {p.lo.y:0} to {p.hi.y:0} m, {p.hi.x - p.lo.x:0} by {p.hi.z - p.lo.z:0} m, {p.short_:0.0} short{(p.wet ? ", wet" : "")}");
        Console.Out.Flush();
    }

    static void Heights(string place, string[] at)
    {
        var w = place.Split('/');
        int world = int.Parse(w[0]);
        var island = HeldIsland.Raised(HeldAsked.Plan(world, w[1]), world);
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        const int Round = 10;
        foreach (string one in at)
        {
            var v = one.Split(':').Select(float.Parse).ToArray();
            Console.WriteLine($"{one}: how high one stands, then the ground as it was, half a metre apart, east to the right, north up");
            for (int j = Round; j >= -Round; j--)
                Console.WriteLine(string.Join(" ", Enumerable.Range(-Round, 2 * Round + 1).Select(i => $"{rock.TopAt(v[0] + i * 0.5f, v[1] + j * 0.5f),5:0.0}")) + "  |  " + string.Join(" ", Enumerable.Range(-Round / 2, Round + 1).Select(i => $"{rock.Drawn(v[0] + i, v[1] + j * 0.5f),5:0.0}")));
        }
    }

    static void Ways(string place)
    {
        var w = place.Split('/');
        int world = int.Parse(w[0]);
        Console.WriteLine(new WaysWalked(HeldIsland.Raised(HeldAsked.Plan(world, w[1]), world)).Said(place));
    }

    static void Ask(string place, float cell)
    {
        try { Console.WriteLine(HeldAsked.Said(HeldThree.All.Contains(place) ? new HeldWide(HeldThree.Laid(place, cell), cell) : HeldAsked.Of(place, cell))); }
        catch (Exception e) { Console.WriteLine($"{place}: not laid, {e.Message}"); }
    }

    static void Islands(int world)
    {
        var all = IslandLayout.All(world, IslandWorld.Current.HandMade(world));
        var sites = WorldSites.Make(world, all);
        foreach (var p in all) Console.WriteLine($"{p.key} {p.recipe.biome.id} {p.recipe.form} {sites.GrantOf(p)} years {p.recipe.Years:0} peak {p.recipe.peak:0} reach {p.recipe.LandReach:0} {(sites.cityKeys.Contains(p.key) ? sites.ThemeOf(p.key).id : "")}");
    }

    static void Falls(string place)
    {
        var w = place.Split('/');
        var plan = HeldAsked.Plan(int.Parse(w[0]), w[1]);
        Console.WriteLine($"{place}: its middle at {plan.centre.x:0.0} {plan.centre.y:0.0}");
        if (HeldIsland.Raised(plan, int.Parse(w[0]), false).Of<RiverRaisingStep.Made>().land is not { } river) return;
        foreach (var fall in river.courses.SelectMany(c => c.falls)) Console.WriteLine($"  a fall of {fall.High:0.0} m, its lip at {fall.at.x:0.0} {fall.top:0.0} {fall.at.y:0.0}, going {fall.way.x:0.00} {fall.way.y:0.00}, {2f * fall.half:0.0} m wide");
    }

    static void Raft(string place)
    {
        var w = place.Split('/');
        Console.WriteLine($"{place}\n{new HeldRaft(new HeldPlaces(HeldAsked.Laid(int.Parse(w[0]), w[1], HeldWide.CoarseCell))).Said()}");
    }

    static void Way(string place, float cell, string[] from)
    {
        var w = place.Split('/');
        var a = HeldAsked.Laid(int.Parse(w[0]), w[1], cell);
        foreach (string one in from)
        {
            var v = one.Split(':').Select(float.Parse).ToArray();
            (a.lo, a.hi) = (new Vector2(v[0] - 9f, v[2] - 9f), new Vector2(v[0] + 9f, v[2] + 9f));
            Console.WriteLine($"{one}:\n{new HeldPlaces(a).WayOut(new Vector3(v[0], v[1], v[2]))}");
        }
    }

    static void By(string place, float cell, string[] at)
    {
        var a = HeldAsked.Laid(place, cell);
        foreach (string one in at)
        {
            var v = one.Split(':').Select(float.Parse).ToArray();
            Console.WriteLine($"{one}: ground {a.ground(v[0], v[1]):0.00}");
            foreach (var s in a.solids.Where(s => s.triangles.Count > 0))
            {
                Vector3 lo = s.triangles[0], hi = lo;
                float near = float.MaxValue;
                for (int k = 0; k < s.triangles.Count; k++) (lo, hi, near) = (Vector3.Min(lo, s.triangles[k]), Vector3.Max(hi, s.triangles[k]), Mathf.Min(near, new Vector2(s.triangles[k].x - v[0], s.triangles[k].z - v[1]).magnitude));
                if (v[0] > lo.x - 1.5f && v[0] < hi.x + 1.5f && v[1] > lo.z - 1.5f && v[1] < hi.z + 1.5f) Console.WriteLine($"  {s.name}: ({lo.x:0.0}, {lo.y:0.0}, {lo.z:0.0}) to ({hi.x:0.0}, {hi.y:0.0}, {hi.z:0.0}), nearest corner {near:0.0} m");
            }
        }
    }

    static void Look(string place, float cell, string[] at)
    {
        var w = place.Split('/');
        var a = HeldAsked.Laid(int.Parse(w[0]), w[1], cell);
        foreach (string one in at)
        {
            var v = one.Split(':').Select(float.Parse).ToArray();
            (a.lo, a.hi) = (new Vector2(v[0] - 60f, v[1] - 60f), new Vector2(v[0] + 60f, v[1] + 60f));
            var h = new HeldPlaces(a);
            Console.WriteLine($"{one}: {h.Places().Count} places");
            Console.Write(h.Rim());
            for (int k = -8; k <= 8; k++) Console.WriteLine("  " + h.Column(v[0] + k * 0.5f, v[1]));
        }
    }
}
