using System.Collections.Generic;
using UnityEngine;

// The walks a town's people take (K31), on the talk's street graph (D50's StreetGraph, the plan's streets, the major roads cheapest): every walk ends at a place or a home, and the cheapest ways to one place from every point of the town are worked out once, the first time someone walks there, and kept; a walk is then read off it from the door to the street, along the streets and off the street to the door; a hop shorter than straightMetres (next door, across the yard) is walked straight. A walk to or from a place joins the streets where the place itself does, not where the spot a person stands at within it happens to lie nearest (K39: the inn's seats). The same town gives the same walks in any order.
public sealed class TownRoutes
{
    public readonly StreetGraph graph;
    readonly Dictionary<int, int[]> trees = new();
    readonly Dictionary<(float, float), int> nodeOf = new();
    readonly object guard = new();
    public float straightMetres;

    public TownRoutes(TalkTown town, TalkSettings s) => graph = new StreetGraph(town, s);

    public TownRoutes(StreetGraph graph) => this.graph = graph;

    public int Trees
    {
        get
        {
            lock (guard) return trees.Count;
        }
    }

    public int NodeOf(Vector2 p)
    {
        lock (guard)
        {
            if (nodeOf.TryGetValue((p.x, p.y), out int n)) return n;
            n = graph.Nearest(p);
            nodeOf[(p.x, p.y)] = n;
            return n;
        }
    }

    int[] Tree(int root)
    {
        lock (guard)
            if (trees.TryGetValue(root, out var t)) return t;
        graph.Costs(root, -1, out var prev);
        lock (guard)
        {
            if (trees.TryGetValue(root, out var t)) return t;
            trees[root] = prev;
            return prev;
        }
    }

    public const float JoinsWithin = 40f;

    static Vector2 Joined(Vector2 at, Vector2 joins) => (at - joins).sqrMagnitude < JoinsWithin * JoinsWithin ? joins : at;

    public List<Vector2> Walk(Vector2 from, Vector2 to, bool rootAtFrom) => Walk(from, to, rootAtFrom, from, to);

    public List<Vector2> Walk(Vector2 from, Vector2 to, bool rootAtFrom, Vector2 fromJoins, Vector2 toJoins)
    {
        var path = new List<Vector2> { from };
        if (graph.nodes.Count == 0 || (to - from).magnitude <= straightMetres && graph.OnOneLedge(from, to))
        {
            path.Add(to);
            return path;
        }
        int a = NodeOf(Joined(from, fromJoins)), b = NodeOf(Joined(to, toJoins));
        int root = rootAtFrom ? a : b, start = rootAtFrom ? b : a;
        var prev = Tree(root);
        var nodes = new List<int>();
        for (int n = start; n >= 0 && nodes.Count <= graph.nodes.Count; n = prev[n])
        {
            nodes.Add(n);
            if (n == root) break;
        }
        if (nodes.Count == 0 || nodes[nodes.Count - 1] != root) nodes = new List<int> { a, b };
        if (rootAtFrom) nodes.Reverse();
        foreach (int n in nodes)
            if ((graph.nodes[n] - path[path.Count - 1]).sqrMagnitude > 1e-6f) path.Add(graph.nodes[n]);
        if ((to - path[path.Count - 1]).sqrMagnitude > 1e-6f) path.Add(to);
        return path;
    }

    public static float[] Along(List<Vector2> path)
    {
        var a = new float[path.Count];
        for (int k = 1; k < path.Count; k++) a[k] = a[k - 1] + (path[k] - path[k - 1]).magnitude;
        return a;
    }
}
