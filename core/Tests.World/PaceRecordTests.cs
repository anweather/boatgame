using System.Linq;
using NUnit.Framework;

// The world's pace as a save keeps it (PaceRecord, R16): each weather kind's setting read back by its name as a plain number, whatever the machine's culture, and the setting's own object found by its key however deep its braces.
public class PaceRecordTests
{
    [Test]
    public void EachNameAndNumberIsReadBack()
    {
        var pairs = PaceRecord.Pairs("{\"fog\": 0.25, \"storm\":-3, \"rain\" : 1.5e-3, \"wind\":12}").ToList();
        Assert.That(pairs.Select(p => p.name), Is.EqualTo(new[] { "fog", "storm", "rain", "wind" }));
        Assert.That(pairs[0].value, Is.EqualTo(0.25));
        Assert.That(pairs[1].value, Is.EqualTo(-3.0));
        Assert.That(pairs[2].value, Is.EqualTo(0.0015).Within(1e-12));
        Assert.That(pairs[3].value, Is.EqualTo(12.0));
    }

    [Test]
    public void AWordOrNothingIsNoNumber()
    {
        Assert.That(PaceRecord.Pairs("{\"name\": \"fog\", \"on\": true}"), Is.Empty);
        Assert.That(PaceRecord.Pairs(""), Is.Empty);
        Assert.That(PaceRecord.Pairs(null), Is.Empty);
        Assert.That(PaceRecord.NamedIn(null), Is.Empty);
    }

    [Test]
    public void TheNamedListKeepsTheOrderWritten()
    {
        var named = PaceRecord.NamedIn("{\"b\": 2, \"a\": 1}");
        Assert.That(named.Select(n => n.name), Is.EqualTo(new[] { "b", "a" }));
        Assert.That(named.Select(n => n.value), Is.EqualTo(new[] { 2f, 1f }));
    }

    [Test]
    public void TheKeysObjectIsFoundWholeWithItsInnerBraces()
    {
        string json = "{\"dayMinutes\": 20, \"weather\": {\"fog\": {\"in\": 3}, \"rain\": 1}, \"after\": {\"x\": 9}}";
        Assert.That(PaceRecord.Inside(json, "weather"), Is.EqualTo("{\"fog\": {\"in\": 3}, \"rain\": 1}"));
        Assert.That(PaceRecord.Inside(json, "after"), Is.EqualTo("{\"x\": 9}"));
    }

    [Test]
    public void AKeyNotThereOrNoObjectIsNothing()
    {
        Assert.That(PaceRecord.Inside("{\"a\": 1}", "weather"), Is.EqualTo(""));
        Assert.That(PaceRecord.Inside("{\"weather\": 1", "weather"), Is.EqualTo(""));
        Assert.That(PaceRecord.Inside("{\"weather\": {\"fog\": 1", "weather"), Is.EqualTo(""), "an object never closed");
    }
}
