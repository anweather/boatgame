using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using static KeptGraph;

// An island's objects read back from the bytes KeptGraphWriter wrote (T124), in the order they were written; what does not fit this build is refused.
internal sealed class KeptGraphReader
{
    readonly BinaryReader r;
    readonly List<object> objects = new();
    readonly List<Type> types = new();

    public KeptGraphReader(byte[] bytes) => r = new BinaryReader(new MemoryStream(bytes));

    Type TypeOf()
    {
        int id = r.ReadInt32();
        if (id >= 0) return types[id];
        var t = Type.GetType(r.ReadString());
        if (t == null) throw new KeptGraphRefused("a kind of thing this build does not have");
        types.Add(t);
        return t;
    }

    public object Value(Type declared)
    {
        if (declared.IsValueType && !IsGeneric(declared, typeof(Nullable<>))) return Inline(declared);
        byte tag = r.ReadByte();
        if (tag == Null) return null;
        if (tag == Seen) return objects[r.ReadInt32()];
        if (tag == Catalogued)
        {
            int root = r.ReadInt32();
            var steps = new int[r.ReadInt32()];
            for (int k = 0; k < steps.Length; k++) steps[k] = r.ReadInt32();
            int shallow = r.ReadInt32();
            var o = KeptCatalogs.Follow(root, steps);
            if (o == null || KeptCatalogs.Shallow(o) != shallow) throw new KeptGraphRefused("a catalog's entry that changed");
            objects.Add(o);
            return o;
        }
        if (tag != Fresh) throw new KeptGraphRefused("bytes out of step");
        var t = TypeOf();
        if (t.IsValueType) return Inline(t);
        return Body(t);
    }

    object Inline(Type t)
    {
        var under = t.IsEnum ? Enum.GetUnderlyingType(t) : t;
        object v;
        if (under == typeof(float)) v = r.ReadSingle();
        else if (under == typeof(int)) v = r.ReadInt32();
        else if (under == typeof(bool)) v = r.ReadBoolean();
        else if (under == typeof(double)) v = r.ReadDouble();
        else if (under == typeof(long)) v = r.ReadInt64();
        else if (under == typeof(byte)) v = r.ReadByte();
        else if (under == typeof(short)) v = r.ReadInt16();
        else if (under == typeof(uint)) v = r.ReadUInt32();
        else if (under == typeof(ulong)) v = r.ReadUInt64();
        else if (under == typeof(ushort)) v = r.ReadUInt16();
        else if (under == typeof(sbyte)) v = r.ReadSByte();
        else if (under == typeof(char)) v = r.ReadChar();
        else
        {
            var box = RuntimeHelpers.GetUninitializedObject(t);
            foreach (var f in FieldsOf(t)) f.SetValue(box, Value(f.FieldType));
            return box;
        }
        return t.IsEnum ? Enum.ToObject(t, v) : v;
    }

    object ComparerFor(Type element)
    {
        byte kind = r.ReadByte();
        if (kind == ComparerOrdinal) return StringComparer.Ordinal;
        if (kind == ComparerOrdinalIgnoreCase) return StringComparer.OrdinalIgnoreCase;
        return null;
    }

    object Body(Type t)
    {
        if (t == typeof(string)) return Known(r.ReadString());
        if (t.IsArray) return Items(t.GetElementType());
        if (typeof(Delegate).IsAssignableFrom(t)) return Call(t);
        if (IsGeneric(t, typeof(List<>))) return Listed(t);
        if (IsGeneric(t, typeof(Dictionary<,>))) return Pairs(t);
        if (IsGeneric(t, typeof(HashSet<>))) return Filled(t, With(t, ComparerFor(t.GetGenericArguments()[0])), "Add");
        if (IsQueue(t)) return Filled(t, With(t, null), "Enqueue");
        if (t == typeof(object)) return Known(new object());
        var o = Known(RuntimeHelpers.GetUninitializedObject(t));
        foreach (var f in FieldsOf(t)) f.SetValue(o, Value(f.FieldType));
        return o;
    }

    object Known(object o)
    {
        objects.Add(o);
        return o;
    }

    object With(Type t, object comparer) => Known(comparer == null ? Activator.CreateInstance(t) : Activator.CreateInstance(t, comparer));

    object Items(Type element)
    {
        int n = r.ReadInt32();
        var a = Array.CreateInstance(element, n);
        objects.Add(a);
        if (element == typeof(float)) for (int k = 0; k < n; k++) ((float[])a)[k] = r.ReadSingle();
        else if (element == typeof(int)) for (int k = 0; k < n; k++) ((int[])a)[k] = r.ReadInt32();
        else if (element == typeof(bool)) for (int k = 0; k < n; k++) ((bool[])a)[k] = r.ReadBoolean();
        else if (element == typeof(byte)) r.Read((byte[])a, 0, n);
        else for (int k = 0; k < n; k++) a.SetValue(Value(element), k);
        return a;
    }

    object Call(Type t)
    {
        int at = objects.Count;
        objects.Add(null);
        var target = Value(typeof(object));
        var owner = TypeOf();
        var method = owner.Module.ResolveMethod(r.ReadInt32()) as MethodInfo;
        if (method == null) throw new KeptGraphRefused("a delegate's method this build does not have");
        return objects[at] = method.IsStatic ? Delegate.CreateDelegate(t, method) : Delegate.CreateDelegate(t, target, method);
    }

    object Listed(Type t)
    {
        int n = r.ReadInt32();
        var list = (IList)Known(Activator.CreateInstance(t, n));
        for (int k = 0; k < n; k++) list.Add(Value(t.GetGenericArguments()[0]));
        return list;
    }

    object Pairs(Type t)
    {
        var args = t.GetGenericArguments();
        var dict = (IDictionary)With(t, ComparerFor(args[0]));
        int n = r.ReadInt32();
        for (int k = 0; k < n; k++)
        {
            var key = Value(args[0]);
            dict.Add(key, Value(args[1]));
        }
        return dict;
    }

    object Filled(Type t, object into, string add)
    {
        var one = t.GetMethod(add);
        int n = r.ReadInt32();
        for (int k = 0; k < n; k++) one.Invoke(into, new[] { Value(t.GetGenericArguments()[0]) });
        return into;
    }
}
