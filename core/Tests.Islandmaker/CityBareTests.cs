// A great city's bare ground (C38, C41, C51, C53, C66, C84) on a plan laid by hand: a street is bare to its width and 4.5 m beside it and no further, a narrow way as if 0.6 m half wide, the market's square 20 m round it, a small square where streets meet 4.5 m round it, an embankment's bank 5 m beside it, an open plot over its ground; and every building's footprint but a market's or a yard's kept apart, with its doorstep before its front.
using NUnit.Framework;
using UnityEngine;

public class CityBareTests
{
    const float Half = 200f;

    static CityStreet Street(float halfWidth, params Vector2[] points)
    {
        var way = new Way { halfWidth = halfWidth };
        foreach (var p in points) way.points.Add(new Vector3(p.x, 0f, p.y));
        return new CityStreet { kind = CityStreetKind.Street, way = way };
    }

    static CityPlot Plot(BuildingRole role, Vector2 at, Vector2 front, float width = 8f, float depth = 10f) =>
        new CityPlot { type = new BuildingType("test", role, width, depth), at = at, front = front, width = width, depth = depth };

    [Test]
    public void AStreetIsBareToItsWidthAndPadBesideItAndNoFurther()
    {
        var plan = new CityPlan();
        plan.streets.Add(Street(3f, new Vector2(-40f, 0f), new Vector2(40f, 0f)));
        var bare = new CityBare(plan, Half);
        float edge = 3f + CityBare.Pad;
        Assert.AreEqual(4.5f, CityBare.Pad);
        foreach (var x in new[] { -30f, 0f, 25f })
        {
            Assert.IsTrue(bare.Bare(new Vector2(x, 0f)), $"on the street at {x}");
            Assert.IsTrue(bare.Bare(new Vector2(x, edge - 1.5f)), $"beside it at {x}");
            Assert.IsTrue(bare.Bare(new Vector2(x, -(edge - 1.5f))), $"the other side at {x}");
            Assert.IsFalse(bare.Bare(new Vector2(x, edge + 1.5f)), $"past it at {x}");
            Assert.IsFalse(bare.Bare(new Vector2(x, -(edge + 1.5f))), $"past the other side at {x}");
        }
        Assert.IsFalse(bare.Bare(new Vector2(0f, 60f)));
    }

    [Test]
    public void AWayNarrowerThanATrackIsBareAsIfItWereOne()
    {
        var plan = new CityPlan();
        plan.streets.Add(Street(0.1f, new Vector2(-20f, 0f), new Vector2(20f, 0f)));
        var bare = new CityBare(plan, Half);
        Assert.IsTrue(bare.Bare(new Vector2(0f, 0.6f + CityBare.Pad - 1.2f)));
        Assert.IsFalse(bare.Bare(new Vector2(0f, 0.6f + CityBare.Pad + 1.5f)));
    }

    [Test]
    public void TheMarketsSquareIsBareTwentyMetresRoundIt()
    {
        var plan = new CityPlan();
        plan.areas.Add(new CityArea { kind = CityYard.Square, at = new Vector2(10f, -5f), radius = 14f });
        var bare = new CityBare(plan, Half);
        Assert.AreEqual(20f, CityBare.SquareBeyond);
        Assert.IsTrue(bare.Bare(new Vector2(10f + 14f + 20f - 1.5f, -5f)));
        Assert.IsFalse(bare.Bare(new Vector2(10f + 14f + 20f + 1.5f, -5f)));
    }

    [Test]
    public void ASmallSquareWhereStreetsMeetIsBarePadRoundIt()
    {
        var plan = new CityPlan();
        plan.areas.Add(new CityArea { kind = CityJoins.Joint, at = Vector2.zero, radius = 6f });
        var bare = new CityBare(plan, Half);
        Assert.IsTrue(bare.Bare(new Vector2(0f, 6f + CityBare.Pad - 1.5f)));
        Assert.IsFalse(bare.Bare(new Vector2(0f, 6f + CityBare.Pad + 1.5f)));
    }

