// A made island's objects written to bytes and read back as the same objects (T124, the island cache): every field of every object, its floats bit for bit, shared objects shared again, lists, arrays, dictionaries, sets and delegates kept, and an object of the static catalogs (the biomes, site kinds, sights and city themes) written as where it stands in its catalog and read back as that very object. What it cannot keep it refuses (`KeptGraph.Refused`), so the island is made instead. Bytes are only read back by the build that wrote them.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;

public sealed class KeptGraphRefused : Exception
{
    public KeptGraphRefused(string why) : base(why) { }
}

public static class KeptGraph
{
    const byte Null = 0, Seen = 1, Fresh = 2, Catalogued = 3;
    const byte ComparerDefault = 0, ComparerOrdinal = 1, ComparerOrdinalIgnoreCase = 2;
    const BindingFlags Own = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
    const BindingFlags Shared = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    public static readonly Type[] Catalogs = { typeof(Biomes), typeof(SiteTypes), typeof(SightTypes), typeof(CityThemes), typeof(CityPlanRules) };

    static readonly Dictionary<Type, FieldInfo[]> fieldsOf = new();
    static Dictionary<object, (int root, int[] steps)> placesInCatalogs;
    static List<FieldInfo> roots;
    static readonly object catalogLock = new();

    public static byte[] Write(object graph)
    {
        var w = new Writer();
        w.Value(graph, typeof(object));
        return w.Bytes();
    }

    public static object Read(byte[] bytes) => new Reader(bytes).Value(typeof(object));

    public static FieldInfo[] FieldsOf(Type t)
    {
        lock (fieldsOf)
        {
            if (fieldsOf.TryGetValue(t, out var known)) return known;
            var chain = new List<Type>();
            for (var b = t; b != null && b != typeof(object) && b != typeof(ValueType); b = b.BaseType) chain.Insert(0, b);
            var all = new List<FieldInfo>();
            foreach (var b in chain)
            {
                var own = new List<FieldInfo>(b.GetFields(Own));
                own.Sort((x, y) => x.MetadataToken.CompareTo(y.MetadataToken));
                all.AddRange(own);
            }
            return fieldsOf[t] = all.ToArray();
        }
    }

    static bool Plain(Type t) => t.IsPrimitive || t.IsEnum;

    static bool IsGeneric(Type t, Type definition) => t.IsGenericType && t.GetGenericTypeDefinition() == definition;

    static bool OwnType(Type t) => t.Assembly == typeof(KeptGraph).Assembly || t.Assembly == typeof(Seeded).Assembly || t.IsValueType && t.Assembly == typeof(UnityEngine.Vector2).Assembly;

    static Dictionary<object, (int root, int[] steps)> CatalogPlaces()
    {
        lock (catalogLock)
        {
            if (placesInCatalogs != null) return placesInCatalogs;
            var places = new Dictionary<object, (int, int[])>(ReferenceComparer.Instance);
            var found = new List<FieldInfo>();
            foreach (var c in Catalogs)
            {
                var fields = new List<FieldInfo>(c.GetFields(Shared));
                fields.Sort((x, y) => x.MetadataToken.CompareTo(y.MetadataToken));
                foreach (var f in fields)
                {
                    if (f.IsLiteral || Plain(f.FieldType) || f.FieldType == typeof(string)) continue;
                    found.Add(f);
                }
            }
            var queue = new Queue<(object o, int root, int[] steps)>();
            for (int r = 0; r < found.Count; r++)
            {
                var v = found[r].GetValue(null);
                if (v != null && !v.GetType().IsValueType) queue.Enqueue((v, r, new int[0]));
            }
            while (queue.Count > 0)
            {
                var (o, root, steps) = queue.Dequeue();
                if (o is string || places.ContainsKey(o)) continue;
                places[o] = (root, steps);
                var t = o.GetType();
                if (o is IList list && (t.IsArray || IsGeneric(t, typeof(List<>))))
                {
                    var element = t.IsArray ? t.GetElementType() : t.GetGenericArguments()[0];
                    if (element.IsValueType) continue;
                    for (int k = 0; k < list.Count; k++)
                        if (list[k] != null && !list[k].GetType().IsValueType) queue.Enqueue((list[k], root, Then(steps, k)));
                    continue;
                }
                if (!OwnType(t)) continue;
                var fields = FieldsOf(t);
                for (int k = 0; k < fields.Length; k++)
                {
                    if (Plain(fields[k].FieldType) || fields[k].FieldType.IsValueType) continue;
                    var v = fields[k].GetValue(o);
                    if (v != null) queue.Enqueue((v, root, Then(steps, k)));
                }
            }
            roots = found;
            return placesInCatalogs = places;
        }
    }

    static int[] Then(int[] steps, int k)
    {
        var next = new int[steps.Length + 1];
        Array.Copy(steps, next, steps.Length);
        next[steps.Length] = k;
        return next;
    }

