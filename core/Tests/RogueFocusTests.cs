// Where a rogue wave stands up (X23, RogueWave.Focus): at the aim within the rules' reach, otherwise at the reach along the line from the caster to the aim, said to fall short; the same cast gives the same wave.
using System;
using System.IO;
using NUnit.Framework;

public class RogueFocusTests
{
    static StrikeRules Rules() => StrikeRules.FromJson(File.ReadAllText(Path.Combine(ChemistryTests.RulesFolder(), StrikeRules.FileName)));

    [Test]
    public void ItStandsAtTheAimWithinTheReachAndAtTheReachBeyondIt()
    {
        var r = Rules();
        var near = RogueWave.Focus(new MeteorCast(10, 20, 110, 120, 0), r);
        Assert.That(near, Is.EqualTo((110.0, 120.0, false)));
        double reach = r.RogueReach;
        var edge = RogueWave.Focus(new MeteorCast(10, 20, 10 + reach * 0.6, 20 + reach * 0.8, 0), r);
        Assert.That(edge.isShort, Is.False, "just at the reach");
        var far = RogueWave.Focus(new MeteorCast(10, 20, 10 + 3000 * 0.6, 20 - 3000 * 0.8, 0), r);
        Assert.That(far.isShort, Is.True);
        Assert.That(far.x, Is.EqualTo(10 + reach * 0.6).Within(1e-9));
        Assert.That(far.z, Is.EqualTo(20 - reach * 0.8).Within(1e-9));
        var w = RogueWave.Of(new MeteorCast(10, 20, 10 + 3000 * 0.6, 20 - 3000 * 0.8, 60), r, 6);
        Assert.That((w.X, w.Z), Is.EqualTo((far.x, far.z)));
    }
}
