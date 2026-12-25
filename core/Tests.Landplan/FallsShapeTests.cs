using NUnit.Framework;
using UnityEngine;

// The forest island's falling and running water (B151): the sheet leaves the step's lip and strikes its pool within the pool's round, taking about two seconds to fall; the stream's water lies over the ground all the way from the spring to the cove; the spray and mist stand over the pool; all the same for the same plan.
public class FallsShapeTests
{
    static readonly int[] Seeds = { 1, 2, 3, 4, 5 };

    [Test]
    public void TheSheetFallsFromTheLipIntoThePoolAndTheStreamLiesOverItsGround()
    {
        TestContext.Out?.WriteLine("seed | the lip over the pool m | falls for s | strikes from the pool's middle m | the stream's water drawn: pieces, least over the ground m | mist puffs");
        foreach (int seed in Seeds)
        {
            var plan = IslandPlan.Forest(seed);
            var t = plan.tall;
            var f = FallsShape.Of(plan, plan.Height);
            var strikes = new Vector2(f.strikes.x + plan.centre.x, f.strikes.z + plan.centre.y);
            float fromMiddle = (strikes - t.Pool).magnitude;
            float least = float.MaxValue;
            for (int i = 0; i < f.stream.at.Count; i++)
            {
                if (f.stream.tint[i].a < 1f) continue;
                var p = f.stream.at[i];
                least = Mathf.Min(least, p.y - plan.Height(new Vector2(p.x + plan.centre.x, p.z + plan.centre.y)));
            }
            TestContext.Out?.WriteLine($"{seed,4} | {f.lip.y - t.poolLevel,5:0.0} | {f.fallSeconds,4:0.00} | {fromMiddle,4:0.0} | {f.stream.tris.Count / 3,4} {least,5:0.00} | {f.mist.at.Count / 4}");
            Assert.Greater(f.lip.y - t.poolLevel, TallLand.StepHigh, "it falls the step's height");
            Assert.That(f.fallSeconds, Is.InRange(1.7f, 2.4f));
            Assert.Less(fromMiddle, TallLand.PoolRound - 2f, "it strikes the pool, not its rim");
            Assert.GreaterOrEqual(f.stream.tris.Count / 4, t.stream.Count - 6, "the stream is drawn all its length but over the falls");
            Assert.GreaterOrEqual(least, 0.05f, "the stream's water lies over its ground");
            Assert.AreEqual(FallsShape.MistPuffs, f.mist.at.Count / 4);
            var again = FallsShape.Of(plan, plan.Height);
            Assert.AreEqual(f.mist.more, again.mist.more, "fixed by the plan");
        }
    }
}
