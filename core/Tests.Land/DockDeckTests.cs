// The village dock's deck as planks (B222, DockDeck): the walk's planks across it and the head's along the dock, a finger's gap between each, none past the deck by more than its ragged ends, each plank its own strip of the painted planks and the same every run.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class DockDeckTests
{
    const float Walk = 2.4f, Length = 16.5f, Head = 7f, Depth = 2.6f;

    [Test]
    public void PlanksWithGapsCoverTheDeck()
    {
        var s = DockDeck.Build(Walk, Length, Head, Depth, 1);
        int walk = Mathf.FloorToInt(Length / (DockDeck.Wide + DockDeck.Gap)), head = Mathf.FloorToInt(Head / (DockDeck.Wide + DockDeck.Gap));
        Assert.That(s.Planks, Is.InRange(walk + head - 2, walk + head + 2));
        var tops = Enumerable.Range(0, s.verts.Count).Where(i => s.normals[i].y > 0.5f).Select(i => s.verts[i]).ToList();
        Assert.That(tops.All(v => Mathf.Abs(v.y) < 1e-4f), "every plank's top at the deck");
        Assert.That(tops.Min(v => v.x), Is.GreaterThanOrEqualTo(-Head * 0.5f - DockDeck.Ragged));
        Assert.That(tops.Max(v => v.z), Is.LessThanOrEqualTo(Length + Depth + DockDeck.Ragged));
        TestContext.Out?.WriteLine($"{s.Planks} planks, {s.verts.Count} points, {s.tris.Count / 3} triangles");
        Assert.That(s.verts.Count, Is.LessThan(4000), "cheap");
        for (int t = 0; t < s.tris.Count; t += 3)
        {
            var a = s.verts[s.tris[t]];
            var facing = Vector3.Cross(s.verts[s.tris[t + 1]] - a, s.verts[s.tris[t + 2]] - a);
            Assert.That(Vector3.Dot(facing, s.normals[s.tris[t]]), Is.GreaterThan(0f), "each face wound to face out, as Unity draws its front");
        }
    }

    [Test]
    public void EachPlankItsOwnStripTheSameEveryRun()
    {
        var a = DockDeck.Build(Walk, Length, Head, Depth, 1);
        var b = DockDeck.Build(Walk, Length, Head, Depth, 1);
        CollectionAssert.AreEqual(a.uvs, b.uvs);
        var strips = Enumerable.Range(0, 60).Select(i => DockDeck.StripOf(1, i)).Distinct().Count();
        Assert.That(strips, Is.GreaterThan(10), "planks of many tones");
    }
}
