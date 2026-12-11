// The starting village's ground holds its rules (C149): every footprint and door trodden, grass left between and behind the homes, the ways worn down their middles, the grass kept off the trodden ground but the ways (their grass edged from the ways' map) and every door, a damp band at every walled foot and none inside, the drip under every roof's edge, the contact shade at every wall's foot, post and stilt and under every raised floor, the wall's top under its eaves for the wall's shade, the stain's heights none inside a walled home or over the sea, and the tucked plants at the homes' backs and sides, never by a door, on a way or on a thing.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HomeVillageGroundTests
{
    static HomeVillagePlan laid;
    static HomeVillageGround.Map map;

    static HomeVillagePlan Plan => laid ??= HomeVillage.Lay(HomeVillageTests.Site(1));

    static HomeVillageGround.Map Map => map ??= HomeVillageGround.Of(Plan);

    [Test]
    public void EveryFootprintAndDoorIsTrodden()
    {
        foreach (var h in Plan.huts)
        {
            Assert.Greater(Map.At(h.at).r, 0.98f, h.name);
            if (h.form != HomeForm.Shed) Assert.Greater(Map.At(h.DoorOut).r, 0.9f, h.name + "'s door");
            if (h.form != HomeForm.Shed) Assert.Greater(Map.At(h.DoorOut).g, 0.6f, h.name + "'s door worn");
        }
    }

    [Test]
    public void TheGrassKeepsOffEveryDoorButNotTheWaysWhichAreEdgedFromTheirOwnMap()
    {
        foreach (var h in Plan.huts)
            if (h.form != HomeForm.Shed) Assert.Greater(HomeVillageGround.GrassKeptOff(Plan, h.DoorOut), 0.9f, h.name + "'s door");
        int onWays = 0, left = 0;
        foreach (var w in Plan.ways)
            for (int k = 1; k < w.line.Length; k++)
            {
                var mid = (w.line[k - 1] + w.line[k]) * 0.5f;
                if (HomeVillageGround.Trodden(Plan, mid) < 0.9f) continue;
                onWays++;
                if (HomeVillageGround.GrassKeptOff(Plan, mid) < 0.1f) left++;
            }
        Assert.Greater(onWays, 10);
        Assert.Greater(left / (float)onWays, 0.3f, $"{left} of {onWays} points down the ways' middles left to the ways' own edge");
        Assert.AreEqual(Map.width * Map.height, Map.grassOff.Length);
    }

    [Test]
    public void GrassComesBackBetweenAndBehindTheHomes()
    {
        int round = 0, grass = 0;
        var site = Plan.site;
        for (float x = -site.round; x <= site.round; x += 0.5f)
            for (float z = -site.round; z <= site.round; z += 0.5f)
            {
                var p = site.middle + new Vector2(x, z);
                if ((p - site.middle).magnitude > site.round) continue;
                round++;
                if (Map.At(p).r < 0.2f) grass++;
            }
        Assert.Greater(grass / (float)round, 0.2f, $"{grass} of {round} texels of the level round left to the grass");
    }

    [Test]
    public void AWayIsWornDownItsMiddle()
    {
        foreach (var w in Plan.ways)
        {
            var mid = w.line[w.line.Length / 2];
            Assert.Greater(Map.At(mid).r, 0.6f, w.name);
            Assert.Greater(Map.At(mid).g, 0.3f * HomeVillageGround.Wear(w), w.name);
        }
    }

    [Test]
    public void OnlyTheWayToTheDockIsWornDeepAndEveryWaySwellsAndNarrows()
    {
        foreach (var w in Plan.ways)
        {
            if (w.kind == HomeWayKind.Landing) Assert.AreEqual(1f, HomeVillageGround.Wear(w), w.name);
            else Assert.LessOrEqual(HomeVillageGround.Wear(w), HomeVillageGround.MostWear + 1e-4f, w.name);
            float least = float.MaxValue, most = 0f;
            for (float s = 0f; s < w.Length; s += 0.5f)
            {
                float half = HomeVillageGround.HalfAt(Plan, w, s);
                least = Mathf.Min(least, half);
                most = Mathf.Max(most, half);
            }
            if (w.Length > 3f * HomeVillageGround.WayKnots) Assert.Greater(most - least, 0.05f * w.wide, w.name + " keeps one width");
            Assert.LessOrEqual(most, w.wide * 0.5f * (1f + HomeVillageGround.WayWiden) + 1e-4f, w.name);
        }
        var ways = Map.ways;
        Assert.AreEqual(Map.width * Map.height * 4, ways.Length);
        var dock = Plan.ways.First(w => w.kind == HomeWayKind.Landing);
        var mid = dock.line[dock.line.Length / 2];
        int i = Mathf.FloorToInt((mid.x - Map.corner.x) / Map.texel), j = Mathf.FloorToInt((mid.y - Map.corner.y) / Map.texel);
        int k = (j * Map.width + i) * 4;
        Assert.Less(ways[k] / 255f * HomeVillageGround.WayReach, Map.texel, "the dock way's middle");
        Assert.AreEqual(255, ways[k + 1], "the dock way's wear");
    }

    [Test]
    public void EveryWalledFootIsDampAndItsInsideIsNot()
    {
        foreach (var h in Plan.huts)
        {
            if (!HomeVillageGround.Walled(h)) continue;
            var outside = h.at + h.Across * (h.wide * 0.5f + 0.25f);
            Assert.Greater(HomeVillageGround.Damp(Plan, outside), 0.5f, h.name);
            Assert.AreEqual(HomeVillageGround.Inside, HomeVillageGround.Stained(Plan, h.at), h.name);
        }
    }

    [Test]
    public void TheDripLiesUnderEveryRoundRoofsEdge()
    {
        foreach (var h in Plan.huts)
        {
            if (!h.Round) continue;
            var edge = h.at - h.Front * (h.Radius + HomeVillageGround.RoundOverhang);
            Assert.Greater(HomeVillageGround.Drip(Plan, edge), 0.9f, h.name);
        }
    }

    [Test]
    public void TheStainReadsNoGroundOverTheSea()
    {
        var sea = Plan.site.dockFrom + Plan.site.toSea * (Plan.site.dockLength + 1f);
        Assert.AreEqual(-HomeVillageGround.Inside, HomeVillageGround.Stained(Plan, sea));
    }

    [Test]
    public void PlantsAreTuckedAtTheBacksAndSidesNeverByADoorOrOnAWay()
    {
        var tucked = HomeVillageGround.Tucked(Plan);
        Assert.Greater(tucked.Count, 25, "plants tucked");
        foreach (var t in tucked)
        {
            var h = Plan.huts[t.hut];
            Assert.LessOrEqual(h.Outside(t.at), HomeVillageGround.TuckTo + 0.05f, h.name);
            Assert.Greater(Mathf.Abs(Mathf.DeltaAngle(Mathf.Atan2((t.at - h.at).x, (t.at - h.at).y) * Mathf.Rad2Deg, h.doorTo)), HomeVillageGround.TuckDoorTurn - 15f, h.name);
            foreach (var o in Plan.huts) Assert.GreaterOrEqual((t.at - o.DoorOut).magnitude, HomeVillageGround.TuckDoorClear, o.name);
            foreach (var w in Plan.ways) Assert.GreaterOrEqual(w.Distance(t.at), w.wide * 0.5f + HomeVillageGround.TuckWayClear, w.name);
            foreach (var th in Plan.things)
                if (!th.inside) Assert.GreaterOrEqual(th.Past(t.at), HomeVillageGround.TuckThingClear, th.ToString());
        }
    }

    [Test]
    public void BuiltThingsShadeTheGroundAtTheirFeetAndUnderTheirFloors()
    {
        int stilted = 0;
        foreach (var h in Plan.huts)
        {
            foreach (var post in h.posts) Assert.Greater(HomeVillageGround.Shade(Plan, post), 0.8f, h.name + "'s post");
            if (HomeVillageGround.Walled(h))
            {
                var outside = h.at + h.Across * (h.wide * 0.5f + 0.1f);
                if (h.Outside(outside) > 0f && h.Outside(outside) < 0.3f) Assert.Greater(HomeVillageGround.Shade(Plan, outside), 0.5f, h.name + "'s foot");
            }
            else
            {
                stilted++;
                Assert.Greater(HomeVillageGround.Shade(Plan, h.at), 0.7f, h.name + " under its floor");
            }
            var far = h.at + h.Across * (Mathf.Max(h.wide, h.deep) + 4f);
            bool near = false;
            foreach (var o in Plan.huts) near |= o.Outside(far) < 2f;
            foreach (var t in Plan.things) near |= !t.inside && t.Past(far) < 1f;
            foreach (var pc in Plan.pieces) near |= pc.Outside(far) < 1f;
            foreach (var sh in Plan.shore) near |= sh.Outside(far) < 1f;
            if (!near) Assert.Less(HomeVillageGround.Shade(Plan, far), 0.05f, h.name + ": open ground 4 m off");
        }
        Assert.Greater(stilted, 0, "a hut on stilts or the shed");
    }

    [Test]
    public void AWallsTopIsMarkedUnderItsEavesAndNowhereInsideOrFarOff()
    {
        foreach (var h in Plan.huts)
        {
            if (h.form == HomeForm.Shed) continue;
            var outside = h.at + h.Across * (h.wide * 0.5f + 0.3f);
            if (h.Outside(outside) <= 0f || h.Outside(outside) > HomeVillageGround.EavesPast(h)) continue;
            Assert.AreEqual(h.floor + h.wall, HomeVillageGround.WallTop(Plan, outside), 0.01f, h.name);
            if (HomeVillageGround.Walled(h) && h.Outside(h.at) < -0.5f)
            {
                bool other = false;
                foreach (var o in Plan.huts) other |= o != h && o.Outside(h.at) < 1f;
                if (!other) Assert.Less(HomeVillageGround.WallTop(Plan, h.at), -1000f, h.name + "'s middle");
            }
        }
    }
}
