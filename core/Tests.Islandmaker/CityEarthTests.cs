// How a great city's builders shape its ground (D29, D34, C41), on plain made-up ground: the middle levelled and the hills beyond it kept, terraces stepping up to them, a castle's crag heaped up, a harbour and its channel dug deep enough and the beach left shallow, a slip running down into the water, and a street by the water raised on a bank that falls to the land gently and to the sea at its face.
using NUnit.Framework;
using UnityEngine;

public class CityEarthTests
{
    static readonly Vector2 At = new(40f, -60f);

    static Earthwork Work(EarthworkKind kind) => new() { kind = kind, at = At, to = At + new Vector2(0f, 200f), radius = 100f, level = 12f, depth = 6f, seed = 3 };

    [Test]
    public void ACitysMiddleIsLevelledAndTheHillsBeyondAndTheSeaKept()
    {
        var level = Work(EarthworkKind.Level);
        for (float a = 0f; a < 360f; a += 15f)
        {
            var way = IslandShape.Compass(a);
            foreach (float high in new[] { 3f, 12f, 30f })
            {
                Assert.AreEqual(12f, level.Apply(At + way * 60f, high), 1e-3f, $"the middle, {a} degrees");
                Assert.AreEqual(high, level.Apply(At + way * 170f, high), "the hills beyond");
            }
            Assert.AreEqual(-3f, level.Apply(At + way * 60f, -3f), "the sea is not filled");
            float last = 12f;
            for (float d = 60f; d <= 170f; d += 1f)
            {
                float now = level.Apply(At + way * d, 30f);
                Assert.That(now, Is.InRange(last - 1e-3f, last + 2.5f), $"a cliff round the city {d} m out");
                last = now;
            }
        }
    }

    [Test]
    public void ItsEdgeRunsInAndOutNotARuledCircle()
    {
        var level = Work(EarthworkKind.Level);
        float least = float.MaxValue, most = 0f;
        for (float a = 0f; a < 360f; a += 3f)
        {
            float rim = level.Rim(At + IslandShape.Compass(a) * 50f);
            least = Mathf.Min(least, rim);
            most = Mathf.Max(most, rim);
        }
        Assert.That(least, Is.InRange(70f, 90f));
        Assert.That(most, Is.InRange(110f, 130f));
    }

    [Test]
    public void ACitysTerracesAreFlatWithStepsBetween()
    {
        var level = Work(EarthworkKind.Level);
        level.terraces = 4;
        level.terrace = 5f;
        var at = At + new Vector2(60f, 0f);
        int flat = 0, all = 0;
        float last = level.Apply(at, 12f);
        Assert.AreEqual(12f, last, 1e-3f, "the lowest terrace is the city's level");
        for (float high = 12.1f; high < 27f; high += 0.1f, all++)
        {
            float now = level.Apply(at, high);
            Assert.GreaterOrEqual(now, last - 1e-3f, "higher ground stands on no lower a terrace");
            Assert.LessOrEqual(Mathf.Abs(now - high), 5.01f, "a terrace is near the ground it was cut from");
            if (now - last < 1e-3f) flat++;
            last = now;
        }
        Assert.Greater(flat, all * 0.6f, "mostly flat");
        Assert.AreEqual(27f, level.Apply(at, 27f), 0.01f, "the fourth terrace three steps up");
        Assert.AreEqual(12f, level.Apply(At + new Vector2(5f, 0f), 27f), 1e-3f, "the market in the middle is one level");
    }

    [Test]
    public void ACragIsHeapedUpToItsHeightAndNeverCutsTheGround()
    {
        var crag = Work(EarthworkKind.Crag);
        Assert.AreEqual(12f, crag.Apply(At, 4f), 1e-3f);
        Assert.AreEqual(20f, crag.Apply(At, 20f), 1e-3f);
        Assert.AreEqual(4f, crag.Apply(At + new Vector2(140f, 0f), 4f));
        Assert.AreEqual(-4f, crag.Apply(At, -4f));
    }

    [Test]
    public void AHarbourIsDugDeepInItsMiddleAndItsShoreAndTheLandLeft()
    {
        var harbour = Work(EarthworkKind.Harbour);
        Assert.AreEqual(-6f, harbour.Apply(At + new Vector2(50f, 0f), -2f), 1e-3f);
        Assert.AreEqual(-9f, harbour.Apply(At, -9f), 1e-3f, "deep water is not filled");
        Assert.AreEqual(-0.4f, harbour.Apply(At, -0.4f), 1e-3f, "the beach stays shallow");
        Assert.AreEqual(3f, harbour.Apply(At, 3f));
        Assert.AreEqual(-2f, harbour.Apply(At + new Vector2(101f, 0f), -2f));
    }

