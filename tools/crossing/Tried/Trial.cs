using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text;
using UnityEngine;

// The questions put to one file's public static functions: a few sets of things to hand each, made up from its parameters' types; what .NET answers, every answer laid flat as floats (a whole number as its two halves); and the same questions as C#, to be turned. A question that throws or is answered otherwise the second time (it keeps something between) is left out, and so is the rest of a function once it is slow; three are never asked (NeverEnd), for with a step or a growth of nothing they walk for ever and take all the memory there is.
public sealed class Trial
{
    public const int Questions = 8, Longest = 64, Slowest = 100;
    const BindingFlags Any = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
    public readonly string name;
    public readonly List<Asked> asked = new();
    public sealed record Asked(string name, string of, string body, float[] answers);

    Trial(string name) => this.name = name;

    public static Trial Of(string name, IEnumerable<Type> types)
    {
        var trial = new Trial(name);
        foreach (var type in types)
            foreach (var method in type.GetMethods(Any).OrderBy(m => m.ToString(), StringComparer.Ordinal))
                if (!NeverEnd.Contains($"{type.Name}.{method.Name}") && !method.IsGenericMethod && !method.IsSpecialName && method.GetParameters().All(p => Made(Bare(p.ParameterType), 0) || p.IsOut && Told(Bare(p.ParameterType), 0)) && (Told(method.ReturnType, 0) || method.GetParameters().Any(p => p.ParameterType.IsByRef && !p.IsIn && Told(Bare(p.ParameterType), 0))))
                    trial.Ask(method);
        return trial;
    }

    static readonly HashSet<string> NeverEnd = new() { "SeaRings.Stops", "CharmCasting.LandsAlong", "TestGround.Lines" };

    static Type Bare(Type t) => t.IsByRef ? t.GetElementType() : t;

    static FieldInfo[] Parts(Type t) => t.GetFields(BindingFlags.Public | BindingFlags.Instance).OrderBy(f => f.MetadataToken).ToArray();

    static bool Plain(Type t) => t == typeof(float) || t == typeof(int) || t == typeof(bool) || t == typeof(string);

    static bool Whole(Type t) => t.IsValueType && !t.IsPrimitive && !t.IsEnum && !t.IsGenericType && t.GetFields(BindingFlags.NonPublic | BindingFlags.Instance).Length == 0 && Parts(t).Length > 0;

