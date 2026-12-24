// The worn gorge as an island raises, streams and stands on it (#203, IBrokenRock): the squares of the island's grid it takes, its chunks at the cliffs' four finenesses, each split into rock and the turf left on its rims, its corners painted with how wet and how open they lie; its boulders and the cairn stones laid into its chunks; and the top of the ground anywhere, for whatever grows or stands there.
using System.Collections.Generic;
using UnityEngine;

public sealed class GorgeRock : IBrokenRock
{
    public const float FlatEnough = 0.45f, Rough = 0.5f, ChangedBy = 0.15f, TurfFrom = 0.62f, Overlaps = 0.7f, Tucked = 0.035f, OldBed = 1.2f, EdgeSoil = 1.1f;
    public const byte Wall = 0, Soil = 64, Gravel = 128, Cave = 255;

    static readonly (CliffKey, CliffSolid)[] None = new (CliffKey, CliffSolid)[0];

    public readonly GorgeLine line;
    public readonly GorgeSolid solid;
    public readonly GorgeStones boulders;
    readonly float[] heights;
    readonly bool[] hole;
    readonly int n;
    readonly float step, half;

    public GorgeRock(GorgeGiven given, float[] heights, int n, float step, float half)
    {
        this.n = n;
        this.step = step;
        this.half = half;
        this.heights = (float[])heights.Clone();
        line = new GorgeLine(given);
        solid = new GorgeSolid(line, p => Drawn(p.x, p.y), step);
        hole = new bool[(n - 1) * (n - 1)];
        for (int j = Mathf.Max(0, Square(solid.Lo.y)); j <= Mathf.Min(n - 2, Square(solid.Hi.y)); j++)
            for (int i = Mathf.Max(0, Square(solid.Lo.x)); i <= Mathf.Min(n - 2, Square(solid.Hi.x)); i++)
                for (int c = 0; c < 9 && !hole[j * (n - 1) + i]; c++) hole[j * (n - 1) + i] = solid.Within((i + 0.5f * (c % 3)) * step - half, (j + 0.5f * (c / 3)) * step - half);
        boulders = new GorgeStones(solid);
        Chunks = new GorgeChunks(this);
    }

    int Square(float v) => Mathf.FloorToInt((v + half) / step);

    public RockChunks Chunks { get; }

    public LooseStones Stones => null;

    public IReadOnlyList<FreshScar> Scars => System.Array.Empty<FreshScar>();

    public IReadOnlyList<(CliffKey key, CliffSolid solid)> Standing() => None;

    public bool Hole(int i, int j) => hole[j * (n - 1) + i];

    public bool InHole(float x, float z)
    {
        int i = Square(x), j = Square(z);
        return i >= 0 && j >= 0 && i < n - 1 && j < n - 1 && Hole(i, j);
    }

    bool Beside(float x, float z, float by, bool hole = true) => InHole(x + by, z) == hole || InHole(x - by, z) == hole || InHole(x, z + by) == hole || InHole(x, z - by) == hole;

    public bool ByHole(Vector3 lo, Vector3 hi)
    {
        for (int j = Mathf.Max(0, Square(lo.z)); j <= Mathf.Min(n - 2, Square(hi.z)); j++)
            for (int i = Mathf.Max(0, Square(lo.x)); i <= Mathf.Min(n - 2, Square(hi.x)); i++)
                if (Hole(i, j)) return true;
        return false;
    }

    public float Drawn(float x, float z)
    {
        float u = Mathf.Clamp((x + half) / step, 0f, n - 1.001f), v = Mathf.Clamp((z + half) / step, 0f, n - 1.001f);
        int i = (int)u, j = (int)v, k = j * n + i;
        return IslandPlan.Between(heights[k], heights[k + 1], heights[k + n], heights[k + n + 1], u - i, v - j);
    }

    public bool Changed(float x, float z) => InHole(x, z) && Mathf.Abs(TopAt(x, z) - Drawn(x, z)) > ChangedBy;

    public const float EndsClear = 7f;

    public bool KeptClear(Vector2 at) => InHole(at.x, at.y) || (at - line.given.bridgeA).magnitude < EndsClear || (at - line.given.bridgeB).magnitude < EndsClear;

