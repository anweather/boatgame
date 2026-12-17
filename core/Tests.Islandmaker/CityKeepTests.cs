// The ground a great city keeps as it was laid when its island is grown (C95): its waterfront's edge (sampled along it, as CityShore lays it), its wall and its towers, and the water its ship swings in, on a plan laid by hand; whole within Pad of any of it, none at Pad and the fade past it, and none off its grid.
using NUnit.Framework;
using UnityEngine;

public class CityKeepTests
{
    static CityPlan Plan()
    {
        var plan = new CityPlan { anchorage = new Vector2(0f, -400f), quayEnd = new Vector2(400f, -400f) };
        var e = new CityEdge { kind = CityEdgeKind.Quay };
        for (float x = -300f; x <= -100f; x += 2f) e.edge.Add(new Vector2(x, 200f));
        plan.waterfront.Add(e);
        return plan;
    }

    static float Fade => CityKeep.Pad + IslandShape.KeepFade;

    [Test]
    public void TheWaterItsShipSwingsInIsKept()
    {
        var plan = Plan();
        var keep = CityKeep.Of(null, plan);
        foreach (var at in new[] { plan.anchorage, plan.quayEnd })
            foreach (var dir in new[] { Vector2.up, Vector2.left, new Vector2(0.6f, -0.8f) })
            {
                Assert.AreEqual(1f, keep.At(at + dir * (ShipAccess.Swing + CityKeep.Pad - 6f)), 1e-4f, $"inside {at}");
                Assert.AreEqual(0f, keep.At(at + dir * (ShipAccess.Swing + Fade + 6f)), 1e-4f, $"past the fade round {at}");
            }
    }

    [Test]
    public void TheKeepFadesBetweenPadAndTheFade()
    {
        var plan = Plan();
        var keep = CityKeep.Of(null, plan);
        float last = 1f;
        for (float d = ShipAccess.Swing + CityKeep.Pad; d <= ShipAccess.Swing + Fade; d += 4f)
        {
            float k = keep.At(plan.anchorage + Vector2.down * d);
            Assert.LessOrEqual(k, last + 1e-4f, $"at {d} m");
            last = k;
        }
        float half = keep.At(plan.anchorage + Vector2.down * (ShipAccess.Swing + CityKeep.Pad + IslandShape.KeepFade * 0.5f));
        Assert.That(half, Is.InRange(0.3f, 0.7f));
    }

    [Test]
    public void ItsWaterfrontIsKept()
    {
        var keep = CityKeep.Of(null, Plan());
        Assert.AreEqual(1f, keep.At(new Vector2(-200f, 200f + CityKeep.Pad * 2f - 6f)), 1e-4f, "beside its edge");
        Assert.AreEqual(1f, keep.At(new Vector2(-300f, 200f)), 1e-4f, "on its end");
        Assert.AreEqual(0f, keep.At(new Vector2(-200f, 200f + CityKeep.Pad * 2f + IslandShape.KeepFade + 6f)), 1e-4f, "past its fade");
    }

    [Test]
    public void ItsWallAndTowersAreKeptWithRoomBeyond()
    {
        var plan = Plan();
        plan.wall = new CityWall();
        plan.wall.runs.Add(new CityWallRun { line = { new Vector2(200f, 100f), new Vector2(200f, 300f) } });
        plan.wall.towers.Add(new CityWallTower { at = new Vector2(350f, 300f), wide = 6f });
        var keep = CityKeep.Of(null, plan);
        Assert.AreEqual(1f, keep.At(new Vector2(200f + CityKeep.WallPad + CityKeep.Pad - 6f, 200f)), 1e-4f, "beside the wall");
        Assert.AreEqual(0f, keep.At(new Vector2(200f + CityKeep.WallPad + Fade + 6f, 200f)), 1e-4f, "past the wall's fade");
        Assert.AreEqual(1f, keep.At(new Vector2(350f, 300f + 6f + CityKeep.WallPad + CityKeep.Pad - 6f)), 1e-4f, "beside the tower");
    }

    [Test]
    public void NothingOffItsGridIsKept()
    {
        var keep = CityKeep.Of(null, Plan());
        Assert.AreEqual(0f, keep.At(new Vector2(5000f, 5000f)));
        Assert.AreEqual(0f, keep.At(new Vector2(-5000f, -5000f)));
    }
}
