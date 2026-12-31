// A great city's streets in the library's paving (PavedStreets, StreetUpkeep, #1769): kept by the market and let go in the back lanes, one or two corners forsaken, the same each time; no hole where two streets meet and no flag half under a wall; and nothing of the streets as they were left showing through.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PavedStreetsTests
{
    static CityStreet Street(string name, RoadRank rank, float half, bool main, params Vector3[] at)
    {
        var way = new Way { halfWidth = half };
        way.points.AddRange(at);
        return new CityStreet { name = name, rank = rank, kind = rank == RoadRank.Lane ? CityStreetKind.Lane : main ? CityStreetKind.Main : CityStreetKind.Street, main = main, way = way };
    }

    static CityPlan Plan()
    {
        var plan = new CityPlan { theme = CityThemes.All.First(t => t.id == "chalk"), name = "a small town", market = Vector2.zero, marketRadius = 18f, quay = new Vector2(0f, -120f), seaward = Vector2.down, quayEnd = new Vector2(0f, -140f) };
        plan.areas.Add(new CityArea { kind = CityYard.Square, at = Vector2.zero, radius = 18f });
        plan.streets.Add(Street("the main street", RoadRank.Major, 5f, true, new Vector3(0f, 0f, -120f), new Vector3(0f, 0f, -17f)));
        plan.streets.Add(Street("a side street", RoadRank.Minor, 3f, false, new Vector3(16f, 0f, 0f), new Vector3(150f, 0f, 30f), new Vector3(260f, 0f, 30f)));
        plan.streets.Add(Street("a lane", RoadRank.Lane, 1.2f, false, new Vector3(200f, 0f, 30f), new Vector3(200f, 0f, 90f), new Vector3(240f, 0f, 120f), new Vector3(300f, 0f, 180f)));
        plan.streets.Add(Street("a lane across", RoadRank.Lane, 1.2f, false, new Vector3(120f, 0f, 70f), new Vector3(260f, 0f, 70f)));
        for (int k = 0; k < 9; k++) plan.plots.Add(new CityPlot { at = new Vector2(190f - 9f * k, 80f), front = Vector2.down, width = 8f, depth = 16f, type = plan.theme.buildings.First(t => t.role == BuildingRole.House) });
        plan.plots.Add(new CityPlot { at = new Vector2(262f, 158f), front = Vector2.down, width = 8f, depth = 16f, type = plan.theme.buildings.First(t => t.role == BuildingRole.House) });
        for (int k = 0; k < 4; k++) plan.plots.Add(new CityPlot { at = new Vector2(305f, 145f + 9f * k), front = Vector2.left, width = 8f, depth = 8f, type = plan.theme.buildings.First(t => t.role == BuildingRole.House) });
        return plan;
    }

    static float Hill(Vector2 p) => 4f + 0.9f * Mathf.Sin(p.x * 0.05f) + 0.6f * Mathf.Cos(p.y * 0.07f);

    static readonly (Vector2 mid, Vector2 front, float wide, float deep) House = (new Vector2(18f, 12.5f), Vector2.down, 14f, 12f);

    static PavedStreets Paved(CityPlan plan) => new(plan, Hill, new[] { House }, new[] { (new Vector2(150f, 73f), new Vector2(150f, 70.5f)) });

    static readonly CityPlan plan = Plan();
    static readonly PavedStreets paved = Paved(plan);

    [Test]
    public void TheMarketAndTheMainStreetAreKeptTheSideStreetsBetweenAndTheBackLanesLetGo()
    {
        var keeps = paved.upkeep;
        float main = keeps.At(plan.streets[0], new Vector2(0f, -60f)).upkeep, side = keeps.At(plan.streets[1], new Vector2(180f, 30f)).upkeep, lane = keeps.At(plan.streets[3], new Vector2(150f, 70f)).upkeep;
        Assert.Greater(keeps.Square(plan.areas[0], Vector2.zero).upkeep, 0.9f);
        Assert.Greater(main, 0.9f);
        Assert.That(side, Is.InRange(0.45f, 0.8f));
        Assert.That(lane, Is.InRange(0.15f, 0.5f));
        Assert.Greater(keeps.At(plan.streets[1], new Vector2(25f, 2f)).upkeep, side + 0.1f, "a side street is better kept by the market");
        Assert.Greater(keeps.At(plan.streets[3], new Vector2(150f, 70f)).age, keeps.At(plan.streets[0], new Vector2(0f, -60f)).age);
    }

    [Test]
    public void OneOrTwoCornersAreForsakenAwayFromTheMarketAndHomesStandInSight()
    {
        var left = paved.upkeep.forsaken;
        Assert.That(left.Count, Is.InRange(1, StreetUpkeep.ForsakenMost));
        foreach (var f in left)
        {
            Assert.Greater(f.magnitude, plan.marketRadius + StreetUpkeep.ForsakenFrom - 1f);
            Assert.GreaterOrEqual(plan.plots.Count(p => (p.at - f).magnitude < StreetUpkeep.HomesWithin), StreetUpkeep.HomesLeast);
            Assert.Less(paved.At(f).upkeep, 0.15f);
        }
    }

    [Test]
    public void ItIsLaidTheSameEachTime()
    {
        var again = Paved(Plan());
        Assert.AreEqual(paved.laid.cells, again.laid.cells);
        Assert.AreEqual(paved.Triangles, again.Triangles);
        Assert.AreEqual(paved.cuts.SelectMany(c => c.corners).Select(c => c.at), again.cuts.SelectMany(c => c.corners).Select(c => c.at));
    }

    static float Highest(Vector2 p, out PavedStreets.Corner on)
    {
        float best = float.NegativeInfinity;
        on = default;
        foreach (var c in paved.cuts)
            for (int t = 0; t < c.triangles.Count; t += 3)
            {
                PavedStreets.Corner a = c.corners[c.triangles[t]], b = c.corners[c.triangles[t + 1]], d = c.corners[c.triangles[t + 2]];
                if (Mathf.Min(a.at.x, Mathf.Min(b.at.x, d.at.x)) > p.x || Mathf.Max(a.at.x, Mathf.Max(b.at.x, d.at.x)) < p.x || Mathf.Min(a.at.z, Mathf.Min(b.at.z, d.at.z)) > p.y || Mathf.Max(a.at.z, Mathf.Max(b.at.z, d.at.z)) < p.y) continue;
                float whole = (b.at.x - a.at.x) * (d.at.z - a.at.z) - (d.at.x - a.at.x) * (b.at.z - a.at.z);
                if (Mathf.Abs(whole) < 1e-9f) continue;
                float u = ((p.x - a.at.x) * (d.at.z - a.at.z) - (d.at.x - a.at.x) * (p.y - a.at.z)) / whole, v = ((b.at.x - a.at.x) * (p.y - a.at.z) - (p.x - a.at.x) * (b.at.z - a.at.z)) / whole;
                if (u < -1e-4f || v < -1e-4f || u + v > 1.0001f) continue;
                float y = a.at.y + (b.at.y - a.at.y) * u + (d.at.y - a.at.y) * v;
                if (y <= best) continue;
                best = y;
                on = a;
                on.way = a.way + (b.way - a.way) * u + (d.way - a.way) * v;
            }
        return best;
    }

    [Test]
    public void NoHoleIsLeftWhereStreetsMeetAndTheGroundShowsThroughNowhere()
    {
        var meets = new[] { new Vector2(0f, -17f), new Vector2(17.5f, 0f), new Vector2(200f, 31f), new Vector2(200f, 70f), new Vector2(150f, 30f), new Vector2(240f, 120f), new Vector2(150f, 70.6f) };
        int looked = 0;
        foreach (var m in meets)
            for (float x = -6f; x <= 6f; x += 0.43f)
                for (float z = -6f; z <= 6f; z += 0.47f)
                {
                    var p = m + new Vector2(x, z);
                    if (paved.At(p).edge < 0.1f) continue;
                    looked++;
                    float over = Highest(p, out _) - Hill(p);
                    Assert.That(over, Is.InRange(0.005f, 0.2f), $"at {p}, by the meeting at {m}");
                }
        Assert.Greater(looked, 1500);
    }

    [Test]
    public void NoFlagLiesFarUnderAWall()
    {
        var how = paved.laid.paving.laying;
        int by = 0;
        for (int k = 0; k < paved.laid.Count; k++)
        {
            if (!paved.laid[k].held) continue;
            var at = paved.On(paved.laid.Middle(k), out bool found);
            if (!found) continue;
            float x = Mathf.Abs(at.x - House.mid.x) - House.wide * 0.5f, z = Mathf.Abs(at.z - House.mid.y) - House.deep * 0.5f;
            if (Mathf.Max(x, z) < 1.5f) by++;
            Assert.IsFalse(x < 0.2f && z < 0.2f, $"a flag's middle at {at}, {Mathf.Max(x, z):0.00} m from a wall");
        }
        Assert.Greater(by, 10, "the square comes up to the house");
    }

    [Test]
    public void ALaneHasAKerbOnlyAcrossWhatComesIntoItAndTheGreaterStreetsAllAlong()
    {
        float both = 2f * (103f + 137f + 110f) + 2f * Mathf.PI * 18f;
        Assert.That(paved.kerbMetres, Is.InRange(both * 0.75f, both * 1.15f));
    }

    [Test]
    public void TheRowsOfASquareAreItsOwnAndAStreetsRunAcrossIt()
    {
        Highest(new Vector2(0f, -70f), out var main);
        Assert.AreEqual(1f, Mathf.Abs(main.way.z), 0.02f, "the main street runs north, its rows east");
        Highest(new Vector2(272f, 152f), out var lane);
        Assert.AreEqual(0.7f, Mathf.Abs(lane.way.z), 0.06f, "the lane has turned, and its rows with it");
    }

    [Test]
    public void TheStreetsAsTheyWereAreTakenAwayAndTheWornEarthLiesUnder()
    {
        var before = new CityPaving();
        foreach (var s in plan.streets) before.Street(s, Hill);
        before.Rect(new Vector2(0f, 0f), Vector2.up, 60f, 60f, Hill, CityPaving.Surface.Bare);
        paved.Replaces(before);
        Assert.AreEqual(new[] { CityPaving.Surface.Bare }, before.skins.Keys.ToArray());
        foreach (var v in before.Of(CityPaving.Surface.Bare).vertices)
            if (paved.At(new Vector2(v.x, v.z)).edge > 0.01f) Assert.Less(v.y, Hill(new Vector2(v.x, v.z)));
    }

    [Test]
    public void WeedsGrowInTheLanesAndNoneInTheMarketAndFewAreDrawnAtOnce()
    {
        var grown = paved.Growths().ToList();
        Assert.Greater(grown.Count, 200);
        Assert.IsFalse(grown.Any(g => new Vector2(g.at.x, g.at.z).magnitude < 15f));
        foreach (var (g, at, _) in grown) Assert.That(at.y - Hill(new Vector2(at.x, at.z)), Is.InRange(-0.13f, 0.12f));
        var weeds = new StreetWeeds(grown);
        var f = paved.upkeep.forsaken[0];
        int seen = 0;
        weeds.Near(new Vector3(f.x, Hill(f) + 1.65f, f.y), PavingWeeds.DotOf(60f, 1080f), (w, level, place) => seen++);
        Assert.That(seen, Is.InRange(10, 400));
    }

    [Test]
    public void WaysThatCrossAtTwoHeightsAreLaidToMeetAtOne()
    {
        var crossed = Plan();
        var (side, lane) = (crossed.streets[1], crossed.streets[2]);
        foreach (var (s, high) in new[] { (side, 5.2f), (lane, 5.65f) })
        {
            s.level = true;
            for (int k = 0; k < s.way.points.Count; k++) s.way.points[k] = new Vector3(s.way.points[k].x, high, s.way.points[k].z);
        }
        var meetings = new PavedStreets(crossed, Hill, new[] { House }, new (Vector2, Vector2)[0]).Meetings().ToList();
        Assert.Greater(meetings.Count, 0);
        foreach (var (at, apart) in meetings) Assert.Less(Mathf.Abs(apart), 0.08f, $"at {at}");
    }

    [Test]
    public void AWeedStandsOnTheStonesOnItsOwnStemHoweverFar()
    {
        var slope = new Vector2(0.4f, 0f);
        var weeds = new StreetWeeds(new[] { (new PavingGrowth(PavingGrowth.Kind.Flower, Vector2.zero, 1f, 40f, true, 1f), new Vector3(0f, 2f, 0f), slope) });
        int seen = 0;
        for (float away = 1f; away < 30f; away += 1f)
            weeds.Near(new Vector3(away, 3f, 0f), PavingWeeds.DotOf(60f, 2160f), (w, level, place) =>
            {
                seen++;
                Assert.Less(level, 2, "the far form has petals and no stem");
                var foot = place.MultiplyPoint3x4(new Vector3(0.5f, 0f, 0.3f));
                Assert.AreEqual(2f + slope.x * foot.x, foot.y, 1e-3f, "its feet follow the street");
                Assert.AreEqual(place.m13 + place.m11, place.MultiplyPoint3x4(Vector3.up).y, 1e-3f);
            });
        Assert.Greater(seen, 5);
        Assert.IsFalse(StreetWeeds.Plants.Contains(IslandPlant.ScurvyGrass), "its leaves and flowers are drawn without stems, for thick turf");
    }

    [Test]
    public void TheFiveCitiesOfStoneAndBoneHavePavingOfTheirOwn() => CollectionAssert.AreEquivalent(new[] { "chalk", "cone", "bone", "cliff", "grid" }, CityThemes.All.Where(t => PavedStreets.PavingOf(new CityPlan { theme = t }) != null).Select(t => t.id).ToArray());

    [Test]
    public void ThePavingOfAStairLiesLevelOnItsLandingsFromEdgeToEdge()
    {
        var plan = new CityPlan { theme = CityThemes.All.First(t => t.id == "chalk"), name = "a stair", market = new Vector2(500f, 500f), marketRadius = 18f, quay = new Vector2(0f, -520f), seaward = Vector2.down, quayEnd = new Vector2(0f, -540f) };
        var stair = Street("the stair", RoadRank.Major, 2.6f, false, new Vector3(0f, 20f, 0f), new Vector3(0f, 26f, 10f), new Vector3(0f, 26f, 13f), new Vector3(0f, 32f, 23f));
        stair.level = true;
        plan.streets.Add(stair);
        var laid = new PavedStreets(plan, p => 10f, new (Vector2, Vector2, float, float)[0], new (Vector2, Vector2)[0]);
        foreach (float z in new[] { 10.3f, 11f, 11.5f, 12f, 12.7f })
        {
            Assert.That(laid.Top(new Vector2(0f, z), out float y), Is.True);
            Assert.That(y, Is.EqualTo(26f + CityPaving.Above).Within(0.03f), $"at {z}");
        }
    }
}
