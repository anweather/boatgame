// A painting of the kit kept as a finished picture (#1708, PaintingFile): read back as it was written, and not read when it is another's, of another size or cut short; and a grain painted once a stuff, its look's colour the
// material's, is the grain painted once a look (KitGrain.TonesOf).
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PaintingFileTests
{
    static KitPainting Small(string name = "small", int width = 8, int height = 4) => new(name, width, height, (u, v) => new Color(u, v, 0.5f, 1f));

    static byte[] Written(KitPainting p, byte[] picture)
    {
        var to = new MemoryStream();
        new PaintingFile(p.width, p.height, 10, picture.Length, new Color(0.1f, 0.2f, 0.3f, 1f)).Write(to, picture);
        return to.ToArray();
    }

    [Test]
    public void WhatIsWrittenIsReadBack()
    {
        var all = Written(Small(), new byte[] { 1, 2, 3, 4 });
        Assert.That(PaintingFile.Head(new MemoryStream(all), Small(), out var file), Is.True);
        Assert.That((file.width, file.height, file.format, file.bytes), Is.EqualTo((8, 4, 10, 4)));
        Assert.That(file.mean.g, Is.EqualTo(0.2f));
        Assert.That(all.Skip(PaintingFile.HeadBytes), Is.EqualTo(new byte[] { 1, 2, 3, 4 }));
        Assert.That(PaintingFile.NameOf(Small()), Is.EqualTo("small-8x4.paint"));
    }

    [Test]
    public void AnotherSizeAFileCutShortAndAStrangersAreNotRead()
    {
        var all = Written(Small(), new byte[16]);
        Assert.That(PaintingFile.Head(new MemoryStream(all), Small("small", 16, 4), out _), Is.False);
        Assert.That(PaintingFile.Head(new MemoryStream(all.Take(all.Length - 1).ToArray()), Small(), out _), Is.False);
        Assert.That(PaintingFile.Head(new MemoryStream(all.Take(10).ToArray()), Small(), out _), Is.False);
        Assert.That(PaintingFile.Head(new MemoryStream(Enumerable.Repeat((byte)7, 60).ToArray()), Small(), out _), Is.False);
    }

    [Test]
    public void EveryPaintingHasANameOfItsOwn()
    {
        var names = KitPaintings.All.Concat(KitGrain.Stuffs.Select(KitGrain.TonesOf)).Select(PaintingFile.NameOf).ToList();
        CollectionAssert.AllItemsAreUnique(names);
        Assert.That(names.Count, Is.InRange(80, 160), "each is made by the build tool and carried by the build");
        double most = KitPaintings.All.Concat(KitGrain.Stuffs.Select(KitGrain.TonesOf)).Sum(p => p.width * (double)p.height * 0.5 * 4.0 / 3.0) / 1048576.0;
        TestContext.Out?.WriteLine($"PAINTINGS {names.Count}, {most:0.0} MB as the graphics card takes them");
        Assert.That(most, Is.LessThan(80.0));
    }

    [Test]
    public void AGrainPaintedOnceAStuffIsTheGrainOfEachOfItsLooks([Values(CityLooks.OldPlank, CityLooks.WhiteBoard, CityLooks.HullOldTar, CityLooks.BoneIvory, CityLooks.Linen, CityLooks.OldThatch, CityLooks.Rubble)] string look)
    {
        var own = KitGrain.Of(look);
        var tones = KitGrain.TonesOf(KitGrain.StuffOf(look));
        Color wanted = own.Mean.linear, mean = tones.Mean.linear;
        float worst = 0f, sum = 0f;
        const int Dots = 40;
        for (int y = 0; y < Dots; y++)
            for (int x = 0; x < Dots; x++)
            {
                float u = (x + 0.5f) / Dots, v = (y + 0.5f) / Dots;
                Color a = own.At(u, v), t = tones.At(u, v).linear, b = new Color(t.r * wanted.r / mean.r, t.g * wanted.g / mean.g, t.b * wanted.b / mean.b, 1f).gamma;
                float off = Mathf.Max(Mathf.Abs(a.r - b.r), Mathf.Max(Mathf.Abs(a.g - b.g), Mathf.Abs(a.b - b.b)));
                worst = Mathf.Max(worst, off);
                sum += off;
            }
        TestContext.Out?.WriteLine($"{look}: {sum / (Dots * Dots) * 255f:0.0} of 255 apart in the middle, {worst * 255f:0.0} at most");
        Assert.That(sum / (Dots * Dots), Is.LessThan(0.012f));
        Assert.That(worst, Is.LessThan(0.06f));
    }
}
