using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The birds (D14): what each does comes from what it needs, and it is all fixed by the seed, the hour
// and the clock. By night they roost; a storm keeps them ashore; by day they fish no further from home
// than their kind goes; at dusk they fly toward land and at dawn away from it; a pirate goes where
// there are birds to rob, and nowhere without that reason. A bird's round is checked in a day of 48 minutes, the
// day it was made for: in a day of 20 (B50) the flight out and home fills the whole day.
public class BirdTests
{
    static List<Colony> Home()
    {
        var all = new List<Colony>();
        Colony.Of(IslandPlan.For(1, 0, 0), all);
        return all;
    }

    static Colony Of(BirdKind kind)
    {
        foreach (var c in Home())
            if (c.kind == kind) return c;
        return null;
    }

    [Test]
    public void TheHomeIslandHasTernsAndFrigatebirds()
    {
        var tern = Of(BirdKind.Tern);
        var frigate = Of(BirdKind.Frigatebird);
        Assert.NotNull(tern);
        Assert.NotNull(frigate);
        Assert.Null(Of(BirdKind.Booby), "boobies roost on open ground: atolls, cays and islets");
        Assert.NotNull(Of(BirdKind.Hawk), "a high island has its hawk");
        Assert.Greater(tern.count, frigate.count * 3, "prey far outnumber pirates");
        // The roost is on the island's land.
        Assert.Greater(tern.island.Height(new Vector2(tern.roost.x, tern.roost.z)), 1f);
    }

    [Test]
    public void SameSeedSameBirds()
    {
        var a = Of(BirdKind.Tern);
        var b = Of(BirdKind.Tern);
        for (int i = 0; i < 10; i++)
        {
            Assert.AreEqual(a.At(i, 10.3f, 4321.0, 0f).at, b.At(i, 10.3f, 4321.0, 0f).at);
            Assert.AreEqual(a.At(i, 10.3f, 4321.0, 0f).doing, b.At(i, 10.3f, 4321.0, 0f).doing);
        }
    }

    [Test]
    public void ByNightAndInAStormTheyAreOnTheRoost()
    {
        foreach (var c in Home())
            for (int i = 0; i < c.count; i++)
            {
                foreach (float hour in new[] { 0.5f, 3f, 21f, 23.5f })
                {
                    var at = c.At(i, hour, 999.0, 0f);
                    Assert.AreEqual(BirdDoing.Roosting, at.doing, $"{c.kind.name} {i} at {hour}");
                    Assert.IsTrue(at.perched);
                    Assert.Less((at.at - c.roost).magnitude, 40f);
                }
                var ashore = c.At(i, 12f, 999.0, 0.8f);
                Assert.AreEqual(BirdDoing.Sheltering, ashore.doing, $"{c.kind.name} {i} in a storm");
                Assert.Less((ashore.at - c.roost).magnitude, 40f);
            }
    }

    [Test]
    public void ByDayTheyFishWithinTheirKindsRange()
    {
        foreach (var c in Home())
        {
            int out_ = 0;
            for (int i = 0; i < c.count; i++)
                for (double clock = 0.0; clock < Colony.Day; clock += 97.0)
                {
                    var at = c.At(i, 12f, clock, 0f);
                    float far = new Vector2(at.at.x - c.roost.x, at.at.z - c.roost.z).magnitude;
                    Assert.Less(far, c.kind.range + c.kind.wheel * 1.5f, $"{c.kind.name} {i} at {far:0} m");
                    if (far > c.island.half) out_++;
                    if (!at.perched) Assert.Greater(at.at.y, 0f, "under the sea");
                }
            if (!c.kind.pirate && !c.kind.hunter) Assert.Greater(out_, 0, $"no {c.kind.name} ever left the island");
        }
    }

    // The sign: before dusk every bird in the air is closing on its roost; after dawn, drawing away.
    [Test]
    public void AtDuskTheyFlyTowardLandAndAtDawnAway()
    {
        Colony.hourStandsStill = false; // the day running by the clock
        try { DuskAndDawn(); } finally { Colony.hourStandsStill = true; }
    }

