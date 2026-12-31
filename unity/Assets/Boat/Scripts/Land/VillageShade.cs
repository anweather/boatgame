using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// The village's shadows (#1647): what the merged village casts laid again on a worker as ShadeCells, one mesh a square of it whatever its looks, so each of the sun's shadow squares is handed only the squares it holds, whole about the eye and light farther off, the light shapes joined with their neighbours' (JoinedDrawn). Until they are all made the village casts its own shadows as before, and with the stand-ins switched off it does again.
public sealed class VillageShade : MonoBehaviour
{
    public const double SliceMs = 1.5;
    public const float LooksPast = 0.5f;
    const string Indoors = " indoors)";

    sealed class Stood
    {
        public ShadeCells.Cell cell;
        public MeshFilter filter;
        public Mesh[] meshes;
        public int level;
        public int[] tris, sheets;
        public bool looked;
    }

    [StructLayout(LayoutKind.Sequential)]
    struct Corner
    {
        public Vector3 position, normal;
    }

    static readonly VertexAttributeDescriptor[] Layout =
    {
        new(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
        new(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3),
    };

    readonly JoinedDrawn<Corner> tris = new(ShadeCells.JoinedSquare, Layout), sheets = new(ShadeCells.JoinedSquare, Layout);

    readonly List<Stood> stood = new();
    List<Renderer> casting;
    Material[] materials;
    Transform root;
    bool off;
    Vector3 looked = Vector3.one * float.MaxValue;

    public bool Ready { get; private set; }
    public bool HasRead { get; private set; }

    public static VillageShade Make(GameObject village, IReadOnlyList<Renderer> whole)
    {
        var casting = new List<Renderer>();
        foreach (var r in whole)
            if (r.shadowCastingMode == ShadowCastingMode.On) casting.Add(r);
        if (casting.Count == 0) return null;
        var shade = village.AddComponent<VillageShade>();
        shade.casting = casting;
        shade.StartCoroutine(shade.Laid());
        return shade;
    }

    IEnumerator Laid()
    {
        var skins = new List<ShadeCells.Skin>();
        foreach (var r in casting)
        {
            var mesh = r.GetComponent<MeshFilter>().sharedMesh;
            skins.Add(new ShadeCells.Skin(mesh.vertices, mesh.triangles, r.sharedMaterial.name.EndsWith(Indoors), r.sharedMaterial.HasProperty("_Cull") && r.sharedMaterial.GetFloat("_Cull") == (float)CullMode.Off));
            yield return null;
        }
        HasRead = true;
        var making = LowWork.Run(() => new ShadeCells(skins));
        while (!making.IsCompleted) yield return null;
        if (making.IsFaulted)
        {
            Debug.LogException(making.Exception);
            yield break;
        }
        root = new GameObject("What throws the village's shade").transform;
        root.SetParent(transform, false);
        root.gameObject.SetActive(false);
        materials = new[] { CullMode.Off, CullMode.Back }.Select(cull =>
        {
            var made = new Material(casting[0].sharedMaterial) { name = "The village's shade", hideFlags = HideFlags.DontSave };
            made.SetFloat("_Cull", (float)cull);
            return made;
        }).ToArray();
        double from = GameClock.WorkerSeconds;
        foreach (var cell in making.Result.cells)
        {
            var meshes = System.Array.ConvertAll(cell.shapes[..ShadeCells.OwnShapes], MeshOf);
            var go = new GameObject("Shade");
            go.transform.SetParent(root, false);
            var one = new Stood { cell = cell, filter = go.AddComponent<MeshFilter>(), meshes = meshes };
            one.filter.sharedMesh = meshes[0];
            var drawn = go.AddComponent<MeshRenderer>();
            drawn.sharedMaterials = cell.shapes.Any(s => s.sheets.Length > 0) ? materials : new[] { materials[0] };
            drawn.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            one.tris = System.Array.ConvertAll(cell.shapes[ShadeCells.OwnShapes..], s => Joined(tris, cell, s, s.tris));
            one.sheets = System.Array.ConvertAll(cell.shapes[ShadeCells.OwnShapes..], s => Joined(sheets, cell, s, s.sheets));
            stood.Add(one);
            System.Array.Clear(cell.shapes, 0, cell.shapes.Length);
            if ((GameClock.WorkerSeconds - from) * 1000.0 < SliceMs) continue;
            yield return null;
            from = GameClock.WorkerSeconds;
        }
        for (int k = 0; k < materials.Length; k++)
            foreach (var part in (k == 0 ? tris : sheets).Raise(root, "Shade, joined", materials[k]))
            {
                if (part != null) part.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
                yield return null;
            }
        Ready = true;
        Hand();
    }

    static int Joined(JoinedDrawn<Corner> into, ShadeCells.Cell cell, ShadeCells.Shape of, int[] faces)
    {
        if (faces.Length == 0) return -1;
        var own = LandLevels.Own(faces, of.at.Length);
        return into.Add(cell.lo, cell.hi, System.Array.ConvertAll(own.corners, k => new Corner { position = of.at[k], normal = of.ways[k] }), own.tris);
    }

    static Mesh MeshOf(ShadeCells.Shape shape)
    {
        if (shape.Triangles == 0) return null;
        var mesh = new Mesh { name = "Village's shade", hideFlags = HideFlags.DontSave, indexFormat = shape.at.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        mesh.SetVertices(shape.at);
        mesh.SetNormals(shape.ways);
        mesh.subMeshCount = 2;
        mesh.SetTriangles(shape.tris, 0);
        mesh.SetTriangles(shape.sheets, 1);
        mesh.RecalculateBounds();
        mesh.UploadMeshData(true);
        return mesh;
    }

    void Hand()
    {
        bool ours = Ready && !off;
        root.gameObject.SetActive(ours);
        foreach (var r in casting)
            if (r != null) r.shadowCastingMode = ours ? ShadowCastingMode.Off : ShadowCastingMode.On;
    }

    public void Switch(bool off)
    {
        this.off = off;
        if (Ready) Hand();
    }

    public void LetGo()
    {
        StopAllCoroutines();
        Drop();
        if (root != null) DestroyImmediate(root.gameObject);
        DestroyImmediate(this);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("VillageShade.LateUpdate");
        var cam = Camera.main;
        if (!Ready || off || cam == null) return;
        var eye = transform.InverseTransformPoint(cam.transform.position);
        if ((eye - looked).sqrMagnitude < LooksPast * LooksPast) return;
        looked = eye;
        bool low = Settings.LowDetail;
        foreach (var one in stood)
        {
            int level = ShadeCells.LevelAt(StandIns.Seen(one.cell.Away(eye), low), one.level);
            if (level == one.level && one.looked) continue;
            one.filter.sharedMesh = level < one.meshes.Length ? one.meshes[level] : null;
            for (int k = 0; k < one.tris.Length; k++)
            {
                if (one.tris[k] >= 0) tris.Show(one.tris[k], level == k + one.meshes.Length);
                if (one.sheets[k] >= 0) sheets.Show(one.sheets[k], level == k + one.meshes.Length);
            }
            one.level = level;
            one.looked = true;
        }
        tris.Hand();
        sheets.Hand();
    }

    void OnDestroy() => Drop();

    void Drop()
    {
        foreach (var one in stood)
            foreach (var mesh in one.meshes)
                if (mesh != null) RaisedIsland.Destroy(mesh);
        stood.Clear();
        tris.Drop();
        sheets.Drop();
        if (materials != null)
            foreach (var m in materials) RaisedIsland.Destroy(m);
        materials = null;
    }
}
