using NUnit.Framework;
using UnityEngine;

// A resting boat ridden on the sea (B345): a ride is a move while the sea under her rises no faster than a sea rises, and a placing past it, so a sea brought at once by the Debug page's storm never throws her at hundreds of metres a second.
public class BoatRideTests
{
    const float Step = 0.0125f;

    [Test]
    public void AGreatStormsRiseInAStepIsAMove()
    {
        var from = new Vector3(209f, 2.7f, 328f);
        Assert.False(BoatAfloat.SeaJumped(from, from + Vector3.up * 2.6f * Step, Step));
    }

    [Test]
    public void TheDebugStormsSeaBroughtAtOnceIsAPlacing()
    {
        var from = new Vector3(209f, 2.7f, 328f);
        Assert.True(BoatAfloat.SeaJumped(from, from + Vector3.down * 1.6f, Step));
        Assert.True(BoatAfloat.SeaJumped(from, from + Vector3.down * 0.08f, Step));
    }

    [Test]
    public void NoSeaRisesFasterThanABoatGoes()
    {
        Assert.Less(BoatAfloat.SeaRisesAtMost, BoatSane.Fastest);
    }
}
