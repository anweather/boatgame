using System.Collections.Generic;
using NUnit.Framework;

// The light clouds: off unless asked for or at low detail, and every pixel of a four by four block traced once in sixteen frames, no frame beside the one before it.
public class CloudsLightTests
{
    [Test]
    public void OffUnlessAskedForOrAtLowDetail()
    {
        var (asked, low) = (CloudsLight.Asked, CloudsLight.LowDetail);
        try
        {
            (CloudsLight.Asked, CloudsLight.LowDetail) = (false, false);
            Assert.That(CloudsLight.On, Is.False);
            CloudsLight.LowDetail = true;
            Assert.That(CloudsLight.On, Is.True);
            (CloudsLight.Asked, CloudsLight.LowDetail) = (true, false);
            Assert.That(CloudsLight.On, Is.True);
        }
        finally
        {
            (CloudsLight.Asked, CloudsLight.LowDetail) = (asked, low);
        }
    }

    [Test]
    public void EveryPixelIsTracedOnceInSixteenFramesAndNeverBesideTheLast()
    {
        var seen = new HashSet<(int, int)>();
        for (int f = 0; f < 16; f++)
        {
            var (x, y) = CloudsLight.Turn(f + 1600);
            var (bx, by) = CloudsLight.Turn(f + 1599);
            Assert.That(x, Is.InRange(0, CloudsLight.Sparse - 1));
            Assert.That(y, Is.InRange(0, CloudsLight.Sparse - 1));
            Assert.That(seen.Add((x, y)), Is.True, $"frame {f} traces a pixel again");
            Assert.That(System.Math.Abs(x - bx) + System.Math.Abs(y - by), Is.GreaterThan(1), $"frame {f} is beside the one before");
        }
    }
}
