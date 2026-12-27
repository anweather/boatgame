using UnityEngine;

// How big the things of a square are and how much room each wants (#1790), by the body that uses them: a counter wants a buyer's standing room before it, a bench a pair of knees, a fountain a way round.
public static class SquareSizes
{
    public static Vector2 Of(string kind) => kind switch
    {
        SquareKind.Fountain => new Vector2(5.6f, 5.6f),
        SquareKind.WallFountain => new Vector2(2.2f, 1.5f),
        SquareKind.Kiosk => new Vector2(3f, 2.6f),
        SquareKind.ClothStall => new Vector2(2.8f, 1.9f),
        SquareKind.TreeBench => new Vector2(3.4f, 3.4f),
        SquareKind.WallBench => new Vector2(1.9f, 0.6f),
        SquareKind.Tree => new Vector2(1.9f, 1.9f),
        SquareKind.Trough => new Vector2(2.2f, 0.8f),
        SquareKind.Notices => new Vector2(1.3f, 0.5f),
        SquareKind.Lamp => new Vector2(0.8f, 0.6f),
        SquareKind.Hall => new Vector2(12f, 8f),
        SquareKind.GoodsBeside => new Vector2(1.5f, 1.3f),
        SquareKind.Pen => new Vector2(3.6f, 2.8f),
        SquareKind.Table => new Vector2(1.5f, 2.1f),
        SquareKind.HandCart => new Vector2(1.5f, 2.7f),
        _ => new Vector2(1f, 1f),
    };

    public static float Before(string kind) => kind switch
    {
        SquareKind.Kiosk or SquareKind.ClothStall => 1.3f,
        SquareKind.WallFountain or SquareKind.Notices or SquareKind.WallBench or SquareKind.Trough => 0.9f,
        _ => 0f,
    };

    public static float Round(string kind) => kind switch
    {
        SquareKind.Fountain => 1.4f,
        SquareKind.TreeBench or SquareKind.Hall => 1f,
        SquareKind.Kiosk => 0.9f,
        SquareKind.Pen => 0.9f,
        SquareKind.GoodsBeside or SquareKind.GardenWall => 0.15f,
        SquareKind.ClothStall => 0.25f,
        _ => 0.5f,
    };
}
