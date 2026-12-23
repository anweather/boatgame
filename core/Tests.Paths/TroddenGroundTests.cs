using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The trodden ground's plain half: what each work leaves in the map, that nothing is rolled, that the map fades to nothing at its edge, and that the loose bits are few-sided, near what they come from and never where they may not lie.
public class TroddenGroundTests
{
    static TroddenSite With(TroddenWork work, float half = 0.4f)
    {
        var s = new TroddenSite { seed = 7 };
        s.Mark(work, Vector2.zero, new Vector2(0f, 1f), half, half);
        return s;
    }

    static float Mean(TroddenMap map, Func<Color, float> of, float reach) =>
        (from i in Enumerable.Range(-20, 41) from j in Enumerable.Range(-20, 41) let p = new Vector2(i, j) * (reach / 20f) where p.magnitude <= reach select of(map.At(p))).Average();

    [Test]
    public void OffUnlessAskedFor() => Assert.That(TroddenLook.Shown, Is.False);

    [Test]
    public void EachWorkSaysItsOwn()
    {
        TroddenMap Of(TroddenWork w) => TroddenMap.Of(With(w));
        Assert.That(Mean(Of(TroddenWork.Fire), c => c.g, 0.8f), Is.LessThan(0.2f), "soot at the fire");
        Assert.That(Mean(Of(TroddenWork.Fish), c => c.g, 1f), Is.GreaterThan(0.57f), "scales under the fish rack");
        Assert.That(Mean(Of(TroddenWork.Well), c => c.a, 1.2f), Is.GreaterThan(TroddenMap.Damp * 0.8f), "mud at the well");
        Assert.That(Mean(Of(TroddenWork.Chop), c => c.b, 1.2f), Is.GreaterThan(0.6f), "chips at the block");
        Assert.That(Mean(Of(TroddenWork.Straw), c => c.b, 1.2f), Is.GreaterThan(0.5f), "straw at the stack");
        Assert.That(Mean(Of(TroddenWork.Door), c => c.r, 0.8f), Is.GreaterThan(0.8f), "bare before a door");
        Assert.That(Mean(Of(TroddenWork.Swing), c => c.a, 0.4f), Is.GreaterThan(0.4f), "a hollow under the swing");
        Assert.That(Mean(Of(TroddenWork.Petals), c => c.r, 1f), Is.Zero, "petals wear nothing");
    }

    [Test]
    public void EveryWorkIsToldByTheMapOrByWhatLiesThere()
    {
        foreach (TroddenWork w in Enum.GetValues(typeof(TroddenWork)))
        {
            var site = With(w, 1f);
            var map = TroddenMap.Of(site);
            bool marked = Enumerable.Range(0, map.rgba.Length / 4).Any(k => map.rgba[k * 4] > 60 || Math.Abs(map.rgba[k * 4 + 1] - 128) > 30 || map.rgba[k * 4 + 2] > 60 || map.rgba[k * 4 + 3] > 60);
            Assert.That(marked || TroddenBits.Of(site, map, new TroddenColours()).all.Count > 0, Is.True, w.ToString());
        }
    }

    [Test]
    public void TheSamePlaceIsTheSameGround()
    {
        var a = TroddenMap.Of(With(TroddenWork.Well));
        var b = TroddenMap.Of(With(TroddenWork.Well));
        Assert.That(a.rgba, Is.EqualTo(b.rgba));
        var x = TroddenBits.Of(With(TroddenWork.Chop), TroddenMap.Of(With(TroddenWork.Chop)), new TroddenColours()).all;
        var y = TroddenBits.Of(With(TroddenWork.Chop), TroddenMap.Of(With(TroddenWork.Chop)), new TroddenColours()).all;
        Assert.That(x.Select(k => (k.at, k.turn, k.shape)), Is.EqualTo(y.Select(k => (k.at, k.turn, k.shape))));
    }

