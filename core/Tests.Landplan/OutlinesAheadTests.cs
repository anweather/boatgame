// The first look of every island of a world is worked out by the workers once its sea is laid (brief 627), so the thread that draws measures none, not as one sails into a new square of the sea nor after a jump: counted by the islands it measures itself, not by the clock. Each is the island it would have measured, and one let go far astern is there again, unmeasured, when one comes back.
using System.Collections.Generic;
using System.Threading;
using NUnit.Framework;
using UnityEngine;

public class OutlinesAheadTests
{
    const int Seed = 1;

    [Test]
    public void SailingAndJumpingTheThreadThatDrawsMeasuresNoIslandAndEachIsTheSame()
    {
        var world = new IslandWorld();
        var made = MadeIslands.Use(world, true);
        try
        {
            var placed = made.PlacedIn(Seed);
            for (int tries = 0; !made.OutlinesMade; tries++)
            {
                Assert.That(tries, Is.LessThan(12000), "every island's first look within a minute");
                Thread.Sleep(5);
            }
            int before = MadeIslands.OutlinesOnThisThread;
            var near = new List<IslandPlan>();
            var seen = new HashSet<Vector2>();
            for (int k = 0; k < 400; k++) Look(new Vector2(6000f + 60f * k, 9000f + 20f * k));
            for (int k = 0; k < 20; k++) Look(new Vector2(-30000f * (1 + k % 5), 30000f * (k / 5 - 2)));
            void Look(Vector2 at)
            {
                world.Near(Seed, at, 25000f, near);
                foreach (var p in near) seen.Add(World.Wrap(p.centre));
            }
            Assert.That(seen.Count, Is.GreaterThan(100));
            Assert.That(MadeIslands.OutlinesOnThisThread, Is.EqualTo(before));
            int alike = 0;
            foreach (var p in placed)
            {
                world.Near(Seed, p.centre, 10f, near);
                if (near.Find(o => o.seed == p.recipe.seed && o.outline) is not { } shown) continue;
                var alone = MadeIslands.Outline(p);
                Assert.That((shown.peak, shown.hills, shown.half, shown.radius), Is.EqualTo((alone.peak, alone.hills, alone.half, alone.radius)));
                alike++;
            }
            Assert.That(alike, Is.GreaterThan(100));
            made.LetGoFarFrom(new Vector2(200000f, 200000f));
            world.Near(Seed, new Vector2(6000f, 9000f), 25000f, near);
            Assert.That(MadeIslands.OutlinesOnThisThread, Is.EqualTo(before + alike), "only this test's own measuring, none for the way back");
        }
        finally { MadeIslands.Stop(world); }
    }
}
