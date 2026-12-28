// Where a start of the page for the PC stands (docs/work/land-first-in-the-world.md, #1794): a city made land first laid in its world as the game lays it, the raft of -sail-in off its quay, the player of -city on the quay's middle, and the places the page sends one to, each as metres straight from there, the hour of a clock laid with twelve inland, and metres up. Told by core/Experiments/E1794 (`starts`), held by PageOfStartsTests.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class LandFirstStands
{
    public const float RaftSails = 300f;

    public readonly CityPlan plan;
    public readonly IslandShape shape;
    public readonly Func<Vector2, float> ground;
    public readonly Vector2 quay, raft;
    public readonly bool raftHasWater, first;
    public readonly float deck, raftOff, home;
    readonly Vector2 inland;

    public LandFirstStands(string kind, int world)
    {
        IslandWorld.Use(new IslandWorld());
        var all = IslandLayout.All(world, IslandWorld.Current.HandMade(world));
        var sites = WorldSites.Make(world, all);
        var placed = all.FirstOrDefault(p => sites.cityKeys.Contains(p.key) && sites.ThemeOf(p.key).id == kind) ?? throw new ArgumentException($"world {world} has no city {kind}");
        shape = IslandMaker.Fitted(placed.recipe, out _);
        plan = IslandMaker.Settle(shape, sites.GrantOf(placed), sites.OrderOf(placed)).city;
        first = LandFirst.Takes(plan.theme) && FirstIslands.Lines().Any(l => l.StartsWith(kind + "/" + world + "/"));
        home = (placed.centre - IslandWorld.Current.Home(world).centre).magnitude;
        var made = plan.ships == null ? null : LandFirst.By.Ships(plan);
        ground = shape.Height;
        inland = -plan.seaward.normalized;
        var (from, to) = CityPaving.QuayLine(plan);
        quay = (from + to) * 0.5f;
        deck = CityPaving.QuayDeck(0f);
        var ships = made == null ? null : new ShipsLaid(made, false);
        if (ships != null)
        {
            var underfoot = new CityUnderfoot(shape.Height);
            ships.As(new CityBlocks(), underfoot);
            deck = underfoot.At(quay);
            ground = underfoot.At;
        }
        raftOff = BoatPace.MetresASecond(AskBoat.Raft) * RaftSails;
        raftHasWater = CityApproach.Fair(plan.quayEnd, plan.seaward, raftOff, p => ships != null && ships.Off(p) < 1.2f ? IslandPlan.ShipsOver : shape.Height(p), out raft, out _, out _);
    }

    public static void HandIn()
    {
        string Folder(string of)
        {
            for (var up = new DirectoryInfo(AppContext.BaseDirectory); up != null; up = up.Parent)
                if (Directory.Exists(Path.Combine(up.FullName, "unity/Assets/Resources", of))) return Path.Combine(up.FullName, "unity/Assets/Resources", of);
            throw new DirectoryNotFoundException(of);
        }
        List<(string, string)> Kept(string of) => Directory.GetFiles(Folder(of), "*.json").OrderBy(f => f, StringComparer.Ordinal).Select(f => (Path.GetFileName(f), File.ReadAllText(f))).ToList();
        LandFirst.By = new HulkCitiesFirst(new LandFirstCities(Kept(CityRecipes.Folder), File.ReadAllText(Path.Combine(Folder(CityRecipes.Folder), LandFirstCities.Chosen + ".txt")), CityRecipes.TownsKept()), Kept(HulkRecipe.Folder));
    }

    public IEnumerable<(string name, Vector2 at)> Places()
    {
        yield return ("market", plan.market);
        if (plan.great != null) yield return ("great house", plan.great.at);
        if (plan.slip != null) yield return ("slip", plan.slip.foot);
        yield return ("quay's end", plan.quayEnd);
        var homes = plan.plots.Where(p => p.type.role is BuildingRole.House or BuildingRole.PoorHouse).ToList();
        yield return ("highest home", homes.OrderByDescending(p => ground(p.at)).First().at);
        foreach (var s in plan.streets.Where(s => !string.IsNullOrEmpty(s.name)))
        {
            yield return (s.name, Along(s, 0.5f));
            yield return (s.name + "'s end", Along(s, 1f));
        }
        foreach (var t in plan.plots.GroupBy(p => p.quarter).Where(g => !string.IsNullOrEmpty(g.Key)))
        {
            var middle = t.Aggregate(Vector2.zero, (sum, p) => sum + p.at) / t.Count();
            yield return (t.Key, t.OrderBy(p => (p.at - middle).sqrMagnitude).First().at);
        }
    }

    static Vector2 Along(CityStreet s, float share)
    {
        var points = s.way.points.Select(p => new Vector2(p.x, p.z)).ToList();
        float left = Enumerable.Range(1, points.Count - 1).Sum(i => (points[i] - points[i - 1]).magnitude) * share;
        for (int i = 1; i < points.Count; i++)
        {
            float length = (points[i] - points[i - 1]).magnitude;
            if (left <= length) return Vector2.Lerp(points[i - 1], points[i], length < 1e-4f ? 0f : left / length);
            left -= length;
        }
        return points[^1];
    }

    public (float metres, int hour, float up) Told(Vector2 at)
    {
        var d = at - quay;
        var right = new Vector2(inland.y, -inland.x);
        float turn = Mathf.Atan2(Vector2.Dot(d, right), Vector2.Dot(d, inland)) * Mathf.Rad2Deg;
        int hour = Mathf.RoundToInt(Mathf.Repeat(turn, 360f) / 30f) % 12;
        return (d.magnitude, hour == 0 ? 12 : hour, ground(at) - deck);
    }
}
