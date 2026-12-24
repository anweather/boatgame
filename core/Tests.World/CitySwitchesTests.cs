using System;
using System.Linq;
using NUnit.Framework;

// One switch turns on all that is a great city's own, and none of it without the switch (CitySwitches).
public class CitySwitchesTests
{
    static string Line(string typed) => string.Join(" ", CitySwitches.Given(typed.Split(' ')));

    [Test]
    public void EachCityIsOneSwitchForAllOfItsOwn()
    {
        Assert.AreEqual("Boat.exe -town peak-hanging -town-start -hold-the-rope in-the-city -new-game", Line("Boat.exe -city-above-the-clouds -new-game"));
        Assert.AreEqual("Boat.exe -hollow -hollow-ways in-the-city -the-chair in-the-city -sleeping-hill -new-game", Line("Boat.exe -city-in-the-cave -new-game"));
        Assert.AreEqual("Boat.exe -the-deep -the-deep-start -the-third-note in-the-city -new-game", Line("Boat.exe -city-under-the-sea -new-game"));
    }

    [Test]
    public void WithoutASwitchTheLineIsTheVeryOneTyped()
    {
        var typed = new[] { "Boat.exe", "-aboard", "-town", "fjord-town" };
        Assert.AreSame(typed, CitySwitches.Given(typed));
    }

    [Test]
    public void APartIsLeftOutByItsNameAndATypedOneKeepsItsOwnBeginning()
    {
        Assert.AreEqual("Boat.exe -hollow -hollow-ways in-the-city -sleeping-hill -not the-chair", Line("Boat.exe -city-in-the-cave -not the-chair"));
        Assert.AreEqual("Boat.exe -hollow -the-chair in-the-city -sleeping-hill -hollow-ways river", Line("Boat.exe -city-in-the-cave -hollow-ways river"));
    }

    [Test]
    public void TheFirstCityTypedIsTheOneAndStandsAlone()
    {
        Assert.AreEqual("Boat.exe -the-deep -the-deep-start -the-third-note in-the-city -aboard", Line("Boat.exe -city-under-the-sea -aboard -city-in-the-cave"));
    }

    [Test]
    public void EveryWordOfACityIsASwitchOfTheGameAndNoneOfThemIsOnByItself()
    {
        foreach (var (flag, words) in CitySwitches.All)
            foreach (string w in words.Where(w => w[0] == '-').Append(flag))
            {
                Assert.IsTrue(CommandLine.Switches.Any(s => s.name == w), w);
                Assert.IsFalse(AllNew.Parts.Any(p => p.flag == w), $"{w} is on for everybody");
            }
    }
}
