using System.Collections.Generic;
using NUnit.Framework;

// One dot in nine of the clouds traced a frame (#1779, CloudsNine): in nine frames every dot of a block of three by three comes up once, whatever frame it starts at.
public class CloudsNineTests
{
    [TestCase(0)]
    [TestCase(1604)]
    public void EveryDotOfABlockIsTracedOnceInNineFrames(int from)
    {
        var seen = new HashSet<(int, int)>();
        for (int f = 0; f < 9; f++)
        {
            var (x, y) = CloudsNine.Turn(from + f);
            Assert.That(x, Is.InRange(0, CloudsNine.Sparse - 1));
            Assert.That(y, Is.InRange(0, CloudsNine.Sparse - 1));
            seen.Add((x, y));
        }
        Assert.That(seen, Has.Count.EqualTo(9));
    }

    [Test]
    public void NobodyHasItWithoutAsking() => Assert.That(CloudsNine.On, Is.False);
}
