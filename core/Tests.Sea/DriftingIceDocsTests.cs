// The drifting ice and the calvings as unity/docs/sky-and-light.md says them: each kind's numbers a km2 at the face's foot and none from 12 km off, rising toward the face; each kind's sizes and how far off it is drawn; every piece inside its own slot; and each 250 m stretch of the face calving once in each of its one to two hours, a slab 4 to 14 m thick from the top or part way down.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[Category("Unit")]
public class DriftingIceDocsTests
{
    const int Seed = 1;

    [Test]
    public void AtTheFacesFootEachKindIsAsThickAsTheDocsSay()
    {
        Assert.AreEqual(4f, IceDrift.PerKm2(IceDrift.Kind.Berg, 0f, IceDrift.Layer.Big), 1e-4f);
        Assert.AreEqual(25f, IceDrift.PerKm2(IceDrift.Kind.BergyBit, 0f, IceDrift.Layer.Big), 1e-4f);
        Assert.AreEqual(40f, IceDrift.PerKm2(IceDrift.Kind.Floe, 0f, IceDrift.Layer.Big), 1e-4f);
        Assert.AreEqual(180f, IceDrift.PerKm2(IceDrift.Kind.Floe, 0f, IceDrift.Layer.Fine), 1e-4f);
        Assert.AreEqual(480f, IceDrift.PerKm2(IceDrift.Kind.Growler, 0f, IceDrift.Layer.Fine), 1e-4f);
        Assert.AreEqual(0.3f, IceDrift.PerKm2(IceDrift.Kind.Berg, IceDrift.FirstFrom - 1f, IceDrift.Layer.Big), 1e-3f, "the bergs from 0.3 far out");
    }

    static readonly (IceDrift.Kind kind, IceDrift.Layer layer)[] Kinds =
    {
        (IceDrift.Kind.Berg, IceDrift.Layer.Big), (IceDrift.Kind.BergyBit, IceDrift.Layer.Big), (IceDrift.Kind.Floe, IceDrift.Layer.Big),
        (IceDrift.Kind.Floe, IceDrift.Layer.Fine), (IceDrift.Kind.Growler, IceDrift.Layer.Fine), (IceDrift.Kind.Brash, IceDrift.Layer.Brash),
    };

    [Test]
    public void NoneFromTwelveKilometresOffAndNeverThinnerNearerTheFace()
    {
        foreach (var (kind, layer) in Kinds)
        {
            Assert.AreEqual(0f, IceDrift.PerKm2(kind, IceDrift.FirstFrom, layer), $"{kind} {layer} at 12 km");
            Assert.AreEqual(0f, IceDrift.PerKm2(kind, 20000f, layer), $"{kind} {layer} at 20 km");
            float farther = 0f;
            for (float off = IceDrift.FirstFrom - 1f; off >= 0f; off -= 50f)
            {
                float here = IceDrift.PerKm2(kind, off, layer);
                Assert.GreaterOrEqual(here, farther, $"{kind} {layer} at {off} m");
                farther = here;
            }
        }
    }

    [Test]
    public void EachKindIsDrawnOutToItsReach()
    {
        var p = new IceDrift.Piece { kind = IceDrift.Kind.Berg, layer = IceDrift.Layer.Big };
        Assert.AreEqual(9000f, IceDrift.Reach(p));
        p.kind = IceDrift.Kind.Growler;
        p.layer = IceDrift.Layer.Fine;
        Assert.AreEqual(900f, IceDrift.Reach(p));
        p.kind = IceDrift.Kind.Floe;
        Assert.Less(IceDrift.Reach(p), IceDrift.Reach(new IceDrift.Piece { kind = IceDrift.Kind.Floe, layer = IceDrift.Layer.Big }), "a small floe is drawn less far than a big one");
    }

    static IEnumerable<IceDrift.Piece> Pieces(IceDrift.Layer layer, int columns)
    {
        int rows = IceDrift.Rows(layer);
        for (int c = 0; c < columns; c++)
            for (int r = 0; r < rows; r++)
                if (IceDrift.Slotted(Seed, c, r, layer, out var p)) yield return p;
    }

