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
    internal const byte Null = 0, Seen = 1, Fresh = 2, Catalogued = 3;
    internal const byte ComparerDefault = 0, ComparerOrdinal = 1, ComparerOrdinalIgnoreCase = 2;
    const BindingFlags Own = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    public static readonly Type[] Catalogs = { typeof(Biomes), typeof(SiteTypes), typeof(SightTypes), typeof(CityThemes), typeof(CityPlanRules) };

    static readonly Dictionary<Type, FieldInfo[]> fieldsOf = new();

    public static byte[] Write(object graph)
    {
        var w = new KeptGraphWriter();
        w.Value(graph, typeof(object));
        return w.Bytes();
    }

    public static object Read(byte[] bytes) => new KeptGraphReader(bytes).Value(typeof(object));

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

    internal static string NameOf(MethodInfo method) => method.Name + "(" + string.Join(",", Array.ConvertAll(method.GetParameters(), p => p.ParameterType.ToString())) + ")";

    internal static MethodInfo MethodNamed(Type owner, string name) => Array.Find(owner.GetMethods(Own | BindingFlags.Static), m => NameOf(m) == name) ?? throw new KeptGraphRefused("a delegate's method this build does not have");

    internal static bool Plain(Type t) => t.IsPrimitive || t.IsEnum;

    internal static bool IsGeneric(Type t, Type definition) => t.IsGenericType && t.GetGenericTypeDefinition() == definition;

    internal static bool OwnType(Type t) => t.Assembly == typeof(KeptGraph).Assembly || t.Assembly == typeof(Seeded).Assembly || t.IsValueType && t.Assembly == typeof(UnityEngine.Vector2).Assembly;

    internal static bool IsQueue(Type t) => t.FullName.StartsWith("System.Collections.Generic.Queue`1");

    internal static void Refuse(Type t)
    {
        if (typeof(MemberInfo).IsAssignableFrom(t) || t.IsPointer || t == typeof(IntPtr) || t == typeof(UIntPtr) || typeof(System.Threading.WaitHandle).IsAssignableFrom(t) || typeof(System.Threading.Tasks.Task).IsAssignableFrom(t) || typeof(Stream).IsAssignableFrom(t)) throw new KeptGraphRefused("a " + t.FullName + " cannot be kept");
        if (t.IsArray && t.GetArrayRank() != 1) throw new KeptGraphRefused("an array of more than one rank");
        if (t != typeof(string) && !OwnType(t) && !t.IsArray && !t.IsValueType && t != typeof(object) && !IsGeneric(t, typeof(List<>)) && !IsGeneric(t, typeof(Dictionary<,>)) && !IsGeneric(t, typeof(HashSet<>)) && !typeof(Delegate).IsAssignableFrom(t) && !(t.IsGenericType && IsQueue(t)))
            throw new KeptGraphRefused("a " + t.FullName + " cannot be kept");
    }

    internal sealed class ReferenceComparer : IEqualityComparer<object>
    {
        public static readonly ReferenceComparer Instance = new();
        public new bool Equals(object a, object b) => ReferenceEquals(a, b);
        public int GetHashCode(object o) => RuntimeHelpers.GetHashCode(o);
    }

}
