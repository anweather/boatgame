using System;
using System.Collections.Generic;
using UnityEngine;

// The heights of ground that does not change, for those who ask every frame (a great city's people): each node of the fine ground's grid (Step, FineGround's own) is worked out once, the first time somebody comes by, and between nodes the ground is read as it is drawn.
public sealed class HeightsKept
{
    public const float Step = 0.5f;
    readonly Func<Vector2, float> truth;
    readonly Dictionary<long, float> nodes = new();

    public int Asked => nodes.Count;

    public HeightsKept(Func<Vector2, float> truth) => this.truth = truth;

    public float At(Vector2 p)
    {
        float x = p.x / Step, y = p.y / Step;
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        float u = x - i, v = y - j, along = Node(i + 1, j), aside = Node(i, j + 1);
        if (u + v <= 1f)
        {
            float near = Node(i, j);
            return near + u * (along - near) + v * (aside - near);
        }
        float far = Node(i + 1, j + 1);
        return far + (1f - u) * (aside - far) + (1f - v) * (along - far);
    }

    float Node(int i, int j)
    {
        long key = ((long)i << 32) | (uint)j;
        if (!nodes.TryGetValue(key, out float height)) nodes[key] = height = truth(new Vector2(i, j) * Step);
        return height;
    }
}
