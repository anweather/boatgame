using System.Collections.Generic;
using NUnit.Framework;

// The light clouds: who has them (the menu's detail, then the card, #1647), and every pixel of a four by four block traced once in sixteen frames, no frame beside the one before it.
public class CloudsLightTests
{
    const string Mac = "Apple M2 Pro", Strong = "NVIDIA GeForce RTX 3070";

    static (bool on, bool watched) Chosen(int detail, bool given = false, bool kept = false, string card = Strong, bool asked = false)
    {
        var was = (CloudsLight.Asked, CloudsLight.Chosen, CloudsLight.FullByCard);
        try
        {
            CloudsLight.Asked = asked;
            CloudsLight.Choose(detail, given, kept, card == Mac ? "Apple" : "NVIDIA", card, 8000);
            return (CloudsLight.On, CloudsLight.FullByCard);
        }
        finally
        {
            (CloudsLight.Asked, CloudsLight.Chosen, CloudsLight.FullByCard) = was;
        }
    }

    [Test]
    public void AtTheMenusMiddleTheCardDecidesAndAFullOneIsWatched()
    {
        Assert.That(Chosen(1), Is.EqualTo((false, true)));
        Assert.That(Chosen(1, card: Mac), Is.EqualTo((true, false)));
        Assert.That(Chosen(1, kept: true), Is.EqualTo((true, false)), "a machine that was too slow once keeps the light ones");
    }

    [Test]
    public void TheMenuOverrulesTheCardAndTheNet()
    {
        foreach (string card in new[] { Mac, Strong })
        {
            Assert.That(Chosen(0, card: card), Is.EqualTo((true, false)), card);
            Assert.That(Chosen(2, card: card), Is.EqualTo((false, false)), card);
            Assert.That(Chosen(2, kept: true, card: card), Is.EqualTo((false, false)), card);
        }
    }

    [Test]
    public void ADetailGivenIsDrawnTheSameOnEveryMachineAndTheSwitchTurnsThemOnAnywhere()
    {
        Assert.That(Chosen(1, given: true, card: Mac), Is.EqualTo((false, false)));
        Assert.That(Chosen(1, given: true, kept: true), Is.EqualTo((false, false)));
        Assert.That(Chosen(2, asked: true).on, Is.True);
    }

    [Test]
    public void EveryPixelIsTracedOnceInSixteenFramesAndNeverBesideTheLast()
    {
        var seen = new HashSet<(int, int)>();
        for (int f = 0; f < 16; f++)
        {
            var (x, y) = CloudsLight.Turn(f + 1600);
            var (bx, by) = CloudsLight.Turn(f + 1599);
            Assert.That(x, Is.InRange(0, CloudsLight.Sparse - 1));
            Assert.That(y, Is.InRange(0, CloudsLight.Sparse - 1));
            Assert.That(seen.Add((x, y)), Is.True, $"frame {f} traces a pixel again");
            Assert.That(System.Math.Abs(x - bx) + System.Math.Abs(y - by), Is.GreaterThan(1), $"frame {f} is beside the one before");
        }
    }

    [Test]
    public void TheReflectedSkyStopsWhereTheLightCloudsStop()
    {
        var was = (CloudsLight.Asked, CloudsLight.Chosen);
        try
        {
            (CloudsLight.Asked, CloudsLight.Chosen) = (false, false);
            Assert.That(CloudsLight.ReflectedStepsMost(0.35f), Is.Zero, "the full clouds are marched to their end in the reflection too");
            CloudsLight.Chosen = true;
            Assert.That(CloudsLight.ReflectedStepsMost(0.35f), Is.EqualTo(CloudsLight.StepsMost / 2f).Within(1e-3f), "steps twice as long, half as many");
            Assert.That(CloudsLight.ReflectedStepsMost(CloudsLight.StepScale), Is.EqualTo(CloudsLight.StepsMost).Within(1e-3f));
        }
        finally
        {
            (CloudsLight.Asked, CloudsLight.Chosen) = was;
        }
    }

    [Test]
    public void SeveralPlacesAreAskedForAtOnceOnlyUnderTheCloudsWithEveryLookDrawn()
    {
        const float unsaid = CloudsLight.ForTheLight;
        Assert.That(CloudsLight.TogetherFor, Is.EqualTo(unsaid));
        Assert.That(CloudsLight.Together(unsaid, true, SkyLooks.All, 1f, 2f, 900f), Is.True);
        Assert.That(CloudsLight.Together(unsaid, false, SkyLooks.All, 1f, 2f, 900f), Is.False, "the full clouds keep their march until asked");
        Assert.That(CloudsLight.Together(unsaid, true, SkyLooks.Mixed, 1f, 2f, 900f), Is.False);
        Assert.That(CloudsLight.Together(unsaid, true, SkyLooks.All, 1f, 900f, 900f), Is.False);
        Assert.That(CloudsLight.Together(unsaid, true, SkyLooks.All, 2f, 2f, 900f), Is.False, "their shader is compiled for the fluff at its whole and no more");
        Assert.That(CloudsLight.Together(CloudsLight.ForNone, true, SkyLooks.All, 1f, 2f, 900f), Is.False);
        Assert.That(CloudsLight.Together(CloudsLight.ForBoth, false, SkyLooks.All, 1f, 2f, 900f), Is.True);
    }

    [Test]
    public void TheLongerStepsAreTheNewMarchsAloneAndTheSwitchPutsTheShorterOnesBack()
    {
        Assert.That(CloudsLight.StepsAsked, Is.EqualTo(CloudsLight.Few.most));
        Assert.That(CloudsLight.Taken(CloudsLight.Few.most, true, true), Is.EqualTo(CloudsLight.Few));
        Assert.That(CloudsLight.Taken(CloudsLight.Few.most, true, false), Is.EqualTo(CloudsLight.Many), "a step at a time is as it was");
        Assert.That(CloudsLight.Taken(CloudsLight.Few.most, false, true), Is.EqualTo(CloudsLight.Full));
        Assert.That(CloudsLight.Taken(CloudsLight.Many.most, true, true), Is.EqualTo(CloudsLight.Many));
    }
}
