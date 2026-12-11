using UnityEngine;
using UnityEngine.Rendering;

// The shells of grass on one island's ground near the view (B98): the patch of the ground's grid GrassPlan picks
// round the view, as a mesh, drawn GrassPlan.Shells times with Grass.shader, each shell a little higher; built again on a worker into kept lists when the view has moved 6 m (T86), only its upload on the main thread; where the island's plan keeps ground clear (C66, IslandPlan.built: a great city's floors) a texture of it cuts the blades.
public sealed class GrassShells
{
    public static bool Hidden { get; set; }
    public static GrassSetting Setting { get; set; }

    static readonly int ShellId = Shader.PropertyToID("_GrassShell"), SlabId = Shader.PropertyToID("_GrassSlab"), OffId = Shader.PropertyToID("_GrassOff"), OffRectId = Shader.PropertyToID("_GrassOffRect");

    readonly IslandPlan plan;
    readonly float[] heights;
    readonly Color32[] colors;
    readonly int n;
    readonly float step;
    readonly MaterialPropertyBlock[] shells = new MaterialPropertyBlock[GrassPlan.Shells];
    readonly MaterialPropertyBlock[] few = new MaterialPropertyBlock[GrassPlan.FewShells];
    readonly System.Collections.Generic.List<int> near = new(), far = new();
    Mesh mesh;
    Texture2D off;
    readonly GrassPlan.Builder builder = new();
    System.Threading.Tasks.Task building;
    bool built;
    Vector2 centre;
    int triangles;

    public int Triangles => triangles;

    public GrassShells(IslandPlan plan, float[] heights, Color32[] colors, int n, float step, System.Action<MaterialPropertyBlock> shade)
    {
        this.plan = plan;
        this.heights = heights;
        this.colors = colors;
        this.n = n;
        this.step = step;
        Fill(shells, shade);
        Fill(few, shade);
        Kept(plan.built);
    }

    static void Fill(MaterialPropertyBlock[] blocks, System.Action<MaterialPropertyBlock> shade)
    {
        for (int s = 0; s < blocks.Length; s++)
        {
            blocks[s] = new MaterialPropertyBlock();
            shade(blocks[s]);
            blocks[s].SetFloat(ShellId, (s + 1f) / blocks.Length);
            blocks[s].SetFloat(SlabId, 1f / blocks.Length);
        }
    }

    void Kept(KeptGround kept)
    {
        if (kept == null) return;
        off = new Texture2D(kept.wide, kept.deep, TextureFormat.R8, false, true) { name = "Grass kept off", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
        off.LoadRawTextureData(kept.cells);
        off.Apply(false, true);
        var rect = new Vector4(kept.from.x - kept.cell * 0.5f, kept.from.y - kept.cell * 0.5f, 1f / (kept.cell * kept.wide), 1f / (kept.cell * kept.deep));
        foreach (var blocks in new[] { shells, few })
            foreach (var shell in blocks)
            {
                shell.SetTexture(OffId, off);
                shell.SetVector(OffRectId, rect);
            }
    }

    System.Threading.Tasks.Task BuildAway(Vector2 at)
    {
        var b = builder;
        var p = plan;
        float[] h = heights;
        Color32[] c = colors;
        int size = n;
        float grid = step;
        return System.Threading.Tasks.Task.Run(() => b.Build(p, h, c, size, grid, at, GrassPlan.Reach + GrassPlan.MovedBy));
    }

    public void Draw(Material material, Camera camera, Matrix4x4 toWorld)
    {
        if (Hidden) return;
        var eye = camera.transform.position;
        var at = new Vector2(eye.x, eye.z);
        var local = at - plan.centre;
        float edge = plan.half + GrassPlan.Reach;
        if (Mathf.Abs(local.x) > edge || Mathf.Abs(local.y) > edge || eye.y > GrassPlan.HighestEye) return;
        if (building != null && building.IsCompleted)
        {
            building = null;
            Upload();
        }
        if (!built)
        {
            builder.Build(plan, heights, colors, n, step, at, GrassPlan.Reach + GrassPlan.MovedBy);
            Upload();
        }
        else if (building == null && GrassPlan.Moved(centre, at)) building = BuildAway(at);
        if (triangles == 0) return;
        var bounds = mesh.bounds;
        var rp = new RenderParams(material)
        {
            shadowCastingMode = ShadowCastingMode.Off,
            receiveShadows = true,
            worldBounds = new Bounds(toWorld.MultiplyPoint3x4(bounds.center), bounds.size + Vector3.one),
        };
        Shells(rp, 0, Setting == GrassSetting.HalfShells ? few : shells, toWorld);
        if (mesh.subMeshCount > 1) Shells(rp, 1, Setting == GrassSetting.FarHalf ? few : shells, toWorld, Setting == GrassSetting.TopNear ? GrassPlan.FewShells : shells.Length);
    }

    void Shells(RenderParams rp, int part, MaterialPropertyBlock[] blocks, Matrix4x4 toWorld, int count = int.MaxValue)
    {
        for (int s = 0; s < blocks.Length && s < count; s++)
        {
            rp.matProps = blocks[s];
            Graphics.RenderMesh(rp, mesh, part, toWorld);
        }
    }

    void Upload()
    {
        built = true;
        centre = builder.centre;
        if (mesh == null) mesh = new Mesh { name = "Grass", hideFlags = HideFlags.DontSave };
        mesh.Clear();
        mesh.indexFormat = builder.verts.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
        mesh.SetVertices(builder.verts);
        mesh.SetNormals(builder.normals);
        mesh.SetColors(builder.colors);
        mesh.SetUVs(1, builder.looks);
        if (GrassPlan.Split(Setting))
        {
            GrassPlan.SplitNear(builder.verts, builder.tris, builder.centre - plan.centre, near, far);
            mesh.subMeshCount = 2;
            mesh.SetTriangles(near, 0);
            mesh.SetTriangles(far, 1);
        }
        else
        {
            mesh.subMeshCount = 1;
            mesh.SetTriangles(builder.tris, 0);
        }
        mesh.RecalculateBounds();
        triangles = builder.tris.Count / 3;
    }

    public void Release()
    {
        building?.Wait();
        building = null;
        if (off != null)
        {
            if (Application.isPlaying) Object.Destroy(off);
            else Object.DestroyImmediate(off);
            off = null;
        }
        if (mesh == null) return;
        if (Application.isPlaying) Object.Destroy(mesh);
        else Object.DestroyImmediate(mesh);
        mesh = null;
    }
}
