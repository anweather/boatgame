// The boats' fittings and the sail's trim (C180): each fitting a closed shape in its primitive's frame, its faces outward, and the bolt rope, the yard's robands and the reef points built along the sail's edges.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class BoatFittingsTests
{
    [Test]
    public void EveryFittingFitsItsPrimitivesFrameWithItsFacesOutward()
    {
        foreach (BoatFittings.Kind kind in Enum.GetValues(typeof(BoatFittings.Kind)))
        {
            var s = BoatFittings.Make(kind);
            Assert.That(s.tris.Count % 3, Is.Zero, kind.ToString());
            Assert.That(s.tris.Count, Is.GreaterThan(30), kind.ToString());
            Assert.That(s.normals.Count, Is.EqualTo(s.verts.Count), kind.ToString());
            var (low, high) = BoatFittings.Bounds(s);
            float reach = Mathf.Max(Mathf.Max(Mathf.Abs(low.x), high.x), Mathf.Max(Mathf.Abs(low.z), high.z));
            Assert.That(reach, Is.LessThanOrEqualTo(0.75f), kind + " across");
            Assert.That(Mathf.Max(Mathf.Abs(low.y), high.y), Is.LessThanOrEqualTo(1.05f), kind + " along");
            float volume = 0f;
            for (int t = 0; t < s.tris.Count; t += 3)
                volume += Vector3.Dot(s.verts[s.tris[t]], Vector3.Cross(s.verts[s.tris[t + 1]], s.verts[s.tris[t + 2]])) / 6f;
            TestContext.Out?.WriteLine(kind + " volume " + volume);
            if (kind != BoatFittings.Kind.Pennant) Assert.That(volume, Is.GreaterThan(0f), kind + " faces outward");
        }
    }

    [Test]
    public void TheSailIsRopedLashedToItsYardAndReefedOnlyWhenAsked()
    {
        int across = SailShape.Across, up = SailShape.Up;
        float wide = 3f, tall = 4f;
        var points = new Vector3[(across + 1) * (up + 1)];
        for (int j = 0; j <= up; j++)
            for (int i = 0; i <= across; i++)
                points[j * (across + 1) + i] = new Vector3(0f, 0.5f + tall * j / up, -wide * 0.5f + wide * i / across);
        var yard = new Vector3(0f, 0.5f + tall, 0f);
        var plain = new SailTrim.Shape();
        SailTrim.Build(plain, points, across, up, wide, true, false, yard, 0.06f);
        var reefed = new SailTrim.Shape();
        SailTrim.Build(reefed, points, across, up, wide, true, true, yard, 0.06f);
        Assert.That(plain.tris.Count, Is.GreaterThan(0));
        Assert.That(reefed.tris.Count, Is.GreaterThan(plain.tris.Count));
        Assert.That(plain.verts.Max(v => v.y), Is.GreaterThan(yard.y + 0.02f), "robands go round the yard");
        Assert.That(plain.verts.Min(v => v.y), Is.LessThan(0.5f + 0.01f), "the foot is roped");
        Assert.That(SailTrim.RopeRound(wide), Is.InRange(0.009f, 0.02f));
    }
}
