using UnityEngine;
using UnityEngine.Rendering;

// The shells of grass on one island's ground near the view (B98): the patch of the ground's grid GrassPlan picks
// round the view, as a mesh, drawn GrassPlan.Shells times with Grass.shader, each shell a little higher.
public sealed class GrassShells
{
    public static bool Hidden { get; set; }

    static readonly int ShellId = Shader.PropertyToID("_GrassShell"), SlabId = Shader.PropertyToID("_GrassSlab");

    readonly IslandPlan plan;
    readonly Vector3[] verts, normals;
    readonly Color[] colors;
    readonly int n;
    readonly float step;
    readonly MaterialPropertyBlock[] shells = new MaterialPropertyBlock[GrassPlan.Shells];
    Mesh mesh;
    GrassPlan.Patch patch;

    public int Triangles => patch == null ? 0 : patch.tris.Length / 3;

    public GrassShells(IslandPlan plan, Vector3[] verts, Vector3[] normals, Color[] colors, int n, float step, System.Action<MaterialPropertyBlock> shade)
    {
        this.plan = plan;
        this.verts = verts;
        this.normals = normals;
        this.colors = colors;
        this.n = n;
        this.step = step;
        for (int s = 0; s < shells.Length; s++)
        {
            shells[s] = new MaterialPropertyBlock();
            shade(shells[s]);
            shells[s].SetFloat(ShellId, (s + 1f) / shells.Length);
            shells[s].SetFloat(SlabId, GrassPlan.Slab);
        }
    }

    public void Draw(Material material, Camera camera, Matrix4x4 toWorld)
    {
        if (Hidden) return;
        var eye = camera.transform.position;
        var at = new Vector2(eye.x, eye.z);
        var local = at - plan.centre;
        float edge = plan.half + GrassPlan.Reach;
        if (Mathf.Abs(local.x) > edge || Mathf.Abs(local.y) > edge || eye.y > GrassPlan.HighestEye) return;
        if (GrassPlan.Moved(patch, at)) Rebuild(at);
        if (patch.tris.Length == 0) return;
        var bounds = mesh.bounds;
        var rp = new RenderParams(material)
        {
            shadowCastingMode = ShadowCastingMode.Off,
            receiveShadows = true,
            worldBounds = new Bounds(toWorld.MultiplyPoint3x4(bounds.center), bounds.size + Vector3.one),
        };
        foreach (var shell in shells)
        {
            rp.matProps = shell;
            Graphics.RenderMesh(rp, mesh, 0, toWorld);
        }
    }

    void Rebuild(Vector2 at)
    {
        patch = GrassPlan.Near(plan, verts, normals, colors, n, step, at, GrassPlan.Reach + GrassPlan.MovedBy);
        if (mesh == null) mesh = new Mesh { name = "Grass", hideFlags = HideFlags.DontSave };
        mesh.Clear();
        mesh.indexFormat = patch.verts.Length > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;
        mesh.vertices = patch.verts;
        mesh.normals = patch.normals;
        mesh.colors = patch.colors;
        mesh.triangles = patch.tris;
        mesh.RecalculateBounds();
    }

    public void Release()
    {
        if (mesh == null) return;
        if (Application.isPlaying) Object.Destroy(mesh);
        else Object.DestroyImmediate(mesh);
        mesh = null;
    }
}
