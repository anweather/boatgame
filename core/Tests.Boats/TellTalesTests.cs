// The tell-tales (E1175, TellTales): both yarns stream along the cloth in the good band, the windward one lifts toward the luff's shiver and the lee one toward the stall, they hang in a calm, and each stays on its own face of the cloth.
using NUnit.Framework;
using UnityEngine;

public class TellTalesTests
{
    const float Wide = 3f, Tall = 4f, Foot = 0.6f;

    static Vector3[] Cloth(float fill)
    {
        var points = new Vector3[SailShape.Points];
        SailShape.Shape(points, false, fill, 0f, 0.6f, 12.5f, Wide, Tall, Foot, 0f, false);
        return points;
    }

    static Vector3[] Yarns(float alpha, float wind = 8f, float fill = 1f)
    {
        var yarns = new Vector3[TellTales.Yarns * TellTales.Points];
        TellTales.All(Cloth(fill), yarns, true, Mathf.Sign(fill), TellTales.WindwardLift(alpha), TellTales.LeeLift(alpha), TellTales.Flow(wind), 3.7f);
        return yarns;
    }

    static float OffCloth(Vector3[] cloth, Vector3 p, int row, float face)
    {
        int nearest = 0;
        for (int i = 0; i <= SailShape.Across; i++)
            if (Mathf.Abs(cloth[row * (SailShape.Across + 1) + i].z - p.z) < Mathf.Abs(cloth[row * (SailShape.Across + 1) + nearest].z - p.z)) nearest = i;
        return Vector3.Dot(p - cloth[row * (SailShape.Across + 1) + nearest], TellTales.Normal(cloth, nearest, row, 1, face));
    }

    static float TipOffCloth(Vector3[] yarns, int yarn, float fill = 1f) =>
        OffCloth(Cloth(fill), yarns[yarn * TellTales.Points + TellTales.Segments], TellTales.Rows[yarn / 2], yarn % 2 == 1 ? fill : -fill);

    static float TipAft(Vector3[] yarns, int yarn) => yarns[yarn * TellTales.Points].z - yarns[yarn * TellTales.Points + TellTales.Segments].z;

    [Test]
    public void TheyReadTheAngleOfAttackInBands()
    {
        Assert.That(TellTales.Read(20f, 1f, 8f), Is.EqualTo(TellTales.Reading.Streaming));
        Assert.That(TellTales.Read(TellTales.WindwardFrom + 0.1f, 1f, 8f), Is.EqualTo(TellTales.Reading.Streaming));
        Assert.That(TellTales.Read(5f, 1f, 8f), Is.EqualTo(TellTales.Reading.WindwardLifts));
        Assert.That(TellTales.Read(34f, 1f, 8f), Is.EqualTo(TellTales.Reading.LeeLifts));
        Assert.That(TellTales.Read(80f, 1f, 8f), Is.EqualTo(TellTales.Reading.LeeLifts));
        Assert.That(TellTales.Read(20f, 0f, 8f), Is.EqualTo(TellTales.Reading.Slack));
        Assert.That(TellTales.Read(20f, 1f, 0.5f), Is.EqualTo(TellTales.Reading.Slack));
    }

    [Test]
    public void TheWindwardYarnIsWhollyLiftedWhereTheLuffShivers()
    {
        Assert.That(TellTales.WindwardLift(TellTales.WindwardWhole), Is.EqualTo(1f));
        Assert.That(TellTales.WindwardWhole, Is.EqualTo(4f), "Sail.Luffing's angle");
        Assert.That(TellTales.WindwardLift(20f), Is.EqualTo(0f));
        Assert.That(TellTales.LeeLift(20f), Is.EqualTo(0f));
        Assert.That(TellTales.LeeLift(TellTales.LeeWhole), Is.EqualTo(1f));
    }

    [Test]
    public void InTheGoodBandEveryYarnStreamsAftAlongTheCloth()
    {
        var yarns = Yarns(20f);
        for (int y = 0; y < TellTales.Yarns; y++)
        {
            Assert.That(TipAft(yarns, y), Is.GreaterThan(0.9f * TellTales.Length), $"yarn {y}");
            Assert.That(TipOffCloth(yarns, y), Is.LessThan(0.03f), $"yarn {y}");
        }
    }

    [Test]
    public void HauledInTooHardTheLeeYarnsLiftAndTheWindwardOnesStream()
    {
        var yarns = Yarns(40f);
        for (int r = 0; r < TellTales.Rows.Length; r++)
        {
            Assert.That(TipAft(yarns, r * 2), Is.GreaterThan(0.9f * TellTales.Length), $"windward {r}");
            Assert.That(TipAft(yarns, r * 2 + 1), Is.LessThan(0.3f * TellTales.Length), $"lee {r}");
            Assert.That(TipOffCloth(yarns, r * 2 + 1), Is.GreaterThan(0.12f), $"lee {r}");
        }
    }

    [Test]
    public void EasedTooFarTheWindwardYarnsLiftAndTheLeeOnesStream()
    {
        var yarns = Yarns(4f);
        for (int r = 0; r < TellTales.Rows.Length; r++)
        {
            Assert.That(TipAft(yarns, r * 2), Is.LessThan(0.3f * TellTales.Length), $"windward {r}");
            Assert.That(TipAft(yarns, r * 2 + 1), Is.GreaterThan(0.9f * TellTales.Length), $"lee {r}");
        }
    }

    [Test]
    public void EachYarnStaysOnItsOwnFaceOfTheCloth([Values(1f, -1f)] float fill, [Values(4f, 20f, 40f)] float alpha)
    {
        var cloth = Cloth(fill);
        var yarns = Yarns(alpha, fill: fill);
        for (int r = 0; r < TellTales.Rows.Length; r++)
            for (int f = 0; f < 2; f++)
            {
                float face = f == 1 ? fill : -fill;
                for (int k = 1; k < TellTales.Points; k++)
                    Assert.That(OffCloth(cloth, yarns[(r * 2 + f) * TellTales.Points + k], TellTales.Rows[r], face), Is.GreaterThan(0f), $"row {r} face {f} point {k}");
            }
    }

    [Test]
    public void InACalmTheyHangDown()
    {
        var yarns = Yarns(20f, wind: 0f);
        for (int y = 0; y < TellTales.Yarns; y++)
        {
            var drop = yarns[y * TellTales.Points] - yarns[y * TellTales.Points + TellTales.Segments];
            Assert.That(drop.y, Is.EqualTo(TellTales.Length).Within(1e-4f), $"yarn {y}");
        }
    }

    [Test]
    public void EachYarnKeepsItsLength([Values(4f, 12f, 20f, 30f, 60f)] float alpha)
    {
        var yarns = Yarns(alpha);
        for (int y = 0; y < TellTales.Yarns; y++)
        {
            float length = 0f;
            for (int k = 1; k < TellTales.Points; k++) length += Vector3.Distance(yarns[y * TellTales.Points + k], yarns[y * TellTales.Points + k - 1]);
            Assert.That(length, Is.EqualTo(TellTales.Length).Within(1e-4f));
        }
    }
}
