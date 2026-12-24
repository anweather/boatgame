// The islands' outlines asked by numbers (#1274): how big they stand from 1 to 20 km, how alike they are, which kinds repeat themselves, from how far each has something to know it by, how often a crew that has seen one near picks it out among four, and how often a crew under way has two alike in sight.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class Numbers
{
    public const float AlikeFrom = 0.78f, AlikeStanding = 0.8f, CannotSay = 0.05f, ColourAlike = 6f, StandsOutWide = 15f, StandsOutTall = 4f;
    public static readonly float[] Ranges = { 1000f, 1750f, 2500f, 3500f, 5000f, 7000f, 10000f, 14000f, 20000f };
    const int Ways = 8;

    public static float Median(IEnumerable<float> of, float at = 0.5f)
    {
        var s = of.OrderBy(v => v).ToList();
        return s.Count == 0 ? 0f : s[Math.Min(s.Count - 1, (int)(at * s.Count))];
    }

    static string Kind(Isle i) => $"{i.placed.recipe.form}";

    static string Pc(double v) => $"{100 * v:0}%";

    public static string Say(List<Isle> isles, string name)
    {
        var o = new StringBuilder();
        var noon = Lit.Noon();
        var outlines = new ConcurrentDictionary<(Isle, float, int), Outline>();
        var hues = new ConcurrentDictionary<(Isle, float), Vector3>();
        Work.Each(isles, i =>
        {
            foreach (float d in Ranges)
            {
                for (int b = 0; b < Ways; b++) outlines[(i, d, b)] = Outline.Of(i.At(d), d, b * 45f);
                hues[(i, d)] = Look.Hue(i.At(d), d, 180f, noon);
            }
        });
        o.AppendLine($"## {name}: {isles.Count} islands").AppendLine();
        o.AppendLine("| from | in sight (1 pixel or more) | tall, pixels, median (tenth, ninth tenth) of those in sight | wide, pixels | tall enough to have a shape (4 pixels) |").AppendLine("|---|---|---|---|---|");
        foreach (float d in Program.Asked)
        {
            var all = isles.SelectMany(i => Enumerable.Range(0, Ways).Select(b => outlines[(i, d, b)])).ToList();
            var seen = all.Where(x => x.top >= 1f).ToList();
            string Three(Func<Outline, float> f) => $"{Median(seen.Select(f)):0} ({Median(seen.Select(f), 0.1f):0}, {Median(seen.Select(f), 0.9f):0})";
            o.AppendLine($"| {d / 1000f:0.#} km | {Pc(seen.Count / (double)all.Count)} | {Three(x => x.top)} | {Three(x => x.Width)} | {Pc(all.Count(x => x.top >= Tells.Least) / (double)all.Count)} |");
        }
        o.AppendLine();
        Repeats(o, isles, outlines, hues);
        KnownBy(o, isles, outlines, hues);
        Picked(o, isles);
        return o.ToString();
    }

    static void Repeats(StringBuilder o, List<Isle> isles, ConcurrentDictionary<(Isle, float, int), Outline> outlines, ConcurrentDictionary<(Isle, float), Vector3> hues)
    {
        const float From = 5000f;
        var seen = isles.Where(i => outlines[(i, From, 0)].top >= Tells.Least).ToList();
        var pairs = new List<(int a, int b)>();
        for (int a = 0; a < seen.Count; a++)
            for (int b = a + 1; b < seen.Count; b++) pairs.Add((a, b));
        var alike = new float[pairs.Count];
        Work.Each(Enumerable.Range(0, pairs.Count).ToList(), k => alike[k] = Outline.Alike(outlines[(seen[pairs[k].a], From, 0)], outlines[(seen[pairs[k].b], From, 0)]));
        bool Coloured(int k) => (hues[(seen[pairs[k].a], From)] - hues[(seen[pairs[k].b], From)]).magnitude < ColourAlike;
        int shapes = alike.Count(v => v >= AlikeFrom), both = Enumerable.Range(0, pairs.Count).Count(k => alike[k] >= AlikeFrom && Coloured(k));
        var twin = new HashSet<Isle>();
        for (int k = 0; k < pairs.Count; k++)
            if (alike[k] >= AlikeFrom && Coloured(k))
            {
                twin.Add(seen[pairs[k].a]);
                twin.Add(seen[pairs[k].b]);
            }
        o.AppendLine($"Any two of the {seen.Count} with a shape from 5 km: likeness median {Median(alike):0.00}, ninth tenth {Median(alike, 0.9f):0.00}; alike in outline {100.0 * shapes / pairs.Count:0.0}% of pairs, in outline and colour {100.0 * both / pairs.Count:0.0}%; islands with a twin in both among them {Pc(twin.Count / (double)Math.Max(1, seen.Count))}.").AppendLine();
        o.AppendLine("| landform | islands with a shape from 5 km | two of the kind alike in outline | median likeness |").AppendLine("|---|---|---|---|");
        foreach (var kind in seen.GroupBy(Kind).OrderByDescending(g => g.Count()))
        {
            var own = Enumerable.Range(0, pairs.Count).Where(k => Kind(seen[pairs[k].a]) == kind.Key && Kind(seen[pairs[k].b]) == kind.Key).Select(k => alike[k]).ToList();
            if (own.Count > 0) o.AppendLine($"| {kind.Key} | {kind.Count()} | {Pc(own.Count(v => v >= AlikeFrom) / (double)own.Count)} | {Median(own):0.00} |");
        }
        o.AppendLine();
    }

    static void KnownBy(StringBuilder o, List<Isle> isles, ConcurrentDictionary<(Isle, float, int), Outline> outlines, ConcurrentDictionary<(Isle, float), Vector3> hues)
    {
        o.AppendLine("| from | a peak | a notch | a cliff at one end | a flat top | any of these | a colour of its own |").AppendLine("|---|---|---|---|---|---|---|");
        var furthest = isles.ToDictionary(i => i, _ => 0f);
        foreach (float d in Ranges)
        {
            var count = new double[4];
            double any = 0, colour = 0;
            var mean = isles.Aggregate(Vector3.zero, (s, i) => s + hues[(i, d)]) / isles.Count;
            foreach (var i in isles)
            {
                int ways = 0;
                for (int b = 0; b < Ways; b++)
                {
                    var t = Tells.Of(outlines[(i, d, b)]);
                    for (int k = 0; k < 4; k++) if (t[k]) count[k]++;
                    if (Tells.Any(t)) ways++;
                }
                any += ways;
                if (ways * 2 >= Ways) furthest[i] = d;
                if (outlines[(i, d, 0)].top >= 2f && (hues[(i, d)] - mean).magnitude >= Tells.OwnColour) colour++;
            }
            double all = isles.Count * Ways;
            o.AppendLine($"| {d / 1000f:0.##} km | {string.Join(" | ", count.Select(c => Pc(c / all)))} | {Pc(any / all)} | {Pc(colour / isles.Count)} |");
        }
        o.AppendLine();
        foreach (var group in new (string name, Func<Isle, bool> of)[] { ("all", _ => true), ("medium or larger", Marked), ("smaller", i => !Marked(i)) })
        {
            var f = isles.Where(group.of).Select(i => furthest[i]).ToList();
            if (f.Count > 0) o.AppendLine($"- {group.name} ({f.Count}): something to know it by from half the ways round or more, out to a median of {Median(f) / 1000f:0.##} km (a quarter of them to {Median(f, 0.75f) / 1000f:0.##} km); nothing even from 1 km {Pc(f.Count(v => v == 0f) / (double)f.Count)}.");
        }
        o.AppendLine();
    }

    public static bool Marked(Isle i) => i.placed.recipe.scale >= IslandScale.Medium;

    public const int Four = 4;

    static void Picked(StringBuilder o, List<Isle> isles)
    {
        PickedBy(o, isles, "by its whole outline", Outline.Alike);
        PickedBy(o, isles, "by its whole outline and what stands out of it, half and half", Outline.AlikeByWhatStandsOut);
    }

    static void PickedBy(StringBuilder o, List<Isle> isles, string by, Func<Outline, Outline, float> alike)
    {
        o.AppendLine($"A crew that saw an island from 1 km picks it out {by}, among four (itself and the three islands of the sample nearest its size, of its own seed), seen from within 20 degrees of the same side and from a quarter round; chance is 25%:").AppendLine();
        o.AppendLine("| from | medium or larger, same side | a quarter round | all, same side |").AppendLine("|---|---|---|---|");
        float Size(Isle i) => Mathf.Log(i.placed.recipe.radius * i.placed.recipe.stretch);
        var known = new ConcurrentDictionary<Isle, Outline>();
        Work.Each(isles, i => known[i] = Outline.Of(i.coarse, 5000f, 0f, false));
        var fours = isles.ToDictionary(i => i, i => new[] { i }.Concat(isles.Where(x => x != i && x.world.seed == i.world.seed).OrderBy(x => Mathf.Abs(Size(x) - Size(i))).Take(Four - 1)).ToList());
        var kinds = new List<string>();
        foreach (float d in Ranges.Where(v => v >= 2500f))
        {
            var ofKind = new ConcurrentBag<(MarkKind kind, bool round, float right)>();
            var right = new ConcurrentBag<(bool big, bool round, float right)>();
            Work.Each(isles, i =>
            {
                foreach (float turn in new[] { -20f, 20f, 90f, -90f })
                {
                    var scores = fours[i].Select(x => (x, s: Outline.Of(x.At(d), d, turn))).Select(x => x.s.top < 1f ? 0f : alike(known[i].Scaled(5000f / d), x.s)).ToList();
                    bool seen = Outline.Of(i.At(d), d, turn).top >= 1f;
                    int close = scores.Count(v => v >= scores.Max() - CannotSay);
                    float got = !seen ? 1f / Four : scores[0] >= scores.Max() - CannotSay ? 1f / close : 0f;
                    if (i.mark != null) ofKind.Add((i.mark.kind, Mathf.Abs(turn) > 45f, got));
                    right.Add((Marked(i), Mathf.Abs(turn) > 45f, got));
                }
            });
            if (d == 5000f) foreach (var x in ofKind.GroupBy(x => x.kind).OrderBy(g => g.Key)) kinds.Add($"{x.Key} {Pc(x.Where(y => !y.round).Average(y => y.right))} and {Pc(x.Where(y => y.round).Average(y => y.right))} of {x.Count() / 4}");
            string Of(Func<(bool big, bool round, float right), bool> w) => Pc(right.Where(w).Average(x => x.right));
            o.AppendLine($"| {d / 1000f:0.##} km | {Of(x => x.big && !x.round)} | {Of(x => x.big && x.round)} | {Of(x => !x.round)} |");
        }
        if (kinds.Count > 0) o.AppendLine().AppendLine("By mark, from 5 km, the same side and a quarter round: " + string.Join("; ", kinds) + ".");
        o.AppendLine();
    }

    const float Every = 4000f, Farthest = 24000f, Ashore = 300f;

    public static string OnTheWays(List<World1> worlds, Func<World1, PlacedIsland, Isle> made)
    {
        var o = new StringBuilder();
        o.AppendLine($"Along every sea lane's way and from home to the nearest great city, a look round every {Every / 1000f:0} km, the great cities' islands left out (an island stands out from {StandsOutTall:0} pixels tall and {StandsOutWide:0} wide):").AppendLine();
        o.AppendLine("| seed | looks | standing out, median | looks with two or more | with two alike in outline | in outline and colour | alike in what stands out too | alike pairs' landforms, the commonest |").AppendLine("|---|---|---|---|---|---|---|---|");
        var noon = Lit.Noon();
        var all = new List<(int out2, bool shape, bool both, bool standing)>();
        foreach (var w in worlds)
        {
            var eyes = new List<Vector2>();
            foreach (var lane in w.sites.lanes)
                if (lane.way != null) eyes.AddRange(lane.way.Points(Every));
            var port = w.sites.cityKeys.Select(k => w.sites.CentreOf(k)).OrderBy(c => World.Distance(c, World.HomeCentre)).First();
            var way = World.Offset(World.HomeCentre, port);
            for (float t = 1000f; t < way.magnitude; t += Every) eyes.Add(World.HomeCentre + way.normalized * t);
            var isles = w.placed.Where(p => !w.sites.cityKeys.Contains(p.key)).ToList();
            var near = eyes.Select(e => isles.Where(p => World.Distance(e, p.centre) is var d && d < Farthest && d > p.recipe.LandReach * 0.8f + Ashore && Outline.RowOver(p.recipe.peak * 1.5f + 40f, d) >= StandsOutTall).ToList()).ToList();
            var needed = near.SelectMany(x => x).Distinct().ToList();
            var byKey = new ConcurrentDictionary<int, Isle>();
            Work.Each(needed, p => byKey[p.key] = made(w, p));
            var looks = new (int out2, bool shape, bool both, bool standing)[eyes.Count];
            var kinds = new ConcurrentBag<string>();
            Work.Each(Enumerable.Range(0, eyes.Count).ToList(), k =>
            {
                var seen = new List<(Outline o, Vector3 hue, Isle i)>();
                foreach (var p in near[k])
                {
                    var off = World.Offset(p.centre, eyes[k]);
                    float d = off.magnitude, bearing = IslandShape.Bearing(off);
                    var i = byKey[p.key];
                    var line = Outline.Of(i.At(d), d, bearing);
                    if (line.top >= StandsOutTall && line.Width >= StandsOutWide) seen.Add((line, Look.Hue(i.At(d), d, bearing, noon), i));
                }
                bool shape = false, both = false, standing = false;
                for (int a = 0; a < seen.Count; a++)
                    for (int b = a + 1; b < seen.Count; b++)
                    {
                        standing |= Outline.AlikeByWhatStandsOut(seen[a].o, seen[b].o) >= AlikeStanding;
                        if (Outline.Alike(seen[a].o, seen[b].o) < AlikeFrom) continue;
                        shape = true;
                        kinds.Add(string.Join(" and ", new[] { Kind(seen[a].i), Kind(seen[b].i) }.OrderBy(x => x)));
                        both |= (seen[a].hue - seen[b].hue).magnitude < ColourAlike;
                    }
                looks[k] = (seen.Count, shape, both, standing);
            });
            all.AddRange(looks);
            var common = string.Join(", ", kinds.GroupBy(x => x).OrderByDescending(g => g.Count()).Take(3).Select(g => $"{g.Key} {g.Count()}"));
            o.AppendLine($"| {w.seed} | {looks.Length} | {Median(looks.Select(l => (float)l.out2)):0} | {Pc(looks.Average(l => l.out2 >= 2 ? 1.0 : 0))} | {Pc(looks.Average(l => l.shape ? 1.0 : 0))} | {Pc(looks.Average(l => l.both ? 1.0 : 0))} | {Pc(looks.Average(l => l.standing ? 1.0 : 0))} | {common} |");
        }
        o.AppendLine($"| all | {all.Count} | {Median(all.Select(l => (float)l.out2)):0} | {Pc(all.Average(l => l.out2 >= 2 ? 1.0 : 0))} | {Pc(all.Average(l => l.shape ? 1.0 : 0))} | {Pc(all.Average(l => l.both ? 1.0 : 0))} | {Pc(all.Average(l => l.standing ? 1.0 : 0))} | |").AppendLine();
        return o.ToString();
    }
}
