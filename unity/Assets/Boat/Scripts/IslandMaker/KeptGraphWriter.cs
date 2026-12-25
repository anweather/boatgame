using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using static KeptGraph;

// An island's objects written to bytes (T124): each object once, the next time by its number, a catalog's own object by where it stands in its catalog.
internal sealed class KeptGraphWriter
{
    readonly MemoryStream stream = new();
    readonly BinaryWriter w;
    readonly Dictionary<object, int> ids = new(ReferenceComparer.Instance);
    readonly Dictionary<Type, int> types = new();
    readonly Dictionary<object, (int root, int[] steps)> catalogued = KeptCatalogs.Places;

    public KeptGraphWriter() => w = new BinaryWriter(stream);

    public byte[] Bytes()
    {
        w.Flush();
        return stream.ToArray();
    }

    void TypeOf(Type t)
    {
        if (types.TryGetValue(t, out int id))
        {
            w.Write(id);
            return;
        }
        types[t] = types.Count;
        w.Write(-1);
        w.Write(t.AssemblyQualifiedName);
    }

    public void Value(object v, Type declared)
    {
        if (declared.IsValueType && !IsGeneric(declared, typeof(Nullable<>)))
        {
            Inline(v, declared);
            return;
        }
        if (v == null)
        {
            w.Write(Null);
            return;
        }
        var t = v.GetType();
        if (t.IsValueType)
        {
            w.Write(Fresh);
            TypeOf(t);
            Inline(v, t);
            return;
        }
        if (ids.TryGetValue(v, out int seen))
        {
            w.Write(Seen);
            w.Write(seen);
            return;
        }
        if (catalogued.TryGetValue(v, out var place))
        {
            ids[v] = ids.Count;
            w.Write(Catalogued);
            w.Write(place.root);
            w.Write(place.steps.Length);
            foreach (int k in place.steps) w.Write(k);
            w.Write(KeptCatalogs.Shallow(v));
            return;
        }
        Refuse(t);
        ids[v] = ids.Count;
        w.Write(Fresh);
        TypeOf(t);
        Body(v, t);
    }

    void Inline(object v, Type t)
    {
        if (t.IsEnum) t = Enum.GetUnderlyingType(t);
        if (t == typeof(float)) w.Write((float)v);
        else if (t == typeof(int)) w.Write((int)v);
        else if (t == typeof(bool)) w.Write((bool)v);
        else if (t == typeof(double)) w.Write((double)v);
        else if (t == typeof(long)) w.Write((long)v);
        else if (t == typeof(byte)) w.Write((byte)v);
        else if (t == typeof(short)) w.Write((short)v);
        else if (t == typeof(uint)) w.Write((uint)v);
        else if (t == typeof(ulong)) w.Write((ulong)v);
        else if (t == typeof(ushort)) w.Write((ushort)v);
        else if (t == typeof(sbyte)) w.Write((sbyte)v);
        else if (t == typeof(char)) w.Write((char)v);
        else if (t.IsPrimitive) throw new KeptGraphRefused("a " + t.FullName + " cannot be kept");
        else
        {
            Refuse(t);
            foreach (var f in FieldsOf(t)) Value(f.GetValue(v), f.FieldType);
        }
    }

    void Comparer(object comparer, Type element)
    {
        var standard = typeof(EqualityComparer<>).MakeGenericType(element).GetProperty("Default").GetValue(null);
        if (comparer == null || ReferenceEquals(comparer, standard) || comparer.GetType() == standard.GetType()) w.Write(ComparerDefault);
        else if (ReferenceEquals(comparer, StringComparer.Ordinal)) w.Write(ComparerOrdinal);
        else if (ReferenceEquals(comparer, StringComparer.OrdinalIgnoreCase)) w.Write(ComparerOrdinalIgnoreCase);
        else throw new KeptGraphRefused("a set or dictionary with a comparer of its own");
    }

    void Body(object v, Type t)
    {
        if (v is string s) w.Write(s);
        else if (t.IsArray) Items((Array)v, t.GetElementType());
        else if (v is Delegate d) Call(d);
        else if (IsGeneric(t, typeof(List<>)))
        {
            w.Write(((IList)v).Count);
            All((IList)v, t.GetGenericArguments()[0]);
        }
        else if (IsGeneric(t, typeof(Dictionary<,>))) Pairs((IDictionary)v, t);
        else if (IsGeneric(t, typeof(HashSet<>)))
        {
            Comparer(t.GetProperty("Comparer").GetValue(v), t.GetGenericArguments()[0]);
            w.Write((int)t.GetProperty("Count").GetValue(v));
            All((IEnumerable)v, t.GetGenericArguments()[0]);
        }
        else if (IsQueue(t))
        {
            w.Write(((ICollection)v).Count);
            All((IEnumerable)v, t.GetGenericArguments()[0]);
        }
        else if (t != typeof(object))
            foreach (var f in FieldsOf(t)) Value(f.GetValue(v), f.FieldType);
    }

    void All(IEnumerable items, Type element)
    {
        foreach (var x in items) Value(x, element);
    }

    void Items(Array a, Type element)
    {
        w.Write(a.Length);
        if (element == typeof(float)) foreach (float x in (float[])a) w.Write(x);
        else if (element == typeof(int)) foreach (int x in (int[])a) w.Write(x);
        else if (element == typeof(bool)) foreach (bool x in (bool[])a) w.Write(x);
        else if (element == typeof(byte)) w.Write((byte[])a);
        else All(a, element);
    }

    void Call(Delegate d)
    {
        if (d.GetInvocationList().Length != 1) throw new KeptGraphRefused("a delegate of more than one call");
        Value(d.Target, typeof(object));
        TypeOf(d.Method.DeclaringType);
        w.Write(d.Method.MetadataToken);
    }

    void Pairs(IDictionary dict, Type t)
    {
        var args = t.GetGenericArguments();
        Comparer(t.GetProperty("Comparer").GetValue(dict), args[0]);
        w.Write(dict.Count);
        var e = dict.GetEnumerator();
        while (e.MoveNext())
        {
            Value(e.Key, args[0]);
            Value(e.Value, args[1]);
        }
    }
}
