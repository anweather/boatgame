using System;
using System.Collections.Generic;
using Chem;
using UnityEngine;

// The valley isle's cells as they are drawn (I26b): each cell packed into four bytes (burning, wet, scorched, smoke; an ash cell's scorch rising from FreshAsh to Ash over AshAfter ticks in AshSteps, its chunk looked at again each step, so burnt ground goes from black char to grey ash, X44), a chunk at a time, as many as a frame's budget allows (LookSome, I32): only the awake chunks live this tick or the last (the core's LastLive: burning, smoking, flowing, cooling, growing), those a deed touched and those still drying (every DryingEvery ticks), and of those only the ones whose bytes moved are handed on to be sent; the burning and smoking cells listed by chunk, so a few at a time near the eye can be picked for flames and smoke, and the fire's middle found; where the ground draws a cell (GroundWarp, the ground shader's warp, X33), so a flame stands where its burning shows. Wet is standing water on dry ground (more the deeper) or the damp it leaves (fading as it dries); scorched is the ash a burnt cell keeps, or burnt ground without it (grass or brush gone to dirt, less once green shoots come); the sea's, the lakes' and the rivers' own water is not wet ground.
public sealed class ValleyCellLook
{
    public const int Channels = 4, ChunkSide = Chunks.Size, ChunkBytes = Chunks.Area * Channels, DryingEvery = 6, LiveTicks = 1;
    public const int Fire = 0, Wet = 1, Scorch = 2, Smoke = 3;
    public const byte Ash = 255, Burnt = 170, Shoots = 80, Pooled = 128;
    public const int FireStep = 53, FireFrom = 96, WaterStep = 16, SmokeStep = 60;
    public const byte FreshAsh = 200;
    public const int AshAfter = 360, AshSteps = 6, AgeingEvery = AshAfter / AshSteps;

    public readonly ValleyChemistry chem;
    readonly int side;
    readonly Dictionary<int, byte[]> kept = new Dictionary<int, byte[]>();
    readonly Dictionary<int, List<int>> burning = new Dictionary<int, List<int>>(), smoking = new Dictionary<int, List<int>>();
    readonly HashSet<int> drying = new HashSet<int>(), ageing = new HashSet<int>(), pools = new HashSet<int>();
    readonly Dictionary<int, int[]> scorchedSince = new Dictionary<int, int[]>();
    readonly SortedSet<int> marked = new SortedSet<int>();
    readonly List<(int cx, int cy)> changed = new List<(int cx, int cy)>();
    readonly byte[] scratch = new byte[ChunkBytes];
    readonly List<int> burningScratch = new List<int>(), smokingScratch = new List<int>();
    readonly string ash, smoke;
    int driedAt, agedAt;

    public ValleyCellLook(ValleyChemistry chem)
    {
        this.chem = chem ?? throw new ArgumentNullException(nameof(chem));
        side = chem.cells.W / Chunks.Size;
        ash = chem.world.Rules.Sim.Fire.Ash;
        smoke = chem.world.Rules.Sim.Fire.Smoke;
    }

    public int BurningCount { get; private set; }

    public int SmokingCount { get; private set; }

    public int Kept => kept.Count;

    int Key(int cx, int cy) => cy * side + cx;

    public byte[] BytesOf(int cx, int cy) => kept.TryGetValue(Key(cx, cy), out var b) ? b : null;

    public byte At(int x, int y, int channel)
    {
        var b = BytesOf(Chunks.ChunkOf(x), Chunks.ChunkOf(y));
        return b == null ? (byte)0 : b[((Chunks.LocalOf(y) << Chunks.Shift) + Chunks.LocalOf(x)) * Channels + channel];
    }

    public int Marked => marked.Count;

    public bool Quiet => marked.Count == 0 && !AnyAwake(burning.Keys) && !AnyAwake(smoking.Keys) && !AnyAwake(drying) && !AnyAwake(ageing) && !AnyAwake(pools);

    bool AnyAwake(IEnumerable<int> chunks)
    {
        foreach (int k in chunks)
            if (chem.world.IsActive(k % side, k / side)) return true;
        return false;
    }

