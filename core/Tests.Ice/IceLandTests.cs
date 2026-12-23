// The islands the drifting ice keeps clear of (#1553): asked through the far view's face, they are the very islands the plan has near, in the same order, and the ice laid round them is the same piece for piece, on seeds 1 to 20 along the whole of the ice wall.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class IceLandTests
{
    const int Seeds = 20, Places = 5;
    const float Beyond = 3000f, Reach = 2500f;

    static List<Vector3> ByThePlan(int seed, Vector2 at)
    {
        var plans = new List<IslandPlan>();
        IslandPlan.NearInWorld(seed, at, IceDrift.BergReach + Beyond, plans);
        return plans.ConvertAll(p => new Vector3(p.centre.x, p.centre.y, p.half));
    }

    [Test]
    public void TheIceKeepsClearOfTheSameIslandsAsThePlanHas()
    {
        int islands = 0, pieces = 0, moved = 0;
        var scratch = new List<IslandSeen>();
        var land = new List<Vector3> { Vector3.one };
        var laid = new List<IceDrift.Piece>();
        var before = new List<IceDrift.Piece>();
        var bare = new List<IceDrift.Piece>();
        for (int seed = 1; seed <= Seeds; seed++)
            for (int k = 0; k < Places; k++)
            {
                var at = new Vector2(World.West + (k + 0.5f) / Places * World.Around, IceWall.Line - 2500f);
                var plan = ByThePlan(seed, at);
                IceDrift.LandNear(seed, at, IceDrift.BergReach + Beyond, scratch, land);
                Assert.That(land, Is.EqualTo(plan), $"seed {seed} at {at}");
                islands += plan.Count;
                foreach (var near in plan)
                {
                    var by = new Vector2(near.x, Mathf.Min(near.y, IceWall.Line - 200f));
                    if (IceWall.Line - by.y > 6000f) continue;
                    IceDrift.Near(seed, by, 500.0, Reach, plan, before);
                    IceDrift.Near(seed, by, 500.0, Reach, land, laid);
                    IceDrift.Near(seed, by, 500.0, Reach, null, bare);
                    Assert.That(laid, Is.EqualTo(before), $"seed {seed} by the island at {near}");
                    pieces += laid.Count;
                    if (!bare.ConvertAll(p => p.clear).TrueForAll(c => laid.Exists(p => p.clear == c))) moved++;
                    break;
                }
            }
        TestContext.Out?.WriteLine($"{islands} islands near the ice, {pieces} pieces the same, the islands told in the ice at {moved} places");
        Assert.That(islands, Is.GreaterThan(Seeds));
        Assert.That(pieces, Is.GreaterThan(1000));
        Assert.That(moved, Is.GreaterThan(0), "somewhere an island keeps the ice off");
    }
}
