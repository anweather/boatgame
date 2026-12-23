// The walk up home's hill and its gardens as plain sums (#202): off unless asked for; the path's bends in order and apart, the seat beside the shrine looking to the village, a way on to the stream no steeper than a walker takes; a sight hides only what stands up into it; and home told of its planting only on the grown island.
using NUnit.Framework;
using UnityEngine;

public class HomeWalkTests
{
    static readonly System.Lazy<IslandPlan> plan = new(() => IslandPlan.MakeGrownHome(1));

    static HomeWalk Walk() => new(plan.Value, p => plan.Value.Height(plan.Value.centre + p));

    [Test]
    public void OffUnlessAskedFor()
    {
        Assert.IsFalse(HomePlantedSwitch.On);
        Assert.AreEqual("-home-planted", HomePlantedSwitch.Asked);
        Assert.IsNull(HomePlanted.For(IslandPlan.MakeHome(1)), "today's smaller home is never planted");
        var world = new IslandWorld(new IslandOptions(homeGrown: true));
        Assert.IsNull(world.Home(1).planted);
        Assert.IsTrue(world.PlantHome(true));
        Assert.IsFalse(world.PlantHome(true));
        Assert.IsNotNull(world.Home(1).planted);
    }

    [Test]
    public void ThePathHasFiveBendsAndASeatAtItsTop()
    {
        var walk = Walk();
        Assert.AreEqual(5, walk.bends.Count);
        for (int k = 1; k < walk.bends.Count; k++) Assert.GreaterOrEqual(walk.bends[k].along - walk.bends[k - 1].along, HomeWalk.BendsApart);
        Assert.AreEqual(HomeWalk.SeatOff, (walk.seat - walk.top).magnitude, 0.01f);
        Assert.Greater(Vector2.Dot(walk.seat - walk.top, walk.toVillage), 0f);
        Assert.Greater((walk.seat + plan.Value.centre - plan.Value.path.StormShrine).magnitude, 1.5f);
        Assert.Greater((walk.seat + plan.Value.centre - plan.Value.path.CalmStone).magnitude, 1.5f);
    }

    [Test]
    public void TheWayOnIsAWalkToTheStream()
    {
        var walk = Walk();
        Assert.Greater(walk.onward.Count, 10);
        for (int k = 1; k < walk.onward.Count; k++)
        {
            float rise = Mathf.Abs(plan.Value.Height(plan.Value.centre + walk.onward[k]) - plan.Value.Height(plan.Value.centre + walk.onward[k - 1]));
            Assert.Less(rise / (walk.onward[k] - walk.onward[k - 1]).magnitude, 0.6f, $"at {walk.onward[k]}");
        }
        Assert.Less(plan.Value.Grown.StreamDistance(plan.Value.centre + walk.onward[walk.onward.Count - 1]), 14f);
    }

    [Test]
    public void ASightHidesOnlyWhatStandsUpIntoIt()
    {
        var sight = new HomeWalk.Sight { from = new Vector3(0f, 20f, 0f), to = new Vector3(100f, 0f, 0f), halfFrom = 2f, halfTo = 10f };
        Assert.IsTrue(sight.Hides(new Vector2(50f, 0f), 2f, 12f));
        Assert.IsFalse(sight.Hides(new Vector2(50f, 0f), 2f, 8f), "under the line");
        Assert.IsFalse(sight.Hides(new Vector2(50f, 20f), 2f, 12f), "beside it");
        Assert.IsFalse(sight.Hides(new Vector2(-5f, 0f), 2f, 40f), "behind the eye");
    }
}
