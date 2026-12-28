// The lashed ships' one painted skin (HulkSkin, HullPaint; docs/design/studies/city-from-ground/quarters/hulks/light/): from a hundred eyes round a hull nobody sees the sky through her planks, at any level she is laid light; her mean colour is one from 5 m and from 25 m; and what feet meet of the quarter (TownFooting) is light, and stands where the whole shapes stand.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HulkSkinTests
{
    static readonly HulkLandingPlan plan = HulkLanding.Plan;
    static readonly KitThinning[] Levels = { TownLight.Near, TownLight.Plain, TownLight.Middle, TownLight.Skyline, TownLight.Sea };

    static List<KitMesh.Skin> Laid(KitRecipe r, KitThinning by)
    {
        var made = new KitThin(r, by.plain).At(by, new KitShapes());
        return made.outside.SelectMany(o => o.skins.all).Concat(made.shut.all).ToList();
    }

    static bool Meets(Vector3 from, Vector3 way, float reach, Vector3 a, Vector3 b, Vector3 c, out float far)
    {
        Vector3 ab = b - a, ac = c - a, p = Vector3.Cross(way, ac);
        float det = Vector3.Dot(ab, p);
        far = 0f;
        if (Mathf.Abs(det) < 1e-9f) return false;
        var t = from - a;
        float u = Vector3.Dot(t, p) / det;
        if (u < -1e-4f || u > 1.0001f) return false;
        var q = Vector3.Cross(t, ab);
        float v = Vector3.Dot(way, q) / det;
        if (v < -1e-4f || u + v > 1.0001f) return false;
        far = Vector3.Dot(ac, q) / det;
        return far > 0.001f && far <= reach;
    }

    static bool Stopped(List<KitMesh.Skin> skins, Vector3 from, Vector3 to, float past)
    {
        var way = (to - from).normalized;
        float reach = (to - from).magnitude + past;
        foreach (var k in skins)
            for (int f = 0; f < k.triangles.Count; f += 3)
                if (Meets(from, way, reach, k.vertices[k.triangles[f]], k.vertices[k.triangles[f + 1]], k.vertices[k.triangles[f + 2]], out _)) return true;
        return false;
    }

    static IEnumerable<SettlementBuilding> Ships => plan.buildings.Where(b => b.kit is HulkLandingKit.Broadside or HulkLandingKit.HighStern or HulkLandingKit.Flagship);

    const int Doorways = 4;

    [Test]
    public void NoHullShowsTheSkyThroughHerPlanksFromAnyOfAHundredEyes()
    {
        var seen = new System.Collections.Concurrent.ConcurrentBag<string>();
        System.Threading.Tasks.Parallel.ForEach(Ships, b =>
        {
            var h = HulkLandingKit.FormOf(b);
            var gates = HulkLanding.GatesOf(b, h, HulkLanding.Plan);
            var r = HulkLandingKit.Make(b);
            for (int l = 0; l < Levels.Length; l++)
            {
                var skins = Laid(r, Levels[l]);
                int through = 0;
                for (int e = 0; e < 100; e++)
                {
                    float U(int k) => RigShapes.U(b.seed + e, k, 9971);
                    float hand = e % 2 == 0 ? 1f : -1f, s = h.length * (0.03f + 0.93f * U(1)), y = 0.1f + (h.Rail(s) - 0.35f) * U(2), off = 0.6f + 24f * U(3) * U(3);
                    if (gates.Any(g => g.hand == hand && Mathf.Abs(g.at - s) < g.half + 0.3f && y > g.lo - 0.3f)) continue;
                    Vector3 to = h.Skin(s, y, hand), from = to + (h.Out(s, y, hand) + h.fore * (1.4f * (U(4) - 0.5f)) + h.up * (0.5f * (U(5) - 0.4f))).normalized * off;
                    if (Stopped(skins, from, to, 0.35f + 2f * Levels[l].tolerance)) continue;
                    if (++through > Doorways || !Stopped(skins, from, to, h.beam)) seen.Add($"{b.household.name} at level {l}, {s:0.0} m from her stem, {y:0.0} m up, from {off:0.0} m off");
                }
            }
        });
        Assert.IsEmpty(seen, string.Join("\n", seen.Take(20)));
    }

    [Test]
    public void EveryCornerOfTheQuarterAndItsPlaceOnItsPaintingIsANumber()
    {
        var recipes = plan.buildings.Select(b => HulkLandingKit.Make(b)).Concat(TestGroundVillages.Plan(HulkLanding.Key).pieces.Select(p => p.recipe));
        var off = recipes.SelectMany(r => r.grown.Where(g => g.vertices.Concat(g.normals).Any(v => !float.IsFinite(v.sqrMagnitude)) || g.uvs.Any(u => !float.IsFinite(u.sqrMagnitude)) || g.uvs.Count > g.vertices.Count).Select(g => $"{r.type}: {g.look}")).Distinct().ToList();
        Assert.IsEmpty(off, string.Join("; ", off));
    }

    static Vector3 MeanOf(List<KitMesh.Skin> skins)
    {
        var sum = Vector3.zero;
        float all = 0f;
        foreach (var k in skins.Where(k => k.look.StartsWith("kit.hullskin")))
        {
            var painting = KitPaintings.Of(k.look);
            for (int f = 0; f < k.triangles.Count; f += 3)
            {
                int a = k.triangles[f], b = k.triangles[f + 1], c = k.triangles[f + 2];
                float area = Vector3.Cross(k.vertices[b] - k.vertices[a], k.vertices[c] - k.vertices[a]).magnitude * 0.5f;
                int n = Mathf.Clamp(Mathf.CeilToInt(area * 30f), 1, 900);
                for (int i = 0; i < n; i++)
                {
                    float u = Mathf.Sqrt((i + 0.5f) / n), v = Mathf.Repeat((i + 1) * 0.618034f, 1f);
                    var uv = k.UvOf(a) * (1f - u) + k.UvOf(b) * (u * (1f - v)) + k.UvOf(c) * (u * v);
                    var colour = painting?.At(uv.x, uv.y).linear ?? KitMesh.ColourOf(k.look).linear;
                    sum += new Vector3(colour.r, colour.g, colour.b) * (area / n);
                }
                all += area;
            }
        }
        var mean = new Color(sum.x / all, sum.y / all, sum.z / all, 1f).gamma;
        return new Vector3(mean.r, mean.g, mean.b);
    }

    [Test]
    public void AHullIsOneColourFromFiveMetresAndFromTwentyFive()
    {
        var off = Ships.AsParallel().Select(b =>
        {
            var r = HulkLandingKit.Make(b);
            var near = MeanOf(Laid(r, TownLight.Near));
            return (b.household.name, plain: (MeanOf(Laid(r, TownLight.Plain)) - near).magnitude, middle: (MeanOf(Laid(r, TownLight.Middle)) - near).magnitude, far: (MeanOf(Laid(r, TownLight.Skyline)) - near).magnitude);
        }).ToList();
        TestContext.Out?.WriteLine($"most apart: {off.Max(o => o.plain):0.000} past 8 m, {off.Max(o => o.middle):0.000} at 25 m, {off.Max(o => o.far):0.000} past 55 m");
        foreach (var o in off) Assert.That((o.plain, o.middle, o.far), Is.Not.Null.And.Matches<(float plain, float middle, float far)>(v => v.plain < 0.012f && v.middle < 0.012f && v.far < 0.03f), $"{o.name}: {o}");
    }

    [Test]
    public void ALooksColourIsItsPaintingsMean()
    {
        var off = new List<string>();
        foreach (string look in KitPaintings.Looks)
        {
            Color said = CityLooks.SharedSwatch(look).colour, mean = KitPaintings.Of(look).Mean;
            if (new Vector3(said.r - mean.r, said.g - mean.g, said.b - mean.b).magnitude > 0.03f) off.Add($"{look}: said {said}, painted {mean}, by {mean.r / said.r:0.000} {mean.g / said.g:0.000} {mean.b / said.b:0.000}");
        }
        Assert.IsEmpty(off, string.Join("\n", off));
    }

    [Test]
    public void WhatFeetMeetIsLightAndStandsWhereTheWholeStands()
    {
        var ground = TestGrounds.Of(HulkLanding.Key);
        var settlement = TestGroundVillages.Plan(HulkLanding.Key);
        var feet = new TownFooting(settlement, ground.Height);
        int most = settlement.buildings.Max(b => feet.Within(new Vector3(b.at.x, 0f, b.at.y), 60f));
        TestContext.Out?.WriteLine($"for feet: {feet.cells.Values.Sum(k => k.Triangles):n0} in all, {most:n0} within 60 m at most");
        Assert.Less(most, 150000);
        var skins = QuarterPieces.Village(settlement, ground.Height).skins.Where(k => TownFooting.As(k.look) != null).ToList();
        var cut = new Dictionary<Vector2Int, KitMesh.Skin>();
        foreach (var k in skins)
            for (int f = 0; f < k.triangles.Count; f += 3)
            {
                Vector3 a = k.vertices[k.triangles[f]], b = k.vertices[k.triangles[f + 1]], c = k.vertices[k.triangles[f + 2]];
                Vector2Int lo = KitMesh.CellAt(Vector3.Min(a, Vector3.Min(b, c)), 4f), hi = KitMesh.CellAt(Vector3.Max(a, Vector3.Max(b, c)), 4f);
                for (int x = lo.x; x <= hi.x; x++)
                    for (int z = lo.y; z <= hi.y; z++)
                    {
                        if (!cut.TryGetValue(new Vector2Int(x, z), out var into)) cut[new Vector2Int(x, z)] = into = new KitMesh.Skin("whole");
                        foreach (var p in new[] { a, b, c }) { into.triangles.Add(into.vertices.Count); into.vertices.Add(p); }
                    }
            }
        static float Up(IEnumerable<KitMesh.Skin> skins, Vector3 from)
        {
            float least = 9f;
            foreach (var k in skins)
                for (int f = 0; f < k.triangles.Count; f += 3)
                    if (Meets(from, Vector3.down, least, k.vertices[k.triangles[f]], k.vertices[k.triangles[f + 1]], k.vertices[k.triangles[f + 2]], out float far)) least = far;
            return from.y - least;
        }
        var stands = plan.ways.Where(w => w.Afloat).SelectMany(w => Enumerable.Range(1, (int)HulkLanding.LengthOf(w.line)).Select(s => (w.name, at: HulkLanding.Along(w.line, s, out _), up: HulkLandingWorks.Level(w, s)))).Where((_, i) => i % 3 == 0).ToList();
        var off = stands.AsParallel().Select(s =>
        {
            var from = new Vector3(s.at.x, s.up + 0.9f, s.at.y);
            var cells = feet.cells.Where(c => Mathf.Abs((c.Key.x + 0.5f) * TownFooting.Cell - from.x) < TownFooting.Cell * 1.5f && Mathf.Abs((c.Key.y + 0.5f) * TownFooting.Cell - from.z) < TownFooting.Cell * 1.5f).Select(c => c.Value);
            float whole = Up(new[] { cut[KitMesh.CellAt(from, 4f)] }, from);
            return (s.name, s.at, by: Mathf.Abs(Up(cells, from) - whole), met: Mathf.Abs(whole - s.up) < 0.5f);
        }).OrderByDescending(o => o.by).ToList();
        TestContext.Out?.WriteLine($"{off.Count} places, worst {off[0].by:0.000} m on {off[0].name} at {off[0].at}");
        Assert.Greater(off.Count(o => o.met), off.Count * 0.95f, "the whole shapes have a deck where the ways are");
        Assert.Less(off.Count(o => o.by > 0.1f), off.Count / 50, string.Join("; ", off.Take(6).Select(o => $"{o.name} {o.at}: {o.by:0.00}")));
    }
}
