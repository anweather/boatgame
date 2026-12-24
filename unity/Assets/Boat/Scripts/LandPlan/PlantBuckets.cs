using System.Collections.Generic;
using UnityEngine;

// Things on an island kept by the squares of 4 m they stand in, so a plant asks only of those near it.
static class PlantBuckets
{
    public const float Size = 4f;

    public static long Bucket(int x, int z) => ((long)x << 32) ^ (uint)z;

    static long BucketOf(Vector2 at) => Bucket(Mathf.FloorToInt(at.x / Size), Mathf.FloorToInt(at.y / Size));

    public static void Add<T>(Dictionary<long, List<T>> into, Vector2 at, T item)
    {
        long key = BucketOf(at);
        if (!into.TryGetValue(key, out var list)) into[key] = list = new List<T>();
        list.Add(item);
    }
}
