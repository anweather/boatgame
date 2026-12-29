// The ropes a lashed city lays along its streets (#1794, City/Look/GirthRopes): only where the plan says it is lashed, one down each side over the ground as it lies, poles to step on only where it climbs, and the way left open where another street crosses.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class GirthRopesTests
{
    static CityStreet Street(Vector2 from, Vector2 to, float half)
    {
        var way = new Way { kind = WayKind.Street, halfWidth = half, grade = 1f, laid = true };
        for (int k = 0; k <= 10; k++) way.points.Add(new Vector3(Mathf.Lerp(from.x, to.x, k / 10f), 0f, Mathf.Lerp(from.y, to.y, k / 10f)));
        way.Seal();
        return new CityStreet { name = "a girth", kind = CityStreetKind.Street, rank = RoadRank.Minor, way = way, level = true };
    }

    static (GirthRopes.Laid laid, CityBlocks blocks) Laid(bool lashed, float climbs, bool crossed)
    {
        var plan = new CityPlan { theme = CityThemes.Find("giant"), lashed = lashed, market = new Vector2(900f, 900f) };
        plan.streets.Add(Street(Vector2.zero, new Vector2(40f, 0f), 1.5f));
        if (crossed) plan.streets.Add(Street(new Vector2(20f, -6f), new Vector2(20f, 6f), 2f));
        var blocks = new CityBlocks();
        return (GirthRopes.Lay(plan, blocks, p => p.x * climbs), blocks);
    }

    [Test]
    public void OnlyALashedCityHasThem()
    {
        var (laid, blocks) = Laid(false, 0.3f, false);
        Assert.That(laid.metres, Is.Zero);
        Assert.That(blocks.kits, Is.Empty);
    }

    [Test]
    public void OneLiesDownEachSideAndPolesOnlyWhereItClimbs()
    {
        var level = Laid(true, 0f, false).laid;
        var steep = Laid(true, 0.3f, false).laid;
        Assert.That(level.metres, Is.EqualTo(80f).Within(2f));
        Assert.That(level.rungs, Is.Zero);
        Assert.That(steep.rungs, Is.InRange(40, 90));
    }

    [Test]
    public void TheyLieOnTheGroundAndLeaveACrossingOpen()
    {
        var blocks = Laid(true, 0.3f, true).blocks;
        foreach (var k in blocks.kits)
        {
            Assert.That(k.corner.y, Is.EqualTo(k.corner.x * 0.3f).Within(0.3f));
            foreach (var at in k.recipe.grown.SelectMany(g => g.vertices).Select(at => at + k.corner).Where(at => Mathf.Abs(at.z) < 2f && Mathf.Abs(at.z) > 1.2f)) Assert.That(Mathf.Abs(at.x - 20f), Is.GreaterThan(1.4f), "a rope lies across the way");
        }
    }
}
