// The watch over the fresh scars as it is played (#1661): the crack is heard six seconds before a block and again just before it, the block lands once, a jump of the clock lets nothing fall late, a gong is answered with pebbles, and who is far off hears nothing of it.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ScarWatchTests
{
    static readonly FreshScar scar = new(7, new Vector3(0f, 25f, 0f), new Vector3(0f, 0f, -3f), new Vector3(0f, 0f, -1f), 20f, 18f, 4f);

    static ScarWatch Watching(Vector3 eye)
    {
        var watch = new ScarWatch();
        watch.Take(Vector3.zero, scar, (_, _, _) => 1f, eye);
        return watch;
    }

    static List<(double at, ScarWatch.Heard heard)> Run(ScarWatch watch, Vector3 eye, double from, double to, double step, double struck = double.NegativeInfinity)
    {
        var all = new List<(double, ScarWatch.Heard)>();
        for (double t = from; t <= to; t += step)
        {
            watch.Step(t, eye, _ => 0f, Vector3.zero, struck);
            all.AddRange(watch.heard.Select(h => (t, h)));
        }
        return all;
    }

    [Test]
    public void ACrackThenARattleThenTheBlock()
    {
        var eye = new Vector3(0f, 2f, -60f);
        var block = ScarFalls.NextBlock(scar, 9000.0);
        var heard = Run(Watching(eye), eye, block.at - 12.0, block.at + 8.0, 1.0 / 30.0);
        var cracks = heard.Where(h => h.heard.name == ScarHeard.Crack).Select(h => h.at).ToList();
        var blocks = heard.Where(h => h.heard.name == ScarHeard.Block).Select(h => h.at).ToList();
        Assert.That(cracks.Count, Is.EqualTo(2));
        Assert.That(cracks[0], Is.EqualTo(block.at - ScarFalls.WarnsBefore).Within(0.05));
        Assert.That(blocks.Count, Is.EqualTo(1));
        Assert.That(blocks[0], Is.EqualTo(block.at + block.drops).Within(0.05));
        Assert.That(heard.Count(h => h.heard.name == ScarHeard.Pebble && h.at > cracks[0] && h.at < block.at), Is.GreaterThanOrEqualTo(5));
    }

    [Test]
    public void AJumpOfTheClockLetsNothingFallLate()
    {
        var eye = new Vector3(0f, 2f, -60f);
        var watch = Watching(eye);
        var block = ScarFalls.NextBlock(scar, 9000.0);
        watch.Step(block.at - 3000.0, eye, _ => 0f, Vector3.zero, double.NegativeInfinity);
        watch.Step(block.at + 60.0, eye, _ => 0f, Vector3.zero, double.NegativeInfinity);
        Assert.That(watch.heard, Is.Empty);
        Assert.That(watch.stones.Count, Is.EqualTo(1), "the block lies where it came to rest");
        Assert.That(watch.stones[0].lands, Is.False);
        Vector3 at = watch.stones[0].at, lies = block.Lies;
        Assert.That(new Vector2(at.x - lies.x, at.z - lies.z).magnitude, Is.LessThan(0.01f));
    }

    [Test]
    public void AGongIsAnsweredWithPebbles()
    {
        var eye = new Vector3(0f, 2f, -60f);
        double quiet = ScarFalls.NextBlock(scar, 9000.0).at + 200.0;
        int calm = Run(Watching(eye), eye, quiet, quiet + 20.0, 0.1).Count, struck = Run(Watching(eye), eye, quiet, quiet + 20.0, 0.1, quiet + 1.0).Count;
        Assert.That(struck, Is.GreaterThanOrEqualTo(calm + 5));
    }

    [Test]
    public void FarOffNothingIsWatched()
    {
        var eye = new Vector3(0f, 2f, -900f);
        Assert.That(Watching(eye).Near, Is.Zero);
    }

    [Test]
    public void ABoatIsHitOnlyWhereSheIs()
    {
        Assert.That(ScarWatch.OnDeck(new Vector3(1f, 5f, 2f), 3f, 5f, 0.8f));
        Assert.That(ScarWatch.OnDeck(new Vector3(4f, 0f, 0f), 3f, 5f, 0.8f), Is.False);
        Assert.That(ScarWatch.Patches(1f), Is.EqualTo(ScarWatch.MostPatches));
    }

    [Test]
    public void ABlockSeenAtRestIsSolidWhereItLiesAndNotWhereTheLastOneLay()
    {
        var eye = new Vector3(0f, 2f, -60f);
        var first = ScarFalls.NextBlock(scar, 9000.0);
        var next = ScarFalls.NextBlock(scar, first.at + 1.0);
        var watch = Watching(eye);
        var solid = new LainBlock();
        bool Laid(double now)
        {
            watch.Step(now, eye, _ => 0f, Vector3.zero, double.NegativeInfinity);
            var stone = watch.stones.Single(s => s.fall.block);
            return solid.Moves(stone.fall, stone.since >= stone.fall.Lasts);
        }
        Assert.That(Laid(first.at + 60.0), Is.True);
        Assert.That(solid.Lies);
        Assert.That(Laid(first.at + 61.0), Is.False, "it lies still");
        Assert.That(Laid(next.at + 60.0), Is.True, "another lies there now, seen only at rest");
        Assert.That(solid.Lies);
        Assert.That(solid.Moves(next, false), Is.True);
        Assert.That(solid.Lies, Is.False, "one that falls is not solid");
    }
}
