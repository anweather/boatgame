using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using NUnit.Framework;

// What the clouds carry with them never jumps: their drift goes round at the map's width (Sky.MapSize, once in some hours), so whatever is read by the drift is of a size that goes into it a whole number of times, and what is read by twice the drift, into twice as much.
public class DriftWrapsTests
{
    static string Shader(string name, [CallerFilePath] string here = "") => File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts/Sky/Shaders", name));

    [TestCase("VeilsTorn.hlsl", 1, "RagsWide RagsFine")]
    [TestCase("VeilsTorn.hlsl", 1, "SheetsBroad SheetsFine")]
    [TestCase("StormWayOut.hlsl", 2, "StormVeilWide StormVeilFine StormVeilLong StormVeilThin")]
    [TestCase("StormRain.hlsl", 1, "RainFraysWide RainStrandsWide")]
    [TestCase("StormBody.hlsl", 1, "BaseRagsWide ScrapsWide ShelfRollsWide")]
    [TestCase("SkyCommon.hlsl", 1, "RainRaggedWide")]
    public void ASizeReadByTheDriftGoesIntoItWhole(string file, int drifts, string sizes)
    {
        string text = Shader(file);
        foreach (string size in sizes.Split(' '))
        {
            var said = Regex.Match(text, $@"\b{size} = ([0-9.]+)");
            Assert.IsTrue(said.Success, $"{file} has {size}");
            double metres = double.Parse(said.Groups[1].Value, CultureInfo.InvariantCulture), times = drifts * Sky.MapSize / metres;
            Assert.That(times, Is.EqualTo(System.Math.Round(times)).Within(1e-6), $"{size}, {metres} m, goes {times} times into the drift: it jumps as the drift goes round");
        }
    }
}