    public float TopAt(float x, float z, float from = float.MaxValue)
    {
        float ground = Drawn(x, z);
        if (!InHole(x, z)) return ground;
        float y = Mathf.Min(from, solid.Ground(x, z) + 0.6f), last = y;
        float low = Mathf.Min(ground, y) - 80f;
        for (float d = 0.12f; y > low; y -= d)
        {
            float rock = solid.Rock(new Vector3(x, y, z));
            if (rock > 0f)
            {
                float a = last, b = y;
                for (int k = 0; k < 6; k++)
                {
                    float m = (a + b) * 0.5f;
                    if (solid.Rock(new Vector3(x, m, z)) > 0f) b = m;
                    else a = m;
                }
                return b;
            }
            last = y;
            d = Mathf.Clamp(-rock * 0.4f, 0.12f, 2f);
        }
        return ground;
    }

    public float StandsAt(float x, float z) => TopAt(x, z);

    public bool Seated(ref Vector3 at)
    {
        if (!InHole(at.x, at.z)) return true;
        float up = TopAt(at.x, at.z), by = up - Drawn(at.x, at.z);
        if (Mathf.Abs(by) < ChangedBy) return true;
        solid.Where(at.x, at.z, out float s, out float across);
        if (up < line.Water(s) + 0.1f && Mathf.Abs(across) < 16f) return false;
        for (int k = 0; k < 4; k++)
            if (Mathf.Abs(TopAt(at.x + (k == 0 ? FlatEnough : k == 1 ? -FlatEnough : 0f), at.z + (k == 2 ? FlatEnough : k == 3 ? -FlatEnough : 0f)) - up) > Rough) return false;
        if (at.y > up + 6f) return false;
        at.y += by;
        return true;
    }

    public CliffPiece Piece(CliffKey key, out CliffSolid met)
    {
        var skin = GorgeSkin.Made(solid, key);
        float cell = key.Cell;
        var piece = new CliffPiece { key = key, raw = skin.tris.Count / 3, lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue };
        int points = skin.at.Count;
        var way = new Vector3[points];
        var look = new Color32[points];
        var turf = new bool[points];
        var used = new bool[points];
        var tris = new List<int>(skin.tris.Count);
        for (int t = 0; t < skin.tris.Count; t += 3)
        {
            var middle = (skin.at[skin.tris[t]] + skin.at[skin.tris[t + 1]] + skin.at[skin.tris[t + 2]]) / 3f;
            bool within = InHole(middle.x, middle.z);
            if (!within && !Beside(middle.x, middle.z, Overlaps + cell * 0.5f)) continue;
            for (int c = 0; c < 3; c++)
            {
                tris.Add(skin.tris[t + c]);
                used[skin.tris[t + c]] = true;
            }
        }
        for (int v = 0; v < points; v++)
        {
            if (!used[v]) continue;
            var p = skin.at[v];
            if (!InHole(p.x, p.z)) skin.at[v] = new Vector3(p.x, Drawn(p.x, p.z) - Tucked, p.z);
            way[v] = solid.Out(p, Mathf.Min(0.35f, cell * 0.3f));
            solid.Rock(p - way[v] * 0.1f, out bool wall);
            solid.Where(p.x, p.z, out float s, out float across);
            turf[v] = !wall && way[v].y > TurfFrom && solid.FromOldBed(p.x, p.z) > OldBed && !solid.Trodden(p, s, across);
            look[v] = solid.Look(p, way[v], s, across);
            float soil = turf[v] || !InHole(p.x, p.z) ? 1f : Beside(p.x, p.z, EdgeSoil, false) && !wall ? 0.62f : 0f;
            if (soil > 0f && (look[v].b != Soil || look[v].g < 255f * soil)) look[v] = new Color32(look[v].r, (byte)(255f * soil), Soil, look[v].a);
        }
        var parts = new[] { new Part(), new Part() };
        var place = new[] { new int[points], new int[points] };
        for (int t = 0; t < tris.Count; t += 3)
        {
            int into = turf[tris[t]] && turf[tris[t + 1]] && turf[tris[t + 2]] ? 1 : 0;
            for (int c = 0; c < 3; c++)
            {
                int v = tris[t + c];
                if (place[into][v] == 0)
                {
                    parts[into].corners.Add(new CliffPiece.Corner { at = skin.at[v], way = CliffPiece.Packed(way[v]), look = look[v] });
                    place[into][v] = parts[into].corners.Count;
                }
                parts[into].tris.Add(place[into][v] - 1);
            }
        }
        met = key.level is CliffKey.Feet or CliffKey.Near ? new CliffSolid { key = key, stones = new List<CliffStone>() } : null;
        List<Vector3> stands = null;
        List<int> standing = null;
        if (met != null)
        {
            stands = new List<Vector3>(skin.at);
            standing = new List<int>(tris);
        }
        boulders.Into(key, parts[0].corners, parts[0].tris, stands, standing);
        foreach (var part in parts)
        {
            part.curtain = part.tris.Count;
            part.Hang(cell);
            foreach (var c in part.corners)
            {
                piece.lo = Vector3.Min(piece.lo, c.at);
                piece.hi = Vector3.Max(piece.hi, c.at);
            }
        }
        if (met != null)
        {
            met.at = stands.ToArray();
            met.tris = standing.ToArray();
            (met.lo, met.hi) = (piece.lo, piece.hi);
        }
        piece.rock = parts[0].Done();
        piece.ground = parts[1].Done();
        return piece;
    }

