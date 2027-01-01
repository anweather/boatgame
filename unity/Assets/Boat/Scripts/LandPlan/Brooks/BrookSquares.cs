// Whose each square of an island's grid beside a brook is, the ground's or its cut rock's (brief 694): where the rock keeps about the old height and its edges are whole (IGivesBack) the ground has it back, and the brook lies in its own notch as everywhere; the others the rock keeps for itself, and no old hillside is drawn over them. One a street lies in or by is left to the street.
using System.Collections.Generic;
using UnityEngine;

public sealed class BrookSquares
{
    const float Hidden = 1f;

    public readonly HashSet<int> rocks = new();
    public readonly List<(int i, int j)> given = new();
    readonly int n;
    readonly float step, half;

    public BrookSquares(BrookGround ground, IBrokenRock rock, int n, float step, float half)
    {
        (this.n, this.step, this.half) = (n, step, half);
        var asked = new List<int>();
        foreach (int cell in FineGround.Squares(ground.Beside(Vector2.zero), n, step, half, Vector2.zero))
            if (rock.Hole(cell % n, cell / n) && !ground.StreetWithin(Middle(cell), step * 0.70711f + FineGround.Blend)) asked.Add(cell);
        asked.Sort();
        foreach (int cell in asked) rocks.Add(cell);
        if (rock is not IGivesBack back) return;
        var close = new bool[asked.Count];
        LowWork.For(0, asked.Count, k => close[k] = back.About(asked[k] % n, asked[k] / n, Hidden));
        var may = new HashSet<int>();
        for (int k = 0; k < asked.Count; k++)
            if (close[k]) may.Add(asked[k]);
        while (Parted(may, rock, back) is { Count: > 0 } parted)
            foreach (int cell in parted) may.Remove(cell);
        foreach (int cell in asked)
        {
            if (!may.Contains(cell)) continue;
            given.Add((cell % n, cell / n));
            rocks.Remove(cell);
        }
        if (given.Count > 0) back.GiveBack(given);
    }

    readonly Dictionary<(int cell, int side), bool> whole = new();
    static readonly (int x, int z)[] sides = { (1, 0), (-1, 0), (0, 1), (0, -1) };

    List<int> Parted(HashSet<int> may, IBrokenRock rock, IGivesBack back)
    {
        var asks = new List<(int cell, int side)>();
        foreach (int cell in may)
            for (int s = 0; s < sides.Length; s++)
            {
                int i = cell % n + sides[s].x, j = cell / n + sides[s].z;
                if (rock.Hole(i, j) && !may.Contains(j * n + i)) asks.Add((cell, s));
            }
        var fresh = asks.FindAll(a => !whole.ContainsKey(a));
        var said = new bool[fresh.Count];
        LowWork.For(0, fresh.Count, k =>
        {
            var (x, z) = sides[fresh[k].side];
            var middle = Middle(fresh[k].cell) + new Vector2(x, z) * (step * 0.5f);
            var along = new Vector2(z, x) * (step * 0.5f);
            said[k] = back.WholeAlong(middle - along, middle + along);
        });
        for (int k = 0; k < fresh.Count; k++) whole[fresh[k]] = said[k];
        return asks.FindAll(a => !whole[a]).ConvertAll(a => a.cell);
    }

    Vector2 Middle(int cell) => new Vector2(cell % n + 0.5f, cell / n + 0.5f) * step - Vector2.one * half;

    int Square(float x, float z) => Mathf.FloorToInt((z + half) / step) * n + Mathf.FloorToInt((x + half) / step);

    public bool Rocks(Vector2 p) => rocks.Contains(Square(p.x, p.y));
}
