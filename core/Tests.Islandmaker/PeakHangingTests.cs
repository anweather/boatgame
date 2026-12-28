// The hanging side of the city above the clouds (docs/design/studies/city-from-ground/quarters/peak/): 30 to 45 buildings, about a third on ledges, on stilts and on ropes, none on another or in a way; what holds each up ends in rock; rock where one walks on rock and room for a head over it; nothing under the lift, the street and the Lip but air down to the cloud.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PeakHangingTests
{
    const float Cloud = -640f;
    static readonly IReadOnlyList<SettlementBuilding> homes = PeakHanging.Buildings;

    static (Vector2 lo, Vector2 hi) Plot(SettlementBuilding b, float by = 0f)
    {
        Vector2 a = b.Across * (b.wide * 0.5f + by), f = b.front * (b.deep * 0.5f + by), half = new(Mathf.Abs(a.x) + Mathf.Abs(f.x), Mathf.Abs(a.y) + Mathf.Abs(f.y));
        return (b.at - half, b.at + half);
    }

    static IEnumerable<Vector3> Along(PeakWay w, float each = 0.5f)
    {
        for (int i = 1; i < w.line.Length; i++)
        {
            int n = Mathf.CeilToInt((w.line[i] - w.line[i - 1]).magnitude / each);
            for (int k = 0; k <= n; k++) yield return Vector3.Lerp(w.line[i - 1], w.line[i], k / (float)n);
        }
    }

    [Test]
    public void AThirdStandOnLedgesAThirdOnStiltsAThirdHang()
    {
        int hung = homes.Count(PeakHangingKit.Hangs), stilts = homes.Count(PeakHangingKit.Stands), ledges = homes.Count - hung - stilts;
        TestContext.Out?.WriteLine($"{ledges} on ledges, {stilts} on stilts, {hung} hung");
        Assert.That(homes.Count, Is.InRange(30, 45));
        foreach (int many in new[] { hung, stilts, ledges }) Assert.That(many / (float)homes.Count, Is.InRange(0.22f, 0.48f));
        Assert.AreEqual(homes.Count, homes.Select(b => b.household.name).Distinct().Count());
    }

    [Test]
    public void NoHouseStandsOnAnotherOrInAWay()
    {
        var wrong = new List<string>();
        for (int i = 0; i < homes.Count; i++)
        {
            var (lo, hi) = Plot(homes[i]);
            float low = homes[i].floor, high = low + homes[i].eaves;
            for (int j = i + 1; j < homes.Count; j++)
            {
                var (a, b) = Plot(homes[j]);
                if (lo.x < b.x && hi.x > a.x && lo.y < b.y && hi.y > a.y && low < homes[j].floor + homes[j].eaves && high > homes[j].floor) wrong.Add($"{homes[i].household.name} on {homes[j].household.name}");
            }
            foreach (var w in PeakWays.All)
                if (Along(w).Any(p => p.x > lo.x - 0.2f && p.x < hi.x + 0.2f && p.z > lo.y - 0.2f && p.z < hi.y + 0.2f && p.y + 1.9f > low && p.y < high)) wrong.Add($"{homes[i].household.name} in {w.name}");
        }
        Assert.IsEmpty(wrong, string.Join("; ", wrong));
    }

    [Test]
    public void WhatHoldsAHouseEndsInRock()
    {
        foreach (var b in homes)
        {
            var (corner, turn) = MadePlace.Upright(b);
            Vector3 At(float x, float y, float z) => corner + turn * new Vector3(x, y, z);
            if (PeakHangingKit.Hangs(b))
                foreach (float x in new[] { 0.12f, b.wide - 0.12f })
                {
                    var tip = At(x, b.eaves + PeakHangingKit.BeamsUp, b.deep + 0.55f);
                    float face = PeakRock.FaceAt(tip.x, tip.y, tip.z);
                    Assert.Less(face - tip.z, 14f, $"{b.household.name}'s beam reaches no rock");
                    Assert.Greater(PeakRock.Rock(new Vector3(tip.x, tip.y - 0.1f, face + 0.9f)), 0f, $"{b.household.name}'s beam is let into nothing");
                }
            else if (PeakHangingKit.Stands(b))
                foreach (float x in new[] { 0.15f, b.wide - 0.15f })
                    foreach (float z in new[] { 0.3f, b.deep - 0.2f })
                        Assert.IsTrue(new[] { 1f, 0.72f, 0.5f, 0.34f }.Any(s => PeakRock.Meets(At(x, -0.4f, z), new Vector3(0f, -0.95f * s, 1f).normalized, 26f, out _)), $"{b.household.name}'s strut ends in the air");
            else
                foreach (float x in new[] { 0.3f, b.wide * 0.5f, b.wide - 0.3f })
                    foreach (float z in new[] { 0.5f, b.deep * 0.6f }) Assert.Greater(PeakRock.Rock(At(x, -0.35f, z)), 0f, $"{b.household.name} has no rock under it");
        }
    }

    [Test]
    public void OneWalksOnRockWhereTheWayIsRockAndNoHeadMeetsIt()
    {
        foreach (var w in PeakWays.All)
            foreach (var p in Along(w))
            {
                if (w.footing == PeakFooting.Rock) Assert.Greater(PeakRock.Rock(p - Vector3.up * 0.4f), 0f, $"{w.name} has no floor at {p}");
                foreach (float up in new[] { 0.5f, 1.2f, 1.8f }) Assert.Less(PeakRock.Rock(p + Vector3.up * up), 0f, $"{w.name}: rock in the way {up} m up at {p}");
            }
    }

    [Test]
    public void UnderTheLiftTheStreetAndTheLipThereIsNothingDownToTheCloud()
    {
        foreach (var (what, x, y, z) in new[] { ("the lift", 154f, 3.5f, 82f), ("the barrel", 160f, 3.5f, 82f), ("the Lip's end", 23f, 19f, 111.2f), ("the plank street", 139f, 5f, 91.4f), ("the market", 95f, 11f, 81f) })
            for (float d = 0f; y - d > Cloud; d += 1.5f) Assert.Less(PeakRock.Rock(new Vector3(x, y - d, z)), 0f, $"rock {d} m under {what}");
        float lip = PeakWays.All.First(w => w.name == PeakWays.Lip).line[^1].x, rock = 60f;
        while (PeakRock.Rock(new Vector3(rock, PeakRock.LipHigh - 0.4f, 111.2f)) > 0f) rock -= 0.1f;
        Assert.That(rock - lip, Is.InRange(11f, 14f), "the Lip is twelve metres out");
    }

    [Test]
    public void TheWaysJoinSoThatAllIsReachedFromTheLift()
    {
        var reached = new HashSet<int> { 0 };
        for (bool more = true; more;)
        {
            more = false;
            for (int i = 0; i < PeakWays.All.Length; i++)
                if (!reached.Contains(i) && new[] { PeakWays.All[i].line[0], PeakWays.All[i].line[^1] }.Any(e => reached.Any(k => PeakWays.Near(PeakWays.All[k], e, out float floor) < PeakWays.All[k].half + 1.2f && Mathf.Abs(floor - e.y) < 0.6f || Decked(PeakWays.All[k], e)))) more = reached.Add(i);
        }
        Assert.IsEmpty(PeakWays.All.Where((_, i) => !reached.Contains(i)).Select(w => w.name).Distinct());
    }

    static bool Decked(PeakWay w, Vector3 e) => PeakWays.Decks.Any(d => On(d, e) && Along(w).Any(p => On(d, p)));

    static bool On((float x0, float x1, float z0, float z1, float high) d, Vector3 p) => p.x > d.x0 - 0.6f && p.x < d.x1 + 0.6f && p.z > d.z0 - 0.9f && p.z < d.z1 + 1.8f && Mathf.Abs(p.y - d.high) < 0.4f;

    [Test]
    public void EveryHomeIsMadeWithADoorARoomAndItsLight()
    {
        foreach (var b in homes)
        {
            var r = PeakHangingKit.Make(b);
            Assert.AreEqual(1, r.doors.Count, b.household.name);
            Assert.AreEqual(1, r.rooms.Count, b.household.name);
            Assert.AreEqual(1, r.storeys.Count, b.household.name);
            Assert.IsNotNull(r.storeys[0].fire ?? r.storeys[0].lamp ?? r.storeys[0].small.Select(s => (Vector3?)s.at).FirstOrDefault(), b.household.name);
            Assert.Greater(r.within.Count, 12, $"{b.household.name} is bare");
        }
    }

    [Test]
    public void TheReadersBenchStandsOnRockAndLooksOverTheTown()
    {
        var at = PeakHanging.ReadersBench;
        foreach (var way in new[] { Vector3.zero, new Vector3(0.4f, 0f, -0.9f), new Vector3(-0.4f, 0f, 0.9f) })
        {
            Assert.IsTrue(PeakRock.Meets(at + way + Vector3.up, Vector3.down, 3f, out var on), $"rock under {at + way}");
            Assert.That(on.y, Is.EqualTo(at.y).Within(0.25f), $"under {at + way}");
        }
        Assert.IsFalse(PeakRock.Meets(at + Vector3.up * 1.2f, (new Vector3(95f, 14f, 85f) - at).normalized, 30f, out _), "nothing before the market");
    }
}
