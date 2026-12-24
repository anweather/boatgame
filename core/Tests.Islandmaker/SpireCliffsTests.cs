// The spires as the game raises them (brief 406): every piece is one the graphics card takes and is solid where people come, whichever fineness; a piece finer than another lies within it; and from far off the outline is the one that stands there near by.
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
}
