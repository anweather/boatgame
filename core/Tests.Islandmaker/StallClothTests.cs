// The cloth thrown over a stall in the rain (#578, StallCloth): over whatever lies on the counter with nothing coming through, hanging past its edges and never to the ground, off a roll from the keeper's side, on and off by the clock; and no cloth where there is no counter.
using NUnit.Framework;
using UnityEngine;

public class StallClothTests
{
    static readonly Vector2 at = new(40f, -12f), facing = new Vector2(0.6f, 0.8f);

    static StallCloth Made() => new(at, facing, 3, Sheet());

    static Vector3[] Sheet()
    {
        var around = new StallTops(at, facing, 5f);
        var side = new Vector2(facing.y, -facing.x);
        for (float x = -1.1f; x <= 1.1f; x += 0.05f)
            for (float z = -0.4f; z <= 0.4f; z += 0.05f)
            {
                var p = at + side * x + facing * z;
                around.See(new Vector3(p.x, 5.86f + (new Vector2(x - 0.4f, z).magnitude < 0.2f ? 0.3f : 0f), p.y));
                around.See(new Vector3(p.x, 7.1f, p.y));
            }
        return around.Cloth(3);
    }

    [Test]
    public void TheGoodsLieUnderIt()
    {
        var points = new Vector3[StallCloth.Points];
        Made().Lay(1f, points);
        float top = 0f, low = 99f, right = 0f, out_ = 0f;
        foreach (var p in points)
        {
            var d = new Vector2(p.x, p.z) - at;
            (top, low) = (Mathf.Max(top, p.y), Mathf.Min(low, p.y));
            right = Mathf.Max(right, Mathf.Abs(Vector2.Dot(d, new Vector2(facing.y, -facing.x))));
            out_ = Mathf.Max(out_, Mathf.Abs(Vector2.Dot(d, facing)));
        }
        Assert.That(top, Is.InRange(6.16f, 6.3f));
        Assert.That(low, Is.InRange(5.35f, 5.75f));
        Assert.That(right, Is.InRange(1.1f, 1.45f));
        Assert.That(out_, Is.InRange(0.4f, 0.75f));
    }

    [Test]
    public void ItComesOffARollFromTheKeepersSide()
    {
        var half = new Vector3[StallCloth.Points];
        Made().Lay(0.5f, half);
        float farthest = -9f;
        foreach (var p in half) farthest = Mathf.Max(farthest, Vector2.Dot(new Vector2(p.x, p.z) - at, facing));
        Assert.Less(farthest, 0.15f);
    }

    [Test]
    public void OnAfterTheFirstDropsAndOffWhenItHasStopped()
    {
        var cloth = Made();
        const double from = 1000.0, until = 1100.0;
        Assert.AreEqual(0f, cloth.Share(from + 1.0, from, until));
        Assert.AreEqual(1f, cloth.Share(from + StallCloth.Latest + StallCloth.Takes, from, until));
        Assert.AreEqual(1f, cloth.Share(until + 5.0, from, until));
        Assert.AreEqual(0f, cloth.Share(until + StallCloth.StaysMost + StallCloth.Takes, from, until));
        Assert.AreEqual(1f, cloth.Share(from + 1e6, from, double.PositiveInfinity));
    }

    [Test]
    public void TheSheetIsAsManyPointsAsTheCloth() => Assert.AreEqual((StallCloth.Across, StallCloth.Deep), (StallTops.Across, StallTops.Deep));

    [Test]
    public void NoCounterNoCloth() => Assert.IsNull(new StallTops(at, facing, 5f).Cloth(0));
}
