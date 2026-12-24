using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The rock of an island on a stem (brief 420) as an isle raises, streams and draws it, the spires' way (SpireCliffs): the solid (StemIsle.Rock) skinned in the cliffs' four finenesses, coarse for all of it, finer and solid on the land's top, round the pillar's foot, in the shaft and by the hole, where people come. The isle's own ground under it is the sea's bed. What is planted is set on the rock's own top (Seated), and none in the shaft's mouth, over the hole or on what is steep.
public sealed class StemCliffs : IBrokenRock, ISeaLitRock, IAiryRock
{
    public const float Sunk = 2.5f, SoilFacing = 0.64f, LevelEnough = 0.62f, FromTheRim = 1.5f, Slack = 6f, CeilingEvery = 5f, BareByTheHole = 9f, Smoothed = 0.55f;

    static readonly (CliffKey, CliffSolid)[] None = new (CliffKey, CliffSolid)[0];

    public readonly StemIsle isle;
    readonly float[] heights;
    readonly int n;
    readonly float step, half;
    readonly Lazy<float[]> ceilings;
    readonly Lazy<RockChunks> chunks;

    public StemCliffs(StemIsle isle, float[] heights, int n, float step, float half)
    {
        (this.isle, this.heights, this.n, this.step, this.half) = (isle, (float[])heights.Clone(), n, step, half);
        ceilings = new Lazy<float[]>(Ceilings);
        chunks = new Lazy<RockChunks>(() => new StemChunks(this));
    }

    public RockChunks Chunks => chunks.Value;
    public BlownFalls.Piece Falls() => StemAir.Water(isle);
    public float Ceiling(Vector3 local)
    {
        var q = new Vector2(local.x, local.z);
        if (Mathf.Abs(q.x) > isle.reach || Mathf.Abs(q.y) > isle.reach || (q - isle.hole).magnitude < StemIsle.HoleWide) return LandOverhead.None;
        return ceilings.Value[Mathf.RoundToInt((q.y + isle.reach) / CeilingEvery) * CeilingsWide + Mathf.RoundToInt((q.x + isle.reach) / CeilingEvery)];
    }

    int CeilingsWide => Mathf.CeilToInt(2f * isle.reach / CeilingEvery) + 1;

    float[] Ceilings()
    {
        int m = CeilingsWide;
        var all = new float[m * m];
        LowWork.For(0, m, j =>
        {
            for (int i = 0; i < m; i++)
            {
                var q = new Vector2(i * CeilingEvery - isle.reach, j * CeilingEvery - isle.reach);
                all[j * m + i] = isle.Inside(q) > 0f ? isle.Under(q) : LandOverhead.None;
            }
        });
        return all;
    }

    public List<CliffBirds.Bird> Birds() => StemAir.Flying(isle);
    public LooseStones Stones => null;
    public IReadOnlyList<FreshScar> Scars => Array.Empty<FreshScar>();
    public IReadOnlyList<(CliffKey key, CliffSolid solid)> Standing() => None;
    public bool Hole(int i, int j) => false;
    public bool InHole(float x, float z) => isle.Inside(new Vector2(x, z)) > -Slack;
    public bool Changed(float x, float z) => InHole(x, z);

    public float TopAt(float x, float z, float from = float.MaxValue)
    {
        var q = new Vector2(x, z);
        return Mathf.Max(Drawn(x, z), isle.FloorAt(q, Mathf.Min(from, isle.Top(q) + 4f)));
    }

    public float StandsAt(float x, float z) => Drawn(x, z);

    public bool Seated(ref Vector3 at)
    {
        var q = new Vector2(at.x, at.z);
        if (isle.Inside(q) < FromTheRim || isle.Open(q, 2f)) return at.y < isle.low * 0.5f && at.y > 0.4f;
        float top = isle.FloorAt(q, isle.Top(q) + 6f);
        if (top < isle.low * 0.6f || Out(new Vector3(q.x, top, q.y), 1.5f).y < LevelEnough) return false;
        at.y = top;
        return true;
    }

