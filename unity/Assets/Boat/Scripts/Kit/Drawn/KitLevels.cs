using System.Collections.Generic;
using UnityEngine;

// A city's stand-ins by distance (F47, D53): an LODGroup's levels set from metres (StandIns' lines, by StandIns.Share for the group's size, the camera's field of view and the quality setting's LoD bias), the first level given drawn from the eye out (a level not made yet is skipped, so a tile laid a level at a time is drawn from the first), and every level handed over by a dithered cross-fade over StandIns.FadeSeconds (Faded: the kit's shader takes LOD_FADE_CROSSFADE); every group so set is kept and set again when the view's field of view or the bias moves (FollowTheView), as Islands does the islands' own.
public static class KitLevels
{
    sealed class Kept
    {
        public LODGroup group;
        public Renderer[][] levels;
        public float[] to;
        public AtLow atLow;
    }

    static readonly List<Kept> kept = new();
    static readonly Dictionary<int, Kept> byGroup = new();
    const int LookedThroughFrom = 256;

    static void LookThrough()
    {
        kept.RemoveAll(gone => gone.group == null);
        byGroup.Clear();
        foreach (var k in kept) byGroup[k.group.GetInstanceID()] = k;
    }

    static (float fov, float bias, bool low) seenBy = (-1f, -1f, false);
    public const float FollowWithin = 0.5f, FallbackFov = 60f;

    public static void Faded(LODGroup group)
    {
        group.fadeMode = LODFadeMode.CrossFade;
        group.animateCrossFading = true;
        LODGroup.crossFadeAnimationDuration = StandIns.FadeSeconds;
    }

    public static void Set(LODGroup group, Renderer[][] levels, float[] to, AtLow atLow = AtLow.PlainerSooner)
    {
        Faded(group);
        int id = group.GetInstanceID();
        if (!byGroup.TryGetValue(id, out var k) || k.group != group)
        {
            if (kept.Count >= LookedThroughFrom && Mathf.IsPowerOfTwo(kept.Count)) LookThrough();
            kept.Add(k = new Kept { group = group });
            byGroup[id] = k;
        }
        k.levels = levels;
        k.to = to;
        k.atLow = atLow;
        var first = new List<Renderer>();
        foreach (var l in levels)
            if (l != null) first.AddRange(l);
        group.SetLODs(new[] { new LOD(StandIns.LeastShare, first.ToArray()) });
        group.RecalculateBounds();
        Apply(k, (Fov(), QualitySettings.lodBias, Settings.LowDetail));
    }

    static float Fov()
    {
        var cam = Camera.main;
        return cam != null ? cam.fieldOfView : FallbackFov;
    }

    static void Apply(Kept k, (float fov, float bias, bool low) by)
    {
        var lods = new List<LOD>();
        for (int i = 0; i < k.levels.Length; i++)
        {
            var l = k.levels[i];
            if (l == null || l.Length == 0) continue;
            lods.Add(new LOD(StandIns.Share(k.group.size, StandIns.Till(k.to[i], by.low, i == k.levels.Length - 1, k.atLow), by.fov, by.bias), l));
        }
        if (lods.Count > 0) k.group.SetLODs(lods.ToArray());
    }

    public static void FollowTheView()
    {
        var by = (fov: Fov(), bias: QualitySettings.lodBias, low: Settings.LowDetail);
        if (Mathf.Abs(by.fov - seenBy.fov) < FollowWithin && Mathf.Abs(by.bias - seenBy.bias) < 0.01f && by.low == seenBy.low) return;
        seenBy = by;
        LookThrough();
        foreach (var k in kept) Apply(k, by);
    }

    public static int Groups => kept.Count;
}
