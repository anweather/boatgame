// The sail's cloth as drawn in plain sums (R28, SailShape, out of Boat): slack in a calm it hangs flat within a few hundredths of its width, full it bellies to the side the wind pushes it, aback a square sail lies on its mast down its middle, and the fill it eases toward follows the push on it.
using NUnit.Framework;
using UnityEngine;

public class SailShapeTests
{
    const float Wide = 3f, Tall = 4f, Foot = 0.6f;

    static Vector3[] Shaped(bool square, float fill, float shiver = 0f, float wind = 0f, bool aback = false, float clear = 0f)
    {
        var points = new Vector3[SailShape.Points];
        SailShape.Shape(points, square, fill, shiver, wind, 12.5f, Wide, Tall, Foot, clear, aback);
        return points;
    }

    static Vector3 At(Vector3[] points, int i, int j) => points[j * (SailShape.Across + 1) + i];

    [Test]
    public void SlackInACalmItHangsNearlyFlatFromItsFootToItsHead([Values(false, true)] bool square)
    {
        var points = Shaped(square, 0f);
        foreach (var p in points) Assert.That(Mathf.Abs(p.x), Is.LessThan(0.04f * Wide));
        Assert.That(At(points, 0, 0).y, Is.EqualTo(Foot).Within(0.13f * Tall));
        Assert.That(At(points, SailShape.Across / 2, SailShape.Up).y, Is.EqualTo(Foot + Tall).Within(1e-4f));
    }

    [Test]
    public void FullItBelliesToTheSideTheWindPushesIt([Values(false, true)] bool square)
    {
        var middle = At(Shaped(square, 1f), SailShape.Across / 2, SailShape.Up / 3);
        var other = At(Shaped(square, -1f), SailShape.Across / 2, SailShape.Up / 3);
        Assert.That(middle.x, Is.GreaterThan(0.1f * Wide));
        Assert.That(other.x, Is.EqualTo(-middle.x).Within(1e-4f));
    }

    [Test]
    public void TuckedUpItsFootStandsHighAtTheMiddleAndTheClewsAndTheHeadStay()
    {
        Vector3[] Hung(float tuck)
        {
            var points = new Vector3[SailShape.Points];
            var hang = new SailShape.Hang().Even(Wide, Tall, Foot, 0.3f);
            hang.tuck = tuck;
            SailShape.Shape(points, true, 1f, 0f, 0f, 12.5f, hang, false);
            return points;
        }
        var plain = Hung(0f);
        var tucked = Hung(SailShape.TuckedUp);
        int middle = SailShape.Across / 2;
        Assert.That(At(tucked, middle, 0).y - At(plain, middle, 0).y, Is.EqualTo(SailShape.TuckedUp).Within(1e-4f));
        foreach (int i in new[] { 0, SailShape.Across }) Assert.That(At(tucked, i, 0), Is.EqualTo(At(plain, i, 0)));
        for (int i = 0; i <= SailShape.Across; i++) Assert.That(At(tucked, i, SailShape.Up), Is.EqualTo(At(plain, i, SailShape.Up)));
        for (int j = 1; j <= SailShape.Up; j++) Assert.That(At(tucked, middle, j).y, Is.GreaterThan(At(tucked, middle, j - 1).y), "no part of the cloth folds back over another");
    }

    [Test]
    public void AbackASquareSailLiesOnItsMastDownItsMiddle()
    {
        const float clear = -0.1f;
        var points = Shaped(true, -1f, aback: true, clear: clear);
        for (int j = 0; j <= SailShape.Up; j++) Assert.That(At(points, SailShape.Across / 2, j).x, Is.EqualTo(clear).Within(1e-5f));
        Assert.That(At(points, SailShape.Across / 4, SailShape.Up / 3).x, Is.LessThan(clear - 0.1f * Wide));
    }

    [Test]
    public void ItFillsWithThePushOnItAndHangsWhenStillOrBroken()
    {
        Assert.That(SailShape.Wanted(22f * 10f, 10f, 1f, false), Is.EqualTo(1f).Within(1e-5f));
        Assert.That(SailShape.Wanted(-11f * 10f, 10f, 1f, false), Is.EqualTo(-Mathf.Sqrt(0.5f)).Within(1e-5f));
        Assert.That(SailShape.Wanted(500f, 10f, 1f, true), Is.EqualTo(0f));
        Assert.That(SailShape.Eased(0.2f, 1f, 0f, 0.22f), Is.EqualTo(1f));
        Assert.That(SailShape.Eased(0f, 1f, 0.22f, 0.22f), Is.EqualTo(1f - Mathf.Exp(-1f)).Within(1e-5f));
    }

