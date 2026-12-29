using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The ends of a city's laid streets (#1794): the last sets run out into the ground beyond as a street's sides do, so an end is no cut edge.
public sealed partial class PavedStreets
{
    public const float RunsOut = 1.3f, RunsOutMost = 1.1f;

    IEnumerable<Set[,]> RunOut(Block b)
    {
        var p = b.piece;
        if (p.square || b.kerb != null || p.level == null) yield break;
        for (int end = 0; end < 2; end++)
        {
            int k = end == 0 ? 0 : p.line.Length - 1, from = end == 0 ? 0 : b.sets.GetLength(0) - 1, wide = b.sets.GetLength(1);
            var ahead = p.way[k] * (end == 0 ? -1f : 1f);
            var foot = p.line[k] + ahead * (Ledge + Skirt);
            float drop = p.level[k] - ground(foot);
            if (drop > RunsOutMost || Owner(About(p.line[k] + ahead * Ledge)).piece != null) continue;
            var sets = new Set[3, wide];
            for (int c = 0; c < wide; c++)
            {
                sets[0, c] = b.sets[from, c];
                var at = new Vector2(sets[0, c].at.x, sets[0, c].at.z);
                for (int r = 1; r < 3; r++)
                {
                    float out_ = r == 1 ? Ledge : Skirt + RunsOut * Mathf.Max(0f, drop);
                    var q = at + ahead * out_;
                    float own = ground(q), y = r == 1 ? Mathf.Max(own + Over * 0.5f, sets[0, c].at.y - Mathf.Max(0f, drop) * 0.12f) : own + Sunk;
                    sets[r, c] = Put(p, q, p.along[k], y, new Vector2(sets[0, c].way.x, sets[0, c].way.y + (end == 0 ? -0.05f : 0.05f) * r), new Vector2(sets[0, c].way.z, sets[0, c].way.w), false);
                    sets[r, c].lies.x = -0.2f - 0.4f * r;
                    sets[r, c].hidden = false;
                }
            }
            yield return sets;
        }
    }

    static List<float> Across(float half)
    {
        var a = new List<float> { -half - Skirt, -half - Ledge };
        int n = Mathf.Max(1, Mathf.CeilToInt(half * 2f / CityPaving.AcrossEvery));
        for (int k = 0; k <= n; k++) a.Add(-half + 2f * half * k / n);
        a.Add(half + Ledge);
        a.Add(half + Skirt);
        return a;
    }
}
