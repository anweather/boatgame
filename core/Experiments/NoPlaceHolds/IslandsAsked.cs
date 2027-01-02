// Every island with broken rock asked whether it holds a player, a line an island (brief 708): `sweep <file of keys | all> <answers> [--part 1/4] [--wet] [--most 4]` works through the keys of its part, a world at a time, writes each answer as it has it and leaves out what its answers have already, so a run that was stopped goes on; after --most islands it ends, with exit code 3 while any are left, for what is made of a world stays in memory. With --wet a dry island is only told as dry. A line: world/key, its kind, held or free, how many places and their square metres, spots over nothing, shores far from a way out, ways laid out of craters, river, brook or dry, seconds of work; what holds follows, indented.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class IslandsAsked
{
    const float LowestPeak = 14f;
    const int Worlds = 6;

    public static void Sweep(string from, string answers, int part, int parts, bool wetOnly, int most)
    {
        var had = File.Exists(answers) ? File.ReadLines(answers).Where(l => l.Length > 0 && l[0] != ' ').Select(l => l.Split(' ')[0]).ToHashSet() : new HashSet<string>();
        var keys = (from == "all" ? Enumerable.Range(1, Worlds).SelectMany(All) : File.ReadLines(from).Where(l => l.Length > 0 && l[0] != '#').Select(l => l.Split(' ')[0])).ToList();
        var left = keys.Where((_, k) => k % parts == part - 1).OrderBy(p => p.Split('/')[0]).Where(p => !had.Contains(p)).ToList();
        if (left.Count > most) Environment.ExitCode = 3;
        foreach (string place in left.Take(most))
        {
            string said;
            try { said = Asked(place, wetOnly); }
            catch (Exception e) { said = $"{place} - failed: {e.GetType().Name} {e.Message.Split('\n')[0]}"; }
            File.AppendAllText(answers, said + "\n");
            GC.Collect();
        }
    }

    public static IEnumerable<string> All(int world) => IslandLayout.All(world, IslandWorld.Current.HandMade(world)).Where(p => CliffsKept.PageOf(p.recipe.biome.id) != null && p.recipe.peak >= LowestPeak).OrderBy(p => p.recipe.LandReach).Select(p => $"{world}/{p.key}");

    public static IEnumerable<string> Near(string from, int world, int most)
    {
        var wanted = File.ReadLines(from).Where(l => l.StartsWith($"{world}/")).Select(l => l.Split(' ')[0]).ToHashSet();
        var all = IslandLayout.All(world, IslandWorld.Current.HandMade(world));
        var home = IslandWorld.Current.Home(world).centre;
        foreach (var p in all.Where(p => wanted.Contains($"{world}/{p.key}")).OrderBy(p => (p.centre - home).sqrMagnitude).Take(most))
            yield return $"{world}/{p.key} {(p.centre - home).magnitude:0} {p.recipe.biome.id} {Water(HeldAsked.Plan(world, p.key.ToString()))} {p.recipe.LandReach:0}";
    }

    static string Water(IslandPlan plan) => RiverGround.In(plan.made) != null ? "river" : plan.made is BrookGround ? "brook" : "dry";

    static string Asked(string place, bool wetOnly)
    {
        double began = Program.Spent();
        var w = place.Split('/');
        int world = int.Parse(w[0]);
        var plan = HeldAsked.Plan(world, w[1]);
        string kind = plan.made is MadeGround made ? made.shape.recipe.biome.id : IslandLayout.All(world, IslandWorld.Current.HandMade(world)).First(p => p.key == int.Parse(w[1])).recipe.biome.id;
        string water = Water(plan);
        if (wetOnly && water == "dry") return $"{place} {kind} dry, not asked again";
        var island = HeldIsland.Raised(plan, world);
        var asked = HeldIsland.Asked(island, place, HeldAsked.Fine);
        var held = new HeldWide(asked, HeldAsked.Fine);
        var laid = BrokenCliffs.In(island.Of<BrokenCliffsStep.Made>().rock)?.WaysOut;
        string ways = laid is { Count: > 0 } ? $"{laid.Count} ({laid.Count(w => LaidWays.Walked(asked, w))} walked)" : "0";
        string line = $"{place} {kind} {(held.held.Count > 0 ? "HELD" : "free")} {held.held.Count} {held.held.Sum(h => h.area):0.0} m2, over nothing {held.through.Count}, far shores {held.whole.NoWayUp().Count}, ways out {ways}, {water}, {Program.Spent() - began:0} s of work";
        return line + string.Concat(held.held.Take(5).Select(h => $"\n  ({h.at.x:0.0}, {h.at.y:0.0}, {h.at.z:0.0}) {h.area:0.0} m2, {(h.short_ > 1e6f ? "no way near" : $"{h.short_:0.00} m short")}{(h.wet ? ", wet" : "")}, on {h.by}"));
    }
}
