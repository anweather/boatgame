// The melt rule (W10, D57): the study's worked examples read back (section 4): a face's wear a game day and a metre block's life on deck and in the sea from the wall to the sand coast, the run south with a ship's stack bare, below deck, in straw and in sawdust, the meltwater in the bilge, a bergy bit pushed south, nothing melting at the wall's face; and the rule's own shape: life by size, weight by surface, packing dividing it, steps adding up to one sum.
using NUnit.Framework;
using UnityEngine;

public class IceMeltTests
{
    const float Speed = 20000f / 3600f;

    static Vector2 FromWall(float km) => new Vector2(World.HomeCentre.x, Warmth.WallLine - km * 1000f);

    static float DayMix(Vector2 at, bool inWater = false, IceMelt.Packing packing = IceMelt.Packing.Bare)
    {
        double sum = 0.0;
        const int Samples = 2400;
        for (int i = 0; i < Samples; i++)
            sum += IceMelt.FaceWearAt(at, 24f * i / Samples, inWater, packing);
        return (float)(sum / Samples);
    }

    static IceBody Sail(IceBody body, float fromKm, float toKm, float startHour, out float wornAt)
    {
        wornAt = float.NaN;
        double played = 0.0, km = fromKm;
        while (km < toKm && !body.Gone)
        {
            float hour = Mathf.Repeat(startHour + (float)(24.0 * played / GameDay.Seconds), 24f);
            body = IceMelt.Step(body, FromWall((float)km), hour, 1.0 / GameDay.Seconds);
            played += 1.0;
            km += Speed / 1000.0;
            if (body.Gone) wornAt = (float)km;
        }
        return body;
    }

    static float Share(IceBody after, IceBody before) => after.Mass / before.Mass;

    static IceBody Stack(IceMelt.Packing packing) => new IceBody(new Vector3(4f, 2f, 4f), packing);

    [TestCase(0f, 0f)]
    [TestCase(12f, 0.015f)]
    [TestCase(30f, 0.087f)]
    [TestCase(-1f, 0.17f)]
    [TestCase(120f, 0.20f)]
    public void AFaceWearsAsTheTableSays(float km, float wear)
    {
        var at = km < 0f ? World.HomeCentre : FromWall(km);
        Assert.That(DayMix(at), Is.EqualTo(wear).Within(wear * 0.06f + 1e-6f));
    }

    [TestCase(0f, double.PositiveInfinity, double.PositiveInfinity)]
    [TestCase(12f, 33.0, double.PositiveInfinity)]
    [TestCase(30f, 6.0, 12.0)]
    [TestCase(-1f, 3.0, 4.5)]
    [TestCase(120f, 2.5, 4.0)]
    public void AMetreBlockLastsAsTheTableSays(float km, double gameDays, double minutesInSea)
    {
        var at = km < 0f ? World.HomeCentre : FromWall(km);
        var onDeck = IceBody.Block(1f);
        var inSea = IceBody.Block(1f, afloat: true);
        double life = onDeck.Life(DayMix(at)), sea = inSea.Life(DayMix(at, true)) * GameDay.Minutes;
        if (double.IsPositiveInfinity(gameDays)) Assert.That(double.IsPositiveInfinity(life));
        else Assert.That(life, Is.EqualTo(gameDays).Within(gameDays * 0.08));
        if (double.IsPositiveInfinity(minutesInSea)) Assert.That(double.IsPositiveInfinity(sea));
        else Assert.That(sea, Is.EqualTo(minutesInSea).Within(minutesInSea * 0.06));
    }

    [Test]
    public void AtHomeABareMetreBlockLastsAboutAnHourOfPlay()
    {
        double minutes = IceBody.Block(1f).Life(DayMix(World.HomeCentre)) * GameDay.Minutes;
        Assert.That(minutes, Is.InRange(55.0, 65.0));
    }

