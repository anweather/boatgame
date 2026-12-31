using System.Collections.Generic;
using UnityEngine;

// The high forest island's trees as its far shape holds them (#1762): for each standing kind the heaps its leaves gather in, in the tree's own metres, as PlantedHeaps has them for the ordinary islands' trees, and the colours its leaves and its trunk have from far off; and a tree's heaps where it stands, leaning and blown as it is. The heaps are found from the trees themselves and written by the ashore bench: `ashorelaid.dll far-heaps-forest <this file>`.
public static class ForestHeaps
{
    static readonly Dictionary<ForestTrees.Kind, PlantedHeaps.Heap[]> found = new()
    {
        [ForestTrees.Kind.Timber] = new PlantedHeaps.Heap[] { new(-5.14f, 26.84f, 0.33f, 5.42f, 6.15f, -4.84f, 24.42f, 3.85f, -4.9f, 24.49f, -3.1f, -1.72f, 23.69f, 8.86f, -5.24f, 21.29f, -7.39f, -9.31f, 20.64f, 3.84f, 2.45f, 20.81f, 6.95f), new(1.45f, 27.77f, 3.97f, 5.09f, 6.57f, 6.2f, 24.38f, 1.83f, -2.53f, 29.98f, -2.13f, 2.1f, 24.38f, 6.39f, 8.17f, 22.47f, 2.03f, 0.61f, 19.79f, 2.37f, 4.31f, 21.85f, 6.89f), new(1.22f, 27.92f, -4.08f, 4.36f, 7.24f, 3.8f, 26.15f, -3.28f, 2.95f, 20.16f, -8.76f, -9.28f, 20.33f, -4.88f, 0.38f, 20.16f, -1.8f) },
        [ForestTrees.Kind.Resin] = new PlantedHeaps.Heap[] { new(-4.48f, 15.59f, -3.07f, 5.78f, 4.2f, 2.91f, 15.47f, 0.74f, -7.08f, 13.36f, -8.06f, -4.36f, 14.96f, 3.06f, -0.93f, 10.9f, -9.08f, -9.19f, 11.22f, -0.67f, 0.42f, 10.74f, 6.77f), new(4.47f, 16.45f, -2.73f, 4.82f, 5.11f, 6.2f, 14.89f, 0.99f, 1.38f, 13.61f, -2.91f, -1.02f, 17.29f, -0.14f, 9.28f, 12.91f, -7.3f, -4.51f, 10.89f, -2.57f, 7.94f, 11.6f, 4.58f), new(0.13f, 14.7f, 5.03f, 5.32f, 3.22f, 2.36f, 15.5f, 5.03f, 8.59f, 11.16f, -6.45f, -9.81f, 12.14f, 6.9f, 2.05f, 11.96f, 10.12f) },
        [ForestTrees.Kind.Pine] = new PlantedHeaps.Heap[] { new(0.3f, 22.98f, 2.29f, 3.83f, 4.73f, 3.47f, 22.27f, -0.27f, -2.18f, 25.47f, -0.06f, -1.85f, 19.39f, 4.34f, 1.97f, 18.96f, -4.09f, -3.98f, 19.44f, 0.69f, 1f, 18.16f, 5.15f), new(-0.64f, 24.95f, -1.19f, 3.43f, 5.45f, 0.53f, 25.75f, -0.39f, -0.71f, 20.64f, -4.81f, -5.14f, 21.12f, -3.1f, 2.33f, 21.92f, 3.92f) },
        [ForestTrees.Kind.Spruce] = new PlantedHeaps.Heap[] { new(0.09f, 8.42f, 0.01f, 2.15f, 6.82f, 0.84f, 13.53f, -0.28f, 0.95f, 1.02f, -2.52f, -2.55f, 1.53f, 0.64f, 1.94f, 1.82f, 1.74f), new(-0.04f, 19.1f, 0.01f, 1.62f, 9.53f, 0.11f, 16.71f, 0.01f, -0.03f, 5.88f, -1.87f, -1.78f, 5.39f, -0.26f, -0.91f, 4.6f, 2.21f) },
        [ForestTrees.Kind.Aspen] = new PlantedHeaps.Heap[] { new(1.21f, 14.14f, 0.21f, 2.7f, 4.57f, 1.29f, 12.36f, -1.39f, -0.42f, 11.85f, -0.44f, 1.28f, 11.05f, 1.66f, 3.45f, 8.97f, -1.28f, -3.63f, 9.55f, -1.07f, 2.02f, 9.45f, 3.82f), new(-1.77f, 13.93f, -0.22f, 2.68f, 4.26f, -1.84f, 12.33f, -1.31f, -0.85f, 9.51f, -3.59f, -3.77f, 9.9f, -0.22f, -2.1f, 10.31f, 4.56f) },
    };

    public static bool Round(ForestTrees.Kind kind) => kind != ForestTrees.Kind.Spruce;

    public static int Many(ForestTrees.Kind kind) => kind is ForestTrees.Kind.Timber or ForestTrees.Kind.Resin ? 3 : 2;

    public static bool Peaked(ForestTrees.Kind kind, int heap) => !Round(kind) || heap > 0 && heap == Many(kind) - 1;

    public static Color Leaf(ForestTrees.Kind kind) => kind switch
    {
        ForestTrees.Kind.Pine => new Color(0.023f, 0.043f, 0.022f, 1f),
        ForestTrees.Kind.Spruce => new Color(0.016f, 0.035f, 0.038f, 1f),
        ForestTrees.Kind.Aspen => new Color(0.082f, 0.136f, 0.025f, 1f),
        _ => new Color(0.02f, 0.041f, 0.014f, 1f),
    };

    public static Color Bark(ForestTrees.Kind kind) => kind switch
    {
        ForestTrees.Kind.Pine => new Color(0.067f, 0.042f, 0.029f, 1f),
        ForestTrees.Kind.Aspen => new Color(0.21f, 0.21f, 0.185f, 1f),
        ForestTrees.Kind.Resin => new Color(0.046f, 0.036f, 0.025f, 1f),
        _ => new Color(0.055f, 0.055f, 0.05f, 1f),
    };

    public static PlantedHeaps.Heap[] On(ForestTrees.Tree t)
    {
        if (!found.TryGetValue(t.kind, out var own)) return null;
        var placed = ForestStood.Placed(t, Vector2.zero);
        float high = (t.tip - t.foot).magnitude / ForestStood.HeightOf(t.kind), wide = placed.MultiplyVector(Vector3.right).magnitude;
        return System.Array.ConvertAll(own, h => h.Placed(placed, wide, high));
    }
}
