using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

// Reads a plain JSON file whose lists hold lists, which Unity's own reader does not: an object is a dictionary, a list a list, a number a double. For files made by our own tools (a town's sounds); a fault in one is an exception that says where.
public sealed class PlainJson
{
    readonly string text;
    int at;

    PlainJson(string text) => this.text = text;

    public static object Read(string text)
    {
        var r = new PlainJson(text);
        object v = r.Value();
        r.Blank();
        return r.at == text.Length ? v : throw r.Fault("the end");
    }

    FormatException Fault(string wanted) => new($"JSON: {wanted} wanted at {at}");

    void Blank()
    {
        while (at < text.Length && char.IsWhiteSpace(text[at])) at++;
    }

    bool Takes(char c)
    {
        Blank();
        if (at >= text.Length || text[at] != c) return false;
        at++;
        return true;
    }

    void Must(char c)
    {
        if (!Takes(c)) throw Fault(c.ToString());
    }

    object Word(string word, object means)
    {
        if (string.CompareOrdinal(text, at, word, 0, word.Length) != 0) throw Fault(word);
        at += word.Length;
        return means;
    }

    object Value()
    {
        Blank();
        if (at >= text.Length) throw Fault("a value");
        switch (text[at])
        {
            case '{':
                at++;
                var o = new Dictionary<string, object>();
                if (Takes('}')) return o;
                do
                {
                    Blank();
                    string name = Said();
                    Must(':');
                    o[name] = Value();
                } while (Takes(','));
                Must('}');
                return o;
            case '[':
                at++;
                var l = new List<object>();
                if (Takes(']')) return l;
                do l.Add(Value()); while (Takes(','));
                Must(']');
                return l;
            case '"': return Said();
            case 't': return Word("true", true);
            case 'f': return Word("false", false);
            case 'n': return Word("null", null);
            default: return Number();
        }
    }

    string Said()
    {
        Must('"');
        var s = new StringBuilder();
        while (at < text.Length && text[at] != '"')
        {
            char c = text[at++];
            if (c == '\\' && at < text.Length)
            {
                c = text[at++];
                if (c == 'u' && at + 4 <= text.Length)
                {
                    c = (char)int.Parse(text.Substring(at, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    at += 4;
                }
                else c = c switch { 'n' => '\n', 't' => '\t', 'r' => '\r', 'b' => '\b', 'f' => '\f', _ => c };
            }
            s.Append(c);
        }
        Must('"');
        return s.ToString();
    }

    double Number()
    {
        int from = at;
        while (at < text.Length && (char.IsDigit(text[at]) || "+-.eE".IndexOf(text[at]) >= 0)) at++;
        return double.TryParse(text.Substring(from, at - from), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ? v : throw Fault("a number");
    }
}
