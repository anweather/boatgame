// The raft's two cross beams in plain sums (R28, RaftCrossBeams, out of Boat): a place on a beam is moved off it to the side it is going, a place clear of them is left, and the beams' top stands over a place on them.
using NUnit.Framework;
using UnityEngine;

public class RaftCrossBeamsTests
{
    const float Log = 0.4f, Beam = 2.4f, Length = 4.8f;

    [Test]
    public void APlaceOnABeamIsMovedOffItTheWayItIsGoing()
    {
        float middle = RaftCrossBeams.Middle(1, Length), r = Log * 0.25f + 0.2f;
        var on = new Vector3(0.3f, 0f, middle + 0.02f);
        Assert.That(RaftCrossBeams.Away(on, 0.2f, float.NaN, Log, Beam, Length).z, Is.EqualTo(middle + r).Within(1e-5f));
        Assert.That(RaftCrossBeams.Away(on, 0.2f, middle - 1f, Log, Beam, Length).z, Is.EqualTo(middle - r).Within(1e-5f));
    }

    [Test]
    public void APlaceClearOfTheBeamsOrOffTheRaftOrOnLogsWithNoBeamsIsLeft()
    {
        var clear = new Vector3(0f, 0f, 0f);
        Assert.That(RaftCrossBeams.Away(clear, 0.2f, float.NaN, Log, Beam, Length), Is.EqualTo(clear));
        var off = new Vector3(Beam, 0f, RaftCrossBeams.Middle(0, Length));
        Assert.That(RaftCrossBeams.Away(off, 0.2f, float.NaN, Log, Beam, Length), Is.EqualTo(off));
        var on = new Vector3(0f, 0f, RaftCrossBeams.Middle(0, Length));
        Assert.That(RaftCrossBeams.Away(on, 0.2f, float.NaN, 0f, Beam, Length), Is.EqualTo(on));
        Assert.That(float.IsNegativeInfinity(RaftCrossBeams.TopOver(on, 0f, 0f, Beam, Length)));
    }

    [Test]
    public void TheBeamsTopStandsOverAPlaceOnIt()
    {
        var on = new Vector3(0f, 0f, RaftCrossBeams.Middle(0, Length));
        Assert.That(RaftCrossBeams.TopOver(on, 0f, Log, Beam, Length), Is.EqualTo(Log * 0.12f + Log * 0.25f).Within(1e-5f));
        Assert.That(float.IsNegativeInfinity(RaftCrossBeams.TopOver(Vector3.zero, 0f, Log, Beam, Length)));
    }
}
