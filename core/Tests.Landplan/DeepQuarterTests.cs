// The first quarter of the city under the sea (brief 316): every room can be swum into, no house stands in another, the three currents make one ring with room all along, the grotto and the arch are as large as they were asked for, and the water takes the colours as the game's does.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class DeepQuarterTests
{
    static DeepField field;

    static DeepField Field => field ??= new DeepField(new DeepTown());

    [Test]
    public void SomebodySwimsIntoEveryRoomAndNoHouseStandsInAnother() => Assert.That(DeepWalk.Wrong(Field), Is.Empty);

    [Test]
    public void ThereAreBetweenTwentyFiveAndFortyBuildingsBesideTheStalls() => Assert.That(Field.town.homes.Count(h => h.kind != DeepKind.Stall), Is.InRange(25, 40));

    [Test]
    public void EachCurrentEndsWhereTheNextBegins()
    {
        var lines = Field.town.currents.lines;
        Assert.That(lines.Length, Is.EqualTo(3));
        for (int i = 0; i < 3; i++) Assert.That((lines[i].at[^1] - lines[(i + 1) % 3].at[0]).magnitude, Is.LessThan(1.6f), lines[i].name);
    }

    [Test]
    public void ACurrentCarriesAtItsMiddleAndNotBesideIt()
    {
        var c = Field.town.currents;
        var p = c.lines[1].at[20];
        Assert.That(c.At(p, out _).magnitude, Is.EqualTo(DeepCurrents.Pace).Within(0.01f));
        Assert.That(c.At(p + Vector3.up * 4f, out _).magnitude, Is.EqualTo(0f).Within(0.01f));
    }

    [Test]
    public void TheGrottosFloorIsSixtyMetresWide()
    {
        int free = 0;
        for (float x = -40f; x < 60f; x += 0.5f) if (Field.Rock(new Vector3(x, DeepRock.GrottoFloor + 1.6f, -37f)) > 0.2f) free++;
        Assert.That(free * 0.5f, Is.GreaterThanOrEqualTo(60f));
    }

    [Test]
    public void AShipCouldSailThroughTheArch()
    {
        for (float up = -32f; up <= -24f; up += 1f)
            for (float s = -8f; s <= 8f; s += 1f) Assert.That(DeepRock.Off(new Vector3(83f + 0.35f * s, up - 4f, 22f + s)), Is.GreaterThan(0f), $"{up} {s}");
    }

    [Test]
    public void TheBellsHoldAirAndAreOpenBelow()
    {
        foreach (bool upper in new[] { true, false })
        {
            var c = DeepRock.BellAt(upper);
            Assert.That(DeepRock.InBell(c + Vector3.up, out _), Is.True);
            Assert.That(Field.Rock(c + Vector3.up), Is.GreaterThan(0.5f));
            Assert.That(Field.Rock(c + Vector3.down), Is.GreaterThan(0.5f));
            for (int i = 0; i < 12; i++) Assert.That(Field.Clear(c + Vector3.up * 0.4f, new Vector3(Mathf.Cos(i * 0.5236f), 0.25f, Mathf.Sin(i * 0.5236f)).normalized, 6f), Is.EqualTo(0f), $"air leaves the bell at {i}");
        }
    }

    [Test]
    public void RedGoesFirstAndBlueLast()
    {
        var at20 = DeepWater.Left(20f);
        Assert.That(at20.x, Is.LessThan(0.02f));
        Assert.That(at20.y, Is.EqualTo(0.19f).Within(0.01f));
        Assert.That(at20.z, Is.EqualTo(0.51f).Within(0.01f));
    }
}
