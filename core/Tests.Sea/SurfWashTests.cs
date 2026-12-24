// The surf's wash count (B179): each wash up the beach has its own number, from the shared clock, so its ragged front is the same on every machine and no two in a row alike.
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

public class SurfWashTests
{
    [Test, Category("Smoke")]
    public void EachWashHasItsOwnNumberFromTheClock()
    {
        Assert.AreEqual(0.0, Surf.WashCount(0.0, 2.5));
        Assert.AreEqual(0.0, Surf.WashCount(2.49, 2.5));
        Assert.AreEqual(1.0, Surf.WashCount(2.5, 2.5));
        Assert.AreEqual(40.0, Surf.WashCount(100.1, 2.5));
    }

    [Test]
    public void TheCountWrapsSoAFloatHoldsItWhole()
    {
        double period = 3.125;
        double late = period * (Surf.WashesKept * 250.0 + 17.0) + 0.5;
        Assert.AreEqual(17.0, Surf.WashCount(late, period));
        for (double t = 0.0; t < 1e7; t += 12345.678)
        {
            double n = Surf.WashCount(t, period);
            Assert.That(n, Is.InRange(0.0, Surf.WashesKept - 1.0));
            Assert.AreEqual(n, (double)(float)n);
        }
    }

    [Test]
    public void TheWashEndsInNoStepTowardTheSeaAndTheShaderSaysTheSame()
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (!Directory.Exists(Path.Combine(folder, "unity/Assets"))) folder = Path.GetDirectoryName(folder);
        float Falls(string file) => float.Parse(Regex.Match(File.ReadAllText(Path.Combine(folder, "unity/Assets/Boat/Scripts/Sea", file)), @"SheetFalls = ([\d.]+)").Groups[1].Value, CultureInfo.InvariantCulture);
        Assert.AreEqual(Falls("Surf.cs"), Falls("Shaders/SeaWaves.hlsl"));
        Assert.Less(Falls("Surf.cs"), 0.4f, "a steeper end hides the water behind it from the beach, a dark line across the glow at night");
    }
}
