using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

// Two saves set side by side field by field (B472): a save written, loaded and saved again at once must come back the same, so every field that differs is named with both values ("ownRafts[0].tiedTo: 3 saved, -1 after"), into every list's items, by the fields the save's text is written from. A field the run expects to move by itself is ignored by its path (lists' indices written [], as "when" or "crew[].yaw"), and a number may be given a tolerance by its path or the path of the field holding it ("ownRafts[].at" for a raft's place).
public static class SaveCompare
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string Shape(string path) => Regex.Replace(path, @"\[\d+\]", "[]");

    public static List<string> Differences(SaveGame saved, SaveGame after, ICollection<string> ignored = null, IReadOnlyDictionary<string, double> near = null)
    {
        var found = new List<string>();
        Compare(saved, after, typeof(SaveGame), "", ignored ?? new List<string>(), near ?? new Dictionary<string, double>(), found);
        return found;
    }

    static IEnumerable<FieldInfo> Fields(System.Type type)
    {
        var chain = new List<System.Type>();
        for (var t = type; t != null && t != typeof(object) && t != typeof(System.ValueType); t = t.BaseType) chain.Insert(0, t);
        foreach (var t in chain)
            foreach (var f in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
                if (!f.IsNotSerialized && !f.IsInitOnly) yield return f;
    }

    static System.Type ItemOf(System.Type type) => type.IsArray ? type.GetElementType() : type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>) ? type.GetGenericArguments()[0] : null;

    static double Tolerance(string shape, IReadOnlyDictionary<string, double> near)
    {
        string p = shape;
        while (true)
        {
            if (near.TryGetValue(p, out double t)) return t;
            int dot = p.LastIndexOf('.');
            if (dot <= 0) return 0.0;
            p = p.Substring(0, dot);
        }
    }

    static string Said(object v) => v switch
    {
        null => "none",
        string s => "\"" + s.Replace("\n", "\\n") + "\"",
        float f => f.ToString("R", Inv),
        double d => d.ToString("R", Inv),
        bool b => b ? "true" : "false",
        _ => System.Convert.ToString(v, Inv),
    };

    static void Compare(object a, object b, System.Type type, string path, ICollection<string> ignored, IReadOnlyDictionary<string, double> near, List<string> found)
    {
        string shape = Shape(path);
        if (path.Length > 0 && ignored.Contains(shape)) return;
        if (type == typeof(float) || type == typeof(double))
        {
            double x = System.Convert.ToDouble(a, Inv), y = System.Convert.ToDouble(b, Inv);
            if (x.Equals(y) || System.Math.Abs(x - y) <= Tolerance(shape, near)) return;
            found.Add($"{path}: {Said(a)} saved, {Said(b)} after");
            return;
        }
        if (type.IsPrimitive || type == typeof(string))
        {
            if (type == typeof(string) && (a as string ?? "") == (b as string ?? "")) return;
            if (type != typeof(string) && Equals(a, b)) return;
            found.Add($"{path}: {Said(a)} saved, {Said(b)} after");
            return;
        }
        if (ItemOf(type) is System.Type item)
        {
            var x = a as IList;
            var y = b as IList;
            int nx = x?.Count ?? 0, ny = y?.Count ?? 0;
            if (nx != ny) found.Add($"{path}: {nx} saved, {ny} after");
            for (int i = 0; i < System.Math.Min(nx, ny); i++) Compare(x[i], y[i], item, $"{path}[{i}]", ignored, near, found);
            return;
        }
        a ??= System.Activator.CreateInstance(type);
        b ??= System.Activator.CreateInstance(type);
        foreach (var f in Fields(type)) Compare(f.GetValue(a), f.GetValue(b), f.FieldType, path.Length > 0 ? path + "." + f.Name : f.Name, ignored, near, found);
    }
}
