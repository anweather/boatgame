using UnityEngine;
using UnityEngine.Rendering;

// The shells of grass on one island's ground near the view (B98): the patch of the ground's grid GrassPlan picks
// round the view, as a mesh, drawn GrassPlan.Shells times with Grass.shader, each shell a little higher (since brief 605 every second one, each looking through two depths, by a map of what grows where, GrassMap; -no-grass-map: as before); built again on a worker into kept lists when the view has moved 6 m (T86), only its upload on the main thread; where the island's plan keeps ground clear (C66, IslandPlan.built: a great city's floors; C149, the home village's trodden ground, its edge ragged in tufts) a texture of it cuts the blades.
public sealed class GrassShells
{
    public static bool Hidden { get; set; }
    public static bool Few { get; set; }

    static float ReachNow => GrassPlan.Seen(Few).reach;

    static readonly int ShellId = Shader.PropertyToID("_GrassShell"), SlabId = Shader.PropertyToID("_GrassSlab"), OffId = Shader.PropertyToID("_GrassOff"), OffRectId = Shader.PropertyToID("_GrassOffRect"), RaggedId = Shader.PropertyToID("_GrassOffRagged"), PlaceId = Shader.PropertyToID("_GrassMapRect");

    readonly IslandPlan plan;
    readonly float[] heights;
    readonly Color32[] colors;
    readonly int n;
    readonly float step;
    readonly FineGround fine;
    readonly System.Func<int, int, bool> bare;
    readonly byte[] sheltered;
    readonly MaterialPropertyBlock[] shells = new MaterialPropertyBlock[GrassPlan.Shells];
    readonly MaterialPropertyBlock[] few = new MaterialPropertyBlock[GrassPlan.FewShells];
    Mesh mesh;
    Texture2D off;
    readonly GrassPlan.Builder builder = new();
    readonly GrassMap map = new();
    readonly MaterialPropertyBlock ground = new();
    readonly MaterialPropertyBlock[][] all;
    Vector4 place;
    System.Threading.Tasks.Task building;
    bool built;
    float builtTo;
    Vector2 centre;
    int triangles;

    public int Triangles => triangles;

    public GrassShells(IslandPlan plan, float[] heights, Color32[] colors, int n, float step, System.Action<MaterialPropertyBlock> shade, FineGround fine = null, System.Func<int, int, bool> bare = null, byte[] sheltered = null)
    {
        this.sheltered = sheltered;
        this.fine = fine;
        this.bare = bare;
        this.plan = plan;
        this.heights = heights;
        this.colors = colors;
        this.n = n;
        this.step = step;
        Fill(shells, shade);
        Fill(few, shade);
        shade(ground);
        all = new[] { shells, few };
        Kept(plan.built ?? plan.VillageGround?.bare, plan.built == null || plan.cityGround != null ? 1f : 0f);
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

    public void Shaded(System.Action<MaterialPropertyBlock> more) 
    {
        System.Array.ForEach(shells, more);
        System.Array.ForEach(few, more);
        more(ground);
        map.Changed();
    }

    public void GrowsAnew() => map.Changed();

    public void KeptOff(KeptGround kept) => Kept(kept, plan.built == null || plan.cityGround != null ? 1f : 0f);

    void Kept(KeptGround kept, float ragged)
    {
        if (kept == null) return;
        if (off != null) Object.Destroy(off);
        off = new Texture2D(kept.wide, kept.deep, TextureFormat.R8, false, true) { name = "Grass kept off", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
        off.LoadRawTextureData(kept.cells);
        off.Apply(false, true);
        var rect = new Vector4(kept.from.x - kept.cell * 0.5f, kept.from.y - kept.cell * 0.5f, 1f / (kept.cell * kept.wide), 1f / (kept.cell * kept.deep));
        foreach (var blocks in all)
            foreach (var shell in blocks) KeptOff(shell, rect, ragged);
        KeptOff(ground, rect, ragged);
        map.Changed();
    }

    void KeptOff(MaterialPropertyBlock block, Vector4 rect, float ragged)
    {
        block.SetTexture(OffId, off);
        block.SetVector(OffRectId, rect);
        block.SetFloat(RaggedId, ragged);
    }

    System.Threading.Tasks.Task BuildAway(Vector2 at)
    {
        float to = builtTo = ReachNow;
        return System.Threading.Tasks.Task.Run(() => Build(at, to));
    }

    void Build(Vector2 at, float to) => builder.Build(plan, heights, colors, n, step, at, to + GrassPlan.MovedBy, fine, bare, sheltered);

    public void Draw(Material material, Camera camera, Matrix4x4 toWorld)
    {
        if (Hidden) return;
        var eye = camera.transform.position;
        var at = new Vector2(eye.x, eye.z);
        var local = at - plan.centre;
        float edge = plan.half + ReachNow;
        if (Mathf.Abs(local.x) > edge || Mathf.Abs(local.y) > edge || eye.y > GrassPlan.HighestEye)
        {
            map.Release();
            return;
        }
        if (building != null && building.IsCompleted)
        {
            building = null;
            Upload();
        }
        if (!built)
        {
            builtTo = ReachNow;
            Build(at, builtTo);
            Upload();
        }
        else if (building == null && (GrassPlan.Moved(centre, at) || builtTo != ReachNow)) building = BuildAway(at);
        if (triangles == 0) return;
        bool mapped = GrassMap.Can(material);
        LooksCompiled.Grass(mapped);
        if (mapped) map.Drawn(material, mesh, place, ground, all);
        var bounds = mesh.bounds;
        var rp = new RenderParams(material)
        {
            shadowCastingMode = ShadowCastingMode.Off,
            receiveShadows = true,
            worldBounds = new Bounds(toWorld.MultiplyPoint3x4(bounds.center), bounds.size + Vector3.one),
        };
        var standing = Few ? few : shells;
        for (int s = standing.Length - 1; s >= 0; s--)
        {
            if (!GrassPlan.DrawnAt(s + 1, mapped)) continue;
            rp.matProps = standing[s];
            DrawsTold.Tell("grass", rp, mesh, 0, 1);
            Graphics.RenderMesh(rp, mesh, 0, toWorld);
        }
    }

    void Upload()
    {
        built = true;
        centre = builder.centre;
        place = GrassPlan.MapPlace(centre - plan.centre, builder.reach, step);
        ground.SetVector(PlaceId, place);
        map.Changed();
        if (mesh == null) mesh = new Mesh { name = "Grass", hideFlags = HideFlags.DontSave };
        mesh.Clear();
        mesh.indexFormat = builder.verts.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
        mesh.SetVertices(builder.verts);
        mesh.SetNormals(builder.normals);
        mesh.SetColors(builder.colors);
        mesh.SetUVs(1, builder.looks);
        mesh.SetTriangles(builder.tris, 0);
        mesh.RecalculateBounds();
        triangles = builder.tris.Count / 3;
    }

    public void Release()
    {
        building?.Wait();
        building = null;
        map.Release();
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
