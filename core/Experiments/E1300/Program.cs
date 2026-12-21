// Experiment #1300 (T162): would a high made island with one flank gone be picked out from 10 to 20 km by its outline? dotnet run --project core/Experiments/E1300 -c Release -- <folder> [<real heights folder>]
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    static readonly string[] HighBiomes = { "cone", "jungle", "palms", "pines" };
    static readonly int[] Distances = { 5000, 10000, 20000 };
    const int Bearings = 8, Samples = 160, Resampled = 32;

    sealed class View
    {
        public int island;
        public float bearing;
        public float[] shape;
        public float wide, high, lean;
    }

    static View Describe(int island, float bearing, float[] a, float span)
    {
        int first = Array.FindIndex(a, v => !float.IsNaN(v) && v > 0f), last = Array.FindLastIndex(a, v => !float.IsNaN(v) && v > 0f);
        var v = new View { island = island, bearing = bearing, shape = new float[Resampled] };
        if (first < 0) return v;
        float top = 0f;
        for (int s = first; s <= last; s++) top = Mathf.Max(top, a[s]);
        v.wide = (last - first + 1) * span / a.Length;
        v.high = top;
        double sum = 0, moment = 0;
        for (int k = 0; k < Resampled; k++)
        {
            float f = Mathf.Lerp(first, last, k / (Resampled - 1f));
            int s = Mathf.Clamp(Mathf.RoundToInt(f), first, last);
            float h = float.IsNaN(a[s]) ? 0f : Mathf.Max(a[s], 0f) / top;
            v.shape[k] = h;
            sum += h;
            moment += h * (k / (Resampled - 1f) - 0.5f);
        }
        v.lean = (float)(moment / Math.Max(sum, 1e-6));
        return v;
    }

    static float Apart(View a, View b, bool mirror)
    {
        float d = 0f;
        for (int k = 0; k < Resampled; k++)
        {
            float x = a.shape[k], y = b.shape[mirror ? Resampled - 1 - k : k];
            d += (x - y) * (x - y);
        }
        float ratio = Mathf.Log((a.high / Mathf.Max(a.wide, 1e-6f)) / Mathf.Max(b.high / Mathf.Max(b.wide, 1e-6f), 1e-6f));
        return Mathf.Sqrt(d / Resampled) + 0.15f * Mathf.Abs(ratio);
    }

    static float Matched(List<View> views, int islands)
    {
        int right = 0, all = 0;
        for (int b1 = 0; b1 < Bearings; b1++)
            for (int b2 = 0; b2 < Bearings; b2++)
            {
                if (b1 == b2) continue;
                for (int i = 0; i < islands; i++)
                {
                    var seen = views.First(v => v.island == i && v.bearing == b1 * 360f / Bearings);
                    int best = -1;
                    float bestD = float.MaxValue;
                    for (int j = 0; j < islands; j++)
                    {
                        var other = views.First(v => v.island == j && v.bearing == b2 * 360f / Bearings);
                        float d = Mathf.Min(Apart(seen, other, false), Apart(seen, other, true));
                        if (d < bestD)
                        {
                            bestD = d;
                            best = j;
                        }
                    }
                    all++;
                    if (best == i) right++;
                }
            }
        return right / (float)all;
    }

    static float Distinct(List<View> views)
    {
        float sum = 0f;
        foreach (var v in views)
        {
            float best = float.MaxValue;
            foreach (var o in views)
                if (o.island != v.island) best = Mathf.Min(best, Mathf.Min(Apart(v, o, false), Apart(v, o, true)));
            sum += best;
        }
        return sum / views.Count;
    }

    static float SideToSide(List<View> views, int island)
    {
        var mine = views.Where(v => v.island == island).ToList();
        float d = 0f;
        int n = 0;
        for (int a = 0; a < mine.Count; a++)
            for (int b = a + 1; b < mine.Count; b++)
            {
                d += Mathf.Min(Apart(mine[a], mine[b], false), Apart(mine[a], mine[b], true));
                n++;
            }
        return d / n;
    }

    public static void Main(string[] args)
    {
        string folder = args.Length > 0 ? args[0] : "e1300";
        string real = args.Length > 1 ? args[1] : null;
        Directory.CreateDirectory(folder);
        var shapes = Land2.High(r => HighBiomes.Contains(r.biome.id) && (r.form == Landform.Dome || r.form == Landform.Ridge) && r.peak >= 60f, 8);
        var slides = shapes.Select(s => new Slide(s)).ToList();
        Console.WriteLine("| island | slide bearing | cut, m from the middle | valleys | wall: highest m, steepest degrees, top part 60 to 75 degrees | peak to wall top m | landings before / after (on the gentle side) | land lost |");
        Console.WriteLine("|---|---|---|---|---|---|---|---|");
        var plans = new List<Picture>();
        var befores = new List<Picture>();
        double worst = 0;
        for (int i = 0; i < shapes.Count; i++)
        {
            var shape = shapes[i];
            var sl = slides[i];
            var rec = shape.recipe;
            float reach = rec.OwnLandReach + 30f;
            var before = Relief.Of(shape.Natural, reach, 3f);
            var after = Relief.Of(sl.Height, reach, 3f);
            befores.Add(before.Hillshade(300));
            var pic = after.Hillshade(300);
            plans.Add(pic);
            float wallHigh = 0f, steepest = 0f;
            int steepTop = 0, top = 0, landBefore = 0, landAfter = 0;
            Vector2 peakAt = Vector2.zero;
            float peakH = float.MinValue;
            for (int y = 1; y < after.height - 1; y++)
                for (int x = 1; x < after.width - 1; x++)
                {
                    var p = after.At(x, y);
                    if (before[x, y] > 0f) landBefore++;
                    if (after[x, y] > 0f) landAfter++;
                    if (after[x, y] > peakH)
                    {
                        peakH = after[x, y];
                        peakAt = p;
                    }
                    float t = sl.Inside(p);
                    if (t < Slide.Strand + Slide.Apron || t > 200f) continue;
                    float slope = after.Gradient(x, y).magnitude;
                    if (slope < 1f) continue;
                    wallHigh = Mathf.Max(wallHigh, after[x, y]);
                    steepest = Mathf.Max(steepest, Mathf.Atan(slope) * Mathf.Rad2Deg);
                    if (after[x, y] > 0.5f * peakH)
                    {
                        top++;
                        float deg = Mathf.Atan(slope) * Mathf.Rad2Deg;
                        if (deg >= 60f && deg <= 75f) steepTop++;
                    }
                }
            float toWall = float.MaxValue;
            for (int y = 1; y < after.height - 1; y++)
                for (int x = 1; x < after.width - 1; x++)
                    if (after.Gradient(x, y).magnitude > 2f && after[x, y] > 0.6f * peakH) toWall = Mathf.Min(toWall, (after.At(x, y) - peakAt).magnitude);
            var ground = Land2.Grounds(shape, sl.Height, sl.Beach);
            var landingsBefore = IslandCheck.Landings(shape);
            var landingsAfter = IslandCheck.Landings(sl.Height, ground, rec.Reach);
            int gentle = landingsAfter.Count(l => !sl.InScar(l.shore));
            worst = Math.Max(worst, Relief.Millis(() => { for (int k = 0; k < 2000; k++) sl.Height(new Vector2(k % 50 * 7f - 170f, k / 50 * 7f - 140f)); }, 1) / 2000.0);
            Console.WriteLine($"| {rec.biome.id} {rec.form} r {rec.radius:0} m peak {rec.peak:0} m (seed {rec.seed}) | {sl.bearing:0} | {sl.cut:0} of {sl.reachThatWay:0} | {sl.valleys.Count} | {wallHigh:0}, {steepest:0}, {(top > 0 ? 100f * steepTop / top : 0):0}% | {(toWall < float.MaxValue ? toWall : -1):0} | {landingsBefore.Count} / {landingsAfter.Count} ({gentle}) | {100f * (landBefore - landAfter) / landBefore:0}% |");
        }
        Console.WriteLine($"the slid ground's height at a point, the game's own ground in it, costs {worst * 1000:0.0} microseconds");
        Relief.Column(new[] { Relief.Row(befores.Take(4).ToList()), Relief.Row(plans.Take(4).ToList()) }).Save(Path.Combine(folder, "plan-1.png"));
        Relief.Column(new[] { Relief.Row(befores.Skip(4).ToList()), Relief.Row(plans.Skip(4).ToList()) }).Save(Path.Combine(folder, "plan-2.png"));

        foreach (int dist in Distances)
        {
            var viewsBefore = new List<View>();
            var viewsAfter = new List<View>();
            for (int i = 0; i < shapes.Count; i++)
            {
                float reach = shapes[i].recipe.OwnLandReach + 30f;
                for (int b = 0; b < Bearings; b++)
                {
                    float bearing = b * 360f / Bearings;
                    var eye = IslandShape.Compass(bearing) * dist;
                    var a0 = Land2.Outline(shapes[i].Natural, reach, eye, Samples, out float l, out float r);
                    var a1 = Land2.Outline(slides[i].Height, reach, eye, Samples, out _, out _);
                    viewsBefore.Add(Describe(i, bearing, a0, r - l));
                    viewsAfter.Add(Describe(i, bearing, a1, r - l));
                }
            }
            float leanB = viewsBefore.Average(v => Mathf.Abs(v.lean)), leanA = viewsAfter.Average(v => Mathf.Abs(v.lean));
            float sideB = Enumerable.Range(0, shapes.Count).Average(i => SideToSide(viewsBefore, i)), sideA = Enumerable.Range(0, shapes.Count).Average(i => SideToSide(viewsAfter, i));
            float tallest = viewsAfter.Max(v => v.high) * Mathf.Rad2Deg * 60f;
            Console.WriteLine($"at {dist / 1000} km: matched by outline from another bearing {Matched(viewsBefore, shapes.Count) * 100:0}% before, {Matched(viewsAfter, shapes.Count) * 100:0}% after (chance {100f / shapes.Count:0}%); nearest outline of another island from any bearing {Distinct(viewsBefore):0.000} before, {Distinct(viewsAfter):0.000} after; lean of the outline {leanB:0.000} before, {leanA:0.000} after; the outline's change from bearing to bearing {sideB:0.000} before, {sideA:0.000} after; tallest island {tallest:0.0} arc minutes");
        }

        var far = new List<Picture>();
        foreach (int i in new[] { 0, 1, 2, 3 })
        {
            float reach = shapes[i].recipe.OwnLandReach + 30f;
            var row = new List<Picture>();
            foreach (float off in new[] { 90f, 0f, 180f, 270f })
            {
                var eye = IslandShape.Compass(slides[i].bearing + off) * 10000f;
                var a0 = Land2.Outline(shapes[i].Natural, reach, eye, Samples, out float l, out float r);
                var a1 = Land2.Outline(slides[i].Height, reach, eye, Samples, out _, out _);
                row.Add(Land2.Silhouette(a0, r - l, 2.5f, 180, 70, new Color(0.35f, 0.4f, 0.35f)));
                row.Add(Land2.Silhouette(a1, r - l, 2.5f, 180, 70, new Color(0.45f, 0.3f, 0.25f)));
            }
            far.Add(Relief.Row(row, 3));
        }
        Relief.Column(far).Save(Path.Combine(folder, "far-10km.png"));

        var sides = new List<Picture>();
        foreach (int i in new[] { 0, 1, 2 })
        {
            var sl = slides[i];
            var eye = sl.dir * 2000f;
            float peak = shapes[i].recipe.peak;
            sides.Add(Relief.Row(new[] { Land2.View(shapes[i].Natural, eye, 2f, -sl.dir, -2f, 420, 170, 0.5f, 3200f, peak), Land2.View(sl.Height, eye, 2f, -sl.dir, -2f, 420, 170, 0.5f, 3200f, peak) }));
        }
        Relief.Column(sides).Save(Path.Combine(folder, "side-2km.png"));
        var near = new List<Picture>();
        foreach (int i in new[] { 0, 1, 2 })
        {
            var sl = slides[i];
            var eye = sl.dir * (sl.cut + 260f) + sl.side * (sl.valleys[0].at + 40f);
            near.Add(Land2.View(sl.Height, eye, 2f, -sl.dir, -3f, 420, 200, 1f, 1500f, shapes[i].recipe.peak));
        }
        Relief.Column(near).Save(Path.Combine(folder, "valleys.png"));

        if (real == null) return;
        var oahu = Relief.Real(real, "oahu");
        var kohala = Relief.Real(real, "kohala");
        Relief.Row(new[] { oahu.Hillshade(480), kohala.Hillshade(480) }).Save(Path.Combine(folder, "real.png"));
        var oh = Land2.Sampler(oahu);
        var pali = Land2.LatLon(oahu, 21.25f, 21.73f, -158.29f, -157.64f, 21.367f, -157.793f);
        var offKaneohe = Land2.LatLon(oahu, 21.25f, 21.73f, -158.29f, -157.64f, 21.50f, -157.73f);
        var kh = Land2.Sampler(kohala);
        var pololu = Land2.LatLon(kohala, 19.93f, 20.27f, -155.93f, -155.58f, 20.19f, -155.72f);
        var offPololu = Land2.LatLon(kohala, 19.93f, 20.27f, -155.93f, -155.58f, 20.255f, -155.66f);
        Relief.Column(new[] { Land2.View(oh, offKaneohe, 2f, pali - offKaneohe, -1f, 840, 200, 0.9f, 30000f, 1000f), Land2.View(kh, offPololu, 2f, pololu - offPololu, -1f, 840, 200, 0.9f, 30000f, 1500f) }).Save(Path.Combine(folder, "real-side.png"));
    }
}
