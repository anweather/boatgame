// The starting village's ground holds its rules (C149): every footprint and door trodden, grass left between and behind the homes, the ways worn down their middles, a damp band at every walled foot and none inside, the drip under every roof's edge, the stain's heights none inside a walled home or over the sea, and the tucked plants at the homes' backs and sides, never by a door, on a way or on a thing.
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
            Assert.Greater(Map.At(mid).g, 0.3f * w.worn, w.name);
        }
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
}
