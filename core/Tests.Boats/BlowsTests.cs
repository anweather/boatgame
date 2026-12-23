using NUnit.Framework;
using UnityEngine;

// Blows by hand and by hull: a pole pushes back on whoever leans on it as hard as on what it fends off; an oar or a boat hook knocks a sailor down from a real swing's speed and not a slower one; a blow on a thing going away with the pole is none; and a hull is struck at its stem only where its stem is, wherever in the world the two meet.
public class BlowsTests
{
    const float Step = 0.02f;

    [Test]
    public void FendingOffPushesTheHolderBackAsHardAsTheBoatAndNoHarderThanAnArm()
    {
        var raft = new PlainBody { mass = 800f };
        var canoe = new PlainBody { mass = 250f, position = new Vector3(3f, 0f, 0f) };
        var hand = new Vector3(0.6f, 0f, 0f);
        var push = HeldPole.BoatHook.Fend(raft, hand, canoe, Vector3.right, 0.05f);
        Assert.AreEqual(150f, push.x, 1f, "leaning lightly");
        Assert.AreEqual(push, canoe.Force);
        Assert.AreEqual(-push, raft.Force);
        Assert.AreEqual(3f, canoe.Pushes[0].at.x, 1e-3f, "at the hook's tip, 2.4 m off the hand");
        Assert.AreEqual(300f, HeldPole.BoatHook.Fend(raft, hand, canoe, Vector3.right, 1f).x, 1f, "a sailor's arm at its most");
        canoe.velocity = new Vector3(-0.2f, 0f, 0f);
        Assert.Greater(HeldPole.BoatHook.Fend(null, hand, canoe, Vector3.right, 0.05f).x, 200f, "coming on, it is pushed harder; from the shore there is no holder to push");
        Assert.AreEqual(Vector3.zero, HeldPole.BoatHook.Fend(raft, hand, canoe, Vector3.right, 0f), "not touching");
    }

    [Test]
    public void AnOarKnocksDownFromEightMetresASecondAndTheLighterHookFromEleven()
    {
        Assert.AreEqual(8.3f, HeldPole.Oar.SlowestKnock, 0.1f);
        Assert.AreEqual(11f, HeldPole.BoatHook.SlowestKnock, 0.1f);
        Assert.Less((HeldPole.Oar.Tip(Vector3.up, new Vector3(0f, 0f, 5f)) - new Vector3(0f, 1f, 2.6f)).magnitude, 1e-4f);
    }

    [Test]
    public void ABlowGivesNoMoreThanTheTipHadAndNothingToAThingGoingAsFast()
    {
        var sailor = new PlainBody { mass = 80f };
        HeldPole.Oar.Strike(sailor, Vector3.zero, new Vector3(10f, 0f, 0f), Vector3.right, Step);
        float speed = sailor.Force.x * Step / sailor.mass;
        Assert.That(speed, Is.InRange(0.1f, 0.25f), "an oar's swing staggers a sailor");
        var barrel = new PlainBody { mass = 1f };
        HeldPole.Oar.Strike(barrel, Vector3.zero, new Vector3(10f, 0f, 0f), Vector3.right, Step);
        Assert.That(barrel.Force.x * Step, Is.InRange(5f, 13f), "a light thing flies off with the tip, no faster than it bounds");
        var going = new PlainBody { mass = 80f, velocity = new Vector3(10f, 0f, 0f) };
        Assert.AreEqual(0f, HeldPole.Oar.Strike(going, Vector3.zero, new Vector3(10f, 0f, 0f), Vector3.right, Step));
        Assert.AreEqual(0, going.Pushes.Count);
    }

    [Test]
    public void AStaggerIsLevelAsLongAsTheSwingWasAndDiesAway()
    {
        var level = PlayerBlows.Stagger(HeldPole.Oar, new Vector3(10f, 0f, 0f), new Vector3(3f, 2f, 0f));
        Assert.AreEqual(0f, level.y);
        Assert.AreEqual(PlayerBlows.Stagger(HeldPole.Oar, new Vector3(10f, 0f, 0f), Vector3.right).x, level.x, 1e-4f, "how long the way is written changes nothing");
        Assert.That(level.x, Is.InRange(0.1f, 0.25f));
        var soon = PlayerBlows.Eased(level, 0.1f);
        Assert.Greater(soon.x, 0f, "still staggering");
        Assert.Less(soon.x, level.x);
        Assert.AreEqual(Vector3.zero, PlayerBlows.Eased(level, 10f), "and then not at all");
    }

    [Test]
    public void ABoatsStemIsItsForeEndOnly()
    {
        var d = BoatDesign.Ship;
        Assert.IsTrue(Ramming.AtTheStem(d, new Vector3(0f, 0f, d.length * 0.48f)), "the bow");
        Assert.IsTrue(Ramming.AtTheStem(d, new Vector3(1f, 0f, d.length * 0.4f)), "just abaft it");
        Assert.IsFalse(Ramming.AtTheStem(d, new Vector3(3f, 0f, d.length * 0.25f)), "her shoulder");
        Assert.IsFalse(Ramming.AtTheStem(d, Vector3.zero));
        Assert.IsFalse(Ramming.AtTheStem(d, new Vector3(0f, 0f, -d.length * 0.5f)), "the stern");
    }

    [Test]
    public void ARammingIsTheSameWhereverInTheWorldAndHolesBothAndDrivesThemApart()
    {
        static (RamBlow blow, PlainBody a, PlainBody b, Bilge ours, Bilge theirs) Rammed(Vector3 where)
        {
            var d = BoatDesign.Canoe;
            var a = new PlainBody { mass = 260f, position = where, velocity = new Vector3(0f, 0f, 6f) };
            var b = new PlainBody { mass = 260f, position = where + new Vector3(0f, 0f, d.length * 0.5f + d.beam * 0.5f), rotation = Quaternion.Euler(0f, 90f, 0f) };
            Bilge Dry() => new Bilge(d, BoatFireTests.WaterOf(d));
            var (ours, theirs) = (Dry(), Dry());
            var blow = Ramming.Strike(a, d, ours, b, d, theirs, where + new Vector3(0f, 0f, d.length * 0.5f), Vector3.forward, Step);
            return (blow, a, b, ours, theirs);
        }
        var (home, a, b, ours, theirs) = Rammed(Vector3.zero);
        Assert.AreEqual(home, Rammed(new Vector3(3000f, 0f, -2000f)).blow);
        Assert.Greater(theirs.fought, 0f, "the side struck is holed");
        Assert.Greater(ours.fought, 0f, "and the stem that struck it");
        Assert.Less(ours.fought, theirs.fought);
        Assert.AreEqual(-a.Force.z, b.Force.z, 1e-2f);
        float parting = (b.Force.z * Step / b.mass) - (6f + a.Force.z * Step / a.mass);
        Assert.AreEqual(6f * 0.3f, parting, 0.01f, "they part at three tenths of the speed they met at");
        Assert.IsFalse(Ramming.Of(260f, Vector3.forward * 5f, true, 260f, Vector3.forward * 5f, false, Vector3.forward).Struck, "sailing on together is no blow");
        Assert.AreEqual(0f, Ramming.Loses(260f, 260f, -3f));
        Assert.IsFalse(Ramming.Of(260f, Vector3.forward * 5f, true, 0f, Vector3.zero, false, Vector3.forward).Struck);
    }
}
