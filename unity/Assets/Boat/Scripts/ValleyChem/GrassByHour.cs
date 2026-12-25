using System;
using System.Collections.Generic;
using Chem;
using CellWorld = Chem.World;

// The valley isle's awake grass kept to its hour (#1621): when the isle's one number for the grass's water moves (ValleyCells.HourWetness), each awake chunk's unburnt grass is made dry, plain or lush again, a chunk a tick in turn round the isle, so none waits on the others; a chunk waking is made for its hour before it is switched on, unless it is unpacked fresh from the source with nothing changed in it, which makes it so. Burning cells keep their kind until they are out; burnt ground is left alone, and grass grown back takes its place's kind.
public sealed class GrassByHour
{
    const int Unknown = int.MinValue;

    readonly CellWorld world;
    readonly ValleyCells cells;
    readonly int across;
    readonly int[] madeFor;
    readonly List<(int cx, int cy)> again = new List<(int cx, int cy)>();
    int againAt, turn;

    public GrassByHour(CellWorld world, ValleyCells cells)
    {
        this.world = world ?? throw new ArgumentNullException(nameof(world));
        this.cells = cells ?? throw new ArgumentNullException(nameof(cells));
        across = Chunks.ChunkOf(cells.W - 1) + 1;
        madeFor = new int[across * (Chunks.ChunkOf(cells.H - 1) + 1)];
        Array.Fill(madeFor, Unknown);
    }

    public int Waiting => again.Count - againAt;

    public int Remade { get; private set; }

    int Key(int cx, int cy) => cy * across + cx;

    public void Clear()
    {
        again.Clear();
        againAt = 0;
    }

    public void NextInTurn()
    {
        int first = -1, next = -1;
        foreach (var (cx, cy) in world.ActiveChunks)
        {
            int k = Key(cx, cy);
            if (madeFor[k] == cells.HourWetness) continue;
            if (first < 0) first = k;
            if (k < turn) continue;
            next = k;
            break;
        }
        if (first < 0) return;
        if (next < 0) next = first;
        turn = next + 1;
        again.Add((next % across, next / across));
    }

    public void Waking(int cx, int cy)
    {
        if (world.IsPacked(cx, cy) && world.PackedOf(cx, cy).Count == 0) madeFor[Key(cx, cy)] = cells.HourWetness;
        else again.Add((cx, cy));
    }

    public void MakeOne()
    {
        var (cx, cy) = again[againAt++];
        var all = world.ChunkCells(cx, cy);
        int x0 = cx << Chunks.Shift, y0 = cy << Chunks.Shift;
        for (int i = 0; i < all.Length; i++)
        {
            var c = all[i];
            if (c.Fire > 0 || !ValleyCells.IsGrass(c.T)) continue;
            int x = x0 + (i & Chunks.Mask), y = y0 + (i >> Chunks.Shift);
            c.T = cells.GrassAt(cells.ground.LookOf(x, y), x, y);
        }
        madeFor[Key(cx, cy)] = cells.HourWetness;
        Remade++;
    }
}
