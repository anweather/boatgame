// Whose each square of an island's grid beside a brook is, the ground's or its cut rock's (brief 694): where the rock under it is whole the ground has it back, and the brook lies in its own notch as everywhere; the others the rock keeps for itself, and no old hillside is drawn over them. One a street lies in or by is left to the street. Near says whether a place is the rock's or so close to it that the ground's fine skin there already lies as the wide grid does.
using System.Collections.Generic;
using UnityEngine;

public sealed class BrookSquares
{
    const float Beside = FineGround.Blend;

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
        var back = rock as IGivesBack;
        var whole = new bool[asked.Count];
        LowWork.For(0, asked.Count, k => whole[k] = back != null && back.WholeUnder(asked[k] % n, asked[k] / n));
        for (int k = 0; k < asked.Count; k++)
            if (whole[k]) given.Add((asked[k] % n, asked[k] / n));
            else rocks.Add(asked[k]);
        if (given.Count > 0) back.GiveBack(given);
    }

    Vector2 Middle(int cell) => new Vector2(cell % n + 0.5f, cell / n + 0.5f) * step - Vector2.one * half;

    int Square(float x, float z) => Mathf.FloorToInt((z + half) / step) * n + Mathf.FloorToInt((x + half) / step);

    public bool Rocks(Vector2 p) => rocks.Contains(Square(p.x, p.y));

    public bool Near(Vector2 p) => Rocks(p) || Rocks(p + new Vector2(Beside, 0f)) || Rocks(p - new Vector2(Beside, 0f)) || Rocks(p + new Vector2(0f, Beside)) || Rocks(p - new Vector2(0f, Beside));
}
