// The spires as the game raises them (brief 406): every piece is one the graphics card takes and is solid where people come, whichever fineness; a piece finer than another lies within it; and from far off the outline is the one that stands there near by, with nothing of the grid's cores left in it.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SpireCliffsTests
{
    static readonly SpireIsle isle = new(7, SpireSize.Middle);
    static readonly System.Lazy<SpireCliffs> rock = new(Raised);

    static SpireCliffs Raised()
    {
        float step = SpireLand.Step(isle), inside = SpireLand.CoreInside(isle);
        int n = Mathf.CeilToInt(isle.half * 2f / step) + 1;
        step = isle.half * 2f / (n - 1);
        var high = new float[n * n];
        LowWork.For(0, n, j =>
        {
            for (int i = 0; i < n; i++) high[j * n + i] = isle.Height(new Vector2(i * step - isle.half, j * step - isle.half), inside);
        });
        return new SpireCliffs(isle, high, n, step, isle.half);
    }

    [Test]
    public void EveryPieceIsTakenByTheCardAndSolidAtTheFeet([Values(0, 1)] int level)
    {
        var keys = rock.Value.Chunks.At(level);
        Assert.Greater(keys.Count, 40);
        int solid = 0;
        LowWork.For(0, keys.Count, k =>
        {
            var piece = rock.Value.Piece(keys[k], out var met);
            Assert.Less(piece.rock.corners.Length, CliffPacked.MostCorners);
            if (level == CliffKey.Coarsest) Assert.IsNull(met);
            else if (!piece.rock.Empty)
            {
                Assert.AreEqual(piece.rock.curtain, met.tris.Length, $"{keys[k]} is drawn and not solid");
                System.Threading.Interlocked.Increment(ref solid);
            }
        });
        if (level == CliffKey.Feet) Assert.Greater(solid, 100);
    }

    [Test]
    public void EverySpiresFootHasPiecesOneBumpsInto()
    {
        var feet = rock.Value.Chunks.At(CliffKey.Feet).ToHashSet();
        foreach (var s in isle.spires)
        {
            float size = new CliffKey(CliffKey.Feet, 0, 0, 0).Size, y = Mathf.Max(isle.Land(s.at), 0f) + 2f;
            bool any = false;
            for (int k = 0; k < 16 && !any; k++)
            {
                var way = IslandShape.Compass(k * 22.5f) * s.round;
                any = feet.Contains(new CliffKey(CliffKey.Feet, Mathf.FloorToInt((s.at.x + way.x) / size), Mathf.FloorToInt(y / size), Mathf.FloorToInt((s.at.y + way.y) / size)));
            }
            Assert.IsTrue(any, $"{s.stand} at {s.at} is walked through");
        }
    }

    static ForestFar.Shape Flat(float half)
    {
        const int n = 9;
        var shape = new ForestFar.Shape { n = n, step = 2f * half / (n - 1), verts = new Vector3[n * n], normals = new Vector3[n * n], colors = new Color[n * n], tris = new[] { 0, n, 1 } };
        for (int k = 0; k < n * n; k++) (shape.verts[k], shape.normals[k]) = (new Vector3(k % n * shape.step - half, 5000f, k / n * shape.step - half), Vector3.up);
        return shape;
    }

    [Test]
    public void FromFarOffItsOutlineIsTheOneThatStandsThere([Values] SpireSize size)
    {
        var of = size == SpireSize.Middle ? isle : new SpireIsle(406, size);
        var rockFar = SpireFar.Of(of);
        Assert.Less(rockFar.tris.Length / 3, 60000);
        Assert.AreEqual(0, rockFar.tris.Count(t => t < 0 || t >= rockFar.at.Length));
        int on = 0, asked = 0;
        foreach (var b in of.spires.SelectMany(s => s.blades))
        {
            float y = b.foot + 0.55f * b.High;
            var ring = rockFar.at.Where(p => Mathf.Abs(p.y - y) < 0.01f && (new Vector2(p.x, p.z) - b.heart).magnitude < b.reaches + 1f).ToList();
            Assert.Greater(ring.Count, 8);
            int edges = ring.Count(p =>
            {
                var outward = new Vector3(p.x - b.heart.x, 0f, p.z - b.heart.y).normalized * (0.25f + 1.25f * Mathf.Min(1f, b.scale));
                return b.Inside(p - outward, true) > 0f && b.Inside(p + outward, true) < 0f;
            });
            Assert.GreaterOrEqual(edges, ring.Count * 2 / 5, $"{b.High:0} high at {b.at}");
            (on, asked) = (on + edges, asked + ring.Count);
        }
        Assert.Greater(on, asked * 9 / 10, "the far outline is not the near one's");
        var far = RockFar.With(rockFar, Flat(of.half));
        Assert.AreEqual(rockFar.at.Length + 81, far.verts.Length);
        foreach (var p in far.verts.Take(81)) if (of.AnyNear(new Vector2(p.x, p.z))) Assert.Less(p.y, 4999f, "a core of the grid stands in the far shape");
        Assert.AreEqual(3 + rockFar.tris.Length, far.tris.Length);
    }
}
