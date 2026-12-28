using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

// The forms the weather can turn a recorded one into (FormsRecorded): each word the weather switches for every place at once (LooksCompiled, SkyParts), on and off, over all that was drawn at home, with the same pipeline states. So what the wind, the rain or a low sun ask for is known without waiting for it to blow at each of home's places.
public static class FormsCrossed
{
    public static readonly string[] Words = { LooksCompiled.Runs, "KIT_WET", "SEA_MET", SkyParts.Rays, SkyParts.Flash };

    public static int Into(GraphicsStateCollection into, List<GraphicsStateCollection> from)
    {
        int made = 0;
        var variants = new List<GraphicsStateCollection.ShaderVariant>();
        foreach (var c in from)
        {
            c.GetVariants(variants);
            foreach (var v in variants)
                if (v.shader != null) made += Turned(v, c, into, from);
        }
        return made;
    }

    static int Turned(GraphicsStateCollection.ShaderVariant v, GraphicsStateCollection of, GraphicsStateCollection into, List<GraphicsStateCollection> from)
    {
        var words = WordsOf(v.shader);
        var states = new List<GraphicsStateCollection.GraphicsState>();
        of.GetGraphicsStatesForVariant(v, states);
        int made = 0;
        for (int mix = 0; mix < 1 << words.Count && words.Count > 0; mix++)
        {
            var on = Turned(v.keywords, words, mix);
            if (Known(from, into, v, on) || !into.AddVariant(v.shader, v.passId, on)) continue;
            foreach (var s in states) into.AddGraphicsStateForVariant(v.shader, v.passId, on, s);
            made++;
        }
        return made;
    }

    static List<LocalKeyword> WordsOf(Shader shader)
    {
        var words = new List<LocalKeyword>();
        foreach (string w in Words)
        {
            var k = shader.keywordSpace.FindKeyword(w);
            if (k.isValid) words.Add(k);
        }
        return words;
    }

    static LocalKeyword[] Turned(LocalKeyword[] was, List<LocalKeyword> words, int mix)
    {
        var on = new List<LocalKeyword>();
        foreach (var k in was)
            if (!words.Contains(k)) on.Add(k);
        for (int i = 0; i < words.Count; i++)
            if ((mix & 1 << i) != 0) on.Add(words[i]);
        return on.ToArray();
    }

    static bool Known(List<GraphicsStateCollection> from, GraphicsStateCollection into, GraphicsStateCollection.ShaderVariant v, LocalKeyword[] on)
    {
        foreach (var c in from)
            if (c.ContainsVariant(v.shader, v.passId, on)) return true;
        return into.ContainsVariant(v.shader, v.passId, on);
    }
}