    static object Follow(int root, int[] steps)
    {
        CatalogPlaces();
        if (root < 0 || root >= roots.Count) throw new KeptGraphRefused("a catalog that is not there");
        object o = roots[root].GetValue(null);
        foreach (int k in steps)
        {
            if (o == null) throw new KeptGraphRefused("a catalog's entry that is not there");
            var t = o.GetType();
            if (o is IList list && (t.IsArray || IsGeneric(t, typeof(List<>))))
            {
                if (k >= list.Count) throw new KeptGraphRefused("a catalog shorter than it was");
                o = list[k];
            }
            else
            {
                var fields = FieldsOf(t);
                if (k >= fields.Length) throw new KeptGraphRefused("a catalog's entry of another shape");
                o = fields[k].GetValue(o);
            }
        }
        return o;
    }

    static int Shallow(object o)
    {
        unchecked
        {
            int h = o.GetType().FullName.GetHashCode();
            if (o is ICollection c) h = h * 31 + c.Count;
            if (OwnType(o.GetType()))
                foreach (var f in FieldsOf(o.GetType()))
                    if (f.FieldType == typeof(float)) h = h * 31 + BitConverter.ToInt32(BitConverter.GetBytes((float)f.GetValue(o)), 0);
                    else if (f.FieldType == typeof(double)) h = h * 31 + BitConverter.DoubleToInt64Bits((double)f.GetValue(o)).GetHashCode();
                    else if (Plain(f.FieldType)) h = h * 31 + Convert.ToInt64(f.GetValue(o)).GetHashCode();
                    else if (f.FieldType == typeof(string)) h = h * 31 + StableHash((string)f.GetValue(o));
            return h;
        }
    }

    static int StableHash(string s)
    {
        unchecked
        {
            if (s == null) return 0;
            int h = 17;
            foreach (char ch in s) h = h * 31 + ch;
            return h;
        }
    }

    static void Refuse(Type t)
    {
        if (typeof(MemberInfo).IsAssignableFrom(t) || t.IsPointer || t == typeof(IntPtr) || t == typeof(UIntPtr) || typeof(System.Threading.WaitHandle).IsAssignableFrom(t) || typeof(System.Threading.Tasks.Task).IsAssignableFrom(t) || typeof(Stream).IsAssignableFrom(t)) throw new KeptGraphRefused("a " + t.FullName + " cannot be kept");
        if (t.IsArray && t.GetArrayRank() != 1) throw new KeptGraphRefused("an array of more than one rank");
        if (t != typeof(string) && !OwnType(t) && !t.IsArray && !t.IsValueType && t != typeof(object) && !IsGeneric(t, typeof(List<>)) && !IsGeneric(t, typeof(Dictionary<,>)) && !IsGeneric(t, typeof(HashSet<>)) && !typeof(Delegate).IsAssignableFrom(t) && !(t.IsGenericType && t.FullName.StartsWith("System.Collections.Generic.Queue`1")))
            throw new KeptGraphRefused("a " + t.FullName + " cannot be kept");
    }

    sealed class ReferenceComparer : IEqualityComparer<object>
    {
        public static readonly ReferenceComparer Instance = new();
        public new bool Equals(object a, object b) => ReferenceEquals(a, b);
        public int GetHashCode(object o) => RuntimeHelpers.GetHashCode(o);
    }

    sealed class Writer
    {
        readonly MemoryStream stream = new();
        readonly BinaryWriter w;
        readonly Dictionary<object, int> ids = new(ReferenceComparer.Instance);
        readonly Dictionary<Type, int> types = new();
        readonly Dictionary<object, (int root, int[] steps)> catalogued = CatalogPlaces();

