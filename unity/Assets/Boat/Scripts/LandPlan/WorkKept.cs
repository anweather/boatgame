// What an island's plan gives by long sums, kept in a file the first time and read back after (#1708): the grown home's palms and what each place of it is like, what is planted on an island. Beside the broken rock's (BrokenCliffsStep), all as files of RockKept, written once the island stands (Written), for packing them costs a worker half a second. A file's name is a print of the game's own code (Code: every one of its assemblies the islands are made by), the walls, the switches it was started with but those of one machine alone (Shaping), the world's options and what the work was given, so another version or another switch makes its own; places go in to the nearest quarter of a metre (Near) and long lists by their length, for two processors round their last digit differently and a file made on one is to be found on another. It is asked for when first needed, once every hook is filled. With none, as in the tests, nothing is kept or read.
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

public static class WorkKept
{
    static Lazy<string> code;
    static readonly List<Action> waiting = new();

    public static string Code => System.Threading.Volatile.Read(ref code)?.Value;

    public static void CodeFrom(Func<string> of)
    {
        System.Threading.Volatile.Write(ref code, of == null ? null : new Lazy<string>(of));
        lock (waiting) waiting.Clear();
    }

    public static bool On => System.Threading.Volatile.Read(ref code) != null && RockKept.Folder != null;

    public static string CodeOf(string[] switches, string walls, params Assembly[] roots)
    {
        var seen = new SortedDictionary<string, Assembly>(StringComparer.Ordinal);
        var next = new Stack<Assembly>(roots);
        while (next.Count > 0)
        {
            var one = next.Pop();
            if (one == null || seen.ContainsKey(one.GetName().Name)) continue;
            seen[one.GetName().Name] = one;
            foreach (var r in one.GetReferencedAssemblies())
                if (r.Name.StartsWith("Boat.", StringComparison.Ordinal)) next.Push(Assembly.Load(r));
        }
        var o = new StringBuilder();
        foreach (var one in seen) o.Append(one.Key).Append(one.Value.ManifestModule.ModuleVersionId.ToString("N"));
        o.Append(walls);
        foreach (string s in Shaping(switches)) o.Append('\n').Append(s);
        return o.ToString();
    }

    static readonly string[] theEngines = { "logFile", "timestamps", "screen-height", "screen-quality", "monitor", "popupwindow", "window-mode" };
    static readonly string[] howItBegins = { "start-hour", "day-minutes", "aboard", "join-code", "join-address", "host-local", "host-online", "all-new", "nothing-new" };

    static bool Shapes(string word) => Array.IndexOf(SameWorld.MyOwn, word) < 0 && Array.IndexOf(howItBegins, word) < 0 && !Array.Exists(theEngines, e => e.Equals(word, StringComparison.OrdinalIgnoreCase));

    public static List<string> Shaping(string[] given)
    {
        var all = new SortedSet<string>(StringComparer.Ordinal);
        string asked = null;
        foreach (string word in given)
        {
            if (!word.StartsWith("-", StringComparison.Ordinal))
            {
                if (asked != null) asked += " " + word;
                continue;
            }
            if (asked != null) all.Add(asked);
            asked = Shapes(word.Substring(1)) ? word : null;
        }
        if (asked != null) all.Add(asked);
        return new List<string>(all);
    }

    public static RockKept.Print Print(string what, IslandPlan plan)
    {
        var print = RockKept.Print.New();
        var options = IslandWorld.Current.Options;
        print.Add(Encoding.UTF8.GetBytes(what + "\n" + Code));
        print.Add(new[] { options.rocksHidden, options.beachPlantsHidden, options.inlandPlantsHidden, options.homePlaces, options.cayMade, options.homePlanted });
        if (plan == null) return print;
        if (PlankPlaces.Has(plan)) print.Add(PlankPlaces.Made);
        print.Add(plan.seed);
        print.Near(plan.centre);
        print.Near(plan.village);
        print.Near(plan.half);
        return print;
    }

    public static bool Read(string print, Action<BinaryReader> read) => On && RockKept.Read(print, read);

    public static void Write(string print, Action<BinaryWriter> write)
    {
        if (On) Later(() => RockKept.Write(print, write));
    }

    internal static void Later(Action write)
    {
        lock (waiting) waiting.Add(write);
    }

    public static void Written()
    {
        Action[] all;
        lock (waiting)
        {
            all = waiting.ToArray();
            waiting.Clear();
        }
        foreach (var write in all)
        {
            try { write(); }
            catch (Exception e) { RockKept.Refuse(e); }
        }
    }
}