    static void DuskAndDawn()
    {
        var c = Of(BirdKind.Tern);
        int home = 0, away = 0, flyingHome = 0, flyingOut = 0;
        for (int i = 0; i < c.count; i++)
        {
            // Dusk: half an hour before its own bedtime, and a tenth of an hour later.
            float bed = FindChange(c, i, 15f, 20f, BirdDoing.Roosting);
            var a = c.At(i, bed - 0.5f, 5000.0, 0f);
            var b = c.At(i, bed - 0.4f, 5000.0 + 0.1 * Colony.Hour, 0f);
            if (a.doing == BirdDoing.Homing)
            {
                flyingHome++;
                if ((b.at - c.roost).magnitude < (a.at - c.roost).magnitude) home++;
            }
            // Dawn: a tenth of an hour after it leaves, and a tenth later.
            float up = FindChange(c, i, 4f, 8f, BirdDoing.Outbound);
            var d = c.At(i, up + 0.1f, 5000.0, 0f);
            var e = c.At(i, up + 0.2f, 5000.0 + 0.1 * Colony.Hour, 0f);
            if (d.doing == BirdDoing.Outbound)
            {
                flyingOut++;
                if ((e.at - c.roost).magnitude > (d.at - c.roost).magnitude) away++;
            }
        }
        Assert.Greater(flyingHome, c.count * 3 / 4, "few terns fly home at dusk");
        Assert.Greater(home, flyingHome * 8 / 10, "terns flying home at dusk aren't closing on land");
        Assert.Greater(flyingOut, c.count * 3 / 4, "few terns fly out at dawn");
        Assert.Greater(away, flyingOut * 8 / 10, "terns flying out at dawn aren't leaving land");
    }

    // The same sign while the hour is set by hand and stands still: the stream still flows the right way,
    // and more of the birds are home the later in the evening it is.
    [Test]
    public void WithTheHourStandingStillTheStreamsStillFlowTheRightWay()
    {
        var c = Of(BirdKind.Tern);
        foreach (bool dusk in new[] { true, false })
        {
            int flying = 0, right = 0;
            for (int i = 0; i < c.count; i++)
            {
                float hour = dusk ? c.kind.home - 0.9f : c.kind.leave + 1.1f;
                var a = c.At(i, hour, 5000.0, 0f);
                var b = c.At(i, hour, 5003.0, 0f);
                if (a.doing != (dusk ? BirdDoing.Homing : BirdDoing.Outbound) || (b.at - a.at).magnitude > 100f) continue;
                flying++;
                float closing = (a.at - c.roost).magnitude - (b.at - c.roost).magnitude;
                if (dusk ? closing > 0f : closing < 0f) right++;
            }
            Assert.Greater(flying, 6, dusk ? "no stream at dusk" : "no stream at dawn");
            Assert.AreEqual(flying, right, dusk ? "a tern flying home isn't closing on land" : "a tern flying out isn't leaving land");
        }
        int early = 0, late = 0;
        for (int i = 0; i < c.count; i++)
        {
            if (c.At(i, c.kind.home - 1.6f, 5000.0, 0f).perched) early++;
            if (c.At(i, c.kind.home - 0.75f, 5000.0, 0f).perched) late++;
        }
        Assert.Greater(late, early, "no more terns home later in the evening");
    }

    // The first hour in a span at which a bird is doing a thing.
    static float FindChange(Colony c, int bird, float from, float to, BirdDoing doing)
    {
        for (float h = from; h < to; h += 0.02f)
            if (c.At(bird, h, 5000.0, 0f).doing == doing) return h;
        return to;
    }

    // A pirate needs a reason to go far: with birds fishing in its reach it soars over them; with none
    // (they are ashore in a storm, or it is too early) it stays near home.
    [Test]
    public void APirateGoesWhereThereAreBirdsToRob()
    {
        var pirate = Of(BirdKind.Frigatebird);
        var scratch = new List<Colony>();
        var islands = new List<IslandPlan>();
        var robbed = Colony.Robbed(1, pirate, 12f, 5000.0, null, scratch, islands);
        Assert.NotNull(robbed, "terns fish off the home island by day: someone to rob");
        Assert.IsFalse(robbed.kind.pirate);
        var ground = robbed.Ground(5000.0);
        var over = pirate.At(0, 12f, 5000.0, 0f, ground);
        Assert.AreEqual(BirdDoing.Soaring, over.doing);
        Assert.Less(new Vector2(over.at.x - ground.x, over.at.z - ground.y).magnitude, pirate.kind.wheel * 1.5f, "not over the fishing");
        Assert.Greater(over.at.y, 50f, "a frigatebird soars high");

        // Everyone ashore in a storm: no one to rob, so it idles near home.
        Assert.Null(Colony.Robbed(1, pirate, 12f, 5000.0, _ => 1f, scratch, islands));
        var idle = pirate.At(0, 12f, 5000.0, 0f);
        Assert.AreEqual(BirdDoing.Loitering, idle.doing);
        Assert.Less(new Vector2(idle.at.x - pirate.roost.x, idle.at.z - pirate.roost.z).magnitude, pirate.island.half + pirate.kind.range * 0.2f + 400f, "it went far with no reason");
        // Too early for the terns to be out.
        Assert.Null(Colony.Robbed(1, pirate, 6f, 5000.0, null, scratch, islands));
    }

