// The Evening Door in the worlds (#1625, D64): `evening-door place <from> <to>` prints a row a seed: how far its nearest neighbour's land, great city and sea lane are, how many islands of its quiet water have nobody on them, and how much longer the longest lane is for bending round it; `evening-door chart <folder> <seed> ...` draws home and the Door's sea for each seed: the islands (nobody lives on the pale ones), the cities ringed white, the lanes, home and the hand-made places in sand, the Door gold in its empty water and its quiet water.
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class EveningDoorTool
{
    const float MetresAPixel = 60f, West = -12000f, East = 66000f, South = -27000f, North = 27000f;

    static (System.Collections.Generic.List<PlacedIsland> placed, System.Collections.Generic.List<Vector3> handMade, WorldSites sites) WorldOf(int seed)
    {
        var handMade = new IslandWorld(IslandWorld.Current.Options.WithEveningDoor(true)).HandMade(seed);
        var placed = IslandLayout.All(seed, handMade);
        var sites = WorldSites.Make(seed, placed, eveningDoor: true);
        sites.LayWays(handMade);
        return (placed, handMade, sites);
    }

    public static int Run(string[] args)
    {
        if (args.Length < 4 || args[1] != "place" && args[1] != "chart")
        {
            Console.WriteLine("evening-door place <from seed> <to seed> | evening-door chart <folder> <seed> ...");
            return 1;
        }
        IslandWorld.Current.GrowHome(true);
        if (args[1] == "chart")
        {
            Directory.CreateDirectory(args[2]);
            foreach (var seed in args.Skip(3)) Chart(int.Parse(seed, CultureInfo.InvariantCulture), Path.Combine(args[2], $"seed-{seed}.png"));
            return 0;
        }
        int from = int.Parse(args[2], CultureInfo.InvariantCulture), to = int.Parse(args[3], CultureInfo.InvariantCulture);
        var rows = new string[to - from + 1];
        Parallel.For(from, to + 1, seed => rows[seed - from] = Row(seed));
        Console.WriteLine("| seed | nearest land | nearest city | nearest lane | islands with nobody on them | longest lane against its line |\n|---|---|---|---|---|---|");
        foreach (var r in rows) Console.WriteLine(r);
        return 0;
    }

    static string Row(int seed)
    {
        var (placed, _, sites) = WorldOf(seed);
        float lane = float.MaxValue, longer = 1f;
        foreach (var l in sites.lanes)
        {
            for (float m = 0f; m <= l.way.length; m += 100f) lane = Mathf.Min(lane, EveningDoorPlace.Off(l.way.At(m, out _)));
            longer = Mathf.Max(longer, LaneMeetings.Times(l));
        }
        return string.Format(CultureInfo.InvariantCulture, "| {0} | {1:0.0} km | {2:0.0} km | {3:0.0} km | {4} | {5:0.00} |", seed, placed.Min(p => EveningDoorPlace.Off(p.centre) - p.recipe.LandReach) / 1000f, sites.cityKeys.Min(k => EveningDoorPlace.Off(sites.CentreOf(k))) / 1000f, lane / 1000f, placed.Count(WorldSites.Quiet), longer);
    }

    static void Chart(int seed, string path)
    {
        var (placed, handMade, sites) = WorldOf(seed);
        var pic = new Picture((int)((East - West) / MetresAPixel), (int)((North - South) / MetresAPixel));
        for (int y = 0; y < pic.height; y++)
            for (int x = 0; x < pic.width; x++)
            {
                bool quiet = EveningDoorPlace.Off(World.HomeCentre + new Vector2(West + x * MetresAPixel, North - y * MetresAPixel)) < EveningDoorPlace.Quiet;
                pic.Set(x, y, quiet ? 0.09f : 0.06f, quiet ? 0.24f : 0.17f, quiet ? 0.37f : 0.29f);
            }
        void Dot(Vector2 world, int round, float r, float g, float b)
        {
            var o = World.Offset(World.HomeCentre, world);
            if (o.x > West && o.x < East && o.y > South && o.y < North) pic.Dot((int)((o.x - West) / MetresAPixel), (int)((North - o.y) / MetresAPixel), round, r, g, b);
        }
        void Ring(Vector2 at, float radius, int round, float r, float g, float b)
        {
            for (int k = 0; k < 1440; k++) Dot(at + SeaLeg.Toward(k * Mathf.PI / 720f) * radius, round, r, g, b);
        }
        Ring(EveningDoorPlace.Centre, EveningDoorPlace.Quiet, 1, 0.55f, 0.65f, 0.7f);
        Ring(EveningDoorPlace.Centre, EveningDoorPlace.Alone, 1, 0.55f, 0.65f, 0.7f);
        foreach (var l in sites.lanes)
            for (float m = 0f; m <= l.way.length; m += MetresAPixel * 0.5f) Dot(l.way.At(m, out _), 1, 0.6f, 0.8f, 0.95f);
        foreach (var p in placed)
        {
            bool quiet = WorldSites.Quiet(p);
            var c = quiet ? new Color(0.72f, 0.76f, 0.7f) : p.recipe.biome.Look(IslandGround.Low).colour;
            Dot(p.centre, Mathf.Max(2, (int)(p.recipe.LandReach / MetresAPixel)), c.r, c.g, c.b);
            if (sites.GrantOf(p) == SiteGrant.City) Ring(p.centre, p.recipe.Reach + 400f, 2, 1f, 1f, 1f);
        }
        foreach (var h in handMade)
            if (EveningDoorPlace.Off(new Vector2(h.x, h.y)) > EveningDoorPlace.Quiet) Dot(new Vector2(h.x, h.y), Mathf.Max(3, (int)(h.z * 0.6f / MetresAPixel)), 0.93f, 0.85f, 0.6f);
        Dot(EveningDoorPlace.Centre, 12, 1f, 0.75f, 0.2f);
        Dot(EveningDoorPlace.Centre + new Vector2(50f, 0f), 5, 0.09f, 0.24f, 0.37f);
        pic.Save(path);
        Console.WriteLine($"wrote {path}: {(East - West) / 1000f:0} by {(North - South) / 1000f:0} km, north up, {MetresAPixel:0} m a pixel");
    }
}
