using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The people of a kept town at one hour drawn (TownFolkMade): those who stand, sit and work as one mesh, and each who walks (TownStroll) as twelve steps of one stride, the step shown by how far they have gone; everybody of one dress shares its twelve meshes. All in one material, coloured from the hour's own small palette.
public sealed class TownFolkShown : MonoBehaviour
{
    static readonly int LookId = Shader.PropertyToID("_BaseMap");

    sealed class Walker
    {
        public TownStroll stroll;
        public Transform at;
        public MeshFilter shown;
        public Mesh[] steps;
    }

    readonly List<Walker> walkers = new();
    readonly List<Object> made = new();
    Material cloth;

    public IEnumerable<int> Laying(TownFolkMade folk)
    {
        var palette = new Texture2D(Mathf.Max(1, folk.palette.Count), 1, TextureFormat.RGBA32, false) { name = "The folk's colours", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        for (int i = 0; i < folk.palette.Count; i++) palette.SetPixel(i, 0, folk.palette[i]);
        palette.Apply(false);
        made.Add(palette);
        cloth = StandInLooks.Paletted(KitDrawn.Paint(KitLook.Cloth), palette, "Folk");
        made.Add(cloth);
        if (folk.still.triangles.Count > 0)
        {
            Stood("Those who stand", out var all);
            all.sharedMesh = Meshed(folk.still);
        }
        yield return 0;
        var dressed = new Dictionary<TownFolkMade.Shape[], Mesh[]>();
        foreach (var (stroll, steps) in folk.walkers)
        {
            if (!dressed.TryGetValue(steps, out var meshes))
            {
                dressed[steps] = meshes = new Mesh[steps.Length];
                for (int k = 0; k < meshes.Length; k++) meshes[k] = Meshed(steps[k]);
            }
            walkers.Add(new Walker { stroll = stroll, at = Stood(stroll.person.who.Young ? "A child walking" : "Somebody walking", out var filter), shown = filter, steps = meshes });
            yield return walkers.Count;
        }
        Step(GameClock.Time);
    }

    Transform Stood(string name, out MeshFilter filter)
    {
        var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(transform, false);
        go.GetComponent<MeshRenderer>().sharedMaterial = cloth;
        filter = go.GetComponent<MeshFilter>();
        return go.transform;
    }

    Mesh Meshed(TownFolkMade.Shape shape)
    {
        var m = new Mesh { name = "Folk", indexFormat = shape.vertices.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        m.SetVertices(shape.vertices);
        m.SetNormals(shape.normals);
        m.SetUVs(0, shape.uvs);
        m.SetTriangles(shape.triangles, 0);
        m.RecalculateBounds();
        m.UploadMeshData(true);
        made.Add(m);
        return m;
    }

    void Step(float seconds)
    {
        foreach (var w in walkers)
        {
            var (at, turn, step) = w.stroll.At(seconds);
            w.at.localPosition = at;
            w.at.localRotation = Quaternion.Euler(0f, turn, 0f);
            w.shown.sharedMesh = w.steps[Mathf.FloorToInt(Mathf.Repeat(step / (2f * Mathf.PI), 1f) * w.steps.Length) % w.steps.Length];
        }
    }

    void Update()
    {
        using var cost = Cost.Of("TownFolkShown.Update");
        Step(GameClock.Time);
    }

    void OnDestroy()
    {
        foreach (var o in made) if (o != null) Destroy(o);
    }
}
