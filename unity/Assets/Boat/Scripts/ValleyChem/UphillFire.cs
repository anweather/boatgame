using System;
using System.Collections.Generic;
using Chem;
using CellWorld = Chem.World;

// The valley isle's fire running uphill (#1621, from experiment #1426): before each tick, every grass or brush cell above a burning one beside it is owed an uphill share in thousandths, Push times its rise over its run, times how readily it catches against plain grass (dry grass 1.43, lush 0.63, less while damp); at a thousand it is lit. Counted, so no chance is drawn (D23), and nothing slows a fire going down. Begin lists the chunks with something live in them; Climb then reads ChunksAPart of them a part and, when all are read, lights the cells owed a thousand LitAPart a part, so nothing lit this tick counts as burning in it and the parts are the whole. A cell that burns forgets what it was owed.
public sealed class UphillFire
{
    public const int Push = 990, Thousand = 1000, ChunksAPart = 4, LitAPart = 128;

    readonly CellWorld world;
    readonly ValleyCells cells;
    readonly float perCell;
    readonly double plainCatch;
    readonly List<(int cx, int cy)> chunks = new List<(int cx, int cy)>();
    readonly Dictionary<int, int> owed = new Dictionary<int, int>();
    readonly List<int> ready = new List<int>();
    int chunkAt, readyAt;

    static readonly int[] Dx = { 0, 1, 0, -1 }, Dy = { -1, 0, 1, 0 };

    public UphillFire(CellWorld world, ValleyCells cells)
    {
        this.world = world ?? throw new ArgumentNullException(nameof(world));
        this.cells = cells ?? throw new ArgumentNullException(nameof(cells));
        perCell = 1f / cells.ground.cell;
        plainCatch = world.Rules.Terrain[ValleyCells.Grass].Flammability;
    }

    public int Lit { get; private set; }

    public int Owing => owed.Count;

    public bool Climbing => chunkAt < chunks.Count || readyAt < ready.Count;

    public static int Share(double rise, double catches) => rise <= 0 || catches <= 0 ? 0 : (int)Math.Round(Math.Min(Thousand, Math.Round(Push * rise)) * catches);

    public void Begin()
    {
        chunks.Clear();
        ready.Clear();
        chunkAt = readyAt = 0;
        foreach (var (cx, cy) in world.ActiveChunks)
            if (!world.IsSettled(cx, cy)) chunks.Add((cx, cy));
    }

    public void Climb()
    {
        if (chunkAt < chunks.Count)
        {
            for (int k = 0; k < ChunksAPart && chunkAt < chunks.Count; k++) Read(chunks[chunkAt++]);
            return;
        }
        for (int k = 0; k < LitAPart && readyAt < ready.Count; k++) Light(ready[readyAt++]);
    }

    void Read((int cx, int cy) chunk)
    {
        var all = world.ChunkCells(chunk.cx, chunk.cy);
        int x0 = chunk.cx << Chunks.Shift, y0 = chunk.cy << Chunks.Shift;
        for (int i = 0; i < all.Length; i++)
            if (all[i].Fire > 0) Owe(x0 + (i & Chunks.Mask), y0 + (i >> Chunks.Shift));
    }

    void Owe(int x, int y)
    {
        owed.Remove(y * cells.W + x);
        float height = cells.ground.HeightOf(x, y);
        for (int d = 0; d < 4; d++)
        {
            int nx = x + Dx[d], ny = y + Dy[d];
            if (nx < 0 || ny < 0 || nx >= cells.W || ny >= cells.H) continue;
            float rise = (cells.ground.HeightOf(nx, ny) - height) * perCell;
            if (rise <= 0f || !world.IsActiveAt(nx, ny)) continue;
            var above = world.At(nx, ny);
            if (above.Fire > 0 || !ValleyCells.Burns(above.T)) continue;
            int share = Share(rise, world.Flammability(above) * Dryness(above) / plainCatch);
            if (share <= 0) continue;
            int key = ny * cells.W + nx;
            owed.TryGetValue(key, out int had);
            owed[key] = had + share;
            if (had < Thousand && had + share >= Thousand) ready.Add(key);
        }
    }

    double Dryness(Cell c) => world.Tick < c.DampUntil ? 1.0 - world.Rules.Terrain[c.T].Dampens : 1.0;

    void Light(int key)
    {
        int x = key % cells.W, y = key / cells.W;
        owed.Remove(key);
        world.Apply(x, y, ValleyChemistry.Fire, 1, -1, false);
        if (world.IsActiveAt(x, y) && world.At(x, y).Fire > 0) Lit++;
    }
}
