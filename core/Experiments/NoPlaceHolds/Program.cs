// Every place of the play build asked whether it holds a player (brief 601). `ask <world>/<place> ... [--cell 0.25]` asks each and says what holds, `words` says what the game is started with, `islands <world>` lists a world's islands with their kinds, `look <world>/<place> <x:z> ...` shows a place's rim and its columns close up, `way <world>/<place> <x:y:z> ...` a way out from a spot, step by step, `second <world>/<key> ...` how long the rock's second look takes, `walls <world>/<key> ...` how many walls of rock its rivers have, `by <world>/<place> <x:z> ...` what stands by a spot, `raft <world>/<place> ...` where a raft goes in and not out, `heights <world>/<place> <x:z> ...` how high one stands round a spot, `why <world>/<key> <x:z> ...` why a spot holds (WhyHeld), `ways <world>/<place> ...` sends a body from every landing along every way and back (WaysWalked). The three cities kept in files are asked by name: peak-hanging, peak-crown, hollow.
using System;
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
        if (args[0] == "look") Look(asked[1], cell, asked.Skip(2).ToArray());
        if (args[0] == "way") Way(asked[1], cell, asked.Skip(2).ToArray());
        if (args[0] == "by") By(asked[1], cell, asked.Skip(2).ToArray());
        if (args[0] == "walls") foreach (string place in asked.Skip(1)) Walls(place);
        if (args[0] == "second") foreach (string place in asked.Skip(1)) Second(place);
        if (args[0] == "raft") foreach (string place in asked.Skip(1)) Raft(place);
        if (args[0] == "why") Console.WriteLine(WhyHeld.Said(asked[1], asked.Skip(2).Select(a => a.Split(':').Select(float.Parse).ToArray()).Select(v => new Vector2(v[0], v[1])).ToArray()));
        if (args[0] == "ways") foreach (string place in asked.Skip(1)) Ways(place);
        if (args[0] == "heights") Heights(asked[1], asked.Skip(2).ToArray());
        if (args[0] == "stairs") foreach (string place in asked.Skip(1)) StairsWalked.Ask(int.Parse(place.Split('/')[0]), place.Split('/')[1]);
        if (args[0] == "ask") foreach (string place in asked.Skip(1)) Ask(place, cell);
    }

    static void Walls(string place)
    {
        var w = place.Split('/');
        var river = RiverGround.In(HeldAsked.Plan(int.Parse(w[0]), w[1]).made);
        Console.WriteLine($"{place}: {(river == null ? "no river" : $"{river.land.walls.Count} walls by its rivers")}");
    }

    static double Spent() => System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;

    static void Second(string place)
    {
        var w = place.Split('/');
        int world = int.Parse(w[0]);
        var island = new RaisedIsland(HeldAsked.Plan(world, w[1]), world);
        IslandPlan.MakingBegins();
        try { RaisingStep.MakeAll(island, () => 0.0); }
        finally { IslandPlan.MakingEnds(); }
        double began = Spent();
        (island.Of<BrokenCliffsStep.Made>().rock as ILooksAgain)?.LookAgain();
        Console.WriteLine($"{place}: the second look took {Spent() - began:0.0} s of work");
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
