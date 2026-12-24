// The bird cliffs' rock (RookeryFacePaint): every wall has its own place on the painting, the white is where birds sit and nowhere a hand can reach, and the cliff seen from the sea is light and whole.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RookeryFacePaintTests
{
    static IEnumerable<RookeryWall> Walls() => Enumerable.Range(0, RookeryFace.Stretches).Select(k => RookeryFacePaint.Cliff(k * RookeryFace.Stretch)).Concat(Enumerable.Range(0, RookeryShelf.Stacks.Length).Select(RookeryFacePaint.Stack));

    static float Bright(RookeryWall w, float s, float y)
    {
        var at = w.Uv(s, y);
        var c = KitPaintings.Of(CityLooks.BirdRock).At(at.x, at.y);
        return (c.r + c.g + c.b) / 3f;
    }

    [Test]
    public void EveryWallHasItsOwnPlaceOnThePainting()
    {
        var walls = Walls().ToList();
        foreach (var band in walls.GroupBy(w => w.band))
        {
            float end = 0f;
            foreach (var w in band.OrderBy(w => w.left))
            {
                Assert.GreaterOrEqual(w.left, end);
                end = w.left + w.across;
            }
            Assert.LessOrEqual(end, 1f);
        }
        Assert.IsTrue(walls.All(w => w.band < RookeryFacePaint.Bands && w.across > 0f));
    }

    [Test]
    public void ItIsWhiteUnderTheBirdsAndNotWhereAHandReaches()
    {
        float under = 0f, touched = 0f;
        int seats = 0, reached = 0;
        for (int k = 0; k < RookeryFace.Stretches; k++)
        {
            float s0 = k * RookeryFace.Stretch;
            var w = RookeryFacePaint.Cliff(s0);
            for (float s = s0 + 0.5f; s < w.to; s += 1f)
            {
                var here = new RookeryWall.Here(w, s);
                for (int b = 0; b < w.beds; b++)
                {
                    float low = here.Line(b), high = here.Line(b + 1) - low;
                    if (high < 0.75f) continue;
                    if (here.Birds(b) > 0.8f)
                    {
                        under += Bright(w, s, low + 0.86f * high);
                        seats++;
                    }
                    else if (low > 8f && low < RookeryCliff.Lip(s) - 9f && RookeryFace.Touched(s, low + 0.4f * high) && w.fronts.Count == 0 && (w.cheek == null || w.cheek(s, low + 0.4f * high) == 0f))
                    {
                        touched += Bright(w, s, low + 0.4f * high);
                        reached++;
                    }
                }
            }
        }
        TestContext.Out?.WriteLine($"under {seats} crowds {under / seats:0.00}, in reach at {reached} places {touched / reached:0.00}");
        Assert.Greater(seats, 200);
        Assert.Greater(reached, 50);
        Assert.Greater(under / seats, 1.35f * touched / reached);
    }

    [Test]
    public void FromTheSeaTheCliffIsItsOwnLightShape()
    {
        var pieces = RookeryFace.Pieces(new List<RookeryFace.Room>(), _ => false).Select(p => p.recipe).ToList();
        Assert.IsTrue(pieces.All(r => r.afar != null));
        Assert.Less(pieces.Sum(r => r.afar.grown.Sum(g => g.triangles.Count / 3)), 2600);
    }
}
