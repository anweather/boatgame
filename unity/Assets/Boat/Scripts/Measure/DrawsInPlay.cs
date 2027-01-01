using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

// The draws of a frame of play counted by kind (#1647, DrawsByKind): with the F3 line shown the log says them every ten seconds, and the bench writes each view's beside its table (<out>.kinds.txt), Unity's own count with them. A renderer's kind is its name without its numbers and what it hangs under; one frame is listened to and then nothing.
public sealed class DrawsInPlay : MonoBehaviour
{
    public const float Every = 10f;
    public const int Most = 30;

    public static string Last { get; private set; }

    readonly List<Material> looks = new();
    bool counting;
    float next;

    public static DrawsInPlay On(GameObject beside) => beside.TryGetComponent<DrawsInPlay>(out var known) ? known : beside.AddComponent<DrawsInPlay>();

    public void Now(bool shown)
    {
        if (!shown || counting || !GameClock.Reached(next)) return;
        next = GameClock.Next(Every);
        StartCoroutine(Logged());
    }

    IEnumerator Logged()
    {
        yield return Count();
        Debug.Log(Last);
    }

    public IEnumerator Written(string file, string view)
    {
        yield return Count();
        File.AppendAllText(file, $"== {view}\n{Last?.Replace("; ", "\n  ")}\n");
    }

    IEnumerator Count()
    {
        while (counting) yield return null;
        counting = true;
        var end = new WaitForEndOfFrame();
        yield return end;
        var cam = Camera.main;
        if (cam == null)
        {
            counting = false;
            yield break;
        }
        var at = cam.transform;
        DrawsByKind.Listen(new SeenFrame(at.position, at.forward, at.up, cam.fieldOfView, cam.aspect, LandShownStep.MainLight));
        yield return end;
        Renderers();
        DrawsByKind.Stop();
        Last = DrawsByKind.Said(Most);
        counting = false;
    }

    void Renderers()
    {
        foreach (var r in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            if (!r.enabled || r.forceRenderingOff || !r.isVisible) continue;
            var box = r.bounds;
            var mesh = r is SkinnedMeshRenderer skinned ? skinned.sharedMesh : r.TryGetComponent<MeshFilter>(out var filter) ? filter.sharedMesh : null;
            if (r is MeshRenderer or SkinnedMeshRenderer && mesh == null) continue;
            r.GetSharedMaterials(looks);
            string kind = KindOf(r);
            for (int k = 0; k < looks.Count; k++)
            {
                if (looks[k] == null) continue;
                long triangles = mesh != null ? mesh.GetIndexCount(Mathf.Min(k, mesh.subMeshCount - 1)) / 3 : 0;
                if (mesh != null && triangles == 0) continue;
                DrawsByKind.Tell(kind, box.min, box.max, r.shadowCastingMode != ShadowCastingMode.ShadowsOnly, r.shadowCastingMode != ShadowCastingMode.Off && DrawsTold.Shades(looks[k]), triangles, DrawsTold.Passes(looks[k]));
            }
        }
    }

    static string KindOf(Renderer r)
    {
        var t = r.transform;
        var top = t.root;
        string own = DrawsByKind.KindOf(t.name);
        if (t == top) return own;
        var under = t;
        while (under.parent != top) under = under.parent;
        string first = DrawsByKind.KindOf(top.name), second = DrawsByKind.KindOf(under.name);
        return under == t ? $"{first}/{own}" : r is SkinnedMeshRenderer ? $"{first}/bodies" : t.parent == under ? $"{first}/{second}/{own}" : $"{first}/{second}/{DrawsByKind.KindOf(t.parent.name)}";
    }
}
