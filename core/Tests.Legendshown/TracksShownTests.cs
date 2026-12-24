// The unicorn's tracks as they are shown (K45, #1635): a mark a print on the ground as drawn, with the moment it is made, the rings on water and the place it lay at the way's end; the grass pressed under each print and lit beside it by how it glows, nothing trodden before it is made; two machines make the same; and the bright end is the way it went.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TracksShownTests
{
    static (UnicornIsland island, HoofTrack track, IslandShape shape)? made;

    static (UnicornIsland island, HoofTrack track, IslandShape shape) Made => made ??= Make();

    static (UnicornIsland, HoofTrack, IslandShape) Make()
    {
        var (placed, w) = LegendGrounds.WorldOf(1);
        foreach (var p in LegendGrounds.Mossed(placed, w))
        {
            var (shape, sites) = IslandsKeptInTheCore.Settled(1, p, w);
            if (shape.rivers.Count == 0) continue;
            var island = LegendGrounds.Unicorn(1, p, shape, sites, false);
            var track = Enumerable.Range(1, 12).Select(k => island.On(k)).FirstOrDefault(t => t != null);
            if (track != null) return (island, track, shape);
        }
        throw new System.InvalidOperationException("no track");
    }

    static float Pace => LegendSettings.Default.trackPace;

    [Test]
    public void AMarkAPrintThenTheRingsAndTheLay()
    {
        var (_, track, shape) = Made;
        var quads = GroundMarks.Of(track, shape.Height, p => LegendGround.Fresh(shape, p), Pace);
        var fore = track.prints.Where(p => p.fore).ToList();
        int prints = fore.Count, marks = quads.verts.Count / 4;
        int breaths = prints;
        Assert.AreEqual(prints + breaths + 2, marks, "a breath of light over each fore print, the rings and the lay");
        for (int k = 0; k < prints; k++)
        {
            var p = fore[k];
            var v = quads.verts[k * 4];
            Assert.AreEqual(GroundMarks.Print, quads.colors[k * 4].r);
            Assert.AreEqual(0f, (new Vector2(v.x, v.z) - p.at).magnitude, 0.03f);
            Assert.AreEqual(p.made - track.begins, quads.times[k * 4].x, 0.01);
            var toe = quads.corners[k * 4 + 2] + quads.corners[k * 4 + 3];
            Assert.Greater(Vector2.Dot(new Vector2(toe.x, toe.z).normalized, p.forward), 0.8f, "its toe the way it went");
        }
        Assert.AreEqual(GroundMarks.Rings, quads.colors[(prints + breaths) * 4].r);
        var rings = quads.verts[(prints + breaths) * 4];
        Assert.IsTrue(LegendGround.Fresh(shape, new Vector2(rings.x, rings.z)), "the rings are on water");
        Assert.AreEqual(GroundMarks.Lay, quads.colors[(prints + breaths) * 4 + 4].r);
    }

    [Test]
    public void TheGrassIsPressedUnderThePrintAndLitBesideIt()
    {
        var (island, track, _) = Made;
        var p = track.prints.Skip(track.prints.Count / 2).First(q => q.fore);
        var tread = new TreadSquare();
        tread.Middle(p.at);
        (int pressed, int lit) At(Vector2 at)
        {
            var q = (at - tread.corner) / TreadSquare.Texel;
            int k = ((int)q.y * TreadSquare.Size + (int)q.x) * 2;
            return (tread.cells[k], tread.cells[k + 1]);
        }
        tread.Lay(track, island, p.made - 0.5);
        Assert.AreEqual((0, 0), At(p.at + p.forward * 0.02f), "not before it is made");
        tread.Lay(track, island, p.made + 3.0);
        var (under, bright) = At(p.at);
        Assert.Greater(under, 240);
        Assert.Greater(bright, 100);
        var first = (p.at - tread.corner) / TreadSquare.Texel;
        var beside = Enumerable.Range(0, 25)
            .Select(k => tread.corner + new Vector2(Mathf.Floor(first.x) + k % 5 - 1.5f, Mathf.Floor(first.y) + k / 5 - 1.5f) * TreadSquare.Texel)
            .Where(q => (q - p.at).magnitude is > 0.15f and < 0.215f).Select(At).ToList();
        Assert.IsNotEmpty(beside, "a spot of the square a hand's breadth beside it");
        foreach (var (stands, held) in beside)
        {
            Assert.Less(stands, 40, "the blade beside it stands");
            Assert.That(held, Is.InRange(5, bright - 5), "and holds a little");
        }
        var again = new TreadSquare();
        again.Middle(p.at);
        again.Lay(track, island, p.made + 3.0);
        CollectionAssert.AreEqual(tread.cells, again.cells);
    }

    [Test]
    public void TheBrightEndIsTheWayItWent()
    {
        var (island, track, _) = Made;
        double now = track.layFrom + 1.0;
        var glows = new List<float>();
        foreach (var p in track.prints) glows.Add(p.Glow(now, LegendSettings.Default.glowSeconds));
        for (int k = 2; k < glows.Count - 4; k++) Assert.LessOrEqual(glows[k - 2], glows[k] + 1e-4f);
        Assert.Greater(glows[glows.Count - 6], 0.8f);
        Assert.Less(glows[0], 0.25f);
        Assert.AreEqual(0f, track.prints[0].Glow(track.prints[0].made + LegendSettings.Default.glowSeconds + 1.0, LegendSettings.Default.glowSeconds));
    }

    [Test]
    public void ABreathOnceAndADripWhileItsRingsAreThere()
    {
        var (_, track, _) = Made;
        var heard = LegendHeard.Of(track, Vector2.zero, Pace).ToList();
        Assert.AreEqual(1, heard.Count(h => h.name == "Legend: breath"));
        Assert.IsTrue(heard.All(h => h.moment > track.begins && h.moment < track.ends), "all within the night's track");
    }
}
