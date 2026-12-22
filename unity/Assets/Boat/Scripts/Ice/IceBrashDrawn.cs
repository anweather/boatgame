using System.Collections.Generic;
using UnityEngine;

// The brash at the ice wall's foot drawn (W06): IceBrash's band round the eye's longitude, made again after IceBrash.MoveBy of sailing along the wall, drawn in Boat/IceBrash after the sea; the band's points within IceBrash.RideWithin of the eye set on the sea's own swell (IceFaces.Surface) every frame, the rest on still water, but for a ring wave's water (W27, IceFaces.AddedWater) they ride out to IceBrash.RingRideWithin while one is about; a calving's spreading brash and foam ring handed to its shader (Calved).
public class IceBrashDrawn : MonoBehaviour
{
    public Shader shader;

    static readonly int CalvedId = Shader.PropertyToID("_IceCalved");
    static readonly int CalvedSinceId = Shader.PropertyToID("_IceCalvedSince");

    Mesh mesh;
    MeshRenderer shown;
    Material material;
    float madeAt = float.NaN;
    readonly List<Vector3> points = new();
    readonly List<Vector2> uv = new();
    readonly List<int> triangles = new();
    Vector3[] places = new Vector3[0];
    float[] heights = new float[0];
    Vector3[] flow = new Vector3[0];
    int[] riders = new int[0];
    Vector3[] ringPlaces = new Vector3[0];
    float[] ringHeights = new float[0];
    Vector3[] ringFlow = new Vector3[0];
    int rode;
    Vector3[] moved = new Vector3[0];

    public static void Calved(Vector2 at, float width, float since) => Shader.SetGlobalVector(CalvedId, new Vector4(at.x - World.By.x, at.y - World.By.y, width, since));

    public static void NoneCalved() => Shader.SetGlobalVector(CalvedId, new Vector4(0f, 0f, 0f, -1f));

    void Update()
    {
        using var cost = Cost.Of("IceBrashDrawn.Update");
        var cam = Camera.main;
        if (cam == null || !FarFaces.Filled || shader == null) return;
        transform.position = World.InScene(Vector3.zero);
        var eye = World.Of(cam.transform.position);
        int seed = FarFaces.Islands.Seed;
        bool near = IceWall.FaceZ(seed, eye.x) - eye.z < IceBrash.Out + 3000f;
        if (shown != null) shown.enabled = near;
        if (!near) return;
        if (mesh == null || float.IsNaN(madeAt) || Mathf.Abs(World.Toward(madeAt, eye.x)) > IceBrash.MoveBy) Make(seed, eye.x);
        Ride(eye);
    }

    void Make(int seed, float x)
    {
        if (mesh == null)
        {
            mesh = new Mesh { name = "Brash field", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.MarkDynamic();
            var go = new GameObject("Brash field");
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            shown = go.AddComponent<MeshRenderer>();
            material = new Material(shader) { name = "Brash field" };
            shown.sharedMaterial = material;
            shown.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        madeAt = x;
        IceBrash.Band(seed, x, points, uv, triangles);
        mesh.Clear();
        mesh.SetVertices(points);
        mesh.SetUVs(0, uv);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.bounds = new Bounds(new Vector3(x, 0f, IceWall.Line - IceBrash.Out * 0.5f), new Vector3(2f * IceBrash.Reach + 100f, 20f, IceBrash.Out + 2f * IceWall.BayDeep + 400f));
        if (moved.Length != points.Count)
        {
            moved = new Vector3[points.Count];
            places = new Vector3[points.Count];
            heights = new float[points.Count];
            flow = new Vector3[points.Count];
            riders = new int[2 * points.Count];
            ringPlaces = new Vector3[points.Count];
            ringHeights = new float[points.Count];
            ringFlow = new Vector3[points.Count];
        }
        points.CopyTo(moved);
        rode = 0;
    }

    void Ride(Vector3 eye)
    {
        var surface = IceFaces.Surface?.Invoke();
        if (surface == null || points.Count == 0) return;
        bool rodeBefore = rode > 0;
        for (int k = 0; k < rode; k++) moved[riders[k]].y = 0f;
        int rows = IceBrash.Rows.Length, columns = points.Count / rows;
        float column = World.Toward(points[0].x, eye.x) / IceBrash.Each;
        int span = Mathf.CeilToInt(IceBrash.RideWithin / IceBrash.Each) + 1;
        int first = Mathf.Max(0, Mathf.FloorToInt(column) - span), last = Mathf.Min(columns - 1, Mathf.CeilToInt(column) + span);
        var at = new Vector2(eye.x, eye.z);
        int n = 0;
        for (int c = first; c <= last; c++)
            for (int j = 0; j < rows; j++)
            {
                int i = c * rows + j;
                var p = points[i];
                if (World.Distance(at, new Vector2(p.x, p.z)) >= IceBrash.RideWithin) continue;
                places[n] = World.InScene(p);
                riders[n] = i;
                n++;
            }
        if (n > 0) surface.SampleMany(places, n, heights, flow);
        for (int k = 0; k < n; k++)
        {
            int i = riders[k];
            float d = World.Distance(at, new Vector2(points[i].x, points[i].z));
            moved[i].y = heights[k] * Mathf.Clamp01((IceBrash.RideWithin - d) / 40f);
        }
        int near = n;
        var added = IceFaces.AddedWater;
        if (added != null && added(ringPlaces, 0, ringHeights, ringFlow))
        {
            int reach = Mathf.CeilToInt(IceBrash.RingRideWithin / IceBrash.Each) + 1;
            int from = Mathf.Max(0, Mathf.FloorToInt(column) - reach), to = Mathf.Min(columns - 1, Mathf.CeilToInt(column) + reach);
            int m = 0;
            for (int c = from; c <= to; c++)
                for (int j = 0; j < rows; j++)
                {
                    int i = c * rows + j;
                    var p = points[i];
                    float d = World.Distance(at, new Vector2(p.x, p.z));
                    if (d < IceBrash.RideWithin - 40f || d >= IceBrash.RingRideWithin) continue;
                    ringPlaces[m] = World.InScene(p);
                    riders[n + m] = i;
                    m++;
                }
            if (m > 0 && added(ringPlaces, m, ringHeights, ringFlow))
                for (int k = 0; k < m; k++)
                {
                    int i = riders[n + k];
                    float d = World.Distance(at, new Vector2(points[i].x, points[i].z));
                    float weight = Mathf.Clamp01((IceBrash.RingRideWithin - d) / 120f) * Mathf.Clamp01((d - IceBrash.RideWithin + 40f) / 40f);
                    moved[i].y += ringHeights[k] * weight;
                }
            n += m;
        }
        rode = n;
        if (n > 0 || rodeBefore) mesh.SetVertices(moved);
    }

    void OnDisable() => NoneCalved();
}
