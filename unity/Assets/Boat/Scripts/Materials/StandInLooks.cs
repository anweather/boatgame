using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// What the stand-ins and far blocks read of a material (the material library, M03, round 3 of docs/design/studies/materials/): a texture's measured mean in linear light (MeanOf, side by side texels, kept a texture and side; Warm reads it back from the graphics card without waiting on it, so a city's first look of each paint costs no stall, C40), the colour a material averages to from afar (Afar, its colour times its texture's mean), the colour a material is given to average a wanted one (Under, the wanted divided by the mean, past one where a dark painting needs it so a light look keeps its hue, B379; M04, from the city's KitDrawn), and the one material a stand-in level is drawn in (Paletted: a look's material with no maps, its texture a palette of the looks' colours, its colour white). The boats' stand-ins (BoatStandIns) and the city's plain and block levels (KitDrawn) each had their own copy.
public static class StandInLooks
{
    static readonly Dictionary<(Texture, int), Color> means = new();
    static readonly HashSet<(Texture, int)> reading = new();

    public static bool Known(Texture tex, int side) => tex == null || means.ContainsKey((tex, side));

    public static void Warm(Texture tex, int side)
    {
        if (tex == null || means.ContainsKey((tex, side)) || reading.Contains((tex, side))) return;
        if (!SystemInfo.supportsAsyncGPUReadback)
        {
            MeanOf(tex, side);
            return;
        }
        reading.Add((tex, side));
        var rt = RenderTexture.GetTemporary(side, side, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
        Graphics.Blit(tex, rt);
        AsyncGPUReadback.Request(rt, 0, TextureFormat.RGBAFloat, r =>
        {
            RenderTexture.ReleaseTemporary(rt);
            reading.Remove((tex, side));
            if (r.hasError || tex == null || means.ContainsKey((tex, side))) return;
            var sum = Color.clear;
            foreach (var c in r.GetData<Color>()) sum += c;
            means[(tex, side)] = sum / (side * side);
        });
    }

    static readonly string[] Maps = { "_BumpMap", "_ParallaxMap", "_OcclusionMap", "_DetailAlbedoMap", "_DetailNormalMap", "_MetallicGlossMap", "_SpecGlossMap" };
    static readonly string[] MapWords = { "_NORMALMAP", "_PARALLAXMAP", "_OCCLUSIONMAP", "_DETAIL_MULX2", "_DETAIL_SCALED", "_METALLICSPECGLOSSMAP" };

    public static Color MeanOf(Texture tex, int side)
    {
        if (tex == null) return Color.white;
        if (means.TryGetValue((tex, side), out var known)) return known;
        var rt = RenderTexture.GetTemporary(side, side, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
        var before = RenderTexture.active;
        Graphics.Blit(tex, rt);
        RenderTexture.active = rt;
        var read = new Texture2D(side, side, TextureFormat.RGBAFloat, false, true);
        read.ReadPixels(new Rect(0, 0, side, side), 0, 0);
        read.Apply();
        RenderTexture.active = before;
        RenderTexture.ReleaseTemporary(rt);
        var sum = Color.clear;
        foreach (var c in read.GetPixels()) sum += c;
        if (Application.isPlaying) Object.Destroy(read);
        else Object.DestroyImmediate(read);
        var mean = sum / (side * side);
        means[(tex, side)] = mean;
        return mean;
    }

    static readonly Dictionary<Texture, Color> dots = new();

    public static Color FirstDot(Texture tex, Vector2 at)
    {
        if (tex == null) return Color.white;
        if (dots.TryGetValue(tex, out var known)) return known;
        var rt = RenderTexture.GetTemporary(1, 1, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
        var before = RenderTexture.active;
        Graphics.Blit(tex, rt, Vector2.zero, at);
        RenderTexture.active = rt;
        var read = new Texture2D(1, 1, TextureFormat.RGBAFloat, false, true);
        read.ReadPixels(new Rect(0, 0, 1, 1), 0, 0);
        read.Apply();
        RenderTexture.active = before;
        RenderTexture.ReleaseTemporary(rt);
        var dot = read.GetPixel(0, 0);
        if (Application.isPlaying) Object.Destroy(read);
        else Object.DestroyImmediate(read);
        return dots[tex] = dot;
    }

    public static Color Afar(Material m, int side)
    {
        var tint = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m.HasProperty("_Color") ? m.color : Color.white;
        var tex = m.HasProperty("_BaseMap") ? m.GetTexture("_BaseMap") : m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
        var mean = tex != null ? MeanOf(tex, side) : Color.white;
        var t = tint.linear;
        return new Color(Mathf.Clamp01(mean.r * t.r), Mathf.Clamp01(mean.g * t.g), Mathf.Clamp01(mean.b * t.b), 1f).gamma;
    }

    public static Color Under(Color wanted, Color mean)
    {
        var w = wanted.linear;
        var under = new Color(Mathf.Max(w.r / Mathf.Max(mean.r, 0.02f), 0f), Mathf.Max(w.g / Mathf.Max(mean.g, 0.02f), 0f), Mathf.Max(w.b / Mathf.Max(mean.b, 0.02f), 0f), 1f);
        return under.gamma;
    }

    public static Material Paletted(Material from, Texture palette, string name)
    {
        var m = new Material(from) { name = name };
        foreach (var map in Maps)
            if (m.HasProperty(map)) m.SetTexture(map, null);
        foreach (var word in MapWords)
            m.DisableKeyword(word);
        m.SetTexture("_BaseMap", palette);
        m.SetColor("_BaseColor", Color.white);
        return m;
    }
}
