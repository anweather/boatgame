// The hens out in the dark on the first evening (-first-evening; HensOut, VillageBeasts' evening): the pole slips once, only after dark, in the dry, with a crew about; a hen stands in a lamp held still and goes from everything else; in the arms she minds a lamp; pairs good and clumsy, one whose friend goes off, one whose friend comes late and one alone all bring them home, and nobody need; a friend's machine and a save have the same hens; midnight changes nothing; and with the switch off nothing of it is there.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class HensOutTests
{
    const double World0 = 50000.0;
    static PeopleRows rows;
    static bool madeWas;

    static string People(string file)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", file));
    }

    [OneTimeSetUp]
    public void Made()
    {
        madeWas = HomeVillageLaid.Made;
        HomeVillageLaid.Made = true;
        rows = new PeopleRows(People("people.txt"), People("parts.txt"));
    }

    [OneTimeTearDown]
    public void AsItWas() => HomeVillageLaid.Made = madeWas;

    static HomeVillageAlive Alive(int seed, int day, DaySky sky = null)
    {
        var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(seed));
        return HomeVillageAlive.Of(plan, HomeVillageAlive.Crowd(TalkTowns.Home(plan, null), plan), rows, PersonFrame.Read(People("bodies.txt")), day, sky ?? DaySky.Fair());
    }

    static VillageBeasts Beasts(int seed = 1, int day = 0, DaySky sky = null) => new(Alive(seed, day, sky), true);

    static BeastCrew At(int who, Vector2 p, float pace = 0f) => new() { who = who, feet = new Vector3(p.x, 0f, p.y), hand = new Vector3(p.x, 1.2f, p.y), pace = pace };

    static HenLight Lamp(Vector2 p, float pace = 0f) => new() { at = p, reach = HensOut.ShineReach, pace = pace, loose = true };

    sealed class Night
    {
        public readonly VillageBeasts beasts;
        public double world = World0;
        public float t;

        public Night(VillageBeasts beasts, float hour) => (this.beasts, t) = (beasts, beasts.alive.SecondsAt(hour));

        public HensOut Rule => beasts.HensOut;

        public void Goes(float seconds, BeastCrew[] crew, params HenLight[] lights)
        {
            for (float s = 0f; s < seconds; s += HensOut.Tick)
            {
                world += HensOut.Tick;
                t += HensOut.Tick;
                beasts.Step(world, t, crew, null);
                beasts.EveningSteps(world, t, crew, lights, true);
            }
        }

        public Vector2 Hen(int k) => Rule.said.hens[k].At(world);
    }

    static Night Out(int seed = 1)
    {
        var night = new Night(Beasts(seed), 20f);
        night.Goes(24f, new[] { At(1, night.Rule.foot + (night.Rule.foot - night.beasts.middle).normalized * 8f) });
        Assert.AreEqual(HensEvening.Out, night.Rule.said.evening);
        Assert.IsTrue(night.Rule.said.hens.All(h => h.AtRest), string.Join(" ", night.Rule.said.hens.Select(h => h.does)));
        return night;
    }

    static readonly Vector2 far = new(500f, 0f);

    [Test]
    public void ThePoleSlipsAfterDarkInTheDryWithACrewAboutAndOnce()
    {
        var by = new[] { At(1, Beasts().HensOut.foot + Vector2.right * 20f) };
        var day = new Night(Beasts(), 17f);
        day.Goes(20f, by);
        Assert.AreEqual(HensEvening.Not, day.Rule.said.evening, "by day");
        var none = new Night(Beasts(), 20f);
        none.Goes(20f, new[] { At(1, none.Rule.foot + Vector2.right * 80f) });
        Assert.AreEqual(HensEvening.Not, none.Rule.said.evening, "nobody near");
        var sky = DaySky.Fair();
        for (int h = 18; h < 24; h++) sky.signs[h] = TalkSign.Rain;
        var rain = new Night(Beasts(1, 0, sky), 20f);
        rain.Goes(20f, by);
        Assert.AreEqual(HensEvening.Not, rain.Rule.said.evening, "in the rain");
        var dark = new Night(Beasts(), 20f);
        dark.Goes(3f, by);
        Assert.AreEqual(HensEvening.Creaks, dark.Rule.said.evening, "the pole is seen to go before the hens do");
        dark.Goes(4f, by);
        Assert.AreEqual(HensEvening.Out, dark.Rule.said.evening);
        var again = new Night(Beasts(1, 2), 20f);
        again.beasts.EveningTold(new HensOutSaid { evening = HensEvening.Over, day = 0, brought = 2 });
        again.Goes(20f, by);
        Assert.AreEqual(HensEvening.Over, again.Rule.said.evening, "once they were brought it does not come again");
        again.beasts.EveningTold(new HensOutSaid { evening = HensEvening.Over, day = 0 });
        again.Goes(5f, by);
        Assert.AreEqual(HensEvening.Creaks, again.Rule.said.evening, "a crew that missed it has it another evening");
    }

    [Test]
    public void TheFirstStandsInTheFiresLightAndTheOthersSitInTheDark([Values(1, 2, 3)] int seed)
    {
        var night = Out(seed);
        var hens = night.Rule.said.hens;
        Assert.AreEqual(HenDoes.Stares, hens[0].does);
        Assert.Less((night.Hen(0) - night.beasts.middle).magnitude, VillageBeasts.FireLight);
        for (int k = 1; k < 3; k++)
        {
            Assert.AreEqual(HenDoes.Sits, hens[k].does);
            Assert.Greater((night.Hen(k) - night.Rule.foot).magnitude, 16f);
            Assert.IsTrue(night.beasts.big.Free(night.Hen(k)), "where people can walk");
        }
    }

    [Test]
    public void SheStandsInALampHeldStillAndGoesFromEverythingElse()
    {
        Vector2 Lit(Night n) => n.Hen(1) + Vector2.right * 4.5f;
        HenDoes After(System.Action<Night> does)
        {
            var n = Out();
            does(n);
            return n.Rule.said.hens[1].does;
        }
        Assert.AreEqual(HenDoes.Stares, After(n => n.Goes(6f, new[] { At(1, Lit(n)) }, Lamp(Lit(n)))), "a lamp held still");
        Assert.AreEqual(HenDoes.Flies, After(n => n.Goes(HensOut.Dazzled + 0.6f, new[] { At(1, Lit(n), 2f) }, Lamp(Lit(n), 2f))), "a lamp that comes on");
        Assert.AreEqual(HenDoes.Stares, After(n => n.Goes(1f, new[] { At(1, Lit(n), 2f) }, Lamp(Lit(n), 2f))), "there is a moment to stand still in");
        Assert.AreEqual(HenDoes.Flies, After(n => n.Goes(0.5f, new[] { At(1, n.Hen(1) + Vector2.right * 3f, 2f) })), "somebody in the dark");
        Assert.AreEqual(HenDoes.Stares, After(n =>
        {
            n.Goes(2f, new[] { At(1, Lit(n)), At(2, far) }, Lamp(Lit(n)));
            n.Goes(2f, new[] { At(1, Lit(n)), At(2, n.Hen(1) - Vector2.right * 1.5f, 2.6f) }, Lamp(Lit(n)));
        }), "somebody behind her");
        Assert.AreEqual(HenDoes.Flies, After(n =>
        {
            n.Goes(2f, new[] { At(1, Lit(n)), At(2, far) }, Lamp(Lit(n)));
            n.Goes(0.5f, new[] { At(1, Lit(n)), At(2, n.Hen(1) + Vector2.right * 1.5f, 1f) }, Lamp(Lit(n)));
        }), "somebody before her");
        Assert.AreEqual(HenDoes.Flies, After(n =>
        {
            n.Goes(2f, new[] { At(1, Lit(n)), At(2, far) }, Lamp(Lit(n)));
            n.Goes(0.5f, new[] { At(1, Lit(n)), At(2, n.Hen(1) - Vector2.right * 4f, 5f) }, Lamp(Lit(n)));
        }), "somebody who runs");
    }

    [Test]
    public void InTheArmsSheIsQuietInTheDarkAndMindsALamp()
    {
        var n = Out();
        var lit = n.Hen(1) + Vector2.right * 4.5f;
        n.Goes(2f, new[] { At(1, lit), At(2, far) }, Lamp(lit));
        var behind = n.Hen(1) - Vector2.right * 1.5f;
        Assert.IsFalse(n.Rule.Takes(1, 2, far, n.world), "out of reach");
        Assert.IsTrue(n.Rule.Takes(1, 2, behind, n.world));
        Assert.IsFalse(n.Rule.Takes(1, 1, behind, n.world), "one has her");
        n.Goes(20f, new[] { At(1, lit), At(2, behind) }, Lamp(lit));
        Assert.AreEqual(HenDoes.Held, n.Rule.said.hens[1].does, "a lamp some steps off");
        n.Goes(HensOut.OutOfHand - 0.5f, new[] { At(1, behind), At(2, behind) }, Lamp(behind));
        Assert.AreEqual(HenDoes.Held, n.Rule.said.hens[1].does);
        Assert.Greater(n.Rule.said.hens[1].minds, 1f, "she says so first");
        n.Goes(1f, new[] { At(1, behind), At(2, behind) }, Lamp(behind));
        Assert.AreEqual(HenDoes.Flies, n.Rule.said.hens[1].does, "a lamp in her face");
        n = Out();
        n.Goes(2f, new[] { At(1, lit) }, Lamp(lit));
        Assert.IsTrue(n.Rule.Takes(1, 1, n.Hen(1) - Vector2.right, n.world));
        n.Goes(0.5f, new[] { At(3, far) });
        Assert.AreNotEqual(HenDoes.Held, n.Rule.said.hens[1].does, "whoever is gone holds nothing");
    }

    static EveningCrew Played(int seed, EveningKind kind)
    {
        var beasts = Beasts(seed);
        var alive = beasts.alive;
        var crew = new EveningCrew(beasts, kind, beasts.big.Nearest(alive.plan.site.middle + new Vector2(3f, -3f)));
        float from = alive.SecondsAt(19.5f), left = 24f * alive.secondsAnHour - from - 0.5f;
        crew.Plays(World0, from, left);
        if (!double.IsNaN(crew.Ended)) return crew;
        var next = Beasts(seed, 1);
        crew.Midnight(next);
        crew.Plays(World0 + left + 0.5, 0f, next.alive.SecondsAt(6.6f));
        return crew;
    }

    [Test]
    public void EveryCrewThatTriesBringsThemHome([Values(1, 2, 3)] int seed)
    {
        foreach (var kind in new[] { EveningKind.Good, EveningKind.Clumsy, EveningKind.Wanders, EveningKind.Late, EveningKind.Alone })
        {
            var c = Played(seed, kind);
            TestContext.Out.WriteLine($"{kind}: {c.Took / 60.0:0.0} min, {c.Brought} by hand, {c.Frights} frights, {c.Spilt} spilt");
            Assert.Less(c.Took, 420.0, $"{kind}\n{string.Join("\n", c.book)}");
            Assert.GreaterOrEqual(c.Brought, 2, kind.ToString());
            Assert.Less(c.Words, 500);
        }
    }

    [Test]
    public void NobodyNeed()
    {
        var c = Played(1, EveningKind.Idle);
        Assert.AreEqual(0, c.Brought);
        Assert.IsFalse(double.IsNaN(c.Ended), "at daybreak they walk home by themselves");
        Assert.AreEqual(3, c.book.Count(l => l.Contains("walks home by herself")), string.Join("\n", c.book));
    }

    [Test]
    public void AFriendAndASaveHaveTheSameHens()
    {
        var n = Out();
        n.Goes(3f, new[] { At(1, n.Hen(2) + Vector2.right * 2.5f) });
        string text = n.Rule.said.Text;
        var read = HensOutSaid.Read(text);
        Assert.AreEqual(text, read.Text);
        for (double later = 0.0; later < 4.0; later += 0.3)
            for (int k = 0; k < 3; k++)
            {
                Assert.Less((read.hens[k].At(n.world + later) - n.Rule.said.hens[k].At(n.world + later)).magnitude, 0.01f);
                Assert.AreEqual(n.Rule.said.hens[k].Facing(n.world + later), read.hens[k].Facing(n.world + later), 0.01f);
            }
        var friend = Beasts();
        friend.EveningTold(read);
        friend.EveningSteps(n.world, n.t, new List<BeastCrew>(), new List<HenLight>(), false);
        foreach (var hen in friend.OutHens)
        {
            int k = friend.all.IndexOf(hen);
            Assert.Less((friend.Pose(k, n.t).at - n.beasts.Pose(k, n.t).at).magnitude, 0.02f);
        }
        Assert.AreEqual(n.beasts.Owner, friend.Owner);
        Assert.AreEqual("", new HensOutSaid().Text);
        foreach (string bad in new[] { "1", "x y", text.Replace("1 2 0", "2 2 0"), text + " 4", text.Replace("1 2 0", "1 9 0"), "NaN" }) Assert.IsNull(HensOutSaid.Read(bad), bad);
    }

    static Night HeldBy(int who)
    {
        var n = Out();
        n.Goes(0.5f, new[] { At(who, far) });
        Assert.IsTrue(n.Rule.Takes(1, who, n.Hen(1) - Vector2.right, n.world));
        n.Goes(0.5f, new[] { At(who, n.Hen(1)) });
        return n;
    }

    [Test]
    public void SavedWithAHenInTheArmsSheIsOnTheGroundAgainAndCanBeTaken()
    {
        var n = HeldBy(1);
        string kept = n.Rule.said.Text;
        var opened = new Night(Beasts(), 20.5f) { world = n.world };
        opened.beasts.EveningOpens(HensOutSaid.Read(kept), n.world);
        opened.Goes(5f, new[] { At(1, far) });
        Assert.AreEqual(HenDoes.Sits, opened.Rule.said.hens[1].does, "nobody's hand is closed on her after a load");
        Assert.Less((opened.Hen(1) - n.Hen(1)).magnitude, 3f);
        Assert.IsTrue(opened.Rule.Takes(1, 1, opened.Hen(1), opened.world));
        Assert.IsTrue(opened.Rule.LetsGo(1, 1, opened.Rule.foot, opened.world));
        Assert.AreEqual(1, opened.Rule.said.brought);
    }

    [Test]
    public void SavedAsTheyRunFromThePoleTheyRunOnToWhereTheyHideAfterTheLoad()
    {
        var n = new Night(Beasts(), 20f);
        var by = new[] { At(1, n.Rule.foot + (n.Rule.foot - n.beasts.middle).normalized * 8f) };
        while (n.Rule.said.evening != HensEvening.Out) n.Goes(HensOut.Tick, by);
        n.Goes(1f, by);
        var opened = new Night(Beasts(), 20f) { world = n.world, t = n.t };
        opened.beasts.EveningOpens(HensOutSaid.Read(n.Rule.said.Text), n.world);
        var friend = new Night(Beasts(), 20f) { world = n.world, t = n.t };
        friend.beasts.EveningTold(HensOutSaid.Read(n.Rule.said.Text));
        friend.beasts.Becomes(1, 0, n.t, n.world);
        foreach (var one in new[] { n, opened, friend }) one.Goes(20f, new[] { At(1, far) });
        for (int k = 0; k < 3; k++)
        {
            Assert.Less((opened.Hen(k) - n.Hen(k)).magnitude, 0.5f, "after a load");
            Assert.Less((friend.Hen(k) - n.Hen(k)).magnitude, 0.5f, "the host gone as they ran");
        }
    }

    [Test]
    public void TheHostGoesWithAHenInTheArmsAndTheFriendHasNoneOfIt()
    {
        var n = HeldBy(0);
        n.beasts.Becomes(1, 0, n.t, n.world);
        n.Goes(0.5f, new[] { At(0, far) });
        Assert.AreEqual(HenDoes.Sits, n.Rule.said.hens[1].does);
        n = HeldBy(1);
        n.beasts.Becomes(1, 0, n.t, n.world);
        n.Goes(0.5f, new[] { At(0, n.Hen(1)) });
        Assert.IsTrue(n.Rule.LetsGo(1, 0, n.Rule.foot, n.world), "a hen of one's own stays one's own");
    }

    [Test]
    public void AFriendWhoComesLeavesTheHensOfTheirOwnWorldBehind()
    {
        var kept = new HensKept { said = Out().Rule.said };
        Assert.IsFalse(kept.Becomes(0, true));
        Assert.AreEqual(HensEvening.Out, kept.said.evening);
        Assert.IsTrue(kept.Becomes(1, false));
        Assert.AreEqual("", kept.Saved);
        kept.said = Out().Rule.said;
        Assert.IsTrue(kept.Becomes(0, true));
        Assert.AreEqual(HensEvening.Out, kept.said.evening, "the host gone, the evening goes on");
    }

    [Test]
    public void ThePoleWaitsWhileOneOfItsHensIsInTheArms()
    {
        var n = new Night(Beasts(), 20f);
        var by = new[] { At(1, n.Rule.foot + Vector2.right * 5f) };
        int hen = n.beasts.all.IndexOf(n.beasts.OutHens[1]);
        n.Goes(1f, by);
        Assert.IsTrue(n.beasts.Told(hen, 1, true, default, n.t));
        n.Goes(20f, by);
        Assert.AreEqual(HensEvening.Not, n.Rule.said.evening);
        Assert.IsTrue(n.beasts.Told(hen, 1, false, by[0].feet, n.t));
        n.Goes(8f, by);
        Assert.AreEqual(HensEvening.Out, n.Rule.said.evening);
    }

    [Test]
    public void TheirOwnerTiesThePoleUpAndLooksOutForThem([Values(1, 2, 3)] int seed)
    {
        var n = Out(seed);
        var v = n.beasts;
        Assert.That(v.Owner, Is.EqualTo(HomeCast.Loth).Or.EqualTo(HomeCast.Sukir));
        var one = v.alive.life.people[v.Owner];
        float last = float.NegativeInfinity;
        foreach (var s in one.stays)
        {
            Assert.GreaterOrEqual(s.from, last - 0.01f);
            last = s.to;
        }
        var waits = one.stays.Find(s => !s.Walks && s.post.place == VillageBeasts.Waits);
        Assert.Less((new Vector2(waits.post.at.x, waits.post.at.z) - n.Rule.foot).magnitude, 3f);
        for (float t = n.t; t < waits.to; t += 0.5f)
        {
            var her = v.alive.life.Now(one, t);
            if (!her.seen) continue;
            foreach (var o in v.alive.life.people)
                if (o != one && v.alive.life.Now(o, t) is { seen: true } other && !her.walks) Assert.Greater((other.at - her.at).magnitude, 0.3f, $"{o.name} at {v.alive.HourAt(t):0.00}");
        }
    }

    [Test]
    public void OffNothingOfItIsThere()
    {
        var on = Beasts(1, 3);
        var off = new VillageBeasts(Alive(1, 3), false);
        Assert.IsNull(off.HensOut);
        Assert.IsFalse(off.EveningSteps(World0, 100f, new List<BeastCrew>(), new List<HenLight>(), true));
        for (int k = 0; k < off.all.Count; k++)
            for (float hour = 1f; hour < 24f; hour += 1.7f)
                Assert.AreEqual(off.Pose(k, off.alive.SecondsAt(hour)).at, on.Pose(k, on.alive.SecondsAt(hour)).at);
    }

    [Test]
    public void ThereIsAPoleInNearlyEveryWorld()
    {
        var without = Enumerable.Range(1, 16).Where(seed => Beasts(seed).HensOut == null).ToList();
        TestContext.Out.WriteLine($"without: {string.Join(" ", without)}");
        Assert.LessOrEqual(without.Count, 1);
    }
}
