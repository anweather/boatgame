using System.Linq;
using NUnit.Framework;

// The parts of a mesh whose shade and depth are one draw (691): neighbours drawn from the same sides, none that has a shader of its own, and no run of one.
public class ShadeRunsTests
{
    [Test]
    public void NeighboursDrawnFromTheSameSidesAreOneRun()
    {
        var runs = ShadeRuns.Of(new[] { (0, 30, 2), (30, 12, 2), (42, 6, 2), (48, 9, 0), (57, 9, 0), (66, 3, ShadeRuns.Own), (69, 3, ShadeRuns.Own) });
        Assert.That(runs.Select(r => (r.first, r.parts, r.from, r.count, r.sides)), Is.EqualTo(new[] { (0, 3, 0, 48, 2), (3, 2, 48, 18, 0) }));
        Assert.That(runs[0].Holds(2) && !runs[0].Holds(3));
    }

    [Test]
    public void OneAloneAndPartsApartAreNoRun()
    {
        Assert.That(ShadeRuns.Of(new[] { (0, 30, 2) }), Is.Empty);
        Assert.That(ShadeRuns.Of(new[] { (0, 30, 2), (33, 30, 2) }), Is.Empty, "a hole between them");
        Assert.That(ShadeRuns.Of(new[] { (0, 30, 2), (30, 3, ShadeRuns.Own), (33, 30, 2) }), Is.Empty);
        Assert.That(ShadeRuns.Of(new (int, int, int)[0]), Is.Empty);
    }

    [Test]
    public void ClothComesAfterWhatHasOneSideAndCutLeavesLast()
    {
        Assert.That(ShadeRuns.Order(CityLooks.Stone), Is.EqualTo(0));
        Assert.That(ShadeRuns.OrderOfPaint(nameof(KitLook.Cloth)), Is.EqualTo(1));
        Assert.That(ShadeRuns.OrderOfPaint(nameof(KitLook.Sail)), Is.EqualTo(2));
        foreach (string sheet in CityLooks.CutSheets) Assert.That(ShadeRuns.Order(sheet), Is.EqualTo(2));
    }
}
