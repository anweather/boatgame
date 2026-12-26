using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Where the rain comes down an island (Gullies, RunOffShape, RunOffNow, #1748): thin falls on steep ground alone, some of them meeting, never more than the hundred; one light mesh; before the rain dry but for the few old ones that much ground drains to; and a rain on one side of the island runs on that side.
public class GulliesTests
{
    static float Table(Vector2 p)
    {
        float r = p.magnitude, a = Mathf.Atan2(p.y, p.x), edge = 400f + 25f * Mathf.Sin(9f * a) + 12f * Mathf.Sin(23f * a);
        return r > edge ? -5f : 20f + 160f * Mathf.SmoothStep(0f, 1f, (edge - 40f - r) / 90f) + 0.03f * (edge - r) + 2f * Mathf.Sin(p.x / 19f) * Mathf.Sin(p.y / 23f);
    }

    const float OldFrom = RunOff.ThreadFrom / RunOff.DryFlow;

    static float Low(Vector2 p) => 14f - p.magnitude * 0.04f;

    static readonly RunOffGround table = Gullies.Of(480f, Table);

    [Test]
    public void ACliffIsFullOfThemAndALowIslandHasNone()
    {
        Assert.That(table.falls.Count, Is.InRange(20, RunOffGround.MostFalls));
        Assert.That(table.falls.All(f => f.Drop > 5f), Is.True);
        Assert.That(table.falls.All(f => f.drains.drains >= Gullies.LeastDrains && Mathf.Abs(f.drains.late.Sum() - 1f) < 1e-3f), Is.True);
        Assert.That(Gullies.Of(480f, Low).falls, Is.Empty);
    }

    [Test]
    public void TheMeshIsLightAndEveryRowIsInTheShadersList()
    {
        var shape = RunOffShape.Of(table);
        Assert.That(shape.fallTriangles, Is.LessThan(4000));
        Assert.That(shape.more.Max(m => m.x), Is.LessThan(RunOffNow.Rows));
        Assert.That(RunOffNow.Rows, Is.EqualTo(108));
        Assert.That(shape.tris.Max(), Is.LessThan(shape.at.Count));
    }

    [Test]
    public void RainOnOneSideRunsOnThatSide()
    {
        const double begins = 30000.0;
        var now = new RunOffNow(table, 480f);
        now.At(begins - 60.0, (at, t) => 0f);
        Assert.That(Enumerable.Range(0, table.falls.Count).Where(k => now.rows[k].x > 0f).All(k => table.falls[k].drains.drains > OldFrom), Is.True);
        now.At(begins + 900.0, (at, t) => t >= begins && at.x > 100f ? 1f : 0f);
        var runs = Enumerable.Range(0, table.falls.Count).Where(k => now.rows[k].x > 0.5f && table.falls[k].drains.drains < OldFrom).ToList();
        Assert.That(runs, Is.Not.Empty);
        Assert.That(runs.All(k => table.falls[k].drains.middle.x > 0f), Is.True);
        Assert.That(runs.Count, Is.LessThan(table.falls.Count));
    }

    [Test]
    public void TheSameGroundGivesTheSameFalls()
    {
        var again = Gullies.Of(480f, Table);
        Assert.That(again.falls.Select(f => f.at[0]), Is.EqualTo(table.falls.Select(f => f.at[0])));
    }

    static float Bay(Vector2 p)
    {
        float inland = -p.y - 0.02f * Mathf.Abs(p.x);
        return inland < 0f ? 0.2f * inland : inland < 25f ? 0.055f * inland : 1.4f + 0.11f * (inland - 25f) + 0.05f * Mathf.Abs(p.x);
    }

    static GullyStream[] Brooks(System.Func<Vector2, float> sand) => Gullies.Of(420f, Bay, null, sand).streams.Where(s => s.mouth.y > -60f).ToArray();

    [Test]
    public void AStreamWithNoBedIsSeenOnTheSandAndNotAmongTheTrees()
    {
        var brooks = Brooks(p => Bay(p) < 1.4f ? 1f : 0f);
        Assert.That(brooks, Is.Not.Empty);
        foreach (var s in brooks)
        {
            Assert.That(s.bedless && s.Seen, Is.True);
            Assert.That(s.at[0].y, Is.GreaterThan(5f), "its way down through the wood is still known, for the ear");
            Assert.That(s.at.Skip(s.seenFrom).Max(p => p.y), Is.InRange(1f, 1.7f));
            Assert.That(s.at[^1].y, Is.LessThan(0f), "it comes to the water");
            foreach (var p in s.at.Skip(s.seenFrom)) Assert.That(p.y, Is.EqualTo(Bay(new Vector2(p.x, p.z))).Within(1e-4f), "it lies on the ground where it wanders");
        }
        Assert.That(Brooks(p => 0f).All(s => !s.Seen), Is.True, "over grass and rock nothing is drawn");
    }

    [Test]
    public void TheRillSpringsUpAndEndsWhereTheSeaBegins()
    {
        var one = new RunOffGround();
        one.streams.Add(Brooks(p => Bay(p) < 1.4f ? 1f : 0f)[0]);
        var shape = RunOffShape.Of(one);
        var plain = shape.corner.Select(c => c.w - 1f).ToArray();
        Assert.That(plain[0], Is.EqualTo(0f));
        Assert.That(plain[^1], Is.EqualTo(0f));
        Assert.That(plain.Max(), Is.EqualTo(1f));
        for (int k = 0; k < plain.Length; k++)
            if (shape.at[k].y < RunOffShape.WaterFrom) Assert.That(plain[k], Is.EqualTo(0f), "nothing lies on the sea");
        Assert.That(shape.more.All(m => m.y == 1f), Is.True);
        one.streams[0].seenFrom = one.streams[0].at.Count;
        Assert.That(RunOffShape.Of(one).at, Is.Empty);
    }

    [Test]
    public void ARiverInItsBedIsSeenAllTheWay()
    {
        var bed = new GorgePlan();
        for (float y = -300f; y <= 0f; y += 20f) bed.river.Add(new RiverPoint { at = new Vector2(0f, y), ground = Bay(new Vector2(0f, y)), bed = Bay(new Vector2(0f, y)), halfWidth = 2f });
        var river = Gullies.Of(420f, Bay, new[] { bed }, p => 0f).streams.Single(s => !s.bedless);
        Assert.That(river.seenFrom, Is.EqualTo(0));
        Assert.That(river.at, Has.Count.EqualTo(bed.river.Count));
        var one = new RunOffGround();
        one.streams.Add(river);
        var plain = RunOffShape.Of(one).corner.Select(c => c.w - 1f).ToArray();
        Assert.That(plain.SkipLast(2).All(w => w == 1f) && plain[^1] == 0f, Is.True, "it fades into the sea and does not lie on it");
    }
}
