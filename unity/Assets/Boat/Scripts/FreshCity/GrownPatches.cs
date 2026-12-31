using System.Collections.Generic;
using UnityEngine;

// The kinds of growth on a living land (#1807) as patches: their edges evened, each cell taking what five of the nine round it are, and what is only a speck of a few cells given to what lies most round it. The bare rock, the strand and a stream's bare bed are the land's and stay as they are.
public sealed class GrownPatches
{
    public const int Specks = 14, Kinds = 8, Most = 5;

    readonly int wide;

    public GrownPatches(LandField land) => wide = land.wide;

    static bool Rooted(Grows g) => g is Grows.Meadow or Grows.Scrub or Grows.Wood;

    static bool Fixed(Grows g) => g is Grows.Nothing or Grows.Strand or Grows.Bare or Grows.Bed;

    public Grows[] Evened(Grows[] was)
    {
        var to = (Grows[])was.Clone();
        var many = new int[Kinds];
        for (int c = wide + 1; c < was.Length - wide - 1; c++)
            if (c % wide is var x && x > 0 && x < wide - 1 && Rooted(was[c])) to[c] = MostRound(was, c, many);
        return to;
    }

    Grows MostRound(Grows[] was, int c, int[] many)
    {
        System.Array.Clear(many, 0, many.Length);
        for (int k = 0; k < 9; k++) many[(int)was[c + (k / 3 - 1) * wide + k % 3 - 1]]++;
        for (var g = Grows.Meadow; g <= Grows.Wood; g++)
            if (many[(int)g] >= Most) return g;
        return was[c];
    }

    public void Unspecked(Grows[] of)
    {
        var seen = new bool[of.Length];
        var round = new int[Kinds];
        for (int first = 0; first < of.Length; first++)
        {
            if (seen[first] || Fixed(of[first])) continue;
            System.Array.Clear(round, 0, round.Length);
            var patch = Patch(of, first, seen, round);
            if (patch.Count >= Specks) continue;
            var most = Grows.Meadow;
            for (var g = Grows.Reed; g <= Grows.Wood; g++)
                if (round[(int)g] > round[(int)most]) most = g;
            foreach (int c in patch) of[c] = most;
        }
    }

    List<int> Patch(Grows[] of, int first, bool[] seen, int[] round)
    {
        var patch = new List<int> { first };
        seen[first] = true;
        for (int k = 0; k < patch.Count; k++)
            foreach (int o in Beside(patch[k]))
                if (of[o] != of[first]) round[(int)of[o]]++;
                else if (!seen[o])
                {
                    seen[o] = true;
                    patch.Add(o);
                }
        return patch;
    }

    IEnumerable<int> Beside(int c)
    {
        if (c % wide > 0) yield return c - 1;
        if (c % wide < wide - 1) yield return c + 1;
        if (c >= wide) yield return c - wide;
        if (c < wide * (wide - 1)) yield return c + wide;
    }
}
