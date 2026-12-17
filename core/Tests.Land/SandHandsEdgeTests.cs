// Hands in the sand at the soft sand's edge (B216, SandHands): a handful taken or poured where its bowl runs off the patch still moves exactly a handful of the patch's own texels, so the sand is moved and never made or lost there too.
using NUnit.Framework;
using UnityEngine;

public class SandHandsEdgeTests
{
    static readonly Vector2 Corner = new(-16f, -16f);

    static double OnThePatch(SandPatchPlan.Stamp s)
    {
        double sum = SandHands.Texels(s.at, s.radius, Corner);
        return s.amount * sum * SandPatchPlan.Texel * SandPatchPlan.Texel;
    }

    [Test]
    public void AHandfulAtTheEdgeIsStillAHandful()
    {
        var edges = new[]
        {
            Corner,
            Corner + new Vector2(0.03f, 5f),
            Corner + new Vector2(SandPatchPlan.Side - 0.02f, 3f),
            Corner + new Vector2(SandPatchPlan.Side, SandPatchPlan.Side),
            Vector2.zero,
        };
        foreach (var at in edges)
        {
            var take = SandHands.Take(at, SandHands.TakeRadius, SandHands.Handful, Corner);
            Assert.AreEqual(SandHands.Handful, OnThePatch(take), SandHands.Handful * 1e-4, $"taken at {at}");
            var give = SandHands.Give(at, SandHands.TakeRadius * SandHands.PatSpread, SandHands.Handful, Corner);
            Assert.AreEqual(-SandHands.Handful, OnThePatch(give), SandHands.Handful * 1e-4, $"patted at {at}");
        }
    }

    [Test]
    public void TheBowlCoversMoreTexelsInTheMiddleThanAtACorner()
    {
        float middle = SandHands.Texels(Vector2.zero, SandHands.TakeRadius, Corner);
        float corner = SandHands.Texels(Corner, SandHands.TakeRadius, Corner);
        Assert.Greater(middle, corner * 3f, "a quarter of the bowl lies on the patch at its corner");
        Assert.Greater(corner, 0f);
    }
}
