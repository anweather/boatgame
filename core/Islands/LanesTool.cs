// The island tool's `lanes <folder> [seed]` (#1558): the world's sea lanes drawn on its islands (each island's reach a ring, its land filled; the straight line faint, the way the ships sail bright, the ships at time 0 red) into <folder>/lanes-<seed>.png, and a line each lane: its straight length, its way's and how many times that, its turns and the tightest, its ships and their days; then what the crews of seeds 1 to 5 meet on home's calm lane, by LaneMeetings; then how long laying a world's ways and looking for the ships near takes, the slowest of seeds 1 to 20.
using System;
using System.IO;
using System.Linq;
using UnityEngine;

public static class LanesTool
{
    const float MetresAPixel = 100f;

    public static int Run(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("lanes <folder> [seed]");
            return 1;
        }
        int seed = args.Length > 2 ? int.Parse(args[2]) : 1;
        Directory.CreateDirectory(args[1]);
        var handMade = IslandWorld.Current.HandMade(seed);
        var placed = IslandLayout.All(seed, handMade);
        var ws = WorldSites.Make(seed, placed);
        ws.LayWays(handMade);
        Console.WriteLine($"seed {seed}: {placed.Count} islands, {ws.lanes.Count} lanes");
        foreach (var l in ws.lanes)
        {
            string turns = l.way.Turns == 0 ? "no turns" : $"{l.way.Turns} turn{(l.way.Turns == 1 ? "" : "s")}, the tightest {l.way.TightestTurn:0} m round";
            Console.WriteLine($"{ws.NameOf(l.fromKey)} to {ws.NameOf(l.toKey)}: {l.km:0.0} km middle to middle, the way {l.way.length / 1000f:0.0} km, {LaneMeetings.Times(l):0.000} times the line between its ends, {turns}, {l.way.clear:0} m clear; {l.traders} ships, {l.Sailing / 60.0:0} minutes of play across, {l.Port / 60.0:0.0} in port, home again in {l.Round / GameDay.Seconds:0} game days");
        }
        Draw(ws, placed, handMade, Path.Combine(args[1], $"lanes-{seed}.png"));
        for (int s = 1; s <= 5; s++) Console.WriteLine(LaneMeetings.OnTheCalmLane(s).Line());
        Times();
        return 0;
    }

    static double Fastest(int times, Action act)
    {
        double best = double.MaxValue;
        for (int k = 0; k < times; k++)
        {
            var timer = System.Diagnostics.Stopwatch.StartNew();
            act();
            best = Math.Min(best, timer.Elapsed.TotalMilliseconds);
        }
        return best;
    }

    static void Times()
    {
        const int Seeds = 20, Looks = 20000;
        double slowest = 0.0, looking = 0.0;
        for (int seed = 1; seed <= Seeds; seed++)
        {
            var handMade = IslandWorld.Current.HandMade(seed);
            var ws = WorldSites.Make(seed, IslandLayout.All(seed, handMade));
            slowest = Math.Max(slowest, Fastest(6, () => ws.LayWays(handMade)));
            var near = new System.Collections.Generic.List<TraderPlace>();
            looking = Math.Max(looking, Fastest(3, () =>
            {
                for (int k = 0; k < Looks; k++) ws.TradersNear(ws.lanes[k % ws.lanes.Count].a + new Vector2(3000f, k % 5000), 15000f, k * 37.0, near);
            }) / Looks);
        }
        Console.WriteLine($"seeds 1 to {Seeds}, the slowest: a world's ways laid in {slowest:0.0} ms, the ships within 15 km of a point near a city found in {looking:0.00000} ms");
    }

    static void Draw(WorldSites ws, System.Collections.Generic.List<PlacedIsland> placed, System.Collections.Generic.List<Vector3> handMade, string path)
    {
        var pic = new Picture((int)(World.Around / MetresAPixel), (int)(World.NorthSouth / MetresAPixel));
        for (int y = 0; y < pic.height; y++)
            for (int x = 0; x < pic.width; x++) pic.Set(x, y, 0.05f, 0.16f, 0.30f);
        (int x, int y) At(Vector2 p)
        {
            p = World.Wrap(p);
            return ((int)((p.x - World.West) / MetresAPixel), (int)((World.North - p.y) / MetresAPixel));
        }
        void Ring(Vector2 at, float radius, float r, float g, float b)
        {
            for (int k = 0; k < 720; k++)
            {
                var (x, y) = At(at + SeaLeg.Toward(k * Mathf.PI / 360f) * radius);
                pic.Set(x, y, r, g, b);
            }
        }
        foreach (var p in placed)
        {
            var (x, y) = At(p.centre);
            var c = p.recipe.biome.Look(IslandGround.Low).colour;
            pic.Dot(x, y, Mathf.Max(1, (int)(p.recipe.LandReach / MetresAPixel)), c.r, c.g, c.b);
            Ring(p.centre, p.recipe.Reach, 0.45f, 0.55f, 0.6f);
            if (ws.GrantOf(p) == SiteGrant.City)
                for (int k = 0; k < 4; k++) Ring(p.centre, p.recipe.Reach + k * MetresAPixel, 1f, 1f, 1f);
        }
        foreach (var h in handMade)
        {
            var (x, y) = At(new Vector2(h.x, h.y));
            pic.Dot(x, y, Mathf.Max(1, (int)(h.z * 0.6f / MetresAPixel)), 1f, 0.9f, 0.6f);
            Ring(new Vector2(h.x, h.y), h.z, 1f, 0.9f, 0.6f);
        }
        foreach (var l in ws.lanes)
        {
            var b = World.Near(l.b, l.a);
            for (float t = 0f; t <= 1f; t += 1f / 300f)
            {
                var (x, y) = At(Vector2.Lerp(l.a, b, t));
                pic.Set(x, y, 0.35f, 0.42f, 0.55f);
            }
            for (float m = 0f; m <= l.way.length; m += MetresAPixel * 0.5f)
            {
                var (x, y) = At(l.way.At(m, out _));
                pic.Dot(x, y, 1, 0.75f, 0.9f, 1f);
            }
            for (int n = 0; n < l.traders; n++)
            {
                var (x, y) = At(ws.TraderAt(l, n, 0.0).at);
                pic.Dot(x, y, 4, 1f, 0.3f, 0.3f);
            }
        }
        pic.Save(path);
        Console.WriteLine($"wrote {path} ({MetresAPixel:0} m a pixel, north up)");
    }
}
