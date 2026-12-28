using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

// A recipe file's plain JSON as nodes that know their line (#1794), so that a mistake in it can be shown where it stands. An object is a dictionary, a list a list, a number a double; a name said twice is a mistake.
public sealed class RecipeText
{
    public readonly struct Node
    {
        public readonly object of;
        public readonly int line;

        public Node(object of, int line)
        {
            this.of = of;
            this.line = line;
        }

        public string Said => of switch { null => "nothing", string s => $"\"{s}\"", bool b => b ? "true" : "false", double d => d.ToString(CultureInfo.InvariantCulture), List<Node> => "a list", _ => "values in { }" };
    }

    readonly string text;
    int at, line = 1;

    public RecipeText(string text) => this.text = text;

    public Node Whole()
    {
        var v = Value();
        Blank();
        return at == text.Length ? v : throw Fault($"\"{text[at]}\" is one too many, or a comma is missing before it");
    }

    FormatException Fault(string what) => new($"line {line}: {what}");

    void Blank()
    {
        for (; at < text.Length && char.IsWhiteSpace(text[at]); at++)
            if (text[at] == '\n') line++;
    }

    bool Takes(char c)
    {
        Blank();
        if (at >= text.Length || text[at] != c) return false;
        at++;
        return true;
    }

    Node Value()
    {
        Blank();
        int from = line;
        if (at >= text.Length) throw Fault("the file ends where a value should stand");
        if (Takes('{')) return new Node(Object(), from);
        if (Takes('[')) return new Node(List(), from);
        if (text[at] == '"') return new Node(Words(), from);
        foreach (var (word, means) in new[] { ("true", (object)true), ("false", false), ("null", null) })
            if (string.CompareOrdinal(text, at, word, 0, word.Length) == 0)
            {
                at += word.Length;
                return new Node(means, from);
            }
        int end = at;
        while (end < text.Length && (char.IsLetterOrDigit(text[end]) || text[end] is '-' or '+' or '.')) end++;
        string number = text.Substring(at, end - at);
        if (!double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out double d)) throw Fault(number == "" ? $"a value should stand where \"{text[at]}\" is" : $"{number} is no number, and words want quotes round them");
        at = end;
        return new Node(d, from);
    }

    Dictionary<string, Node> Object()
    {
        var o = new Dictionary<string, Node>();
        if (Takes('}')) return o;
        do
        {
            Blank();
            if (at >= text.Length || text[at] != '"') throw Fault("a name in quotes should stand here, or a comma is one too many");
            string name = Words();
            if (!Takes(':')) throw Fault($"a colon is missing after \"{name}\"");
            if (o.ContainsKey(name)) throw Fault($"\"{name}\" is said twice");
            o[name] = Value();
        }
        while (Takes(','));
        return Takes('}') ? o : throw Fault("a comma or a } is missing");
    }

    List<Node> List()
    {
        var l = new List<Node>();
        if (Takes(']')) return l;
        do l.Add(Value());
        while (Takes(','));
        return Takes(']') ? l : throw Fault("a comma or a ] is missing");
    }

    string Words()
    {
        var s = new StringBuilder();
        for (at++; at < text.Length && text[at] != '"'; at++)
        {
            if (text[at] == '\n') throw Fault("the quotes are not closed on this line");
            if (text[at] != '\\') s.Append(text[at]);
            else if (++at < text.Length) s.Append(text[at] == 'n' ? '\n' : text[at]);
        }
        if (at >= text.Length) throw Fault("the quotes are not closed");
        at++;
        return s.ToString();
    }
}
