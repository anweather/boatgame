// Ice as cargo, the plain rules (W24, D57): blocks join a stack that keeps their mass and melts as one body, exactly as the study's examples however short the steps; packing needs enough bales or sacks and a roof, takes room and slows the melt; carrying more bare or less packed is a real choice by how far the run is; and the signs follow the melt.
using NUnit.Framework;
using UnityEngine;

public class IceStackTests
{
    const float Speed = 20000f / 3600f;

    static readonly Vector3 Room = new Vector3(4f, 2f, 4f);

    static Vector2 FromWall(float km) => new Vector2(World.HomeCentre.x, Warmth.WallLine - km * 1000f);

    static IceStack Bay(bool below, Vector3? room = null) => new IceStack(new IceBay("bay", Vector3.zero, room ?? Room, below, below));

    static IceStack Filled(IceStack.Wrap wrap, bool below = true)
    {
        var s = Bay(below);
        float ice = s.Bay.Volume / (1f + IceStack.ShareOf(wrap)) * IceMelt.Density * 0.995f;
        Assert.That(s.Add(IceLump.OfMass(ice)));
        int needs = IceStack.Needs(wrap, ice);
        if (wrap != IceStack.Wrap.None) Assert.That(s.Pack(wrap, needs), Is.EqualTo(needs));
        return s;
    }

    static float Sailed(IceStack s, float toKm, double step = 60.0)
    {
        double played = 0.0, km = 0.0;
        while (km < toKm && !s.Empty)
        {
            s.Step(new IceWeather(FromWall((float)km), Mathf.Repeat((float)(24.0 * GameDay.Of(played)), 24f)), step);
            played += step;
            km += Speed * step / 1000.0;
        }
        return s.IceMass;
    }

    [Test]
    public void BlocksJoinOneStackAndNoIceIsMadeOrLost()
    {
        var s = Bay(true);
        for (int i = 0; i < 40; i++) Assert.That(s.Add(new IceLump(IceBody.Block(IceLump.HandSide))));
        Assert.That(s.IceMass, Is.EqualTo(40f * IceLump.HandMass).Within(0.05f));
        var size = s.Ice.Body.Size;
        Assert.That(size.x, Is.EqualTo(size.z).Within(1e-3f));
        Assert.That(size.y, Is.EqualTo(size.x * 0.5f).Within(1e-3f));
        var block = s.Take(IceLump.HandMass);
        Assert.That(block.Mass, Is.EqualTo(IceLump.HandMass).Within(0.01f));
        Assert.That(s.IceMass, Is.EqualTo(39f * IceLump.HandMass).Within(0.05f));
        var last = s.Take(1e6f);
        Assert.That(last.Mass, Is.EqualTo(39f * IceLump.HandMass).Within(0.05f));
        Assert.That(s.Empty);
        Assert.That(s.Take(10f), Is.Null);
    }

    [TestCase(4f, 2f, 4f)]
    [TestCase(1.2f, 0.5f, 1f)]
    [TestCase(0.48f, 0.336f, 1.21f)]
    [TestCase(3.2f, 1.6f, 1.5f)]
    public void AStackKeepsToItsBayAndAFullBayTakesNoMore(float x, float y, float z)
    {
        var s = Bay(false, new Vector3(x, y, z));
        int blocks = 0;
        while (s.Add(new IceLump(IceBody.Block(IceLump.HandSide))))
        {
            blocks++;
            var size = s.Ice.Body.Size;
            Assert.That(size.x, Is.LessThanOrEqualTo(x + 1e-3f));
            Assert.That(size.y, Is.LessThanOrEqualTo(y + 1e-3f));
            Assert.That(size.z, Is.LessThanOrEqualTo(z + 1e-3f));
            Assert.That(s.IceMass, Is.EqualTo(blocks * IceLump.HandMass).Within(blocks * 0.02f));
        }
        Assert.That(blocks, Is.EqualTo(Mathf.FloorToInt(x * y * z / Mathf.Pow(IceLump.HandSide, 3f) + 0.02f)));
    }

