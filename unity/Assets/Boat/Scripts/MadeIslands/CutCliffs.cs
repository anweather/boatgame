using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The rock of an island cut in two (brief 421) as an isle raises, streams and draws it, as SpireCliffs is for the spires: its solid (CutIsle.Rock) skinned in the cliffs' four finenesses, coarse for all of it, fine and solid at the feet of the walls, along the rim, up the ravine and round the wedged stone. Each layer keeps its own tone right across the island, so both walls of the cut show the same bands at the same heights.
public sealed class CutCliffs : IBrokenRock, IBeddedRock
{
    public const float Sunk = 2.5f, RoomBeside = 1f, SoilFacing = 0.72f, LiesFrom = 0.12f, BandThick = 13f, FineThick = 3.1f;

    static readonly (CliffKey, CliffSolid)[] None = new (CliffKey, CliffSolid)[0];

    public readonly CutIsle isle;
    readonly float[] heights;
    readonly int n;
    readonly float step, half;

    public CutCliffs(CutIsle isle, float[] heights, int n, float step, float half)
    {
        (this.isle, this.heights, this.n, this.step, this.half) = (isle, (float[])heights.Clone(), n, step, half);
        Chunks = new CutChunks(this);
    }

    public RockChunks Chunks { get; }
    public LooseStones Stones => null;
    public IReadOnlyList<FreshScar> Scars => Array.Empty<FreshScar>();
    public IReadOnlyList<(CliffKey key, CliffSolid solid)> Standing() => None;
    public bool Hole(int i, int j) => false;
    public bool InHole(float x, float z) => false;
    public bool Changed(float x, float z)
    {
        if (isle.Bare(new Vector2(x, z), RoomBeside)) return true;
        float drawn = Drawn(x, z);
        return isle.Rock(new Vector3(x, drawn + 1f, z)) > -RoomBeside || isle.Rock(new Vector3(x, drawn + 4f, z)) > -RoomBeside;
    }

    public float TopAt(float x, float z, float from = float.MaxValue) => Drawn(x, z);
    public float StandsAt(float x, float z) => Drawn(x, z);
    public bool Seated(ref Vector3 at) => !Changed(at.x, at.z);

    public float Drawn(float x, float z)
    {
        float u = Mathf.Clamp((x + half) / step, 0f, n - 1.001f), v = Mathf.Clamp((z + half) / step, 0f, n - 1.001f);
        int i = (int)u, j = (int)v, k = j * n + i;
        return IslandPlan.Between(heights[k], heights[k + 1], heights[k + n], heights[k + n + 1], u - i, v - j);
    }

    public static float Band(CutIsle isle, Vector3 p)
    {
        float level = isle.LevelAt(p.x, p.y) + 1.2f * isle.Lumps(p.x / 60f, 0f, p.z / 60f, 40);
        float Of(float thick, int salt) => StoneLayers.Low(StoneLayers.Hash(Mathf.FloorToInt(level / thick), isle.seed & 0xfff, salt));
        return 0.62f * Of(BandThick, 601) + 0.38f * Of(FineThick, 602);
    }

    public Color32 Look(Vector3 p, Vector3 way)
    {
        float runs = Mathf.Clamp01(isle.Lumps(p.x / 5f, p.y / 70f, p.z / 5f, 41) * 1.9f - 0.55f), tide = Mathf.Clamp01((2.4f - p.y) / 1.6f), wet = Mathf.Max(0.5f * runs, 0.6f * tide);
        float shut = Mathf.Clamp01((isle.Rock(p + way * 5f) + 5f) / 9f) * 0.4f + Mathf.Clamp01((isle.Rock(p + way * 15f) + 14f) / 18f) * 0.4f, open = 1f - shut;
        bool onTheStone = isle.Wedged(p) > -1f;
        if (way.y > LiesFrom)
        {
            float grows = Mathf.Clamp01((p.y - 4f) / 3f) * Mathf.Clamp01((way.y - SoilFacing + 0.08f) / 0.12f), soil = grows * Mathf.Clamp01((onTheStone ? 0.42f : 0.66f) + 0.34f * isle.Lumps(p.x / 7f, 0f, p.z / 7f, 42));
            return new Color32((byte)(int)(255f * wet), (byte)(int)(255f * soil), PeakRock.Soil, (byte)(int)(255f * open));
        }
        return new Color32((byte)(int)(255f * wet), (byte)(int)(255f * Band(isle, p)), PeakRock.Wall, (byte)(int)(255f * open));
    }

