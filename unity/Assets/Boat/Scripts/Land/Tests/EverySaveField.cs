using System.Collections;
using System.Collections.Generic;
using System.Reflection;

// A save of today's version with every field the save writes set to something other than its type's default, into every list's one item (B470), filled by the fields the save's text is written from, so a field added later is filled too, its numbers exact in binary so the two writers' digits cannot part (Save/CLAUDE.md, Grisu); and the fields of a save read back that are at their default. The core's save tests and the Editor's SaveTests both use it.
public static class EverySaveField
{
    public static IEnumerable<FieldInfo> Written(System.Type type)
    {
        var chain = new List<System.Type>();
        for (var t = type; t != null && t != typeof(object) && t != typeof(System.ValueType); t = t.BaseType) chain.Insert(0, t);
        foreach (var t in chain)
            foreach (var f in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
                if (!f.IsNotSerialized && !f.IsInitOnly) yield return f;
    }

    public static System.Type ItemOf(System.Type type) => type.IsArray ? type.GetElementType() : type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>) ? type.GetGenericArguments()[0] : null;

    public static SaveGame Filled()
    {
        int n = 0;
        var save = (SaveGame)Fill(typeof(SaveGame), ref n);
        save.version = SaveGame.Version;
        return save;
    }

    static object Fill(System.Type type, ref int n)
    {
        n++;
        if (type == typeof(bool)) return true;
        if (type == typeof(int)) return n + 1;
        if (type == typeof(long)) return ((long)n << 33) + 7;
        if (type == typeof(float)) return n * 0.25f + 0.5f;
        if (type == typeof(double)) return n * 1024.125 + 0.5;
        if (type == typeof(string)) return $"field {n}: a \"quoted\" \\ line\nand the next";
        if (ItemOf(type) is System.Type item)
        {
            var one = Fill(item, ref n);
            if (type.IsArray)
            {
                var a = System.Array.CreateInstance(item, 1);
                a.SetValue(one, 0);
                return a;
            }
            var list = (IList)System.Activator.CreateInstance(type);
            list.Add(one);
            return list;
        }
        var value = System.Activator.CreateInstance(type);
        foreach (var f in Written(type)) f.SetValue(value, Fill(f.FieldType, ref n));
        return value;
    }

    public static List<string> AtDefault(object value)
    {
        var found = new List<string>();
        Look(value, value.GetType(), "save", found);
        return found;
    }

    static void Look(object value, System.Type type, string path, List<string> found)
    {
        if (value == null) { found.Add(path); return; }
        if (type.IsPrimitive) { if (value.Equals(System.Activator.CreateInstance(type))) found.Add(path); return; }
        if (type == typeof(string)) { if (((string)value).Length == 0) found.Add(path); return; }
        if (ItemOf(type) is System.Type item)
        {
            var list = (IList)value;
            if (list.Count == 0) found.Add(path + "[]");
            for (int i = 0; i < list.Count; i++) Look(list[i], item, $"{path}[{i}]", found);
            return;
        }
        foreach (var f in Written(type)) Look(f.GetValue(value), f.FieldType, path + "." + f.Name, found);
    }
}
