// The island tool's `doors [seed:which ...] [--out <folder>]` (C62): for each city (by default the bone city of seed 13, Mawas) its doors through a fair game day (CityDoors, a door a building its kit hangs a leaf in): at the middle of each hour, by kind (the rib houses' and the kelp huts' homes, each shop, the inn, the works with a door, the stores), how many are unlocked, how many stand open, and how many locked are barred outside or have their cord drawn in; into <folder>/doors-<theme>-seed<seed>.md.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;

public static class DoorsTool
{
    public const int Day = 3;
    public static readonly (int seed, string which)[] Chosen = { (13, "bone") };

    public static int Run(string[] args)
    {
        var chosen = new List<(int, string)>();
        string folder = "docs/design/studies/C62";
        for (int k = 1; k < args.Length; k++)
        {
            if (args[k] == "--out") { folder = args[++k]; continue; }
            chosen.Add((int.Parse(args[k].Split(':')[0]), args[k].Split(':')[1]));
        }
        if (chosen.Count == 0) chosen.AddRange(Chosen);
        Directory.CreateDirectory(folder);
        foreach (var (seed, which) in chosen) One(seed, which, folder);
        return 0;
    }

    public static string KindOf(CityDoor d) => d.keeping == DoorKeeping.Home ? (d.poor ? "kelp hut (homes)" : "rib house (homes)") : d.building;

    static void One(int seed, string which, string folder)
    {
        var clock = Stopwatch.StartNew();
        var (_, shape, sites, ws) = CityTool.Settled(seed, which);
        var plan = sites.city;
        int key = ws.cityKeys.FirstOrDefault(k => ws.ThemeOf(k).id == plan.theme.id);
        var town = TalkTowns.From(seed, key, plan);
        TalkTowns.Land(town, shape);
        var folk = new Folk(town);
        var city = KitBuildings.City(plan.theme.id);
        var leafed = new Dictionary<string, bool>();
        var stores = new Dictionary<string, bool>();
        bool HasLeaf(string building)
        {
            if (building == null) return false;
            if (!leafed.TryGetValue(building, out bool has))
            {
                var t = city == null ? null : Array.Find(city.types, x => x.name == building);
                var leaves = t == null ? new List<KitLeaf>() : KitBuildings.Make(city, t, 1, 0).Leaves;
                leafed[building] = has = leaves.Count > 0;
                stores[building] = has && leaves.All(l => l.store);
            }
            return has;
        }
        var doors = new CityDoors(folk, HasLeaf, b => b != null && HasLeaf(b) && stores[b]);
        var kinds = doors.doors.GroupBy(KindOf).OrderBy(g => g.First().keeping).ThenBy(g => g.Key, StringComparer.Ordinal).ToList();
        var o = new StringBuilder();
        o.AppendLine($"# {plan.name}'s doors through a day ({plan.theme.id}, seed {seed})");
        o.AppendLine();
        o.AppendLine($"Written by `dotnet run --project core/Islands -c Release -- doors {seed}:{which}` in {clock.Elapsed.TotalSeconds:0.0} s: a fair game day ({Day}), at the middle of each hour, the doors of {town.people} people's {doors.doors.Count(d => d.keeping == DoorKeeping.Home)} home doors ({town.homes.Count} households) and {doors.doors.Count(d => d.keeping != DoorKeeping.Home)} others with a leaf. Each cell: unlocked of all; then, of the unlocked, how many stand open (`o`); of the locked, how many are barred outside (`b`) or have their cord drawn in for the night (`c`). Leaves the bone kit hangs: {string.Join(", ", leafed.Where(x => x.Value).Select(x => x.Key).OrderBy(x => x, StringComparer.Ordinal))}; with none (open, or in the open): {string.Join(", ", leafed.Where(x => !x.Value).Select(x => x.Key).OrderBy(x => x, StringComparer.Ordinal))}.");
        o.AppendLine();
        o.AppendLine("| Hour | " + string.Join(" | ", kinds.Select(g => $"{g.Key} ({g.Count()})")) + " |");
        o.AppendLine("|---|" + string.Concat(kinds.Select(_ => "---|")));
        for (int h = 0; h < 24; h++)
        {
            float hour = h + 0.5f;
            var cells = new List<string>();
            foreach (var g in kinds)
            {
                int unlocked = 0, open = 0, bar = 0, cord = 0;
                foreach (var d in g)
                {
                    var now = doors.At(d, Day, hour);
                    if (!now.Locked) unlocked++;
                    if (now.state == DoorState.Open) open++;
                    if (now.Locked && now.sign == LockSign.Bar) bar++;
                    if (now.Locked && now.sign == LockSign.CordIn) cord++;
                }
                var bits = new List<string>();
                if (open > 0) bits.Add($"{open} o");
                if (bar > 0) bits.Add($"{bar} b");
                if (cord > 0) bits.Add($"{cord} c");
                cells.Add($"{unlocked}/{g.Count()}" + (bits.Count > 0 ? $" ({string.Join(", ", bits)})" : ""));
            }
            o.AppendLine($"| {h:00}:30 | " + string.Join(" | ", cells) + " |");
        }
        string path = Path.Combine(folder, $"doors-{plan.theme.id}-seed{seed}.md");
        File.WriteAllText(path, o.ToString());
        Console.WriteLine(o.ToString());
        Console.WriteLine(Path.GetFullPath(path));
    }
}