    [Test]
    public void TheMapIsSmallAndEndsInNothing()
    {
        var s = With(TroddenWork.Well);
        s.Mark(TroddenWork.Fire, new Vector2(400f, 90f), Vector2.up, 1f, 1f);
        s.ways.Add(new TroddenWay(new[] { new Vector2(-60f, 0f), new Vector2(460f, 90f) }, 0.6f));
        var map = TroddenMap.Of(s);
        Assert.That(Mathf.Max(map.wide, map.deep), Is.LessThanOrEqualTo(TroddenMap.MostCells));
        for (int i = 0; i < map.wide; i++)
            foreach (int j in new[] { 0, map.deep - 1 })
            {
                int k = (j * map.wide + i) * 4;
                Assert.That((map.rgba[k], map.rgba[k + 2], map.rgba[k + 3]), Is.EqualTo(((byte)0, (byte)0, (byte)0)));
                Assert.That(map.rgba[k + 1], Is.EqualTo(128));
            }
    }

    [Test]
    public void NobodyWalksAtTheFootOfAWall()
    {
        var s = new TroddenSite { seed = 3 };
        s.ways.Add(new TroddenWay(new[] { new Vector2(-6f, 0f), new Vector2(6f, 0f) }, 2f));
        float Before(TroddenMap m) => Enumerable.Range(-20, 41).Average(i => m.At(new Vector2(i * 0.1f, 0.1f)).r);
        float open = Before(TroddenMap.Of(s));
        s.House(new Vector2(0f, -2f), Vector2.up, 5f, 4f);
        Assert.That(Before(TroddenMap.Of(s)), Is.LessThan(open * 0.6f));
    }

    [Test]
    public void AHouseTurnsItsWallsOutward()
    {
        var s = new TroddenSite();
        s.House(new Vector2(3f, 5f), new Vector2(1f, 1f), 4f, 6f);
        Assert.That(s.walls, Has.Count.EqualTo(4));
        foreach (var w in s.walls) Assert.That(Vector2.Dot((w.from + w.to) * 0.5f - new Vector2(3f, 5f), w.outward), Is.GreaterThan(1.9f));
    }

    [Test]
    public void EveryShapeIsLightFacesItsNormalAndLiesOnTheGround()
    {
        foreach (TroddenShape shape in Enum.GetValues(typeof(TroddenShape)))
        {
            var bit = new TroddenBit(shape, new Vector2(2f, 3f), 40f, 5f, 0f, Vector3.one * 0.2f, Color.white, 11);
            int count = 0;
            TroddenShapes.Lay(bit, _ => 4f, (a, b, c, n) =>
            {
                count++;
                if (shape is not (TroddenShape.Tuft or TroddenShape.Nettle)) Assert.That(Vector3.Dot(Vector3.Cross(b - a, c - a).normalized, n), Is.GreaterThan(0.99f), shape.ToString());
                foreach (var p in new[] { a, b, c }) Assert.That(p.y, Is.InRange(3.6f, 4.5f), shape.ToString());
            });
            Assert.That(count, Is.InRange(1, TroddenShapes.Heaviest), shape.ToString());
        }
    }

    [Test]
    public void NothingLiesWhereItMayNot()
    {
        var s = With(TroddenWork.Chop);
        var bits = TroddenBits.Of(s, TroddenMap.Of(s), new TroddenColours(), p => p.x < 0f);
        Assert.That(bits.all, Is.Not.Empty);
        Assert.That(bits.all.All(b => b.at.x >= 0f), Is.True);
    }

    [Test]
    public void AMovedSiteIsTheSameSiteElsewhere()
    {
        var by = new Vector2(100f, -40f);
        var s = With(TroddenWork.Well);
        s.House(new Vector2(4f, 4f), Vector2.up, 3f, 3f);
        var moved = s.Moved(by);
        Assert.That(moved.marks[0].at, Is.EqualTo(s.marks[0].at + by));
        Assert.That(moved.marks[0].seed, Is.EqualTo(s.marks[0].seed));
        Assert.That(moved.walls[2].from, Is.EqualTo(s.walls[2].from + by));
    }
}
