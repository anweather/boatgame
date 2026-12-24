using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using static KeptGraph;

// Where every object of the static catalogs stands in them (T124: the biomes, site kinds, sights and city themes), found once and the same as long as the build is: a root field and the steps from it; the way back to the object, and a sum of its plain fields that tells whether it is still the one written.
internal static class KeptCatalogs
{
    const BindingFlags Shared = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    static readonly Lazy<List<FieldInfo>> roots = new(Roots);
    static readonly Lazy<Dictionary<object, (int root, int[] steps)>> places = new(() => PlacesFrom(roots.Value));

    public static Dictionary<object, (int root, int[] steps)> Places => places.Value;

    static List<FieldInfo> Roots()
    {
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
        return found;
    }

    static Dictionary<object, (int root, int[] steps)> PlacesFrom(List<FieldInfo> roots)
    {
        var places = new Dictionary<object, (int, int[])>(ReferenceComparer.Instance);
        var queue = new Queue<(object o, int root, int[] steps)>();
        for (int r = 0; r < roots.Count; r++)
        {
            var v = roots[r].GetValue(null);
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
        return places;
    }

    static int[] Then(int[] steps, int k)
    {
        var next = new int[steps.Length + 1];
        Array.Copy(steps, next, steps.Length);
        next[steps.Length] = k;
        return next;
    }

    public static object Follow(int root, int[] steps)
    {
        if (root < 0 || root >= roots.Value.Count) throw new KeptGraphRefused("a catalog that is not there");
        object o = roots.Value[root].GetValue(null);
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

    public static int Shallow(object o)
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
}
