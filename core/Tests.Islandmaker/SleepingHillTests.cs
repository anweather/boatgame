using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The sleeping hill (brief 407) held to what it must be: wide, heavy and flat on top, known from afar; its valleys end in holes and its brooks begin at the sea; and the greatest one's cape is where the city in the cave and its two ways want it, to the metre.
public class SleepingHillTests
{
    static readonly SleepingHill great = new(1, HillSize.Great);

    static Vector2 OnHall(float x, float z) => HillCape.Hall + new Vector2(x, z);

    static (float wide, float deep, float top, float land, float steep, float table) Measured(SleepingHill hill)
    {
        const float Step = 24f;
        float west = 0f, east = 0f, south = 0f, north = 0f, top = 0f;
        int land = 0, steep = 0, table = 0;
        for (float y = -hill.reach; y <= hill.reach; y += Step)
            for (float x = -hill.reach; x <= hill.reach; x += Step)
            {
                var p = new Vector2(x, y);
                float h = hill.Height(p);
                if (h <= 0f) continue;
                land++;
                top = Mathf.Max(top, h);
                (west, east, south, north) = (Mathf.Min(west, x), Mathf.Max(east, x), Mathf.Min(south, y), Mathf.Max(north, y));
                if (hill.Slope(p, 24f) > 1f) steep++;
                if (h > 0.84f * hill.peak) table++;
            }
        return (east - west, north - south, top, land, steep / (float)land, table / (float)land);
    }

    [Test]
    public void ItIsWideAndHeavyAndFlatOnTop([Values(1, 2, 3)] int seed, [Values] HillSize size)
    {
        var (wide, deep, top, _, steep, table) = Measured(new SleepingHill(seed, size));
        Assert.That(Mathf.Max(wide, deep), Is.InRange(2000f, 5400f));
        Assert.That(top, Is.InRange(330f, 1200f));
        Assert.Greater(Mathf.Min(wide, deep), 3.2f * top, "it is far wider than high");
        Assert.That(steep, Is.InRange(0.08f, 0.4f), "walls: steeper than 45 degrees over 48 m");
        Assert.Greater(table, 0.25f, "the table's share of the land");
    }

    [Test]
    public void ASkirtLeadsToTheFirstWallAndTheTopStandsSteepOverTheShore()
    {
        int near = 0, steep = 0, asked = 0;
        for (int k = 0; k < 180; k++)
        {
            float a = k * 2f * Mathf.PI / 180f, shore = 0f, wall = 0f, most = 0f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            if (way.y < -0.6f || Vector2.Dot(way, great.tower.normalized) > 0.6f) continue;
            asked++;
            for (float r = great.reach; r > great.reach * 0.3f; r -= 6f)
            {
                float h = great.Height(great.middle + way * r);
                if (shore <= 0f && h > 0f) shore = r;
                if (shore <= 0f) continue;
                if (wall <= 0f && h > 250f) wall = shore - r;
                if (shore - r > 60f) most = Mathf.Max(most, h / (shore - r));
            }
            if (wall > 200f && wall < 480f) near++;
            if (most > 1f) steep++;
        }
        Assert.Greater(near, asked * 0.75f, "bearings, but at the prow and over the cape, on which one stands 250 m up between 200 and 480 m from the shore");
        Assert.Greater(steep, asked * 0.85f, "bearings on which something stands over 45 degrees above the shore");
    }

    [Test]
    public void ItsTopFallsInTwoStepsTowardTheProwAndATowerStandsAloneBeforeIt([Values] HillSize size)
    {
        var hill = new SleepingHill(1, size);
        Vector2 on = new(Mathf.Cos(hill.turn), Mathf.Sin(hill.turn)), across = new(-on.y, on.x);
        if (Vector2.Dot(on, hill.tower) < 0f) on = -on;
        float Top(float share) => Enumerable.Range(-3, 7).Select(k => hill.Height(hill.middle + on * share * hill.halfLong + across * k * 0.04f * hill.halfWide)).OrderBy(h => h).ElementAt(3) / hill.peak;
        float high = Top(0.24f), step = Top(0.4f), low = Top(0.56f);
        Assert.That(high - step, Is.InRange(0.07f, 0.16f));
        Assert.That(step - low, Is.InRange(0.07f, 0.17f));
        var foot = hill.middle + on * hill.tower.magnitude;
        float tower = hill.Height(foot), between = Enumerable.Range(0, 60).Min(k => hill.Height(hill.middle + on * Mathf.Lerp(0.7f * hill.halfLong, hill.tower.magnitude, k / 59f)));
        Assert.That(tower / hill.peak, Is.InRange(0.44f, 0.5f));
        Assert.Less(between, 0.35f * tower, "air stands between it and the prow");
    }

