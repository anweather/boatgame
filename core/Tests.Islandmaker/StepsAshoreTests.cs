// Where somebody who sails along steps off the raft (StepsAshore), on made shores of every kind: a beach at any height of the sea, a cliff, a ledge one jumps to, a reef to wade and a gap to swim, a lagoon too wide, trees grown shut and with a gap, a pier, rocks in the way; they end where one can stand, or it says why not, and the way itself goes through nothing.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class StepsAshoreTests
{
    const float Tall = 1.6f;

    static float Open(Vector2 p) => 4f;

    static StepsAshore Finds(Func<Vector2, float> ground, Func<Vector2, float> free = null, float sea = 0f, float turned = 0f, Vector2? to = null)
    {
        var steps = new StepsAshore(ground, free ?? Open, sea, Tall, Vector2.zero);
        steps.Find(new Vector2(Mathf.Sin(turned), Mathf.Cos(turned)), 1.2f, 2f, 0.02f, Vector2.up, to);
        return steps;
    }

    static float Beach(Vector2 p) => (p.y - 9f) * 0.09f;

    static void GoesThroughNothing(ShoreWay way, Func<Vector2, float> ground, Func<Vector2, float> free, float sea)
    {
        for (int i = 2; i < way.points.Count; i++)
            for (int k = 0; k <= 20; k++)
            {
                var p = Vector2.Lerp(way.points[i - 1].at, way.points[i].at, k / 20f);
                Assert.Greater((free ?? Open)(p), 0.15f, $"clear of what stands at {p}");
                if (way.points[i].how == ShoreMove.Swims && (p - way.points[i - 1].at).magnitude > StepsAshore.Step) Assert.Less(ground(p), sea - 0.5f, "swims only where it is deep");
                if (way.points[i].how == ShoreMove.Walks) Assert.Greater(ground(p), sea - 0.3f, "walks on dry land");
            }
    }

    static void EndsWell(StepsAshore steps, Func<Vector2, float> ground, Func<Vector2, float> free = null, float sea = 0f)
    {
        Assert.AreEqual(ShoreNo.None, steps.Why);
        GoesThroughNothing(steps.Up, ground, free, sea);
        foreach (var way in steps.on)
        {
            GoesThroughNothing(way, ground, free, sea);
            Assert.AreEqual(steps.Up.To, way.From);
            foreach (var p in new[] { way.From, way.To })
            {
                Assert.Greater(ground(p), sea + 0.15f, "dry");
                Assert.Greater((free ?? Open)(p), 0.4f, "with room to stand");
                Assert.Less(Mathf.Abs(ground(p + Vector2.up * 0.3f) - ground(p - Vector2.up * 0.3f)), 0.4f, "and level enough");
            }
        }
    }

    [Test]
    public void OnABeachAtAnyHeightOfTheSea([Values(-0.7f, -0.3f, 0f, 0.4f, 0.8f)] float sea, [Values(0f, 0.8f, 1.6f)] float turned)
    {
        var steps = Finds(Beach, sea: sea, turned: turned);
        EndsWell(steps, Beach, sea: sea);
        Assert.Greater(Beach(steps.Up.To), sea + 0.9f, "over the wash of the waves");
        Assert.IsTrue(steps.on.Select(w => (w.To - w.From).magnitude).Max() > 6f, "and some way on for a thing to fetch");
    }

    [Test]
    public void ACliffKeepsThemAboard()
    {
        var steps = Finds(p => p.y > 4f ? 12f : -6f);
        Assert.IsNull(steps.Up);
        Assert.AreEqual(ShoreNo.Steep, steps.Why);
    }

    [Test]
    public void ACliffWithABeachBesideItIsGoneRound()
    {
        float Ground(Vector2 p) => p.x < 14f ? p.y > 4f ? 12f : -3f : Beach(p);
        EndsWell(Finds(Ground), Ground);
    }

    [Test]
    public void OntoALowLedgeOneJumps()
    {
        float Ground(Vector2 p) => p.y > 3.2f ? 0.6f : -4f;
        var steps = Finds(Ground);
        EndsWell(steps, Ground);
        Assert.AreEqual(ShoreMove.Jumps, steps.Up.points[1].how);
    }

    [Test]
    public void AtALedgeTooFarToJumpOneSwimsAndClimbs()
    {
        float Ground(Vector2 p) => p.y > 9f ? 0.6f : -4f;
        var steps = Finds(Ground);
        Assert.AreEqual(ShoreNo.None, steps.Why);
        var moves = steps.Up.points.Select(p => p.how).ToList();
        CollectionAssert.IsSubsetOf(new[] { ShoreMove.Swims, ShoreMove.Climbs, ShoreMove.Walks }, moves);
    }

    static float Reef(Vector2 p, float lagoon) => p.y < 5f ? -3f : p.y < 9f ? -0.35f : p.y < 9f + lagoon ? -2.5f : (p.y - 9f - lagoon) * 0.1f - 0.2f;

    [Test]
    public void OverAReefOneWadesAndSwimsTheGap()
    {
        float Ground(Vector2 p) => Reef(p, 12f);
        var steps = Finds(Ground);
        EndsWell(steps, Ground);
        CollectionAssert.IsSubsetOf(new[] { ShoreMove.Wades, ShoreMove.Swims, ShoreMove.Walks }, steps.Up.points.Select(p => p.how).ToList());
    }

    [Test]
    public void ALagoonTooWideKeepsThemAboard()
    {
        Assert.AreEqual(ShoreNo.Far, Finds(p => Reef(p, 60f)).Why);
    }

    static float Trees(Vector2 p, float gapAt)
    {
        float least = 4f;
        for (int k = -80; k <= 80; k++)
            if (Mathf.Abs(k * 0.6f - gapAt) > 0.9f) least = Mathf.Min(least, (p - new Vector2(k * 0.6f, 7f)).magnitude - 0.15f);
        return least;
    }

    [Test]
    public void TreesGrownShutKeepThemAboardAndAGapIsFound()
    {
        float Swamp(Vector2 p) => (p.y - 5f) * 0.1f;
        float Gap(Vector2 p) => Trees(p, 8.1f);
        Assert.AreEqual(ShoreNo.Grown, Finds(Swamp, p => Trees(p, 900f)).Why);
        var steps = Finds(Swamp, Gap);
        EndsWell(steps, Swamp, Gap);
        Assert.IsTrue(Enumerable.Range(1, steps.Up.points.Count - 1).Any(i => (steps.Up.points[i].at - new Vector2(8.1f, 7f)).magnitude < 2f) || Mathf.Abs(steps.Up.To.x) > 5f);
    }

    [Test]
    public void OntoAPierFromBesideIt()
    {
        float Ground(Vector2 p) => p.x is > 1.8f and < 4.6f && p.y > -6f ? 0.75f : Mathf.Min(p.y * 0.05f - 3f, -1f);
        var steps = Finds(Ground);
        EndsWell(steps, Ground);
        Assert.AreEqual(ShoreMove.Jumps, steps.Up.points[1].how);
        Assert.Less(steps.Up.Lasts(1.2f), 4f);
    }

    [Test]
    public void OntoADockAsHighAsTheHipOneClimbs()
    {
        float Ground(Vector2 p) => p.x is > 1.7f and < 4.6f ? 1f : -2.5f;
        var steps = Finds(Ground);
        EndsWell(steps, Ground);
        Assert.AreEqual(ShoreMove.Climbs, steps.Up.points[1].how);
    }

    [Test]
    public void NeverInARockHoweverManyLieThere()
    {
        var rocks = Enumerable.Range(0, 90).Select(k => (at: new Vector2(k * 7.3f % 40f - 20f, 6f + k * 5.1f % 22f), round: 0.5f + k % 4 * 0.35f)).ToList();
        float Free(Vector2 p) => rocks.Min(r => (p - r.at).magnitude - r.round);
        EndsWell(Finds(Beach, Free), Beach, Free);
    }

    [Test]
    public void TheWayBackIsTheSameTurnedRoundAndItIsReadAsItWasWritten()
    {
        var to = Finds(Beach).Up.To;
        var steps = Finds(Beach, turned: 0.6f, to: to);
        Assert.AreEqual(to, steps.Up.To);
        var back = steps.Up.Back();
        Assert.AreEqual(steps.Up.To, back.From);
        Assert.AreEqual(steps.Up.Lasts(1.1f), back.Lasts(1.1f), 1e-3f);
        var sb = new System.Text.StringBuilder();
        back.Write(sb, "way");
        var read = ShoreWay.Read(sb.ToString().TrimEnd('\n').Split(' '), w => float.Parse(w, System.Globalization.CultureInfo.InvariantCulture));
        CollectionAssert.AreEqual(back.points.Select(p => p.how), read.points.Select(p => p.how));
        for (int i = 0; i < back.points.Count; i++) Assert.Less((back.points[i].at - read.points[i].at).magnitude, 0.01f);
        Assert.IsNull(ShoreWay.Read(new[] { "way", "1", "2", "7" }, float.Parse), "a move nobody knows");
    }
}
