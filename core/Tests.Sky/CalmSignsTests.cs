// A calm's signs are each one the game draws (B438): the weather ahead says them as signs a crew can read, so each must be a thing the world shows. The wind easing is drawn (the sails, the pennant, the sea's small waves and foam die with it); the clouds standing still was said and never drawn (the clouds drift as one field over the whole sky), so it is out until the sky draws it, and a sign about anything else needs its drawing named here first.
using System.Linq;
using NUnit.Framework;

public class CalmSignsTests
{
    static readonly string[] Drawn = { "the wind eases", "the wind eases again" };

    [Test]
    public void EverySignOfACalmIsOneTheGameDraws()
    {
        var names = Calm.Weather.Signs.Select(s => s.name).ToArray();
        Assert.That(names, Is.EqualTo(Drawn));
        Assert.That(names, Has.None.Contains("cloud"), "the clouds do not stop over a calm: nothing draws it");
    }

    [Test]
    public void TheSignsStillComeInOrderFromTheWholeLead()
    {
        var signs = Calm.Weather.Signs;
        Assert.That(signs[0].lead, Is.EqualTo(1f));
        Assert.That(signs[1].lead, Is.LessThan(signs[0].lead));
        Assert.That(signs[1].at, Is.GreaterThan(signs[0].at));
    }
}
