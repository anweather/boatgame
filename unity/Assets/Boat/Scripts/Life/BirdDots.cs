using UnityEngine;

// Birds too far for wings (#1745, -true-size): each a soft dot as dark as the share of it the bird covers, by the far specks' own shader (Boat/Far Specks, in every build by the shaders' fallbacks), all of them one mesh and one draw. Takes answers whether a bird at a place is a dot or nothing, and so not to be drawn with wings. Whoever draws birds keeps one of these: Begin, Takes for each bird, Draw.
public sealed class BirdDots
{
    const string Shader_ = "Boat/Far Specks";
    const int Most = 1536;
    static readonly int LeftId = Shader.PropertyToID("_Left");

    readonly Vector3[] at = new Vector3[Most * 4];
    readonly Vector4[] look = new Vector4[Most * 4];
    readonly Color[] colours = new Color[Most * 4];
    Mesh mesh;
    Material material;
    Vector3 eye;
    float lens;
    int count, handed;

    public void Begin(Camera cam)
    {
        count = 0;
        eye = cam.transform.position;
        lens = TrueSize.Lens(cam.pixelHeight, cam.fieldOfView);
    }

    public bool Takes(Vector3 place, float span, Color colour)
    {
        if (!TrueSize.On) return false;
        float away = (place - eye).magnitude;
        if (TrueSize.Across(span, away, lens) >= TrueSize.WingsFrom) return false;
        if (TrueSize.Share(span, away, lens) < TrueSize.Nothing || count == Most) return true;
        for (int k = count * 4; k < count * 4 + 4; k++)
        {
            at[k] = place;
            look[k] = new Vector4(span * TrueSize.DotRadius, 1f, 0f, 0f);
            colours[k] = colour;
        }
        count++;
        return true;
    }

    public void Draw()
    {
        if (count == 0 || !Made()) return;
        for (int k = count * 4; k < handed * 4; k++) look[k] = default;
        handed = count;
        mesh.SetVertices(at);
        mesh.SetUVs(1, look);
        mesh.SetColors(colours);
        mesh.SetTriangles(Quads.tris, 0, count * 6, 0, false);
        Graphics.RenderMesh(new RenderParams(material) { worldBounds = new Bounds(eye, Vector3.one * 12000f), shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false }, mesh, 0, Matrix4x4.identity);
    }

    bool Made()
    {
        if (material != null) return true;
        var shader = Shader.Find(Shader_);
        if (shader == null) return false;
        material = new Material(shader) { name = "Birds far off", hideFlags = HideFlags.DontSave };
        material.SetFloat(LeftId, 1f);
        mesh = new Mesh { name = "Birds far off", hideFlags = HideFlags.DontSave };
        mesh.MarkDynamic();
        mesh.vertices = at;
        mesh.SetUVs(0, Quads.corners);
        mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 60000f);
        return true;
    }

    public void Clear()
    {
        if (mesh != null) Object.Destroy(mesh);
        if (material != null) Object.Destroy(material);
        mesh = null;
        material = null;
        handed = 0;
    }

    static class Quads
    {
        public static readonly Vector2[] corners = new Vector2[Most * 4];
        public static readonly int[] tris = new int[Most * 6];

        static Quads()
        {
            for (int k = 0; k < Most; k++)
            {
                corners[k * 4] = new Vector2(-1f, -1f);
                corners[k * 4 + 1] = new Vector2(-1f, 1f);
                corners[k * 4 + 2] = new Vector2(1f, 1f);
                corners[k * 4 + 3] = new Vector2(1f, -1f);
                new[] { k * 4, k * 4 + 1, k * 4 + 2, k * 4, k * 4 + 2, k * 4 + 3 }.CopyTo(tris, k * 6);
            }
        }
    }
}
