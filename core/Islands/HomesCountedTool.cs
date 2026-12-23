// The island tool's `homes-counted <world> <island key> [...]`: what the ordinary islands' homes cost the game (HomesLand, SmallPlace): the milliseconds to lay and work them into the island on the worker and to make their levels, what a frame asks on the main thread of the plain half (which level each cell is at, and where everybody is), the draws and triangles at the worst sight at eye height, and the megabytes kept for each and for all of them together.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

[PlaceTool("homes-counted")]
public static class HomesCountedTool
{
    public static int Run(string[] args)
    {
        int seed = int.Parse(args[1]);
        IslandHomesHanded.Fill();
        var (placed, w) = IslandHomes.World(seed);
        var rows = new PeopleRows(File.ReadAllText("unity/Assets/Boat/People/people.txt"), File.ReadAllText("unity/Assets/Boat/People/parts.txt"));
        var frames = PersonFrame.Read(File.ReadAllText("unity/Assets/Boat/People/bodies.txt"));
        var kept = new List<object>();
        double all = 0.0;
        foreach (var word in args.Skip(2).Prepend(args[2]).Select((a, i) => (key: int.Parse(a), first: i == 0)))
        {
            var p = placed.Find(q => q.key == word.key);
            var (shape, sites) = IslandHomes.Settled(seed, p, w);
            var plan = new IslandPlan { centre = p.centre, half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f };
            plan.GridPoints(out float step);
            var ground = new MadeGround(shape, plan.half, step);
            ground.Warm();
            double before = Held();
            var clock = Stopwatch.StartNew();
            var land = HomesLand.Of(seed, p, w, shape, sites, ground, plan);
            double lay = clock.Elapsed.TotalMilliseconds;
            var heights = new float[plan.GridPoints(out _) * plan.GridPoints(out _)];
            int wide = plan.GridPoints(out _);
            for (int k = 0; k < heights.Length; k++) heights[k] = land.Shape(new Vector2(k % wide * step - plan.half, k / wide * step - plan.half), out _, out _, out _);
            land.GiveTo(plan);
            var skin = FineGround.Of(land.Fine(plan.centre), heights, new Color[heights.Length], wide, step, plan.half, plan.centre, plan.DrawnFine);
            if (!word.first) Console.WriteLine($"its ground worked: a fine skin of {skin.tris.Length / 3} triangles in 1 draw, in place of {skin.cells.Count * 2}; its trodden ground's map {land.Trodden.rgba.Length / 1048576.0:0.0} MB");
            foreach (var laid in land.places)
            {
                clock.Restart();
                var place = new SmallPlace(laid.home.name, laid.Plan(), land.HeightHere, IslandHomePlaces.SightMost(laid.home.kind));
                double make = clock.Elapsed.TotalMilliseconds;
                double held = Held() - before;
                kept.Add((land, place));
                clock.Restart();
                var alive = new HomesAlive(laid, Vector2.zero, rows, frames, 225f);
                double people = clock.Elapsed.TotalMilliseconds;
                if (word.first) continue;
                all += held;
                Console.WriteLine($"{laid.home.Said} ({laid.home.people}): {laid.Homes.Count()} homes, {laid.People} people");
                Console.WriteLine($"  on a worker: laid in {lay:0} ms, its levels, lamps and solids in {make:0} ms, its people's day in {people:0} ms; {place.solids.Count} solids; {held:0.0} MB kept");
                Sights(laid, land, place);
                Frame(laid, land, place, alive);
            }
        }
        Console.WriteLine($"together {all:0.0} MB kept");
        GC.KeepAlive(kept);
        return 0;
    }

    static double Held() => GC.GetTotalMemory(true) / 1048576.0;

    static void Sights(HomesLaid laid, HomesLand land, SmallPlace place)
    {
        TownLight.Sight worst = default, drawn = default;
        var from = laid.houses.Select(h => h.Door(laid.hand) + h.front * 2f).Append(laid.middle).Append(laid.landing).Append(laid.landing + laid.seaward * 25f).Append(laid.landing + laid.seaward * 90f);
        foreach (var at in from)
            for (int turn = 0; turn < 360; turn += 30)
            {
                var sight = place.town.InSight(new Vector3(at.x, Mathf.Max(0f, land.HeightHere(at.x, at.y)) + TownLight.EyeHigh, at.y), Quaternion.Euler(0f, turn, 0f) * Vector3.forward);
                if (sight.triangles > worst.triangles) worst = sight;
                if (sight.draws > drawn.draws) drawn = sight;
            }
        Console.WriteLine($"  worst sight {worst.triangles} triangles in {worst.draws} draws; most draws {drawn.draws}; {place.town.BlockTriangles} triangles in 1 draw from far off; {place.landing.Count} lamp from far off, {place.doors.Count} at the doors, {place.rooms.Count} within; {place.smokes.Count} smokes in 1 draw");
    }

    static void Frame(HomesLaid laid, HomesLand land, SmallPlace place, HomesAlive alive)
    {
        var seen = new TownSeen(place.town);
        var up = Vector3.up * (land.HeightHere(laid.middle.x, laid.middle.y) + TownLight.EyeHigh);
        float lines = place.town.DrawnIn(new Vector3(laid.middle.x, 0f, laid.middle.y) + up);
        const int frames = 600;
        for (int warm = 0; warm < 2; warm++)
        {
            var clock = Stopwatch.StartNew();
            for (int k = 0; k < frames; k++)
            {
                var at = Vector2.Lerp(laid.landing, laid.middle, k / (float)frames);
                seen.Look(new Vector3(at.x, 0f, at.y) + up, lines);
            }
            double look = clock.Elapsed.TotalMilliseconds / frames;
            clock.Restart();
            for (int k = 0; k < frames; k++)
                foreach (var p in alive.life.people) alive.life.Now(p, 10f * 225f + k / 60f);
            if (warm == 1) Console.WriteLine($"  a frame of the plain half: {look:0.000} ms which level, {clock.Elapsed.TotalMilliseconds / frames:0.000} ms where everybody is");
        }
        int most = place.town.groups.Max(g => g.Laid(0).Sum(k => k.vertices.Count)), whole = place.town.groups.Sum(g => g.Laid(0).Sum(k => k.vertices.Count));
        Console.WriteLine($"  the largest cell made in one go {most} vertices, all of the whole level {whole}");
    }
}