    [Test]
    public void PackingNeedsEnoughOfItAndARoof()
    {
        var s = Bay(false);
        s.Add(IceLump.OfMass(IceMelt.Density));
        int bales = IceStack.Needs(IceStack.Wrap.Straw, s.IceMass);
        Assert.That(bales, Is.EqualTo(2));
        Assert.That(s.Packing, Is.EqualTo(IceMelt.Packing.Bare));
        s.Cover(true);
        Assert.That(s.Packing, Is.EqualTo(IceMelt.Packing.Covered));
        s.Pack(IceStack.Wrap.Straw, bales - 1);
        Assert.That(s.Packing, Is.EqualTo(IceMelt.Packing.Covered), "too little straw is only a cover");
        Assert.That(s.Pack(IceStack.Wrap.Sawdust, 5), Is.Zero, "one wrap a stack");
        s.Pack(IceStack.Wrap.Straw, 1);
        Assert.That(s.Packing, Is.EqualTo(IceMelt.Packing.Straw));
        s.Cover(false);
        Assert.That(s.Packing, Is.EqualTo(IceMelt.Packing.Bare), "straw under the open sky packs nothing");
        Assert.That(s.Unpack(), Is.EqualTo((IceStack.Wrap.Straw, bales)));
        var below = Bay(true);
        below.Add(IceLump.OfMass(IceMelt.Density));
        Assert.That(below.Packing, Is.EqualTo(IceMelt.Packing.BelowDeck));
        below.Pack(IceStack.Wrap.Sawdust, 8);
        Assert.That(below.Packing, Is.EqualTo(IceMelt.Packing.Sawdust));
        Assert.That(below.Mass, Is.EqualTo(IceMelt.Density + 8f * IceStack.SackMass).Within(0.01f));
    }

    [Test]
    public void PackingTakesTheIcesRoom()
    {
        float bare = Filled(IceStack.Wrap.None).IceMass, straw = Filled(IceStack.Wrap.Straw).IceMass, sawdust = Filled(IceStack.Wrap.Sawdust).IceMass;
        Assert.That(bare / straw, Is.EqualTo(4f / 3f).Within(0.01f));
        Assert.That(bare / sawdust, Is.EqualTo(1.74f).Within(0.01f));
        var full = Filled(IceStack.Wrap.None);
        Assert.That(full.Pack(IceStack.Wrap.Straw, 100), Is.Zero);
        var strawed = Filled(IceStack.Wrap.Straw);
        Assert.That(strawed.Add(IceLump.OfMass(500f)), Is.False);
    }

    [Test]
    public void ToHomeCarryItBareBelowDeckAndToTheCoastPackIt()
    {
        float home = Warmth.HomeFromWall, coast = Warmth.CoastFromWall;
        float bareHome = Sailed(Filled(IceStack.Wrap.None), home), strawHome = Sailed(Filled(IceStack.Wrap.Straw), home), dustHome = Sailed(Filled(IceStack.Wrap.Sawdust), home);
        float bareCoast = Sailed(Filled(IceStack.Wrap.None), coast), strawCoast = Sailed(Filled(IceStack.Wrap.Straw), coast), dustCoast = Sailed(Filled(IceStack.Wrap.Sawdust), coast);
        TestContext.Out?.WriteLine($"tonnes landed from a 32 m3 bay, bare below deck, straw, sawdust: home {bareHome / 1000f:0.0} {strawHome / 1000f:0.0} {dustHome / 1000f:0.0}; coast {bareCoast / 1000f:0.0} {strawCoast / 1000f:0.0} {dustCoast / 1000f:0.0}");
        Assert.That(bareHome, Is.GreaterThan(strawHome));
        Assert.That(strawHome, Is.GreaterThan(dustHome));
        Assert.That(strawCoast, Is.GreaterThan(1.3f * bareCoast));
        Assert.That(dustCoast, Is.EqualTo(strawCoast).Within(0.15f * strawCoast));
        Assert.That(Sailed(Filled(IceStack.Wrap.None, false), coast), Is.Zero);
    }

