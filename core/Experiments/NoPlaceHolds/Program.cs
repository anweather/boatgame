// Every place of the play build asked whether it holds a player (brief 601). `ask <world>/<place> ... [--cell 0.25]` asks each and says what holds, `islands <world>` lists a world's islands with their kinds, `look <world>/<place> <x:z> ...` shows a place's rim and its columns close up, `way <world>/<place> <x:y:z> ...` a way out from a spot, step by step, `raft <world>/<place> ...` where a raft goes in and not out, `ways <world>/<place> ...` sends a body from every landing along every way and back (WaysWalked). The three cities kept in files are asked by name: peak-hanging, peak-crown, hollow.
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
        if (args[0] == "islands") Islands(int.Parse(args[1]));
        if (args[0] == "look") Look(asked[1], cell, asked.Skip(2).ToArray());
        if (args[0] == "way") Way(asked[1], cell, asked.Skip(2).ToArray());
        if (args[0] == "raft") foreach (string place in asked.Skip(1)) Raft(place);
        if (args[0] == "ways") foreach (string place in asked.Skip(1)) Ways(place);
        if (args[0] == "ask") foreach (string place in asked.Skip(1)) Ask(place, cell);
    }

    static void Ways(string place)
    {
        var w = place.Split('/');
        int world = int.Parse(w[0]);
        Console.WriteLine(new WaysWalked(HeldIsland.Raised(HeldAsked.Plan(world, w[1]), world)).Said(place));
    }

    static void Ask(string place, float cell)
    {
        HeldIsland.lookedAgain = 0f;
        try { Console.WriteLine(HeldAsked.Said(HeldThree.All.Contains(place) ? new HeldWide(HeldThree.Laid(place, cell), cell) : HeldAsked.Of(place, cell)) + (HeldIsland.lookedAgain > 0f ? $"\n  the second look took {HeldIsland.lookedAgain:0.0} s" : "")); }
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