    [Test]
    public void WallsStandRoundTheGreatestAndGorgesCutItsRim()
    {
        int walled = 0, cut = 0, round = 180;
        for (int k = 0; k < round; k++)
        {
            float a = k * 2f * Mathf.PI / round, sheer = 0f, rim = 0f;
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            for (float r = great.reach; r > 200f; r -= 6f)
            {
                float rise = great.Height(great.middle + way * (r - 6f)) - great.Height(great.middle + way * r);
                if (rise > 9f) sheer += rise;
                if (rim <= 0f && great.Height(great.middle + way * r) > 0.9f * great.peak) rim = r;
            }
            if (sheer > 380f) walled++;
            float beside = 0f;
            for (float r = great.reach; r > 200f && beside <= 0f; r -= 6f) if (great.Height(great.middle + new Vector2(Mathf.Cos(a + 0.12f), Mathf.Sin(a + 0.12f)) * r) > 0.9f * great.peak) beside = r;
            if (Mathf.Abs(rim - beside) > 170f) cut++;
        }
        Assert.Greater(walled, round * 0.6f, "bearings on which one climbs 380 m of wall");
        Assert.Greater(cut, 5, "bearings where a gorge cuts the rim");
        Assert.Greater(great.falls.Count, 3);
        foreach (var (from, to) in great.falls) Assert.Greater(from.y - to.y, 100f, "water falls out of the upper wall");
    }

    [Test]
    public void TheThreeSizesStandApart()
    {
        float Land(HillSize s) => Enumerable.Range(1, 3).Average(k => Measured(new SleepingHill(k, s)).land);
        Assert.Greater(Land(HillSize.Great), 1.6f * Land(HillSize.Middle));
        Assert.Greater(Land(HillSize.Middle), 1.6f * Land(HillSize.Small));
    }

    [Test]
    public void ASeedGivesOneHillAndAnotherSeedAnother()
    {
        SleepingHill one = new(5, HillSize.Middle), again = new(5, HillSize.Middle), other = new(6, HillSize.Middle);
        float differs = 0f;
        for (int k = 0; k < 400; k++)
        {
            var p = new Vector2(k * 7.3f - 1400f, k * 5.1f - 1000f);
            Assert.AreEqual(one.Height(p), again.Height(p));
            differs = Mathf.Max(differs, Mathf.Abs(one.Height(p) - other.Height(p)));
        }
        Assert.Greater(differs, 20f);
    }

    [Test]
    public void AValleyRunsDownIntoAHoleAndNoFarther([Values] HillSize size)
    {
        var hill = new SleepingHill(1, size);
        Assert.Greater(hill.valleys.Count, 0);
        foreach (var v in hill.valleys)
        {
            var hole = hill.sinks[v.sink];
            float foot = hill.Height(hole.at);
            Assert.Greater(hill.Height(v.line[0]), foot + 15f, "it comes from above");
        }
        foreach (var hole in hill.sinks)
            for (int k = 0; k < 72; k++)
            {
                float a = k * Mathf.PI / 36f;
                Assert.Greater(Enumerable.Range(4, 14).Max(r => hill.Height(hole.at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * hole.reach * r * 0.1f)), hill.Height(hole.at) + 1.5f, $"the hole at {hole.at}, {hole.reach} m wide, swallows {hole.swallows}, tarn {hill.LakeOff(hole.at)} m off, bearing {k * 5}, is lower than what is round it");
            }
    }

    [Test]
    public void WhatSinksOnTopComesOutAtTheFoot([Values] HillSize size)
    {
        var hill = new SleepingHill(1, size);
        Assert.AreEqual(hill.valleys.Count, hill.springs.Count);
        foreach (var s in hill.springs)
        {
            Assert.Less(hill.Height(s.at), 30f);
            Assert.Greater(hill.Height(hill.sinks[s.sink].at), hill.Height(s.at) + 15f);
            Assert.Less((s.toSea - s.at).magnitude, 330f);
        }
    }

    [Test]
    public void TheTarnIsHeldByItsBanks([Values(1, 2)] int seed, [Values] HillSize size)
    {
        var hill = new SleepingHill(seed, size);
        Assert.IsTrue(hill.InLake(hill.lake));
        for (float y = -hill.lakeLong - 80f; y < hill.lakeLong + 80f; y += 9f)
            for (float x = -hill.lakeLong - 80f; x < hill.lakeLong + 80f; x += 9f)
            {
                var p = hill.lake + new Vector2(x, y);
                float off = hill.LakeOff(p);
                if (off < 0f) Assert.AreEqual(hill.lakeLevel, hill.Height(p), 1e-3f);
                else if (off < SleepingHill.LakeRim) Assert.Greater(hill.Height(p), hill.lakeLevel, $"the bank at {p}");
            }
    }

    [Test]
    public void TheCapesMetresAreTheWaysOwn()
    {
        foreach (var p in new[] { new Vector3(0f, 0f, 0f), new Vector3(309.5f, 30f, 50f), new Vector3(-112f, 4f, -95f), new Vector3(248f, 0.4f, -84f) })
        {
            var hall = HollowWays.ToHall(p);
            Assert.Less((HillCape.OnIsland(p.x, p.z) - OnHall(hall.x, hall.z)).magnitude, 0.01f);
            Assert.Less((HillCape.InWays(HillCape.OnIsland(p.x, p.z)) - new Vector2(p.x, p.z)).magnitude, 0.01f);
        }
        Assert.AreEqual(BlackRiver.Sea, HillCape.CoveLevel);
        var cove = BlackRiver.Make().halls.First(h => h.name == "the cove");
        Assert.AreEqual((cove.at.x, cove.at.z, cove.acrossX, cove.acrossZ), (HillCape.CoveX, HillCape.CoveZ, HillCape.CoveLong, HillCape.CoveWide));
    }

