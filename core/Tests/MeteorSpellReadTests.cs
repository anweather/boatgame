// The meteor's own numbers read from the chemistry rules' text (MeteorSpell): only the spell's own top-level numbers, never a nested one, whichever comes first and whatever braces stand inside its strings; a number missing, a spell not there or a fall naming no spell is a fault.
using System;
using NUnit.Framework;

public class MeteorSpellReadTests
{
    const string Sim = "{ \"ticksPerSecond\": 6, \"meteors\": { \"fallTicks\": 11, \"spell\": \"meteor\" } }";

    [Test]
    public void OnlyTheSpellsOwnNumbersAreRead()
    {
        string spells = "[ { \"id\": \"spark\", \"radius\": 9, \"power\": 9, \"push\": 9 }, { \"id\": \"meteor\", \"note\": \"a {rock} [from] the sky\", \"crater\": { \"radius\": 2, \"power\": 1 }, \"rings\": [ { \"push\": 3 } ], \"radius\": 4, \"power\": 30, \"push\": 5 } ]";
        var s = MeteorSpell.FromRules(spells, Sim);
        Assert.That((s.Id, s.Radius, s.Power, s.Push, s.FallTicks, s.TicksPerSecond), Is.EqualTo(("meteor", 4, 30, 5, 11, 6)));
    }

    [Test]
    public void ANumberMissingOrASpellNotThereIsAFault()
    {
        Assert.Throws<FormatException>(() => MeteorSpell.FromRules("[ { \"id\": \"meteor\", \"crater\": { \"push\": 2 }, \"radius\": 4, \"power\": 30 } ]", Sim), "its push only nested");
        Assert.Throws<FormatException>(() => MeteorSpell.FromRules("[ { \"id\": \"spark\", \"radius\": 4, \"power\": 30, \"push\": 5 } ]", Sim));
        Assert.Throws<FormatException>(() => MeteorSpell.FromRules("[ { \"id\": \"meteor\", \"radius\": 4, \"power\": 30, \"push\": 5 } ]", "{ \"ticksPerSecond\": 6, \"meteors\": { \"fallTicks\": 11 } }"));
        Assert.Throws<FormatException>(() => MeteorSpell.FromRules("[ { \"id\": \"meteor\", \"radius\": 4, \"power\": 30, \"push\": 5 } ]", "{ \"meteors\": { \"fallTicks\": 11, \"spell\": \"meteor\" } }"));
    }
}