    [TestCase(0f)]
    [TestCase(6f)]
    [TestCase(12f)]
    [TestCase(18f)]
    public void TheRunFromTheWallToHome(float startHour)
    {
        float home = Warmth.HomeFromWall;
        Sail(IceBody.Block(1f), 0f, home, startHour, out float gone);
        Assert.That(home - gone, Is.InRange(5f, 15f), "a bare block on deck melts away about 10 km short of home");
        var bare = Stack(IceMelt.Packing.Bare);
        var face = Sail(new IceBody(new Vector3(10f, 10f, 10f)), 0f, home, startHour, out _);
        Assert.That((10f - face.Size.x) * 0.5f, Is.EqualTo(0.66f).Within(0.06f), "a face wears about 66 cm");
        Assert.That(bare.Mass, Is.EqualTo(29000f).Within(500f));
        Assert.That(Share(Sail(bare, 0f, home, startHour, out _), bare), Is.EqualTo(0.30f).Within(0.04f));
        Assert.That(Share(Sail(Stack(IceMelt.Packing.BelowDeck), 0f, home, startHour, out _), bare), Is.EqualTo(0.77f).Within(0.02f));
        Assert.That(Share(Sail(Stack(IceMelt.Packing.Straw), 0f, home, startHour, out _), bare), Is.EqualTo(0.93f).Within(0.01f));
        Assert.That(Share(Sail(Stack(IceMelt.Packing.Sawdust), 0f, home, startHour, out _), bare), Is.EqualTo(0.98f).Within(0.01f));
    }

    [TestCase(0f)]
    [TestCase(12f)]
    public void OnToTheSandCoastOnlyPackedIceArrivesWell(float startHour)
    {
        var bare = Stack(IceMelt.Packing.Bare);
        Assert.That(Sail(bare, 0f, 120f, startHour, out _).Gone);
        Assert.That(Share(Sail(Stack(IceMelt.Packing.BelowDeck), 0f, 120f, startHour, out _), bare), Is.EqualTo(0.33f).Within(0.04f));
        Assert.That(Share(Sail(Stack(IceMelt.Packing.Straw), 0f, 120f, startHour, out _), bare), Is.EqualTo(0.77f).Within(0.02f));
        Assert.That(Share(Sail(Stack(IceMelt.Packing.Sawdust), 0f, 120f, startHour, out _), bare), Is.EqualTo(0.91f).Within(0.01f));
    }

    [Test]
    public void BelowDeckTheMeltRunsToTheBilgeABucketEverySixSeconds()
    {
        var stack = Sail(Stack(IceMelt.Packing.BelowDeck), 0f, Warmth.HomeFromWall, 0f, out _);
        float litres = stack.MeltwaterPerSecond(DayMix(World.HomeCentre, false, IceMelt.Packing.BelowDeck));
        Assert.That(litres, Is.InRange(1.2f, 1.6f));
    }

    [Test]
    public void ABergyBitPushedSouthLastsAboutSixGameDays()
    {
        var bit = IceBody.Block(10f, afloat: true);
        Assert.That(bit.Life(DayMix(FromWall(30f), true)), Is.EqualTo(6.0).Within(0.3));
        Assert.That(double.IsPositiveInfinity(bit.Life(DayMix(FromWall(5f), true))), "in the cold water by the wall it keeps its size");
    }

    [Test]
    public void AtTheWallsFaceNothingMelts()
    {
        var face = FromWall(0f);
        for (float h = 0f; h < 24f; h += 0.25f)
        {
            Assert.That(IceMelt.FaceWearAt(face, h, false, IceMelt.Packing.Bare), Is.Zero);
            Assert.That(IceMelt.FaceWearAt(face, h, true, IceMelt.Packing.Bare), Is.Zero);
        }
    }

    [Test]
    public void ItLastsBySizeAndLosesHalfItsWeightInTheFirstFifthOfItsLife()
    {
        float wear = DayMix(World.HomeCentre);
        var one = IceBody.Block(1f);
        var two = IceBody.Block(2f);
        Assert.That(two.Life(wear), Is.EqualTo(2.0 * one.Life(wear)).Within(1e-6));
        Assert.That(two.Mass, Is.EqualTo(8f * one.Mass).Within(1e-3f));
        double life = one.Life(wear);
        for (int i = 1; i < 10; i++)
        {
            double t = life * i / 10.0;
            double expected = System.Math.Pow(1.0 - t / life, 3.0);
            Assert.That(Share(IceBody.Block(1f, afloat: true).After(wear, t), one), Is.EqualTo(expected).Within(1e-4));
        }
        var fifth = IceBody.Block(1f, afloat: true).After(wear, life * 0.2);
        Assert.That(Share(fifth, one), Is.EqualTo(0.512f).Within(1e-4f));
        Assert.That(IceBody.Block(1f, afloat: true).After(wear, life * 1.0001).Gone);
    }