    [Test]
    public void AFramesWearIsNeverLostOnABigPackedStack()
    {
        var frames = Filled(IceStack.Wrap.Sawdust);
        var once = Filled(IceStack.Wrap.Sawdust);
        var noon = new IceWeather(World.HomeCentre, 12f);
        const double Minute = 60.0;
        double each = 1.0 / 60.0;
        float start = once.IceMass, litres = 0f;
        for (int i = 0; i < 3600; i++) litres += frames.Step(noon.Later(GameDay.Of(i * each)), each);
        once.Step(noon, Minute);
        float lost = start - once.IceMass;
        Assert.That(lost, Is.GreaterThan(0f));
        Assert.That(start - frames.IceMass, Is.EqualTo(lost).Within(lost * 0.02f));
        Assert.That(litres, Is.EqualTo(start - frames.IceMass).Within(lost * 0.02f), "the meltwater is the ice it lost");
    }

    [Test]
    public void StackingAgainMidRunKeepsTheMassAndTheWear()
    {
        var s = Bay(true);
        s.Add(IceLump.OfMass(2000f));
        s.Step(new IceWeather(World.HomeCentre, 12f), GameDay.Seconds);
        float melted = s.IceMass;
        Assert.That(melted, Is.LessThan(1900f));
        float round = s.Ice.Rounded;
        Assert.That(round, Is.GreaterThan(0f));
        s.Add(IceLump.OfMass(melted));
        Assert.That(s.IceMass, Is.EqualTo(2f * melted).Within(0.5f));
        Assert.That(s.Ice.Rounded, Is.EqualTo(0.5f * round).Within(1e-4f));
        s.Pack(IceStack.Wrap.Straw, 20);
        Assert.That(s.IceMass, Is.EqualTo(2f * melted).Within(0.5f));
    }

    [Test]
    public void TheSignsFollowTheMelt()
    {
        var cold = new IceWeather(FromWall(0f), 12f);
        var home = new IceWeather(World.HomeCentre, 12f);
        var block = new IceLump(IceBody.Block(IceLump.HandSide));
        Assert.That(IceSigns.Of(IceSigns.LitresPerSecond(block, cold)), Is.EqualTo(IceSigns.Water.Still));
        Assert.That(IceSigns.Rounding(block), Is.Zero);
        float litres = IceSigns.LitresPerSecond(block, home);
        Assert.That(IceSigns.Of(litres), Is.EqualTo(IceSigns.Water.Trickles));
        Assert.That(IceSigns.PuddleRadius(litres), Is.InRange(0.3f, 1.2f));
        var packed = Bay(true);
        packed.Add(IceLump.OfMass(IceLump.HandMass));
        packed.Pack(IceStack.Wrap.Sawdust, 1);
        Assert.That(IceSigns.Of(IceSigns.LitresPerSecond(packed.Ice, home)), Is.EqualTo(IceSigns.Water.Drips));
        Assert.That(IceSigns.Of(IceSigns.LitresPerSecond(Filled(IceStack.Wrap.None).Ice, home)), Is.EqualTo(IceSigns.Water.Runs));
        float before = 0f;
        while (!block.Gone)
        {
            block.Step(home, 30.0);
            if (block.Gone) break;
            float now = IceSigns.Rounding(block);
            Assert.That(now, Is.GreaterThan(before));
            before = now;
        }
        Assert.That(before, Is.GreaterThan(0.8f));
    }

    [Test]
    public void AStackComesBackFromTheSaveAsItWas()
    {
        var s = Filled(IceStack.Wrap.Straw);
        s.Step(new IceWeather(World.HomeCentre, 12f), 500.0);
        s.Cover(true);
        var again = new IceStack(s.Bay);
        again.Load(s.Saved("Ship"));
        Assert.That(again.IceMass, Is.EqualTo(s.IceMass));
        Assert.That(again.Packing, Is.EqualTo(s.Packing));
        Assert.That(again.Wraps, Is.EqualTo(s.Wraps));
        Assert.That(again.Covered);
        s.Step(new IceWeather(World.HomeCentre, 12f), 500.0);
        again.Step(new IceWeather(World.HomeCentre, 12f), 500.0);
        Assert.That(again.IceMass, Is.EqualTo(s.IceMass));
        again.Load(default);
        Assert.That(again.Empty);
        Assert.That(again.Wraps, Is.Zero);
    }
}
