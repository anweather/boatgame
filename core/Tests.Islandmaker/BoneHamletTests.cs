using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The bone city's fishing hamlet (C96): its four layouts of the city's own pieces, three to five huts above the beach and its landing out over the sand, its racks, line, harpoons, chest and dugout, on its ground, nothing standing in another or before a door, and four shapes.
public class BoneHamletTests
{
    static readonly int[] Seeds = { 1, 2, 3, 7, 11, 40 };

    [Test]
    public void EachLayoutHasItsHutsAboveTheBeachItsLandingOverTheSandAndItsGear()
    {
        foreach (int seed in Seeds)
            for (int layout = 0; layout < BoneHamlet.Layouts; layout++)
            {
                var parts = BoneHamlet.Plan(layout, seed);
                int huts = parts.Count(p => p.piece == HamletPiece.Hut);
                Assert.That(huts, Is.InRange(BoneHamlet.FewestHuts, BoneHamlet.MostHuts), $"layout {layout} seed {seed}: its huts");
                Assert.AreEqual(BoneHamlet.HutsOf(seed), huts);
                foreach (var h in parts.Where(p => p.piece == HamletPiece.Hut))
                    Assert.Greater(Box(h).lo.y, BoneHamlet.Beach - 0.5f, $"layout {layout} seed {seed}: a hut at {h.at} on the beach");
                var landing = parts.Single(p => p.piece == HamletPiece.Landing);
                Assert.Less(Box(landing).lo.y, 2f, $"layout {layout}: the landing reaches out over the sand");
                Assert.AreEqual(0f, landing.Facing.x, 1e-4f);
                Assert.Greater(landing.Facing.y, 0.99f, $"layout {layout}: the landing's head faces up the beach");
                foreach (var gear in new[] { HamletPiece.Rack, HamletPiece.Line, HamletPiece.Harpoons, HamletPiece.Chest, HamletPiece.Dugout })
                    Assert.IsTrue(parts.Any(p => p.piece == gear), $"layout {layout}: a {gear}");
                var dugout = parts.Single(p => p.piece == HamletPiece.Dugout);
                Assert.Less(Box(dugout).hi.y, BoneHamlet.Beach, $"layout {layout}: the dugout hauled up on the sand");
                foreach (var p in parts)
                {
                    var b = Box(p);
                    Assert.That(b.lo.x, Is.GreaterThanOrEqualTo(0f), $"layout {layout} seed {seed}: a {p.piece} at {p.at} off its ground");
                    Assert.That(b.hi.x, Is.LessThanOrEqualTo(BoneHamlet.Wide), $"layout {layout} seed {seed}: a {p.piece} at {p.at} off its ground");
                    Assert.That(b.lo.y, Is.GreaterThanOrEqualTo(0f), $"layout {layout} seed {seed}: a {p.piece} at {p.at} off its ground");
                    Assert.That(b.hi.y, Is.LessThanOrEqualTo(BoneHamlet.Deep), $"layout {layout} seed {seed}: a {p.piece} at {p.at} off its ground");
                }
            }
    }

    [Test]
    public void NothingStandsInAnotherOrBeforeAHutsDoor()
    {
        foreach (int seed in Seeds)
            for (int layout = 0; layout < BoneHamlet.Layouts; layout++)
            {
                var parts = BoneHamlet.Plan(layout, seed);
                for (int i = 0; i < parts.Count; i++)
                    for (int j = i + 1; j < parts.Count; j++)
                        Assert.IsFalse(Overlap(Box(parts[i]), Box(parts[j]), 0.3f), $"layout {layout} seed {seed}: the {parts[i].piece} at {parts[i].at} and the {parts[j].piece} at {parts[j].at}");
                foreach (var h in parts.Where(p => p.piece == HamletPiece.Hut))
                {
                    var door = h.at + h.Facing * (h.depth * 0.5f + 1.2f);
                    foreach (var o in parts.Where(p => !p.Equals(h)))
                        Assert.IsFalse(Inside(Box(o), door, 0.5f), $"layout {layout} seed {seed}: the hut at {h.at}'s door blocked by the {o.piece} at {o.at}");
                }
            }
    }

    [Test]
    public void TheFourLayoutsAreFourShapes()
    {
        var prints = new HashSet<string>();
        for (int layout = 0; layout < BoneHamlet.Layouts; layout++)
            prints.Add(string.Join(";", BoneHamlet.Plan(layout, 7).Where(p => p.piece == HamletPiece.Hut || p.piece == HamletPiece.Landing).Select(p => $"{p.at} {p.turn:0}")));
        Assert.AreEqual(BoneHamlet.Layouts, prints.Count);
    }

    [Test]
    public void TheHamletIsDrawnFromItsKitAsTheWorkbenchLaysIt()
    {
        for (int b = 0; b < BoneHamlet.Layouts; b++)
        {
            var r = KitBlueprints.Make("bone", BoneHamlet.Name, BoneHamlet.Wide, BoneHamlet.Deep, 1 + b, b);
            Assert.IsNotNull(r, $"layout {b}");
            Assert.AreEqual(b, BoneFarmstead.BlueprintOf(r), $"layout {b}: its blueprint");
            Assert.Greater(r.near.Count, 300, $"layout {b}: its pieces drawn");
            Assert.IsFalse(string.IsNullOrEmpty(r.shut), $"layout {b}: says why it is not entered whole");
            foreach (var kind in new[] { "kelp hut", "fish landing", "kelp rack", "drying line", "harpoon rack", "baleen chest", "dugout canoe" })
                Assert.Contains(kind, r.placed, $"layout {b}: its {kind}");
        }
    }

    static (Vector2 lo, Vector2 hi) Box(HamletPart p)
    {
        float a = p.turn * Mathf.Deg2Rad, c = Mathf.Abs(Mathf.Cos(a)), s = Mathf.Abs(Mathf.Sin(a));
        float hw = (p.frontage * c + p.depth * s) * 0.5f, hd = (p.frontage * s + p.depth * c) * 0.5f;
        return (new Vector2(p.at.x - hw, p.at.y - hd), new Vector2(p.at.x + hw, p.at.y + hd));
    }

    static bool Overlap((Vector2 lo, Vector2 hi) a, (Vector2 lo, Vector2 hi) b, float shrink) =>
        a.lo.x + shrink < b.hi.x - shrink && b.lo.x + shrink < a.hi.x - shrink && a.lo.y + shrink < b.hi.y - shrink && b.lo.y + shrink < a.hi.y - shrink;

    static bool Inside((Vector2 lo, Vector2 hi) b, Vector2 p, float pad) => p.x > b.lo.x - pad && p.x < b.hi.x + pad && p.y > b.lo.y - pad && p.y < b.hi.y + pad;
}
