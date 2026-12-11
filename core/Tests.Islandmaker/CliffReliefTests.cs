// A cliff face's relief (C171): the same seed gives the same face; sediment's beds level and unbroken along the face; every cleft cut deeper than a ledge stands out; the three sizes nest; no step over the task's half metre at the face's ends where it meets the height map; a broken top; and the fallen blocks at the foot sized from the face's own joints.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CliffReliefTests
{
    static readonly CliffRock[] Rocks = { CliffRock.Bedded, CliffRock.Granite, CliffRock.Basalt };
    const float Long = 400f, High = 40f;

    static CliffRelief Face(CliffRock rock, int seed = 7) => new(rock, seed, Long, High);

    [Test]
    public void TheSameSeedGivesTheSameFaceAndAnotherSeedAnother()
    {
        foreach (var rock in Rocks)
        {
            var a = Face(rock, 7);
            var b = Face(rock, 7);
            var c = Face(rock, 8);
            int differ = 0;
            for (float x = 0f; x <= Long; x += 1.37f)
                for (float y = 0f; y <= High; y += 0.93f)
                {
                    Assert.That(BitConverter.SingleToInt32Bits(b.Depth(x, y)), Is.EqualTo(BitConverter.SingleToInt32Bits(a.Depth(x, y))), $"{rock} at ({x}, {y})");
                    if (Mathf.Abs(c.Depth(x, y) - a.Depth(x, y)) > 0.05f) differ++;
                }
            Assert.That(b.clefts.Select(k => k.along), Is.EqualTo(a.clefts.Select(k => k.along)));
            Assert.That(b.fallen.Select(f => f.size), Is.EqualTo(a.fallen.Select(f => f.size)));
            for (float x = 0f; x <= Long; x += 0.5f) Assert.That(b.Top(x), Is.EqualTo(a.Top(x)));
            Assert.That(differ, Is.GreaterThan(1000), $"{rock}: another seed, another face");
        }
    }

    [Test]
    public void SedimentsBedsAreLevelAMetreOrTwoThickAndUnbrokenAlongTheFace()
    {
        var face = Face(CliffRock.Bedded);
        for (int b = 0; b + 1 < face.bedBottoms.Count; b++)
        {
            float thick = face.bedBottoms[b + 1] - face.bedBottoms[b];
            Assert.That(thick, Is.InRange(CliffRelief.BedThinnest, CliffRelief.BedThickest), $"bed {b}");
        }
        int partings = 0, seen = 0;
        for (int b = 1; b + 1 < face.bedBottoms.Count && face.bedBottoms[b] < High - 2f; b++)
        {
            float at = face.bedBottoms[b];
            for (float x = CliffRelief.EndBlend; x <= Long - CliffRelief.EndBlend; x += 0.7f)
            {
                Assert.That(face.BedAt(at + 0.05f), Is.EqualTo(b));
                Assert.That(face.BlockAt(x, at + 0.05f).bottom, Is.EqualTo(at), $"bed {b} at {x}: its bottom level along the face");
                if (face.CleftCut(x, at) > 0f) continue;
                var block = face.BlockAt(x, at + 0.05f);
                if (x - block.left < 0.3f || block.right - x < 0.3f) continue;
                seen++;
                float below = face.Blocks(x, at - 0.3f), above = face.Blocks(x, at + 0.3f), parting = face.Blocks(x, at);
                if (parting > Mathf.Min(below, above) + 0.05f) partings++;
            }
        }
        Assert.That(partings, Is.EqualTo(seen), "every bedding plane is a groove the whole length of the face but where a cleft cuts it");
    }

    [Test]
    public void EveryCleftIsCutDeeperThanALedgeStandsOut()
    {
        foreach (var rock in Rocks)
        {
            var face = Face(rock);
            Assert.That(face.clefts.Count, Is.InRange(4, 14), $"{rock}: a few deep clefts in {Long} m");
            float proud = 0f;
            for (float x = CliffRelief.EndBlend; x <= Long - CliffRelief.EndBlend; x += 0.25f)
                for (float y = 0.1f; y < High; y += 0.25f) proud = Mathf.Max(proud, -face.Blocks(x, y));
            Assert.That(proud, Is.LessThanOrEqualTo(CliffRelief.LedgeReach + 0.2f), $"{rock}: no ledge stands out past its reach");
            foreach (var c in face.clefts)
            {
                float y = Mathf.Max(c.from + 4f, High * 0.6f);
                float cut = face.Relief(c.along, y) - Mathf.Min(face.Relief(c.along - c.half - 3f, y), face.Relief(c.along + c.half + 3f, y));
                Assert.That(face.CleftCut(c.along, y), Is.GreaterThanOrEqualTo(CliffRelief.CleftLeast), $"{rock}: the cleft at {c.along:0}");
                Assert.That(cut, Is.GreaterThan(proud), $"{rock}: the cleft at {c.along:0} is cut {cut:0.00} m back from the rock beside it, more than a ledge's {proud:0.00} m");
            }
            float most = 0f, outMost = 0f;
            for (float x = 0f; x <= Long; x += 0.25f)
                for (float y = 0f; y < High; y += 0.5f)
                {
                    most = Mathf.Max(most, face.Depth(x, y));
                    outMost = Mathf.Max(outMost, -face.Depth(x, y));
                }
            Assert.That(most, Is.LessThanOrEqualTo(CliffRelief.MostIn), $"{rock}: in no more than a few metres from the height map's face");
            Assert.That(outMost, Is.LessThanOrEqualTo(CliffRelief.MostOut), $"{rock}: out no more than a few metres");
            TestContext.Out?.WriteLine($"{rock}: {face.clefts.Count} clefts, {face.clefts.Min(c => c.depth):0.0} to {face.clefts.Max(c => c.depth):0.0} m deep; ledges out {proud:0.00} m at most; {face.fallen.Count} fallen blocks; the face within {most:0.0} m of its plane");
        }
    }

    [Test]
    public void TheThreeSizesNestTheFormOverTheBlocksOverTheGrain()
    {
        foreach (var rock in Rocks)
        {
            var face = Face(rock);
            float grain = 0f;
            for (float x = 20f; x < 380f; x += 0.11f) grain = Mathf.Max(grain, Mathf.Abs(face.Grain(x, 13.7f)));
            Assert.That(grain, Is.LessThanOrEqualTo(CliffRelief.GrainReach), $"{rock}: the grain stays in its centimetres");
            float widest = 0f, narrowest = float.MaxValue, tallest = 0f;
            for (float x = 20f; x < 380f; x += 1.3f)
                for (float y = 1f; y < High - 2f; y += 2.1f)
                {
                    var block = face.BlockAt(x, y);
                    widest = Mathf.Max(widest, block.Wide);
                    narrowest = Mathf.Min(narrowest, block.Wide);
                    tallest = Mathf.Max(tallest, block.Tall);
                }
            float cleftsApart = (face.clefts[^1].along - face.clefts[0].along) / (face.clefts.Count - 1);
            Assert.That(narrowest, Is.GreaterThan(10f * CliffRelief.GrainReach), $"{rock}: a block is many grains wide");
            Assert.That(cleftsApart, Is.GreaterThan(4f * widest), $"{rock}: the clefts stand many blocks apart");
            Assert.That(CliffRelief.FormWave, Is.GreaterThan(cleftsApart), $"{rock}: the headland's form is wider than the clefts' spacing");
            TestContext.Out?.WriteLine($"{rock}: grain {grain * 100f:0.0} cm, blocks {narrowest:0.0} to {widest:0.0} m wide and up to {tallest:0.0} m tall, clefts {cleftsApart:0} m apart, the form's wave {CliffRelief.FormWave:0} m");
        }
    }

    [Test]
    public void NoStepOverHalfAMetreWhereTheFaceMeetsTheHeightMapAtItsEnds()
    {
        foreach (var rock in Rocks)
        {
            var face = Face(rock);
            foreach (float end in new[] { 0f, Long })
            {
                for (float y = 0f; y <= High; y += 0.1f) Assert.That(Mathf.Abs(face.Depth(end, y)), Is.LessThanOrEqualTo(CliffRelief.EndStep), $"{rock} at its end {end}, {y:0.0} m up");
                Assert.That(High - face.Top(end), Is.LessThanOrEqualTo(CliffRelief.EndStep), $"{rock}: its top meets the height map's at its end {end}");
            }
            for (float x = 0f; x <= 1.5f; x += 0.05f)
                for (float y = 0f; y <= High; y += 0.1f)
                {
                    Assert.That(Mathf.Abs(face.Depth(x, y)), Is.LessThanOrEqualTo(CliffRelief.EndStep), $"{rock} {x:0.00} m from its start");
                    Assert.That(Mathf.Abs(face.Depth(Long - x, y)), Is.LessThanOrEqualTo(CliffRelief.EndStep), $"{rock} {x:0.00} m from its end");
                }
        }
    }

    [Test]
    public void TheTopEdgeIsBrokenAndDeepestOverTheClefts()
    {
        foreach (var rock in Rocks)
        {
            var face = Face(rock);
            int steps = 0;
            float last = face.Top(CliffRelief.EndBlend);
            for (float x = CliffRelief.EndBlend; x <= Long - CliffRelief.EndBlend; x += 0.5f)
            {
                float top = face.Top(x);
                Assert.That(top, Is.LessThanOrEqualTo(High + 1e-4f), $"{rock}: the top never stands over the height map's");
                if (Mathf.Abs(top - last) > 0.3f) steps++;
                last = top;
            }
            Assert.That(steps, Is.GreaterThan(Long / 40f), $"{rock}: the top edge is broken along its length");
            foreach (var c in face.clefts) Assert.That(High - face.Top(c.along), Is.GreaterThanOrEqualTo(c.depth), $"{rock}: the top is notched over the cleft at {c.along:0}");
        }
    }

    [Test]
    public void TheFallenBlocksLieAtTheFootSizedFromTheFacesOwnJoints()
    {
        foreach (var rock in Rocks)
        {
            var face = Face(rock);
            Assert.That(face.fallen.Count, Is.GreaterThan(face.clefts.Count * 2), $"{rock}: blocks below every cleft and more along the foot");
            foreach (var f in face.fallen)
            {
                var from = face.BlockAt(f.source.x, f.source.y);
                Assert.That(f.size.x, Is.EqualTo(Mathf.Min(from.Wide, CliffRelief.BlockLongest)).Within(1e-4f), $"{rock}: a block's width is its joints' apart");
                Assert.That(f.size.y, Is.EqualTo(Mathf.Min(from.Tall, CliffRelief.BlockLongest)).Within(1e-4f), $"{rock}: a block's height is its bed's");
                Assert.That(f.size.z, Is.LessThanOrEqualTo(1.3f * Mathf.Min(f.size.x, f.size.y) + 1e-4f));
                Assert.That(f.off, Is.InRange(0.5f, 0.6f * f.size.z + 0.5f + 0.12f * High + 1f), $"{rock}: at the foot, farther from a higher fall");
                Assert.That(f.along, Is.InRange(CliffRelief.EndBlend, Long - CliffRelief.EndBlend));
            }
            int underClefts = face.fallen.Count(f => face.clefts.Any(c => Mathf.Abs(f.along - c.along) < c.half + 2f));
            Assert.That(underClefts, Is.GreaterThanOrEqualTo(face.clefts.Count * 2), $"{rock}: blocks lie thickest under the clefts they fell from");
        }
    }
}
