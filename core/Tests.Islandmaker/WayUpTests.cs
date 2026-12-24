using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The way up to the city above the clouds (WayUpLine, WayUpRock, WayUp): it climbs from the quay to the shoulder with no gap and no wall in it, every stage is there in its order, there is a floor under every point and room over it, the basket hangs clear, and the solid is the same however often it is asked.
public sealed class WayUpTests
{
    [Test]
    public void The_way_climbs_through_its_stages_in_order_and_no_step_of_it_is_too_steep()
    {
        var spots = WayUpLine.Spots;
        Assert.That(spots[0].at.y, Is.LessThan(2f));
        Assert.That(spots[^1].at.y, Is.EqualTo(406f).Within(0.5f));
        for (int i = 1; i < spots.Length; i++)
        {
            Assert.That((int)spots[i].stage, Is.GreaterThanOrEqualTo((int)spots[i - 1].stage));
            Assert.That((spots[i].at - spots[i - 1].at).magnitude, Is.LessThan(1.8f), $"a gap at {spots[i].at}");
            Assert.That(spots[i].climbs, Is.InRange(-0.12f, 1.15f), $"at {spots[i].at}");
        }
        Assert.That(spots.Select(s => s.stage).Distinct().Count(), Is.EqualTo(6));
        Assert.That(spots[^1].gone, Is.InRange(1250f, 1700f), "some twelve minutes with what one stops for");
    }

    [Test]
    public void There_is_rock_under_every_point_of_the_way_and_room_over_it()
    {
        foreach (var s in WayUpLine.Spots.Where((_, i) => i % 5 == 0))
        {
            Assert.That(WayUpRock.Rock(s.at - Vector3.up * 0.6f), Is.GreaterThan(0f), $"nothing under {s.at}");
            foreach (float up in new[] { 0.5f, 1.2f, 1.9f }) Assert.That(WayUpRock.Rock(s.at + Vector3.up * up), Is.LessThan(0f), $"rock at {up} m over {s.at}");
        }
    }

    [Test]
    public void The_basket_hangs_clear_of_the_rock_at_both_its_ends()
    {
        for (float y = 4f; y < 190f; y += 2f) Assert.That(WayUpRock.Rock(new Vector3(WayUpRock.LiftFoot.x, y, WayUpRock.LiftFoot.z)), Is.LessThan(-1.2f), $"at the foot, {y} m");
        for (float y = 232f; y < 410f; y += 2f) Assert.That(WayUpRock.Rock(new Vector3(WayUpRock.LiftHead.x, y, WayUpRock.LiftHead.z)), Is.LessThan(-1.2f), $"at the head, {y} m");
    }

    [Test]
    public void On_the_rib_there_is_nothing_on_either_hand()
    {
        var spots = WayUpLine.Spots.Where(s => s.stage == WayStage.Out && s.at.y is > 325f and < 385f).ToArray();
        Assert.That(spots, Is.Not.Empty);
        int open = spots.Count(s => new[] { -1f, 1f }.All(hand => WayUpRock.Rock(s.at + s.side * (hand * 9f) - Vector3.up * 3f) < 0f));
        Assert.That(open, Is.GreaterThan(spots.Length * 2 / 3));
    }

    [Test]
    public void Its_houses_and_works_are_made_alike_each_time()
    {
        Assert.That(WayUp.Buildings.Count, Is.EqualTo(10));
        var one = WayUpWorks.Pieces();
        var two = WayUpWorks.Pieces();
        Assert.That(two.Select(p => (p.recipe.type, p.corner)), Is.EqualTo(one.Select(p => (p.recipe.type, p.corner))));
        Assert.That(one.Count(p => p.recipe.type == "the basket"), Is.EqualTo(1));
    }
}