    static bool Made(Type t, int deep) => deep < 4 && (Plain(t) || t.IsEnum && Enum.GetUnderlyingType(t) == typeof(int) && t.IsVisible || t.IsArray && t.GetArrayRank() == 1 && Made(t.GetElementType(), deep + 1)
        || t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>) && Made(t.GetGenericArguments()[0], deep + 1)
        || Whole(t) && t.IsVisible && Parts(t).All(f => !f.IsInitOnly && Made(f.FieldType, deep + 1)));

    static bool Told(Type t, int deep) => deep < 4 && (Plain(t) || t.IsEnum || t.IsArray && t.GetArrayRank() == 1 && Told(t.GetElementType(), deep + 1)
        || t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>) && Told(t.GetGenericArguments()[0], deep + 1)
        || t.IsGenericType && t.FullName.StartsWith("System.ValueTuple`") && Parts(t).All(f => Told(f.FieldType, deep + 1))
        || Whole(t) && t.IsVisible && Parts(t).All(f => Told(f.FieldType, deep + 1)));

    static readonly string[] words = { "the rope", "No.", "A storm-lamp costs four shells; mind it!", "", "Tonos" };

    static object Thing(Type t, System.Random dice, int question)
    {
        if (t == typeof(float)) return dice.Next(6) switch { 0 => 0f, 1 => 1f, 2 => (float)dice.NextDouble(), 3 => (float)(dice.NextDouble() * 2 - 1), 4 => (float)(dice.NextDouble() * 20), _ => (float)(dice.NextDouble() * 200 - 100) };
        if (t == typeof(int)) return question == 0 ? 1 : dice.Next(4) == 0 ? dice.Next(-3, 1) : dice.Next(0, 13);
        if (t == typeof(bool)) return dice.Next(2) == 0;
        if (t == typeof(string)) return words[dice.Next(words.Length)];
        if (t.IsEnum) { var kinds = Enum.GetValues(t); return kinds.GetValue(dice.Next(kinds.Length)); }
        if (t == typeof(Quaternion)) { var q = new Vector4((float)dice.NextDouble() - 0.5f, (float)dice.NextDouble() - 0.5f, (float)dice.NextDouble() - 0.5f, 0.5f + (float)dice.NextDouble()); float far = Mathf.Sqrt(q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w); return new Quaternion(q.x / far, q.y / far, q.z / far, q.w / far); }
        if (t.IsArray)
        {
            var made = Array.CreateInstance(t.GetElementType(), 2 + dice.Next(5));
            for (int i = 0; i < made.Length; i++) made.SetValue(Thing(t.GetElementType(), dice, question), i);
            return made;
        }
        if (t.IsGenericType)
        {
            var made = (IList)Activator.CreateInstance(t);
            for (int i = 2 + dice.Next(5); i > 0; i--) made.Add(Thing(t.GetGenericArguments()[0], dice, question));
            return made;
        }
        object whole = Activator.CreateInstance(t);
        foreach (var f in Parts(t)) f.SetValue(whole, Thing(f.FieldType, dice, question));
        return whole;
    }

    static string Name(Type t) => t == typeof(float) ? "float" : t == typeof(int) ? "int" : t == typeof(bool) ? "bool" : t == typeof(string) ? "string"
        : t.IsArray ? Name(t.GetElementType()) + "[]" : t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>) ? $"System.Collections.Generic.List<{Name(t.GetGenericArguments()[0])}>"
        : t.IsGenericType ? "(" + string.Join(", ", t.GetGenericArguments().Select(Name)) + ")" : "global::" + t.FullName.Replace('+', '.');

    static string Said(object v)
    {
        var t = v.GetType();
        if (v is float f) return "(" + f.ToString("R", CultureInfo.InvariantCulture) + "f)";
        if (v is int n) return $"({n})";
        if (v is bool b) return b ? "true" : "false";
        if (v is string s) return "\"" + s + "\"";
        if (t.IsEnum) return $"({Name(t)})({(int)v})";
        if (t.IsArray) return $"new {Name(t)} {{ {string.Join(", ", ((IEnumerable)v).Cast<object>().Select(Said))} }}";
        if (t.IsGenericType) return $"new {Name(t)} {{ {string.Join(", ", ((IEnumerable)v).Cast<object>().Select(Said))} }}";
        if (v is Quaternion q) return $"new Quaternion({Said(q.x)}, {Said(q.y)}, {Said(q.z)}, {Said(q.w)})";
        return $"new {Name(t)} {{ {string.Join(", ", Parts(t).Select(p => $"{p.Name} = {Said(p.GetValue(v))}"))} }}";
    }

    static void Flat(object v, Type t, List<float> into)
    {
        if (t == typeof(float)) into.Add((float)v);
        else if (t == typeof(bool)) into.Add((bool)v ? 1f : 0f);
        else if (t == typeof(int) || t.IsEnum) { int n = Convert.ToInt32(v); into.Add(n >> 16); into.Add(n & 0xffff); }
        else if (t == typeof(string)) { var s = (string)v; into.Add(s == null ? -1f : s.Length); if (s != null) for (int i = 0; i < s.Length && i < Longest; i++) into.Add(s[i]); }
        else if (v is IList many) { into.Add(many.Count); for (int i = 0; i < many.Count && i < Longest; i++) Flat(many[i], many.GetType().IsArray ? t.GetElementType() : t.GetGenericArguments()[0], into); }
        else if (v == null) into.Add(-1f);
        else foreach (var f in Parts(t)) Flat(f.GetValue(v), f.FieldType, into);
    }

    static void Lay(string v, Type t, StringBuilder into, string pad, int deep)
    {
        string i = "i" + deep;
        if (t == typeof(float)) into.Append($"{pad}all.Add({v});\n");
        else if (t == typeof(bool)) into.Append($"{pad}all.Add({v} ? 1f : 0f);\n");
        else if (t == typeof(int)) into.Append($"{pad}all.Add((float)({v} >> 16));\n{pad}all.Add((float)({v} & 0xffff));\n");
        else if (t.IsEnum) into.Append($"{pad}all.Add((float)((int){v} >> 16));\n{pad}all.Add((float)((int){v} & 0xffff));\n");
        else if (t == typeof(string)) into.Append($"{pad}if ({v} == null) all.Add(-1f);\n{pad}else\n{pad}{{\n{pad}    all.Add((float){v}.Length);\n{pad}    for (int {i} = 0; {i} < {v}.Length && {i} < {Longest}; {i}++) all.Add((float){v}[{i}]);\n{pad}}}\n");
        else if (t.IsArray || t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>))
        {
            string many = t.IsArray ? "Length" : "Count";
            into.Append($"{pad}if ({v} == null) all.Add(-1f);\n{pad}else\n{pad}{{\n{pad}    all.Add((float){v}.{many});\n{pad}    for (int {i} = 0; {i} < {v}.{many} && {i} < {Longest}; {i}++)\n{pad}    {{\n{pad}        var e{deep} = {v}[{i}];\n");
            Lay("e" + deep, t.IsArray ? t.GetElementType() : t.GetGenericArguments()[0], into, pad + "        ", deep + 1);
            into.Append($"{pad}    }}\n{pad}}}\n");
        }
        else foreach (var f in Parts(t)) Lay($"{v}.{f.Name}", f.FieldType, into, pad, deep);
    }

    static float[] Answer(MethodInfo m, object[] given)
    {
        object back = m.Invoke(null, given);
        var all = new List<float>();
        if (Told(m.ReturnType, 0)) Flat(back, m.ReturnType, all);
        var takes = m.GetParameters();
        for (int i = 0; i < takes.Length; i++) if (takes[i].ParameterType.IsByRef && !takes[i].IsIn && Told(Bare(takes[i].ParameterType), 0)) Flat(given[i], Bare(takes[i].ParameterType), all);
        return all.ToArray();
    }

    static T InTime<T>(Func<T> work, out bool slow) where T : class
    {
        T made = null;
        var thread = new Thread(() => { try { made = work(); } catch { } }, 1 << 20) { IsBackground = true };
        thread.Start();
        slow = !thread.Join(Slowest);
        return slow ? null : made;
    }

    void Ask(MethodInfo m)
    {
        var takes = m.GetParameters();
        for (int question = 0; question < (takes.Length == 0 ? 1 : Questions); question++)
        {
            object[] Given()
            {
                var dice = new System.Random(question * 7919 + m.Name.Sum(c => c));
                return takes.Select(p => p.IsOut ? null : Thing(Bare(p.ParameterType), dice, question)).ToArray();
            }
            var first = InTime(() => Answer(m, Given()), out bool slow);
            if (slow) break;
            if (first == null) continue;
            var again = InTime(() => Answer(m, Given()), out _);
            if (again == null || first.Length == 0 || !first.Select(BitConverter.SingleToInt32Bits).SequenceEqual(again.Select(BitConverter.SingleToInt32Bits))) continue;
            var body = new StringBuilder();
            var given = Given();
            for (int i = 0; i < takes.Length; i++) body.Append($"        {Name(Bare(takes[i].ParameterType))} a{i}{(takes[i].IsOut ? "" : " = " + Said(given[i]))};\n");
            string call = $"{Name(m.DeclaringType)}.{m.Name}({string.Join(", ", takes.Select((p, i) => (p.IsOut ? "out " : p.ParameterType.IsByRef && !p.IsIn ? "ref " : "") + "a" + i))})";
            bool told = Told(m.ReturnType, 0);
            body.Append(told ? $"        var back = {call};\n" : $"        {call};\n");
            if (told) Lay("back", m.ReturnType, body, "        ", 0);
            for (int i = 0; i < takes.Length; i++) if (takes[i].ParameterType.IsByRef && !takes[i].IsIn && Told(Bare(takes[i].ParameterType), 0)) Lay("a" + i, Bare(takes[i].ParameterType), body, "        ", 0);
            asked.Add(new Asked("Q" + asked.Count, $"{m.DeclaringType.Name}.{m.Name}", body.ToString(), first));
        }
    }

    public string Source() => $"using UnityEngine;\npublic static class {name}\n{{\n" + string.Concat(asked.Select(a => $"    public static System.Collections.Generic.List<float> {a.name}()\n    {{\n        var all = new System.Collections.Generic.List<float>();\n{a.body}        return all;\n    }}\n")) + "}\n";
}
