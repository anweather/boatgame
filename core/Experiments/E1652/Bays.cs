using System;
using System.Collections.Generic;
using UnityEngine;

// The bays and lagoons of a made island (experiment #1652): its water on a grid, deeper than WallUnder, that a boat of a given width can no longer reach from the open sea; each with its size, its middle, how wide the way in is and how shut that makes it (its size over its mouth). A reef's crest is a wall, its gap a mouth.
public static class Bays
{
    public const float Cell = 8f, WallUnder = 0.6f, LeastArea = 2500f;
    static readonly float[] Mouths = { 24f, 40f, 60f, 90f, 130f, 180f };

    public struct Bay
    {
        public Vector2 middle;
        public float area, mouth, shut;
        public bool mangrove;
        public string biome;
    }

    public static List<Bay> Of(PlacedIsland placed)
    {
        var shape = IslandMaker.Fitted(placed.recipe, out _);
        float reach = placed.recipe.Reach + 40f;
        int n = Mathf.CeilToInt(2f * reach / Cell);
        var water = new bool[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++) water[j * n + i] = shape.Height(At(i, j, reach)) < -WallUnder;
        var toWall = Away(water, n, false);
        var found = new List<Bay>();
        var taken = new bool[n * n];
        foreach (float mouth in Mouths)
        {
            var open = Reached(water, toWall, n, mouth * 0.5f);
            var near = Away(open, n, true);
            var closed = new bool[n * n];
            for (int k = 0; k < closed.Length; k++) closed[k] = water[k] && !taken[k] && near[k] > mouth * 0.5f + Cell;
            foreach (var part in Parts(closed, n))
            {
                float area = part.Count * Cell * Cell;
                if (area < LeastArea) continue;
                var middle = Vector2.zero;
                float deepest = -1f;
                foreach (int k in part)
                {
                    taken[k] = true;
                    if (toWall[k] <= deepest) continue;
                    deepest = toWall[k];
                    middle = At(k % n, k / n, reach);
                }
                float shut = Thickness.Shut(area, mouth);
                found.Add(new Bay { middle = placed.centre + middle, area = area, mouth = mouth, shut = shut, mangrove = placed.recipe.biome.id == "mangrove", biome = placed.recipe.biome.name });
            }
        }
        return found;
    }

    static Vector2 At(int i, int j, float reach) => new((i + 0.5f) * Cell - reach, (j + 0.5f) * Cell - reach);

    static float[] Away(bool[] cells, int n, bool from)
    {
        var d = new float[n * n];
        for (int k = 0; k < d.Length; k++) d[k] = cells[k] == from ? 0f : 1e6f;
        const float straight = Cell, slant = Cell * 1.4142f;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++) Nearer(d, n, i, j, -1, straight, slant);
        for (int j = n - 1; j >= 0; j--)
            for (int i = n - 1; i >= 0; i--) Nearer(d, n, i, j, 1, straight, slant);
        return d;
    }

    static void Nearer(float[] d, int n, int i, int j, int way, float straight, float slant)
    {
        void Try(int a, int b, float more)
        {
            if (a >= 0 && b >= 0 && a < n && b < n) d[j * n + i] = Mathf.Min(d[j * n + i], d[b * n + a] + more);
        }
        Try(i + way, j, straight);
        Try(i, j + way, straight);
        Try(i + way, j + way, slant);
        Try(i - way, j + way, slant);
    }

    static bool[] Reached(bool[] water, float[] toWall, int n, float half)
    {
        var open = new bool[n * n];
        var todo = new Stack<int>();
        void Go(int k)
        {
            if (open[k] || !water[k] || toWall[k] < half) return;
            open[k] = true;
            todo.Push(k);
        }
        for (int i = 0; i < n; i++)
        {
            Go(i);
            Go((n - 1) * n + i);
            Go(i * n);
            Go(i * n + n - 1);
        }
        while (todo.Count > 0)
        {
            int k = todo.Pop(), i = k % n, j = k / n;
            if (i > 0) Go(k - 1);
            if (i < n - 1) Go(k + 1);
            if (j > 0) Go(k - n);
            if (j < n - 1) Go(k + n);
        }
        return open;
    }

    static List<List<int>> Parts(bool[] cells, int n)
    {
        var parts = new List<List<int>>();
        var todo = new Stack<int>();
        for (int s = 0; s < cells.Length; s++)
        {
            if (!cells[s]) continue;
            var part = new List<int>();
            cells[s] = false;
            todo.Push(s);
            while (todo.Count > 0)
            {
                int k = todo.Pop(), i = k % n, j = k / n;
                part.Add(k);
                foreach (var (a, b) in new[] { (i - 1, j), (i + 1, j), (i, j - 1), (i, j + 1) })
                    if (a >= 0 && b >= 0 && a < n && b < n && cells[b * n + a])
                    {
                        cells[b * n + a] = false;
                        todo.Push(b * n + a);
                    }
            }
            parts.Add(part);
        }
        return parts;
    }
}
