// The eyes of a flight over the high forest island before it is raised (#1762): `ashorelaid.dll flown-eyes <seed> <a .way file of tools/views/flying> <how many>` flies the way at its own speeds, 60 steps a second, carried over the land by the game's own rule (Play/Flight.OverUnraised), and prints as many eyes, evenly apart in time, as the ashore bench's --eyes takes them, each looking where it goes; and how near the ground the eye came.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public static class FlownEyes
{
    const float Step = 1f / 60f, LooksAhead = 120f;

    public static int Said(int seed, string file, int many)
    {
        var way = File.ReadAllLines(file).Where(l => l.Length > 0 && l[0] != '#').Select(l => Array.ConvertAll(l.Split(' '), x => float.Parse(x, CultureInfo.InvariantCulture))).ToList();
        var plan = IslandPlan.Forest(seed);
        var seen = new IslandSeen(plan);
        float Ground(Vector2 p) => plan.Covers(p) ? seen.Shape(p, out _, out _, out _) : float.NegativeInfinity;
        var at = new Vector3(way[0][0], way[0][1], way[0][2]);
        var flown = new List<Vector3> { at };
        float nearest = float.MaxValue;
        for (int k = 1; k < way.Count;)
        {
            var to = new Vector3(way[k][0], way[k][1], way[k][2]);
            float pace = way[k - 1][3] * Step;
            if (new Vector2(to.x - at.x, to.z - at.z).magnitude <= pace)
            {
                k++;
                continue;
            }
            at = Flight.OverUnraised(at, at + (to - at).normalized * pace, p => Flight.ClearsUnraised(Ground(p)), Step);
            flown.Add(at);
            nearest = Mathf.Min(nearest, at.y - Ground(new Vector2(at.x, at.z)));
        }
        string Of(Vector3 p) => FormattableString.Invariant($"{p.x - plan.centre.x:0.0}:{p.y:0.0}:{p.z - plan.centre.y:0.0}");
        var eyes = new List<string>();
        for (int k = 0; k < many; k++)
        {
            int i = k * (flown.Count - 90) / Math.Max(many - 1, 1), ahead = i;
            while (ahead < flown.Count - 1 && (flown[ahead] - flown[i]).magnitude < LooksAhead) ahead++;
            eyes.Add($"at{Of(flown[i])}>{Of(flown[ahead] + Vector3.down * 4f)}~far");
        }
        Console.WriteLine(string.Join(",", eyes));
        Console.Error.WriteLine(FormattableString.Invariant($"{flown.Count * Step:0.0} s flown, never nearer the ground than {nearest:0.0} m"));
        return 0;
    }
}
