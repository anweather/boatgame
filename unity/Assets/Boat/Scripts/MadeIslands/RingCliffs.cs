using UnityEngine;

// The rock of the ring with one gap (brief 440) as an isle raises, streams and draws it: its solid (RingIsle.Rock) skinned coarse for all of the rim, fine and solid at the walls' feet, in the gap, under the overhang by the landing and up in the notch. Dark lava with, every few layers, a band of red ash that runs right round the ring; moss and grass on whatever lies flat.
public sealed class RingCliffs : SolidCliffs
{
    public const float SoilFacing = 0.62f, LiesFrom = 0.38f, BandThick = 17f, FineThick = 4.3f, AshOneIn = 4.5f;
    public const float FeetOver = 30f, GapOver = 70f, NearOver = 14f, FinestOver = 5f, NearGap = 34f, NearWay = 26f, NearLanding = 60f, NearShelter = 30f;

    public readonly RingIsle isle;

    public RingCliffs(RingIsle isle, float[] heights, int n, float step, float half) : base(heights, n, step, half)
    {
        this.isle = isle;
        Chunks = new SolidChunks(isle.Rock, isle.half, Walled, Reached);
    }

    public override float Solid(Vector3 p) => isle.Rock(p);

    protected override bool Bare(Vector2 p) => isle.Bare(p, RoomBeside);

    static float Hashed(RingIsle isle, float level, float thick, int salt) => StoneLayers.Low(StoneLayers.Hash(Mathf.FloorToInt(level / thick), isle.seed & 0xfff, salt));

    static float Level(RingIsle isle, Vector3 p) => isle.LevelAt(p.x, p.y) + 2.4f * isle.Lumps(p.x / 80f, 0f, p.z / 80f, 40);

    public static bool Ash(RingIsle isle, Vector3 p)
    {
        float level = Level(isle, p) / BandThick;
        return Hashed(isle, level * BandThick, BandThick, 611) * AshOneIn < 1f && level - Mathf.Floor(level) < 0.26f + 0.16f * isle.Lumps(p.x / 45f, 0f, p.z / 45f, 44);
    }

    public static float Band(RingIsle isle, Vector3 p)
    {
        float level = Level(isle, p);
        return Ash(isle, p) ? 0.86f + 0.14f * isle.Lumps(p.x / 14f, p.y / 3f, p.z / 14f, 43) : 0.5f * Hashed(isle, level, BandThick, 612) + 0.28f * Hashed(isle, level, FineThick, 613);
    }

    public override Color32 Look(Vector3 p, Vector3 way)
    {
        float runs = Mathf.Clamp01(isle.Lumps(p.x / 5f, p.y / 70f, p.z / 5f, 41) * 1.9f - 0.5f), sea = Mathf.Clamp01((3f - p.y) / 2f), wet = Mathf.Max(0.55f * runs, 0.7f * sea), open = Open(p, way);
        if (way.y <= LiesFrom) return Painted(wet, Band(isle, p), PeakRock.Wall, open);
        float grows = Mathf.Clamp01((p.y - 5f) / 4f) * Mathf.Clamp01((way.y - SoilFacing + 0.1f) / 0.16f), soil = grows * Mathf.Clamp01(0.68f + 0.36f * isle.Lumps(p.x / 8f, 0f, p.z / 8f, 42));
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
            var (u, w) = isle.shelter.In(p);
            bool hangs = Mathf.Abs(u) < RingShelter.Half + 5f && w > -6f && w < RingShelter.Thick + 5f, sunken = (p - new Vector2(isle.reef.x, isle.reef.z)).magnitude < 16f;
            bool rim = isle.Off(p) > -12f && p.magnitude > isle.EdgeAt(IslandShape.Bearing(p)) - 12f && ground < high - 3f;
            any |= hangs || sunken || rim;
            low = Mathf.Min(low, ground);
            top = Mathf.Max(top, rim ? high : hangs ? 24f : 0f);
        }
        return any ? (low, top) : SolidChunks.Nothing;
    }

    bool Reached(CliffKey key)
    {
        var middle = new Vector2(key.Middle.x, key.Middle.z);
        float round = key.Size * 0.87f, off = isle.gap.Near(middle).off;
        bool gap = off < NearGap + round, shelter = (middle - isle.shelter.front).magnitude < NearShelter + round, way = isle.way.Near(middle).off < NearWay + round;
        if (key.level != CliffKey.Coarsest && !gap && !shelter && !way && (middle - isle.landing).magnitude > NearLanding + round) return false;
        if (shelter && key.level < CliffKey.Finest) return key.Lo.y < 24f;
        float over = key.level == CliffKey.Coarsest ? gap ? GapOver : FeetOver : key.level == CliffKey.Feet ? NearOver : FinestOver;
        return SolidChunks.AtTheFeet(key, over, isle.Ground);
    }
}
