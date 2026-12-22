// Experiment #1476 (T162): would a made island's high ground ringed by a cliff band with one or two breaks make reaching its top a way you find by walking round its foot? dotnet run --project core/Experiments/E1476 -c Release -- <folder>
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    const float Grid = 1f;

    sealed class Walk
    {
        public Relief r;
        public float[] dist;
        public float landShare, reachedShare, toTop;
        public bool top;
        public int topCell;
    }

    static bool Steps(float from, float to, float run) => to - from <= Mathf.Max(Footing.Ledge * run, 0.45f);

    static Walk Flood(Func<Vector2, float> height, float reach, List<Vector2> starts)
    {
        var r = Relief.Of(height, reach, Grid);
        int w = r.width, h = r.height;
        var dist = new float[w * h];
        for (int k = 0; k < dist.Length; k++) dist[k] = float.MaxValue;
        var open = new PriorityQueue<int, float>();
        foreach (var s in starts)
        {
            int x = Mathf.RoundToInt((s.x - r.origin.x) / Grid), y = Mathf.RoundToInt((s.y - r.origin.y) / Grid);
            for (int dy = -3; dy <= 3; dy++)
                for (int dx = -3; dx <= 3; dx++)
                {
                    int c = (y + dy) * w + x + dx;
                    if (c < 0 || c >= dist.Length || r.h[c] <= 0f) continue;
                    dist[c] = 0f;
                    open.Enqueue(c, 0f);
                }
        }
        var dirs = new (int dx, int dy, float run)[] { (1, 0, 1f), (-1, 0, 1f), (0, 1, 1f), (0, -1, 1f), (1, 1, 1.414f), (-1, 1, 1.414f), (1, -1, 1.414f), (-1, -1, 1.414f) };
        while (open.TryDequeue(out int c, out float d))
        {
            if (d > dist[c]) continue;
            int x = c % w, y = c / w;
            foreach (var (dx, dy, run) in dirs)
            {
                int ox = x + dx, oy = y + dy;
                if (ox < 0 || oy < 0 || ox >= w || oy >= h) continue;
                int o = oy * w + ox;
                if (r.h[o] <= 0f || !Steps(r.h[c], r.h[o], run * Grid)) continue;
                float nd = d + run * Grid;
                if (nd >= dist[o]) continue;
                dist[o] = nd;
                open.Enqueue(o, nd);
            }
        }
        int land = 0, reached = 0, topCell = 0;
        for (int c = 0; c < dist.Length; c++)
        {
            if (r.h[c] <= 0f) continue;
            land++;
            if (dist[c] < float.MaxValue) reached++;
            if (r.h[c] > r.h[topCell]) topCell = c;
        }
        return new Walk { r = r, dist = dist, landShare = land, reachedShare = reached / (float)land, top = dist[topCell] < float.MaxValue, toTop = dist[topCell], topCell = topCell };
    }

    static int Uphill(Relief r, int c, out bool walled)
    {
        walled = false;
        while (true)
        {
            int x = c % r.width, y = c / r.width, best = -1;
            float bestRise = 0f;
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int ox = x + dx, oy = y + dy;
                    if ((dx == 0 && dy == 0) || ox < 1 || oy < 1 || ox >= r.width - 1 || oy >= r.height - 1) continue;
                    int o = oy * r.width + ox;
                    float run = (dx != 0 && dy != 0) ? 1.414f : 1f;
                    float rise = (r.h[o] - r.h[c]) / run;
                    if (rise > bestRise)
                    {
                        bestRise = rise;
                        best = o;
                    }
                }
            if (best < 0) return c;
            if (!Steps(r.h[c], r.h[best], (best % r.width != x && best / r.width != y ? 1.414f : 1f) * Grid))
            {
                walled = true;
                return c;
            }
            c = best;
        }
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1476";
        Directory.CreateDirectory(folder);
        var shapes = Land2.High(r => (r.form == Landform.Dome || r.form == Landform.Ridge) && r.peak >= 50f && r.radius < 330f, 8, 500);
        Console.WriteLine("| island | band at m, breaks (bearing) | reached today: land, top, walk to the top m | with the band: land, top, walk to the top m | uphill walks from below the band ending at its foot / at the top | the way round: from where the straight way up meets the band to a break, m along its foot |");
        Console.WriteLine("|---|---|---|---|---|---|");
        var pics = new List<Picture>();
        var views = new List<Picture>();
        foreach (var shape in shapes)
        {
            var rec = shape.recipe;
            var landings = IslandCheck.Landings(shape);
            var band = new Band(shape, landings);
            float reach = rec.OwnLandReach + 10f;
            var starts = landings.Select(l => l.shore).ToList();
            var today = Flood(shape.Natural, reach, starts);
            var with = Flood(band.Height, reach, starts);
            var r = with.r;
            int below = 0, atFoot = 0, atTop = 0;
            for (int k = 0; k < 400; k++)
            {
                int c = (int)(Seeded.Unit(rec.seed, 13030, k) * r.h.Length);
                if (r.h[c] <= 1f || r.h[c] >= band.level || with.dist[c] == float.MaxValue) continue;
                below++;
                int end = Uphill(r, c, out bool walled);
                if (walled) atFoot++;
                else if (end == with.topCell || r.h[end] > r.h[with.topCell] - 1f) atTop++;
            }
            var land0 = landings.Count > 0 ? landings[0].shore : Vector2.zero;
            var inward = -land0.normalized;
            Vector2 meet = land0;
            for (float d = 0f; d < 2f * reach; d += 1f)
            {
                var p = land0 + inward * d;
                if (shape.Natural(p) >= band.level - 0.5f)
                {
                    meet = p;
                    break;
                }
            }
            float round = float.MaxValue;
            foreach (float b in band.breaks)
            {
                float arc = Mathf.Abs(Mathf.DeltaAngle(IslandShape.Bearing(meet), b)) * Mathf.Deg2Rad;
                round = Mathf.Min(round, arc * meet.magnitude);
            }
            string breaks = string.Join(", ", band.breaks.Select(b => b.ToString("0"))) + (band.onlyNearALanding ? " farthest from the landings" : "");
            Console.WriteLine($"| {rec.biome.id} {rec.form} r {rec.radius:0} m peak {rec.peak:0} m (seed {rec.seed}) | {band.level:0}, {band.breaks.Count} ({breaks}); landings at {string.Join(", ", landings.Select(l => l.bearing.ToString("0")))} | {today.reachedShare * 100:0}%, {(today.top ? "yes" : "no")}, {(today.top ? today.toTop.ToString("0") : "-")} | {with.reachedShare * 100:0}%, {(with.top ? "yes" : "no")}, {(with.top ? with.toTop.ToString("0") : "-")} | {atFoot} / {atTop} of {below} | {(round < float.MaxValue ? round.ToString("0") : "-")} |");
            if (pics.Count < 6)
            {
                int size = 300;
                r.paint = new Color[r.h.Length];
                for (int c = 0; c < r.h.Length; c++)
                    if (r.h[c] > 0f && with.dist[c] == float.MaxValue) r.paint[c] = new Color(0.75f, 0.55f, 0.55f);
                var pic = r.Hillshade(size, 1.2f);
                foreach (var l in landings)
                {
                    var (x, y) = Land2.OnPlan(r, l.shore, size);
                    pic.Dot(x, y, 4, 0.1f, 0.2f, 0.9f);
                }
                foreach (float b in band.breaks)
                {
                    float d = 0f;
                    var dir = IslandShape.Compass(b);
                    while (d < reach && shape.Natural(dir * d) > band.level) d += 1f;
                    var (x, y) = Land2.OnPlan(r, dir * d, size);
                    pic.Dot(x, y, 4, 0.95f, 0.75f, 0.1f);
                }
                pics.Add(pic);
                var eye = land0 + inward * 6f;
                float eyeH = Mathf.Max(band.Height(eye), 0f) + 1.7f;
                var look = (meet - eye).normalized;
                views.Add(Relief.Row(new[] { Land2.View(shape.Natural, eye, eyeH, look, -6f, 420, 220, 1.2f, 900f, rec.peak), Land2.View(band.Height, eye, eyeH, look, -6f, 420, 220, 1.2f, 900f, rec.peak) }));
            }
        }
        Relief.Column(new[] { Relief.Row(pics.Take(3).ToList()), Relief.Row(pics.Skip(3).Take(3).ToList()) }).Save(Path.Combine(folder, "plan.png"));
        Relief.Column(views.Take(3).ToList()).Save(Path.Combine(folder, "from-the-beach.png"));
    }
}
