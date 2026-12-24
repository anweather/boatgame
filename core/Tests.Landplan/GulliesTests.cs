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
}
