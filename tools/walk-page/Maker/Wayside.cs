using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The way up to the city above the clouds told for the walk page (page/wayup.js): its rock, cut fine along the way; the way itself, its stages and what is found there; the basket's two ends; and what runs or flies there, as plain lines.
public static class Wayside
{
    const float Finest = 0.65f;
    static readonly float[] Reach = { float.MaxValue, 70f, 10f, 0.6f };

    static float[] P(Vector3 v) => new[] { Mathf.Round(v.x * 1000f) / 1000f, Mathf.Round(v.y * 1000f) / 1000f, Mathf.Round(v.z * 1000f) / 1000f };

    public static object Told(string folder, int basket)
    {
        var walked = WayUpLine.Spots.Where((_, i) => i % 2 == 0).Select(s => s.at + Vector3.up).ToList();
        foreach (var (_, line, _) in WayUp.Lanes)
            for (float t = 0f; t <= 1f; t += 0.06f) walked.Add(Vector3.Lerp(line[0], line[1], t) + Vector3.up);
        RockCut.Into(folder, new RockCut.Solid { rock = WayUpRock.Rock, out_ = WayUpRock.Out, look = (p, way) => (WayUpRock.Look(p, way), 0), lo = new Vector3(-60f, -30f, 20f), hi = new Vector3(1330f, 520f, 1000f), finest = Finest, reach = Reach, begins = new Vector3(84f, 2f, 45f), first = 45f }, walked);
        return new
        {
            basket, barrel = -2, basketAt = P(WayUpRock.LiftFoot), headAt = P(WayUpRock.LiftHead), half = PeakHangingWorks.BasketHalf,
            way = WayUpLine.Spots.Where((_, i) => i % 2 == 0).SelectMany(s => P(s.at)).ToArray(), stages = WayUpLine.Nodes.GroupBy(n => n.stage).Select(g => new { name = g.Key.ToString().ToLowerInvariant(), from = g.Min(n => n.at.y) }).ToArray(),
            lanes = WayUp.Lanes.Select(w => new { w.name, w.half, line = w.line.Select(P).ToArray() }).ToArray(),
            runnels = WayUp.Waters().Select(w => new { w.round, line = w.line.Select(P).ToArray() }).ToArray(), nets = new object[0],
            kites = new object[0],
        };
    }
}
