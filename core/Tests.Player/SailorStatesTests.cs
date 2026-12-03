// The player's state as the session sends it (B332): a friend flying past is not in the water, so no help-out-of-the-water hold comes up for them and the host's save does not take them as off every boat for being wet.
using NUnit.Framework;

public class SailorStatesTests
{
    [Test]
    public void FlyingIsNotInTheWaterSwimmingHangingAndDivingAre()
    {
        Assert.IsFalse(SailorStates.InWater(SailorStates.Of(true, false, false, false)), "flying");
        Assert.IsFalse(SailorStates.InWater(SailorStates.Of(false, false, false, false)), "ashore or aboard");
        Assert.IsTrue(SailorStates.InWater(SailorStates.Of(false, false, false, true)), "swimming");
        Assert.IsTrue(SailorStates.InWater(SailorStates.Of(false, false, true, true)), "hanging on");
        Assert.IsTrue(SailorStates.InWater(SailorStates.Of(false, true, false, true)), "diving");
        Assert.AreEqual(SailorStates.Flying, SailorStates.Of(true, true, true, true), "flying wins");
        Assert.IsTrue(SailorStates.OffEveryBoat(SailorStates.Flying), "a flier is crew of no boat");
        Assert.IsFalse(SailorStates.OffEveryBoat(SailorStates.Ashore));
    }
}
