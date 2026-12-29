using System.Collections.Generic;
using UnityEngine;

// The gate of a field its hedges shut in (#1807): most have a gap already where a track goes through or the hedge has died back, and one with none is given a gate at the thorn nearest its middle that has open land on its other side. The land round the hedges is walked over in squares of Square metres by a body as wide as a player, from outside in, and a pocket of more than Least square metres nobody comes into is opened.
public sealed class HedgeGates
{
    public const float Square = 0.4f, Body = 0.3f, Least = 30f, Wide = 1.7f, Beyond = 3f, ByAThorn = HedgeRuns.Half + Body + 0.7f;
    const int Most = 24;

    readonly List<Vector2> thorns;
    readonly HedgeRuns hedges;
    readonly Vector2 from;
    readonly int wide, high;
    readonly byte[] been;

    HedgeGates(List<Vector2> thorns)
    {
        this.thorns = thorns;
        hedges = HedgeRuns.Of(thorns.ConvertAll(t => new PlantedPiece { hedge = true, at = new Vector3(t.x, 0f, t.y) }));
        Vector2 least = thorns[0], most = thorns[0];
        foreach (var t in thorns) (least, most) = (Vector2.Min(least, t), Vector2.Max(most, t));
        from = least - Vector2.one * Beyond;
        (wide, high) = (Mathf.CeilToInt((most.x - least.x + 2f * Beyond) / Square), Mathf.CeilToInt((most.y - least.y + 2f * Beyond) / Square));
        been = new byte[wide * high];
    }

    public static List<Vector2> Of(List<Vector2> thorns)
    {
        var gates = new List<Vector2>();
        while (gates.Count < Most && thorns.Count > 0 && new HedgeGates(thorns).Gate() is { } gate)
        {
            gates.Add(gate);
            thorns = thorns.FindAll(t => !In(gates, t));
        }
        return gates;
    }

    public static bool In(List<Vector2> gates, Vector2 thorn)
    {
        foreach (var gate in gates)
            if ((gate - thorn).sqrMagnitude < Wide * Wide) return true;
        return false;
    }

    Vector2 At(int c) => from + new Vector2(c % wide, c / wide) * Square;

    Vector2? Gate()
    {
        for (int c = 0; c < been.Length; c++)
            if (hedges.Off(At(c)) < HedgeRuns.Half + Body) been[c] = 1;
        Walked(0, 2);
        for (int c = 0; c < been.Length; c++)
        {
            if (been[c] != 0) continue;
            var pocket = Walked(c, 3);
            if (pocket.Count * Square * Square < Least) continue;
            var middle = Vector2.zero;
            foreach (int p in pocket) middle += At(p) / pocket.Count;
            if (Between(middle) is { } gate) return gate;
        }
        return null;
    }

    List<int> Walked(int start, byte mark)
    {
        var found = new List<int> { start };
        been[start] = mark;
        for (int k = 0; k < found.Count; k++)
        {
            int x = found[k] % wide, y = found[k] / wide;
            if (x > 0) To(found, found[k] - 1, mark);
            if (x < wide - 1) To(found, found[k] + 1, mark);
            if (y > 0) To(found, found[k] - wide, mark);
            if (y < high - 1) To(found, found[k] + wide, mark);
        }
        return found;
    }

    void To(List<int> found, int c, byte mark)
    {
        if (been[c] != 0) return;
        been[c] = mark;
        found.Add(c);
    }

    Vector2? Between(Vector2 middle)
    {
        Vector2? best = null;
        float least = float.MaxValue;
        foreach (var t in thorns)
        {
            float away = (t - middle).sqrMagnitude;
            if (away >= least || !Beside(t, 2) || !Beside(t, 3)) continue;
            (least, best) = (away, t);
        }
        return best;
    }

    bool Beside(Vector2 t, byte mark)
    {
        var at = (t - from) / Square;
        int reach = Mathf.CeilToInt(ByAThorn / Square), x = Mathf.RoundToInt(at.x), y = Mathf.RoundToInt(at.y);
        for (int j = Mathf.Max(0, y - reach); j <= Mathf.Min(high - 1, y + reach); j++)
            for (int i = Mathf.Max(0, x - reach); i <= Mathf.Min(wide - 1, x + reach); i++)
                if (been[j * wide + i] == mark && (At(j * wide + i) - t).sqrMagnitude < ByAThorn * ByAThorn) return true;
        return false;
    }
}
