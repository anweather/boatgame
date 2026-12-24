using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

// Who throws the sun's shade where one stands, asked of the running game by a scripted player (CapTownTried: casts, casters, bias): every renderer whose own name, its shape's, its stuff's or one of its parents' holds a word stops throwing shade until all may again, the greatest that throw it are named with how large they are, and the sun's own two pushes that keep a surface out of its own shade are set by hand. What is drawn many at once with no renderer is not among them.
public sealed class ShadeTried
{
    readonly Dictionary<Renderer, ShadowCastingMode> held = new();

    static IEnumerable<Renderer> All => Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);

    static string Named(Renderer r)
    {
        string said = r.name;
        for (var t = r.transform.parent; t != null; t = t.parent) said = t.name + "/" + said;
        if (r.TryGetComponent<MeshFilter>(out var shape) && shape.sharedMesh != null) said += " (" + shape.sharedMesh.name + ")";
        return said + (r.sharedMaterial != null ? " [" + r.sharedMaterial.name + "]" : "");
    }

    public string Casts(bool on, string word)
    {
        int many = 0;
        if (on)
        {
            foreach (var (r, mode) in held)
                if (r != null) (r.shadowCastingMode, many) = (mode, many + 1);
            held.Clear();
            return many + " throw shade again";
        }
        foreach (var r in All)
        {
            if (r.shadowCastingMode == ShadowCastingMode.Off || !Named(r).Contains(word)) continue;
            held.TryAdd(r, r.shadowCastingMode);
            r.shadowCastingMode = ShadowCastingMode.Off;
            many++;
        }
        return many + " throw none";
    }

    public static IEnumerable<string> Greatest(int many) => All.Where(r => r.enabled && r.gameObject.activeInHierarchy && r.shadowCastingMode != ShadowCastingMode.Off)
        .GroupBy(r => new string(Named(r).Where(c => !char.IsDigit(c)).ToArray()))
        .Select(g => (g.Key, many: g.Count(), size: g.Max(r => r.bounds.size.magnitude), r: g.OrderByDescending(r => r.bounds.size.magnitude).First()))
        .OrderByDescending(g => g.size).Take(many).Select(g => $"{g.size:0} m, {g.many} of them, the greatest at {g.r.bounds.center} {g.r.bounds.size}: {g.Key}");

    public void Bias(float across, float deep)
    {
        var sun = RenderSettings.sun;
        if (sun == null) return;
        var more = sun.GetComponent("UniversalAdditionalLightData");
        if (more != null) more.GetType().GetProperty("usePipelineSettings")?.SetValue(more, false);
        sun.shadowNormalBias = across;
        sun.shadowBias = deep;
    }
}
