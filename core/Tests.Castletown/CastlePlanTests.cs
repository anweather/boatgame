using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What the castle town's plan promises (#1824), asked of the kept recipe with nothing drawn: its walls, its road, its alleys and where its houses may stand.
public class CastlePlanTests
{
    static CastlePlan kept;

    static CastlePlan Plan => kept ??= new CastlePlan(CastleRecipe.Kept("castle"));

    [Test]
    public void TheIslandIsALargeOneWithAHighCliffToTheOceanAndAGentleBay()
    {
        var shore = CastleLine.Pairs(Plan.recipe.land.coast);
        float across = shore.Max(p => shore.Max(q => (p - q).magnitude));
        Assert.That(across, Is.InRange(1200f, 1800f));
        Assert.That(Plan.land.High(new Vector2(-415f, 0f)), Is.InRange(60f, 100f));
        Assert.That(Plan.land.High(new Vector2(-452f, 0f)), Is.LessThan(0f));
        Assert.That(Plan.land.High(new Vector2(440f, 0f)), Is.InRange(1f, 8f));
    }

    [Test]
    public void NoHouseTouchesAWallAStreetOrAnotherHouse()
    {
        foreach (var p in Plan.plots)
        {
            foreach (var other in Plan.plots.Where(o => o != p)) Assert.That(p.Meets(other, -0.05f), Is.False, $"{p.use} at {p.at} and {other.use} at {other.at}");
            Assert.That(p.Edge().Min(e => Plan.townWall.Off(e)), Is.GreaterThan(4f), $"{p.use} at {p.at}");
            foreach (var w in Plan.ways.Where(w => !w.alley)) Assert.That(p.Edge().Min(e => w.line.Off(e)), Is.GreaterThan(w.half - 0.1f), $"{p.use} at {p.at} in {w.name}");
        }
    }

    [Test]
    public void EveryStreetAndAlleyLeadsOnAtBothEnds()
    {
        foreach (var w in Plan.ways)
            foreach (Vector2 end in new[] { w.line.First, w.line.Last })
                Assert.That(LeadsOn(w, end), Is.True, $"{w.name} ends at {end}");
    }

    static bool LeadsOn(CastlePlan.Way way, Vector2 end) =>
        Plan.ways.Any(o => o != way && o.line.Off(end) < o.half + 1f) || Plan.gates.Any(g => (g.at - end).magnitude < 6f) || Plan.squares.Any(s => CastleLine.Holds(s.ring, end)) || end.x > 470f || way.track && Mathf.Abs(end.y) > 190f;

    [Test]
    public void ACartGetsUpTheLordsRoad()
    {
        foreach (var w in Plan.ways.Where(w => w.main))
            for (float t = 0f; t + 12f < w.line.Length; t += 4f)
            {
                if (OverADitch(w.line.At(t)) || OverADitch(w.line.At(t + 12f))) continue;
                float rise = (Plan.ground.High(w.line.At(t + 12f)) - Plan.ground.High(w.line.At(t))) / 12f;
                Assert.That(Mathf.Abs(rise), Is.LessThan(0.17f), $"{w.name} at {w.line.At(t)}");
            }
    }

    static bool OverADitch(Vector2 p) => Plan.gates.Any(g => (g.at + g.outward * 6f - p).magnitude < 14f);

    [Test]
    public void MostHomesAreAwayFromTheWaterAndNobleOnesAreHighest()
    {
        Assert.That(Plan.plots.Where(p => p.at.x > 345f).Sum(p => p.homes), Is.LessThan(Plan.Homes / 5));
        float noble = Plan.plots.Where(p => p.use == CastlePlan.Use.Noble).Min(p => p.floor), shops = (float)Plan.plots.Where(p => p.use == CastlePlan.Use.Shop).Average(p => p.floor);
        Assert.That(noble, Is.GreaterThan(shops));
    }

    [Test]
    public void AMistakeInTheRecipeIsToldWithItsLine()
    {
        var wrong = Assert.Throws<RecipeMistake>(() => CastleRecipe.Of("{\n \"castle\": { \"high\": 90 }\n}"));
        Assert.That(wrong.Message, Does.Contain("line 2").And.Contain("castle.high"));
    }
}
