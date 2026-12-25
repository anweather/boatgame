// The mountain test ground (C143's biome grounds): its tarn fills its cirque and spills only to the stream, its crest is a sharp arete with a horn, its talus rests at its angle of repose under the walls, its stream runs downhill from the tarn through the terminal moraine's breach, its moraines stand as ridges, the quarter's site is near-flat dry ground by the stream, what covers it follows the ground, and what lies and grows on it stands where its causes put it, unevenly, the same every time.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class MountainGroundTests
{
    static readonly MountainGroundScatter scatter = MountainGroundScatter.Make();

    [Test]
    public void TheTarnFillsItsCirqueUnderTheHeadwallAndSpillsOnlyToItsStream()
    {
        int wet = 0;
        float deepest = 0f;
        for (int z = 0; z <= (int)MountainGround.Size; z++)
            for (int x = 0; x <= (int)MountainGround.Size; x++)
            {
                if (!MountainGround.InTarn(x, z)) continue;
                wet++;
                deepest = Mathf.Max(deepest, MountainGround.TarnLevel - MountainGround.Height(x, z));
                Assert.IsTrue(MountainGround.InTarnReach(x, z), $"{x}, {z}: the tarn stays in its basin");
            }
        float headwall = 0f;
        for (float r = 60f; r < 260f; r += 1f) headwall = Mathf.Max(headwall, MountainGround.Height(MountainGround.Tarn.x, MountainGround.Tarn.y - r));
        TestContext.Out?.WriteLine($"the tarn {wet} m2, {deepest:0.0} m deep; the headwall south of it {headwall - MountainGround.TarnLevel:0} m over it");
        Assert.That(wet, Is.InRange(4000, 16000), "a tarn, not a pond or a lake");
        Assert.Greater(deepest, 6f, "overdeepened by the ice");
        Assert.Greater(headwall, MountainGround.TarnLevel + 150f, "under a headwall");
        var outlet = MountainGround.StreamLine.At(70f);
        Assert.Less(MountainGround.WaterAt(outlet.x, outlet.y), MountainGround.TarnLevel, "its stream leaves it lower");
        for (float a = 0f; a < 360f; a += 5f)
        {
            var dir = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad));
            float highest = float.MinValue;
            for (float r = 40f; r < 90f; r += 1f)
            {
                var p = MountainGround.Tarn + dir * r;
                if (MountainGround.StreamAt(p.x, p.y).from < 4f) { highest = float.MaxValue; break; }
                highest = Mathf.Max(highest, MountainGround.Height(p.x, p.y));
            }
            Assert.Greater(highest, MountainGround.TarnLevel, $"bearing {a}: closed but where its stream leaves");
        }
    }

    [Test]
    public void ItsCrestIsASharpAreteWithColsAndAHorn()
    {
        var crests = new List<float>();
        int sharp = 0, rays = 0;
        for (float a = 100f; a <= 260f; a += 4f)
        {
            var dir = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad));
            float best = float.MinValue, at = 0f;
            for (float r = 120f; r < 300f; r += 1f)
            {
                var p = MountainGround.Cirque + dir * r;
                float h = MountainGround.Height(p.x, p.y);
                if (h > best) { best = h; at = r; }
            }
            var top = MountainGround.Cirque + dir * at;
            var inner = MountainGround.Cirque + dir * (at - 12f);
            var outer = MountainGround.Cirque + dir * (at + 12f);
            rays++;
            if ((best - MountainGround.Height(inner.x, inner.y)) / 12f > 0.8f && (best - MountainGround.Height(outer.x, outer.y)) / 12f > 0.8f) sharp++;
            crests.Add(best);
        }
        crests.Sort();
        float median = crests[crests.Count / 2], lowest = crests[0], horn = 0f;
        for (float dz = -50f; dz <= 50f; dz += 1f)
            for (float dx = -50f; dx <= 50f; dx += 1f) horn = Mathf.Max(horn, MountainGround.Height(MountainGround.Horn.x + dx, MountainGround.Horn.y + dz));
        TestContext.Out?.WriteLine($"the crest: {sharp} of {rays} bearings sharp, lowest col {lowest:0} m, median {median:0} m, the horn {horn:0} m");
        Assert.Greater(sharp, rays * 0.7f, "a knife edge, steep both sides");
        Assert.Greater(median, MountainGround.TarnLevel + 170f);
        Assert.Less(lowest, median - 25f, "cols cut into it");
        Assert.Greater(horn, median + 40f, "a horn stands over it");
    }

    [Test]
    public void TalusRestsAtItsAngleUnderTheWalls()
    {
        var slopes = new List<float>();
        float volume = 0f;
        for (float z = 2f; z < MountainGround.Size - 2f; z += 2f)
            for (float x = 2f; x < MountainGround.Size - 2f; x += 2f)
            {
                float t = MountainGround.Talus(x, z);
                if (t > 0f) volume += t * 4f;
                if (t > 3f) slopes.Add(MountainGround.Slope(x, z));
            }
        slopes.Sort();
        float middle = slopes[slopes.Count / 2], high = slopes[slopes.Count * 95 / 100];
        TestContext.Out?.WriteLine($"talus {volume / 1000f:0} thousand m3; over 3 m deep at {slopes.Count * 4} m2, its slope middle {middle:0.00}, 95th percentile {high:0.00}");
        Assert.Greater(volume, 50000f, "the walls have shed rock");
        Assert.That(middle, Is.InRange(0.45f, MountainGround.Repose + 0.05f), "at its angle of repose");
        Assert.Less(high, 1.0f, "never a cliff of loose rock");
    }

    [Test]
    public void ItsStreamRunsDownhillFromTheTarnThroughTheTerminalMorainesBreach()
    {
        var line = MountainGround.StreamLine;
        float last = float.MaxValue, first = 0f;
        Vector2 end = Vector2.zero;
        for (float t = 60f; t < line.Length; t += 2f)
        {
            var p = line.At(t);
            if (p.y > MountainGround.Size) { end = p; break; }
            float w = MountainGround.StreamAt(p.x, p.y).surface;
            if (first == 0f) first = w;
            Assert.LessOrEqual(w, last + 1e-3f, $"{t:0} m along: downhill");
            Assert.Less(MountainGround.Height(p.x, p.y), w, $"{t:0} m along: water in its bed");
            last = w;
        }
        TestContext.Out?.WriteLine($"the stream from {first:0.0} m to {last:0.0} m, leaving at {end}");
        Assert.LessOrEqual(first, MountainGround.TarnLevel);
        Assert.Greater(end.y, MountainGround.Size, "it runs off the north edge");
        float crestHere = 0f;
        for (float o = -40f; o <= 40f; o += 80f)
        {
            float best = 0f;
            for (float s = 340f; s < 400f; s += 1f)
            {
                var p = MountainGround.OnValley(s, o);
                best = Mathf.Max(best, MountainGround.Height(p.x, p.y));
            }
            crestHere += best / 2f;
        }
        float benchHeight = MountainGround.Height(MountainGround.Site.x, MountainGround.Site.y);
        TestContext.Out?.WriteLine($"the terminal moraine's crest {crestHere - benchHeight:0.0} m over the bench, the water through its breach {last:0.0} m");
        Assert.Greater(crestHere, benchHeight + 5f, "the terminal moraine stands across the valley");
        var breach = MountainGround.StreamLine.At(FindAlong(375f));
        Assert.Less(MountainGround.WaterAt(breach.x, breach.y), benchHeight - 1f, "the stream has cut through it, below the bench");
    }

    static float FindAlong(float s)
    {
        var line = MountainGround.StreamLine;
        var target = MountainGround.OnValley(s, 0f);
        float best = float.MaxValue, at = 0f;
        for (float t = 0f; t < line.Length; t += 1f)
        {
            float d = Mathf.Abs(line.At(t).y - target.y);
            if (d < best) { best = d; at = t; }
        }
        return at;
    }

    [Test]
    public void LateralMorainesStandAsRidgesAlongTheBench()
    {
        int ridges = 0, counted = 0;
        for (float s = 190f; s <= 340f; s += 10f)
            for (float side = -1f; side <= 1f; side += 2f)
            {
                counted++;
                bool ridge = false;
                for (float o = 35f; o < 95f && !ridge; o += 1f)
                {
                    float here = At(s, side * o), inner = At(s, side * (o - 8f));
                    if (here < inner + 3f) continue;
                    for (float back = 3f; back < 16f; back += 1f)
                        if (At(s, side * (o + back)) < here - 0.5f) ridge = true;
                }
                if (ridge) ridges++;
            }
        TestContext.Out?.WriteLine($"{ridges} of {counted} cross-sections cross a lateral moraine with a trough behind it");
        Assert.Greater(ridges, counted / 2, "ridges, not a step against the wall");
        Assert.Less(ridges, counted, "breached in places");
    }

    static float At(float s, float o)
    {
        var p = MountainGround.OnValley(s, o);
        return MountainGround.Height(p.x, p.y);
    }

    [Test]
    public void TheQuartersSiteIsNearFlatDryGroundByTheStream()
    {
        var site = MountainGround.Site;
        float steepest = 0f, lo = float.MaxValue, hi = float.MinValue, dryest = float.MaxValue;
        int grass = 0, points = 0;
        for (float dz = -12f; dz <= 12f; dz += 1f)
            for (float dx = -12f; dx <= 12f; dx += 1f)
            {
                if (dx * dx + dz * dz > 144f) continue;
                float x = site.x + dx, z = site.y + dz, h = MountainGround.Height(x, z);
                points++;
                steepest = Mathf.Max(steepest, MountainGround.Slope(x, z));
                lo = Mathf.Min(lo, h);
                hi = Mathf.Max(hi, h);
                dryest = Mathf.Min(dryest, h - MountainGround.WaterAt(x, z));
                if (MountainGround.Cover(x, z) == MountainCover.Grass) grass++;
            }
        var r = MountainGround.StreamAt(site.x, site.y);
        TestContext.Out?.WriteLine($"the site: steepest {steepest:0.000}, {hi - lo:0.00} m from lowest to highest, {r.from:0} m from the stream, {h(site) - r.surface:0.0} m over it, {grass} of {points} points grass");
        Assert.Less(steepest, 0.06f, "near-flat");
        Assert.Less(hi - lo, 1.2f);
        Assert.Greater(dryest, 1f, "dry above the water");
        Assert.Less(r.from, 35f, "by the stream");
        Assert.Greater(grass, points * 0.8f, "meadow");
    }

    static float h(Vector2 p) => MountainGround.Height(p.x, p.y);

    [Test]
    public void WhatCoversTheGroundFollowsIt()
    {
        int snowLow = 0, snow = 0, water = 0, waterAway = 0, steepRock = 0, steep = 0;
        for (float z = 1f; z < MountainGround.Size; z += 3f)
            for (float x = 1f; x < MountainGround.Size; x += 3f)
            {
                float height = MountainGround.Height(x, z), slope = MountainGround.Slope(x, z);
                var cover = MountainGround.Cover(x, z);
                if (cover == MountainCover.Snow)
                {
                    snow++;
                    if (height < 104f) snowLow++;
                }
                if (cover == MountainCover.Water)
                {
                    water++;
                    if (!MountainGround.InTarn(x, z) && MountainGround.StreamAt(x, z).from > 15f) waterAway++;
                }
                if (slope > 1.3f && height > 150f)
                {
                    steep++;
                    if (cover == MountainCover.Rock) steepRock++;
                }
            }
        TestContext.Out?.WriteLine($"snow {snow} points ({snowLow} under 104 m), water {water} ({waterAway} away from the tarn and the stream), rock on {steepRock} of {steep} high crags");
        Assert.Greater(snow, 200, "snow above and in the shade");
        Assert.AreEqual(0, snowLow, "no snow on the floor");
        Assert.AreEqual(0, waterAway, "water only in the tarn and the stream");
        Assert.Greater(steepRock, steep * 0.8f, "the crags are bare rock");
    }

    [Test]
    public void TreesMarkATreelineAndStandOnlyWhereTheyCanGrow()
    {
        float lowest = float.MaxValue, highest = float.MinValue, spruce = 0f, krumm = 0f;
        int spruces = 0, krumms = 0;
        foreach (var t in scatter.trees)
        {
            lowest = Mathf.Min(lowest, t.at.y);
            highest = Mathf.Max(highest, t.at.y);
            var cover = MountainGround.Cover(t.at.x, t.at.z);
            Assert.AreNotEqual(MountainCover.Water, cover);
            Assert.AreNotEqual(MountainCover.Snow, cover);
            Assert.AreNotEqual(MountainCover.Scree, cover, $"no tree on live scree at {t.at}");
            if (t.kind == MountainTreeKind.Spruce) { spruce += t.at.y; spruces++; }
            if (t.kind == MountainTreeKind.Krummholz) { krumm += t.at.y; krumms++; Assert.Less(t.high, 2.5f); }
        }
        TestContext.Out?.WriteLine($"{scatter.trees.Count} trees from {lowest:0} to {highest:0} m; spruce at {spruce / spruces:0} m on average, krummholz at {krumm / Mathf.Max(1, krumms):0} m ({krumms})");
        Assert.Greater(scatter.trees.Count, 600, "a forest band");
        Assert.LessOrEqual(highest, MountainGround.TreesTo + 4f, "a treeline");
        Assert.Greater(krumms, 10, "wind-pressed trees at the line");
        Assert.Greater(krumm / krumms, spruce / spruces + 15f, "the tall trees low, the stunted ones high");
        int onSite = 0;
        foreach (var t in scatter.trees)
            if (Vector2.Distance(new Vector2(t.at.x, t.at.z), MountainGround.Site) < 12f) onSite++;
        Assert.AreEqual(0, onSite, "the site is open meadow");
    }

    [Test]
    public void StonesLieWhereTheyFellSortedByTheirFallAndNothingIsEvenlySpaced()
    {
        float toe = 0f, upper = 0f;
        int toes = 0, uppers = 0;
        var sizes = new List<float>();
        foreach (var s in scatter.stones)
        {
            sizes.Add(s.size);
            if (MountainGround.Talus(s.at.x, s.at.z) < 0.5f) continue;
            float slope = MountainGround.Slope(s.at.x, s.at.z);
            if (slope < 0.3f) { toe += s.size; toes++; }
            else if (slope > 0.55f) { upper += s.size; uppers++; }
        }
        sizes.Sort();
        TestContext.Out?.WriteLine($"{scatter.stones.Count} stones, {scatter.tufts.Count} tufts; on the talus the toe's stones {toe / toes:0.00} m on average, the upper slope's {upper / uppers:0.00} m");
        Assert.Greater(toe / toes, upper / uppers * 1.3f, "the biggest blocks roll farthest");
        Assert.Greater(sizes[sizes.Count * 99 / 100], sizes[sizes.Count / 2] * 3f, "many small stones, a few large");

        var gaps = new List<float>();
        for (int i = 0; i < scatter.trees.Count; i += 3)
        {
            var a = scatter.trees[i].at;
            float best = float.MaxValue;
            foreach (var b in scatter.trees)
            {
                if (b.at == a) continue;
                best = Mathf.Min(best, Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.at.x, b.at.z)));
            }
            gaps.Add(best);
        }
        float mean = 0f, squares = 0f;
        foreach (var g in gaps) { mean += g; squares += g * g; }
        mean /= gaps.Count;
        float spread = Mathf.Sqrt(squares / gaps.Count - mean * mean) / mean;
        TestContext.Out?.WriteLine($"a tree's nearest neighbour {mean:0.0} m on average, varying by {spread:0.00} of it");
        Assert.Greater(spread, 0.3f, "in groves and glades, not planted");

        var again = MountainGroundScatter.Make();
        Assert.AreEqual(scatter.stones.Count, again.stones.Count);
        Assert.AreEqual(scatter.trees.Count, again.trees.Count);
        Assert.AreEqual(scatter.tufts[100].at, again.tufts[100].at, "fixed, no seed");
    }
}
