// How regular a sea's islands stand (brief 339), as three numbers that ask the same of the game's seas and of real ones, whatever their scale (the yard is the side of the square of sea each island has to itself): Lined, the share of each island's four nearest that lie within 10 degrees of one cross of lines, the cross turned to where it takes most; InStep, the strongest wave in the places from 0.4 to 1.3 yards long (their spectrum: 1 when every island stands on the wave's crests); Uneven, how much the distances to the nearest neighbour differ, the spread over the mean. Chance gives the same three for as many places thrown with no rule.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public readonly struct Regular
{
    public const float Within = 10f;

    public readonly int islands;
    public readonly float yard, lined, inStep, wave, waveBearing, uneven;

    Regular(int islands, float yard, float lined, float inStep, float wave, float waveBearing, float uneven)
    {
        this.islands = islands;
        this.yard = yard;
        this.lined = lined;
        this.inStep = inStep;
        this.wave = wave;
        this.waveBearing = waveBearing;
        this.uneven = uneven;
    }

    public static Regular Of(IReadOnlyList<Vector2> at, float across)
    {
        int n = at.Count;
        float yard = across / Mathf.Sqrt(n);
        var bearings = new List<float>();
        var nearest = new List<float>();
        for (int a = 0; a < n; a++)
        {
            var off = Enumerable.Range(0, n).Where(b => b != a).Select(b => at[b] - at[a]).OrderBy(d => d.sqrMagnitude).Take(4).ToList();
            nearest.Add(off[0].magnitude);
            foreach (var d in off) bearings.Add(Mathf.Repeat(Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg, 90f));
        }
        float lined = 0f;
        for (float cross = 0f; cross < 90f; cross += 2.5f) lined = Mathf.Max(lined, bearings.Count(b => Mathf.Abs(Mathf.DeltaAngle(b * 4f, cross * 4f)) <= Within * 4f) / (float)bearings.Count);
        float step = 0f, wave = 0f, toward = 0f;
        float k0 = 2f * Mathf.PI / (1.3f * yard), k1 = 2f * Mathf.PI / (0.4f * yard), dk = Mathf.PI / across;
        for (float ky = 0f; ky <= k1; ky += dk)
            for (float kx = -k1; kx <= k1; kx += dk)
            {
                float k = Mathf.Sqrt(kx * kx + ky * ky);
                if (k < k0 || k > k1) continue;
                double c = 0, s = 0;
                foreach (var p in at)
                {
                    double t = kx * p.x + ky * p.y;
                    c += Math.Cos(t);
                    s += Math.Sin(t);
                }
                float m = (float)(Math.Sqrt(c * c + s * s) / n);
                if (m <= step) continue;
                (step, wave, toward) = (m, 2f * Mathf.PI / k, Mathf.Repeat(Mathf.Atan2(kx, ky) * Mathf.Rad2Deg, 180f));
            }
        float mean = nearest.Average();
        return new Regular(n, yard, lined, step, wave, toward, Mathf.Sqrt(nearest.Average(d => (d - mean) * (d - mean))) / mean);
    }

    public static Regular Chance(int n, float across, int tries = 12)
    {
        var all = Enumerable.Range(0, tries).AsParallel().Select(t => Of(Enumerable.Range(0, n).Select(k => new Vector2(Seeded.Unit(t, k, 1), Seeded.Unit(t, k, 2)) * across).ToList(), across)).ToList();
        return Mean(all);
    }

    public static Regular Mean(IReadOnlyList<Regular> all) => new(Mathf.RoundToInt((float)all.Average(r => r.islands)), all.Average(r => r.yard), all.Average(r => r.lined), all.Average(r => r.inStep), all.Average(r => r.wave), 0f, all.Average(r => r.uneven));
}