    public CliffPiece Piece(CliffKey key, out CliffSolid met) => SolidPiece.Of(key, isle.Rock, Look, Under, Nowhere, out met);

    static bool Nowhere(Vector3 p) => false;

    bool Under(Vector3 local) => local.y < Drawn(local.x, local.z) - Sunk;
}

public sealed class CutChunks : RockChunks
{
    public const float FeetOver = 45f, NearOver = 16f, FinestOver = 5f, NearWay = 45f, RoundTheStone = 34f, NearLanding = 130f;

    public CutChunks(CutCliffs of)
    {
        var isle = of.isle;
        var asked = Shown(of).ToArray();
        for (int level = 0; level < CliffKey.Levels; level++)
        {
            var tried = asked;
            var meets = new bool[tried.Length];
            LowWork.For(0, tried.Length, k => meets[k] = GorgeSkin.Meets(isle.Rock, tried[k].Lo, tried[k].Size));
            var found = tried.Where((_, k) => meets[k]).ToList();
            List(level, found);
            if (level == CliffKey.Finest) break;
            asked = found.Where(key => Reached(of, key)).SelectMany(key => Enumerable.Range(0, 8).Select(key.Finer)).ToArray();
        }
    }

    static IEnumerable<CliffKey> Shown(CutCliffs of)
    {
        float size = CliffKey.CellOf(CliffKey.Coarsest) * GorgeSkin.Cells;
        int m = Mathf.CeilToInt(of.isle.half / size);
        var kept = new (float low, float top)[4 * m * m];
        LowWork.For(0, kept.Length, k => kept[k] = Walled(of.isle, new Vector2(k % (2 * m) - m, k / (2 * m) - m) * size, size));
        for (int k = 0; k < kept.Length; k++)
            for (int y = Mathf.FloorToInt((Mathf.Max(kept[k].low, -30f) - 8f) / size); y <= Mathf.FloorToInt((kept[k].top + 12f) / size); y++) yield return new CliffKey(CliffKey.Coarsest, k % (2 * m) - m, y, k / (2 * m) - m);
    }

    static (float, float) Walled(CutIsle isle, Vector2 lo, float size)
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
        return any ? (low, top) : (0f, -1000f);
    }

    static bool Reached(CutCliffs of, CliffKey key)
    {
        var isle = of.isle;
        var middle = new Vector2(key.Middle.x, key.Middle.z);
        float round = key.Size * 0.87f;
        if ((key.Middle - isle.stone).magnitude < RoundTheStone + round) return true;
        float over = key.level == CliffKey.Coarsest ? FeetOver : key.level == CliffKey.Feet ? NearOver : FinestOver;
        if (key.level != CliffKey.Coarsest && isle.ravine.Near(middle).off > NearWay + round && isle.cleft.Near(middle).off > NearWay + round && (middle - isle.landing).magnitude > NearLanding + round) return false;
        for (int c = 0; c < 9; c++)
        {
            var p = new Vector2(key.Lo.x + key.Size * 0.5f * (c % 3), key.Lo.z + key.Size * 0.5f * (c / 3));
            float land = Mathf.Max(isle.Ground(p), -4f);
            if (key.Lo.y < land + over && key.Lo.y + key.Size > land - 6f) return true;
        }
        return false;
    }

    public override int KeptTo => CliffKey.Feet;
    public override bool Solids => true;
    public override CliffKey Over(CliffKey key) => key.Coarser;
    public override float Away(CliffKey key, Vector3 eye) => key.Away(eye);
    public override float Within(CliffKey key) => GorgeChunks.DrawnWithin[key.level];
    public override float Till(CliffKey key) => GorgeChunks.DrawnTill[key.level];
}
