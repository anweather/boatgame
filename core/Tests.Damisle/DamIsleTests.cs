// The dam's island as a visitor finds it (701): the wall as high as it was asked, every way walked by a body, the stair climbed, every drowned house entered when the lake is down, and nobody held anywhere: whoever gets somewhere from the beach gets back to it, with the lake full, half way and down.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class DamIsleTests
{
    static DamIsle isle;
    static float[] solids;

    [OneTimeSetUp]
    public void Raised()
    {
        isle = new DamIsle();
        solids = isle.SolidNumbers();
    }

    static DamBody Body() => new(isle.land.high, solids, new DamBelow(isle.StreamNumbers(), DamIsle.BargeLies));

    static string Walks(DamBody body, IEnumerable<Vector3> through, float level, float reach = 0.5f)
    {
        var all = through.ToList();
        body.Put(all[0].x, all[0].y + 0.2f, all[0].z);
        for (int k = 0; k < 20; k++) body.Step(0f, 0f, 0.05f, level, 0f);
        for (int k = 1; k < all.Count; k++)
        {
            float best = float.MaxValue;
            int slow = 0;
            while (true)
            {
                float x = all[k].x - body.x, z = all[k].z - body.z, d = Mathf.Sqrt(x * x + z * z);
                if (d < reach) break;
                if (d < best - 0.01f) (best, slow) = (d, 0);
                else if (++slow > 60) return $"stuck at {body.x:0.0}, {body.y:0.0}, {body.z:0.0} on the way to {all[k]} ({k} of {all.Count})";
                body.Step(x / d * 2f, z / d * 2f, 1f / 30f, level, 0f);
            }
        }
        return null;
    }

    static Vector3 On(float s, float off, float y)
    {
        var p = DamSite.At(s, off);
        return new Vector3(p.x, y, p.y);
    }

    [Test]
    public void TheWallIsAsHighAsAsked()
    {
        float foot = isle.land.Height(DamSite.At(-3f, DamSite.Face(6f) - 1f));
        Assert.That(DamSite.CrestHigh - foot, Is.InRange(24f, 30f));
        Assert.That(DamSite.LakeFace(foot) - DamSite.Face(foot), Is.GreaterThan(12f), "thick at the foot");
    }

    [Test]
    public void EveryWayIsWalkedBothWays()
    {
        foreach (var w in isle.land.ways)
        {
            float level = w.name.EndsWith("road") ? 13f : DamWater.Full();
            Assert.That(Walks(Body(), w.at, level), Is.Null, w.name);
            Assert.That(Walks(Body(), w.at.Reverse(), level), Is.Null, w.name + " back");
        }
    }

    [Test]
    public void TheStairOnTheFaceIsClimbedAndTheCrestWalkedToTheFarBank()
    {
        var climb = isle.wall.treads.Take(isle.wall.treads.Count - 5).ToList();
        climb.AddRange(new[] { On(-19f, 0f, 32f), On(0f, -0.6f, 32f), On(4.5f, 0.7f, 32f), On(12f, 0f, 32f), On(25.5f, 0f, 32f), On(36f, 0f, 32f) });
        Assert.That(Walks(Body(), climb, DamWater.Full()), Is.Null);
        climb.Reverse();
        Assert.That(Walks(Body(), climb, DamWater.Full()), Is.Null, "down again");
    }

    [Test]
    public void TheWheelIsReachedAndEveryDrownedHouseEnteredWhenTheLakeIsDown()
    {
        var gate = isle.gate.stand;
        Assert.That(Walks(Body(), new[] { On(0f, 0f, 32f), gate }, DamWater.Full()), Is.Null);
        var road = isle.land.ways.First(w => w.name == "old road");
        foreach (var h in DamDrowned.Stood)
        {
            var at = new Vector2(h.x, h.z);
            var from = road.at.Concat(isle.land.ways.First(w => w.name == "low road").at.Take(24)).OrderBy(p => (new Vector2(p.x, p.z) - at).sqrMagnitude).First();
            Assert.That(Enters(from, at, Mathf.Min(h.wide, h.deep) * 0.5f - 0.6f), $"the house at {at}");
        }
    }

    static bool Enters(Vector3 from, Vector2 at, float inside)
    {
        for (int k = 0; k < 48; k++)
        {
            float a = k * Mathf.PI / 24f;
            var body = Body();
            var round = at + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * 4.4f;
            body.Put(round.x, isle.land.Height(round) + 0.1f, round.y);
            for (int i = 0; i < 90; i++)
            {
                var d = at - new Vector2(body.x, body.z);
                if (d.magnitude < inside) return true;
                d = d.normalized * 2f;
                body.Step(d.x, d.y, 1f / 30f, 24.2f, 0f);
            }
        }
        return false;
    }

    [TestCase(30.25f)]
    [TestCase(27.2f)]
    [TestCase(24.2f)]
    public void NobodyIsHeldAnywhere(float level)
    {
        const float Cell = 1f, Tall = 0.8f;
        var body = Body();
        var ways = new Dictionary<(int, int, int), List<(int, int, int)>>();
        var at = new Dictionary<(int, int, int), Vector3>();
        var next = new Queue<(int, int, int)>();
        (int, int, int) Of(DamBody b) => (Mathf.FloorToInt(b.x / Cell), Mathf.FloorToInt(b.z / Cell), Mathf.FloorToInt(b.y / Tall));
        (int, int, int) Lands(float x, float y, float z, float east, float north)
        {
            body.Put(x, y, z);
            for (int k = 0; k < 8; k++)
            {
                float pace = body.swimming ? 1.8f : 1f;
                body.Step(east * pace, north * pace, 0.1f, level, 0f);
            }
            for (int k = 0; k < 60; k++)
            {
                float was = body.y;
                body.Step(0f, 0f, 0.1f, level, 0f);
                if (Mathf.Abs(was - body.y) < 0.002f) break;
            }
            var to = Of(body);
            if (at.ContainsKey(to)) return to;
            at[to] = new Vector3(body.x, body.y, body.z);
            ways[to] = new();
            next.Enqueue(to);
            return to;
        }
        Lands(-13f, 1.4f, -234f, 0f, 0f);
        var home = next.Peek();
        while (next.Count > 0)
        {
            var c = next.Dequeue();
            var p = at[c];
            if (p.z < -244f || Mathf.Abs(p.x) > 125f || p.z > 125f || p.y < -3f) continue;
            for (int k = 0; k < 12; k++) ways[c].Add(Lands(p.x, p.y, p.z, Mathf.Sin(k * Mathf.PI / 6f) * 1.5f, Mathf.Cos(k * Mathf.PI / 6f) * 1.5f));
        }
        var comes = new Dictionary<(int, int, int), List<(int, int, int)>>();
        foreach (var (from, all) in ways) foreach (var to in all) (comes.TryGetValue(to, out var l) ? l : comes[to] = new()).Add(from);
        var home2 = new HashSet<(int, int, int)> { home };
        var back = new Queue<(int, int, int)>(home2);
        while (back.Count > 0)
            if (comes.TryGetValue(back.Dequeue(), out var from))
                foreach (var f in from) if (home2.Add(f)) back.Enqueue(f);
        var held = at.Where(p => !home2.Contains(p.Key) && p.Value.z > -243f && Mathf.Abs(p.Value.x) < 124f && p.Value.z < 124f && p.Value.y > -2.9f).Select(p => p.Value).ToList();
        TestContext.Out?.WriteLine($"lake at {level}: {at.Count} places reached, {held.Count} of them hold: {string.Join("; ", held.Take(200).Select(p => $"{p.x:0.0} {p.y:0.0} {p.z:0.0}"))}");
        Assert.That(at.Count, Is.GreaterThan(9000));
        Assert.That(held, Is.Empty);
    }

    [Test]
    public void AllOfItIsLightEnoughToStandFarOut()
    {
        int built = isle.InGame().Sum(b => b.shape.Triangles);
        TestContext.Out?.WriteLine($"{built} triangles built, {isle.woods.all.Count} plants and stones, {isle.Solids().Count} firm things");
        Assert.That(built, Is.LessThan(90000));
    }
}