    public float Drawn(float x, float z)
    {
        float u = Mathf.Clamp((x + half) / step, 0f, n - 1.001f), v = Mathf.Clamp((z + half) / step, 0f, n - 1.001f);
        int i = (int)u, j = (int)v, k = j * n + i;
        return IslandPlan.Between(heights[k], heights[k + 1], heights[k + n], heights[k + n + 1], u - i, v - j);
    }

    public Vector3 Out(Vector3 p, float e)
    {
        float x = isle.Rock(p + Vector3.right * e) - isle.Rock(p - Vector3.right * e), y = isle.Rock(p + Vector3.up * e) - isle.Rock(p - Vector3.up * e), z = isle.Rock(p + Vector3.forward * e) - isle.Rock(p - Vector3.forward * e);
        var way = new Vector3(-x, -y, -z);
        return way.sqrMagnitude > 1e-12f ? way.normalized : Vector3.up;
    }

    Vector3 Broad(Vector3 p)
    {
        const float e = 4f;
        var way = -new Vector3(isle.Rock(p + Vector3.right * e, true) - isle.Rock(p - Vector3.right * e, true), isle.Rock(p + Vector3.up * e, true) - isle.Rock(p - Vector3.up * e, true), isle.Rock(p + Vector3.forward * e, true) - isle.Rock(p - Vector3.forward * e, true));
        return way.sqrMagnitude > 1e-12f ? way.normalized : Vector3.up;
    }

    static float Noise(float x, float y, float z, int salt) => PeakRock.Noise(x, y, z, salt);

    public const float WeedFrom = -2f, WeedTo = 0.9f, ShellsTo = 2f, TideMarks = 2.9f;

    public Color32 Look(Vector3 p, Vector3 way)
    {
        float runs = Mathf.Clamp01(Noise(p.x / 11f, p.y / 70f, p.z / 11f, 121) * 1.9f - 0.8f), tone = 0.8f * isle.BedTone(p) + 0.2f * (0.5f + 0.5f * Noise(p.x / 37f, p.y / 19f, p.z / 37f, 122));
        var from = Broad(p);
        float shut = Mathf.Clamp01((isle.Rock(p + from * 5f, true) + 5f) / 9f) * 0.4f + Mathf.Clamp01((isle.Rock(p + from * 15f, true) + 14f) / 18f) * 0.4f, open = Mathf.Min(1f - shut, isle.Lit(p));
        float wet = 0.55f * runs;
        if (p.y < ShellsTo + 0.6f * Noise(p.x / 3f, 0f, p.z / 3f, 123))
        {
            wet = 1f;
            tone = p.y < WeedTo + 0.4f * Noise(p.x / 2f, 0f, p.z / 2f, 125) ? 0.02f : 0.95f;
        }
        else if (p.y < TideMarks) (wet, tone) = (0f, 0.98f);
        bool rain = way.y > 0.3f && (new Vector2(p.x, p.z) - isle.hole).magnitude > StemIsle.HoleWide + BareByTheHole && (p.y > isle.low || Outside(p)) && Out(p, 2.4f).y > SoilFacing;
        float soil = rain ? 0.75f + 0.25f * Noise(p.x / 6f, p.z / 6f, 0f, 124) : 0f;
        if (soil > 0.35f) return new Color32((byte)(int)(255f * wet), (byte)(int)(255f * soil), PeakRock.Soil, (byte)(int)(255f * open));
        return new Color32((byte)(int)(255f * wet), (byte)(int)(255f * tone), PeakRock.Wall, (byte)(int)(255f * open));
    }

    bool Outside(Vector3 p) => p.y > 6f && isle.Inside(new Vector2(p.x, p.z)) < 0f;

