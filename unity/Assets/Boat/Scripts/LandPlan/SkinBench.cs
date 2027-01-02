using System;
using System.Collections.Generic;
using UnityEngine;

// What a worker makes a chunk of broken cliffs with and throws away again (BrokenSkin, FlatFaces, LightSkin, CliffPiece), kept a thread and used anew for the next chunk: made anew each time it was 3 GB in the first minute ashore at home, and each sweep of that held the picture for 30 to 50 ms. An array of it is as long as the longest asked so far, so whoever takes one goes by the count and never by its length.
public sealed class SkinBench
{
    [ThreadStatic] static SkinBench mine;

    public static SkinBench Here => mine ??= new SkinBench();

    static int Longer(int had, int count) => Math.Max(count, had + had / 2);

    public static Vector3[] AtLeast(ref Vector3[] held, int count)
    {
        if (held == null || held.Length < count) return held = new Vector3[Longer(held == null ? 0 : held.Length, count)];
        Array.Clear(held, 0, count);
        return held;
    }

    public static int[] AtLeast(ref int[] held, int count)
    {
        if (held == null || held.Length < count) return held = new int[Longer(held == null ? 0 : held.Length, count)];
        Array.Clear(held, 0, count);
        return held;
    }

    public static bool[] AtLeast(ref bool[] held, int count)
    {
        if (held == null || held.Length < count) return held = new bool[Longer(held == null ? 0 : held.Length, count)];
        Array.Clear(held, 0, count);
        return held;
    }

    public static byte[] AtLeast(ref byte[] held, int count)
    {
        if (held == null || held.Length < count) return held = new byte[Longer(held == null ? 0 : held.Length, count)];
        Array.Clear(held, 0, count);
        return held;
    }

    public static double[] AtLeast(ref double[] held, int count)
    {
        if (held == null || held.Length < count) return held = new double[Longer(held == null ? 0 : held.Length, count)];
        Array.Clear(held, 0, count);
        return held;
    }

    public Vector3[] points, normals;
    public int[] corners, places;
    public bool[] gone;
    internal readonly BrokenSkin.Bench grid = new();
    internal BrokenSkin.Lists lists;
    internal LightSkin.Desk desk;

    internal BrokenSkin.Lists Lists()
    {
        var one = lists ?? new();
        lists = null;
        return one;
    }

    internal LightSkin.Desk Desk()
    {
        var one = desk ?? new();
        desk = null;
        return one;
    }

    List<int>[] round = Array.Empty<List<int>>();

    public List<int>[] Round(int count)
    {
        int had = round.Length;
        if (had < count) Array.Resize(ref round, Math.Max(count, had + had / 2));
        for (int k = had; k < round.Length; k++) round[k] = new List<int>(8);
        for (int k = 0; k < Math.Min(had, count); k++) round[k].Clear();
        return round;
    }

    readonly Dictionary<(int, int), int> open = new();

    public Dictionary<(int, int), int> Open
    {
        get
        {
            open.Clear();
            return open;
        }
    }
}
