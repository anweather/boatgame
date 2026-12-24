using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

// The shader forms Unity says it hands to the driver, heard from its own log lines (a development build's alone: Unity says none in a release), whatever thread said them; and the forms a collection holds, by the same names (ShaderForm).
public sealed class FormsHeard : System.IDisposable
{
    readonly ConcurrentQueue<string> said = new();

    public static bool Can => Debug.isDebugBuild && !Application.isEditor;

    public FormsHeard()
    {
        if (!Can) return;
        GraphicsSettings.logWhenShaderIsCompiled = true;
        Application.logMessageReceivedThreaded += Hear;
    }

    public void Dispose() => Application.logMessageReceivedThreaded -= Hear;

    void Hear(string line, string trace, LogType kind)
    {
        if (line.StartsWith(ShaderForm.HeardAs, System.StringComparison.Ordinal)) said.Enqueue(line);
    }

    public void Take(List<HeardForm> into)
    {
        while (said.TryDequeue(out string line))
            if (HeardForm.Read(line) is { } heard) into.Add(heard);
    }

    public static double Ms(HeardForm h) => double.TryParse(h.took, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double ms) ? ms : 0.0;

    public static void DearestFirst(List<HeardForm> heard) => heard.Sort((a, b) => Ms(b).CompareTo(Ms(a)));

    public static List<ShaderForm> Held(GraphicsStateCollection collection)
    {
        var variants = new List<GraphicsStateCollection.ShaderVariant>();
        collection.GetVariants(variants);
        var passes = new Dictionary<Shader, Material>();
        var forms = new List<ShaderForm>(variants.Count);
        foreach (var v in variants)
        {
            if (v.shader == null) continue;
            if (!passes.TryGetValue(v.shader, out var worn)) passes[v.shader] = worn = new Material(v.shader);
            var on = new List<string>();
            foreach (var k in v.keywords) on.Add(k.name);
            forms.Add(new ShaderForm(v.shader.name, worn.GetPassName((int)v.passId.PassIndex), on));
        }
        foreach (var worn in passes.Values) Object.Destroy(worn);
        return forms;
    }

    public static bool Add(GraphicsStateCollection collection, ShaderForm form)
    {
        var shader = Shader.Find(form.shader);
        if (shader == null) return false;
        var worn = new Material(shader);
        int pass = -1;
        for (int i = 0; i < worn.passCount && pass < 0; i++)
            if (worn.GetPassName(i).ToUpperInvariant() == form.pass) pass = i;
        Object.Destroy(worn);
        if (pass < 0) return false;
        var on = new List<LocalKeyword>();
        foreach (string name in form.on)
        {
            var k = shader.keywordSpace.FindKeyword(name);
            if (!k.isValid) return false;
            on.Add(k);
        }
        return collection.AddVariant(shader, new PassIdentifier(0, (uint)pass), on.ToArray());
    }
}
