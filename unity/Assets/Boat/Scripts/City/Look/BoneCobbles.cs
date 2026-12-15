using UnityEngine;

// The bone city's street surfaces as a picture made from numbers (C51, the user: "the road is made of pieces of bone in a cobblestone effect"; C53: smaller and alike): pieces of bone set as setts a hand across (Rough.piece, 0.13 to 0.19 m), each a cell of a jittered grid that wraps (so the picture tiles with no seam), its own bone hue and wear within a narrow range, now and then a vertebra end set among them as a round disc a quarter of a metre across (Disc) with its dark ring and hollow, the joints between them pale shingle and sand; Rough says how coarse a surface is (the paved streets fine and close, the main street's worn middle smoother still, a lane's edges coarse with wider joints and pieces gone, its worn middle smoothed, the play green beaten bone sand with no piece whole, an open plot's ground worn earth): wider joints, more contrast, fewer whole pieces, the joints browner by earth. Plain: Pixels gives the colours; the scene makes them a texture laid over Metres of street.
public static class BoneCobbles
{
    public const int Size = 512;
    public const float Metres = 6f, Disc = 0.125f;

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

    public static readonly Rough Street = new(0.15f, 0.014f, 0.06f, 0f, 0.05f);
    public static readonly Rough Smooth = new(0.16f, 0.008f, 0.035f, 0f, 0.02f);
    public static readonly Rough Lane = new(0.18f, 0.03f, 0.10f, 0.08f, 0.06f, 0.3f);
    public static readonly Rough Worn = new(0.17f, 0.012f, 0.04f, 0.01f, 0.03f);
    public static readonly Rough Square = new(0.16f, 0.018f, 0.07f, 0.02f, 0.08f);
    public static readonly Rough Path = new(0.17f, 0.035f, 0.09f, 0.25f, 0.04f, 0.3f);
    public static readonly Rough Green = new(0.15f, 1f, 0.04f, 1f, 0f);
    public static readonly Rough Bare = new(0.12f, 0.02f, 0.08f, 0.8f, 0f, 0.3f);

    static readonly Color Bone = new(0.84f, 0.81f, 0.72f), Old = new(0.76f, 0.72f, 0.62f), Shingle = new(0.66f, 0.64f, 0.58f), Sand = new(0.82f, 0.79f, 0.70f), Earth = new(0.55f, 0.47f, 0.37f), Hollow = new(0.42f, 0.39f, 0.33f);

    public static Color32[] Pixels(Rough r, int seed, int size = Size)
    {
        int cells = Mathf.Max(4, Mathf.RoundToInt(Metres / r.piece));
        float piece = Metres / cells;
        var px = new Color32[size * size];
        float cell = size / (float)cells, disc = Disc / piece;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float fx = x / cell, fy = y / cell;
                int cx = Mathf.FloorToInt(fx), cy = Mathf.FloorToInt(fy);
                float best = float.MaxValue, second = float.MaxValue, round = float.MaxValue;
                int bi = 0, bj = 0, di = 0, dj = 0;
                for (int j = -1; j <= 1; j++)
                    for (int i = -1; i <= 1; i++)
                    {
                        int gi = cx + i, gj = cy + j;
                        int wi = ((gi % cells) + cells) % cells, wj = ((gj % cells) + cells) % cells;
                        var c = new Vector2(gi + 0.15f + 0.7f * Seeded.Unit(seed, wi, wj, 1), gj + 0.15f + 0.7f * Seeded.Unit(seed, wi, wj, 2));
                        float d = (new Vector2(fx, fy) - c).sqrMagnitude;
                        if (d < best) { second = best; best = d; bi = wi; bj = wj; }
                        else if (d < second) second = d;
                        if (Seeded.Unit(seed, wi, wj, 3) > 1f - r.discs && d < round) { round = d; di = wi; dj = wj; }
                    }
                float g = Seeded.Unit(seed, x, y, 5);
                var joint = Color.Lerp(Color.Lerp(Shingle, Sand, 0.4f + 0.4f * g), Earth, r.earth * (0.7f + 0.3f * g));
                Color col;
                float rd = Mathf.Sqrt(round);
                if (rd < disc)
                {
                    float w = Seeded.Unit(seed, di, dj, 4);
                    col = Color.Lerp(Bone, Old, w * 0.5f);
                    float t = rd / disc;
                    if (t > 0.9f) col = Color.Lerp(col, joint, 0.6f);
                    else if (Mathf.Abs(t - 0.62f) < 0.06f) col *= 0.9f;
                    else if (t < 0.2f) col = Color.Lerp(col, Hollow, 0.3f);
                }
                else
                {
                    float edge = (Mathf.Sqrt(second) - Mathf.Sqrt(best)) * piece;
                    float u = Seeded.Unit(seed, bi, bj, 3), w = Seeded.Unit(seed, bi, bj, 4);
                    if (edge < r.joint || Seeded.Unit(seed, bi, bj, 8) < r.gone) col = joint * (0.94f + 0.06f * w);
                    else
                    {
                        col = Color.Lerp(Bone, Old, w) * (1f - r.contrast * 0.5f + r.contrast * Seeded.Unit(seed, bi, bj, 6));
                        float rim = Mathf.Clamp01((edge - r.joint) / (piece * 0.15f));
                        col *= 0.93f + 0.07f * rim;
                        col *= 1f - r.contrast * 0.25f * Seeded.Unit(seed, x / 3, y / 3, 7);
                    }
                }
                col.a = 1f;
                px[y * size + x] = col;
            }
        return px;
    }
}
