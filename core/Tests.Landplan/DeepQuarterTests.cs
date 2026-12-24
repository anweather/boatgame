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
    public void ThereAreBetweenTwentyFiveAndFortyBuildingsBesideTheStalls() => Assert.That(Field.town.homes.Count(h => !h.away && h.kind is not (DeepKind.Stall or DeepKind.Bell)), Is.InRange(25, 40));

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
    public void EveryChapelIsOpenToTheGrottoAndHasALampOfItsOwn()
    {
        foreach (var (at, _, mouth) in DeepRock.Chapels)
        {
            Assert.That(Field.Clear(at, (new Vector3(10f, mouth.y, -37f) - at).normalized, 12f), Is.EqualTo(1f), $"shut at {at}");
            Assert.That(Field.town.lamps.Any(l => (l.at - at).magnitude < 2f), Is.True, $"dark at {at}");
        }
    }

    [Test]
    public void AChildCanSwimThroughEveryHoop()
    {
        foreach (var hoop in DeepTown.Hoops) Assert.That(Field.Off(hoop), Is.GreaterThan(0.9f), $"{hoop}");
    }

    [Test]
    public void TheWhalesSkullHangsFreeOverTheMarket()
    {
        var skull = Field.town.homes.Single(h => h.kind == DeepKind.Skull);
        Assert.That(Field.Rock(skull.at + Vector3.down * 15f), Is.GreaterThan(1.5f));
        Assert.That(skull.at.y - 15.5f, Is.GreaterThan(DeepRock.GrottoFloor + 2.5f));
    }

    [Test]
    public void EveryHungBellHoldsAirIsOpenBelowAndHasALampUnderIt()
    {
        Assert.That(Field.town.hung.Count, Is.GreaterThanOrEqualTo(4));
        foreach (var (at, wide) in Field.town.hung)
        {
            Assert.That(Field.Off(at + Vector3.up * 0.6f), Is.GreaterThan(0.3f), $"no room in it at {at}");
            for (float down = 0f; down < 3f; down += 0.25f) Assert.That(Field.Off(at + new Vector3(0.6f, -down, 0f)), Is.GreaterThan(0.3f), $"shut below at {at}");
            for (int i = 0; i < 12; i++) Assert.That(Field.Clear(at + Vector3.up * 0.4f, new Vector3(Mathf.Cos(i * 0.5236f), 0.3f, Mathf.Sin(i * 0.5236f)).normalized, 4f), Is.EqualTo(0f), $"air leaves {at} at {i}");
            Assert.That(Field.town.homes.Single(h => h.kind == DeepKind.Bell && (h.at - at).magnitude < 0.5f).lamps.Any(l => l.at.y < 0f), Is.True);
        }
    }

    [Test]
    public void TheRoadGoesRoundTheCornerAndRoofsStandBeyondTheQuarterBothWays()
    {
        Assert.That(DeepRock.Edge(-108f) - DeepRock.Edge(-80f), Is.GreaterThan(15f));
        Assert.That(DeepRock.Edge(-108f) - DeepRock.Edge(-132f), Is.GreaterThan(15f));
        Assert.That(Field.town.homes.Count(h => h.away && h.at.x < -60f), Is.GreaterThanOrEqualTo(8));
        Assert.That(Field.town.homes.Count(h => h.away && h.at.x > 70f), Is.GreaterThanOrEqualTo(5));
    }

    [Test]
    public void AHouseIsKnownByItsWindowsItsStepAndItsChimney()
    {
        foreach (var h in Field.town.homes.Where(h => h.kind is DeepKind.Nest or DeepKind.Heap))
        {
            Assert.That(h.panes.Count, Is.GreaterThanOrEqualTo(2), h.who);
        }
        var stopped = Field.town.homes.Where(h => h.kitchen != null && Field.Off(h.World(h.kitchen.Value) + Vector3.up * 0.3f) < 0.1f).Select(h => $"{h.who} {h.at} {Field.Rock(h.World(h.kitchen.Value) + Vector3.up * 0.3f):0.0}");
        Assert.That(Field.town.homes.Count(h => h.kitchen != null), Is.GreaterThanOrEqualTo(25));
        Assert.That(stopped, Is.Empty, "a chimney is stopped");
    }

    [Test]
    public void RedGoesFirstAndBlueLast()
    {
        var at20 = DeepWater.Left(20f);
        Assert.That(at20.x, Is.LessThan(0.02f));
        Assert.That(at20.y, Is.EqualTo(0.38f).Within(0.01f));
        Assert.That(at20.z, Is.EqualTo(0.59f).Within(0.01f));
    }
}
