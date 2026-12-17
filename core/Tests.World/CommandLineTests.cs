using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

// The command line's table (R43, World/CLAUDE.md): every switch named once, a dashed name, with the module that owns it, what holds when it is not given, and its experiment's issue only as an issue's mark.
public class CommandLineTests
{
    [Test]
    public void EachSwitchIsNamedOnce()
    {
        var twice = CommandLine.Switches.GroupBy(s => s.name).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        Assert.That(twice, Is.Empty, "a switch is one row");
    }

    [Test]
    public void EachSwitchIsADashedNameWithItsOwnerAndWhatHoldsWithoutIt()
    {
        foreach (var s in CommandLine.Switches)
        {
            Assert.That(s.name, Does.StartWith("-"), s.name);
            Assert.That(s.name.Length, Is.GreaterThan(1), s.name);
            Assert.That(s.owner, Is.Not.Empty, $"{s.name} has an owner");
            Assert.That(s.byDefault, Is.Not.Empty, $"{s.name} says what holds when it is not given");
        }
    }

    [Test]
    public void AnIssueIsAnIssuesNumberOrATasksMark()
    {
        foreach (var s in CommandLine.Switches.Where(s => s.issue.Length > 0))
            Assert.That(s.issue, Does.Match(@"^(#[0-9]+|[A-Z][0-9]+[a-z]?)$"), s.name);
    }

    [Test]
    public void TheWeatherSettingsAreOneRow()
    {
        var weather = CommandLine.Switches.Where(s => s.name.Contains("weather setting")).ToList();
        Assert.That(weather.Count, Is.EqualTo(1));
        Assert.That(weather[0].owner, Is.EqualTo("sky"));
    }

    [Test]
    public void ASwitchIsThereOnlyWhenGivenWhole()
    {
        var given = new HashSet<string>(CommandLine.Given);
        Assert.That(CommandLine.Has("-no-such-switch-in-any-run"), Is.False);
        foreach (var s in CommandLine.Switches)
            Assert.That(CommandLine.Has(s.name), Is.EqualTo(given.Contains(s.name)), s.name);
    }
}