    [Test]
    public void AnEmbankmentsBankIsBareFiveMetresBesideIt()
    {
        var plan = new CityPlan();
        var e = new CityEdge { kind = CityEdgeKind.Embankment, half = 2f };
        e.line.Add(new Vector2(-30f, 20f));
        e.line.Add(new Vector2(30f, 20f));
        plan.waterfront.Add(e);
        var quay = new CityEdge { kind = CityEdgeKind.Quay, half = 2f };
        quay.line.Add(new Vector2(-30f, -40f));
        quay.line.Add(new Vector2(30f, -40f));
        plan.waterfront.Add(quay);
        var bare = new CityBare(plan, Half);
        Assert.AreEqual(5f, CityBare.BankPad);
        Assert.IsTrue(bare.Bare(new Vector2(0f, 20f + 2f + 5f - 1.5f)));
        Assert.IsFalse(bare.Bare(new Vector2(0f, 20f + 2f + 5f + 1.5f)));
        Assert.IsFalse(bare.Bare(new Vector2(0f, -40f)), "only an embankment's bank is marked by its edge");
    }

    [Test]
    public void AnOpenPlotIsBareOverItsGround()
    {
        var plan = new CityPlan();
        plan.open.Add(Plot(BuildingRole.House, new Vector2(50f, 50f), Vector2.up, 12f, 8f));
        var bare = new CityBare(plan, Half);
        Assert.IsTrue(bare.Bare(new Vector2(50f, 50f)));
        Assert.IsTrue(bare.Bare(new Vector2(55f, 53f)));
        Assert.IsFalse(bare.Bare(new Vector2(50f, 60f)));
    }

    [Test]
    public void NothingOffTheIslandsFrameIsBare()
    {
        var plan = new CityPlan();
        plan.streets.Add(Street(3f, new Vector2(-Half - 50f, 0f), new Vector2(Half + 50f, 0f)));
        var bare = new CityBare(plan, Half);
        Assert.IsTrue(bare.Bare(new Vector2(Half - 2f, 0f)));
        Assert.IsFalse(bare.Bare(new Vector2(Half + 10f, 0f)));
        Assert.IsFalse(bare.Bare(new Vector2(-Half - 10f, 0f)));
    }

    [Test]
    public void ABuildingsFootprintAndItsDoorstepAreKeptApart()
    {
        var plan = new CityPlan();
        var house = Plot(BuildingRole.House, new Vector2(20f, 0f), Vector2.up, 8f, 10f);
        plan.plots.Add(house);
        var built = new CityBare(plan, Half).built;
        Assert.IsNotNull(built);
        var b = house.Building;
        float hw = house.BuildingWidth * 0.5f, hd = house.BuildingDepth * 0.5f;
        Assert.IsTrue(built.Kept(b), "its middle");
        Assert.IsTrue(built.Kept(b + new Vector2(hw - 0.2f, hd - 0.2f)), "a corner");
        Assert.IsTrue(built.Kept(b + new Vector2(0f, hd + CityBare.BuiltStep * 0.6f)), "its doorstep, before its front");
        Assert.IsFalse(built.Kept(b + new Vector2(0f, -hd - CityBare.BuiltRound - 0.8f)), "behind it, past its round");
        Assert.IsFalse(built.Kept(b + new Vector2(hw + CityBare.BuiltRound + 0.8f, 0f)), "beside it, past its round");
        Assert.IsFalse(built.Kept(b + new Vector2(0f, hd + CityBare.BuiltRound + CityBare.BuiltStep + 0.8f)), "past its doorstep");
    }

    [Test]
    public void AMarketsAndAYardsGroundIsNotKeptApart()
    {
        var plan = new CityPlan();
        plan.plots.Add(Plot(BuildingRole.Market, new Vector2(0f, 0f), Vector2.up));
        plan.plots.Add(Plot(BuildingRole.Shipyard, new Vector2(40f, 0f), Vector2.up));
        plan.plots.Add(Plot(BuildingRole.Street, new Vector2(80f, 0f), Vector2.up));
        plan.plots.Add(Plot(BuildingRole.Furniture, new Vector2(120f, 0f), Vector2.up));
        Assert.IsNull(new CityBare(plan, Half).built, "nothing drawn is kept but buildings");
        var store = Plot(BuildingRole.Store, new Vector2(-40f, 0f), Vector2.up);
        plan.plots.Add(store);
        var built = new CityBare(plan, Half).built;
        Assert.IsTrue(built.Kept(store.Building));
        foreach (var p in plan.plots)
            if (p != store) Assert.IsFalse(built.Kept(p.Building), p.type.role.ToString());
    }
}
