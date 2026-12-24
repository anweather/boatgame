using System.Collections.Generic;

// One form of a shader as the driver meets it: the shader, the pass and the keywords that are on, named as the build holds them, whatever the order they were said in. Read from Unity's own line of a form handed to the driver (a development build's log), and written and read as a line of the lists kept beside the recordings (FormsRecorded, tools/check/first-met.mjs).
public sealed class ShaderForm
{
    public const string HeardAs = "Uploaded shader variant to the GPU driver: ";
    const string Apart = " | ";

    public readonly string shader, pass, name;
    public readonly List<string> on;

    public ShaderForm(string shader, string pass, List<string> keywords)
    {
        this.shader = shader;
        this.pass = Capitals(pass.Trim());
        on = new List<string>();
        for (int i = 0; i < keywords.Count; i++)
            if (keywords[i].Length > 0 && !on.Contains(keywords[i])) on.Add(keywords[i]);
        on.Sort((a, b) => Order(a, b));
        string words = "";
        for (int i = 0; i < on.Count; i++) words += i > 0 ? " " + on[i] : on[i];
        name = this.shader + Apart + this.pass + Apart + (on.Count == 0 ? "-" : words);
    }

    static int Order(string a, string b)
    {
        for (int i = 0; i < a.Length && i < b.Length; i++)
            if (a[i] != b[i]) return a[i] < b[i] ? -1 : 1;
        return a.Length - b.Length;
    }

    const string Small = "abcdefghijklmnopqrstuvwxyz", Large = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    static string Capitals(string text)
    {
        string all = "";
        for (int i = 0; i < text.Length; i++)
        {
            int at = Small.IndexOf(text[i]);
            all += at >= 0 ? Large.Substring(at, 1) : text.Substring(i, 1);
        }
        return all;
    }

    public static int At(string text, string find)
    {
        for (int i = 0; i + find.Length <= text.Length; i++)
            if (text.Substring(i, find.Length) == find) return i;
        return -1;
    }

    public bool Holds(ShaderForm part)
    {
        if (shader != part.shader || pass != part.pass) return false;
        for (int i = 0; i < part.on.Count; i++)
            if (!on.Contains(part.on[i])) return false;
        return true;
    }

    public static List<string> Words(string text)
    {
        var words = new List<string>();
        var parts = text.Split(' ');
        for (int i = 0; i < parts.Length; i++)
            if (parts[i].Length > 0) words.Add(parts[i]);
        return words;
    }

    public static ShaderForm Read(string line)
    {
        var parts = line.Split('|');
        if (parts.Length < 3 || line.StartsWith("#")) return null;
        string words = parts[2].Trim();
        return new ShaderForm(parts[0].Trim(), parts[1], Words(words == "-" ? "" : words));
    }
}

public sealed class HeardForm
{
    public readonly ShaderForm form;
    public readonly string stage, took;

    public HeardForm(ShaderForm form, string stage, string took)
    {
        this.form = form;
        this.stage = stage;
        this.took = took;
    }

    public bool VertexAlone => stage == "vertex";

    static string Between(string text, string from, string to)
    {
        int a = ShaderForm.At(text, from);
        if (a < 0) return "";
        string rest = text.Substring(a + from.Length);
        int b = ShaderForm.At(rest, to);
        return (b < 0 ? rest : rest.Substring(0, b)).Trim();
    }

    public static HeardForm Read(string line)
    {
        if (!line.StartsWith(ShaderForm.HeardAs)) return null;
        string said = line.Split('\n')[0].Substring(ShaderForm.HeardAs.Length);
        int pass = ShaderForm.At(said, ", pass:");
        if (pass <= 0) return null;
        string shader = said.Substring(0, pass);
        int instance = ShaderForm.At(shader, " (instance");
        if (instance > 0) shader = shader.Substring(0, instance);
        string words = Between(said, ", keywords", ", time:");
        return new HeardForm(new ShaderForm(shader.Trim(), Between(said, ", pass:", ", stage:"), ShaderForm.Words(words.StartsWith("<") ? "" : words)), Between(said, ", stage:", ", keywords"), Between(said, ", time:", "ms"));
    }

    public static List<HeardForm> NotIn(List<ShaderForm> kept, List<HeardForm> heard)
    {
        var known = new HashSet<string>();
        var byPass = new Dictionary<string, List<ShaderForm>>();
        for (int i = 0; i < kept.Count; i++) Know(kept[i], known, byPass);
        var missing = new List<HeardForm>();
        for (int round = 0; round < 2; round++)
            for (int i = 0; i < heard.Count; i++)
            {
                var h = heard[i];
                if (h.VertexAlone != (round == 1) || known.Contains(h.form.name) || h.VertexAlone && Drawn(h.form, byPass)) continue;
                Know(h.form, known, byPass);
                missing.Add(h);
            }
        return missing;
    }

    static string PassOf(ShaderForm f) => f.shader + "|" + f.pass;

    static void Know(ShaderForm f, HashSet<string> known, Dictionary<string, List<ShaderForm>> byPass)
    {
        known.Add(f.name);
        if (!byPass.TryGetValue(PassOf(f), out var same))
        {
            same = new List<ShaderForm>();
            byPass[PassOf(f)] = same;
        }
        same.Add(f);
    }

    static bool Drawn(ShaderForm vertex, Dictionary<string, List<ShaderForm>> byPass)
    {
        if (!byPass.TryGetValue(PassOf(vertex), out var same)) return false;
        for (int i = 0; i < same.Count; i++)
            if (same[i].Holds(vertex)) return true;
        return false;
    }
}
