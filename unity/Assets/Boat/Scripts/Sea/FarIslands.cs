using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The home island and the wreck island seen from far off (B164), as the forest island is (ForestBeacon): each drawn past NearWithin of its middle as one coarse shape with its palms' crowns on it (IslandFar), in the far air ForestBeacon sets (FarAir.hlsl), sunk by the curve of the world and drawn nearer and smaller past the camera's reach, out to SeenTo; nearer, Islands shows the island itself.
[ExecuteAlways]
public class FarIslands : MonoBehaviour
{
    public const float NearWithin = 2000f, SeenTo = 40000f;

    public static FarIslands Instance { get; private set; }

    sealed class Far
    {
        public IslandPlan plan;
        public Task<ForestFar.Shape> making;
        public Mesh mesh;
        public float highest;
    }

    readonly List<Far> far = new();
    int madeFor = int.MinValue;
    [System.NonSerialized] Material island;

    public static bool Holds(IslandPlan plan, int worldSeed) => Instance != null && Instance.isActiveAndEnabled && IslandFar.IsSeen(plan, worldSeed);

    void OnEnable()
    {
        Instance = this;
        var shader = Shader.Find(ForestBeacon.IslandShader);
        if (shader == null) Debug.LogError($"FarIslands: no shader {ForestBeacon.IslandShader} in this build");
        else island = new Material(shader) { name = ForestBeacon.IslandShader, hideFlags = HideFlags.DontSave };
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
        Clear();
        if (island != null)
        {
            if (Application.isPlaying) Destroy(island);
            else DestroyImmediate(island);
        }
        island = null;
        madeFor = int.MinValue;
    }

    void Clear()
    {
        foreach (var f in far)
            if (f.mesh != null)
            {
                if (Application.isPlaying) Destroy(f.mesh);
                else DestroyImmediate(f.mesh);
            }
        far.Clear();
    }

    void Update()
    {
        using var cost = Cost.Of("FarIslands.Update");
        var islands = Islands.Instance;
        int seed = islands != null ? islands.seed : 1;
        if (madeFor != seed)
        {
            madeFor = seed;
            Clear();
            foreach (var plan in IslandFar.Seen(seed))
            {
                var p = plan;
                far.Add(new Far { plan = p, making = Task.Run(() => IslandFar.Make(p, PalmGroves.Place(p, seed))) });
            }
        }
        var cam = Camera.main;
        foreach (var f in far)
        {
            if (f.mesh == null && f.making != null && (f.making.IsCompleted || !Application.isPlaying))
            {
                if (f.making.IsFaulted) Debug.LogException(f.making.Exception);
                else Raise(f, f.making.Result);
                f.making = null;
            }
            if (cam == null || f.mesh == null || island == null) continue;
            var eye = new Vector2(cam.transform.position.x, cam.transform.position.z);
            var centre = Nearest(f.plan.centre, eye);
            float away = (centre - eye).magnitude;
            if (away < NearWithin || away > SeenTo) continue;
            var at = new Vector3(centre.x, 0f, centre.y);
            var rp = new RenderParams(island) { worldBounds = ForestBeacon.Bounds(cam.transform.position, at, f.plan.half, f.highest), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false };
            Graphics.RenderMesh(rp, f.mesh, 0, Matrix4x4.Translate(at));
        }
    }

    static void Raise(Far f, ForestFar.Shape s)
    {
        f.mesh = new Mesh { name = "Island, far", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        f.mesh.vertices = s.verts;
        f.mesh.normals = s.normals;
        f.mesh.colors = s.colors;
        f.mesh.triangles = s.tris;
        f.mesh.RecalculateBounds();
        f.highest = s.highest;
    }

    public static Vector2 Nearest(Vector2 centre, Vector2 eye) => new Vector2(centre.x + Mathf.Round((eye.x - centre.x) / World.Around) * World.Around, centre.y);
}