    [Test]
    public void ASquareSailIsDrawnBracedNoFurtherThanItsYardsGoBeforeTheShrouds()
    {
        float most = 90f - SailShape.SquareHeldOff;
        Assert.That(SailShape.SquareHeldOff, Is.InRange(35f, 45f));
        foreach (var m in ShipPlan.Masts) Assert.That(m.bracedShort, Is.InRange(25f, 45f), m.name);
        Assert.That(SailShape.Braced(38f, true), Is.EqualTo(most));
        Assert.That(SailShape.Braced(-38f, true), Is.EqualTo(-most));
        Assert.That(SailShape.Braced(80f, true), Is.EqualTo(80f));
        Assert.That(SailShape.Braced(12f, false), Is.EqualTo(12f));
        foreach (float boom in new[] { -88f, -60f, -most, most, 70f, 88f })
        {
            var along = Quaternion.Euler(0f, -SailShape.Braced(boom, true), 0f) * Vector3.forward;
            var yard = Quaternion.Euler(0f, SailShape.YardTurn(SailShape.Braced(boom, true)), 0f);
            Assert.That(Mathf.Abs(Vector3.Dot(yard * Vector3.right, along)), Is.EqualTo(1f).Within(1e-4f), $"the yard along its sail at {boom}");
            Assert.That((yard * Vector3.forward).z, Is.GreaterThan(0f), $"the yard stays before its mast at {boom}");
        }
    }

    [Test]
    public void TheShipsSailHangsBeforeHerMastAndYardsFromCourseToTopsailUnderTheNest()
    {
        var h = new SailShape.Hang();
        foreach (var m in ShipPlan.Masts)
        {
            float yard = m.diameter * 0.45f;
            Assert.That(SailShape.Braced(40f, true, m.bracedShort), Is.EqualTo(90f - m.bracedShort));
            SailShape.ShipHang(h, m, 1f, yard);
            Assert.That(h.y[SailShape.Up], Is.EqualTo(m.yards[1].high).Within(1e-4f));
            Assert.That(h.y[0], Is.GreaterThanOrEqualTo(ShipPlan.MainDeck + ShipPlan.SailFoot));
            Assert.That(h.wide[0], Is.LessThan(m.yards[0].length));
            Assert.That(h.wide[SailShape.Up], Is.LessThan(m.yards[1].length).And.LessThan(h.wide[0]));
            for (int j = 0; j <= SailShape.Up; j++)
            {
                Assert.That(h.clear[j], Is.GreaterThan(m.diameter * 0.5f + yard), $"the {m.name}'s cloth before its yards");
                Assert.That(h.y[j], Is.LessThan(ShipPlan.NestFloor - 0.5f), "all her cloth under the nest");
            }
            SailShape.ShipHang(h, m, 0.5f, yard);
            Assert.That(h.y[SailShape.Up], Is.EqualTo(m.yards[1].high).Within(1e-4f), "brailed up toward her top yard");
        }
        Assert.That(SailShape.ShipFoot(ShipPlan.Masts[1]), Is.GreaterThan(ShipPlan.ForeDeck + ShipPlan.Rail), "the fore course clears the forecastle's rail");
    }

    [Test]
    public void EachCoursesFootIsDrawnUpInItsMiddleOverTheEyeAtHerWheelAndItsCornersStay()
    {
        var h = new SailShape.Hang();
        var points = new Vector3[SailShape.Points];
        foreach (var m in ShipPlan.Masts)
        {
            SailShape.ShipHang(h, m, 1f, m.diameter * 0.45f);
            SailShape.Shape(points, true, 0f, 0f, 0f, 0f, h, false);
            Assert.That(points[0].y, Is.EqualTo(SailShape.ShipFoot(m)).Within(1e-3f), m.name);
            for (int i = 0; i <= SailShape.Across; i++)
                if (Mathf.Abs(2f * i / SailShape.Across - 1f) <= 0.5f) Assert.That(points[i].y, Is.GreaterThan(ShipPlan.HelmEye.y + 0.2f), $"the {m.name}'s foot, even slack");
            Assert.That(points[SailShape.Up * (SailShape.Across + 1) + SailShape.Across / 2].y, Is.EqualTo(m.yards[1].high).Within(1e-3f), "its head on its yard");
        }
        Assert.That(new SailShape.Hang().Even(4f, 5f, 1f, 0.2f).arch, Is.EqualTo(0f), "no other boat's");
    }

    [Test]
    public void AbackOnItsMastTheClothKeepsBeforeItsYards()
    {
        var h = new SailShape.Hang().Even(Wide, Tall, Foot, 0.4f, 0f, 0.04f);
        var points = new Vector3[SailShape.Points];
        SailShape.Shape(points, true, -1f, 0f, 0f, 12.5f, h, true);
        foreach (var p in points) Assert.That(p.x, Is.GreaterThanOrEqualTo(0.4f - 0.04f - 1e-5f));
    }
}
