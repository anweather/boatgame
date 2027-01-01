using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

// Who holds the managed heap: with -bench-heap beside -bench-memory, after each view, every object reached from the scene's components and from the statics of the game's own assemblies, counted once and to whoever reaches it first; the largest owners and kinds into <out>.heap.txt. It takes a minute or two and is no part of a measured frame.
public static class BenchHeap
{
    public const string Flag = "-bench-heap";
    const double MB = 1048576.0;
    const BindingFlags Every = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    static readonly StringBuilder written = new();

    public static void Weigh(string view, string benchFile)
    {
        double from = GameClock.WorkerSeconds;
        GC.Collect();
        long live = GC.GetTotalMemory(true);
        var walk = new HeapWalk();
        foreach (var c in Resources.FindObjectsOfTypeAll<MonoBehaviour>()) walk.From("a component: " + c.GetType().Name, c);
        foreach (var f in Statics()) walk.From(f.DeclaringType.FullName + "." + f.Name, Held(f));
        written.AppendLine(string.Format(CultureInfo.InvariantCulture, "== {0}: {1:0} MB live after a whole collection, {2:0} of them reached, in {3:0} s", view, live / MB, walk.Reached / MB, GameClock.WorkerSeconds - from));
        walk.Tell(written);
        File.WriteAllText(Path.ChangeExtension(benchFile, ".heap.txt"), written.ToString());
    }

    static IEnumerable<FieldInfo> Statics() => AppDomain.CurrentDomain.GetAssemblies()
        .Where(a => a.GetName().Name.StartsWith("Boat", StringComparison.Ordinal))
        .SelectMany(a => a.GetTypes())
        .Where(t => !t.ContainsGenericParameters)
        .SelectMany(t => t.GetFields(Every))
        .Where(f => f.IsStatic && !f.IsLiteral && !f.FieldType.IsPrimitive && !f.IsDefined(typeof(ThreadStaticAttribute), false));

    static object Held(FieldInfo f)
    {
        try { return f.GetValue(null); }
        catch (Exception) { return null; }
    }
}
