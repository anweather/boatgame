using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;

// Which forms of each shader a build compiled, written beside it (Builds/shader-forms-<machine>.txt, dearest first): the pass, how many forms, and how many of them have each keyword on. A keyword on in half of a pass's forms doubles that pass, so this says what to leave out when builds are slow (VariantsMet). Counted last, after everything else has taken its forms out.
public class VariantsTold : IPreprocessShaders
{
    const int FewestTold = 16;

    static readonly Dictionary<string, Dictionary<string, int>> passes = new();
    static readonly Dictionary<string, int> forms = new();
    static readonly SortedSet<string> forMany = new(System.StringComparer.Ordinal);

    public int callbackOrder => 10000;

    public static void Begin()
    {
        passes.Clear();
        forms.Clear();
        forMany.Clear();
    }

    public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> variants)
    {
        if (variants.Count == 0) return;
        string at = $"{shader.name}, {snippet.passName}, {snippet.shaderType}";
        if (!passes.TryGetValue(at, out var by)) passes[at] = by = new Dictionary<string, int>();
        forms[at] = forms.GetValueOrDefault(at) + variants.Count;
        foreach (var variant in variants)
            foreach (var keyword in variant.shaderKeywordSet.GetShaderKeywords())
            {
                by[keyword.name] = by.GetValueOrDefault(keyword.name) + 1;
                if (keyword.name == "INSTANCING_ON") forMany.Add(shader.name);
            }
    }

    public static void Write(string path) => File.WriteAllLines(path, new[] { "In one draw for many: " + string.Join(", ", forMany) }.Concat(forms.Where(f => f.Value >= FewestTold).OrderByDescending(f => f.Value)
        .Select(f => $"{f.Key}: {f.Value} forms; {string.Join(", ", passes[f.Key].OrderByDescending(k => k.Value).ThenBy(k => k.Key).Select(k => $"{k.Key} {k.Value}"))}")));
}
