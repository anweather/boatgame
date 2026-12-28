using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The rock of the two ways to the city in the cave cut into the cubes the game draws and stands on (WaysPiece): narrow places in cubes of fine cells, wide ones coarser, the cove and high roofs coarsest, a coarser cube reaching a cell over its edges so that no crack shows where two finenesses meet; each corner with what the cave's shader asks; for the kept file (hollow-ways-keep).
public sealed class WaysMade
{
    public const float Finest = 0.2f, Drowns = 1.9f, High = 7f, WestEnd = -13f, CoveEnd = -124.5f, CoveTop = 34f, SlitTop = 25.5f, LakeFrom = 334f;
    const int Levels = 3;

    public readonly HollowWays ways;
    public readonly List<WaysPiece> pieces;

    static float CellAt(int level) => Finest * (1 << level);
    static float SizeAt(int level) => CellAt(level) * GorgeSkin.Cells;

    public WaysMade(HollowWays ways, Func<Vector3, bool> only = null)
    {
        this.ways = ways;
        var asked = Asked().Where(k => only == null || only(Low(k) + Vector3.one * SizeAt(k.level) * 0.5f)).ToList();
        var made = new ConcurrentBag<((int, int, int, int) key, WaysPiece piece)>();
        LowWork.For(0, asked.Count, i => { if (Piece(asked[i]) is { } p) made.Add((asked[i], p)); });
        pieces = made.OrderBy(m => m.key).Select(m => m.piece).ToList();
    }

    static Vector3 Low((int level, int i, int j, int k) key) => new Vector3(key.i, key.j, key.k) * SizeAt(key.level);

    static void Take(HashSet<(int, int, int)> keys, float size, Vector3 lo, Vector3 hi)
    {
        for (int i = Mathf.FloorToInt(lo.x / size); i <= Mathf.FloorToInt(hi.x / size); i++)
            for (int j = Mathf.FloorToInt(lo.y / size); j <= Mathf.FloorToInt(hi.y / size); j++)
                for (int k = Mathf.FloorToInt(lo.z / size); k <= Mathf.FloorToInt(hi.z / size); k++) keys.Add((i, j, k));
    }

    HashSet<(int level, int i, int j, int k)> Asked()
    {
        var by = Enumerable.Range(0, Levels).Select(_ => new HashSet<(int, int, int)>()).ToArray();
        var net = ways.rock.net;
        foreach (var p in net.passages)
            foreach (var q in p.points)
            {
                float w = q.wide * 0.75f + 0.6f, up = p.kind == PassageKind.Shaft ? 1.2f : q.high + 0.8f;
                bool narrow = p.flow <= 0f && q.wide < 2.6f && p.name != "the slit";
                int level = narrow ? 0 : p.name == BlackRiver.Main && q.at.x < -72f ? 2 : 1;
                Take(by[level], SizeAt(level), q.at - new Vector3(w, 0.8f, w), q.at + new Vector3(w, up, w));
            }
        foreach (var h in net.holds) Take(by[0], SizeAt(0), Vector3.Min(h.from, h.to) - new Vector3(0.7f, 0.4f, 0.7f), Vector3.Max(h.from, h.to) + new Vector3(0.7f, 0.2f, 0.7f));
        foreach (var h in net.halls)
        {
            bool small = h.acrossX < 4f, cove = h.skyFrom > 0f;
            Vector3 lo = h.at - new Vector3(h.acrossX + 2f, 2f + 0.25f * h.acrossX * (Mathf.Abs(h.fallX) + Mathf.Abs(h.fallZ)) + 1f, h.acrossZ + 2f), hi = h.at + new Vector3(h.acrossX + 2f, h.high + 3f, h.acrossZ + 2f);
            if (small) Take(by[0], SizeAt(0), lo, hi);
            else if (cove) Take(by[2], SizeAt(2), new Vector3(CoveEnd - 2f, -3f, h.at.z - h.acrossZ - 5f), new Vector3(-52f, CoveTop, h.at.z + h.acrossZ + 5f));
            else
            {
                Take(by[1], SizeAt(1), lo, new Vector3(hi.x, Mathf.Min(hi.y, h.at.y + High + 0.25f * h.acrossX * (Mathf.Abs(h.fallX) + Mathf.Abs(h.fallZ))), hi.z));
                if (h.high > High) Take(by[2], SizeAt(2), lo, hi);
            }
        }
        var all = new HashSet<(int, int, int, int)>();
        foreach (var (i, j, k) in by[2]) Split(all, by, 2, i, j, k);
        foreach (var (i, j, k) in by[1])
            if (!by[2].Contains((i >> 1, j >> 1, k >> 1))) Split(all, by, 1, i, j, k);
        foreach (var (i, j, k) in by[0])
            if (!by[1].Contains((i >> 1, j >> 1, k >> 1)) && !by[2].Contains((i >> 2, j >> 2, k >> 2))) all.Add((0, i, j, k));
        return all;
    }

