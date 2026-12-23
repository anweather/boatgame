// Thunder's place: the middle of its bolt, at every hour of the compass and across the world's seam; a near one a point, a far one a broad piece of sky that still leans the right way.
using NUnit.Framework;
using UnityEngine;

public class ThunderFromItsBoltTests
{
    [Test]
    public void ItIsHeardFromTheBoltAtEveryHourAndAcrossTheSeam()
    {
        foreach (float x in new[] { 0f, World.East - 50f, World.West + 50f })
            for (int hour = 0; hour < 12; hour++)
            {
                var ear = new Vector3(x, 2f, 0f);
                float turn = hour * 30f * Mathf.Deg2Rad;
                var way = new Vector3(Mathf.Sin(turn), 0f, Mathf.Cos(turn));
                var head = ear + way * 3000f + Vector3.up * 1500f;
                head.x = World.Wrap(head.x);
                var foot = head + new Vector3(200f, -1500f, -200f);
                var from = HeardFrom.Place(ear, ThunderSound.From(head, foot)) - ear;
                float bearing = Mathf.Atan2(from.x, from.z) * Mathf.Rad2Deg;
                Assert.That(Mathf.Abs(Mathf.DeltaAngle(bearing, hour * 30f)), Is.LessThan(3f), $"{hour} o'clock from x {x}");
            }
    }

    [Test]
    public void ANearOneIsAPointAndAFarOneBroadButNeverLost()
    {
        Assert.That(ThunderSound.DegreesWide(300f), Is.EqualTo(0f));
        Assert.That(ThunderSound.DegreesWide(1000f), Is.EqualTo(0f));
        Assert.That(ThunderSound.DegreesWide(4000f), Is.GreaterThan(ThunderSound.DegreesWide(2000f)));
        Assert.That(ThunderSound.DegreesWide(8000f), Is.EqualTo(ThunderSound.Widest));
        Assert.That(ThunderSound.DegreesWide(60000f), Is.EqualTo(ThunderSound.Widest));
        Assert.That(HeardFrom.Lean(ThunderSound.Widest), Is.GreaterThan(0.7f));
    }
}
