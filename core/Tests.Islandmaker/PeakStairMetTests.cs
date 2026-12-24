// The rock beside the stair up the mountain and what one meets on the stair itself (PeakStairRock, PeakStairMet): the rock is beside one for a good part of the way and never in it; from every lamp the next is a hundred steps on; the goat leaves room to go by; the hole in the steps is as deep as it looks and the planks reach over it; the harbour's bell is heard up to its bench and not above; and the rain ends where the first dry step is.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PeakStairMetTests
{
    static PeakStop[] Squares => PeakStops.Reaches;

    [Test]
    public void TheRockIsAtOnesHandAndNeverInTheWay()
    {
        int with = 0, all = 0;
        foreach (var stop in Squares)
        {
            var ground = new PeakStopGround(stop);
            foreach (var spot in PeakStairWorks.Mine(stop))
            {
                var c = PeakStairRock.Of(stop, spot);
                all++;
                if (c.high <= 0f) continue;
                with++;
                for (float up = 0f; up < 2.4f; up += 0.2f)
                {
                    var p = PeakStairRock.Front(c, up);
                    float off = PeakStair.Off(p.x + stop.seat.corner.x, p.z + stop.seat.corner.y, out _);
                    Assert.Greater(off, PeakStair.Half + 0.2f, $"{stop.key} at {p}");
                    if (up > 0.2f && up < c.high - 0.3f) Assert.Less(ground.Height(p.x, p.z), p.y, $"{stop.key}: the ground has swallowed the rock at {p}");
                }
            }
        }
        Assert.Greater(with / (float)all, 0.45f, "how much of the way has rock beside it");
    }

    [Test]
    public void EveryHundredStepsALamp()
    {
        var lamps = Squares.SelectMany(s => s.Settlement().pieces.Where(p => p.recipe.type.StartsWith("a lamp")).Select(p => p.corner.y)).OrderBy(y => y).ToArray();
        Assert.Less(lamps[0], 30f);
        for (int i = 1; i < lamps.Length; i++) Assert.Less(lamps[i] - lamps[i - 1], PeakStairMet.LampsEvery + 6f, $"no lamp from {lamps[i - 1]:0} m up");
        Assert.AreEqual(100, PeakStairMet.LampsEvery / PeakStairWorks.Riser, 0.5f);
    }

    [Test]
    public void EveryLampShinesWhereItHangs()
    {
        foreach (var stop in PeakStops.Everywhere)
        {
            var pieces = stop.Settlement().pieces.Where(p => p.recipe.type.StartsWith("a lamp")).ToArray();
            foreach (var (recipe, _, _) in pieces)
            {
                Assert.IsNotEmpty(recipe.glows, stop.key);
                foreach (var g in recipe.glows) Assert.Less(recipe.near.Where(n => n.look == CityLooks.OiledLamp).Min(n => (n.at - g.at).magnitude), 0.1f, $"{recipe.type} in {stop.key} shines at {g.at}");
            }
        }
        Assert.GreaterOrEqual(Squares.Sum(s => s.Settlement().pieces.Count(p => p.recipe.type.StartsWith("a lamp"))), 70);
    }

    [TestCase("the goat that will not move")]
    [TestCase("the step that has gone")]
    [TestCase("the brow over the first dry steps")]
    [TestCase("the bench with the names")]
    [TestCase("the last of the harbour's bell")]
    public void OneComesUponItOnce(string what) => Assert.AreEqual(1, Squares.Sum(s => s.Settlement().pieces.Count(p => p.recipe.type == what)));

    [Test]
    public void ThePlanksReachOverTheHole()
    {
        var spots = PeakStair.Legs[PeakStairMet.Broken.leg];
        var gone = spots.Where(s => PeakStairMet.Gone(s)).ToArray();
        Assert.That(gone.Length, Is.InRange(2, 3));
        var middle = gone[0].at;
        Assert.Less(PeakSeats.Made(middle.x, middle.z), middle.y - 0.6f);
        foreach (var end in new[] { spots[PeakStairMet.Broken.k], spots[PeakStairMet.Broken.k + 3] }) Assert.Greater(PeakSeats.Made(end.at.x, end.at.z), end.at.y - 0.3f);
    }

    [Test]
    public void TheBellIsLastHeardAtItsBenchAndTheRainEndsAtTheBrow()
    {
        Assert.Greater(WayUpAir.Bell(20f), WayUpAir.Bell(400f));
        Assert.Greater(WayUpAir.Bell(PeakStairMet.BellAt + 1f), 0.1f);
        Assert.AreEqual(0f, WayUpAir.Bell(PeakStairMet.BellAt + 10f));
        Assert.IsTrue(PeakStair.StopsAt.Contains(PeakStairMet.BellAt));
        float dry = PeakStairMet.At(PeakStairMet.Dry).at.y;
        Assert.AreEqual(0f, WayUpAir.Rain(dry, 1500f, 0f));
        Assert.Greater(WayUpAir.Rain(dry - 60f, 1500f, 0f), 0f);
    }
}
