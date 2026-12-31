using System.Collections.Generic;
using UnityEngine;

// Where the leaves of each tall tree gather, as its crown from far off holds them (PlantedCrowns): for each kind and shape its heaps of leaves in the tree's own metres, the largest first, each the middle of its top, how far out it reaches and how deep it is. Found from the plants themselves and written by the ashore bench: `ashorelaid.dll far-heaps <this file>`.
public static class PlantedHeaps
{
    public readonly struct Heap
    {
        public readonly Vector3 top;
        public readonly float half, deep;

        public Heap(float x, float y, float z, float half, float deep) : this(new Vector3(x, y, z), half, deep) { }

        public Heap(Vector3 top, float half, float deep) => (this.top, this.half, this.deep) = (top, half, deep);
    }

    static readonly Dictionary<(IslandPlant, int), Heap[]> found = new()
    {
        [(IslandPlant.Oak, 0)] = new Heap[] { new(2.99f, 8.33f, -0.37f, 2.46f, 4.03f), new(-0.41f, 7.91f, 2.3f, 2.6f, 3.16f), new(-0.87f, 8.18f, -1.49f, 2.58f, 3.07f) },
        [(IslandPlant.Oak, 1)] = new Heap[] { new(2.22f, 7.59f, 1.9f, 3.02f, 3.2f), new(1.4f, 7.84f, -2.29f, 2.8f, 3.56f), new(-1.68f, 8.39f, 0.83f, 2.6f, 3.62f) },
        [(IslandPlant.Oak, 2)] = new Heap[] { new(-1.67f, 8.17f, -0.38f, 2.59f, 3.78f), new(2.53f, 8.18f, -0.45f, 2.41f, 2.85f), new(0.82f, 7.33f, 3.29f, 2.18f, 2.15f) },
        [(IslandPlant.UmbrellaThorn, 0)] = new Heap[] { new(0.65f, 4.84f, 0.87f, 1.78f, 0.88f), new(-0.55f, 4.86f, -0.65f, 1.6f, 0.85f) },
        [(IslandPlant.UmbrellaThorn, 1)] = new Heap[] { new(-0.8f, 5.05f, -0.38f, 2.34f, 1.11f), new(1.34f, 4.95f, 0.68f, 2.08f, 1.02f) },
        [(IslandPlant.RedPine, 0)] = new Heap[] { new(2.57f, 10.8f, 0.35f, 3.48f, 3.58f), new(-0.08f, 12.8f, -0.32f, 2.61f, 3.96f) },
        [(IslandPlant.RedPine, 1)] = new Heap[] { new(0.46f, 10.96f, 0.44f, 2.69f, 4.57f), new(-2.31f, 10.47f, -1.35f, 2.54f, 3.55f) },
        [(IslandPlant.RedPine, 2)] = new Heap[] { new(0.41f, 11.15f, -0.13f, 3.73f, 2.94f), new(0.42f, 14.12f, -0.49f, 2.71f, 2.79f) },
        [(IslandPlant.Birch, 0)] = new Heap[] { new(-0.04f, 7.98f, 0.05f, 1.55f, 4.8f) },
        [(IslandPlant.Birch, 1)] = new Heap[] { new(0.28f, 6.7f, -0.01f, 1.6f, 3.82f) },
        [(IslandPlant.Birch, 2)] = new Heap[] { new(0.5f, 8.9f, 0.01f, 1.62f, 4.92f) },
        [(IslandPlant.ButtressTree, 0)] = new Heap[] { new(2.48f, 17.16f, -2.25f, 3.34f, 9.68f), new(-3.01f, 17.94f, -0.81f, 3.24f, 5.13f), new(1.09f, 18.03f, 2.24f, 2.97f, 5.49f) },
        [(IslandPlant.ButtressTree, 1)] = new Heap[] { new(0.4f, 15.2f, 3.1f, 3.31f, 3.58f), new(-2.37f, 15.18f, -0.94f, 2.99f, 4.07f), new(2.41f, 14.9f, -1.66f, 3.23f, 3.22f) },
        [(IslandPlant.ButtressTree, 2)] = new Heap[] { new(-1.4f, 19.16f, -1.58f, 3.61f, 8.14f), new(0.46f, 20.55f, 3.63f, 3.34f, 6.36f), new(2.87f, 21.11f, -0.95f, 3.66f, 3.99f) },
        [(IslandPlant.BrowsedTree, 0)] = new Heap[] { new(0.3f, 28.67f, 2.92f, 3.48f, 4.59f), new(-2.68f, 28.58f, -1f, 3.36f, 4.06f), new(2.21f, 28.11f, -2.76f, 3.65f, 2.97f) },
        [(IslandPlant.BrowsedTree, 1)] = new Heap[] { new(-2.03f, 26.53f, 2.32f, 3.68f, 4.41f), new(3.52f, 26.64f, -0.12f, 3.57f, 4.14f), new(-1f, 26.41f, -3.27f, 3.32f, 4.28f) },
        [(IslandPlant.StiltTree, 0)] = new Heap[] { new(0.64f, 5.41f, -0.07f, 1.7f, 2.15f), new(-1.29f, 5.16f, -0.28f, 1.74f, 2.03f) },
        [(IslandPlant.StiltTree, 1)] = new Heap[] { new(-0.77f, 5.35f, 0.53f, 1.97f, 1.58f), new(0.72f, 4.85f, -1.2f, 1.82f, 1.64f) },
        [(IslandPlant.Ohia, 0)] = new Heap[] { new(0.84f, 7.92f, -1.36f, 1.82f, 2.46f), new(0.85f, 7.49f, 1.95f, 1.95f, 2.13f), new(-1.28f, 8.09f, 0.35f, 1.52f, 2.59f) },
        [(IslandPlant.Ohia, 1)] = new Heap[] { new(1.92f, 5.69f, 0.28f, 1.56f, 1.71f), new(-0.29f, 6.13f, -1.32f, 1.43f, 1.9f), new(-0.2f, 6.24f, 0.93f, 1.43f, 1.51f) },
        [(IslandPlant.Ohia, 2)] = new Heap[] { new(1.72f, 8.51f, -1.7f, 2.24f, 2.73f), new(-1.6f, 9.24f, -0.04f, 2.17f, 2.87f), new(1.69f, 9.1f, 1.52f, 1.88f, 2.58f) },
        [(IslandPlant.Alder, 0)] = new Heap[] { new(0.11f, 5.69f, 0.08f, 2.08f, 3.97f), new(0.02f, 10.56f, -0.07f, 1.66f, 4.37f) },
        [(IslandPlant.Alder, 1)] = new Heap[] { new(0.07f, 8.58f, 0.15f, 1.89f, 3.84f), new(0.06f, 4.34f, -0f, 2.02f, 2.99f) },
        [(IslandPlant.Alder, 2)] = new Heap[] { new(-0.01f, 6.12f, 0.05f, 2.05f, 4.2f), new(0.17f, 11.92f, -0.02f, 1.79f, 5.39f) },
        [(IslandPlant.Willow, 0)] = new Heap[] { new(2.64f, 7.02f, -1.08f, 2.52f, 3.67f), new(0.67f, 7.61f, 1.67f, 2.37f, 3.7f), new(-1.7f, 5.99f, -0.91f, 2.53f, 2.84f) },
        [(IslandPlant.Willow, 1)] = new Heap[] { new(2.31f, 7.72f, 1.13f, 2.36f, 4.2f), new(1.63f, 6.22f, -2.1f, 2.65f, 3.06f), new(-1.08f, 6.38f, 0.92f, 2.56f, 3.23f) },
        [(IslandPlant.Willow, 2)] = new Heap[] { new(3.62f, 7.73f, -0.84f, 2.79f, 3.85f), new(1.85f, 7.41f, 2.01f, 2.64f, 4.23f), new(-0.63f, 6.54f, -0.85f, 2.48f, 3.45f) },
        [(IslandPlant.Ash, 0)] = new Heap[] { new(2.99f, 8.33f, -0.37f, 2.46f, 4.03f), new(-0.41f, 7.91f, 2.3f, 2.6f, 3.16f), new(-0.87f, 8.18f, -1.49f, 2.58f, 3.07f) },
        [(IslandPlant.Ash, 1)] = new Heap[] { new(2.22f, 7.59f, 1.9f, 3.02f, 3.2f), new(1.4f, 7.84f, -2.29f, 2.8f, 3.56f), new(-1.68f, 8.39f, 0.83f, 2.6f, 3.62f) },
        [(IslandPlant.Ash, 2)] = new Heap[] { new(-1.67f, 8.17f, -0.38f, 2.59f, 3.78f), new(2.53f, 8.18f, -0.45f, 2.41f, 2.85f), new(0.82f, 7.33f, 3.29f, 2.18f, 2.15f) },
        [(IslandPlant.OldThicket, 0)] = new Heap[] { new(0.44f, 4.86f, 2.44f, 1.93f, 1.9f), new(0.9f, 4.81f, -0.76f, 1.8f, 1.68f), new(-1.34f, 4.97f, 0.52f, 1.73f, 1.78f) },
        [(IslandPlant.OldThicket, 1)] = new Heap[] { new(1.6f, 4.21f, 1.18f, 1.93f, 1.53f), new(-0.37f, 4.12f, -1.14f, 1.88f, 1.57f), new(-1f, 4.17f, 1.87f, 1.86f, 1.31f) },
    };

    public static Heap[] Of(IslandPlant kind, int shape) => found.TryGetValue((kind, shape), out var heaps) ? heaps : null;
}
