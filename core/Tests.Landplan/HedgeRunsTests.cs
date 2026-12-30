using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A planted hedge stops a walker as a wall does: nobody comes through between two thorns, one slides along it, a gap stays open, one comes round its end, and a body found inside is not moved and may walk out.
public class HedgeRunsTests
{
    const float Room = 0.3f, Low = 0.1f, High = 1.9f, Step = 0.05f;

    static PlantedPiece Thorn(float x, float z, float y = 0f) => new() { kind = IslandPlant.Hawthorn, hedge = true, at = new Vector3(x, y - 0.75f, z), size = 0.58f, high = 0.58f, stem = 0.08f };

    static HedgeRuns Row(params float[] xs)
    {
        var all = new List<PlantedPiece>();
        foreach (float x in xs) all.Add(Thorn(x, 0f));
        return HedgeRuns.Of(all);
    }

    static Vector3 Walk(HedgeRuns hedge, Vector3 at, Vector3 way, float metres)
    {
        for (float gone = 0f; gone < metres; gone += Step)
        {
            var next = hedge.Past(at, at + way.normalized * Step, Room, Low, High);
            Assert.That((next - at).magnitude, Is.LessThan(Step * 1.5f), $"thrown from {at} to {next}");
            at = next;
        }
        return at;
    }

    [Test]
    public void NobodyComesThroughBetweenTwoThorns()
    {
        var hedge = Row(0f, 1.3f, 2.9f, 4.1f, 6.2f);
        for (float x = 0f; x <= 6.2f; x += 0.1f)
            foreach (float side in new[] { -1f, 1f })
                Assert.That(Walk(hedge, new Vector3(x, 0f, 2f * side), new Vector3(0f, 0f, -side), 4f).z * side, Is.GreaterThan(HedgeRuns.Half + Room - 0.01f), $"at {x}");
    }

    [Test]
    public void OneSlidesAlongItAndRoundItsEnd()
    {
        var hedge = Row(0f, 1.2f, 2.4f, 3.6f, 4.8f, 6f);
        var end = Walk(hedge, new Vector3(1f, 0f, 1f), new Vector3(1f, 0f, -1f), 12f);
        Assert.That(end.x, Is.GreaterThan(6f));
        Assert.That(end.z, Is.LessThan(-1f));
    }

    [Test]
    public void AGapWiderThanTheLeavesIsWalkedThrough()
    {
        var hedge = Row(0f, 1.2f, 4.6f, 5.8f);
        Assert.That(Walk(hedge, new Vector3(2.9f, 0f, 2f), new Vector3(0f, 0f, -1f), 4f).z, Is.LessThan(-1.9f));
    }

    [Test]
    public void OneFoundInsideIsNotMovedAndWalksOut()
    {
        var hedge = Row(0f, 1.2f, 2.4f, 3.6f);
        var inside = new Vector3(1.8f, 0f, 0.2f);
        Assert.That(hedge.Past(inside, inside, Room, Low, High), Is.EqualTo(inside));
        Assert.That(Walk(hedge, inside, new Vector3(0f, 0f, 1f), 2f).z, Is.GreaterThan(2f));
        Assert.That(Walk(hedge, inside, new Vector3(0f, 0f, -1f), 2f).z, Is.GreaterThan(0.15f), "no deeper, and not through");
    }

    [Test]
    public void ACornerHoldsAsWell()
    {
        var hedge = HedgeRuns.Of(new List<PlantedPiece> { Thorn(0f, 0f), Thorn(1.2f, 0f), Thorn(2.4f, 0f), Thorn(2.4f, 1.2f), Thorn(2.4f, 2.4f) });
        var at = Walk(hedge, new Vector3(0.5f, 0f, 2f), new Vector3(1f, 0f, -0.6f), 6f);
        Assert.That(at.x, Is.LessThan(2.4f - HedgeRuns.Half - Room + 0.01f));
        Assert.That(at.z, Is.GreaterThan(HedgeRuns.Half + Room - 0.01f));
    }

    [Test]
    public void AFieldShutInOnEverySideIsGivenOneGate()
    {
        var field = new List<Vector2>();
        for (float a = 0f; a < 18f; a += 1.2f) field.AddRange(new[] { new Vector2(a, 0f), new Vector2(18f, a), new Vector2(18f - a, 18f), new Vector2(0f, 18f - a) });
        var gates = HedgeGates.Of(field);
        Assert.That(gates.Count, Is.EqualTo(1));
        var left = field.FindAll(t => !HedgeGates.In(gates, t));
        Assert.That(field.Count - left.Count, Is.InRange(1, 3));
        var gate = gates[0];
        var hedge = HedgeRuns.Of(left.ConvertAll(t => Thorn(t.x, t.y)));
        var way = new Vector2(9f, 9f) - gate;
        var end = Walk(hedge, new Vector3(gate.x - way.normalized.x * 3f, 0f, gate.y - way.normalized.y * 3f), new Vector3(way.x, 0f, way.y), 9f);
        Assert.That((new Vector2(end.x, end.z) - new Vector2(9f, 9f)).magnitude, Is.LessThan(5f));
        left.RemoveRange(0, 12);
        Assert.That(HedgeGates.Of(left), Is.Empty, "a field with a gap already keeps its hedge");
    }

    [Test]
    public void ItStandsOnItsOwnGround()
    {
        var hedge = Row(0f, 1.2f, 2.4f);
        var over = new Vector3(1f, 5f, 1f);
        Assert.That(Walk(hedge, over, new Vector3(0f, 0f, -1f), 2f).z, Is.LessThan(-0.9f), "a bridge over it");
        Assert.That(HedgeRuns.Of(new List<PlantedPiece> { new() { kind = IslandPlant.Hawthorn, stem = 0.16f } }), Is.Null, "a thorn by itself on a hill is no hedge");
    }
}
