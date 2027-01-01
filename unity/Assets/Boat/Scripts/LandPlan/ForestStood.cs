using UnityEngine;

// How a tree of the high forest island stands (B150, out of ForestShapes for #1762): how tall and thick the shape of each kind is made, and where each of ForestTrees' trees puts that shape, as a turn, a place and a size, leaning, blown or sunk as it is. The near trees (Look/ForestShapes) and the far shape's (ForestHeaps) ask the same.
public static class ForestStood
{
    public const float TimberHeight = 30f, TimberGirth = 3.1f, ResinHeight = 18f, ResinGirth = 4.9f, PineHeight = 26f, PineGirth = 2.2f, SpruceHeight = 20f, SpruceGirth = 1.6f, AspenHeight = 15f, AspenGirth = 1.1f, SaplingHeight = 4f, BushHeight = 1.4f, FernHeight = 0.8f;

    public static float HeightOf(ForestTrees.Kind kind) => kind switch
    {
        ForestTrees.Kind.Resin => ResinHeight,
        ForestTrees.Kind.Pine => PineHeight,
        ForestTrees.Kind.Spruce => SpruceHeight,
        ForestTrees.Kind.Aspen => AspenHeight,
        ForestTrees.Kind.Bush => BushHeight,
        ForestTrees.Kind.Fern => FernHeight,
        ForestTrees.Kind.Sapling => SaplingHeight,
        _ => TimberHeight,
    };

    public static float GirthOf(ForestTrees.Kind kind) => kind switch
    {
        ForestTrees.Kind.Resin => ResinGirth,
        ForestTrees.Kind.Pine => PineGirth,
        ForestTrees.Kind.Spruce => SpruceGirth,
        ForestTrees.Kind.Aspen => AspenGirth,
        ForestTrees.Kind.Sapling => 0.3f,
        ForestTrees.Kind.Bush or ForestTrees.Kind.Fern => 1f,
        _ => TimberGirth,
    };

    public static void Stand(ForestTrees.Tree t, Vector2 centre, out Vector3 at, out Quaternion turn, out Vector3 size)
    {
        at = new Vector3(centre.x + t.foot.x, t.foot.y, centre.y + t.foot.z);
        var along = t.tip - t.foot;
        if (t.kind == ForestTrees.Kind.Windfall)
        {
            float radius = t.Across * 0.5f;
            turn = Quaternion.LookRotation(along.normalized, Vector3.up);
            size = new Vector3(radius, radius, along.magnitude);
            return;
        }
        float reference = HeightOf(t.kind), girth = GirthOf(t.kind);
        if (ForestTrees.Low(t.kind))
        {
            turn = Quaternion.FromToRotation(Vector3.up, along.normalized) * Quaternion.Euler(0f, t.turn, 0f);
            size = Vector3.one * (t.height / reference);
            if (t.blown > 0f) size.x = size.z = size.x / t.kept;
            return;
        }
        float up = t.height / reference, wide = Mathf.Lerp(1f, t.girth / girth, 0.5f) * Mathf.Sqrt(up);
        turn = Quaternion.FromToRotation(Vector3.up, along.normalized) * Quaternion.Euler(0f, t.turn, 0f);
        size = new Vector3(wide, up, wide);
    }

    public static Matrix4x4 Placed(ForestTrees.Tree t, Vector2 centre)
    {
        Stand(t, centre, out var at, out var turn, out var size);
        var along = (t.tip - t.foot).normalized;
        if (t.sunk > 0f) return WindPruned.Placed(WindPruned.Sunk(at, along, t.sunk), t.turn, along, size.x * t.broad, size.y * (t.height + t.sunk) / t.height, t.blown, t.tilt);
        return t.blown > 0f ? WindPruned.Placed(at, t.turn, along, size.x, size.y, t.blown) : Matrix4x4.TRS(at, turn, size);
    }
}
