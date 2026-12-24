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
    const int Shown = 70;
    const double MB = 1048576.0;
    const BindingFlags Every = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    sealed class ByReference : IEqualityComparer<object>
    {
        public new bool Equals(object a, object b) => ReferenceEquals(a, b);

        public int GetHashCode(object o) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o);
    }

    sealed class Laid
    {
        public int size;
        public bool holds;
        public FieldInfo[] held;
    }

    static readonly StringBuilder written = new();

    public static void Weigh(string view, string benchFile)
    {
        double from = GameClock.WorkerSeconds;
        GC.Collect();
        long live = GC.GetTotalMemory(true);
        var walk = new Walk();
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

    sealed class Walk
    {
        readonly HashSet<object> seen = new(new ByReference());
        readonly Dictionary<Type, Laid> laid = new();
        readonly Dictionary<string, (long bytes, long count)> owners = new();
        readonly Dictionary<Type, (long bytes, long count)> kinds = new();
        readonly Stack<object> open = new();

        public long Reached { get; private set; }

        public void From(string owner, object root)
        {
            long bytes = 0, count = 0;
            Open(root);
            while (open.Count > 0)
            {
                object o = open.Pop();
                var t = o.GetType();
                long size = Size(o, t);
                bytes += size;
                count++;
                kinds.TryGetValue(t, out var k);
                kinds[t] = (k.bytes + size, k.count + 1);
                Into(o, t);
            }
            if (count == 0) return;
            owners.TryGetValue(owner, out var had);
            owners[owner] = (had.bytes + bytes, had.count + count);
            Reached += bytes;
        }

        void Open(object o)
        {
            if (o == null || o is Type or MemberInfo or Assembly or Module or System.Threading.Thread or Pointer) return;
            if (o.GetType().IsValueType) Into(o, o.GetType());
            else if (seen.Add(o)) open.Push(o);
        }

        void Into(object o, Type t)
        {
            if (o is string) return;
            if (o is Array all)
            {
                var of = t.GetElementType();
                if (of.IsPointer || of.IsValueType && !Of(of).holds) return;
                foreach (object one in all) Open(one);
                return;
            }
            for (var at = t; at != null && at != typeof(object); at = at.BaseType)
                foreach (var f in Of(at).held) Open(f.GetValue(o));
        }

        long Size(object o, Type t)
        {
            if (o is string s) return 22 + 2L * s.Length;
            if (o is Array all) return 32 + all.LongLength * Each(t.GetElementType());
            long size = 16;
            for (var at = t; at != null && at != typeof(object); at = at.BaseType) size += Of(at).size;
            return size;
        }

        int Each(Type t) => !t.IsValueType || t.IsPointer ? 8 : t.IsEnum ? Each(Enum.GetUnderlyingType(t)) : t.IsPrimitive ? t == typeof(bool) || t == typeof(byte) || t == typeof(sbyte) ? 1 : t == typeof(short) || t == typeof(ushort) || t == typeof(char) ? 2 : t == typeof(int) || t == typeof(uint) || t == typeof(float) ? 4 : 8 : Mathf.Max(1, Of(t).size);

        Laid Of(Type t)
        {
            if (laid.TryGetValue(t, out var known)) return known;
            laid[t] = known = new Laid { held = Array.Empty<FieldInfo>() };
            if (t.IsPrimitive || t.IsPointer || t.IsEnum) return known;
            var fields = t.GetFields(Every).Where(f => !f.IsStatic).ToArray();
            foreach (var f in fields) known.size += Each(f.FieldType);
            known.held = fields.Where(f => !f.FieldType.IsPointer && (!f.FieldType.IsValueType || Of(f.FieldType).holds)).ToArray();
            known.holds = known.held.Length > 0;
            return known;
        }

        public void Tell(StringBuilder to)
        {
            void Table<T>(string what, Dictionary<T, (long bytes, long count)> of, Func<T, string> named)
            {
                to.AppendLine(what);
                foreach (var kv in of.OrderByDescending(kv => kv.Value.bytes).Take(Shown)) to.AppendLine(string.Format(CultureInfo.InvariantCulture, "  {0,9:0.00} MB  {1,9} things  {2}", kv.Value.bytes / MB, kv.Value.count, named(kv.Key)));
            }
            Table("owners, each thing to whoever reaches it first", owners, n => n);
            Table("kinds", kinds, t => t.ToString());
        }
    }
}