    static void Split(HashSet<(int, int, int, int)> all, HashSet<(int, int, int)>[] by, int level, int i, int j, int k)
    {
        bool finer = false;
        for (int below = level - 1; below >= 0 && !finer; below--)
        {
            int many = 1 << (level - below);
            for (int c = 0; c < many * many * many && !finer; c++) finer = by[below].Contains((i * many + c % many, j * many + c / many % many, k * many + c / many / many));
        }
        if (!finer)
        {
            all.Add((level, i, j, k));
            return;
        }
        for (int c = 0; c < 8; c++)
        {
            int ci = i * 2 + (c & 1), cj = j * 2 + (c >> 1 & 1), ck = k * 2 + (c >> 2);
            if (level == 1) all.Add((0, ci, cj, ck));
            else Split(all, by, level - 1, ci, cj, ck);
        }
    }

    WaysPiece Piece((int level, int i, int j, int k) key)
    {
        float cell = CellAt(key.level), size = SizeAt(key.level);
        var lo = Low(key);
        var foot = HollowWays.ToHall(lo + Vector3.one * size * 0.5f);
        var piece = new WaysPiece { foot = new Vector3(Mathf.Round(foot.x * 100f), Mathf.Round(foot.y * 100f), Mathf.Round(foot.z * 100f)) / 100f, size = size };
        Cut(piece, lo, cell, size, true);
        if (piece.near.Empty && piece.bed.Empty) return null;
        Cut(piece, lo, cell * 2f, size, false);
        return piece;
    }

    void Cut(WaysPiece piece, Vector3 lo, float cell, float size, bool near)
    {
        float over = cell * (near ? cell > Finest * 1.5f ? 0.5f : 0.25f : 0.75f), grown = cell * (size + 2f * over) / size;
        var skin = near ? GorgeSkin.Made(p => -ways.Air(p), lo - Vector3.one * over, grown, 1.4f) : Coarse(lo - Vector3.one * over, size + 2f * over);
        if (skin.tris.Count == 0) return;
        List<int> drawn = new(), bed = new();
        for (int t = 0; t < skin.tris.Count; t += 3)
        {
            var mid = (skin.at[skin.tris[t]] + skin.at[skin.tris[t + 1]] + skin.at[skin.tris[t + 2]]) / 3f;
            if (OutOfDoors(mid) || !ways.Mine(mid)) continue;
            var into = Drowned(mid) ? bed : drawn;
            for (int c = 0; c < 3; c++) into.Add(skin.tris[t + c]);
        }
        if (near)
        {
            piece.near = Part(piece.foot, skin, drawn, true);
            piece.bed = Part(piece.foot, skin, bed, false);
        }
        else piece.far = Part(piece.foot, skin, drawn, true);
    }

    GorgeSkin Coarse(Vector3 lo, float size)
    {
        var skin = new GorgeSkin();
        const int half = GorgeSkin.Cells / 2;
        var lines = new float[3][];
        for (int a = 0; a < 3; a++) lines[a] = Enumerable.Range(-1, half + 3).Select(n => lo[a] + n * size / half).ToArray();
        WaysCoarse.Into(skin, p => -ways.Air(p), lines);
        return skin;
    }

    static bool OutOfDoors(Vector3 p) => p.x < 40f && p.x > -40f && p.z > -40f && p.x < WestEnd || p.x < CoveEnd || p.x < -40f && p.y > CoveTop - 1f || p.y > SlitTop && p.x > 44f && p.x < 54f && p.z < 12f && p.z > 0f;

    bool Drowned(Vector3 p)
    {
        float level = ways.rock.WaterAt(p.x, p.y, p.z);
        if (level <= PassageRock.Dry || p.x > -14f && p.x < 50f && p.z > -30f) return false;
        if (p.x < WaysPlace.CoveTo || p.x > WaysPlace.MouthFrom + 6f && level > -1f) return p.y < level - WaysPlace.UnderAWall;
        return p.y < level - Drowns && (level > -4f || p.y < level - 2.6f);
    }

    WaysPart Part(Vector3 foot, GorgeSkin skin, List<int> tris, bool looked)
    {
        var part = new WaysPart();
        if (tris.Count == 0) return part;
        var own = new Dictionary<int, int>();
        var from = new List<int>();
        part.tris = new int[tris.Count];
        for (int i = 0; i < tris.Count; i++)
        {
            if (!own.TryGetValue(tris[i], out int k))
            {
                own[tris[i]] = k = from.Count;
                from.Add(tris[i]);
            }
            part.tris[i] = k;
        }
        part.at = from.ConvertAll(i => HollowWays.ToHall(skin.at[i]) - foot).ToArray();
        if (!looked) return part;
        (part.way, part.look, part.work) = (new Vector3[from.Count], new Color32[from.Count], new Color32[from.Count]);
        for (int i = 0; i < from.Count; i++)
        {
            var p = skin.at[from[i]];
            var way = ways.rock.Out(p.x, p.y, p.z, 0.09f);
            if (float.IsNaN(way.x) || way.sqrMagnitude < 0.1f) way = Vector3.up;
            part.way[i] = HollowWays.TurnedToHall(way);
            (part.look[i], part.work[i]) = WaysStone.At(ways, p, way);
        }
        return part;
    }
}
