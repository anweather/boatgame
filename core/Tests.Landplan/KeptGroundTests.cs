using NUnit.Framework;
using UnityEngine;

// Ground kept clear (KeptGround, C66; City/CLAUDE.md, "No grass through a floor"): a building's footprint marked as a rectangle turned to its front is kept and the ground round it is not; it reads as the grass's shader samples it, between the cells' corners and kept over a half; nothing past the mask is kept, and a mark at its edge is cut there, never carried round to the far side.
public class KeptGroundTests
{
    const float Cell = 0.4f;

    static KeptGround Mask() => new KeptGround(Vector2.zero, new Vector2(40f, 40f), Cell);

    [Test]
    public void AFootprintIsKeptAndTheGroundRoundItIsNot()
    {
        var kept = Mask();
        kept.Mark(new Vector2(20f, 20f), Vector2.up, 6f, 10f);
        Assert.That(kept.Kept(new Vector2(20f, 20f)), Is.True);
        Assert.That(kept.Kept(new Vector2(22f, 24f)), Is.True, "inside its corner");
        Assert.That(kept.Kept(new Vector2(24.5f, 20f)), Is.False, "beside it, across");
        Assert.That(kept.Kept(new Vector2(20f, 26.5f)), Is.False, "before its front");
        Assert.That(kept.Kept(new Vector2(5f, 5f)), Is.False, "far off");
    }

    [Test]
    public void AFootprintTurnedToItsFrontIsKeptTurned()
    {
        var kept = Mask();
        var mid = new Vector2(20f, 20f);
        var front = new Vector2(1f, 1f).normalized;
        kept.Mark(mid, front, 2f, 20f);
        Assert.That(kept.Kept(mid + front * 8f), Is.True, "along its length");
        Assert.That(kept.Kept(mid - front * 8f), Is.True);
        Assert.That(kept.Kept(mid + new Vector2(8f, 0f)), Is.False, "where it would lie if not turned");
        Assert.That(kept.Kept(mid + new Vector2(0f, 8f)), Is.False);
    }

    [Test]
    public void NoFrontIsTakenAsNorth()
    {
        var turned = Mask();
        var north = Mask();
        turned.Mark(new Vector2(20f, 20f), Vector2.zero, 2f, 12f);
        north.Mark(new Vector2(20f, 20f), Vector2.up, 2f, 12f);
        Assert.That(turned.cells, Is.EqualTo(north.cells));
    }

    [Test]
    public void ItReadsBetweenTheCellsCornersAndIsKeptOverAHalf()
    {
        var kept = Mask();
        var corner = kept.from + new Vector2(30 * Cell, 30 * Cell);
        kept.Mark(corner, Vector2.up, 0.01f, 0.01f);
        Assert.That(kept.Sampled(corner), Is.EqualTo(1f).Within(1e-4f));
        Assert.That(kept.Sampled(corner + new Vector2(Cell * 0.25f, 0f)), Is.EqualTo(0.75f).Within(1e-3f));
        Assert.That(kept.Kept(corner + new Vector2(Cell * 0.25f, 0f)), Is.True);
        Assert.That(kept.Sampled(corner + new Vector2(Cell * 0.5f, 0f)), Is.EqualTo(0.5f).Within(1e-3f));
        Assert.That(kept.Kept(corner + new Vector2(Cell * 0.5f, 0f)), Is.False, "a half is not kept");
        Assert.That(kept.Sampled(corner + new Vector2(Cell, Cell)), Is.EqualTo(0f).Within(1e-4f), "the next corner is not marked");
    }

    [Test]
    public void NothingPastTheMaskIsKeptAndAMarkAtItsEdgeIsCutThere()
    {
        var kept = Mask();
        kept.Mark(new Vector2(40f, 20f), Vector2.up, 8f, 8f);
        Assert.That(kept.Kept(new Vector2(39.5f, 20f)), Is.True);
        Assert.That(kept.Kept(new Vector2(0.5f, 20f)), Is.False, "not carried round to the far side");
        Assert.That(kept.Kept(new Vector2(0.5f, 20.4f)), Is.False);
        Assert.That(kept.Kept(new Vector2(60f, 20f)), Is.False, "past the mask");
        Assert.That(kept.Kept(new Vector2(-60f, -60f)), Is.False);
    }
}
