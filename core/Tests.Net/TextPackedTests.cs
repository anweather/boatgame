// The crew's long texts as they go to a friend (TextPacked): what is opened is what was packed, letter for letter, and a text no call of the network would carry as letters goes well under its most.
using System.Text;
using NUnit.Framework;

public class TextPackedTests
{
    [TestCase("")]
    [TestCase("asks 4\nday 3\npurse 'anna 12\n")]
    [TestCase("name 5 'Mawas of the \u00e6lder \u2603 stones'\n")]
    public void WhatIsOpenedIsWhatWasPacked(string text) => Assert.AreEqual(text, TextPacked.Open(TextPacked.Pack(text)));

    [Test]
    public void NothingToldIsAnEmptyText()
    {
        Assert.AreEqual("", TextPacked.Open(null));
        Assert.AreEqual("", TextPacked.Open(new byte[0]));
        Assert.AreEqual("", TextPacked.Open(TextPacked.Pack(null)));
    }

    [Test]
    public void ATextFourTimesWhatACallCarriesStillGoes()
    {
        var sea = new StringBuilder();
        for (int row = 0; sea.Length * 2 < 4 * TextPacked.CarriedAtMost; row++) sea.Append("sea ").Append(row).Append(':').Append(row * 37 % 911).Append('~').Append(row * 37 % 911 + 12).Append('\n');
        var packed = TextPacked.Pack(sea.ToString());
        Assert.Less(packed.Length, TextPacked.CarriedAtMost);
        Assert.AreEqual(sea.ToString(), TextPacked.Open(packed));
    }
}
