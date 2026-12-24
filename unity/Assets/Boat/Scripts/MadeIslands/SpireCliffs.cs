using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The rock of an island of spires (brief 406) as an isle raises, streams and draws it, as PeakCliffs is for the city above the clouds, whose rock and ways the great one holds too: the solid (SpireIsle.Rock) skinned in the cliffs' four finenesses, coarse for all of it, fine and solid at the feet where people come. What lies under the isle's own ground is left out; the ground's cores lie inside the rock wherever the rock is seen, so its grid keeps all its squares.
public sealed class SpireCliffs : IBrokenRock, IBeddedRock
{
    public const float Sunk = 2.5f, RoomBeside = 1.2f;

    static readonly (CliffKey, CliffSolid)[] None = new (CliffKey, CliffSolid)[0];
    static readonly Vector3 TownOff = new(SpireIsle.TownHalf, -SpireIsle.TownHigh, SpireIsle.TownHalf);

    public readonly SpireIsle isle;
    readonly float[] heights;
    readonly int n;
    readonly float step, half;

    public SpireCliffs(SpireIsle isle, float[] heights, int n, float step, float half)
    {
        (this.isle, this.heights, this.n, this.step, this.half) = (isle, (float[])heights.Clone(), n, step, half);
        Chunks = new SpireChunks(this);
    }

    public RockChunks Chunks { get; }
    public LooseStones Stones => null;
    public IReadOnlyList<FreshScar> Scars => Array.Empty<FreshScar>();
    public IReadOnlyList<(CliffKey key, CliffSolid solid)> Standing() => None;
    public bool Hole(int i, int j) => false;
    public bool InHole(float x, float z) => false;
    public bool Changed(float x, float z)
    {
        var p = new Vector2(x, z);
        if (isle.BarePast(p, Drawn(x, z))) return true;
        if (!isle.AnyNear(p)) return false;
        float land = isle.Land(p);
        return isle.Rock(new Vector3(x, land + 1f, z)) > -RoomBeside || isle.Rock(new Vector3(x, land + 4f, z)) > -RoomBeside;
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

    bool OnTheTown(Vector3 p) => isle.Great && PeakCliffs.Walked(p + TownOff);

    Vector3 Out(Vector3 p, float e)
    {
        float x = isle.Rock(p + Vector3.right * e) - isle.Rock(p - Vector3.right * e), y = isle.Rock(p + Vector3.up * e) - isle.Rock(p - Vector3.up * e), z = isle.Rock(p + Vector3.forward * e) - isle.Rock(p - Vector3.forward * e);
        var way = new Vector3(-x, -y, -z);
        return way.sqrMagnitude > 1e-12f ? way.normalized : Vector3.up;
    }

    static float Noise(float x, float y, float z, int salt) => PeakRock.Noise(x, y, z, salt);

    public const float SoilFacing = 0.7f;

    public Color32 Look(Vector3 p, Vector3 way)
    {
        if (isle.Great && isle.Spires(p) < SpireIsle.TownRock(p)) return PeakRock.Look(p + TownOff, way);
        float runs = Mathf.Clamp01(Noise(p.x / 5f, p.y / 60f, p.z / 5f, 121) * 1.9f - 0.6f), tone = 0.5f + 0.5f * Noise(p.x / 9f, p.y / 2.6f, p.z / 9f, 122);
        float grey = Mathf.Clamp01(1f - Mathf.Abs(p.y - 1700f) / 300f), wet = Mathf.Max(0.55f * runs, 0.6f * grey);
        float shut = Mathf.Clamp01((isle.Rock(p + way * 5f) + 5f) / 9f) * 0.4f + Mathf.Clamp01((isle.Rock(p + way * 15f) + 14f) / 18f) * 0.4f, open = 1f - shut;
        float soil = way.y > SoilFacing ? 0.6f + 0.4f * Noise(p.x / 6f, p.z / 6f, 0f, 124) : 0f;
        if (soil > 0.35f) return new Color32((byte)(int)(255f * wet), (byte)(int)(255f * soil), PeakRock.Soil, (byte)(int)(255f * open));
        return new Color32((byte)(int)(255f * wet), (byte)(int)(255f * tone), PeakRock.Wall, (byte)(int)(255f * open));
    }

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
            var way = Out(p, Mathf.Min(0.5f, cell * 0.3f));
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

    CliffSolid Solid(CliffKey key, RockPart part)
    {
        var tris = new List<int>(part.tris.Count);
        var lo = Vector3.one * float.MaxValue;
        var hi = Vector3.one * float.MinValue;
        for (int t = 0; t < part.tris.Count; t += 3)
        {
            if (OnTheTown((part.corners[part.tris[t]].at + part.corners[part.tris[t + 1]].at + part.corners[part.tris[t + 2]].at) / 3f)) continue;
            for (int c = 0; c < 3; c++)
            {
                tris.Add(part.tris[t + c]);
                (lo, hi) = (Vector3.Min(lo, part.corners[part.tris[t + c]].at), Vector3.Max(hi, part.corners[part.tris[t + c]].at));
            }
        }
        if (tris.Count == 0) lo = hi = key.Middle;
        return new CliffSolid { key = key, at = part.corners.Select(c => c.at).ToArray(), tris = tris.ToArray(), lo = lo, hi = hi, stones = new List<CliffStone>() };
    }
}

public sealed class SpireChunks : RockChunks
{
    public const float FeetOver = 50f, NearOver = 18f, FinestOver = 6f, FinestFrom = 260f;

