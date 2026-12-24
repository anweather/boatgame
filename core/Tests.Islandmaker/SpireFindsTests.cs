// What one finds on the islands of spires (brief 427): the stone that points lies on open ground on the saddle, level, beside the way and not on it, and in most worlds one sees from it the island it points to; the nest lies on a needle's broken top with the rope at it; every piece is made on the ground; and the great one shows the sea one lamp.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SpireFindsTests
{
    [Test]
    public void TheStoneLiesLevelOnTheSaddleClearOfTheNeedles([Values(SpireSize.Small, SpireSize.Middle)] SpireSize size, [Values(1, 7, 406, 90210)] int seed)
    {
        var isle = new SpireIsle(seed, size);
        var at = SpireFinds.StoneAt(isle);
        Assert.IsTrue(SpireWay.Clear(isle, at, 1.5f), "in a needle");
        var saddle = new Vector2(isle.way.Saddle.x, isle.way.Saddle.z);
        Assert.Less((at - saddle).magnitude, 12f);
        Assert.IsTrue(isle.way.Nearest(at, out float off, out _));
        Assert.Greater(off, 1.6f, "one walks into it");
        for (int k = 0; k < 8; k++) Assert.Less(Mathf.Abs(isle.Land(at + IslandShape.Compass(45f * k)) - isle.Land(at)), 0.75f, "it lies aslant");
    }

    [Test]
    public void OnTheWayThereIsAPlaceFromWhichOneSeesOnesOwnRaft([Values(SpireSize.Small, SpireSize.Middle)] SpireSize size, [Values(1, 7, 406, 90210)] int seed)
    {
        var isle = new SpireIsle(seed, size);
        Assert.GreaterOrEqual(isle.way.browAt, 0, "no such place");
        var brow = isle.way.Brow(isle);
        Vector3 eye = new(brow.x, isle.Land(brow) + 1.65f, brow.y), raft = new(isle.RaftLies.x, 1f, isle.RaftLies.y);
        for (int k = 1; k < 200; k++)
        {
            var p = Vector3.Lerp(eye, raft, k / 200f);
            Assert.Less(isle.Land(new Vector2(p.x, p.z)), p.y, $"the land hides it, {k / 2}% of the way");
            Assert.Less(isle.Rock(p), 0f, "a needle hides it");
        }
        Assert.Greater(eye.y, 15f);
        TestContext.Out?.WriteLine($"{size} {seed}: from {eye.y:0} m, {(eye - raft).magnitude:0} m from the raft, {isle.way.browAt * SpireWay.Apart:0} m up the way of {isle.way.length:0}");
    }

    [Test]
    public void TheNestLiesOnTheFarNeedlesBrokenTop([Values(1, 7, 406, 90210)] int seed)
    {
        var isle = new SpireIsle(seed, SpireSize.Middle);
        var rope = isle.rope;
        Assert.Greater(isle.Spires(rope.far + Vector3.down * 3f), 0f, "nothing under the nest");
        Assert.Less(isle.Spires(rope.far + Vector3.up * 3f), 0f, "the nest is in the rock");
        Assert.Greater(rope.far.y - isle.Land(new Vector2(rope.far.x, rope.far.z)), SpireRope.LeastOver);
        Assert.Greater(isle.spires.SelectMany(s => s.blades).Count(b => (b.heart - new Vector2(rope.far.x, rope.far.z)).magnitude < 0.1f), 0);
    }

    [Test]
    public void EveryFindIsMadeOnTheGround([Values(SpireSize.Small, SpireSize.Middle)] SpireSize size)
    {
        var isle = new SpireIsle(7, size);
        var plan = SpireFinds.Of(isle, 40f, isle.Land);
        CollectionAssert.IsSubsetOf(size == SpireSize.Small ? new[] { SpireFinds.Pointer, SpireFinds.Fire, SpireFinds.Tied } : new[] { SpireFinds.Pointer, SpireFinds.Fire, SpireFinds.Rope, SpireFinds.Nest }, plan.pieces.Select(p => p.recipe.type).ToList());
        Assert.AreEqual(plan.pieces.Count, plan.pieces.Select(p => p.corner).Distinct().Count());
        var place = new SmallPlace("finds", plan, (x, z) => isle.Land(new Vector2(x, z)), 24000);
        Assert.Greater(place.triangles.Count, 0);
        Assert.AreEqual(1, place.rests.Count, "one sits on the stone");
    }

    [Test]
    public void TheStonePointsAtAnIslandAndInMostPlacesOneSeesIt([Values(1, 2)] int world)
    {
        var isles = new SpireIslesHanded(new IslandWorld()).Of(world).Where(i => i.place.size != SpireSize.Great).ToList();
        foreach (var isle in isles)
        {
            float toward = isle.Toward;
            var at = isle.place.centre + SpireFinds.StoneAt(isle.Shape);
            Assert.Less(isle.others.Min(o => Mathf.Abs(Mathf.DeltaAngle(toward, IslandShape.Bearing(World.Offset(at, o.centre))))), 0.5f, "it points at nothing");
            TestContext.Out?.WriteLine($"world {world}, {isle.place.size}: points to {toward:0}, {(isle.Sees ? "seen from it" : "not seen")}");
        }
        Assert.GreaterOrEqual(isles.Count(i => i.Sees), isles.Count * 2 / 3);
    }

    [Test]
    public void TheGreatOneShowsTheSeaOneLampAndTheOthersNone()
    {
        Assert.IsNull(SpireFinds.LampAt(new SpireIsle(7, SpireSize.Middle)));
        var isle = new SpireIsle(406, SpireSize.Great);
        var lamp = SpireFinds.LampAt(isle);
        Assert.IsTrue(lamp.HasValue);
        Assert.Less(isle.Rock(lamp.Value), 0f, "in the rock");
        int open = Enumerable.Range(0, 24).Count(k => SpireFinds.Open(isle, lamp.Value, IslandShape.Compass(15f * k), -lamp.Value.y / (isle.half + 4000f)));
        TestContext.Out?.WriteLine($"the lamp at {lamp.Value}, seen from {open} of 24 sides, from the landing's side {SpireFinds.Open(isle, lamp.Value, IslandShape.Compass(180f), -lamp.Value.y / (isle.half + 4000f))}");
        Assert.GreaterOrEqual(open, 6);
    }
}
