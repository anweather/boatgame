using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;

// The managed heap walked from its holders (BenchHeap gives them): every object once, to whoever reaches it first, its bytes by holder, by kind and by both. What only a thread's stack or a waiting job of the system's holds is not reached.
public sealed class HeapWalk
{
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

    readonly HashSet<object> seen = new(new ByReference());
    readonly Dictionary<Type, Laid> laid = new();
    readonly Dictionary<string, (long bytes, long count)> owners = new();
    readonly Dictionary<Type, (long bytes, long count)> kinds = new();
    readonly Dictionary<(string owner, Type kind), (long bytes, long count)> held = new();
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
            held.TryGetValue((owner, t), out var h);
            held[(owner, t)] = (h.bytes + size, h.count + 1);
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

    int Each(Type t) => !t.IsValueType || t.IsPointer ? 8 : t.IsEnum ? Each(Enum.GetUnderlyingType(t)) : t.IsPrimitive ? t == typeof(bool) || t == typeof(byte) || t == typeof(sbyte) ? 1 : t == typeof(short) || t == typeof(ushort) || t == typeof(char) ? 2 : t == typeof(int) || t == typeof(uint) || t == typeof(float) ? 4 : 8 : Math.Max(1, Of(t).size);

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
        Table("kinds by owner", held, k => k.owner + ": " + k.kind);
    }
}
