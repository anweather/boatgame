using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

public sealed class RaisedIsland
{
    public readonly IslandPlan plan;
    public readonly int worldSeed;
    public Islands owner;

    public int n;
    public float step;
    public float[] heights;
    public Vector3[] verts, normals;
    public Color[] colors;
    public Color32[] colorBytes;
    public Vector4[] looks, overs;
    public GroundLayers.Map layers;
    public FineGround fine;
    public PalmPlan.ShadeMap shade;
    public readonly List<Vector2> standing = new();

    public Task making, baking;
    public double makingFrom, makingTo, raisingFrom;
    public readonly List<(string step, double seconds)> madeSteps = new();
    public GameObject root;
    public Renderer ground;
    public MeshCollider collider;
    public readonly List<MeshCollider> colliders = new();
    public bool solid;
    public int collided;
    public readonly List<Renderer> near = new(), far = new();
    MaterialPropertyBlock shading;
    public MaterialPropertyBlock Shading => shading ??= new();
    public readonly List<IslandLods> lods = new();
    public Renderer[] parts;
    public bool shown = true;
    public IEnumerator later, raising;

    readonly Dictionary<System.Type, object> state = new();

    public RaisedIsland(IslandPlan plan, int worldSeed)
    {
        this.plan = plan;
        this.worldSeed = worldSeed;
    }

    public T Of<T>() where T : class, new()
    {
        lock (state)
        {
            if (!state.TryGetValue(typeof(T), out var o)) state[typeof(T)] = o = new T();
            return (T)o;
        }
    }

    public Vector3 Centre => new(plan.centre.x, 0f, plan.centre.y);

    public static Mesh MakeMesh(string name, Vector3[] verts, Vector3[] normals, Color[] colors, int[] tris, Vector4[] looks = null, Vector4[] overs = null, Vector4[] lichens = null)
    {
        var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(verts);
        mesh.SetNormals(normals);
        mesh.SetColors(colors);
        if (looks != null) mesh.SetUVs(1, looks);
        if (overs != null) mesh.SetUVs(2, overs);
        if (lichens != null) mesh.SetUVs(3, lichens);
        const MeshUpdateFlags quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers;
        mesh.SetIndexBufferParams(tris.Length, IndexFormat.UInt32);
        mesh.SetIndexBufferData(tris, 0, 0, tris.Length, quick | MeshUpdateFlags.DontRecalculateBounds);
        mesh.subMeshCount = 1;
        mesh.SetSubMesh(0, new SubMeshDescriptor(0, tris.Length, MeshTopology.Triangles), quick);
        return mesh;
    }

    public static MeshRenderer Part(Transform parent, string name, Mesh mesh, Material material)
    {
        var go = new GameObject(name) { hideFlags = HideFlags.DontSave | HideFlags.NotEditable };
        go.transform.SetParent(parent, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        var draw = go.AddComponent<MeshRenderer>();
        draw.sharedMaterial = material;
        return draw;
    }

    public static Texture2D Map(string name, int width, int height, TextureFormat format)
        => new(width, height, format, false, true) { name = name, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };

    public static void Destroy(Object o)
    {
        if (o == null) return;
        if (Application.isPlaying) Object.Destroy(o);
        else Object.DestroyImmediate(o);
    }
}

public sealed class IslandLods
{
    public LODGroup group;
    public Renderer[] near, far;
    public float size, nearTo, farTo;
    public bool sized, nearAsSeen;

    public void Set(float fieldOfView) => Set(fieldOfView, QualitySettings.lodBias);

    public void Set(float fieldOfView, float bias)
    {
        float farShare = Reach.Share(size, farTo, fieldOfView);
        float nearShare = nearAsSeen ? Mathf.Max(SmallLevels.Share(size, nearTo, fieldOfView, bias), farShare / SmallLevels.Below) : Reach.Share(size, nearTo, fieldOfView);
        group.SetLODs(new[] { new LOD(nearShare, near), new LOD(farShare, far) });
        if (sized) group.size = size;
    }
}
