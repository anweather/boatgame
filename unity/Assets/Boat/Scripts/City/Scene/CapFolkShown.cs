using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The town in the caps' people drawn (CapTown.Folk, CapPerson): those who stand, sit and work as one mesh, and each of those who walk (CapStroll) as twelve steps of one stride, the step shown by how far they have gone; all in one material coloured from a small palette. In play it walks them by the game's clock; a film asks for any moment by Step, and leaves out those who would come too near its eye.
public class CapFolkShown : MonoBehaviour
{
    const int Phases = 12;
    static Material cloth;

    sealed class Walker
    {
        public CapStroll stroll;
        public Transform at;
        public MeshFilter shown;
        public Mesh[] steps;
    }

    readonly List<Walker> walkers = new();
    readonly List<Object> made = new();

    public int Walking => walkers.Count;

    public static CapFolkShown Of(Transform parent, string name, IEnumerable<CapFolk> folk, IReadOnlyList<Vector4> eyes = null)
    {
        var shown = new GameObject(name).AddComponent<CapFolkShown>();
        shown.transform.SetParent(parent, false);
        shown.Make(folk, eyes);
        return shown;
    }

    void Make(IEnumerable<CapFolk> folk, IReadOnlyList<Vector4> eyes)
    {
        var still = new List<CapFolk>();
        foreach (var f in CapCompany.Gathered(folk.ToList(), CapLanding.Plan))
        {
            var stroll = CapStroll.Of(f, CapLanding.Plan);
            if (!CapFolkLaid.Clear(f, stroll, eyes)) continue;
            if (stroll == null)
            {
                still.Add(f);
                continue;
            }
            var w = new Walker { stroll = stroll, at = Stood(f.child ? "A child walking" : "Somebody walking", out var filter), shown = filter, steps = new Mesh[Phases] };
            for (int k = 0; k < Phases; k++) w.steps[k] = Meshed(new[] { new CapFolk(Vector3.zero, 0f, f.pose, f.child, f.number) }, 2f * Mathf.PI * k / Phases);
            walkers.Add(w);
        }
        Stood("Those who stand", out var all);
        all.sharedMesh = Meshed(still, float.NaN);
        Step(0f);
    }

    Transform Stood(string name, out MeshFilter filter)
    {
        var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(transform, false);
        go.GetComponent<MeshRenderer>().sharedMaterial = Cloth();
        filter = go.GetComponent<MeshFilter>();
        return go.transform;
    }

    Mesh Meshed(IEnumerable<CapFolk> folk, float step)
    {
        var laid = new CapFolkLaid(folk, step);
        var m = new Mesh { name = "Folk", indexFormat = laid.vertices.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        m.SetVertices(laid.vertices);
        m.SetNormals(laid.normals);
        m.SetUVs(0, laid.uvs);
        m.SetTriangles(laid.triangles, 0);
        m.RecalculateBounds();
        made.Add(m);
        return m;
    }

    static Material Cloth()
    {
        if (cloth != null) return cloth;
        var palette = new Texture2D(CapFolkLaid.Looks.Length, 1, TextureFormat.RGBA32, false) { name = "The folk's colours", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        for (int i = 0; i < palette.width; i++) palette.SetPixel(i, 0, CapFolkLaid.ColourAt(i));
        palette.Apply(false);
        return cloth = StandInLooks.Paletted(KitDrawn.Paint(KitLook.Cloth), palette, "Folk");
    }

    public void Step(float seconds)
    {
        foreach (var w in walkers)
        {
            var (at, turn, step) = w.stroll.At(seconds);
            w.at.localPosition = at;
            w.at.localRotation = Quaternion.Euler(0f, turn, 0f);
            w.shown.sharedMesh = w.steps[Mathf.FloorToInt(Mathf.Repeat(step / (2f * Mathf.PI), 1f) * Phases) % Phases];
        }
    }

    void Update()
    {
        using var cost = Cost.Of("CapFolkShown.Update");
        Step(GameClock.Time);
    }

    void OnDestroy()
    {
        foreach (var o in made) if (o != null) DestroyImmediate(o);
    }
}