    sealed class Part
    {
        public readonly List<CliffPiece.Corner> corners = new();
        public readonly List<int> tris = new();
        public int curtain;

        Vector3 Way(int k) => new Vector3(corners[k].way.r - 127.5f, corners[k].way.g - 127.5f, corners[k].way.b - 127.5f).normalized;

        public void Hang(float cell)
        {
            var open = new HashSet<(int, int)>();
            for (int t = 0; t < tris.Count; t++)
            {
                int a = tris[t], b = tris[t - t % 3 + (t + 1) % 3];
                if (!open.Remove((b, a))) open.Add((a, b));
            }
            var under = new Dictionary<int, int>();
            int Under(int k)
            {
                if (under.TryGetValue(k, out int known)) return known;
                var c = corners[k];
                c.at -= Way(k) * (cell * 0.7f);
                corners.Add(c);
                return under[k] = corners.Count - 1;
            }
            foreach (var (a, b) in open)
            {
                int c = Under(a), d = Under(b);
                tris.Add(b); tris.Add(a); tris.Add(c);
                tris.Add(b); tris.Add(c); tris.Add(d);
            }
        }

        public CliffPiece.Part Done() => new() { corners = corners.ToArray(), tris = tris.ToArray(), curtain = curtain };
    }
}

public sealed class GorgeChunks : RockChunks
{
    public static readonly float[] DrawnWithin = { float.MaxValue, 380f, 120f, 30f }, DrawnTill = { float.MaxValue, 425f, 140f, 38f };

    public GorgeChunks(GorgeRock of)
    {
        var found = new List<CliffKey>();
        float size = new CliffKey(0, 0, 0, 0).Size, top = 0f;
        foreach (var s in of.line.steps) top = Mathf.Max(top, s.high);
        for (int z = Mathf.FloorToInt(of.solid.Lo.y / size); z <= Mathf.FloorToInt(of.solid.Hi.y / size); z++)
            for (int x = Mathf.FloorToInt(of.solid.Lo.x / size); x <= Mathf.FloorToInt(of.solid.Hi.x / size); x++)
                for (int y = -1; y <= Mathf.FloorToInt((top + 8f) / size); y++) found.Add(new CliffKey(0, x, y, z));
        for (int level = 0; level < CliffKey.Levels; level++)
        {
            var keep = new bool[found.Count];
            LowWork.For(0, found.Count, k =>
            {
                var lo = found[k].Lo;
                keep[k] = of.ByHole(lo - Vector3.one, lo + Vector3.one * (found[k].Size + 1f)) && (level == 0 || GorgeSkin.Meets(of.solid, found[k]));
            });
            var kept = new List<CliffKey>();
            for (int k = 0; k < found.Count; k++)
                if (keep[k]) kept.Add(found[k]);
            List(level, kept);
            found = new List<CliffKey>();
            foreach (var key in kept)
                for (int c = 0; c < 8 && level + 1 < CliffKey.Levels; c++) found.Add(key.Finer(c));
        }
    }

    public override int KeptTo => CliffKey.Feet;
    public override bool Solids => true;
    public override CliffKey Over(CliffKey key) => key.Coarser;
    public override float Away(CliffKey key, Vector3 eye) => key.Away(eye);
    public override float Within(CliffKey key) => DrawnWithin[key.level];
    public override float Till(CliffKey key) => DrawnTill[key.level];
}
