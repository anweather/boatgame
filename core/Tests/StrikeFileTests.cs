// The strike's numbers file (StrikeRules, strikes.json): every number is the file's, so a number given twice, text past the file's end, a key it cannot read or a material's tearing share out of 0 to 1 is a fault; the counts (the lightning's ticks, the iceberg's pieces, growlers and most at once) are whole numbers, rounded.
using System;
using System.IO;
using NUnit.Framework;

public class StrikeFileTests
{
    static string Text() => File.ReadAllText(Path.Combine(ChemistryTests.RulesFolder(), StrikeRules.FileName));

    [Test]
    public void ANumberGivenTwiceIsAFault()
    {
        string text = Text();
        Assert.Throws<FormatException>(() => StrikeRules.FromJson(text.Replace("\"reach\": 120,", "\"reach\": 120, \"reach\": 130,")));
        Assert.Throws<FormatException>(() => StrikeRules.FromJson(text.Replace("\"plank\": 1,", "\"plank\": 1, \"plank\": 0.5,")));
    }

    [Test]
    public void TextPastTheEndOrAKeyItCannotReadIsAFault()
    {
        string text = Text();
        Assert.DoesNotThrow(() => StrikeRules.FromJson(text + "\n  \n"), "space after the end is fine");
        Assert.Throws<FormatException>(() => StrikeRules.FromJson(text + "{}"));
        Assert.Throws<FormatException>(() => StrikeRules.FromJson(text.Replace("\"reach\": 120,", "\"re\\\"ach\": 120,")));
        Assert.Throws<FormatException>(() => StrikeRules.FromJson(text.Substring(0, text.LastIndexOf('}'))), "not closed");
        Assert.Throws<FormatException>(() => StrikeRules.FromJson(text.Replace("\"reach\": 120,", "\"reach\": 1e999,")), "past every range");
    }

    [Test]
    public void AMaterialsTearingShareIsBetweenNothingAndAll()
    {
        string text = Text();
        Assert.Throws<FormatException>(() => StrikeRules.FromJson(text.Replace("\"plank\": 1,", "\"plank\": -0.1,")));
        Assert.Throws<FormatException>(() => StrikeRules.FromJson(text.Replace("\"plank\": 1,", "\"\": 1,")), "a material with no name");
        var none = StrikeRules.FromJson(text.Replace("\"plank\": 1,", "\"plank\": 0,"));
        Assert.That(none.TearRadiusOf("plank"), Is.EqualTo(0.0), "a share of nothing never tears");
        Assert.That(none.TearRadiusOf(null), Is.EqualTo(0.0));
    }

    [Test]
    public void TheCountsAreWholeNumbers()
    {
        string text = Text()
            .Replace("\"gatherTicks\": 18,", "\"gatherTicks\": 18.6,")
            .Replace("\"pieces\": 3,", "\"pieces\": 2.6,")
            .Replace("\"growlers\": 20,", "\"growlers\": 20.4,")
            .Replace("\"most\": 3 }", "\"most\": 2.6 }");
        var r = StrikeRules.FromJson(text);
        Assert.That((r.LightningGatherTicks, r.IcebergPieces, r.IcebergGrowlers, r.IcebergMost), Is.EqualTo((19.0, 3.0, 20.0, 3.0)));
    }
}