    [Test]
    public void EachKindIsTheSizeTheDocsSay()
    {
        var sizes = new Dictionary<(IceDrift.Kind, IceDrift.Layer), (float least, float most, int n)>();
        foreach (var layer in new[] { IceDrift.Layer.Big, IceDrift.Layer.Fine })
            foreach (var p in Pieces(layer, layer == IceDrift.Layer.Big ? 400 : 120))
            {
                sizes.TryGetValue((p.kind, p.layer), out var s);
                sizes[(p.kind, p.layer)] = s.n == 0 ? (p.size, p.size, 1) : (Mathf.Min(s.least, p.size), Mathf.Max(s.most, p.size), s.n + 1);
                if (p.kind == IceDrift.Kind.Floe) Assert.That(p.top, Is.InRange(0.35f, 0.7f), "a floe 0.35 to 0.7 m proud");
            }
        void Within(IceDrift.Kind kind, IceDrift.Layer layer, float least, float most)
        {
            Assert.IsTrue(sizes.ContainsKey((kind, layer)), $"some {kind} {layer}");
            var s = sizes[(kind, layer)];
            Assert.That(s.least, Is.GreaterThanOrEqualTo(least), $"{kind} {layer} smallest");
            Assert.That(s.most, Is.LessThanOrEqualTo(most), $"{kind} {layer} biggest");
        }
        Within(IceDrift.Kind.Berg, IceDrift.Layer.Big, 16f, 44f);
        Within(IceDrift.Kind.BergyBit, IceDrift.Layer.Big, 5f, 14f);
        Within(IceDrift.Kind.Floe, IceDrift.Layer.Big, 2f, 22f);
        Within(IceDrift.Kind.Floe, IceDrift.Layer.Fine, 2f, 22f);
        Within(IceDrift.Kind.Growler, IceDrift.Layer.Fine, 1f, 4f);
    }

    [Test]
    public void EveryPieceLiesInsideItsOwnSlot()
    {
        foreach (var layer in new[] { IceDrift.Layer.Big, IceDrift.Layer.Fine, IceDrift.Layer.Brash })
        {
            float slot = IceDrift.SlotOf(layer), fit = World.Fit(slot);
            int n = 0;
            foreach (var p in Pieces(layer, 60))
            {
                n++;
                float across = p.u - p.column * fit;
                float down = IceWall.Line - p.z - IceDrift.From - p.row * slot;
                Assert.That(across, Is.InRange(0f, slot), $"{layer} {p.column},{p.row} across");
                Assert.That(down, Is.InRange(0f, slot), $"{layer} {p.column},{p.row} off the face");
            }
            Assert.Greater(n, 0, $"some {layer}");
        }
    }

    [Test]
    public void EachStretchCalvesOnceInEachOfItsOneToTwoHours()
    {
        for (int stretch = 0; stretch < 200; stretch++)
        {
            float every = IceCalving.Every(Seed, stretch);
            Assert.That(every, Is.InRange(3600f, 7200f), $"stretch {stretch}");
            for (long k = 0; k < 12; k++)
            {
                var c = IceCalving.Of(Seed, stretch, k);
                Assert.That(c.at, Is.InRange(k * (double)every, (k + 1) * (double)every), $"stretch {stretch} calving {k}");
                Assert.That(c.thick, Is.InRange(4f, 14f));
                Assert.That(c.width, Is.InRange(12f, 50f));
                Assert.That(c.low, Is.EqualTo(0f).Or.InRange(0.1f, 0.7f), "from the top or part way down");
                float edge = World.West + stretch * World.Fit(IceCalving.Stretch);
                Assert.That(c.x - c.width * 0.5f, Is.GreaterThanOrEqualTo(edge - 1e-2f));
                Assert.That(c.x + c.width * 0.5f, Is.LessThanOrEqualTo(edge + World.Fit(IceCalving.Stretch) + 1e-2f), "the slab within its stretch");
            }
        }
    }
}