        public Writer() => w = new BinaryWriter(stream);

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
                w.Write(Shallow(v));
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
            if (v is string s)
            {
                w.Write(s);
                return;
            }
            if (t.IsArray)
            {
                var a = (Array)v;
                var e = t.GetElementType();
                w.Write(a.Length);
                if (e == typeof(float)) foreach (float x in (float[])a) w.Write(x);
                else if (e == typeof(int)) foreach (int x in (int[])a) w.Write(x);
                else if (e == typeof(bool)) foreach (bool x in (bool[])a) w.Write(x);
                else if (e == typeof(byte)) w.Write((byte[])a);
                else foreach (var x in a) Value(x, e);
                return;
            }
            if (v is Delegate d)
            {
                if (d.GetInvocationList().Length != 1) throw new KeptGraphRefused("a delegate of more than one call");
                Value(d.Target, typeof(object));
                TypeOf(d.Method.DeclaringType);
                w.Write(d.Method.MetadataToken);
                return;
            }
            if (IsGeneric(t, typeof(List<>)))
            {
                var list = (IList)v;
                var e = t.GetGenericArguments()[0];
                w.Write(list.Count);
                foreach (var x in list) Value(x, e);
                return;
            }
            if (IsGeneric(t, typeof(Dictionary<,>)))
            {
                var args = t.GetGenericArguments();
                Comparer(t.GetProperty("Comparer").GetValue(v), args[0]);
                var dict = (IDictionary)v;
                w.Write(dict.Count);
                var e = dict.GetEnumerator();
                while (e.MoveNext())
                {
                    Value(e.Key, args[0]);
                    Value(e.Value, args[1]);
                }
                return;
            }
            if (IsGeneric(t, typeof(HashSet<>)))
            {
                var element = t.GetGenericArguments()[0];
                Comparer(t.GetProperty("Comparer").GetValue(v), element);
                w.Write((int)t.GetProperty("Count").GetValue(v));
                foreach (var x in (IEnumerable)v) Value(x, element);
                return;
            }
            if (t.FullName.StartsWith("System.Collections.Generic.Queue`1"))
            {
                var element = t.GetGenericArguments()[0];
                var items = new List<object>();
                foreach (var x in (IEnumerable)v) items.Add(x);
                w.Write(items.Count);
                foreach (var x in items) Value(x, element);
                return;
            }
            if (t == typeof(object)) return;
            foreach (var f in FieldsOf(t)) Value(f.GetValue(v), f.FieldType);
        }
    }

    sealed class Reader
    {
        readonly BinaryReader r;
        readonly List<object> objects = new();
        readonly List<Type> types = new();

        public Reader(byte[] bytes) => r = new BinaryReader(new MemoryStream(bytes));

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
                var o = Follow(root, steps);
                if (o == null || Shallow(o) != shallow) throw new KeptGraphRefused("a catalog's entry that changed");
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
            if (t == typeof(string))
            {
                var s = r.ReadString();
                objects.Add(s);
                return s;
            }
            if (t.IsArray)
            {
                var e = t.GetElementType();
                int n = r.ReadInt32();
                var a = Array.CreateInstance(e, n);
                objects.Add(a);
                if (e == typeof(float)) for (int k = 0; k < n; k++) ((float[])a)[k] = r.ReadSingle();
                else if (e == typeof(int)) for (int k = 0; k < n; k++) ((int[])a)[k] = r.ReadInt32();
                else if (e == typeof(bool)) for (int k = 0; k < n; k++) ((bool[])a)[k] = r.ReadBoolean();
                else if (e == typeof(byte)) r.Read((byte[])a, 0, n);
                else for (int k = 0; k < n; k++) a.SetValue(Value(e), k);
                return a;
            }
            if (typeof(Delegate).IsAssignableFrom(t))
            {
                int at = objects.Count;
                objects.Add(null);
                var target = Value(typeof(object));
                var owner = TypeOf();
                var method = owner.Module.ResolveMethod(r.ReadInt32()) as MethodInfo;
                if (method == null) throw new KeptGraphRefused("a delegate's method this build does not have");
                var d = method.IsStatic ? Delegate.CreateDelegate(t, method) : Delegate.CreateDelegate(t, target, method);
                objects[at] = d;
                return d;
            }
            if (IsGeneric(t, typeof(List<>)))
            {
                var e = t.GetGenericArguments()[0];
                int n = r.ReadInt32();
                var list = (IList)Activator.CreateInstance(t, n);
                objects.Add(list);
                for (int k = 0; k < n; k++) list.Add(Value(e));
                return list;
            }
            if (IsGeneric(t, typeof(Dictionary<,>)))
            {
                var args = t.GetGenericArguments();
                var comparer = ComparerFor(args[0]);
                var dict = (IDictionary)(comparer == null ? Activator.CreateInstance(t) : Activator.CreateInstance(t, comparer));
                objects.Add(dict);
                int n = r.ReadInt32();
                for (int k = 0; k < n; k++)
                {
                    var key = Value(args[0]);
                    dict.Add(key, Value(args[1]));
                }
                return dict;
            }
            if (IsGeneric(t, typeof(HashSet<>)))
            {
                var element = t.GetGenericArguments()[0];
                var comparer = ComparerFor(element);
                var set = comparer == null ? Activator.CreateInstance(t) : Activator.CreateInstance(t, comparer);
                objects.Add(set);
                var add = t.GetMethod("Add");
                int n = r.ReadInt32();
                for (int k = 0; k < n; k++) add.Invoke(set, new[] { Value(element) });
                return set;
            }
            if (t.FullName.StartsWith("System.Collections.Generic.Queue`1"))
            {
                var element = t.GetGenericArguments()[0];
                var queue = Activator.CreateInstance(t);
                objects.Add(queue);
                var add = t.GetMethod("Enqueue");
                int n = r.ReadInt32();
                for (int k = 0; k < n; k++) add.Invoke(queue, new[] { Value(element) });
                return queue;
            }
            if (t == typeof(object))
            {
                var plain = new object();
                objects.Add(plain);
                return plain;
            }
            var o = RuntimeHelpers.GetUninitializedObject(t);
            objects.Add(o);
            foreach (var f in FieldsOf(t)) f.SetValue(o, Value(f.FieldType));
            return o;
        }
    }
}
