using UnityEngine;

// The rock of an island cut in two (brief 421) as an isle raises, streams and draws it, as SpireCliffs is for the spires: its solid (CutIsle.Rock) skinned in the cliffs' four finenesses, coarse for all of it, fine and solid at the feet of the walls, along the rim, up the ravine and round the wedged stone. Each layer keeps its own tone right across the island, so both walls of the cut show the same bands at the same heights.
public sealed class CutCliffs : SolidCliffs
{
    public const float SoilFacing = 0.72f, LiesFrom = 0.4f, BandThick = 13f, FineThick = 3.1f;
    public const float FeetOver = 45f, NearOver = 16f, FinestOver = 5f, NearWay = 45f, RoundTheStone = 34f, NearLanding = 130f;

    public readonly CutIsle isle;

    public CutCliffs(CutIsle isle, float[] heights, int n, float step, float half) : base(heights, n, step, half)
    {
        this.isle = isle;
        Chunks = new SolidChunks(isle.Rock, isle.half, Walled, Reached);
    }

    public override float Solid(Vector3 p) => isle.Rock(p);

    protected override bool Bare(Vector2 p) => isle.Bare(p, RoomBeside);

    public static float Band(CutIsle isle, Vector3 p)
    {
        float level = isle.LevelAt(p.x, p.y) + 1.2f * isle.Lumps(p.x / 60f, 0f, p.z / 60f, 40);
        float Of(float thick, int salt) => StoneLayers.Low(StoneLayers.Hash(Mathf.FloorToInt(level / thick), isle.seed & 0xfff, salt));
        return 0.62f * Of(BandThick, 601) + 0.38f * Of(FineThick, 602);
    }

    public override Color32 Look(Vector3 p, Vector3 way)
    {
        float runs = Mathf.Clamp01(isle.Lumps(p.x / 5f, p.y / 70f, p.z / 5f, 41) * 1.9f - 0.55f), tide = Mathf.Clamp01((2.4f - p.y) / 1.6f), wet = Mathf.Max(0.5f * runs, 0.6f * tide), open = Open(p, way);
        if (way.y <= LiesFrom) return Painted(wet, Band(isle, p), PeakRock.Wall, open);
        float grows = Mathf.Clamp01((p.y - 4f) / 3f) * Mathf.Clamp01((way.y - SoilFacing + 0.08f) / 0.12f), soil = grows * Mathf.Clamp01((isle.Wedged(p) > -1f ? 0.2f : 0.66f) + 0.34f * isle.Lumps(p.x / 7f, 0f, p.z / 7f, 42));
        return Painted(wet, soil, PeakRock.Soil, open);
    }

    (float, float) Walled(Vector2 lo, float size)
    {
        float low = float.MaxValue, top = float.MinValue;
        bool any = false;
        for (int c = 0; c < 121; c++)
        {
            var p = lo + new Vector2(c % 11, c / 11) * (size * 0.12f) - Vector2.one * (size * 0.1f);
            float ground = isle.Ground(p), high = isle.TopAt(p);
            bool stands = System.Array.Exists(isle.stacks, o => (o.at - p).magnitude < o.round * 1.5f + 6f);
            any |= stands || isle.Off(p) > -10f && ground < high - 3f;
            low = Mathf.Min(low, ground);
            top = Mathf.Max(top, high);
        }
        return any ? (low, top) : SolidChunks.Nothing;
    }

    bool Reached(CliffKey key)
    {
        var middle = new Vector2(key.Middle.x, key.Middle.z);
        float round = key.Size * 0.87f;
        if ((key.Middle - isle.stone).magnitude < RoundTheStone + round) return true;
        float over = key.level == CliffKey.Coarsest ? FeetOver : key.level == CliffKey.Feet ? NearOver : FinestOver;
        if (key.level != CliffKey.Coarsest && isle.ravine.Near(middle).off > NearWay + round && isle.cleft.Near(middle).off > NearWay + round && (middle - isle.landing).magnitude > NearLanding + round) return false;
        return SolidChunks.AtTheFeet(key, over, isle.Ground);
    }
}
