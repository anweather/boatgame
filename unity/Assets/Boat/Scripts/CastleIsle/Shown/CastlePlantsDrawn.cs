using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;

// The castle island's plants drawn by the game's own leaf shader (#1823): the cut leaves' material kept as a file, with the island's own sheet of pictures, painted and packed on a worker (IslandSprayPaint.CastleSheet), in its form for a tended garden (CUT_GARDEN: many plants from one buffer of places, dark with the sky, warm by a lantern); a mesh a kind, form and level, its places CastleStands' choice. Only the two near levels throw shade.
public sealed class CastlePlantsDrawn
{
    static readonly int SheetId = Shader.PropertyToID("_CutSheet"), AloneId = Shader.PropertyToID("_CutAloneFrom"), TreesId = Shader.PropertyToID("_Trees"), LineId = Shader.PropertyToID("_StandInLine"), LampsId = Shader.PropertyToID("_GardenLamps"), NightId = Shader.PropertyToID("_GardenNight");
    const string GardenWord = "CUT_GARDEN";
    public const float AloneFrom = 6f, NearDetail = 0.7f;

    sealed class Drawn
    {
        public CastleStands.Level level;
        public Mesh mesh;
        public GraphicsBuffer places;
        public MaterialPropertyBlock block;
        public bool shades;
    }

    readonly CastleStands stands;
    readonly List<Vector3> lamps;
    readonly Vector4[] lampsAt = new Vector4[CastleStands.LampsMost];
    float night;
    readonly List<Drawn> all = new();
    readonly Task<byte[]> painting;
    Texture2D sheet;
    Material leaves;
    bool missing;

    public static byte[] Painted() => BlockPacked.Packed(IslandSprayPaint.CastleSheet(), IslandSprayPaint.Wide, IslandSprayPaint.CastleHigh);

    public CastlePlantsDrawn(CastleStands stands, List<Vector3> lamps, Task<byte[]> painting)
    {
        (this.stands, this.lamps, this.painting) = (stands, lamps, painting);
        foreach (var kind in stands.kinds)
            for (int l = 0; l < kind.levels.Length; l++)
                if (kind.levels[l].plant.tris.Count > 0) all.Add(new Drawn { level = kind.levels[l], shades = l < 2, block = new MaterialPropertyBlock() });
    }

    bool Ready()
    {
        if (leaves != null) return true;
        if (missing || !painting.IsCompleted) return false;
        var from = Resources.Load<Material>(CutLeavesDrawn.Look);
        if (from == null)
        {
            Debug.LogError("CASTLE ISLE no material " + CutLeavesDrawn.Look + " in Resources: nothing grows on it");
            missing = true;
            return false;
        }
        sheet = new Texture2D(IslandSprayPaint.Wide, IslandSprayPaint.CastleHigh, TextureFormat.DXT5, IslandSprayPaint.Mips, false) { name = "Leaves, the castle island", hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, anisoLevel = 4 };
        sheet.LoadRawTextureData(painting.Result);
        sheet.Apply(false, true);
        leaves = new Material(from) { name = "Leaves, the castle island", hideFlags = HideFlags.DontSave };
        leaves.SetTexture(SheetId, sheet);
        leaves.SetFloat(AloneId, AloneFrom);
        leaves.EnableKeyword(GardenWord);
        leaves.SetFloat(NightId, night);
        return true;
    }

    public void Darkens(float by)
    {
        night = by;
        if (leaves != null) leaves.SetFloat(NightId, by);
    }

    static Mesh Made(CastleStands.Level l)
    {
        var mesh = new Mesh { name = "Castle isle, a plant", hideFlags = HideFlags.DontSave, indexFormat = IndexFormat.UInt16 };
        mesh.SetVertices(l.plant.at);
        mesh.SetNormals(l.plant.up);
        mesh.SetColors(l.tint);
        mesh.SetUVs(2, l.cut);
        mesh.SetUVs(3, l.sway);
        mesh.SetTriangles(l.plant.tris, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    public void Draw(Camera eye, Vector3 root)
    {
        if (!Ready()) return;
        var at = eye.transform.position - root;
        var ahead = eye.transform.forward;
        if (stands.Stale(at, ahead))
        {
            float up = Mathf.Tan(eye.fieldOfView * 0.5f * Mathf.Deg2Rad), corner = Mathf.Atan(up * Mathf.Sqrt(1f + eye.aspect * eye.aspect)) * Mathf.Rad2Deg;
            stands.Pick(at, ahead, corner, Mathf.Tan(31f * Mathf.Deg2Rad) / up, Settings.LowDetail ? NearDetail : 1f);
            foreach (var d in all) Upload(d, root);
            for (int k = 0; k < Mathf.Min(lamps.Count, lampsAt.Length); k++) lampsAt[k] = lamps[k] + root;
            leaves.SetVectorArray(LampsId, lampsAt);
        }
        var box = new Bounds((stands.low + stands.high) * 0.5f + root, stands.high - stands.low);
        foreach (var d in all)
        {
            int many = d.level.places.Count;
            if (many == 0) continue;
            var rp = new RenderParams(leaves) { shadowCastingMode = d.shades ? ShadowCastingMode.On : ShadowCastingMode.Off, receiveShadows = true, worldBounds = box, matProps = d.block };
            CutLeavesStood.Part("castle island plants", rp, d.mesh, 0, many);
        }
    }

    static void Upload(Drawn d, Vector3 root)
    {
        var places = d.level.places;
        if (places.Count == 0) return;
        for (int k = 0; k < places.Count; k++)
        {
            var m = places[k];
            (m.m03, m.m13, m.m23) = (m.m03 + root.x, m.m13 + root.y, m.m23 + root.z);
            places[k] = m;
        }
        if (d.mesh == null) d.mesh = Made(d.level);
        if (d.places == null || d.places.count < places.Count)
        {
            d.places?.Release();
            d.places = new GraphicsBuffer(GraphicsBuffer.Target.Structured, Mathf.NextPowerOfTwo(places.Count), 64);
        }
        d.places.SetData(places);
        d.block.SetBuffer(TreesId, d.places);
        d.block.SetVector(LineId, Vector4.zero);
    }

    public void Release()
    {
        foreach (var d in all)
        {
            d.places?.Release();
            if (d.mesh != null) Object.Destroy(d.mesh);
        }
        all.Clear();
        if (sheet != null) Object.Destroy(sheet);
        if (leaves != null) Object.Destroy(leaves);
    }
}