    [Test]
    public void PackingDividesTheMelt()
    {
        float bare = IceMelt.FaceWearAt(World.HomeCentre, 14f, false, IceMelt.Packing.Bare);
        Assert.That(IceMelt.FaceWearAt(World.HomeCentre, 14f, false, IceMelt.Packing.Covered), Is.EqualTo(bare / 3f).Within(1e-7f));
        Assert.That(IceMelt.FaceWearAt(World.HomeCentre, 14f, false, IceMelt.Packing.BelowDeck), Is.EqualTo(bare / 4f).Within(1e-7f));
        Assert.That(IceMelt.FaceWearAt(World.HomeCentre, 14f, false, IceMelt.Packing.Straw), Is.EqualTo(bare / 15f).Within(1e-7f));
        Assert.That(IceMelt.FaceWearAt(World.HomeCentre, 14f, false, IceMelt.Packing.Sawdust), Is.EqualTo(bare / 40f).Within(1e-7f));
    }

    [Test]
    public void TheSeaMeltsFifteenTimesTheAirAndTheSunOnlyUnderAClearSky()
    {
        Assert.That(IceMelt.Watts(0f, 1f, true, 0f), Is.EqualTo(15f * IceMelt.Watts(1f, 0f, false, 0f)));
        Assert.That(IceMelt.MetresPerWatt * 100f, Is.EqualTo(0.0282f).Within(1e-4f));
        float clear = IceMelt.Sun(World.HomeCentre.y), cloudy = IceMelt.Sun(World.HomeCentre.y, 1f);
        Assert.That(clear, Is.EqualTo(100f * Mathf.Sin(75f * Mathf.Deg2Rad)).Within(1e-3f));
        Assert.That(cloudy, Is.Zero);
        Assert.That(IceMelt.Sun(World.HomeCentre.y, shaded: true), Is.Zero);
        Assert.That(IceMelt.Watts(-2f, 0f, false, clear), Is.Zero, "below freezing the sun melts nothing");
        Assert.That(IceMelt.FaceWearAt(World.HomeCentre, 14f, false, IceMelt.Packing.Bare),
            Is.GreaterThan(IceMelt.FaceWearAt(World.HomeCentre, 14f, false, IceMelt.Packing.Bare, cloud: 1f)));
    }

    [Test]
    public void SmallStepsAddUpToOneSum()
    {
        float wear = DayMix(World.HomeCentre);
        var stepped = Stack(IceMelt.Packing.BelowDeck);
        for (int i = 0; i < 1440; i++) stepped = stepped.After(wear, 1.0 / 1440.0);
        var once = Stack(IceMelt.Packing.BelowDeck).After(wear, 1.0);
        Assert.That(stepped.Size.x, Is.EqualTo(once.Size.x).Within(1e-4f));
        Assert.That(stepped.Size.y, Is.EqualTo(once.Size.y).Within(1e-4f));
        var start = Stack(IceMelt.Packing.BelowDeck);
        Assert.That(start.MeltwaterLitres(once), Is.EqualTo(start.Mass - once.Mass).Within(1e-3f));
    }

    [Test]
    public void LyingOnADeckItsBottomIsKept()
    {
        var lying = IceBody.Block(1f).Worn(0.1f);
        var afloat = IceBody.Block(1f, afloat: true).Worn(0.1f);
        Assert.That(lying.Size, Is.EqualTo(new Vector3(0.8f, 0.9f, 0.8f)));
        Assert.That(afloat.Size, Is.EqualTo(new Vector3(0.8f, 0.8f, 0.8f)));
        Assert.That(IceBody.Block(1f).Surface, Is.EqualTo(5f));
        Assert.That(IceBody.Block(1f, afloat: true).Surface, Is.EqualTo(6f));
        Assert.That(IceBody.Block(1f).Worn(0.6f).Gone);
        Assert.That(IceBody.Block(1f).Worn(0.6f).Mass, Is.Zero);
    }
}
