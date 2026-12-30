using System.Collections.Generic;
using System.Globalization;

// The shaders' forms one place asks for, as a list of plain names with what each took the driver (unity/docs/first-met.md): the recording where Unity traces no pipeline states (Direct3D 11), written by FormsRecorded as the tour stands in a place (tools/measure/play/forms-tour.mjs) and read by WarmByName. Its first line says for which kind of drawing, its others which card, which game and where in which world it was made. A line that is no form is left out, and a list of another kind of drawing has none.
public sealed class FormList
{
    const string Card = "# card ", Stood = "# stood ", Game = "# game ";
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public readonly string name;
    public string kind = "", card = "", game = "";
    public int world;
    public float x, z;
    public bool placed;
    public readonly List<ListedForm> forms = new();

    public FormList(string name) => this.name = name;

    public static FormList Read(string name, string text, string kind)
    {
        var list = new FormList(name);
        var lines = text.Split('\n');
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line.StartsWith("#")) list.Said(line, i == 0);
            else if (ListedForm.Read(line) is { } form) list.forms.Add(form);
        }
        if (list.kind != kind) list.forms.Clear();
        return list;
    }

    void Said(string line, bool first)
    {
        if (first) kind = line.Substring(1).Split(',')[0].Trim();
        else if (line.StartsWith(Card)) card = line.Substring(Card.Length);
        else if (line.StartsWith(Game)) game = line.Substring(Game.Length);
        else if (line.StartsWith(Stood))
        {
            var w = line.Substring(Stood.Length).Split(' ');
            placed = w.Length == 3 && int.TryParse(w[0], NumberStyles.Integer, Inv, out world) && float.TryParse(w[1], NumberStyles.Float, Inv, out x) && float.TryParse(w[2], NumberStyles.Float, Inv, out z);
        }
    }

    public string Text()
    {
        var lines = new List<string> { $"# {kind}, {name}: shader | pass | keywords | kept | the driver's ms", Card + card, Game + game };
        if (placed) lines.Add(Stood + world.ToString(Inv) + " " + x.ToString("0", Inv) + " " + z.ToString("0", Inv));
        var said = new List<string>();
        for (int i = 0; i < forms.Count; i++) said.Add(forms[i].Line);
        said.Sort((a, b) => string.CompareOrdinal(a, b));
        lines.AddRange(said);
        return string.Join("\n", lines) + "\n";
    }
}

public sealed class ListedForm
{
    public readonly ShaderForm form;
    public readonly double ms;

    public ListedForm(ShaderForm form, double ms)
    {
        this.form = form;
        this.ms = ms;
    }

    public string Line => form.name + " | kept | " + ms.ToString("0.00", CultureInfo.InvariantCulture);

    public static ListedForm Read(string line)
    {
        if (ShaderForm.Read(line) is not { } form || form.shader.Length == 0 || form.pass.Length == 0) return null;
        var parts = line.Split('|');
        double ms = 0.0;
        bool said = parts.Length > 4 && double.TryParse(parts[4].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out ms) && ms >= 0.0 && ms < 1e6;
        return new ListedForm(form, said ? ms : 0.0);
    }

    public static List<ListedForm> Of(List<HeardForm> heard, System.Func<HeardForm, double> took)
    {
        var made = new List<ShaderForm>();
        var ms = new List<double>();
        var at = new Dictionary<string, int>();
        for (int round = 0; round < 2; round++)
            for (int i = 0; i < heard.Count; i++)
            {
                var h = heard[i];
                if (h.VertexAlone != (round == 1)) continue;
                int k = at.TryGetValue(h.form.name, out int known) ? known : h.VertexAlone ? made.FindIndex(f => f.Holds(h.form)) : -1;
                if (k < 0)
                {
                    k = made.Count;
                    at[h.form.name] = k;
                    made.Add(h.form);
                    ms.Add(0.0);
                }
                ms[k] += took(h);
            }
        var all = new List<ListedForm>();
        for (int k = 0; k < made.Count; k++) all.Add(new ListedForm(made[k], ms[k]));
        return all;
    }
}
