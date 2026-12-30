using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

// The shaders this build has, asked for by the names in a list of forms (WarmByName, FormsHeard): whether it has a form at all, and the form put in a collection. A shader, a pass or a keyword the build has no more is answered with no, and nothing is made of it.
public sealed class FormsHere
{
    sealed class Known
    {
        public Shader shader;
        public readonly Dictionary<string, uint> passes = new();
        public readonly Dictionary<string, LocalKeyword> words = new();
    }

    readonly Dictionary<string, Known> known = new();
    readonly List<LocalKeyword> on = new();

    Known Of(string name)
    {
        if (known.TryGetValue(name, out var had)) return had;
        var shader = Shader.Find(name);
        if (shader == null) return known[name] = null;
        var made = new Known { shader = shader };
        var worn = new Material(shader);
        for (int i = 0; i < worn.passCount; i++) made.passes.TryAdd(worn.GetPassName(i).ToUpperInvariant(), (uint)i);
        Object.Destroy(worn);
        foreach (var k in shader.keywordSpace.keywords) made.words[k.name] = k;
        return known[name] = made;
    }

    public bool Has(ShaderForm form)
    {
        if (Of(form.shader) is not { } s || !s.passes.ContainsKey(form.pass)) return false;
        foreach (string w in form.on)
            if (!s.words.ContainsKey(w)) return false;
        return true;
    }

    public bool Add(GraphicsStateCollection collection, ShaderForm form)
    {
        if (!Has(form)) return false;
        var s = Of(form.shader);
        on.Clear();
        foreach (string w in form.on) on.Add(s.words[w]);
        return collection.AddVariant(s.shader, new PassIdentifier(0, s.passes[form.pass]), on.ToArray());
    }
}