    // The hunter: it never leaves its island; once in each round it comes down low over the terns'
    // roost; while it does, every tern there is up in the air over the roost; and none of this by night.
    [Test]
    public void AHawkHuntsTheRoostAndTheTernsGoUp()
    {
        Colony hawk = null, terns = null;
        foreach (var c in Home())
        {
            if (c.kind == BirdKind.Hawk) hawk = c;
            if (c.kind == BirdKind.Tern) terns = c;
        }
        Assert.NotNull(hawk, "the home island has no hawk");
        Assert.AreSame(hawk, terns.hunter);
        Assert.AreSame(terns, hawk.quarry);
        Assert.Greater(hawk.roost.y, terns.roost.y, "the hawk roosts on the high ground");
        float nearest = float.MaxValue, furthest = 0f;
        double stoop = -1.0;
        for (double clock = 2000.0; clock < 2000.0 + hawk.Hunt; clock += 0.25)
        {
            var at = hawk.At(0, 12f, clock, 0f);
            furthest = Mathf.Max(furthest, new Vector2(at.at.x - hawk.island.centre.x, at.at.z - hawk.island.centre.y).magnitude);
            float d = (at.at - terns.roost).magnitude;
            if (d < nearest)
            {
                nearest = d;
                stoop = clock;
            }
        }
        Assert.Less(furthest, hawk.island.half, "the hawk left its island");
        Assert.Less(nearest, 12f, "the hawk never came down on the roost");
        // At the bottom of the stoop: the terns that would be sitting there are up over the roost.
        int sitting = 0, up = 0;
        for (int i = 0; i < terns.count; i++)
        {
            var at = terns.At(i, 12f, stoop, 0f);
            if (new Vector2(at.at.x - terns.roost.x, at.at.z - terns.roost.z).magnitude > 60f) continue; // out fishing
            if (at.perched) sitting++;
            if (at.doing == BirdDoing.Alarmed && at.at.y > terns.roost.y + 5f) up++;
        }
        Assert.AreEqual(0, sitting, "terns sat still under a stooping hawk");
        Assert.Greater(up, 0, "no tern at the roost to alarm");
        // Half a round later all is calm; and by night nothing stirs.
        Assert.AreEqual(0f, hawk.Alarm(12f, stoop + hawk.Hunt * 0.5, 0f));
        Assert.AreEqual(0f, hawk.Alarm(23f, stoop, 0f));
        Assert.AreEqual(BirdDoing.Roosting, hawk.At(0, 23f, stoop, 0f).doing);
        for (int i = 0; i < terns.count; i++) Assert.AreEqual(BirdDoing.Roosting, terns.At(i, 23f, stoop, 0f).doing);
    }

    // A bird's place never jumps while the clock runs at a fixed hour: it can be flown after.
    [Test]
    public void ABirdsPlaceMovesNoFasterThanItFlies()
    {
        var was = Pace.Settings;
        try
        {
            var longDay = was;
            longDay.dayMinutes = 48f;
            Pace.Use(longDay);
            foreach (var c in Home())
                for (int i = 0; i < Mathf.Min(c.count, 12); i++)
                {
                    var before = c.At(i, 11f, 3000.0, 0f);
                    for (int s = 1; s <= 1500; s++)
                    {
                        var now = c.At(i, 11f, 3000.0 + s * 0.5, 0f);
                        bool quick = now.diving || before.diving || now.doing == BirdDoing.Stooping || before.doing == BirdDoing.Stooping || now.doing == BirdDoing.Alarmed || before.doing == BirdDoing.Alarmed;
                        Assert.Less((now.at - before.at).magnitude, c.kind.speed * 0.5f * 1.6f + (quick ? 16f : 0f), $"{c.kind.name} {i} at step {s}: {before.doing} to {now.doing}");
                        before = now;
                    }
                }
        }
        finally { Pace.Use(was); }
    }
}
