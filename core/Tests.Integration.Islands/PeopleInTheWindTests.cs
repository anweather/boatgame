// A sailor on foot in the great storm (the study in docs/research/weather/people-in-the-wind/): the body held to the numbers of docs/research/weather/storms-nobody-can-stand-in.md (45 and 75 kg people, Mount Washington, Mawson, the tornado's 398 m), never better off in more wind, on wetter ground or higher on their feet; and the home island: the hill's lee and the huts' hide, the crest quickens, the 24 can keep their feet where they sit in the storm we have, the storm crosses the island, and a second run is the same.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PeopleInTheWindTests
{
    static readonly WindStance[] Stances = (WindStance[])System.Enum.GetValues(typeof(WindStance));
    static HomeInTheStorm ours, eyed;

    static SailorInWind Of(float kilos) => new(new SailorWindSettings { mass = kilos });

    static WindDoes Does(float steady, float gusts, WindStance stance, bool wet = true, WindGround ground = WindGround.Grass, float kilos = 75f, WindHold hold = WindHold.Nothing) =>
        Of(kilos).Says(WindOnSailor.Of(steady, gusts, ground, wet, stance, hold)).does;

    [OneTimeSetUp]
    public void TheIsland()
    {
        var grown = new IslandWorld(new IslandOptions(homeGrown: true));
        var island = grown.Home(1);
        var palms = PalmGroves.Place(island, 1).Select(p => (island.centre + p.Foot, p.height)).ToList();
        var plan = HomeInTheStorm.Village(island, 1);
        ours = new HomeInTheStorm(island, plan, palms, new StormHours(1));
        eyed = new HomeInTheStorm(island, plan, palms, new StormHours(1, 45f));
    }

    [Test]
    public void SlidingBeginsWhereTheNoteSays()
    {
        var s = Of(75f);
        foreach (var (stance, wet, dry) in new[] { (WindStance.Upright, 26f, 34f), (WindStance.Crouching, 35f, 46f), (WindStance.Crawling, 44f, 59f), (WindStance.Flat, 64f, 85f) })
        {
            Assert.AreEqual(wet, s.SlidesAt(stance, WindGround.Grass, true), 0.7f, $"{stance} wet");
            Assert.AreEqual(dry, s.SlidesAt(stance, WindGround.Grass, false), 0.7f, $"{stance} dry");
        }
        Assert.AreEqual(21f, Of(30f).SlidesAt(WindStance.Upright, WindGround.Grass, true), 0.7f, "a child of 30 kg");
    }

    [Test]
    public void ALightPersonIsMovedAtTwentyAndKnockedDownAtThirtyOne()
    {
        Assert.AreEqual(WindDoes.Slowed, Does(20f, 1f, WindStance.Upright, false, kilos: 45f));
        Assert.AreEqual(WindDoes.LosesFeet, Does(31f, 1f, WindStance.Upright, false, kilos: 45f));
        Assert.AreEqual(WindDoes.LosesFeet, Does(31f, 1.2f, WindStance.Leaning, false, kilos: 45f));
    }

    [Test]
    public void AManOnMountWashingtonStandsAtTwentySevenLeaningABit()
    {
        Assert.AreEqual(WindDoes.Slowed, Does(27f, 1.15f, WindStance.Leaning, false, WindGround.Rock));
    }

    [Test]
    public void RoundTheDeckAtFortyFiveMostAreKnockedDownAndACrawlGetsBack()
    {
        var summit = new SailorInWind(new SailorWindSettings { air = 1f });
        WindDoes On(float gusts, WindStance stance) => summit.Says(WindOnSailor.Of(45f, gusts, WindGround.Rock, false, stance)).does;
        Assert.AreEqual(WindDoes.Slowed, On(1f, WindStance.Leaning), "the one who did it, in a steady spell");
        Assert.GreaterOrEqual(On(1.2f, WindStance.Leaning), WindDoes.LosesFeet, "the others, in a gust");
        Assert.AreEqual(WindDoes.Slowed, On(1.2f, WindStance.Crawling), "crawling back");
    }

    [Test]
    public void MawsonsMenLeanInSpikedBootsAndAreHurledOnBareIceAndALullIsAsBadAsAGust()
    {
        var spiked = new SailorInWind(new SailorWindSettings { gripIce = 1.1f });
        var w = WindOnSailor.Of(43f, 1f, WindGround.Ice, false, WindStance.Leaning);
        Assert.AreEqual(WindDoes.Slowed, spiked.Says(w).does);
        var bare = Of(75f).Says(w);
        Assert.AreEqual(WindDoes.Carried, bare.does);
        Assert.IsTrue(bare.goesOn, "hurled down wind on bare ice");
        w.lull = 20f;
        Assert.GreaterOrEqual(spiked.Says(w).does, WindDoes.LosesFeet, "on his face in the lull");
    }

    [Test]
    public void NobodyStandsAtFiftyFourHoweverFarTheyLean()
    {
        foreach (bool wet in new[] { false, true })
            foreach (var ground in new[] { WindGround.Grass, WindGround.Sand, WindGround.Plank, WindGround.Rock })
                Assert.GreaterOrEqual(Does(54f, 1f, WindStance.Leaning, wet, ground), WindDoes.LosesFeet, $"{ground} wet {wet}");
    }

    [Test]
    public void ATornadosWindCarriesABodyFourHundredMetresInUnderAMinute()
    {
        var s = Of(75f);
        Assert.Less(s.FarIn(50f, 5f, WindGround.Grass, true), 398f);
        Assert.Greater(s.FarIn(70f, 60f, WindGround.Grass, true), 398f);
        Assert.Greater(s.FarIn(50f, 60f, WindGround.Grass, true), 398f);
    }

    [Test]
    public void MoreWindOrWetterGroundIsNeverKinder()
    {
        foreach (var stance in Stances)
            foreach (bool wet in new[] { false, true })
            {
                bool fell = false;
                for (float v = 1f; v <= 80f; v += 1f)
                {
                    var said = Of(75f).Says(WindOnSailor.Of(v, WindGusts.MostOfTheWind, WindGround.Grass, wet, stance));
                    if (fell) Assert.IsFalse(said.KeepsFeet, $"{stance} at {v}");
                    fell |= !said.KeepsFeet;
                    if (!wet && !said.KeepsFeet) Assert.IsFalse(Of(75f).Says(WindOnSailor.Of(v, WindGusts.MostOfTheWind, WindGround.Grass, true, stance)).KeepsFeet, $"{stance} at {v} on wet");
                }
            }
    }

    [Test]
    public void ALowerStanceKeepsItsPlaceInMoreWind()
    {
        float before = 0f;
        foreach (var stance in Stances)
        {
            float v = 1f;
            while (v < 120f && Of(75f).Says(WindOnSailor.Of(v, WindGusts.MostOfTheWind, WindGround.Grass, true, stance)).KeepsFeet) v += 0.5f;
            Assert.Greater(v, before, $"{stance}");
            before = v;
        }
    }

    [Test]
    public void HandsHoldAndTireAndARopeKeepsYouNear()
    {
        Assert.AreEqual(WindDoes.Carried, Does(38f, 1.4f, WindStance.Crouching));
        Assert.AreEqual(WindDoes.Slowed, Does(38f, 1.4f, WindStance.Crouching, hold: WindHold.TwoHands));
        var tired = WindOnSailor.Of(38f, 1.4f, WindGround.Grass, true, WindStance.Crouching, WindHold.TwoHands);
        tired.heldFor = 1200f;
        Assert.IsFalse(Of(75f).Says(tired).KeepsFeet, "twenty minutes on");
        var roped = Of(75f).Says(WindOnSailor.Of(55f, 1.4f, WindGround.Grass, true, WindStance.Upright, WindHold.Rope));
        Assert.AreEqual(WindDoes.LosesFeet, roped.does, "a rope does not keep you standing");
        Assert.LessOrEqual(roped.far, Of(75f).set.ropeLong);
        Assert.AreEqual(79f, Of(75f).HandsFor(0.5f), 1f);
    }

    [Test]
    public void DownhillIsWorseThanUphill()
    {
        var w = WindOnSailor.Of(22f, 1.4f, WindGround.Grass, true, WindStance.Leaning);
        w.rise = w.steep = 0.15f;
        Assert.IsTrue(Of(75f).Says(w).KeepsFeet, "blown up the slope");
        w.rise = -0.15f;
        Assert.IsFalse(Of(75f).Says(w).KeepsFeet, "blown down it");
    }

    [Test]
    public void TheHillHidesAndItsCrestQuickens()
    {
        var o = ours.home;
        var way = ours.hours.stormWay;
        Assert.Less(o.Hill(ours.ruin.refuge, way), 0.5f, "the refuge is in the lee");
        var top = Enumerable.Range(0, o.wide * o.high).OrderByDescending(o.GroundAt).First();
        Assert.Greater(o.Crest(o.At(top % o.wide, top / o.wide), way), 1.2f);
        var all = o.Felt(way, o.AllUp, _ => true);
        var none = o.Felt(way, o.AllUp.ConvertAll(_ => false), _ => false);
        for (int z = 0; z < o.high; z += 16)
            for (int x = 0; x < o.wide; x += 16)
                Assert.LessOrEqual(o.ShareAt(all, o.At(x, z)), o.ShareAt(none, o.At(x, z)) + 1e-4f, "a wood or a hut never adds wind");
    }

    [Test]
    public void TheHutsFeelAboutWhatTheRuinSaysTheyFeel()
    {
        var o = ours.home;
        var way = ours.hours.stormWay;
        foreach (var b in ours.ruin.buildings)
        {
            float here = o.Rough(b.hut.at, way) * o.Hill(b.hut.at, way) * o.Crest(b.hut.at, way) * o.Homes(b.hut.at, way, q => q != b);
            TestContext.Out?.WriteLine($"{b.hut.name}: the ruin {b.felt:0.00}, a person {here:0.00}");
            Assert.AreEqual(b.felt, here, 0.2f, b.hut.name);
        }
    }

    [Test]
    public void TheTwentyFourKeepTheirFeetInTheStormWeHave()
    {
        for (float t = 0f; t <= ours.hours.Over; t += 30f)
            foreach (var p in ours.ruin.people.Where(p => !p.late)) Assert.LessOrEqual(ours.Could(p.At(t), t), OnFoot.Lean, $"at {t} s, {(p.At(t) - ours.ruin.plan.site.middle).magnitude:0} m from the fire, ground {ours.home.Ground(p.At(t)):0}, crest {ours.home.Crest(p.At(t), ours.hours.At(t).way):0.00}, hill {ours.home.Hill(p.At(t), ours.hours.At(t).way):0.00}");
    }

    [Test]
    public void TheEdgeCrossesTheIslandAndTheEyeTurnsTheWindRound()
    {
        var far = ours.hours.village + ours.hours.stormWay * 1000f;
        Assert.Greater(ours.hours.At(60f, ours.hours.village).speed, 29f);
        Assert.Less(ours.hours.At(60f, far).speed, 10f);
        Assert.Greater(ours.hours.At(180f, far).speed, 29f);
        var h = eyed.hours;
        Assert.Less(h.At(h.shape.Middle).speed, 1.1f, "still");
        float before = h.EyeFrom - StormShape.Edge, after = h.EyeTo + StormShape.Edge;
        Assert.Greater(h.At(before).speed, 38f);
        Assert.Greater(h.At(after).speed, 38f);
        Assert.Less(Vector2.Dot(h.At(before).way, h.At(after).way), -0.9f);
    }

    [Test]
    public void WhoeverHelpsTheOldOneIsInBeforeTheWindIsBackAndAtTheirOwnPaceItCatchesThem()
    {
        var all = Players.Of(ours).ConvertAll(w => w.Play(-1500f, 1500f));
        TestContext.Out?.WriteLine($"helped in at {all[2].ArrivedAt - ours.hours.EyeFrom:0} s of the eye, at their own pace at {all[3].ArrivedAt - ours.hours.EyeFrom:0}");
        Assert.Less(all[2].ArrivedAt, ours.hours.EyeTo);
        Assert.AreEqual(0, all[2].Falls);
        Assert.Greater(all[3].ArrivedAt, ours.hours.EyeTo);
        Assert.IsFalse(all[3].Taken);
    }

    [Test]
    public void TheOneWhoHeedsComesThroughAndASecondRunIsTheSame()
    {
        string Told(Walker w) => string.Join("|", w.log.Select(l => $"{l.at} {l.where} {l.words}")) + w.Taken;
        var first = Players.Of(eyed).ConvertAll(w => w.Play(-1500f, 1500f));
        var again = Players.Of(eyed).ConvertAll(w => w.Play(-1500f, 1500f));
        Assert.AreEqual(0, first[0].Falls);
        Assert.IsFalse(first[0].Taken);
        Assert.Greater(first[1].Falls, 0, "the late one is knocked down");
        CollectionAssert.AreEqual(first.Select(Told), again.Select(Told));
    }
}