    [Test]
    public void TheHoleBreaksTheGroundWhereTheSunNeedsIt()
    {
        var at = OnHall(HollowSun.Mouth.x, HollowSun.Mouth.z);
        Assert.Less((at - HillCape.Pins[0].at).magnitude, 0.01f);
        Assert.AreEqual(HollowSun.MouthHigh, great.Height(at), 0.5f);
        for (int k = 0; k < 36; k++)
        {
            float a = k * Mathf.PI / 18f;
            Assert.That(great.Height(at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * HollowSun.MouthRadius), Is.InRange(HollowSun.MouthHigh - 5f, HollowSun.MouthHigh + 5f));
        }
    }

    [Test]
    public void TheNoonSunComesOverTheHillsShoulder()
    {
        foreach (float minutes in new[] { -17f, -8f, 0f, 8f, 17f })
        {
            var to = HollowSun.Toward(minutes);
            var from = new Vector3(HillCape.Pins[0].at.x, HollowSun.MouthHigh + 0.5f, HillCape.Pins[0].at.y);
            for (float d = 8f; d < 900f; d += 6f)
            {
                var p = from + to * d;
                Assert.Less(great.Height(new Vector2(p.x, p.z)), p.y, $"{minutes} minutes from noon, {d} m up the ray");
            }
        }
    }

    [Test]
    public void MuchRockLiesOverTheHall()
    {
        var hall = new HollowSolid();
        for (float z = -109f; z <= 160f; z += 6f)
            for (float x = -162f; x <= 162f; x += 6f)
            {
                var c = hall.At(x, z);
                if (c.wall < 0f || new Vector2(x - HollowSun.Mouth.x, z - HollowSun.Mouth.z).magnitude < 26f) continue;
                Assert.Greater(great.Height(OnHall(x, z)) - c.roof, 30f, $"over the hall at {x} {z}");
            }
    }

    [Test]
    public void RockLiesOverBothWaysButWhereTheyOpen()
    {
        foreach (var passage in HillsHanded.Ways.whole.net.passages)
            foreach (var q in passage.points)
            {
                if (passage.name is "the slit" or "the mouth" || q.at.x < 1f && q.at.z > -30f || q.at.x < -48f) continue;
                Assert.Greater(great.Height(HillCape.OnIsland(q.at.x, q.at.z)) - q.at.y - q.high, 5f, $"over {passage.name} at {q.at}");
            }
    }

    static float Floor(float x, float z) => great.Height(HillCape.OnIsland(x, z));

    [Test]
    public void ABoatComesToTheSeaCaveAndToTheWaterGate()
    {
        for (float x = -16f; x > -400f; x -= 4f) Assert.Less(Floor(x, -4f), -1.2f, $"before the sea cave at {x}");
        var gate = new Vector2(HollowPlan.Cove.x, HollowPlan.Cove.z);
        var out_ = new Vector2(HillCape.Diagonal, -HillCape.Diagonal);
        for (float d = 14f; d < 400f; d += 4f) Assert.Less(great.Height(HillCape.Hall + gate + out_ * d), -2.5f, $"before the water gate, {d} m out");
    }

    [Test]
    public void TheCovesBarKeepsItsWaterFourMetresOverTheSea()
    {
        const float Step = 2f;
        var from = HillCape.OnIsland(HillCape.CoveX, HillCape.CoveZ);
        var seen = new HashSet<Vector2Int> { new Vector2Int(0, 0) };
        var next = new Queue<Vector2Int>(seen);
        while (next.Count > 0)
        {
            var c = next.Dequeue();
            var p = from + new Vector2(c.x, c.y) * Step;
            float h = great.Height(p);
            if (h >= HillCape.CoveLevel) continue;
            Assert.Greater(h, -9f);
            Assert.Greater(great.Inland(p), -6f, $"the cove runs out at {HillCape.InWays(p)}");
            Assert.Less(seen.Count, 6000);
            foreach (var d in new[] { new Vector2Int(1, 0), new Vector2Int(-1, 0), new Vector2Int(0, 1), new Vector2Int(0, -1) }) if (seen.Add(c + d)) next.Enqueue(c + d);
        }
        Assert.Greater(seen.Count * Step * Step, 5000f);
        Assert.That(Enumerable.Range(-20, 41).Min(k => Floor(HillCape.BarX, HillCape.CoveZ + k)), Is.InRange(HillCape.CoveLevel + 0.3f, HillCape.CoveLevel + 1.2f));
        for (float z = HillCape.CoveZ - 10f; z <= HillCape.CoveZ + 10f; z += 5f)
            for (float x = HillCape.BarX; x > HillCape.BarX - 45f; x -= 3f) Assert.Less(Mathf.Abs(Floor(x, z) - Floor(x - 3f, z)) / 3f, 0.2f, "a raft can be hauled up the bar");
    }
}
