// The shaders' texts kept with a build for the Mac's driver (DriverTexts): what is written is read back the same, a text's own last zero among it, the chapters come in order with the longest text first, and the driver's own words for a function's numbers are read, or the function is left out.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

public class DriverTextsTests
{
    const string Vertex = "<MTLFunctionConstantValuesInternal: 0x1> { \"index constants\" = ( \"index: 4; type: MTLDataTypeBool; value: (1)\" ); }";
    const string Fragment = "\"index: 0; type: MTLDataTypeUInt; value: (1985229328)\", \"index: 2; type: MTLDataTypeBool; value: (1)\"";

    static DriverText Text(int chapter, params byte[] text) => new() { chapter = chapter, text = text };

    [Test]
    public void WhatIsWrittenIsReadBack()
    {
        var all = new DriverTexts { invariant = true };
        all.chapters.AddRange(new[] { "01-home", "02-walk" });
        all.macros.Add(new KeyValuePair<string, int>("MSL_HULL_SHADER", 0));
        var t = Text(1, 65, 66, 0);
        t.Asked(DriverFunction.Told("main", Fragment));
        t.Asked(DriverFunction.Told("main", Fragment));
        t.Asked(DriverFunction.Told("main", Vertex));
        all.texts.AddRange(new[] { t, Text(0, 1), Text(0, 1, 2, 3) });
        all.InOrder();
        string file = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            all.Save(file);
            var read = DriverTexts.Load(file);
            Assert.That(read.invariant, Is.True);
            Assert.That(read.chapters, Is.EqualTo(all.chapters));
            Assert.That(read.macros, Is.EqualTo(all.macros));
            Assert.That(read.texts.Select(x => x.text), Is.EqualTo(new[] { new byte[] { 1, 2, 3 }, new byte[] { 1 }, new byte[] { 65, 66, 0 } }));
            Assert.That(read.LeftByChapter(), Is.EqualTo(new[] { 2, 1 }));
            Assert.That(read.texts[2].functions.Select(f => f.set.Count), Is.EqualTo(new[] { 2, 1 }), "the same asked twice is kept once");
            Assert.That(read.texts[2].functions[0].set, Is.EqualTo(new[] { (0, DriverFunction.UInt, 1985229328u), (2, DriverFunction.Bool, 1u) }));
        }
        finally { File.Delete(file); }
    }

    [Test]
    public void AFileOfAnotherKindIsRefused()
    {
        string file = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        try
        {
            File.WriteAllText(file, "nothing of the kind");
            Assert.That(() => DriverTexts.Load(file), Throws.InstanceOf<IOException>().Or.InstanceOf<InvalidDataException>());
        }
        finally { File.Delete(file); }
    }

    [Test]
    public void AFunctionWithNumbersOfAnotherKindIsLeftOut()
    {
        Assert.That(DriverFunction.Told("main", "\"index: 1; type: MTLDataTypeFloat; value: (0.5)\""), Is.Null);
        Assert.That(DriverFunction.Told("main", "").set, Is.Empty);
    }
}