    static readonly Func<bool> Never = () => false;

    public void Ticked()
    {
        var w = chem.world;
        foreach (var (cx, cy) in w.ActiveChunks)
            if (w.Tick - w.LastLive(cx, cy) <= LiveTicks) marked.Add(Key(cx, cy));
        foreach (var (cx, cy) in chem.Touched) marked.Add(Key(cx, cy));
        chem.Looked();
        if (drying.Count > 0 && w.Tick - driedAt >= DryingEvery)
        {
            driedAt = w.Tick;
            foreach (int k in drying) marked.Add(k);
        }
        if (ageing.Count > 0 && w.Tick - agedAt >= AgeingEvery)
        {
            agedAt = w.Tick;
            foreach (int k in ageing) marked.Add(k);
        }
    }

    public static byte Aged(int ticks) => (byte)(FreshAsh + (Ash - FreshAsh) * Math.Min(AshSteps, Math.Max(0, ticks) * AshSteps / AshAfter) / AshSteps);

    bool Age(int k, int tick)
    {
        scorchedSince.TryGetValue(k, out var since);
        bool young = false;
        for (int i = 0; i < Chunks.Area; i++)
        {
            int at = i * Channels;
            if (scratch[at + Scorch] == Ash && scratch[at + Fire] == 0)
            {
                if (since == null) scorchedSince[k] = since = new int[Chunks.Area];
                if (since[i] == 0) since[i] = tick + 1;
                int age = tick + 1 - since[i];
                scratch[at + Scorch] = Aged(age);
                young |= age < AshAfter;
            }
            else if (since != null) since[i] = 0;
        }
        return young;
    }

    public IReadOnlyList<(int cx, int cy)> LookSome(Func<bool> over)
    {
        changed.Clear();
        var w = chem.world;
        while (marked.Count > 0)
        {
            int k = marked.Min;
            marked.Remove(k);
            int cx = k % side, cy = k / side;
            if (!w.IsActive(cx, cy)) continue;
            if (Pack(cx, cy)) changed.Add((cx, cy));
            if (over()) break;
        }
        return changed;
    }

    public IReadOnlyList<(int cx, int cy)> Look()
    {
        Ticked();
        return LookSome(Never);
    }

    bool Pack(int cx, int cy)
    {
        var w = chem.world;
        int tick = w.Tick, damp = w.Rules.Sim.DampTicks, k = Key(cx, cy);
        var cells = w.ChunkCells(cx, cy);
        bool wet = false, pooled = false;
        burningScratch.Clear();
        smokingScratch.Clear();
        int x0 = cx << Chunks.Shift, y0 = cy << Chunks.Shift;
        for (int i = 0; i < Chunks.Area; i++)
        {
            var c = cells[i];
            int x = x0 + (i & Chunks.Mask), y = y0 + (i >> Chunks.Shift);
            var made = ValleyCells.Of(chem.cells.ground.LookOf(x, y));
            wet |= Pack(c, made, tick, damp, ash, smoke, scratch, i * Channels);
            pooled |= made.water == 0 && c.Water > 0;
            if (c.Fire > 0) burningScratch.Add(i);
            if (c.Gas == smoke && c.GasAmt > 0) smokingScratch.Add(i);
        }
        if (wet) drying.Add(k);
        else drying.Remove(k);
        if (pooled) pools.Add(k);
        else pools.Remove(k);
        if (Age(k, tick)) ageing.Add(k);
        else ageing.Remove(k);
        BurningCount += Keep(burning, k, burningScratch);
        SmokingCount += Keep(smoking, k, smokingScratch);
        if (!kept.TryGetValue(k, out var was))
        {
            if (Blank(scratch)) return false;
            kept[k] = was = new byte[ChunkBytes];
        }
        else if (scratch.AsSpan().SequenceEqual(was)) return false;
        Buffer.BlockCopy(scratch, 0, was, 0, ChunkBytes);
        return true;
    }

    static bool Blank(byte[] b)
    {
        foreach (byte v in b)
            if (v != 0) return false;
        return true;
    }