    public CliffPiece Piece(CliffKey key, out CliffSolid met)
    {
        float cell = key.Cell;
        var skin = GorgeSkin.Made(isle.Rock, key.Lo, cell);
        var piece = new CliffPiece { key = key, raw = skin.tris.Count / 3, lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue };
        var part = new RockPart();
        var place = new int[skin.at.Count];
        int Placed(int v)
        {
            if (place[v] > 0) return place[v] - 1;
            var p = skin.at[v];
            var way = Out(p, cell * Smoothed);
            part.corners.Add(new CliffPiece.Corner { at = p, way = CliffPiece.Packed(way), look = Look(p, way) });
            place[v] = part.corners.Count;
            return place[v] - 1;
        }
        for (int t = 0; t < skin.tris.Count; t += 3)
        {
            if (Under(skin.at[skin.tris[t]]) && Under(skin.at[skin.tris[t + 1]]) && Under(skin.at[skin.tris[t + 2]])) continue;
            for (int c = 0; c < 3; c++) part.tris.Add(Placed(skin.tris[t + c]));
        }
        met = key.level is CliffKey.Feet or CliffKey.Near ? Solid(key, part) : null;
        part.curtain = part.tris.Count;
        part.Hang(cell);
        foreach (var c in part.corners) (piece.lo, piece.hi) = (Vector3.Min(piece.lo, c.at), Vector3.Max(piece.hi, c.at));
        if (part.corners.Count == 0) piece.lo = piece.hi = key.Middle;
        piece.rock = part.Done();
        piece.ground = new RockPart().Done();
        return piece;
    }

    bool Under(Vector3 local) => local.y < Drawn(local.x, local.z) - Sunk;

    static CliffSolid Solid(CliffKey key, RockPart part)
    {
        var lo = Vector3.one * float.MaxValue;
        var hi = Vector3.one * float.MinValue;
        foreach (int t in part.tris) (lo, hi) = (Vector3.Min(lo, part.corners[t].at), Vector3.Max(hi, part.corners[t].at));
        if (part.tris.Count == 0) lo = hi = key.Middle;
        return new CliffSolid { key = key, at = part.corners.Select(c => c.at).ToArray(), tris = part.tris.ToArray(), lo = lo, hi = hi, stones = new List<CliffStone>() };
    }
}

public sealed class StemChunks : RockChunks
{
    public const float FinestFrom = 20f;

    public StemChunks(StemCliffs of)
    {
        var isle = of.isle;
        float size = CliffKey.CellOf(CliffKey.Coarsest) * GorgeSkin.Cells;
        int m = Mathf.CeilToInt((isle.reach + 40f) / size), up = Mathf.CeilToInt((isle.peak + 14f) / size);
        var asked = new List<CliffKey>();
        for (int z = -m; z < m; z++)
            for (int x = -m; x < m; x++)
                for (int y = -1; y < up; y++) asked.Add(new CliffKey(CliffKey.Coarsest, x, y, z));
        for (int level = 0; level < CliffKey.Levels; level++)
        {
            var meets = new bool[asked.Count];
            LowWork.For(0, asked.Count, k => meets[k] = GorgeSkin.Meets(isle.Rock, asked[k].Lo, asked[k].Size));
            var found = asked.Where((_, k) => meets[k]).ToList();
            List(level, found);
            if (level == CliffKey.Finest) break;
            asked = found.Where(key => Reached(isle, key)).SelectMany(key => Enumerable.Range(0, 8).Select(key.Finer)).ToList();
        }
    }

    static bool Reached(StemIsle isle, CliffKey key)
    {
        if (key.level < CliffKey.Near) return true;
        foreach (var p in isle.way)
            if (key.Away(p) < FinestFrom) return true;
        return key.Away(isle.Spot) < FinestFrom;
    }

    public override int KeptTo => CliffKey.Feet;
    public override bool Solids => true;
    public override CliffKey Over(CliffKey key) => key.Coarser;
    public override float Away(CliffKey key, Vector3 eye) => key.Away(eye);
    public override float Within(CliffKey key) => GorgeChunks.DrawnWithin[key.level];
    public override float Till(CliffKey key) => GorgeChunks.DrawnTill[key.level];
}
