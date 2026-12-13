using System.Collections.Generic;
using UnityEngine;

// The ice wall drawn (W03): its strip (IceWall.Strip) made round the eye's longitude while the eye is within IceWall.SeenFrom of it, made again after IceWall.MoveBy of sailing along it, drawn in Boat/IceWall and solid near (its collider while the eye is within NearSolid), so no boat passes it; and the sea's cold share handed to the sea's shader as _IceWall every frame.
public class IceWallDrawn : MonoBehaviour
{
    public Shader shader;

    public const float NearSolid = 4000f;

    static readonly int IceWallId = Shader.PropertyToID("_IceWall");
    readonly List<Vector3> points = new();
    readonly List<Vector2> uv = new();
    readonly List<int> triangles = new();
    Mesh mesh;
    MeshRenderer shown;
    MeshCollider solid;
    float middle = float.NaN;
    int seedMade = int.MinValue;

    public bool Shown => shown != null && shown.enabled;

    void Update()
    {
        using var cost = Cost.Of("IceWallDrawn.Update");
        Shader.SetGlobalVector(IceWallId, new Vector4(IceWall.Line, IceWall.ColdFrom, IceWall.ColdFull, 0f));
        var cam = Camera.main;
        if (cam == null || !FarFaces.Filled || shader == null) return;
        var at = new Vector2(cam.transform.position.x, cam.transform.position.z);
        bool near = IceWall.Near(at);
        if (shown != null) shown.enabled = near;
        if (!near) return;
        int seed = FarFaces.Islands.Seed;
        float wanted = IceWall.StripMiddle(at.x, float.IsNaN(middle) ? at.x + 2f * IceWall.MoveBy : middle);
        if (wanted != middle || seed != seedMade) Make(seed, wanted);
        bool solidNow = IceWall.Off(seed, at) < NearSolid;
        if (solid.enabled != solidNow)
        {
            solid.sharedMesh = solidNow ? mesh : null;
            solid.enabled = solidNow;
        }
    }

    void Make(int seed, float at)
    {
        if (mesh == null)
        {
            mesh = new Mesh { name = "Ice wall", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            var go = new GameObject("Ice wall");
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            shown = go.AddComponent<MeshRenderer>();
            shown.sharedMaterial = new Material(shader);
            shown.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            solid = go.AddComponent<MeshCollider>();
            solid.enabled = false;
        }
        IceWall.Strip(seed, at, points, uv, triangles);
        mesh.Clear();
        mesh.SetVertices(points);
        mesh.SetUVs(0, uv);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.bounds = new Bounds(new Vector3(at, 300f, IceWall.Line), new Vector3(2f * IceWall.Span, 1200f, 4000f));
        if (solid.enabled) { solid.sharedMesh = null; solid.sharedMesh = mesh; }
        middle = at;
        seedMade = seed;
    }
}