    static int Keep(Dictionary<int, List<int>> by, int k, List<int> now)
    {
        int had = by.TryGetValue(k, out var list) ? list.Count : 0;
        if (now.Count == 0)
        {
            by.Remove(k);
            return -had;
        }
        if (list == null) by[k] = list = new List<int>(now.Count);
        list.Clear();
        list.AddRange(now);
        return now.Count - had;
    }

    public static bool Pack(Cell c, ValleyCells.Ground made, int tick, int dampTicks, string ash, string smoke, byte[] into, int at)
    {
        into[at + Fire] = c.Fire > 0 ? (byte)Math.Min(255, FireFrom + FireStep * c.Fire) : (byte)0;
        bool damp = false;
        byte wet = 0;
        if (made.water == 0)
        {
            if (c.Water > 0 && !c.Frozen) wet = (byte)Math.Min(255, Pooled + WaterStep * c.Water);
            else if (tick < c.DampUntil)
            {
                damp = true;
                wet = (byte)(1 + 126L * Math.Min(c.DampUntil - tick, dampTicks) / Math.Max(1, dampTicks));
            }
        }
        into[at + Wet] = wet;
        byte scorch = 0;
        if (c.Cover != null && c.Cover == ash) scorch = Ash;
        else if (BurntAway(c.T, made.terrain)) scorch = c.T == "sprouts" ? Shoots : Burnt;
        into[at + Scorch] = scorch;
        into[at + Smoke] = c.Gas == smoke && c.GasAmt > 0 ? (byte)Math.Min(255, SmokeStep * c.GasAmt) : (byte)0;
        return damp;
    }

    public static bool BurntAway(string now, string made) => now != made && ValleyCells.Burns(made) && !(ValleyCells.IsGrass(now) && ValleyCells.IsGrass(made));

    public (int x, int y) CellOf(int k, int i) => ((k % side << Chunks.Shift) + (i & Chunks.Mask), (k / side << Chunks.Shift) + (i >> Chunks.Shift));

    public Vector2 Middle()
    {
        double sx = 0, sy = 0;
        int n = 0;
        foreach (var pair in burning)
            foreach (int i in pair.Value)
            {
                var (x, y) = CellOf(pair.Key, i);
                sx += x;
                sy += y;
                n++;
            }
        if (n == 0) return Vector2.zero;
        return chem.MetresOf((int)Math.Round(sx / n), (int)Math.Round(sy / n));
    }

    static float Fract(float x) => x - Mathf.Floor(x);

    static float WarpHash(float x, float y)
    {
        x = Fract(x * 0.1031f);
        y = Fract(y * 0.1030f);
        float d = x * (y + 33.33f) + y * (x + 33.33f);
        x += d;
        y += d;
        return Fract((x + y) * y);
    }

    static float WarpNoise(float x, float y)
    {
        float ix = Mathf.Floor(x), iy = Mathf.Floor(y), fx = x - ix, fy = y - iy;
        float ux = fx * fx * (3f - 2f * fx), uy = fy * fy * (3f - 2f * fy);
        return Mathf.Lerp(Mathf.Lerp(WarpHash(ix, iy), WarpHash(ix + 1f, iy), ux), Mathf.Lerp(WarpHash(ix, iy + 1f), WarpHash(ix + 1f, iy + 1f), ux), uy);
    }

    public static Vector2 GroundWarp(Vector2 p) =>
        new Vector2(WarpNoise(p.x * 0.085f + 5.3f, p.y * 0.085f + 5.3f) - 0.5f, WarpNoise(p.x * 0.085f + 31.7f, p.y * 0.085f + 31.7f) - 0.5f) * 7f
        + new Vector2(WarpNoise(p.x * 0.31f, p.y * 0.31f) - 0.5f, WarpNoise(p.x * 0.31f + 17.3f, p.y * 0.31f + 17.3f) - 0.5f) * 2.2f
        + new Vector2(WarpNoise(p.x * 1.7f + 4.1f, p.y * 1.7f + 4.1f) - 0.5f, WarpNoise(p.x * 1.7f - 9.2f, p.y * 1.7f - 9.2f) - 0.5f) * 0.7f;

