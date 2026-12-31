// Who has the cliff city's own rock (CityRockSwitch, 662): the normal game of a player's build has it with no word typed, one word leaves it out, and the game the tests and the comparing tools begin has it only when asked.
using System.Linq;
using NUnit.Framework;

public class CityRockSwitchTests
{
    [Test]
    public void EverybodyHasItAndOneWordLeavesItOut()
    {
        Assert.That(CityRockSwitch.OnIn(AllNew.Started(new[] { "Boat" }, true, false)));
        Assert.That(CityRockSwitch.OnIn(AllNew.Started(new[] { "Boat" }, true, true)));
        Assert.That(CityRockSwitch.OnIn(AllNew.Started(new[] { "Boat", AllNew.Without, "city-rock" }, true, false)), Is.False);
        Assert.That(CityRockSwitch.OnIn(AllNew.Started(new[] { "Boat", AllNew.Nothing }, true, false)), Is.False);
        Assert.That(CityRockSwitch.OnIn(AllNew.Started(new[] { "Boat" }, false, false)), Is.False);
        Assert.That(CityRockSwitch.OnIn(null), Is.False);
    }

    [Test]
    public void TwoFriendsHaveItAlikeOrAreTold() => Assert.That(SameWorld.Same.Count(s => s.flag == CityRockSwitch.Asked), Is.EqualTo(1));
}
