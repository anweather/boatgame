// The Evening Door's ring in broken rock as an island raises, streams and stands on it (#1660, IBrokenRock): DoorRock's cubes as chunks with the islands' own corners, so one shader paints both; the squares of the island's grid the rock takes, and the ground beside them tucked under it; the feet's own skin with the big loose stones in it; the first top under any place, which under the arch is the sea's bed and not the arch; and a ledge for each plant whose ground the rock took.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class DoorCliffs : IBrokenRock
{
    public const float Tucked = 0.6f, LedgeWithin = 60f, LedgeBeside = 1.6f, Sill = 1.5f, Bin = 3f, ChangedBy = 0.15f, PlantSunk = 0.12f, SteepBeside = 0.6f;
    const int TopsFrom = 1;

    public readonly DoorRock rock;
    readonly float[] heights;
    readonly bool[] hole, tucked;
    readonly HashSet<int> flaps = new();
    readonly DoorChunks chunks;
    readonly int n;
    readonly float step, half;
    readonly Tops[] tops;
    readonly Dictionary<(int, int), List<int>> cubesOver = new();
    readonly Lazy<Dictionary<(int, int), List<Vector3>>> ledges;
    readonly HashSet<Vector3> taken = new();
    readonly FreshScars scars;

    public DoorCliffs(DoorRock rock, float[] heights, int n, float step, float half)
    {
        this.rock = rock;
        this.heights = heights;
        this.n = n;
        this.step = step;
        this.half = half;
        scars = new FreshScars(rock.scars);
        chunks = new DoorChunks(rock);
        Stones = new LooseStones(rock);
        tops = new Tops[rock.cubes.Count];
        LowWork.For(0, tops.Length, k => tops[k] = new Tops(rock.cubes[k].levels[TopsFrom]));
        for (int k = 0; k < tops.Length; k++)
        {
            var t = tops[k];
            if (t.Empty) continue;
            for (int j = Mathf.FloorToInt(t.lo.z / DoorRock.Cube); j <= Mathf.FloorToInt(t.hi.z / DoorRock.Cube); j++)
                for (int i = Mathf.FloorToInt(t.lo.x / DoorRock.Cube); i <= Mathf.FloorToInt(t.hi.x / DoorRock.Cube); i++)
                {
                    if (!cubesOver.TryGetValue((i, j), out var some)) cubesOver[(i, j)] = some = new List<int>();
                    some.Add(k);
                }
        }
        tucked = Tuck(Rocky, heights, n, step, half);
        hole = Holes();
        ledges = new Lazy<Dictionary<(int, int), List<Vector3>>>(() =>
        {
            var by = new Dictionary<(int, int), List<Vector3>>();
            foreach (var (at, _) in rock.Ledges())
            {
                var key = (Mathf.FloorToInt(at.x / LedgeWithin), Mathf.FloorToInt(at.z / LedgeWithin));
                if (!by.TryGetValue(key, out var some)) by[key] = some = new List<Vector3>();
                some.Add(at);
            }
            return by;
        });
    }

    public static bool Rocky(DoorRock rock, float x, float z) => rock.Ground(new Vector2(x, z), out _, out bool rocky) && rocky;

    public bool Rocky(float x, float z)
    {
        if (!Rocky(rock, x, z)) return false;
        Meet(x, z, Sill, out float low, out float over, out bool top);
        return over < float.MaxValue ? top : low > float.MinValue;
    }

    bool[] Holes()
    {
        int m = 2 * n - 1;
        var rocky = new bool[m * m];
        LowWork.For(0, m, j =>
        {
            for (int i = 0; i < m; i++) rocky[j * m + i] = Rocky(i * 0.5f * step - half, j * 0.5f * step - half);
        });
        var all = new bool[(n - 1) * (n - 1)];
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                bool whole = true;
                for (int c = 0; c < 9 && whole; c++) whole = rocky[(2 * j + c / 3) * m + 2 * i + c % 3];
                if (!whole && Flap(tucked, heights, n, j * n + i, step) && RockUnder(i, j))
                {
                    flaps.Add(j * (n - 1) + i);
                    whole = true;
                }
                all[j * (n - 1) + i] = whole;
            }
        return all;
    }

    public const float FlapSteep = 1.5f, FlapOver = 1f;

    public static bool Flap(bool[] rocky, float[] heights, int wide, int k, float step)
    {
        float high = float.MinValue, low = float.MaxValue;
        for (int c = 0; c < 4; c++)
        {
            int at = k + c % 2 + c / 2 * wide;
            if (rocky[at]) low = Mathf.Min(low, heights[at]);
            else high = Mathf.Max(high, heights[at]);
        }
        return low < float.MaxValue && high > float.MinValue && high - low > FlapSteep * step + Tucked;
    }

    bool RockUnder(int i, int j)
    {
        for (int c = 0; c < 9; c++)
        {
            float x = (i + 0.5f * (c % 3)) * step - half, z = (j + 0.5f * (c / 3)) * step - half;
            Meet(x, z, float.MaxValue, out float under, out _, out _);
            if (under <= float.MinValue || c % 2 == 0 && c != 4 && !tucked[(j + c / 6) * n + i + c % 3 / 2] && under < heights[(j + c / 6) * n + i + c % 3 / 2] - FlapOver) return false;
        }
        return true;
    }

    public bool AmongRock(int k)
    {
        if (tucked[k]) return true;
        int i = k % n, j = k / n;
        for (int c = 0; c < 9; c++)
        {
            int a = i + c % 3 - 1, b = j + c / 3 - 1;
            if (a < 0 || b < 0 || a >= n || b >= n || !tucked[b * n + a]) continue;
            if (Mathf.Abs(heights[b * n + a] - heights[k]) > SteepBeside * step) return true;
        }
        return false;
    }

    public static bool[] Tuck(Func<float, float, bool> under, float[] heights, int n, float step, float half) => Tuck(under, heights, n, n, -half, -half, step);

    public static bool[] Tuck(Func<float, float, bool> under, float[] heights, int n, int deep, float west, float south, float step)
    {
        var rocky = new bool[n * deep];
        for (int k = 0; k < rocky.Length; k++) rocky[k] = under(k % n * step + west, k / n * step + south);
        var was = (float[])heights.Clone();
        for (int k = 0; k < rocky.Length; k++)
        {
            if (!rocky[k]) continue;
            float least = float.MaxValue;
            for (int c = 0; c < 9; c++)
            {
                int i = k % n + c % 3 - 1, j = k / n + c / 3 - 1;
                if (i >= 0 && j >= 0 && i < n && j < deep && !rocky[j * n + i]) least = Mathf.Min(least, was[j * n + i]);
            }
            if (least < float.MaxValue) heights[k] = Mathf.Min(was[k], least) - Tucked;
        }
        return rocky;
    }

    public RockChunks Chunks => chunks;

    public LooseStones Stones { get; }

    public IReadOnlyList<FreshScar> Scars => rock.scars;

    public CliffPiece Piece(CliffKey key, out CliffSolid solid)
    {
        solid = null;
        var some = chunks.CubesOf(key);
        if (some.Count == 1) return PieceOf(rock.cubes[some[0]].levels[DoorChunks.Fineness(key)], key);
        var skin = new DoorRockSkin();
        var at = new List<Vector3>();
        var tris = new List<int>();
        List<byte> look = new(), open = new();
        var known = new Dictionary<Vector3, int>();
        foreach (int k in some)
        {
            var own = rock.cubes[k].levels[DoorChunks.Fineness(key)];
            var to = new int[own.at.Length];
            for (int v = 0; v < to.Length; v++)
            {
                if (known.TryGetValue(own.at[v], out to[v])) continue;
                known[own.at[v]] = to[v] = at.Count;
                at.Add(own.at[v]);
                open.Add(own.open[v]);
            }
            if (own.beside != null)
                foreach (var (v, past) in own.beside)
                {
                    skin.beside ??= new Dictionary<int, List<Vector3>>();
                    if (skin.beside.TryGetValue(to[v], out var had)) had.AddRange(past);
                    else skin.beside[to[v]] = new List<Vector3>(past);
                }
            foreach (int t in own.tris) tris.Add(to[t]);
            look.AddRange(own.look);
        }
        (skin.at, skin.tris, skin.look, skin.open) = (at.ToArray(), tris.ToArray(), look.ToArray(), open.ToArray());
        return PieceOf(skin, key);
    }

    public static CliffPiece PieceOf(DoorRockSkin skin, CliffKey key)
    {
        var shell = DoorRock.Shell(skin, DoorChunks.Fineness(key));
        var corners = new CliffPiece.Corner[shell.vertices.Length];
        var piece = new CliffPiece { key = key, raw = skin.Faces, lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue };
        for (int k = 0; k < corners.Length; k++)
        {
            var look = shell.looks[k];
            byte kind = look.a > 192 ? CliffPiece.Fallen : look.a > 64 ? CliffPiece.Column : look.b > 127 ? CliffPiece.Soft : CliffPiece.Rock;
            corners[k] = new CliffPiece.Corner { at = shell.vertices[k], way = CliffPiece.Packed(shell.normals[k]), look = new Color32(look.r, look.g, kind, shell.open[k]) };
            piece.lo = Vector3.Min(piece.lo, shell.vertices[k]);
            piece.hi = Vector3.Max(piece.hi, shell.vertices[k]);
        }
        var tris = new int[shell.triangles.Length + shell.curtain.Length];
        shell.triangles.CopyTo(tris, 0);
        shell.curtain.CopyTo(tris, shell.triangles.Length);
        piece.rock = new CliffPiece.Part { corners = corners, tris = tris, curtain = shell.triangles.Length };
        piece.ground = new CliffPiece.Part { corners = new CliffPiece.Corner[0], tris = new int[0] };
        return piece;
    }

    public CliffPiece.Part Core(CliffKey key) => null;

    public IReadOnlyList<(CliffKey key, CliffSolid solid)> Standing()
    {
        var all = new List<(CliffKey, CliffSolid)>();
        var lying = new Dictionary<CliffKey, List<DoorRockStone>>();
        foreach (var stone in Stones.Met())
        {
            var key = DoorChunks.BlockAt(stone.at);
            if (!lying.TryGetValue(key, out var some)) lying[key] = some = new List<DoorRockStone>();
            some.Add(stone);
        }
        foreach (var key in chunks.At(0))
        {
            var at = new List<Vector3>();
            var tris = new List<int>();
            foreach (int k in chunks.CubesOf(key))
            {
                int first = at.Count;
                at.AddRange(rock.cubes[k].feet.at);
                foreach (int t in rock.cubes[k].feet.tris) tris.Add(first + t);
            }
            if (lying.TryGetValue(key, out var stones))
                foreach (var stone in stones) Stones.Lay(stone, at, tris);
            if (tris.Count == 0) continue;
            var solid = new CliffSolid { key = key, at = at.ToArray(), tris = tris.ToArray(), stones = new List<CliffStone>(), lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue };
            foreach (var p in at)
            {
                solid.lo = Vector3.Min(solid.lo, p);
                solid.hi = Vector3.Max(solid.hi, p);
            }
            all.Add((key, solid));
        }
        return all;
    }

    public bool FlapLeftOut(int i, int j) => flaps.Contains(j * (n - 1) + i);

    public bool RockAt(float x, float z)
    {
        Meet(x, z, float.MaxValue, out float under, out _, out _);
        return under > float.MinValue;
    }

    public bool Hole(int i, int j) => hole[j * (n - 1) + i];

    public bool InHole(float x, float z)
    {
        int i = Mathf.FloorToInt((x + half) / step), j = Mathf.FloorToInt((z + half) / step);
        return i >= 0 && j >= 0 && i < n - 1 && j < n - 1 && Hole(i, j);
    }

    public float Drawn(float x, float z)
    {
        float u = Mathf.Clamp((x + half) / step, 0f, n - 1.001f), v = Mathf.Clamp((z + half) / step, 0f, n - 1.001f);
        int i = (int)u, j = (int)v, k = j * n + i;
        return IslandPlan.Between(heights[k], heights[k + 1], heights[k + n], heights[k + n + 1], u - i, v - j);
    }

    public bool Changed(float x, float z) => InHole(x, z) || Rocky(x, z) || TopAt(x, z) > Drawn(x, z) + ChangedBy;

    public float TopAt(float x, float z, float from = float.MaxValue)
    {
        Meet(x, z, from, out float under, out _, out _);
        float ground = Drawn(x, z);
        if (InHole(x, z) || ground > from) return under > float.MinValue ? under : Mathf.Min(from, ground);
        return Mathf.Max(under, ground);
    }

    public float StandsAt(float x, float z)
    {
        Meet(x, z, Sill, out float under, out float over, out bool top);
        float low = InHole(x, z) ? under : Mathf.Max(under, Drawn(x, z));
        return low > float.MinValue && low < 0f && over < float.MaxValue && !top ? low : TopAt(x, z);
    }

    void Meet(float x, float z, float from, out float under, out float over, out bool overIsTop)
    {
        under = float.MinValue;
        over = float.MaxValue;
        overIsTop = false;
        if (!cubesOver.TryGetValue((Mathf.FloorToInt(x / DoorRock.Cube), Mathf.FloorToInt(z / DoorRock.Cube)), out var some)) return;
        foreach (int k in some) tops[k].Meet(x, z, from, ref under, ref over, ref overIsTop);
    }

    public bool Seated(ref Vector3 at)
    {
        if (scars.Heaped(at.x, at.z)) return false;
        if (!Changed(at.x, at.z)) return true;
        int i = Mathf.FloorToInt(at.x / LedgeWithin), j = Mathf.FloorToInt(at.z / LedgeWithin);
        float least = LedgeWithin * LedgeWithin;
        Vector3 best = default;
        for (int b = j - 1; b <= j + 1; b++)
            for (int a = i - 1; a <= i + 1; a++)
            {
                if (!ledges.Value.TryGetValue((a, b), out var some)) continue;
                foreach (var ledge in some)
                {
                    float d = (ledge - at).sqrMagnitude;
                    if (d >= least || taken.Contains(ledge)) continue;
                    least = d;
                    best = ledge;
                }
            }
        if (least >= LedgeWithin * LedgeWithin) return false;
        taken.Add(best);
        at = new Vector3(best.x, best.y - PlantSunk, best.z);
        return true;
    }

    sealed class Tops
    {
        readonly DoorRockSkin skin;
        readonly List<int>[] bins;
        readonly int wide, deep;
        public readonly Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;

        public bool Empty => skin.Faces == 0;

        public Tops(DoorRockSkin skin)
        {
            this.skin = skin;
            if (Empty) return;
            foreach (var p in skin.at)
            {
                lo = Vector3.Min(lo, p);
                hi = Vector3.Max(hi, p);
            }
            wide = Mathf.FloorToInt((hi.x - lo.x) / Bin) + 1;
            deep = Mathf.FloorToInt((hi.z - lo.z) / Bin) + 1;
            bins = new List<int>[wide * deep];
            for (int t = 0; t < skin.tris.Length; t += 3)
            {
                Vector3 a = skin.at[skin.tris[t]], b = skin.at[skin.tris[t + 1]], c = skin.at[skin.tris[t + 2]], least = Vector3.Min(a, Vector3.Min(b, c)), most = Vector3.Max(a, Vector3.Max(b, c));
                for (int j = Mathf.FloorToInt((least.z - lo.z) / Bin); j <= Mathf.FloorToInt((most.z - lo.z) / Bin); j++)
                    for (int i = Mathf.FloorToInt((least.x - lo.x) / Bin); i <= Mathf.FloorToInt((most.x - lo.x) / Bin); i++) (bins[j * wide + i] ??= new List<int>(12)).Add(t);
            }
        }

        public void Meet(float x, float z, float from, ref float under, ref float over, ref bool overIsTop)
        {
            if (Empty || x < lo.x || z < lo.z || x > hi.x || z > hi.z) return;
            var some = bins[Mathf.FloorToInt((z - lo.z) / Bin) * wide + Mathf.FloorToInt((x - lo.x) / Bin)];
            if (some == null) return;
            foreach (int t in some)
            {
                Vector3 a = skin.at[skin.tris[t]], b = skin.at[skin.tris[t + 1]], c = skin.at[skin.tris[t + 2]];
                float ux = b.x - a.x, uz = b.z - a.z, vx = c.x - a.x, vz = c.z - a.z, det = uz * vx - ux * vz;
                if (Mathf.Abs(det) < 1e-7f) continue;
                float px = x - a.x, pz = z - a.z, u = (pz * vx - px * vz) / det, v = (uz * px - ux * pz) / det;
                if (u < 0f || v < 0f || u + v > 1f) continue;
                float y = a.y + (b.y - a.y) * u + (c.y - a.y) * v;
                if (y <= from && det > 0f) under = Mathf.Max(under, y);
                if (y <= from || y >= over) continue;
                over = y;
                overIsTop = det > 0f;
            }
        }
    }
}
