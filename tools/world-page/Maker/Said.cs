// The page's words: a small writer of JSON, every number in the invariant way.
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

public sealed class Said
{
    readonly StringBuilder text = new();
    bool first = true;

    void Next()
    {
        if (!first) text.Append(',');
        first = false;
    }

    static string Quoted(string s)
    {
        if (s == null) return "null";
        var o = new StringBuilder("\"");
        foreach (char c in s)
            if (c == '"' || c == '\\') o.Append('\\').Append(c);
            else if (c < ' ') o.Append("\\u").Append(((int)c).ToString("x4"));
            else o.Append(c);
        return o.Append('"').ToString();
    }

    public static string Number(double v, int places = 0)
    {
        if (double.IsNaN(v) || double.IsInfinity(v)) return "null";
        string s = v.ToString(places == 0 ? "0" : "0." + new string('#', places), CultureInfo.InvariantCulture);
        return s == "-0" ? "0" : s;
    }

    public Said Name(string name)
    {
        Next();
        text.Append(Quoted(name)).Append(':');
        first = true;
        return this;
    }

    public Said Raw(string json)
    {
        Next();
        text.Append(json);
        return this;
    }

    public Said Open(string name = null, char how = '{')
    {
        if (name != null) Name(name);
        else Next();
        text.Append(how);
        first = true;
        return this;
    }

    public Said Row(string name = null) => Open(name, '[');

    public Said Close(char how = '}')
    {
        text.Append(how);
        first = false;
        return this;
    }

    public Said End() => Close(']');

    public Said Of(string name, string v) => Name(name).Raw(Quoted(v));

    public Said Of(string name, double v, int places = 0) => Name(name).Raw(Number(v, places));

    public Said Of(string name, bool v) => Name(name).Raw(v ? "true" : "false");

    public Said Of(string name, IEnumerable<string> all)
    {
        Row(name);
        foreach (var s in all) Raw(Quoted(s));
        return End();
    }

    public Said At(Vector2 p, string name = null) => Row(name).Raw(Number(p.x)).Raw(Number(p.y)).End();

    public override string ToString() => text.ToString();
}
