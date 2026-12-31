using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public sealed partial class RaisedIsland
{
    public Islands owner;
    public GameObject root;
    public Renderer ground;
    public MeshCollider collider;
    public readonly HashSet<MeshCollider> colliders = new();
    public bool solid;
    public volatile bool letGo;
    public readonly List<System.Threading.Tasks.Task> bakes = new();
    public readonly HashSet<EntityId> baked = new();
    public int collided;
    public readonly List<Renderer> near = new(), far = new();
    MaterialPropertyBlock shading;
    public MaterialPropertyBlock Shading => shading ??= new();
    public readonly List<IslandLods> lods = new();
    public Renderer[] parts;
    public bool shown = true, comesUnseen;
    public IEnumerator later, raising, colliding;

    public bool Stands => root != null && raising == null && solid;

    public int WorkDone => madeSteps.Count + raisedSteps + collided;
    public static int WorkInAll => RaisingStep.ByMake.Length + 2 * RaisingStep.ByRaise.Length;

    public static Mesh SolidMesh(string name, Vector3[] verts, int[] tris)
    {
        var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(verts);
        Indexed(mesh, tris);
        return mesh;
    }

    public static Mesh MakeMesh(string name, Vector3[] verts, Vector3[] normals, Color[] colors, int[] tris, Vector4[] looks = null, Vector4[] overs = null, Vector4[] lichens = null)
    {
        var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(verts);
        mesh.SetNormals(normals);
        mesh.SetColors(colors);
        if (looks != null) mesh.SetUVs(1, looks);
        if (overs != null) mesh.SetUVs(2, overs);
        if (lichens != null) mesh.SetUVs(3, lichens);
        Indexed(mesh, tris);
        return mesh;
    }

    static void Indexed(Mesh mesh, int[] tris)
    {
        const MeshUpdateFlags quick = MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers;
        mesh.SetIndexBufferParams(tris.Length, IndexFormat.UInt32);
        mesh.SetIndexBufferData(tris, 0, 0, tris.Length, quick | MeshUpdateFlags.DontRecalculateBounds);
        mesh.subMeshCount = 1;
        mesh.SetSubMesh(0, new SubMeshDescriptor(0, tris.Length, MeshTopology.Triangles), quick);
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
        float farShare = ViewSums.Share(size, farTo, fieldOfView);
        float nearShare = nearAsSeen ? Mathf.Max(SmallLevels.Share(size, nearTo, fieldOfView, bias), farShare / SmallLevels.Below) : ViewSums.Share(size, nearTo, fieldOfView);
        group.SetLODs(new[] { new LOD(nearShare, near), new LOD(farShare, far) });
        if (sized) group.size = size;
    }
}
