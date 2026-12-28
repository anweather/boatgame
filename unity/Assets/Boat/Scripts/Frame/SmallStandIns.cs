using System.Collections.Generic;
using UnityEngine;

// The small things' stand-ins kept to their lines (F51, SmallLevels): a thing that fades to nothing (Fade: a loose thing, a city's furniture in a size class) or to a plain stand-in and then nothing (Fade with a plain: a player's body) is one LODGroup of its own, its shares turned from its lines in metres again whenever the view's field or the LoD bias changes; a group that only cross-fades between levels set elsewhere (CrossFades: an island's ground and rocks) is kept to cross-fade. All are dither cross-faded over SmallLevels.FadeSeconds. What fades throws no shade while it is too small to be seen (ThinShades, #1647). Off (SmallLevels.Off, turned at run time too) puts each back as before: a fading thing drawn at every distance, a cross-fading group swapped in one frame. One of these is made with the first thing given (Live), kept between scenes, and lets a group go when it is destroyed.
[DefaultExecutionOrder(210)]
public class SmallStandIns : MonoBehaviour
{
    sealed class Kept
    {
        public LODGroup group;
        public Renderer[] whole, plain;
        public float size, wholeTo, plainTo;
    }

    static SmallStandIns live;
    readonly List<Kept> fading = new();
    readonly List<LODGroup> crossing = new();
    float keptFov = -1f, keptBias = -1f;
    bool keptLow;
    bool off;
    public const float ShadesEvery = 0.25f;
    readonly ThinShades shades = new();
    float nextShades;

    static SmallStandIns Live
    {
        get
        {
            if (live != null) return live;
            var go = new GameObject("Small stand-ins") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            live = go.AddComponent<SmallStandIns>();
            live.off = SmallLevels.Off;
            return live;
        }
    }

    public static LODGroup Fade(GameObject thing, Renderer[] whole, float size, float wholeTo, Renderer[] plain = null, float plainTo = 0f)
    {
        if (thing == null || whole == null || whole.Length == 0) return null;
        var group = thing.GetComponent<LODGroup>();
        if (group == null) group = thing.AddComponent<LODGroup>();
        var k = new Kept { group = group, whole = whole, plain = plain, size = Mathf.Max(size, 0.01f), wholeTo = wholeTo, plainTo = plainTo };
        group.RecalculateBounds();
        bool off = SmallLevels.Off;
        if (Application.isPlaying)
        {
            Live.fading.Add(k);
            live.shades.Take(whole);
            off = live.off;
        }
        Set(k, CameraFov(), QualitySettings.lodBias, off);
        return group;
    }

    public static void CrossFades(LODGroup group)
    {
        if (group == null) return;
        if (!Application.isPlaying)
        {
            Mode(group, SmallLevels.Off);
            return;
        }
        Live.crossing.Add(group);
        Mode(group, live.off);
    }

    static float Local(Kept k)
    {
        var s = k.group.transform.lossyScale;
        float most = Mathf.Max(Mathf.Abs(s.x), Mathf.Max(Mathf.Abs(s.y), Mathf.Abs(s.z)));
        return most > 1e-6f ? k.size / most : k.size;
    }

    static float CameraFov()
    {
        var cam = Camera.main;
        return cam != null ? cam.fieldOfView : 60f;
    }

    static void Mode(LODGroup group, bool off)
    {
        group.fadeMode = off ? LODFadeMode.None : LODFadeMode.CrossFade;
        group.animateCrossFading = !off;
        if (!off) LODGroup.crossFadeAnimationDuration = SmallLevels.FadeSeconds;
    }

    static void Set(Kept k, float fov, float bias, bool off)
    {
        Mode(k.group, off);
        if (off)
        {
            var all = new List<Renderer>(k.whole);
            k.group.SetLODs(new[] { new LOD(SmallLevels.LeastShare, all.ToArray()) });
            k.group.size = Local(k);
            if (k.plain != null) foreach (var r in k.plain) if (r != null) r.forceRenderingOff = true;
            return;
        }
        if (k.plain != null) foreach (var r in k.plain) if (r != null) r.forceRenderingOff = false;
        bool farther = k.plain != null && k.plain.Length > 0;
        float wholeTo = SmallLevels.Share(k.size, StandIns.To(k.wholeTo, farther && Settings.LowDetail), fov, bias);
        if (!farther)
        {
            k.group.SetLODs(new[] { new LOD(wholeTo, k.whole) });
            k.group.size = Local(k);
            return;
        }
        float plainTo = Mathf.Min(SmallLevels.Share(k.size, k.plainTo, fov, bias), wholeTo * SmallLevels.Below);
        k.group.SetLODs(new[] { new LOD(wholeTo, k.whole), new LOD(plainTo, k.plain) });
        k.group.size = Local(k);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("SmallStandIns.LateUpdate");
        bool turned = SmallLevels.Off != off;
        if (turned)
        {
            off = SmallLevels.Off;
            crossing.RemoveAll(g => g == null);
            foreach (var g in crossing) Mode(g, off);
        }
        float fov = CameraFov(), bias = QualitySettings.lodBias;
        bool low = Settings.LowDetail, moved = Mathf.Abs(fov - keptFov) >= 0.5f || Mathf.Abs(bias - keptBias) >= 0.01f || low != keptLow;
        fading.RemoveAll(k => k.group == null);
        if (!off && GameClock.Reached(nextShades) && Camera.main is { } eye)
        {
            nextShades = GameClock.Next(ShadesEvery);
            shades.Look(eye.transform.position);
        }
        if (!turned && !moved) return;
        keptFov = fov;
        keptBias = bias;
        keptLow = low;
        foreach (var k in fading) Set(k, fov, bias, off);
    }

    void OnDestroy()
    {
        if (live == this) live = null;
    }
}
