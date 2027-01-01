using UnityEngine;

// The pass through broken ledges as an island's own shaders are told it (704), plain sums: each corner of its rock turned to where it stands, with its stone's colour by its bed's tone and by how much sky it sees, moss where the damp lies, lichen where the sun comes, and its height over the ground, as the loose rocks are told (RockWeathering); and the carved boat's corners in the steps' own way of telling.
public static class LedgesTold
{
    public const float SkyLeast = 0.85f, ToneLeast = 0.85f, ToneMost = 1.35f, Bare = 0.9f, Bright = 0.08f, LichenShare = 0.55f;

    public struct Corners
    {
        public Vector3[] at, normals;
        public Color[] colors;
        public Vector4[] looks, lichens;
    }

    static Corners Of(int many) => new() { at = new Vector3[many], normals = new Vector3[many], colors = new Color[many], looks = new Vector4[many], lichens = new Vector4[many] };

    public static float Tone(Color told) => Mathf.Lerp(ToneLeast, ToneMost, told.r) * Mathf.Lerp(SkyLeast, 1f, told.a) * Mathf.Lerp(0.55f, 1f, told.b);

    public static float Moss(Color told, Vector3 at, float up, float damp)
    {
        float lies = Mathf.Clamp01((up - 0.25f) * 1.5f), wavers = 0.5f + 0.5f * StepsSkin.Wavers(at.x * 0.9f, at.y * 1.3f, at.z * 0.9f);
        return Mathf.Clamp01((0.35f * told.g + 0.75f * lies + 0.6f * wavers - 0.42f) * Mathf.Lerp(0.55f, 1.15f, damp)) * Mathf.Clamp01(told.a * 3f);
    }

    public static Corners Rock(LedgesGround land, LedgesKept.Piece piece, Vector2 weather, float damp)
    {
        var to = Of(piece.at.Length);
        var stone = land.Stone(IslandRocks.Kind.Outcrop).linear;
        float knows = RockKnown.Told(RockShape.Slabs, 0.5f, 0);
        for (int k = 0; k < to.at.Length; k++)
        {
            var own = piece.at[k];
            var at = to.at[k] = land.Placed(own);
            var way = to.normals[k] = land.Turned(piece.normal[k]).normalized;
            Color told = piece.told[k];
            float tone = Tone(told);
            to.colors[k] = new Color(Moss(told, at, way.y, damp), Bare, 0.35f * told.b, 1f);
            to.looks[k] = new Vector4(stone.r * tone, stone.g * tone, stone.b * tone, 1f);
            to.lichens[k] = new Vector4(RockWeathering.LichenOnFace(LichenShare * told.a, way, weather), Bright, knows, own.y - land.pass.Bare(new Vector2(own.x, own.z)));
        }
        return to;
    }

    public static (Corners corners, int[] tris, Vector2[] grains) Boat(LedgesGround land)
    {
        var left = LedgesLeft.Of(land.pass.Left, land.pass.Out);
        var to = Of(left.verts.Count);
        var grains = new Vector2[to.at.Length];
        for (int k = 0; k < to.at.Length; k++)
        {
            to.at[k] = land.Placed(left.verts[k]);
            to.looks[k] = new Vector4(0.2f, 0.15f, 0.1f, StepsSkin.OfWood);
            to.lichens[k] = new Vector4(0.55f, 0f, 0f, 0f);
            grains[k] = new Vector2(Vector2.Dot(new Vector2(left.verts[k].x, left.verts[k].z), land.pass.Out), left.verts[k].y);
        }
        var tris = left.tris.ToArray();
        for (int t = 0; t < tris.Length; t += 3)
        {
            var n = Vector3.Cross(to.at[tris[t + 1]] - to.at[tris[t]], to.at[tris[t + 2]] - to.at[tris[t]]);
            for (int c = 0; c < 3; c++) to.normals[tris[t + c]] += n;
        }
        for (int k = 0; k < to.normals.Length; k++) to.normals[k] = to.normals[k].sqrMagnitude > 0f ? to.normals[k].normalized : Vector3.up;
        return (to, tris, grains);
    }
}
