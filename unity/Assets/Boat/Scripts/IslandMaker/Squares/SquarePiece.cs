using System;
using System.Collections.Generic;
using UnityEngine;

// A square's thing as a city makes it (#1790): its recipe of kit parts, the boxes a body meets of it, and its water: still water by its middle, size and height, falling water from a lip to where it strikes, and where its lamps burn after dark. A city hands SquareLaid's things a maker of these (KitCity.squares) and says what it goes without, which is then not laid.
public sealed class SquarePiece
{
    public readonly KitRecipe recipe;
    public readonly List<(Vector3 lo, Vector3 hi)> solid = new();
    public readonly List<SquarePool> pools = new();
    public readonly List<SquareFall> falls = new();
    public readonly List<Vector3> lamps = new();
    public readonly List<SquareGoods> goods = new();

    public SquarePiece(KitRecipe recipe) => this.recipe = recipe;

    public SquarePiece Restyled(Func<string, string> look) => As(recipe.Restyled(look));

    public SquarePiece As(KitRecipe own)
    {
        var other = new SquarePiece(own);
        other.solid.AddRange(solid);
        other.pools.AddRange(pools);
        other.falls.AddRange(falls);
        other.lamps.AddRange(lamps);
        other.goods.AddRange(goods);
        return other;
    }

    public SquarePiece Solid(float x0, float y0, float z0, float x1, float y1, float z1)
    {
        solid.Add((new Vector3(x0, y0, z0), new Vector3(x1, y1, z1)));
        return this;
    }

    public SquarePiece Goods(float board, Action lay)
    {
        int solids = recipe.near.Count;
        var grown = recipe.grown.ConvertAll(g => g.triangles.Count);
        lay();
        goods.Add(new SquareGoods(board, solids, recipe.near.Count, grown, recipe.grown.ConvertAll(g => g.triangles.Count)));
        return this;
    }

    public SquarePiece Lamp(Vector3 flame)
    {
        lamps.Add(flame);
        return this;
    }

    public SquarePiece Pool(Vector3 middle, float wide, float deep, bool round = false)
    {
        pools.Add(new SquarePool(middle, wide, deep, round));
        return this;
    }

    public SquarePiece Fall(Vector3 lip, Vector3 foot, float wide)
    {
        falls.Add(new SquareFall(lip, foot, wide));
        return this;
    }
}

public readonly struct SquareGoods
{
    public readonly float board;
    public readonly int solidsFrom, solidsTo;
    public readonly List<int> grownFrom, grownTo;

    public SquareGoods(float board, int solidsFrom, int solidsTo, List<int> grownFrom, List<int> grownTo)
    {
        this.board = board;
        this.solidsFrom = solidsFrom;
        this.solidsTo = solidsTo;
        this.grownFrom = grownFrom;
        this.grownTo = grownTo;
    }

    public int GrownFrom(int skin) => skin < grownFrom.Count ? grownFrom[skin] : 0;
}

public readonly struct SquarePool
{
    public readonly Vector3 middle;
    public readonly float wide, deep;
    public readonly bool round;

    public SquarePool(Vector3 middle, float wide, float deep, bool round)
    {
        this.middle = middle;
        this.wide = wide;
        this.deep = deep;
        this.round = round;
    }
}

public readonly struct SquareFall
{
    public readonly Vector3 lip, foot;
    public readonly float wide;

    public SquareFall(Vector3 lip, Vector3 foot, float wide)
    {
        this.lip = lip;
        this.foot = foot;
        this.wide = wide;
    }
}

public delegate SquarePiece SquareMaker(in SquareThing thing);

public sealed class SquareKit
{
    public readonly SquareMaker make;
    public Func<KitRecipe, int, int, KitRecipe> dress;
    public bool rows = true;
    public string[] without = Array.Empty<string>();

    public SquareKit(SquareMaker make) => this.make = make;
}