    public static Vector2 DrawnAt(Vector2 cell)
    {
        var at = cell;
        for (int k = 0; k < 5; k++) at += (cell - GroundWarp(at) - at) * 0.7f;
        return at;
    }

    public int PickBurning(Vector2 eye, float within, int most, int turn, List<(int x, int y)> into) => Pick(burning, BurningCount, eye, within, most, turn, into);

    public int PickSmoking(Vector2 eye, float within, int most, int turn, List<(int x, int y)> into) => Pick(smoking, SmokingCount, eye, within, most, turn, into);

    public static int Stride(int near, int most) => Math.Max(1, (near + most - 1) / Math.Max(1, most));

    public int PickEdge(Vector2 eye, float within, int most, int turn, List<(int x, int y)> into) => Pick(burning, BurningCount, eye, within, most, turn, into, OnEdge);

    public bool OnEdge(int x, int y) => Unburnt(x, y) != (0, 0);

    public (int dx, int dy) Unburnt(int x, int y)
    {
        int dx = 0, dy = 0;
        if (Open(x + 1, y)) dx++;
        if (Open(x - 1, y)) dx--;
        if (Open(x, y + 1)) dy++;
        if (Open(x, y - 1)) dy--;
        if (dx == 0 && dy == 0 && (Open(x + 1, y) || Open(x, y + 1))) dx = 1;
        return (dx, dy);
    }

    bool Open(int x, int y) => At(x, y, Fire) == 0 && At(x, y, Scorch) == 0;

    int Pick(Dictionary<int, List<int>> by, int count, Vector2 eye, float within, int most, int turn, List<(int x, int y)> into, Func<int, int, bool> keep = null)
    {
        into.Clear();
        if (count == 0 || most <= 0) return 0;
        var (ex, ey) = chem.CellOf(eye);
        int reach = Mathf.CeilToInt(within / chem.CellMetres), chunkReach = reach / Chunks.Size + 1;
        int ecx = Chunks.ChunkOf(ex), ecy = Chunks.ChunkOf(ey);
        long r2 = (long)reach * reach;
        int near = 0;
        foreach (var pair in by)
        {
            int cx = pair.Key % side, cy = pair.Key / side;
            if (Math.Abs(cx - ecx) > chunkReach || Math.Abs(cy - ecy) > chunkReach) continue;
            foreach (int i in pair.Value)
            {
                var (x, y) = CellOf(pair.Key, i);
                long dx = x - ex, dy = y - ey;
                if (dx * dx + dy * dy <= r2 && (keep == null || keep(x, y))) near++;
            }
        }
        if (near == 0) return 0;
        int stride = Stride(near, most), seen = 0, from = turn % stride;
        foreach (var pair in by)
        {
            int cx = pair.Key % side, cy = pair.Key / side;
            if (Math.Abs(cx - ecx) > chunkReach || Math.Abs(cy - ecy) > chunkReach) continue;
            foreach (int i in pair.Value)
            {
                var (x, y) = CellOf(pair.Key, i);
                long dx = x - ex, dy = y - ey;
                if (dx * dx + dy * dy > r2) continue;
                if (keep != null && !keep(x, y)) continue;
                if (seen++ % stride != from) continue;
                into.Add((x, y));
                if (into.Count >= most) return near;
            }
        }
        return near;
    }

    public Vector3 Ground(int x, int y)
    {
        var at = chem.MetresOf(x, y);
        return new Vector3(at.x, Mathf.Max(0f, chem.cells.ground.HeightOf(x, y)), at.y);
    }

    public Vector3 Drawn(int x, int y)
    {
        var at = DrawnAt(chem.MetresOf(x, y));
        var (cx, cy) = chem.CellOf(at);
        cx = Mathf.Clamp(cx, 0, chem.cells.W - 1);
        cy = Mathf.Clamp(cy, 0, chem.cells.H - 1);
        return new Vector3(at.x, Mathf.Max(0f, chem.cells.ground.HeightOf(cx, cy)), at.y);
    }
}
