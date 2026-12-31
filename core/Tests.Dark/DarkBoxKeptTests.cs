using System.IO;
using NUnit.Framework;
using UnityEngine;

// A dark place's box of light written to a file and read back (DarkBoxKept): the same light to what the file's steps leave out, the same walls; and its mark, which tells a moved wall, window or lamp.
public class DarkBoxKeptTests
{
    static DarkAsk Home(float door = 1f, float high = 2.4f) => DarkRoom.Asked(new Vector4(10f, 2f, -4f, Mathf.Cos(0.4f)), new Vector4(3f, high, 2f, Mathf.Sin(0.4f)), new[] { new DarkOpening { at = new Vector3(10f + door, 3f, -6f), wide = 0.9f, high = 1.7f } });

    static DarkBox Again(DarkBox box)
    {
        var to = new MemoryStream();
        using var w = new BinaryWriter(to);
        DarkBoxKept.Put(w, box);
        return DarkBoxKept.Take(new BinaryReader(new MemoryStream(to.ToArray())));
    }

    [Test]
    public void ABoxReadBackIsTheBoxThatWasWritten()
    {
        var box = Home().Lay();
        var read = Again(box);
        Assert.AreEqual((box.low, box.size, box.across, box.up, box.deep), (read.low, read.size, read.across, read.up, read.deep));
        CollectionAssert.AreEqual(box.Indoors, read.Indoors);
        for (int i = 0; i < box.Count; i++)
        {
            Assert.AreEqual(box.light[i].a, read.light[i].a, 2);
            Assert.AreEqual(box.way[i].a, read.way[i].a);
        }
    }

    [Test]
    public void ABoxInTheOpenRockHasNoWallsInItsFile()
    {
        var place = Home().place;
        var box = new DarkBox(new Vector3(7f, 2f, -7f), new Vector3(13f, 4f, -1f), 0.6f, 4000, new LaidLight(place));
        Assert.IsNull(Again(box).Indoors);
    }

    [Test]
    public void WhatIsMovedIsFoundByTheMark()
    {
        var mark = DarkBoxKept.Mark(Home().place);
        Assert.AreEqual(0f, DarkBoxKept.Off(mark, DarkBoxKept.Mark(Home().place)));
        Assert.Greater(DarkBoxKept.Off(mark, DarkBoxKept.Mark(Home(1.2f).place)), DarkBoxKept.SameMark, "its door");
        Assert.Greater(DarkBoxKept.Off(mark, DarkBoxKept.Mark(Home(1f, 2.5f).place)), DarkBoxKept.SameMark, "its roof");
        var lit = Home().place;
        lit.lamps = new[] { new LaidLamp { at = new Vector3(10f, 3f, -4f), colour = Vector3.one * 0.3f, group = 1 } };
        Assert.Greater(DarkBoxKept.Off(mark, DarkBoxKept.Mark(lit)), DarkBoxKept.SameMark, "a lamp more");
        var before = DarkBoxKept.Mark(lit);
        lit.lamps[0].at.x += 0.4f;
        Assert.Greater(DarkBoxKept.Off(before, DarkBoxKept.Mark(lit)), DarkBoxKept.SameMark, "a lamp moved");
    }
}
