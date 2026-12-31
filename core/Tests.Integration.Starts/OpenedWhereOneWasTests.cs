// A start that goes on from a save, played through on the first world's own islands as a player has them: at each place one may have saved, the islands are asked for round that place and made nearest first, and one is let in with that one island solid, before home and before the island a new game wakes on.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class OpenedWhereOneWasTests
{
    static IslandPlan On(string where, IslandWorld world) => where switch
    {
        "home's village" => world.Home(1),
        "the island one wakes on" => world.Wreck(1),
        "the forest island" => world.Forest(1),
        _ => world.NearIsle(1),
    };

    static List<IslandPlan> RaisedRound(Vector2 at)
    {
        var near = new List<IslandPlan>();
        IslandWorld.Current.Near(1, at, Reach.BuildWithin, near);
        return near.Where(p => (p.centre - at).magnitude - p.half <= Reach.BuildWithin).OrderBy(p => WhoComesFirst.Rank(p.centre - at, p.half, Vector2.zero)).ToList();
    }

    static (IslandPlan needs, List<IslandPlan> solid) LetIn(OpensAtTheSave saved)
    {
        var raised = RaisedRound(saved.Flat);
        var under = IslandPlan.GroundUnder(raised, p => p, saved.Flat);
        float? land = under?.Height(saved.Flat);
        for (int made = 0; made <= raised.Count; made++)
        {
            var solid = raised.Take(made).ToList();
            if (saved.There(new OpensAtTheSave.Under { known = true, land = land, solid = under != null && solid.Contains(under), laid = true }, 0.1f, made)) return (saved.NeedsLand(land) ? under : null, solid);
        }
        Assert.Fail("never let in");
        return default;
    }

    [Test]
    public void TheSaveAndTheStartHoldOneForAsLong() => Assert.AreEqual(CrewToCome.OwnLandWaitedFor, OpensAtTheSave.HeldFor);

    [TestCase("home's village")]
    [TestCase("the island one wakes on")]
    [TestCase("the forest island")]
    [TestCase("the near village")]
    public void AshoreOnlyTheIslandUnderOnesFeetIsWaitedFor(string where)
    {
        var plan = On(where, IslandWorld.Current);
        var at = where == "the forest island" ? plan.tall.landing : where == "the near village" ? plan.centre : plan.village;
        var was = new OpensAtTheSave(new Vector3(at.x, plan.Height(at) + 0.1f, at.y), 0f, false);
        var (needs, solid) = LetIn(was);
        TestContext.Out?.WriteLine($"{where}: let in with {string.Join(", ", solid.Select(p => p.kind))} of {string.Join(", ", RaisedRound(was.Flat).Select(p => p.kind))}");
        Assert.AreSame(plan, needs);
        Assert.AreEqual(1, solid.Count, "and it is the first one made");
    }

    [Test]
    public void AtSeaNoneIs()
    {
        var home = IslandWorld.Current.Home(1);
        foreach (var at in new[] { home.DockHead + home.villageWay * 1500f, new Vector2(20000f, -9000f) })
        {
            var (needs, solid) = LetIn(new OpensAtTheSave(new Vector3(at.x, 0.5f, at.y), 0f, true));
            Assert.IsNull(needs);
            Assert.AreEqual(0, solid.Count);
        }
    }

    [Test]
    public void TiedToHomesDockTheDocksShoreIsWaitedFor()
    {
        var home = IslandWorld.Current.Home(1);
        Assert.AreSame(home, LetIn(new OpensAtTheSave(new Vector3(home.DockHead.x, 0.5f, home.DockHead.y), 0f, true)).needs);
    }
}
