using System.IO;
using UnityEngine;

// The picture a city's buildings wear from far off (#477), its texture and its material let go when what wears them is; and the folder beside the game where a city worked out once is kept (CityAfarKept), with the kept paintings, none under -no-island-cache.
public sealed class AfarWorn : MonoBehaviour
{
    public static string Folder { get; private set; }

    Material worn;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Known() => Folder = PaintingKept.Own is { } own ? Path.Combine(own, "cities") : null;

    public static Material On(Transform wearer, AfarSheet sheet)
    {
        var kept = wearer.gameObject.AddComponent<AfarWorn>();
        return kept.worn = KitDrawn.Afar(sheet);
    }

    public static MeshRenderer Drawn(Transform parent, string name, KitMesh.Skin k, Material material)
    {
        if (k.vertices.Count == 0 || material == null) return null;
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var m = new Mesh { name = name, indexFormat = k.vertices.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        m.SetVertices(k.vertices);
        m.SetNormals(k.normals);
        m.SetUVs(0, k.uvs);
        m.SetTriangles(k.triangles, 0);
        m.RecalculateBounds();
        go.AddComponent<MeshFilter>().sharedMesh = m;
        var drawn = go.AddComponent<MeshRenderer>();
        drawn.sharedMaterial = material;
        return drawn;
    }

    void OnDestroy()
    {
        if (worn == null) return;
        Destroy(worn.GetTexture("_BaseMap"));
        Destroy(worn);
    }
}
