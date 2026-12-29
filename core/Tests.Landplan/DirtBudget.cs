using System.Linq;
using NUnit.Framework;

// The budget of what the water carried off an island (DirtLaid, #1819), reckoned anew from the ground and from what lies: for each size what broke is what lies on land, in the sea and in deep water, and what the whole ground lost is what went to deep water.
public static class DirtBudget
{
    public static void Closes(DirtLaid d)
    {
        double gone = 0.0, raised = 0.0, onLand = 0.0, inSea = 0.0;
        for (int c = 0; c < d.ground.Length; c++) gone += d.ages.start[c] - (double)d.ground[c];
        for (int k = 0; k < LongAges.Sizes; k++)
        {
            double lies = d.lying[k].Sum(v => (double)v);
            Assert.That(d.lying[k].Min(), Is.GreaterThanOrEqualTo(0));
            Assert.That(d.onLand[k] + d.inSea[k], Is.EqualTo(lies), $"what lies of size {k}");
            Assert.That(d.cut[k], Is.EqualTo(d.onLand[k] + d.inSea[k] + d.deep[k]), $"the budget of size {k}");
            Assert.That(d.deep[k], Is.GreaterThanOrEqualTo(0.0), $"what went to deep water of size {k}");
            raised += d.deep[k];
            onLand += d.onLand[k];
            inSea += d.inSea[k];
        }
        Assert.That(gone, Is.EqualTo(raised), "what the whole ground lost is what went to deep water");
        Assert.That(onLand, Is.GreaterThan(0.0));
        Assert.That(inSea, Is.GreaterThan(0.0));
    }
}
