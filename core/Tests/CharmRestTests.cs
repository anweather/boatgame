// A spent charm says it is spent and says when it is good again, and a wait is never the same as a refusal (the user, 24 December: "It took a minute for it to go ... more of a cooldown, it seems like").
using NUnit.Framework;

public class CharmRestTests
{
    const float At = 100f, Rests = 40f;

    static CharmRest Spent()
    {
        var rest = new CharmRest();
        rest.Cast(At, Rests);
        return rest;
    }

    [Test]
    public void ANewCharmIsLitAndGathers()
    {
        var rest = new CharmRest();
        Assert.That(rest.Lit(5f), Is.EqualTo(1f));
        Assert.That(rest.Size(5f), Is.EqualTo(1f));
        Assert.That(rest.GoodAgain(5f), Is.False);
        Assert.That(rest.Asked(5f, true), Is.EqualTo(CharmRest.Answer.Gathers));
    }

    [Test]
    public void ItGoesOutWithinHalfASecondOfTheCastAndStaysOutUntilItIsGood()
    {
        var rest = Spent();
        for (float t = 0.5f; t < Rests; t += 0.25f)
        {
            Assert.That(rest.Lit(At + t), Is.LessThan(0.2f));
            Assert.That(rest.Size(At + t), Is.LessThan(0.8f));
        }
        Assert.That(rest.Lit(At + Rests), Is.GreaterThan(1.5f), "a flash");
        Assert.That(rest.Lit(At + Rests + 1f), Is.EqualTo(1f));
    }

    [Test]
    public void ItSaysOnceThatItIsGoodAgain()
    {
        var rest = Spent();
        int said = 0;
        for (float t = 0f; t < Rests + 10f; t += 0.02f) if (rest.GoodAgain(At + t)) said++;
        Assert.That(said, Is.EqualTo(1));
    }

    [Test]
    public void AWaitAndARefusalAreNotTheSame()
    {
        var rest = Spent();
        Assert.That(rest.Asked(At + 10f, true), Is.EqualTo(CharmRest.Answer.Spent));
        Assert.That(rest.Lit(At + 10f + CharmRest.Flickers * 0.5f), Is.EqualTo(CharmRest.FlickerMost).Within(0.01f), "the stone flickers");
        Assert.That(rest.Lit(At + 11f), Is.LessThan(0.2f), "and is dark again");
        Assert.That(rest.Asked(At + Rests + 1f, false), Is.EqualTo(CharmRest.Answer.NotHere));
        Assert.That(rest.Asked(At + Rests + 1f, true), Is.EqualTo(CharmRest.Answer.Gathers));
    }
}