    [Test]
    public void AChannelIsDugAllAlongButForTheBeachItStartsAt()
    {
        var channel = Work(EarthworkKind.Channel);
        channel.radius = 30f;
        foreach (float along in new[] { 60f, 120f, 200f })
            foreach (float across in new[] { -15f, 0f, 15f })
                Assert.AreEqual(-6f, channel.Apply(At + new Vector2(across, along), -2f), 1e-3f, $"{along} m out, {across} m off its middle");
        Assert.AreEqual(-2f, channel.Apply(At + new Vector2(0f, 20f), -2f), "by the beach");
        Assert.AreEqual(-2f, channel.Apply(At + new Vector2(31f, 120f), -2f), "beside it");
        Assert.AreEqual(-2f, channel.Apply(At + new Vector2(0f, 240f), -2f), "past its end");
        Assert.AreEqual(1f, channel.Apply(At + new Vector2(0f, 120f), 1f), "land in its way is not cut");
        var dredge = Work(EarthworkKind.Dredge);
        dredge.radius = 30f;
        Assert.AreEqual(-6f, dredge.Apply(At + new Vector2(5f, 10f), -2f), 1e-3f, "a dredged way out is deep from its start");
        Assert.AreEqual(-2f, dredge.Apply(At + new Vector2(35f, 100f), -2f));
    }

    [Test]
    public void AShipyardsSlipRunsDownIntoTheWaterEvenly()
    {
        var slip = Work(EarthworkKind.Slip);
        slip.to = At + new Vector2(0f, 60f);
        slip.radius = 8f;
        slip.level = 3f;
        slip.terrace = 12f;
        slip.depth = 4f;
        float last = slip.Apply(At, 3f);
        Assert.AreEqual(3f, last, 1e-3f, "its head on the shore");
        for (float along = 1f; along <= 60f; along += 1f)
        {
            float now = slip.Apply(At + new Vector2(5f, along), 1f);
            Assert.That(now, Is.InRange(last - 0.5f, last + 1e-3f), $"a step in the slip {along} m down it");
            Assert.AreEqual(now, slip.Apply(At + new Vector2(-5f, along), 1f), 1e-3f, "level across");
            last = now;
        }
        Assert.Less(last, -1f, "its foot under water");
        Assert.AreEqual(1f, slip.Apply(At + new Vector2(12f, 30f), 1f), "the shore beside it");
        Assert.AreEqual(1f, slip.Apply(At - new Vector2(0f, 3f), 1f), "behind its head");
    }

    static Banks Raised(float face = Embankment.BankedFace)
    {
        var bank = new Embankment { half = 4f, face = face };
        bank.path.Add(new Vector3(0f, 2f, 0f));
        bank.path.Add(new Vector3(60f, 2f, 0f));
        bank.path.Add(new Vector3(120f, 4f, 0f));
        var banks = new Banks();
        banks.Add(bank);
        return banks;
    }

    [Test]
    public void AStreetRaisedByTheWaterStandsOnABankSlopingToTheLand()
    {
        var banks = Raised();
        foreach (float across in new[] { -4f, 0f, 3f }) Assert.AreEqual(2f, banks.Apply(new Vector2(30f, across), 0.5f), 1e-3f, "the street's own height");
        Assert.AreEqual(3f, banks.Apply(new Vector2(90f, 0f), 0.5f), 1e-3f, "rising between its points");
        Assert.AreEqual(1.5f, banks.Apply(new Vector2(30f, 6f), 0.5f), 1e-3f, "a quarter down for each metre off it");
        Assert.AreEqual(0.5f, banks.Apply(new Vector2(30f, 11f), 0.5f), 1e-3f, "down to the ground");
        Assert.AreEqual(5f, banks.Apply(new Vector2(30f, 0f), 5f), "higher ground is not cut");
        Assert.AreEqual(0.5f, banks.Apply(new Vector2(30f, 300f), 0.5f));
        Assert.IsTrue(banks.On(new Vector2(30f, 3.9f)));
        Assert.IsFalse(banks.On(new Vector2(30f, 4.1f)));
        Assert.IsFalse(banks.On(new Vector2(126f, 0f)), "past its end");
    }

    [Test]
    public void TowardTheSeaTheBankIsSteeperAndAQuaysWallSheer()
    {
        var at = new Vector2(30f, -6f);
        float bank = Raised().Apply(at, -3f), wall = Raised(Embankment.WalledFace).Apply(at, -3f);
        Assert.That(bank, Is.InRange(0.5f, 0.8f), "a bank's face to the sea");
        Assert.AreEqual(-3f, wall, 1e-3f, "two metres off a quay is deep water");
        Assert.IsTrue(Raised(Embankment.WalledFace).ByAWall(new Vector2(30f, -5f), 3f));
        Assert.IsFalse(Raised().ByAWall(new Vector2(30f, -5f), 3f), "a bank is no wall");
        Assert.AreEqual(2f, Raised(Embankment.WalledFace).Masonry(new Vector2(30f, -3f)), 1e-3f, "its masonry stands to the street");
        Assert.AreEqual(float.NegativeInfinity, Raised(Embankment.WalledFace).Masonry(new Vector2(30f, -5f)));
    }
}
