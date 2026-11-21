// Soft sand's numbers (B209, SandPatchPlan): the live square round the player and when it moves, the lasting squares under it, and a scoop that moves sand without making any.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class SandPatchPlanTests
{
    [Test]
    public void TheSquareStandsRoundThePlayerOnItsTexelsAndMovesOnlyPastFourMetres()
    {
        var at = new Vector2(123.456f, -78.9f);
        var corner = SandPatchPlan.Corner(at);
        Assert.That(corner.x + SandPatchPlan.Side * 0.5f, Is.EqualTo(at.x).Within(SandPatchPlan.Texel * 2f));
        Assert.That(corner.y + SandPatchPlan.Side * 0.5f, Is.EqualTo(at.y).Within(SandPatchPlan.Texel * 2f));
        float texels = corner.x / SandPatchPlan.Texel;
        Assert.That(texels, Is.EqualTo(Mathf.Round(texels)).Within(1e-2f));
        Assert.That(SandPatchPlan.Side, Is.EqualTo(32f));
        Assert.IsFalse(SandPatchPlan.Moves(corner, at + new Vector2(3.9f, -3.9f)));
        Assert.IsTrue(SandPatchPlan.Moves(corner, at + new Vector2(4.2f, 0f)));
        Assert.IsTrue(SandPatchPlan.Moves(corner, at + new Vector2(0f, -4.2f)));
    }

    [Test]
    public void TheLastingSquaresUnderTheLiveOneCoverItAll()
    {
        var into = new List<Vector2Int>();
        foreach (var at in new[] { new Vector2(16f, 16f), new Vector2(20f, 5f), new Vector2(-1f, -1f), new Vector2(500.3f, -900.7f) })
        {
            var corner = SandPatchPlan.Corner(at);
            SandPatchPlan.TilesUnder(corner, into);
            Assert.That(into.Count, Is.InRange(1, 4));
            foreach (var p in new[] { corner, corner + Vector2.one * (SandPatchPlan.Side - 0.01f), corner + new Vector2(SandPatchPlan.Side - 0.01f, 0f) })
                Assert.Contains(SandPatchPlan.TileOf(p), into);
        }
    }

    [Test]
    public void AScoopDigsAsMuchSandAsItHeaps()
    {
        var stamps = new List<SandPatchPlan.Stamp>();
        var heap = new Vector3(10f, 1f, 20f);
        for (float was = 0f; was < SandcastleBook.Tallest - 1e-4f; was += SandcastleBook.ScoopAdds)
        {
            stamps.Clear();
            float now = Mathf.Min(was + SandcastleBook.ScoopAdds, SandcastleBook.Tallest);
            Assert.That(SandPatchPlan.Heaped(heap, was, now, heap + new Vector3(0.9f, 0f, 0f), stamps), Is.EqualTo(2));
            float dug = 0f;
            foreach (var s in stamps)
            {
                if (s.kind != SandPatchPlan.Kind.Moat) continue;
                dug += SandPatchPlan.RingVolume(s.radius, s.amount);
                Assert.That(s.way.x, Is.GreaterThan(Mathf.Cos(56f * Mathf.Deg2Rad)), "dug on the scooper's side");
                Assert.That(s.radius - SandPatchPlan.MoatHalfWidth, Is.GreaterThan(SandcastleBook.Radius(SandcastleBook.Tallest)), "dug outside the heap");
                Assert.That(s.amount, Is.LessThan(0.12f), "a scoop's moat a few centimetres deep");
            }
            Assert.That(dug, Is.EqualTo(SandPatchPlan.MoundVolume(now) - SandPatchPlan.MoundVolume(was)).Within(1e-5f));
        }
        Assert.That(SandPatchPlan.Heaped(heap, 0.2f, 0.2f, heap, stamps), Is.EqualTo(0));
    }

    [Test]
    public void LeftSandTheSeaReachesWearsAwayOverHoursAndTheRestStays()
    {
        Assert.That(SandPatchPlan.Kept(0f, true), Is.EqualTo(1f));
        Assert.That(SandPatchPlan.Kept(SandPatchPlan.LastingWears, true), Is.EqualTo(1f / Mathf.Exp(1f)).Within(1e-4f));
        Assert.That(SandPatchPlan.Kept(1e6f, false), Is.EqualTo(1f));
    }

    [Test]
    public void APrintPointsTheWayItWalked()
    {
        var p = SandPatchPlan.Print(new Vector3(1f, 2f, 3f), new Vector3(0f, 0.2f, 2f), true);
        Assert.That(p.way.y, Is.EqualTo(1f).Within(1e-5f));
        Assert.That(p.kind, Is.EqualTo(SandPatchPlan.Kind.Print));
        Assert.That(SandPatchPlan.Reach(p), Is.GreaterThan(0.15f));
    }
}