    public SpireChunks(SpireCliffs of)
    {
        var isle = of.isle;
        var asked = new HashSet<CliffKey>(isle.spires.SelectMany(s => s.blades).SelectMany(b => Round(of, b)));
        var town = isle.Great ? PeakChunks.Lists(new Vector3(SpireIsle.TownHalf, -SpireIsle.TownHigh, SpireIsle.TownHalf), CliffKey.Finest) : null;
        for (int level = 0; level < CliffKey.Levels; level++)
        {
            if (town != null) asked.UnionWith(town[level]);
            var tried = asked.ToArray();
            var meets = new bool[tried.Length];
            LowWork.For(0, tried.Length, k => meets[k] = GorgeSkin.Meets(isle.Rock, tried[k].Lo, tried[k].Size));
            var found = tried.Where((_, k) => meets[k]).ToList();
            List(level, found);
            if (level == CliffKey.Finest) break;
            var parted = new HashSet<CliffKey>(town == null ? new List<CliffKey>() : town[level + 1].ConvertAll(k => k.Coarser));
            asked = new HashSet<CliffKey>(found.Where(key => parted.Contains(key) || Reached(of, key)).SelectMany(key => Enumerable.Range(0, 8).Select(key.Finer)));
        }
    }

    static IEnumerable<CliffKey> Round(SpireCliffs of, SpireBlade b)
    {
        float size = CliffKey.CellOf(CliffKey.Coarsest) * GorgeSkin.Cells, off = b.reaches + 6f;
        int x0 = Mathf.FloorToInt((b.heart.x - off) / size), z0 = Mathf.FloorToInt((b.heart.y - off) / size), wide = Mathf.FloorToInt((b.heart.x + off) / size) - x0 + 1, deep = Mathf.FloorToInt((b.heart.y + off) / size) - z0 + 1;
        for (int k = 0; k < wide * deep; k++)
        {
            int x = x0 + k % wide, z = z0 + k / wide;
            for (int y = Mathf.FloorToInt((Lowest(of, x * size, z * size, size) - 8f) / size); y <= Mathf.FloorToInt((b.summit + 12f) / size); y++) yield return new CliffKey(CliffKey.Coarsest, x, y, z);
        }
    }

    static float Lowest(SpireCliffs of, float x, float z, float size)
    {
        float least = float.MaxValue;
        for (int c = 0; c < 25; c++) least = Mathf.Min(least, of.Drawn(x + size * 0.25f * (c % 5), z + size * 0.25f * (c / 5)));
        return Mathf.Max(least, -30f);
    }

    static bool Reached(SpireCliffs of, CliffKey key)
    {
        float least = float.MaxValue, most = float.MinValue;
        for (int c = 0; c < 9; c++)
        {
            float land = of.isle.Land(new Vector2(key.Lo.x + key.Size * 0.5f * (c % 3), key.Lo.z + key.Size * 0.5f * (c / 3)));
            (least, most) = (Mathf.Min(least, land), Mathf.Max(most, land));
        }
        float over = key.level == CliffKey.Coarsest ? FeetOver : key.level == CliffKey.Feet ? NearOver : FinestOver;
        if (key.level == CliffKey.Near && (new Vector2(key.Middle.x, key.Middle.z) - of.isle.landing).magnitude > FinestFrom) return false;
        return key.Lo.y < Mathf.Max(most, 0f) + over && key.Lo.y + key.Size > Mathf.Max(least, -6f);
    }

    public override int KeptTo => CliffKey.Feet;
    public override bool Solids => true;
    public override CliffKey Over(CliffKey key) => key.Coarser;
    public override float Away(CliffKey key, Vector3 eye) => key.Away(eye);
    public override float Within(CliffKey key) => GorgeChunks.DrawnWithin[key.level];
    public override float Till(CliffKey key) => GorgeChunks.DrawnTill[key.level];
}
