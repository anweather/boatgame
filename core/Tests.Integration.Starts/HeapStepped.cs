// Who holds the managed heap, by reflection: everything reached from each root given, counted once and to whoever reaches it first, with the largest kinds of each root.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

public sealed class HeapStepped
{
    const BindingFlags Every = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    sealed class Laid
    {
        public int size;
        public FieldInfo[] held;
    }

    readonly HashSet<object> seen = new(new ByReference());
    readonly Dictionary<Type, Laid> laid = new();
    readonly Stack<object> open = new();

    sealed class ByReference : IEqualityComparer<object>
    {
        public new bool Equals(object a, object b) => ReferenceEquals(a, b);

        public int GetHashCode(object o) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(o);
    }

    public void KeepsOutOf(object own) => seen.Add(own);

    public (long bytes, List<(string kind, long bytes)> kinds) From(object root)
    {
        var kinds = new Dictionary<Type, long>();
        long all = 0;
        Open(root);
        while (open.Count > 0)
        {
            object o = open.Pop();
            var t = o.GetType();
            long size = Size(o, t);
            all += size;
            kinds[t] = kinds.TryGetValue(t, out long had) ? had + size : size;
            Into(o, t);
        }
        return (all, kinds.OrderByDescending(k => k.Value).Take(6).Select(k => (Named(k.Key), k.Value)).ToList());
    }

    public (long bytes, List<(string part, long bytes)> parts) Paths(object root, int deep)
    {
        var bytes = new Dictionary<string, long>();
        var at = new Stack<(object o, string path, int depth)>();
        void Put(object o, string path, int depth)
        {
            if (Skipped(o)) return;
            if (o.GetType().IsValueType) Look(o, path, depth);
            else if (seen.Add(o)) at.Push((o, path, depth));
        }
        void Look(object o, string path, int depth)
        {
            var t = o.GetType();
            if (o is string) return;
            if (o is Array all)
            {
                var of = t.GetElementType();
                if (of.IsPointer || of.IsValueType && Of(of).held.Length == 0) return;
                foreach (object one in all) Put(one, path, depth);
                return;
            }
            for (var k = t; k != null && k != typeof(object); k = k.BaseType)
                foreach (var f in Of(k).held)
                {
                    bool named = depth < deep && t.Namespace?.StartsWith("System") != true;
                    Put(f.GetValue(o), named ? path + "." + f.Name.Split('>')[0].TrimStart('<') : path, named ? depth + 1 : depth);
                }
        }
        Put(root, "", 0);
        while (at.Count > 0)
        {
            var (o, path, depth) = at.Pop();
            bytes[path] = (bytes.TryGetValue(path, out long had) ? had : 0) + Size(o, o.GetType());
            Look(o, path, depth);
        }
        return (bytes.Values.Sum(), bytes.OrderByDescending(p => p.Value).Select(p => (p.Key.TrimStart('.'), p.Value)).ToList());
    }

    static string Named(Type t) => t.IsGenericType ? t.Name.Split('`')[0] + "<" + string.Join(", ", t.GetGenericArguments().Select(Named)) + ">" : t.IsArray ? Named(t.GetElementType()) + "[]" : t.Name;

    static bool Skipped(object o) => o == null || o is Type || o is MemberInfo || o is Assembly || o is Module || o is System.Threading.Thread || o is Pointer || o is System.Threading.Tasks.TaskScheduler;

    void Open(object o)
    {
        if (Skipped(o)) return;
        if (o.GetType().IsValueType) Into(o, o.GetType());
        else if (seen.Add(o)) open.Push(o);
    }

    void Into(object o, Type t)
    {
        if (o is string) return;
        if (o is Array all)
        {
            var of = t.GetElementType();
            if (of.IsPointer || of.IsValueType && Of(of).held.Length == 0) return;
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

    int Each(Type t)
    {
        if (!t.IsValueType || t.IsPointer) return 8;
        if (t.IsEnum) return Each(Enum.GetUnderlyingType(t));
        if (!t.IsPrimitive) return Math.Max(1, Of(t).size);
        if (t == typeof(bool) || t == typeof(byte) || t == typeof(sbyte)) return 1;
        if (t == typeof(short) || t == typeof(ushort) || t == typeof(char)) return 2;
        return t == typeof(int) || t == typeof(uint) || t == typeof(float) ? 4 : 8;
    }

    Laid Of(Type t)
    {
        if (laid.TryGetValue(t, out var known)) return known;
        laid[t] = known = new Laid { held = Array.Empty<FieldInfo>() };
        if (t.IsPrimitive || t.IsPointer || t.IsEnum) return known;
        var fields = t.GetFields(Every);
        foreach (var f in fields) known.size += Each(f.FieldType);
        known.held = fields.Where(f => !f.FieldType.IsPointer && (!f.FieldType.IsValueType || Of(f.FieldType).held.Length > 0)).ToArray();
        return known;
    }
}
