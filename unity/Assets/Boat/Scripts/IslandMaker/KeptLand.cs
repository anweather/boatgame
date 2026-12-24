using System.Collections.Generic;
using UnityEngine;

// An island kept for someone to come and live on (S05: the new home), with the ground kept free for their village: a few rounds in the island's own frame. The site planner puts no settlement anywhere on such an island, and the sites, the sights and the farmland leave the rounds alone; a path may cross them. Where the ground is an open glade by nature, treesLeft is the share of the wood that stands on it; and clear, where it is given, is where nothing may grow at all, for something stands there or will (the homes, the ways and the camp of the new village).
public sealed class WindClipped
{
    public float from, to, left = 1f;

    public float At(float height) => Mathf.Lerp(1f, left, IslandShape.Edge(from, to, height));
}

public sealed class KeptLand
{
    public readonly List<Vector2> middles = new();
    public float radius, treesLeft = 1f;
    public System.Func<Vector2, bool> clear;
    public System.Func<Vector2, bool> bare;

    public bool Touches(Vector2 at, float reach)
    {
        float within = radius + reach;
        foreach (var m in middles)
            if ((m - at).sqrMagnitude < within * within) return true;
        return false;
    }

    public bool Bare(Vector2 at) => bare != null && bare(at);

    public bool Holds(Vector2 at) => Touches(at, 0f);
}
