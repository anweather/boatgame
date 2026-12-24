using NUnit.Framework;
using UnityEngine;

// One's breath, the eye's getting used to it and the lamps' hours in the city under the sea (brief 361): a breath is long, ends, and says so before it does; the darker it is the more an eye takes, and it takes the water's blue for white by two thirds; the street's lamps tire, are fed one after another and burn all night.
public class DeepBreathTests
{
    static float Until(DeepBreath b, bool air, float stroke, bool hurry, System.Func<DeepBreath, bool> done)
    {
        float t = 0f;
        for (; t < 999f && !done(b); t += 1f / 30f) b.Step(1f / 30f, air, stroke, hurry);
        return t;
    }

    [Test]
    public void OneBreathIsLongEndsAndSaysSoBeforeItDoes()
    {
        var b = new DeepBreath();
        float half = Until(b, false, 1f, false, x => x.left < 0.6f);
        Assert.That(b.Sight, Is.GreaterThan(0.99f));
        Assert.That(b.Last, Is.EqualTo(0f));
        int many = b.Many;
        float wide = b.BubbleWide, rest = Until(b, false, 1f, false, x => x.left < 0.08f);
        Assert.That(b.Sight, Is.LessThan(0.7f));
        Assert.That(b.Last, Is.GreaterThan(0.9f));
        Assert.That(b.Many < many / 2f && b.BubbleWide < wide / 1.5f, Is.True);
        float whole = half + rest + Until(b, false, 1f, false, x => x.Gone);
        Assert.That(whole, Is.InRange(DeepBreath.Lasts, DeepBreath.Lasts * 1.5f));
        Assert.That(Until(new DeepBreath(), false, 0f, false, x => x.Gone), Is.GreaterThan(whole));
        Assert.That(Until(new DeepBreath(), false, 1f, true, x => x.Gone), Is.LessThan(whole));
        Assert.That(Until(b, true, 0f, false, x => x.left == 1f), Is.LessThan(6f));
    }

    [Test]
    public void AnEyeOpensInTheDarkAndTakesTheWatersBlueForWhiteByTwoThirds()
    {
        Vector3 sky = new(0.5f, 0.8f, 1f), sun = new(3.6f, 3.4f, 3.1f);
        Vector3 top = DeepEye.Here(8f, 0f, sky, sun, 1f, Vector3.zero, false), street = DeepEye.Here(45f, 0f, sky, sun, 0.5f, Vector3.zero, false);
        Assert.That(DeepEye.Opens(street, false), Is.GreaterThan(3f * DeepEye.Opens(top, false)));
        var white = DeepEye.Whites(street);
        Assert.That(white.x > white.y && white.y > white.z, Is.True);
        Assert.That(white.x, Is.LessThanOrEqualTo(1f / (1f - DeepEye.Used)));
        Assert.That(DeepEye.Followed(1f, 5f, 0.1f), Is.InRange(1.2f, 1.6f));
    }

    [Test]
    public void TheLampsTireAreFedOneAfterAnotherAndBurnAllNight()
    {
        Assert.That(DeepHours.Burns(DeepHours.OfTheClock(12f)).low, Is.EqualTo(1f));
        Assert.That(DeepHours.Burns(DeepHours.OfTheClock(18.4f)).low, Is.LessThan(0.3f));
        Assert.That(DeepHours.Burns(DeepHours.OfTheClock(23f)).to, Is.EqualTo(DeepHours.FedAll));
        float was = float.MaxValue;
        for (float h = DeepHours.Feeds; h <= DeepHours.Fed; h += 0.002f)
        {
            Assert.That(DeepHours.FeederAt(h), Is.LessThanOrEqualTo(was + 1e-4f));
            was = DeepHours.FeederAt(h);
        }
        Assert.That(was, Is.LessThan(-40f));
    }

    [Test]
    public void TheBellStopsAtAPullAndGoesTheOtherWayAtTheNext()
    {
        var r = new DeepRide();
        Assert.That(r.Step(1f).magnitude, Is.LessThan(0.2f));
        r.FromTheTop();
        float was = r.at.y;
        for (int i = 0; i < 300; i++)
        {
            r.Step(1f / 30f);
            Assert.That(r.at.y, Is.LessThan(was + 0.01f));
            was = r.at.y;
        }
        r.Pull();
        r.Step(1f);
        Assert.That(r.at.y, Is.EqualTo(was).Within(0.05f));
        r.Pull();
        for (int i = 0; i < 30 * 40; i++) r.Step(1f / 30f);
        Assert.That(r.along, Is.EqualTo(0f));
        r.Pull();
        Assert.That(r.goes, Is.EqualTo(1));
        Assert.That(DeepRide.WaterIn(DeepRide.Below), Is.GreaterThan(DeepRide.WaterIn(DeepRide.Above)));
    }

    static string Here([System.Runtime.CompilerServices.CallerFilePath] string file = "") => file;

    [Test]
    public void TheShadersAreToldTheNumbersOfTheWaterAsTheyAreSaid()
    {
        string said = System.IO.File.ReadAllText(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Here()), "../../unity/Assets/Boat/Scripts/City/Game/Shaders/DeepNumbers.hlsl"));
        foreach (var (name, value) in DeepWater.Told)
        {
            var m = System.Text.RegularExpressions.Regex.Match(said, $@"float Deep{name} = (-?[\d.]+);");
            Assert.That(m.Success, Is.True, name);
            Assert.That(float.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture), Is.EqualTo(value), name);
        }
    }
}
