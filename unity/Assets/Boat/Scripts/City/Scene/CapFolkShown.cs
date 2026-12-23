using System.Collections.Generic;
using UnityEngine;

// The town in the caps' people drawn (CapTown.Folk, CapPerson): those who stand, sit and work as one mesh, and each of those who walk (CapStroll) as twelve steps of one stride, the step shown by how far they have gone; all in one material coloured from a small palette. In play it walks them by the game's clock, one who meets the player waits till they have passed, and those who stand cannot be walked through; a film asks for any moment by Step, and leaves out those who would come too near its eye.
public class CapFolkShown : MonoBehaviour
{
    static Material cloth;

    sealed class Walker
    {
        public CapStroll stroll;
        public Transform at;
        public MeshFilter shown;
        public Mesh[] steps;
        public float waited;
        public Vector3 heads;
    }

    const float Solid = 0.2f, Tall = 1.6f, Low = 1.15f, Small = 0.72f, SameFloor = 1.5f;

    readonly List<Walker> walkers = new();
    readonly List<Object> made = new();
    FolkSolid solid;

    public int Walking => walkers.Count;

    public static CapFolkShown Of(Transform parent, string name, IEnumerable<CapFolk> folk, IReadOnlyList<Vector4> eyes = null)
    {
        var shown = In(parent, name);
        foreach (var _ in shown.Laying(new CapFolkMade(folk, eyes))) { }
        return shown;
    }

    public static CapFolkShown In(Transform parent, string name)
    {
        var shown = new GameObject(name).AddComponent<CapFolkShown>();
        shown.transform.SetParent(parent, false);
        return shown;
    }

    public IEnumerable<int> Laying(CapFolkMade folk)
    {
        Stood("Those who stand", out var all);
        all.sharedMesh = Meshed(folk.still);
        foreach (var f in folk.standing)
        {
            var c = all.gameObject.AddComponent<CapsuleCollider>();
            c.radius = Solid;
            c.height = (f.pose == CapPose.Sit ? Low : Tall) * (f.child ? Small : 1f);
            c.center = f.at + Vector3.up * (c.height * 0.5f);
            (solid ??= new FolkSolid(this)).Stands(f.at, c.height, f.child);
        }
        foreach (var f in folk.walkers)
        {
            var w = new Walker { stroll = f.stroll, at = Stood(f.stroll.folk.child ? "A child walking" : "Somebody walking", out var filter), shown = filter, steps = new Mesh[CapFolkMade.Phases] };
            for (int k = 0; k < w.steps.Length; k++) w.steps[k] = Meshed(f.steps[k]);
            walkers.Add(w);
            yield return walkers.Count;
        }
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

    Mesh Meshed(CapFolkLaid laid)
    {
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

    bool Waits(Walker w, Vector3 by)
    {
        var to = by - w.at.localPosition;
        if (Mathf.Abs(to.y) > SameFloor) return false;
        to.y = 0f;
        return to.sqrMagnitude < FolkSolid.GivesWay * FolkSolid.GivesWay && Vector3.Dot(to, w.heads) > 0f;
    }

    public void Step(float seconds, Vector3? past = null)
    {
        foreach (var w in walkers)
        {
            if (past is { } by && Waits(w, by)) w.waited += GameClock.Step;
            var (at, turn, step) = CapFolkAside.Of(w.stroll, seconds - w.waited);
            w.heads = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
            w.at.localPosition = at;
            w.at.localRotation = Quaternion.Euler(0f, turn, 0f);
            w.shown.sharedMesh = w.steps[Mathf.FloorToInt(Mathf.Repeat(step / (2f * Mathf.PI), 1f) * w.steps.Length) % w.steps.Length];
        }
    }

    void Update()
    {
        using var cost = Cost.Of("CapFolkShown.Update");
        Vector3? past = Crews.Here is { } here ? transform.InverseTransformPoint(here.transform.position) : null;
        Step(GameClock.Time, past);
        solid ??= new FolkSolid(this);
        solid.Begin(transform, past);
        foreach (var w in walkers) solid.Walks(w.at, past, w.stroll.folk.child ? Tall * Small : Tall, w.stroll.folk.child);
        solid.End();
    }

    void OnDisable() => solid?.Gone();

    void OnDestroy()
    {
        foreach (var o in made) if (o != null) DestroyImmediate(o);
    }
}
