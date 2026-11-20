using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;

// A save's text as the core writes and reads it (B173), the twin of Unity's JSON set out on lines (UnitySaveJson): each public field in its order, four spaces a level, a whole number as 1.0, a float by the double it widens to in its shortest digits, an empty list as [], a missing object written at its defaults; reading takes what is named and leaves the rest at the defaults. SaveTests in the Editor holds the two to each other.
public sealed class SaveJson : ISaveFormat
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public string Write(SaveGame save) => Text(save);

    public SaveGame Read(string text) => (SaveGame)Into(typeof(SaveGame), new Reader(text).Whole());

    public static string Text(object value)
    {
        var r = new StringBuilder();
        WriteObject(r, value, value.GetType(), 0);
        return r.ToString();
    }

    static IEnumerable<FieldInfo> Fields(System.Type type)
    {
        var chain = new List<System.Type>();
        for (var t = type; t != null && t != typeof(object) && t != typeof(System.ValueType); t = t.BaseType) chain.Insert(0, t);
        foreach (var t in chain)
            foreach (var f in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
                if (!f.IsNotSerialized && !f.IsInitOnly) yield return f;
    }

    static void Indent(StringBuilder r, int depth) => r.Append(' ', depth * 4);

    static void WriteObject(StringBuilder r, object value, System.Type type, int depth)
    {
        value ??= System.Activator.CreateInstance(type);
        if (value is UnityEngine.ISerializationCallbackReceiver c) c.OnBeforeSerialize();
        r.Append('{');
        bool first = true;
        foreach (var f in Fields(type))
        {
            r.Append(first ? "\n" : ",\n");
            first = false;
            Indent(r, depth + 1);
            r.Append('"').Append(f.Name).Append("\": ");
            WriteValue(r, f.GetValue(value), f.FieldType, depth + 1);
        }
        if (!first)
        {
            r.Append('\n');
            Indent(r, depth);
        }
        r.Append('}');
    }

    static System.Type ItemOf(System.Type type) => type.IsArray ? type.GetElementType() : type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>) ? type.GetGenericArguments()[0] : null;

    static void WriteValue(StringBuilder r, object value, System.Type type, int depth)
    {
        if (type == typeof(bool)) r.Append((bool)value ? "true" : "false");
        else if (type == typeof(int)) r.Append(((int)value).ToString(Inv));
        else if (type == typeof(long)) r.Append(((long)value).ToString(Inv));
        else if (type == typeof(float)) r.Append(Number((float)value));
        else if (type == typeof(double)) r.Append(Number((double)value));
        else if (type == typeof(string)) Quote(r, (string)value ?? "");
        else if (ItemOf(type) is System.Type item)
        {
            var list = value as IList;
            if (list == null || list.Count == 0) { r.Append("[]"); return; }
            r.Append("[\n");
            for (int i = 0; i < list.Count; i++)
            {
                Indent(r, depth + 1);
                WriteValue(r, list[i], item, depth + 1);
                r.Append(i + 1 < list.Count ? ",\n" : "\n");
            }
            Indent(r, depth);
            r.Append(']');
        }
        else WriteObject(r, value, type, depth);
    }

    static void Quote(StringBuilder r, string s)
    {
        r.Append('"');
        foreach (char ch in s)
            switch (ch)
            {
                case '"': r.Append("\\\""); break;
                case '\\': r.Append("\\\\"); break;
                case '\n': r.Append("\\n"); break;
                case '\r': r.Append("\\r"); break;
                case '\t': r.Append("\\t"); break;
                case '\b': r.Append("\\b"); break;
                case '\f': r.Append("\\f"); break;
                default:
                    if (ch < ' ') r.Append("\\u").Append(((int)ch).ToString("X4", Inv));
                    else r.Append(ch);
                    break;
            }
        r.Append('"');
    }

    public static string Number(float v) => Number((double)v);

    public static string Number(double v)
    {
        if (double.IsNaN(v)) return "NaN";
        if (double.IsInfinity(v)) return v > 0 ? "Infinity" : "-Infinity";
        bool negative = v < 0 || (v == 0 && double.IsNegative(v));
        string sign = negative ? "-" : "";
        if (v == 0) return sign + "0.0";
        string shortest = System.Math.Abs(v).ToString("R", Inv);
        int ePlace = shortest.IndexOfAny(new[] { 'E', 'e' });
        string mantissa = ePlace < 0 ? shortest : shortest.Substring(0, ePlace);
        int exp = ePlace < 0 ? 0 : int.Parse(shortest.Substring(ePlace + 1), NumberStyles.Integer, Inv);
        int point = mantissa.IndexOf('.');
        string whole = point < 0 ? mantissa : mantissa.Substring(0, point);
        string all = whole + (point < 0 ? "" : mantissa.Substring(point + 1));
        int kk = whole.Length + exp;
        int lead = 0;
        while (lead < all.Length - 1 && all[lead] == '0') lead++;
        string d = all.Substring(lead).TrimEnd('0');
        return sign + Prettify(d, kk - lead);
    }

    static string Prettify(string d, int kk)
    {
        int length = d.Length, k = kk - length;
        if (k >= 0 && kk <= 21) return d + new string('0', k) + ".0";
        if (kk > 0 && kk <= 21) return d.Substring(0, kk) + "." + d.Substring(kk);
        if (kk > -6 && kk <= 0) return "0." + new string('0', -kk) + d;
        if (length == 1) return d + "e" + (kk - 1).ToString(Inv);
        return d.Substring(0, 1) + "." + d.Substring(1) + "e" + (kk - 1).ToString(Inv);
    }

    static object Into(System.Type type, object json)
    {
        if (json is not Dictionary<string, object> named) throw new System.FormatException("not an object");
        var value = System.Activator.CreateInstance(type);
        foreach (var f in Fields(type))
            if (named.TryGetValue(f.Name, out object v) && Value(f.FieldType, v, out object read)) f.SetValue(value, read);
        if (value is UnityEngine.ISerializationCallbackReceiver c) c.OnAfterDeserialize();
        return value;
    }

    static bool Value(System.Type type, object json, out object read)
    {
        read = null;
        if (type == typeof(bool)) { if (json is bool b) read = b; }
        else if (json is Numeral n)
        {
            if (type == typeof(int)) read = (int)n.Whole;
            else if (type == typeof(long)) read = n.Whole;
            else if (type == typeof(float)) read = (float)n.Real;
            else if (type == typeof(double)) read = n.Real;
        }
        else if (type == typeof(string)) { if (json is string s) read = s; }
        else if (ItemOf(type) is System.Type item)
        {
            if (json is not List<object> items) return false;
            var list = (IList)System.Activator.CreateInstance(typeof(List<>).MakeGenericType(item));
            foreach (var x in items)
                list.Add(Value(item, x, out object one) ? one : Default(item));
            if (!type.IsArray) read = list;
            else
            {
                var array = System.Array.CreateInstance(item, list.Count);
                list.CopyTo(array, 0);
                read = array;
            }
        }
        else if (json is Dictionary<string, object>) read = Into(type, json);
        return read != null;
    }

    static object Default(System.Type type) => type.IsValueType ? System.Activator.CreateInstance(type) : type == typeof(string) ? "" : null;

    sealed class Numeral
    {
        public readonly string text;

        public Numeral(string text) => this.text = text;

        public double Real => double.Parse(text, NumberStyles.Float, Inv);

        public long Whole => long.TryParse(text, NumberStyles.Integer, Inv, out long w) ? w : (long)Real;
    }

    sealed class Reader
    {
        readonly string s;
        int at;

        public Reader(string s) => this.s = s;

        public object Whole()
        {
            var v = Next();
            Space();
            if (at != s.Length) throw new System.FormatException("more after the end at " + at);
            return v;
        }

        void Space()
        {
            while (at < s.Length && char.IsWhiteSpace(s[at])) at++;
        }

        char Peek()
        {
            Space();
            if (at >= s.Length) throw new System.FormatException("ends early");
            return s[at];
        }

        void Take(char ch)
        {
            if (Peek() != ch) throw new System.FormatException("'" + ch + "' wanted at " + at);
            at++;
        }

        object Next()
        {
            char ch = Peek();
            if (ch == '{') return Object();
            if (ch == '[') return Array();
            if (ch == '"') return Text();
            if (Word("true")) return true;
            if (Word("false")) return false;
            if (Word("null")) return null;
            int from = at;
            while (at < s.Length && "+-.0123456789eEINaInfinity".IndexOf(s[at]) >= 0) at++;
            if (at == from) throw new System.FormatException("a value wanted at " + at);
            return new Numeral(s.Substring(from, at - from));
        }

        bool Word(string w)
        {
            if (string.CompareOrdinal(s, at, w, 0, w.Length) != 0) return false;
            at += w.Length;
            return true;
        }

        Dictionary<string, object> Object()
        {
            var o = new Dictionary<string, object>();
            Take('{');
            if (Peek() == '}') { at++; return o; }
            while (true)
            {
                string key = Text();
                Take(':');
                o[key] = Next();
                if (Peek() == ',') { at++; continue; }
                Take('}');
                return o;
            }
        }

        List<object> Array()
        {
            var a = new List<object>();
            Take('[');
            if (Peek() == ']') { at++; return a; }
            while (true)
            {
                a.Add(Next());
                if (Peek() == ',') { at++; continue; }
                Take(']');
                return a;
            }
        }

        string Text()
        {
            Take('"');
            var r = new StringBuilder();
            while (true)
            {
                if (at >= s.Length) throw new System.FormatException("a text not closed");
                char ch = s[at++];
                if (ch == '"') return r.ToString();
                if (ch != '\\') { r.Append(ch); continue; }
                if (at >= s.Length) throw new System.FormatException("a text not closed");
                char e = s[at++];
                switch (e)
                {
                    case 'n': r.Append('\n'); break;
                    case 'r': r.Append('\r'); break;
                    case 't': r.Append('\t'); break;
                    case 'b': r.Append('\b'); break;
                    case 'f': r.Append('\f'); break;
                    case 'u':
                        if (at + 4 > s.Length) throw new System.FormatException("a text not closed");
                        r.Append((char)int.Parse(s.Substring(at, 4), NumberStyles.HexNumber, Inv));
                        at += 4;
                        break;
                    default: r.Append(e); break;
                }
            }
        }
    }
}
