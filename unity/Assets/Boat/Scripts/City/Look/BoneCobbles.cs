using UnityEngine;

// The bone city's street surfaces as a picture made from numbers (C51, the user: "the road is made of pieces of bone in a cobblestone effect"): pieces of bone set as setts, each a cell of a jittered grid that wraps (so the picture tiles with no seam), its own bone hue and wear, now and then a vertebra disc (a round piece with its dark hollow ring) or a knuckle end (a round piece, paler), the joints between them grey shingle and sand; Rough says how coarse a surface is (the paved streets fine and close, a lane's edges coarse with wide joints and pieces sunk or gone, its worn middle smoothed): wider joints, more contrast, darker hollows, fewer whole pieces; the play green beaten bone sand with no piece whole, an open plot's ground worn earth (C53: earth browns the joints). Plain: Pixels gives the colours; the scene makes them a texture laid over Metres of street.
public static class BoneCobbles
{
    public const int Size = 512;
    public const float Metres = 12f;

    public readonly struct Rough
    {
        public readonly float piece, joint, contrast, gone, discs, earth;

        public Rough(float piece, float joint, float contrast, float gone, float discs, float earth = 0f)
        {
            this.piece = piece;
            this.joint = joint;
            this.contrast = contrast;
            this.gone = gone;
            this.discs = discs;
            this.earth = earth;
        }
    }

    public static readonly Rough Street = new(0.28f, 0.035f, 0.10f, 0f, 0.12f);
    public static readonly Rough Lane = new(0.34f, 0.07f, 0.20f, 0.12f, 0.18f);
    public static readonly Rough Worn = new(0.32f, 0.025f, 0.06f, 0.02f, 0.10f);
    public static readonly Rough Square = new(0.30f, 0.045f, 0.13f, 0.03f, 0.25f);
    public static readonly Rough Path = new(0.30f, 0.09f, 0.16f, 0.3f, 0.08f);
    public static readonly Rough Green = new(0.15f, 1f, 0.04f, 1f, 0f);
    public static readonly Rough Bare = new(0.15f, 1f, 0.05f, 1f, 0f, 0.8f);

    static readonly Color Bone = new(0.84f, 0.81f, 0.72f), Old = new(0.70f, 0.66f, 0.56f), Shingle = new(0.52f, 0.50f, 0.46f), Sand = new(0.80f, 0.77f, 0.68f), Earth = new(0.55f, 0.47f, 0.37f);

    public static Color32[] Pixels(Rough r, int seed, int size = Size)
    {
        int cells = Mathf.Max(4, Mathf.RoundToInt(Metres / r.piece));
        var px = new Color32[size * size];
        float cell = size / (float)cells;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float fx = x / cell, fy = y / cell;
                int cx = Mathf.FloorToInt(fx), cy = Mathf.FloorToInt(fy);
                float best = float.MaxValue, second = float.MaxValue;
                int bi = 0, bj = 0;
                Vector2 bc = Vector2.zero;
                for (int j = -1; j <= 1; j++)
                    for (int i = -1; i <= 1; i++)
                    {
                        int gi = cx + i, gj = cy + j;
                        int wi = ((gi % cells) + cells) % cells, wj = ((gj % cells) + cells) % cells;
                        var c = new Vector2(gi + 0.15f + 0.7f * Seeded.Unit(seed, wi, wj, 1), gj + 0.15f + 0.7f * Seeded.Unit(seed, wi, wj, 2));
                        float d = (new Vector2(fx, fy) - c).sqrMagnitude;
                        if (d < best) { second = best; best = d; bi = wi; bj = wj; bc = c; }
                        else if (d < second) second = d;
                    }
                float edge = (Mathf.Sqrt(second) - Mathf.Sqrt(best)) * r.piece;
                float u = Seeded.Unit(seed, bi, bj, 3), w = Seeded.Unit(seed, bi, bj, 4);
                Color col;
                if (edge < r.joint || u < r.gone)
                {
                    float g = Seeded.Unit(seed, x, y, 5);
                    col = Color.Lerp(Color.Lerp(Shingle, Sand, 0.35f + 0.4f * g), Earth, r.earth * (0.7f + 0.3f * g)) * (0.9f + 0.1f * w);
                }
                else
                {
                    col = Color.Lerp(Bone, Old, w) * (1f - r.contrast * 0.5f + r.contrast * Seeded.Unit(seed, bi, bj, 6));
                    float rad = Mathf.Sqrt(best) * r.piece;
                    if (u > 1f - r.discs)
                    {
                        float ring = Mathf.Abs(rad - r.piece * 0.18f);
                        if (ring < r.piece * 0.04f) col *= 0.72f;
                        else if (rad < r.piece * 0.08f) col *= 0.82f;
                    }
                    float rim = Mathf.Clamp01((edge - r.joint) / (r.piece * 0.12f));
                    col *= 0.86f + 0.14f * rim;
                    col *= 1f - r.contrast * 0.3f * Seeded.Unit(seed, x / 3, y / 3, 7);
                }
                col.a = 1f;
                px[y * size + x] = col;
            }
        return px;
    }
}
