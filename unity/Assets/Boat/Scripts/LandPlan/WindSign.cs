using System.Collections.Generic;
using UnityEngine;

// The wind's sign on the home island (#1745, GLOSSARY: prevailing wind): its wood stands as it stood before the wind, whole, and only the outermost row bends, at the edge of the cape farthest to windward (Row): the trees a boat passes nearest, from which a crew reads where the wind comes from. Of the trees within Edge of the shore that the wind blows hard on (From, a share of the hardest blown of them) it is the Most nearest the one farthest to windward.
public static class WindSign
{
    public const int Most = 32;
    public const float From = 0.8f, Edge = 60f, LeastCrown = 2.2f;

    public struct Stands
    {
        public Vector2 at;
        public float blown, ashore;
        public int index;
    }

    public static List<int> Row(List<Stands> trees, Vector2 wind)
    {
        var edge = trees.FindAll(t => t.blown > WindPruned.Unfelt && t.ashore < Edge);
        if (edge.Count == 0) return new List<int>();
        float hardest = 0f;
        foreach (var t in edge) hardest = Mathf.Max(hardest, t.blown);
        edge.RemoveAll(t => t.blown < From * hardest);
        var tip = edge[0];
        foreach (var t in edge)
            if (Vector2.Dot(t.at, wind) > Vector2.Dot(tip.at, wind)) tip = t;
        edge.Sort((a, b) => (a.at - tip.at).sqrMagnitude.CompareTo((b.at - tip.at).sqrMagnitude) is var by && by != 0 ? by : a.index.CompareTo(b.index));
        return edge.GetRange(0, Mathf.Min(edge.Count, Most)).ConvertAll(t => t.index);
    }
}
