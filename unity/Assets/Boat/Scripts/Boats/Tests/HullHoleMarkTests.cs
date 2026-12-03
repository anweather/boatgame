using NUnit.Framework;

// How a ship's patch is marked for the kit's shader beside a hole in her hull (B375): a broken hull patch is drawn torn, its unburnt neighbours with it, and a neighbour fire has marked keeps its char.
public class HullHoleMarkTests
{
    [Test]
    public void ABrokenHullPatchIsDrawnTorn() => Assert.AreEqual(PatchesShown.ThereAndBroken, PatchesShown.MarkOf(false, true, true, false));

    [Test]
    public void AnUnburntNeighbourOfAHoleIsDrawnWithIt() => Assert.AreEqual(PatchesShown.NearABreak, PatchesShown.MarkOf(false, false, true, false));

    [Test]
    public void ABurntNeighbourOfAHoleKeepsItsChar() => Assert.AreEqual(PatchesShown.There, PatchesShown.MarkOf(false, false, true, true));

    [Test]
    public void APatchFarFromAHoleIsAsBefore() => Assert.AreEqual(PatchesShown.There, PatchesShown.MarkOf(false, false, false, false));

    [Test]
    public void AnOpeningIsStillCutAway() => Assert.AreEqual(PatchesShown.ThereAndOpens, PatchesShown.MarkOf(true, true, true, true));
}
