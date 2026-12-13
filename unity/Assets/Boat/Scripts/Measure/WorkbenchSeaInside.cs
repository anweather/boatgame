using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// The boat workbench's sea-inside check (C179, BoatWorkbenchPlan.SeaShows): the workbench's eye stood above one vessel looking down into her, the clock held, the screen taken with the sea and again with the sea hidden, and the pixels inside her lid (the hull's opening, projected) that differ counted: where the sea shows inside the hull. For tools/measure/boats/workbench.mjs (faults).
public class WorkbenchSeaInside : MonoBehaviour
{
    static readonly Dictionary<string, string> found = new();

    public static bool Busy { get; private set; }

    public static string Last(string vessel) => found.TryGetValue(Key(vessel), out var s) ? s : null;

    static string Key(string vessel) => BoatWorkbenchPlan.TryNamed(vessel, out var v) ? BoatWorkbenchPlan.NameOf(v) : vessel;

    public static string Measure(string vessel)
    {
        var eye = WorkbenchEye.Here;
        if (eye == null) return "no workbench eye";
        if (!eye.TryGetComponent<WorkbenchSeaInside>(out var runner)) runner = eye.gameObject.AddComponent<WorkbenchSeaInside>();
        Busy = true;
        runner.StartCoroutine(runner.Look(Key(vessel)));
        return "measuring " + Key(vessel);
    }

    IEnumerator Look(string vessel)
    {
        var eye = WorkbenchEye.Here;
        var was = eye.eye;
        WorkbenchEye.Show(vessel, BoatWorkbenchPlan.Eye.Above.ToString());
        for (int i = 0; i < 3; i++) yield return null;
        GameClock.Hold(true);
        yield return null;
        yield return new WaitForEndOfFrame();
        var with = ScreenCapture.CaptureScreenshotAsTexture();
        var sea = SeaInScene.Handed.InScene;
        var hidden = new List<Renderer>();
        if (sea != null)
            foreach (var r in sea.GetComponentsInChildren<Renderer>())
                if (r.enabled) { r.enabled = false; hidden.Add(r); }
        yield return null;
        yield return new WaitForEndOfFrame();
        var without = ScreenCapture.CaptureScreenshotAsTexture();
        foreach (var r in hidden) r.enabled = true;
        found[vessel] = Count(vessel, with, without);
        Destroy(with);
        Destroy(without);
        GameClock.Hold(false);
        WorkbenchEye.Show(vessel, was.ToString());
        Busy = false;
    }

    static string Count(string vessel, Texture2D with, Texture2D without)
    {
        var boat = GameObject.Find(vessel);
        var cam = Camera.main;
        if (boat == null || cam == null) return "not found";
        MeshFilter lid = null;
        foreach (var f in boat.GetComponentsInChildren<MeshFilter>())
            if (f.name.StartsWith("Lid") && f.sharedMesh != null) { lid = f; break; }
        if (lid == null) return "no lid";
        int w = with.width, h = with.height;
        var inside = new bool[w * h];
        var verts = lid.sharedMesh.vertices;
        var tris = lid.sharedMesh.triangles;
        float sx = w / (float)cam.pixelWidth, sy = h / (float)cam.pixelHeight;
        var flat = new Vector2[verts.Length];
        for (int i = 0; i < verts.Length; i++)
        {
            var p = cam.WorldToScreenPoint(lid.transform.TransformPoint(verts[i]));
            flat[i] = new Vector2(p.x * sx, p.y * sy);
        }
        for (int t = 0; t + 2 < tris.Length; t += 3)
        {
            Vector2 a = flat[tris[t]], b = flat[tris[t + 1]], c = flat[tris[t + 2]];
            int x0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.x, Mathf.Min(b.x, c.x)))), x1 = Mathf.Min(w - 1, Mathf.CeilToInt(Mathf.Max(a.x, Mathf.Max(b.x, c.x))));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(a.y, Mathf.Min(b.y, c.y)))), y1 = Mathf.Min(h - 1, Mathf.CeilToInt(Mathf.Max(a.y, Mathf.Max(b.y, c.y))));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                    if (BoatWorkbenchPlan.Inside(new Vector2(x + 0.5f, y + 0.5f), a, b, c)) inside[y * w + x] = true;
        }
        var (shows, count) = BoatWorkbenchPlan.SeaShows(Bytes(with), Bytes(without), inside);
        return count == 0 ? "lid not in view" : $"{100f * shows / count:0.00}% ({shows} of {count} pixels)";
    }

    static byte[] Bytes(Texture2D t)
    {
        var px = t.GetPixels32();
        var b = new byte[px.Length * 3];
        for (int i = 0; i < px.Length; i++) { b[3 * i] = px[i].r; b[3 * i + 1] = px[i].g; b[3 * i + 2] = px[i].b; }
        return b;
    }
}
