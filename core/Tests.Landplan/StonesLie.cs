// Whether fallen stones truly lie (#1660), asked of them as they are drawn and not of the sums that laid them: how many touch what they lie on in fewer than three places, how many have their middle outside their feet, and how many stand deeper than a hand in another.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class StonesLie
{
    public const float Touches = 0.04f, Hand = 0.1f;
    const int Across = 14;

    public int stones, light, tilting, inside;
    public readonly List<(string what, Vector3 at, float round)> faults = new();

    public override string ToString() => $"{stones} stones: {light} touch in fewer than three places, {tilting} have their middle outside their feet, {inside} pairs over a hand deep in one another";

    public static StonesLie Of(IReadOnlyList<RestingStone> all, Func<float, float, float, float> bed)
    {
        var said = new StonesLie { stones = all.Count };
        foreach (var s in all) s.Stand();
        float most = all.Count == 0 ? 1f : all.Max(s => s.round);
        var near = new Dictionary<(int, int), List<int>>();
        (int, int) Bin(Vector3 p) => (Mathf.FloorToInt(p.x / (2f * most)), Mathf.FloorToInt(p.z / (2f * most)));
        for (int k = 0; k < all.Count; k++)
        {
            if (!near.TryGetValue(Bin(all[k].at), out var some)) near[Bin(all[k].at)] = some = new List<int>();
            some.Add(k);
        }
        Parallel.For(0, all.Count, k =>
        {
            var s = all[k];
            var (i, j) = Bin(s.at);
            var beside = new List<RestingStone>();
            for (int c = 0; c < 9; c++)
                if (near.TryGetValue((i + c % 3 - 1, j + c / 3 - 1), out var some))
                    foreach (int o in some)
                    {
                        if (o == k || (all[o].at - s.at).magnitude > all[o].round + s.round) continue;
                        beside.Add(all[o]);
                        if (o < k && Mathf.Max(Deepest(s, all[o]), Deepest(all[o], s)) > Hand) said.Fault(ref said.inside, "inside", s);
                    }
            var feet = Feet(s, beside, bed);
            if (Apart(feet, 0.2f * s.round) < 3) said.Fault(ref said.light, "light", s);
            else if (!Between(feet, 0.06f * s.round)) said.Fault(ref said.tilting, "tilting", s);
        });
        return said;
    }

    void Fault(ref int count, string what, RestingStone s)
    {
        lock (faults)
        {
            count++;
            faults.Add((what, s.at, s.round));
        }
    }

    static float Deepest(RestingStone a, RestingStone b)
    {
        float most = 0f;
        foreach (var c in a.Stood) most = Mathf.Max(most, b.Deep(c));
        return most;
    }

    static List<Vector2> Feet(RestingStone s, List<RestingStone> beside, Func<float, float, float, float> bed)
    {
        var feet = new List<Vector2>();
        void Ask(float x, float z, float low, float top)
        {
            float under = bed(x, z, Mathf.Max(top, s.at.y + 1.6f * s.round) + 0.2f);
            foreach (var o in beside)
                if (o.Over(x, z, out float l, out float high) && l < low + 0.1f) under = Mathf.Max(under, high);
            if (under > low - Touches) feet.Add(new Vector2(x - s.at.x, z - s.at.z));
        }
        foreach (var c in s.Stood)
            if (!s.Over(c.x, c.z, out float low, out float top) || c.y < low + 0.01f) Ask(c.x, c.z, c.y, Mathf.Max(c.y, Mathf.Min(top, s.at.y + s.round)));
        for (int j = 0; j <= Across; j++)
            for (int i = 0; i <= Across; i++)
            {
                float x = s.at.x + s.round * (2f * i / Across - 1f), z = s.at.z + s.round * (2f * j / Across - 1f);
                if (s.Over(x, z, out float low, out float top)) Ask(x, z, low, top);
            }
        return feet;
    }

    static int Apart(List<Vector2> feet, float by)
    {
        var some = new List<Vector2>();
        foreach (var f in feet)
            if (some.All(o => (o - f).magnitude > by)) some.Add(f);
        return some.Count;
    }

    static bool Between(List<Vector2> feet, float slack)
    {
        for (int k = 0; k < 32; k++)
        {
            float a = k * 6.2832f / 32f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            if (feet.Max(f => Vector2.Dot(f, way)) < -slack) return false;
        }
        return true;
    }
}
