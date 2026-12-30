using NUnit.Framework;
using UnityEngine;

// A passage by sky and sea (brief 535): the island is never in sight from home, the sun board and the marks say the same way hours later, a bow left alone wanders off, a friend holds what he is shown, and every sign is over the land it tells of.
public class FindingTheWayTests
{
    static readonly PassageSigns.Settings By = PassageSigns.Settings.Usual;

    [Test]
    public void APassageBetweenTrueIslandsLiesBetweenThemInTheAirItIsGiven()
    {
        Vector2 from = new(World.East - 4000f, 2000f), to = new(World.West + 5000f, 3000f);
        var p = new WayPassage(3, 1, new WayPassage.Between { from = from, fromRadius = 500f, to = to, radius = 400f, top = 30f, reach = 5000f, cloud = true, covered = t => t < 100f ? 1f : 0f, raised = t => 5000f - t });
        Assert.That(p.length, Is.EqualTo(World.Distance(from, to)).Within(1f), "over the world's seam");
        Assert.That(p.ToShore(p.start), Is.EqualTo(p.length - 500f - WayPassage.OffTheBeach - 400f).Within(1f));
        Assert.AreEqual((1f, 0f, 4000f), (p.Overcast(0f), p.NorthBank(200f), p.ReachAt(1000f)));
        Assert.IsTrue(p.cloud);
        Assert.AreEqual(new WayPassage(3, 1).reach, new WayPassage(3, 1).ReachAt(1000f), "a made-up one keeps its air");
    }

    [Test]
    public void NoEyeAtHomeSeesTheIsland()
    {
        for (int seed = 1; seed <= 40; seed++)
        {
            var p = new WayPassage(seed, seed % 5);
            Assert.That(p.length, Is.InRange(WayPassage.Nearest, WayPassage.Farthest));
            for (float t = 0f; t < 1200f; t += 100f)
            {
                var s = PassageSigns.At(p, p.start, t, By);
                Assert.That(s.land + s.cloud + s.green + s.smoke + s.birds, Is.EqualTo(0f), $"seed {seed} at {t}");
            }
        }
    }

    [Test]
    public void TheIslandShowsToWhoeverComesNearByDay()
    {
        for (int seed = 1; seed <= 40; seed++)
        {
            var p = new WayPassage(seed, 0);
            Assert.That(PassageSigns.At(p, p.isle - WayPassage.Way(p.bearing) * (p.radius + 700f), 200f, By).land, Is.GreaterThan(0.9f), $"seed {seed}");
        }
    }

    [Test]
    public void ABoardSetByItsShadowPointsNorthAllDay([Values(7.5f, 9f, 10f, 14f, 15f, 16.5f)] float hour)
    {
        var sun = Sky.SunDirection(hour, Warmth.HomeLatitude);
        Assert.That(WayTools.ShadowOnBoard(sun), Is.True);
        float north = WayTools.BoardSettles(sun, Warmth.HomeLatitude);
        Assert.That(Mathf.DeltaAngle(north, 0f), Is.EqualTo(0f).Within(0.5f));
        Assert.That(WayTools.OffTheLine(sun, north, Warmth.HomeLatitude), Is.EqualTo(0f).Within(1e-4f));
    }

    [Test]
    public void ABoardIsNoGoodAtNoonNorAtDusk()
    {
        Assert.That(WayTools.BoardSure(Sky.SunDirection(12f, Warmth.HomeLatitude)), Is.EqualTo(0f));
        Assert.That(WayTools.BoardSure(Sky.SunDirection(17.8f, Warmth.HomeLatitude)), Is.EqualTo(0f));
        Assert.That(WayTools.BoardSure(Sky.SunDirection(9f, Warmth.HomeLatitude)), Is.GreaterThan(0.9f));
    }

    [Test]
    public void ABowLeftAloneWandersAndAFriendHoldsItFarBetter()
    {
        float alone = 0f, friend = 0f;
        for (int seed = 1; seed <= 20; seed++)
        {
            var p = new WayPassage(seed, 1);
            WayRaft.State a = WayRaft.Begin(p), b = a;
            b.friend = true;
            for (int i = 0; i < 1500; i++)
            {
                a = WayRaft.Step(a, new WayRaft.Hands { busy = true }, p, WayRaft.Settings.Usual, 1f);
                b = WayRaft.Step(b, default, p, WayRaft.Settings.Usual, 1f);
                alone = Mathf.Max(alone, Mathf.Abs(Mathf.DeltaAngle(a.heading, p.bearing)));
                friend = Mathf.Max(friend, Mathf.Abs(Mathf.DeltaAngle(b.heading, p.bearing)));
            }
        }
        Assert.That(alone, Is.GreaterThan(60f));
        Assert.That(friend, Is.InRange(12f, 40f));
    }

    [Test]
    public void AStreamCarriesHerAsideAndTheFoamLiesAtItsEdge()
    {
        int lines = 0;
        for (int seed = 1; seed <= 40; seed++)
        {
            var p = new WayPassage(seed, 0);
            for (int i = 0; i <= 400; i++)
            {
                var at = Vector2.Lerp(p.start, p.isle, i / 400f);
                var s = PassageSigns.At(p, at, 0f, By);
                if (s.foam < 0.95f) continue;
                lines++;
                Assert.That(s.stream, Is.InRange(0.15f, 0.85f), $"seed {seed} at {i}");
            }
        }
        Assert.That(lines, Is.GreaterThan(20));
    }

    [Test]
    public void TheSunAndTheBeltsAreTheGamesOwn()
    {
        var pace = PaceSettings.Default;
        for (int seed = 1; seed <= 10; seed++)
        {
            var p = new WayPassage(seed, 0);
            var game = new WindBelts(seed, pace);
            var at = Vector2.Lerp(p.start, p.isle, 0.5f);
            Assert.That(p.belts.Wind(at), Is.EqualTo(game.Wind(at)));
            Assert.That(p.belts.share, Is.EqualTo(game.share));
            Assert.That(p.SkyHour(3000f), Is.EqualTo(new SlowSun(SlowSun.Asked, 0.0, SlowSun.NightsQuicker).SkyHour(Mathf.Repeat(p.clock + 3000f / (float)pace.DaySeconds * 24f, 24f))));
        }
    }

    [Test]
    public void TheSameForEverybody()
    {
        var a = new WayPassage(7, 3);
        var b = new WayPassage(7, 3);
        Assert.That(b.isle, Is.EqualTo(a.isle));
        Assert.That(PassageSigns.At(b, b.start, 777f, By).overcast, Is.EqualTo(PassageSigns.At(a, a.start, 777f, By).overcast));
    }
}
