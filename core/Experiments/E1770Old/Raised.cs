// What it takes to raise an island, step by step, in seconds of the processor over all threads (#1770): `stages <world> <on|off> <rounds> <key ...>` makes each with its rivers, brooks, cliffs, plants and homes, the least of so many rounds a step; the bytes given out, and how many it holds as it stands over what a tiny island of 73 m does, a line each.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

public static class Raised
{
    const int Tiny = 537591779;

    public static void Said(int world, bool on, int rounds, int[] keys)
    {
        GorgesAnswered.Fill();
        CliffsAnswered.Fill();
        UnderfootLook.On = CutLeaves.On = IslandPlantsSwitch.On = HomesLand.On = TrailsToViews.On = true;
        (GorgeSwitch.On, BrokenCliffsStep.On, BrokenCliffsStep.Folder, CliffLayersSwitch.On) = (true, true, "unity/Assets/StreamingAssets/" + WallSets.FolderName, true);
        foreach (int key in keys)
        {
            var least = new Dictionary<string, double>();
            string kind = "", more = "";
            for (int round = 0; round < rounds; round++)
            {
                var (print, given, held) = Held(world, on, key, least, out kind);
                var (_, _, tiny) = Held(1, on, Tiny, new Dictionary<string, double>(), out _);
                more = $"print {print}, given out {given >> 20} MB, held {(held - tiny) >> 20} MB";
            }
            Console.WriteLine(FormattableString.Invariant($"{key} {kind} {(on ? "worn" : "today")}: {least["all"]:0.0} s of the processor; {more}; {string.Join(", ", least.Where(l => l.Key != "all").OrderByDescending(l => l.Value).Take(12).Select(l => FormattableString.Invariant($"{l.Key} {l.Value:0.00}")))}"));
        }
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    static (string print, long given, long held) Held(int world, bool on, int key, Dictionary<string, double> least, out string kind)
    {
        long given = GC.GetTotalAllocatedBytes(true);
        var island = Made(world, on, key, least, out kind);
        given = GC.GetTotalAllocatedBytes(true) - given;
        string print = $"{Print(island, out uint ground):x8} (its ground {ground:x8})";
        long held = GC.GetTotalMemory(true);
        GC.KeepAlive(island);
        return (print, given, held);
    }

    static uint Print(RaisedIsland island, out uint ground)
    {
        uint sum = 2166136261;
        void Add(float v) => sum = unchecked((sum ^ (uint)BitConverter.SingleToInt32Bits(v)) * 16777619);
        foreach (float h in island.heights) Add(h);
        foreach (var c in island.looks ?? new UnityEngine.Vector4[0]) Add(c.x + 3f * c.y + 7f * c.z + 11f * c.w);
        ground = sum;
        foreach (var piece in island.Of<BrokenCliffsStep.Made>().kept ?? new BrokenCliffsStep.Handed[0])
            foreach (var c in piece.rock.corners)
            {
                Add(c.at.x);
                Add(c.at.y);
                Add(c.at.z);
            }
        if (island.plan.planted?.trodden is { } ways)
            foreach (var way in ways)
                foreach (var p in way) Add(p.x + p.y);
        return sum;
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    static RaisedIsland Made(int world, bool on, int key, Dictionary<string, double> least, out string kind)
    {
        IslandsKept.Folder = null;
        IslandWorld.Use(new IslandWorld { OldLand = on });
        var source = MadeIslands.Use();
        IslandHomes.Islands = s => source.PlacedIn(s);
        source.rivered = source.brooked = true;
        var placed = source.PlacedIn(world).First(p => p.key == key);
        kind = placed.recipe.biome.id;
        source.Only = key;
        double all = 0;
        void Took(string name, Action work)
        {
            var self = Process.GetCurrentProcess();
            double from = self.TotalProcessorTime.TotalSeconds;
            work();
            self.Refresh();
            double seconds = self.TotalProcessorTime.TotalSeconds - from;
            all += seconds;
            least[name] = least.TryGetValue(name, out double was) ? Math.Min(was, seconds) : seconds;
        }
        Took("shape and sites", () => source.SettledOf(world, placed));
        var into = new List<IslandPlan>();
        Took("plan", () => source.In(world, placed.i, placed.j, into));
        var island = new RaisedIsland(into[0], world);
        foreach (var step in RaisingStep.ByMake) Took(step.GetType().Name, () => step.Make(island));
        least["all"] = least.TryGetValue("all", out double had) ? Math.Min(had, all) : all;
        return island;
    }
}
