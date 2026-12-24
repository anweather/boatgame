using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

// The rock of the city above the clouds told for the walk page (page/gorge.js draws it, page/peak.js the rest): PeakRock's solid skinned by the worn gorge's own skin (GorgeSkin) a chunk at a time, coarse for the whole mountain down into the cloud and fine by the ways one walks, each corner with how wet, how open and how sooty it lies; and, as plain lines, what runs, hangs, flies or is lifted there.
public static class Peak
{
    const float Finest = 0.42f;
    static readonly float[] Reach = { float.MaxValue, 150f, 34f, 4.6f };

    static float[] P(Vector3 v) => new[] { Mathf.Round(v.x * 1000f) / 1000f, Mathf.Round(v.y * 1000f) / 1000f, Mathf.Round(v.z * 1000f) / 1000f };

    static List<Vector3> Walked()
    {
        var all = new List<Vector3>();
        foreach (var w in PeakWays.All)
            for (int i = 1; i < w.line.Length; i++)
            {
                int n = Mathf.CeilToInt((w.line[i] - w.line[i - 1]).magnitude / 1.5f);
                for (int k = 0; k <= n; k++) all.Add(Vector3.Lerp(w.line[i - 1], w.line[i], k / (float)n) + Vector3.up);
            }
        return all;
    }

    public static object Told(string folder, int basket, int barrel)
    {
        var walked = Walked();
        RockCut.Into(folder, new RockCut.Solid { rock = PeakRock.Rock, out_ = PeakRock.Out, look = (p, way) => (PeakRock.Look(p, way), 0), lo = new Vector3(-60f, -560f, 30f), hi = new Vector3(430f, 112f, 470f), finest = Finest, reach = Reach }, walked);
        return new
        {
            basket, barrel, basketAt = P(PeakHanging.BasketAt), again = P(PeakHanging.Again), faces = P(PeakHanging.AgainFaces), axle = P(PeakHanging.Axle), wheel = PeakHanging.WheelRound, half = PeakHangingWorks.BasketHalf,
            ways = PeakWays.All.Select(w => new { w.name, w.half, line = w.line.Select(P).ToArray() }).ToArray(),
            runnels = PeakHanging.Runnels.Select(c => new { c.round, line = c.line.Select(P).ToArray() }).ToArray(),
            nets = PeakHanging.Nets.Select(n => new { a = P(n.a), b = P(n.b), n.drop }).ToArray(),
            kites = PeakHanging.Kites.Select(k => new { from = P(k.from), way = P(k.toward.normalized), k.length, k.size, k.blue }).ToArray(),
        };
    }
}
