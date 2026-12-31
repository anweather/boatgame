// The last boat (-last-boat; LastBoat, LastBoatHome): one lamp keeps the old man waiting outside the reef, two in line through the gap bring him in and a line onto the reef does not, a lamp taken away sends him back, at daybreak he comes by himself and nobody is the worse; a friend's machine and a save have the same boat; at home he is away that afternoon and walks home when he has landed, his wife comes down with a lamp and shows what a second one does; crews good and clumsy, late, alone and doing nothing all see him home.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class LastBoatTests
{
    const double World0 = 50000.0;
    static bool madeWas;

    [OneTimeSetUp]
    public void Made() => (madeWas, HomeVillageLaid.Made) = (HomeVillageLaid.Made, true);

    [OneTimeTearDown]
    public void AsItWas() => HomeVillageLaid.Made = madeWas;

    static float Bay(Vector2 p) => p.y < 0f ? 0.8f - p.y * 0.1f : p.y < 3f ? 0.8f - p.y * 0.8f : Mathf.Abs(p.y - 80f) < 5f && Mathf.Abs(p.x) > 14f ? -0.5f : p.y > 85f ? -15f : -3.5f;

    static LastBoat InTheBay() => new(new LastBoatWater(new LeadingLine(Vector2.zero, new Vector2(0f, -50f)), new Vector2(0f, 80f), Bay));

    static BoatLamp Lamp(float x, float y, float up = 1f) => new() { at = new Vector2(x, y), high = Bay(new Vector2(x, y)) + up };

    [Test]
    public void AFriendWhoComesLeavesTheLateBoatOfTheirOwnWorldBehind()
    {
        static LastBoatSaid Out() => new() { evening = LastEvening.Out, day = 1, from = new Vector2(0f, 90f), to = new Vector2(0f, 90f) };
        var kept = new LastBoatKept { said = Out(), loaded = "their own" };
        Assert.IsFalse(kept.Becomes(0, true));
        Assert.AreEqual("their own", kept.Saved);
        Assert.IsTrue(kept.Becomes(1, false), "the day is laid again without him");
        Assert.AreEqual("", kept.Saved);
        kept.said = Out();
        Assert.IsFalse(kept.Becomes(1, false));
        Assert.IsFalse(kept.Becomes(0, true));
        Assert.AreEqual(LastEvening.Out, kept.said.evening, "the host gone, the evening goes on");
        Assert.IsFalse(new LastBoatKept().Becomes(1, false), "with no boat out there is nothing to lay again");
    }

    sealed class Night
    {
        public readonly LastBoat rule;
        public double world = World0;
        public float hour = 20f;

        public Night(LastBoat rule) => this.rule = rule;

        public LastBoatSaid Said => rule.said;
        public Vector2 At => Said.At(world);

        public void Goes(float seconds, params BoatLamp[] lamps)
        {
            for (float s = 0f; s < seconds; s += LastBoat.Tick)
            {
                world += LastBoat.Tick;
                rule.Step(world, 1, hour, true, World0 + 700.0, true, lamps);
            }
        }
    }

    static Night Out()
    {
        var night = new Night(InTheBay());
        night.Goes(5f);
        Assert.AreEqual(LastEvening.Out, night.Said.evening);
        return night;
    }

    static readonly BoatLamp low = Lamp(0f, 0f), behind = Lamp(0f, -40f);

    [Test]
    public void HeIsLateOnlyOnAFairEveningAfterTheFirstWithACrewAbout()
    {
        bool Begins(int day, float hour, bool fair, bool near, LastBoatSaid said = null)
        {
            var rule = InTheBay();
            if (said != null) rule.said = said;
            for (int k = 0; k < 40; k++) rule.Step(World0 + k * LastBoat.Tick, day, hour, fair, World0 + 700.0, near, new BoatLamp[0]);
            return rule.said.evening == LastEvening.Out;
        }
        Assert.IsTrue(Begins(1, 20f, true, true));
        Assert.IsFalse(Begins(0, 20f, true, true), "the first evening is the hens'");
        Assert.IsFalse(Begins(1, 17f, true, true));
        Assert.IsFalse(Begins(1, 23f, true, true));
        Assert.IsFalse(Begins(1, 20f, false, true));
        Assert.IsFalse(Begins(1, 20f, true, false));
        Assert.IsFalse(Begins(5, 20f, true, true, new LastBoatSaid { evening = LastEvening.Over, day = 1, helped = true }), "brought in once is once");
        Assert.IsTrue(Begins(3, 20f, true, true, new LastBoatSaid { evening = LastEvening.Over, day = 1 }));
        Assert.IsFalse(Begins(2, 20f, true, true, new LastBoatSaid { evening = LastEvening.Over, day = 1 }));
    }

    [Test]
    public void OneLampOrTwoSideBySideOrOneNoHigherKeepHimWaiting()
    {
        foreach (var lamps in new[] { new[] { low }, new[] { low, Lamp(12f, 0f) }, new[] { low, new BoatLamp { at = new Vector2(0f, -40f), high = low.high } } })
        {
            var night = Out();
            night.Goes(200f, lamps);
            Assert.AreEqual(BoatDoes.One, night.Said.does);
            Assert.Greater(night.rule.water.Seaward(night.At), night.rule.water.reef + 40f);
        }
        var dark = Out();
        dark.Goes(60f);
        Assert.AreEqual(BoatDoes.Lost, dark.Said.does);
    }

    [Test]
    public void TwoInLineThroughTheGapBringHimIn()
    {
        var night = Out();
        float was = 1000f;
        for (int k = 0; k < 400 && night.Said.Out; k++)
        {
            night.Goes(1f, low, behind);
            float now = night.rule.water.Seaward(night.At);
            if (night.Said.does is BoatDoes.Comes or BoatDoes.Inside) Assert.LessOrEqual(now, was + 1e-3f, "nearer each time");
            was = now;
            Assert.IsTrue(night.Said.does == BoatDoes.Ashore || Bay(night.At) < -LastBoatWater.Aground, $"{night.At} afloat");
        }
        Assert.AreEqual((LastEvening.In, BoatDoes.Ashore, true, 1), (night.Said.evening, night.Said.does, night.Said.helped, night.Said.tries));
        Assert.Less(night.At.magnitude, 6f);
        Assert.That(night.world - World0, Is.InRange(90.0, 240.0));
        night.Goes(6f);
        Assert.AreEqual(LastEvening.Over, night.Said.evening);
    }

    [Test]
    public void ALineOntoTheReefHeWillNotTakeTwiceAndAShiftedLampMendsIt([Values(-1f, 1f)] float side)
    {
        var night = Out();
        var wrong = Lamp(side * 14f, -40f);
        night.Goes(240f, low, wrong);
        Assert.AreEqual((BoatDoes.Refuses, 1), (night.Said.does, night.Said.tries));
        Assert.Greater(night.rule.water.Seaward(night.At), night.rule.water.reef + 20f);
        Assert.AreEqual(-side, Mathf.Sign(night.rule.water.Aside(night.At)) * Mathf.Sign(night.rule.water.Aside(new Vector2(1f, 0f))), "his light shows to which side the line goes");
        night.Goes(200f, low, behind);
        Assert.IsTrue(night.Said.helped);
    }

    [Test]
    public void ALineTooFarToTheSideHeShakesAndDoesNotFlicker()
    {
        var night = Out();
        night.Goes(120f, low, Lamp(38f, -30f));
        Assert.AreEqual(BoatDoes.Refuses, night.Said.does);
        double since = night.Said.doing;
        for (int k = 0; k < 40; k++) night.Goes(0.5f, low, Lamp(38f - k * 0.2f, -30f));
        Assert.AreEqual(since, night.Said.doing);
    }

    [Test]
    public void ALampTakenAwaySendsHimBackOutsideAndInsideHeNeedsNone()
    {
        var night = Out();
        while (night.Said.does != BoatDoes.Comes) night.Goes(1f, low, behind);
        night.Goes(6f, low, behind);
        night.Goes(4f, low);
        Assert.AreEqual(BoatDoes.Backs, night.Said.does);
        night.Goes(60f, low);
        Assert.AreEqual(BoatDoes.One, night.Said.does);
        while (night.Said.does != BoatDoes.Inside) night.Goes(1f, low, behind);
        night.Goes(120f);
        Assert.IsTrue(night.Said.helped && !night.Said.Out);
    }

    [Test]
    public void AtDaybreakHeComesInByHimselfAndMayBeLateAgain()
    {
        var night = Out();
        night.Goes(1000f, low);
        Assert.AreEqual((LastEvening.Over, BoatDoes.Ashore, false), (night.Said.evening, night.Said.does, night.Said.helped));
        Assert.IsFalse(LastBoat.Due(night.Said, 2));
        Assert.IsTrue(LastBoat.Due(night.Said, 3));
    }

    [Test]
    public void TheVillagesOwnSecondLampCountsOnlyWhileTheCrewHasNone()
    {
        var night = Out();
        var hers = Lamp(-9f, -25f);
        hers.shows = true;
        night.Goes(120f, low, hers);
        Assert.AreEqual(BoatDoes.Seeks, night.Said.does, "it steadies him and does not bring him in");
        Assert.Less(Mathf.Abs(LastBoatSigns.Swing(night.Said, night.world)), 0.05f);
        var with = night.rule.Pair.far;
        Assert.AreEqual(hers.at, with);
        night.Goes(1f, low, hers, behind);
        Assert.AreEqual(behind.at, night.rule.Pair.far);
    }

    [Test]
    public void AFriendAndASaveHaveTheSameBoat()
    {
        var night = Out();
        var rand = new[] { new[] { low }, new[] { low, Lamp(9f, -40f) }, new[] { low, behind } };
        var friend = LastBoatSaid.Read(night.Said.Text);
        for (int k = 0; k < 260; k++)
        {
            string was = night.Said.Text;
            night.Goes(1f, rand[Mathf.Min(2, k / 40)]);
            if (night.Said.Text != was) friend = LastBoatSaid.Read(night.Said.Text);
            Assert.Less((friend.At(night.world) - night.At).magnitude, 0.02f);
            Assert.AreEqual(night.Said.does, friend.does);
            Assert.AreEqual(LastBoatSigns.Swing(night.Said, night.world), LastBoatSigns.Swing(friend, night.world), 0.02f);
        }
        Assert.AreEqual("", new LastBoatSaid().Text);
        Assert.AreEqual(LastEvening.Not, LastBoatSaid.Read("").evening);
        foreach (string bad in new[] { "1 2", "x", night.Said.Text + " 1", "9" + night.Said.Text[1..] }) Assert.IsNull(LastBoatSaid.Read(bad));
        var half = Out();
        while (half.Said.does != BoatDoes.Comes) half.Goes(1f, low, behind);
        half.Goes(9f, low, behind);
        var again = new Night(InTheBay()) { world = half.world };
        again.rule.said = LastBoatSaid.Read(half.Said.Text);
        again.Goes(180f, low, behind);
        Assert.IsTrue(again.Said.helped, "a save half way in goes on");
    }

    [Test]
    public void HisLightAndVoiceSayWhatHeHas()
    {
        LastBoatSaid With(BoatDoes does) => new() { evening = LastEvening.Out, does = does, from = Vector2.zero, to = new Vector2(30f, 0f), pace = 0.1f };
        float Widest(BoatDoes does) => Enumerable.Range(20, 400).Max(k => Mathf.Abs(LastBoatSigns.Swing(With(does), k * 0.1)));
        Assert.Less(Widest(BoatDoes.Comes), 0.05f);
        Assert.Less(Widest(BoatDoes.One), 0.2f);
        Assert.Greater(Widest(BoatDoes.Lost), 0.8f);
        Assert.Greater(Widest(BoatDoes.Breaks), 1f);
        Assert.AreEqual(LastBoatSigns.High, LastBoatSigns.Lifted(With(BoatDoes.Comes), 20.0), 1e-3f);
        var near = With(BoatDoes.Seeks);
        near.to = new Vector2(2f, 0f);
        Assert.Less(Mathf.Abs(LastBoatSigns.Swing(near, 0.85)), Mathf.Abs(LastBoatSigns.Swing(With(BoatDoes.Seeks), 0.85)));
        foreach (BoatDoes does in System.Enum.GetValues(typeof(BoatDoes)))
        {
            var said = With(does);
            var calls = Enumerable.Range(0, 1200).Select(k => LastBoatSigns.Calls(said, k * 0.05, (k + 1) * 0.05)).Where(c => c != BoatCall.None).ToList();
            Assert.LessOrEqual(calls.Distinct().Count(), 1);
            Assert.That(calls.Count, does == BoatDoes.Backs ? Is.Zero : does == BoatDoes.Ashore ? Is.EqualTo(1) : Is.InRange(5, 40), does.ToString());
            foreach (var c in calls) Assert.IsNotEmpty(LastBoatVoice.Notes(c));
        }
    }

    [Test]
    public void EveryCrewSeesHimHomeAndNobodyNeed([Values(1, 2, 3)] int seed)
    {
        var played = System.Enum.GetValues(typeof(BoatKind)).Cast<BoatKind>().AsParallel().Select(k => (k, c: BoatEvenings.Played(seed, k))).ToList();
        foreach (var (k, c) in played)
        {
            Assert.IsFalse(double.IsNaN(c.Ended), $"{k}: ashore");
            Assert.AreEqual(k is not (BoatKind.Beach or BoatKind.Idle), c.Helped, k.ToString());
            Assert.Less((c.Friend.At(1e9) - c.Home.rule.said.At(1e9)).magnitude, 0.02f);
            Assert.LessOrEqual(c.night.Waited, NightWaits.Most + 1f);
            Assert.Less(c.Letters, 120);
        }
    }

    [Test]
    public void ASlowAndClumsyPairHasTheNightItNeeds()
    {
        Assert.IsFalse(BoatEvenings.Played(3, BoatKind.Clumsy, 4f, false).Helped);
        Assert.IsTrue(BoatEvenings.Played(3, BoatKind.Clumsy, 4f).Helped);
        Assert.AreEqual(2, Evenings.Played(3, EveningKind.Clumsy, Evenings.From, 4f, false).Brought);
        Assert.AreEqual(3, Evenings.Played(3, EveningKind.Clumsy, Evenings.From, 4f, true).Brought);
    }

    [Test]
    public void NethIsAwayThatEveningAndWalksHomeAndZerComesDownWithALamp([Values(1, 9)] int seed)
    {
        var usual = Evenings.Village(seed, 1);
        var alive = Evenings.Village(seed, 1);
        var home = LastBoatHome.Of(alive, new LastBoatSaid());
        LivePerson Neth(HomeVillageAlive of) => of.life.people[HomeCast.Neth];
        LivePerson Zer() => alive.life.people[HomeCast.Zer];
        float at = alive.SecondsAt(LastBoat.From);
        Assert.IsNotNull(Neth(usual).StayAt(at));
        Assert.IsNull(Neth(alive).StayAt(at), "he is out");
        var eye = home.water.Place(home.water.outside, 0f);
        var second = Enumerable.Range(0, 12).Select(k => home.water.home.At(-46f + 2f * k)).Select(p => new BoatLamp { at = p, high = home.water.height(p) + 1f }).First(l => home.water.Sees(eye, l.at, l.high));
        var lamps = new List<BoatLamp>();
        double world = World0;
        var places = new HashSet<string>();
        float shown = 0f, landed = float.NaN, t = at;
        for (; t < alive.SecondsAt(23.99f); t += LastBoat.Tick)
        {
            world += LastBoat.Tick;
            lamps.Clear();
            home.Lamps(world, t, lamps);
            if (lamps.Any(l => l.shows)) shown += LastBoat.Tick;
            if (t > at + 20f) lamps.Add(second);
            home.rule.Step(world, 1, alive.HourAt(t), true, home.Dawn(world, t), true, lamps);
            home.Step(world, t);
            if (home.Zers(world, alive.life.Now(Zer(), t)) is { seen: true, walks: false } n) places.Add(n.stay.post.place);
            if (float.IsNaN(landed) && home.rule.said.does == BoatDoes.Ashore) landed = t;
            foreach (var who in new[] { Neth(alive), Zer() })
                for (int k = 1; k < who.stays.Count; k++) Assert.GreaterOrEqual(who.stays[k].from, who.stays[k - 1].to - 0.02f, $"{who.name} is in one place at a time");
        }
        Assert.That(shown, Is.EqualTo(LastBoatHome.ShowsFor).Within(1f).Or.GreaterThan(LastBoatHome.ShowsFor));
        CollectionAssert.IsSubsetOf(new[] { LastBoatHome.Listens, LastBoatHome.Shows }, places);
        Assert.IsFalse(float.IsNaN(landed));
        var stepped = HomeVillageAlive.PlaceAt(Neth(alive).StayAt(landed + 1f), landed + 1f);
        Assert.Less((stepped - home.water.landing).magnitude, 1.5f);
        var later = HomeVillageAlive.PlaceAt(Neth(alive).StayAt(landed + 40f), landed + 40f);
        Assert.Greater((later - home.water.landing).magnitude, 15f, "walking home");
        Assert.IsFalse(home.LampStands(world, t), "she takes her lamp home");
        var morrow = LastBoatHome.Of(Evenings.Village(seed, 2), home.rule.said, home.water);
        Assert.IsNotNull(morrow.alive.life.people[HomeCast.Neth].StayAt(at), "the evening after he sits at the fire");
        Assert.IsTrue(home.rule.said.TellsOf(2) && !home.rule.said.TellsOf(1));
    }

    [Test]
    public void ATrunkAndTheHeartOfACrownHideALampAndTheRestDoesNot()
    {
        var eye = new Vector2(0f, 120f);
        var palm = new BoatPalm(new Vector2(0f, -20f), new Vector2(0f, 0f), 2f, 8f, 3f);
        bool Hides(float x, float y, float high) => palm.Hides(new Vector2(x, y), high, eye, 0.9f);
        Assert.IsTrue(Hides(0f, -30f, 4f), "right behind the trunk");
        Assert.IsFalse(Hides(1.2f, -30f, 4f), "a step to the side");
        Assert.IsFalse(Hides(0f, -10f, 4f), "before it");
        Assert.IsTrue(Hides(0.8f, -26f, 10.4f), "behind the crown");
        Assert.IsFalse(Hides(3.2f, -26f, 10.4f), "between the tips of the fronds");
        Assert.IsFalse(Hides(0.8f, -26f, 6f), "under the crown");
        var leaning = new BoatPalm(new Vector2(0f, -20f), new Vector2(4f, 0f), 2f, 8f, 3f);
        Assert.IsFalse(leaning.Hides(new Vector2(0f, -20.5f), 6f, eye, 0.9f), "it leans out of the way");
        Assert.IsTrue(leaning.Hides(new Vector2(3f, -21f), 6.08f, eye, 0.9f), "and into another");
    }

    [Test]
    public void WhereATreeHidesOneOfTheTwoForALittleHeHoldsHisCourseAndALampBehindItIsNoLamp()
    {
        LastBoat Past(params BoatPalm[] palms) => new(new LastBoatWater(new LeadingLine(Vector2.zero, new Vector2(0f, -50f)), new Vector2(0f, 80f), Bay, null, palms));
        var before = new Night(Past(new BoatPalm(new Vector2(0f, -30f), Vector2.zero, 3f, 6f, 2.5f)));
        before.Goes(5f);
        before.Goes(120f, low, behind);
        Assert.AreEqual(BoatDoes.One, before.Said.does, "he sees one");
        before.Goes(240f, low, Lamp(0f, -24f));
        Assert.IsTrue(before.Said.helped, "until it stands before the tree");
        bool hides = false;
        var half = new Night(new LastBoat(new LastBoatWater(new LeadingLine(Vector2.zero, new Vector2(0f, -50f)), new Vector2(0f, 80f), Bay, p => hides && p.y < -25f)));
        half.Goes(5f);
        while (half.Said.does != BoatDoes.Comes) half.Goes(1f, low, behind);
        half.Goes(4f, low, behind);
        float from = half.rule.water.Seaward(half.At);
        hides = true;
        half.Goes(9f, low, behind);
        Assert.AreEqual(1, half.rule.LampsSeen);
        Assert.Less(half.rule.water.Seaward(half.At), from - 8f, "on the course he had");
        hides = false;
        half.Goes(200f, low, behind);
        Assert.AreEqual((true, 1), (half.Said.helped, half.Said.tries));
    }

    [Test]
    public void InTwentyWorldsNoPalmShutsTheGoodWay()
    {
        var shut = Enumerable.Range(1, 20).AsParallel().Select(w =>
        {
            var plan = HomeVillageLaid.PlanOf(IslandPlan.Home(w));
            if (LastBoatHome.WaterOf(plan) is not { } water) return w == 17 ? null : $"{w}: no good way in";
            var eyes = Enumerable.Range(0, 30).Select(k => water.Place(water.outside - 2f * k, 0f)).ToList();
            bool Whole(Vector2 lamp, float up) => eyes.All(eye => water.Sees(eye, lamp, water.height(lamp) + up));
            var side = new Vector2(water.home.Seaward.y, -water.home.Seaward.x);
            if (!Whole(water.home.near + side * LastBoatHome.LampBeside, LastBoatHome.StakeHigh)) return $"{w}: her lamp";
            int places = Enumerable.Range(0, 75).Select(k => water.home.At(-18f - 2f * (k / 5)) + side * ((k % 5 - 2) * 0.5f)).Count(p => water.height(p) > 0.8f && !plan.huts.Exists(h => h.Outside(p) < 0.6f) && Whole(p, BoatCrew.StandsHigh));
            return places >= 15 ? null : $"{w}: {places} places for a second lamp";
        }).Where(s => s != null).ToList();
        Assert.IsEmpty(shut, string.Join("; ", shut));
    }

    [Test]
    public void HePaddlesWhenHeMovesAndHisCanoeAnswersAndHisLightIsInTheBowThen()
    {
        var night = Out();
        night.Goes(20f, low);
        Assert.IsTrue(float.IsNaN(LastBoatSigns.StrokeTime(night.Said, night.world)), "the stream carries him");
        Assert.AreEqual(0f, LastBoatSigns.OnTheBow(night.Said, night.world), 1e-3f);
        while (night.Said.does != BoatDoes.Comes) night.Goes(1f, low, behind);
        int dips = 0;
        double began = night.world;
        for (; night.world < began + 30.0;)
        {
            double was = night.world;
            night.Goes(LastBoat.Tick, low, behind);
            if (night.Said.does is not (BoatDoes.Comes or BoatDoes.Inside)) break;
            if (LastBoatSigns.Strokes(night.Said, was, night.world)) dips++;
            Assert.IsFalse(float.IsNaN(LastBoatSigns.StrokeTime(night.Said, night.world)));
            var a = LastBoatSigns.Answers(night.Said, night.world);
            Assert.That(a.ahead, Is.InRange(0f, 0.35f));
            Assert.Less(Mathf.Abs(a.roll) + Mathf.Abs(a.yaw), 7f);
        }
        Assert.That(dips, Is.InRange(13, 17), "three strokes of four beats, one every second and a half");
        Assert.AreEqual(1f, LastBoatSigns.OnTheBow(night.Said, night.world), 1e-3f);
    }

    [Test]
    public void WhereNoGoodWayRunsHeIsNotLate() => Assert.IsNull(LastBoatHome.WaterOf(HomeVillageLaid.PlanOf(IslandPlan.Home(17))));
}
