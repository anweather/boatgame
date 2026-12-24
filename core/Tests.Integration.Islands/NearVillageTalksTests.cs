// The second village's people answering a raised hand (#1724; VillageTalking, TalkTowns.Near, PeopleLines.Near): each of the twelve asked where they are, at noon, at dusk and in the rain, has something of their own to say, on three evenings nothing twice; two crews in two villages at once are told what is said in theirs and nothing of the other's, out of one book that is saved and read; whoever joins late sees the talk; nobody is kept from the raft that leaves with them; what each village sees of the crew is its own; the four with family at home speak first of the parcel that has come to them, dry, wet or lost, and nobody else does; all twelve speak of the great storm over home while its swell comes and once it has gone over, and of neither before; and in a shower the flax is in and the white pans are covered.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class NearVillageTalksTests
{
    const int Day = 3;
    const float Step = 0.2f;
    static readonly Vector2 isle = new(-3127f, 7007f);
    static readonly TalkSettings S = TalkSettings.InPlay;

    static HomeVillagePlan plan;
    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;
    static PersonActing acting;

    static string People(params string[] parts)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", Path.Combine(parts));
    }

    [OneTimeSetUp]
    public void Made()
    {
        rows = new PeopleRows(File.ReadAllText(People("people.txt")), File.ReadAllText(People("parts.txt")));
        frames = PersonFrame.Read(File.ReadAllText(People("bodies.txt")));
        var moves = new PersonMoves();
        foreach (var f in Directory.GetFiles(People("Moves"), "*.bytes")) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        acting = new PersonActing(moves);
        plan = new NearIsleLaid().Plan;
    }

    static NearVillageAlive Village(int day = Day, float rainAt = 0f, float lasts = 140f)
    {
        var v = new NearVillageAlive(plan, isle, rows, frames, 50f, day);
        VillageDay.Lay(v, rainAt > 0f ? VillageSky.Shower((v.SecondsAt(rainAt), v.SecondsAt(rainAt) + 25f, v.SecondsAt(rainAt) + 25f + lasts)) : new VillageSky(), null);
        return v;
    }

    static double World_(LiveVillage v, float t) => VillageSky.Begins(World.Of(v.middle), v.day, S) + t;

    sealed class Crew
    {
        public readonly VillageTalking talking;
        public readonly List<TalkSent> sent = new();
        readonly int id;

        public Crew(VillageTalking talking, int id = 0) => (this.talking, this.id) = (talking, id);

        public Hearer By(int who, float t, bool raised)
        {
            var n = talking.shown.Now(who, t, null);
            float turn = n.turn * Mathf.Deg2Rad;
            var ahead = new Vector2(Mathf.Sin(turn), Mathf.Cos(turn));
            var at = new Vector2(n.at.x, n.at.z);
            return new Hearer { id = id, at = at + ahead * 1.2f, facing = -ahead, waving = raised };
        }

        public List<TalkSent> Tick(float t, Hearer h)
        {
            double now = World_(talking.alive, t);
            var some = talking.Decide(now, t, h == null ? new Hearer[0] : new[] { h });
            foreach (var s in some) talking.Hear(s, now, t);
            sent.AddRange(some);
            return some;
        }

        public List<string> Ask(int who, float hour, float tries = 75f, float holds = 16f)
        {
            float t = talking.alive.SecondsAt(hour), until = t + tries;
            int before = sent.Count;
            Tick(t, null);
            for (; t < until && talking.shown.TalksTo(who) != id; t += Step) Tick(t, talking.shown.Now(who, t, null).seen ? By(who, t, Mathf.Repeat(t, 2f) > 0.5f) : null);
            if (talking.shown.TalksTo(who) != id) return null;
            for (float held = t + holds; t < held; t += Step) Tick(t, By(who, t, true));
            for (float after = t + 9f; t < after; t += Step) Tick(t, By(who, t, false));
            Tick(t, null);
            Tick(t + Step, null);
            var here = talking.alive.Folk;
            return sent.Skip(before).Where(s => s.person == who && s.kind == (int)TalkKind.Own).Select(s => s.Said(here, Vector2.zero, S).words).ToList();
        }
    }

    static Crew New(LiveVillage v, SpokenBook book, int id = 0) => new(new VillageTalking(v, acting, book), id);

    static SpokenBook Known()
    {
        var book = new SpokenBook();
        book.Talked("near/" + NearVillageFolk.Maru, 0);
        return book;
    }

    [Test]
    public void TheTalkKnowsTheTwelveByNameAtTheirOwnDoors()
    {
        var v = Village();
        var folk = v.Folk;
        CollectionAssert.AreEqual(NearVillageFolk.People.Select(p => p.name), folk.people.Select(p => p.name));
        for (int i = 0; i < folk.people.Count; i++)
        {
            var p = folk.people[i];
            Assert.AreEqual(i, p.index);
            Assert.AreEqual(plan.huts[NearVillageFolk.People[i].hut].name, p.home.quarter, p.name);
            Assert.AreEqual(v.life.people[i].row.Age, p.age == AgeBand.Child ? PersonAge.Child : p.age == AgeBand.Old ? PersonAge.Old : PersonAge.Grown, p.name);
            var day = folk.Day(p, Day);
            for (float hour = 7f; hour < 20f; hour += 0.25f)
            {
                var part = day.PartAt(hour);
                Assert.IsNotNull(part, $"{p.name} at {hour}");
                string why = folk.ReasonOf(p, part, Day);
                Assert.IsNotEmpty(why, $"{p.name} at {hour}: {part.why}");
                if (part.why.StartsWith("work:")) Assert.AreNotEqual("Work.", why, $"{p.name} at {hour} has no words for {part.why}");
            }
        }
        foreach (var p in NearTold.Places) Assert.IsFalse(float.IsNaN(plan.Ground(plan.site.At(p.u, p.v))), p.name);
        Vector2 At(string building) => NearTold.Places.Where(p => p.building == building).Select(p => new Vector2(p.u, p.v)).Single();
        Assert.Less((At("hammock house") - new Vector2(NearVillageMade.HammocksU, NearVillageMade.HammocksV)).magnitude, 0.5f, "where it stands");
        Assert.Less((At("well") - NearVillageMade.Well).magnitude, 2.5f, "where it stands");
        Assert.AreEqual(NearVillageMade.WalkV, At("rope walk").y, 0.5f);
        Assert.AreEqual(NearVillageMade.PansWay, At("salt pans").x, 0.5f);
        Assert.Less((plan.site.At(At("stall").x, At("stall").y) - plan.Piece(HomePieceKind.Stall).at).magnitude, 0.5f, "where it stands");
        Assert.AreEqual(NearDays.ReefOut, At("reef").y, 0.5f);
        Assert.AreEqual("Keo ties everything. I had to be cut out of my own hat.", OwnWords.Words(folk.people[NearVillageFolk.Hano], OwnWords.Of(folk.people[NearVillageFolk.Hano]).First(l => l.words.Contains("cut out"))));
        Assert.AreNotEqual(CityVoice.Of("home").murmur.stress, folk.people[0].CityVoice.murmur.stress, "one hears that it is another village");
    }

    [Test]
    public void EachOfTheTwelveHasSomethingOfTheirOwnToSayAtNoonAtDuskAndInTheRain([Values("noon", "dusk", "rain")] string when)
    {
        var silent = new List<string>();
        foreach (var one in NearVillageFolk.People.Select((p, i) => (p.name, i)))
        {
            var hours = when == "noon" ? new[] { 12.6f } : when == "rain" ? new[] { 15f, 10f, 8f, 12.8f, 18.4f } : new[] { one.i is NearVillageFolk.Sina ? 21f : one.i is NearVillageFolk.Fetu ? 20.3f : 18.6f };
            List<string> said = null;
            foreach (float hour in hours)
            {
                var crew = New(Village(rainAt: when == "rain" ? hour - 0.4f : 0f, lasts: 260f), Known());
                if (when == "rain") crew.talking.round.sign = TalkSign.Rain;
                said ??= crew.Ask(one.i, hour);
            }
            TestContext.Out.WriteLine($"{one.name}: {(said == null ? "NOBODY ANSWERS" : string.Join(" / ", said))}");
            if (said == null || said.Count == 0) silent.Add($"{one.name} ({(said == null ? "does not answer" : "says nothing of their own")})");
        }
        Assert.IsEmpty(silent, string.Join(", ", silent));
    }

    [Test]
    public void OnThreeEveningsNobodySaysAThingTwice()
    {
        var book = Known();
        var heard = new HashSet<string>();
        var twice = new List<string>();
        for (int evening = 0; evening < 3; evening++)
        {
            var crew = New(Village(Day + evening), book);
            for (int who = 0; who < NearVillageFolk.People.Length; who++)
            {
                float hour = who is NearVillageFolk.Sina ? 21f : who is NearVillageFolk.Fetu ? 20.25f : who is NearVillageFolk.Lise or NearVillageFolk.Pono or NearVillageFolk.Keo ? 18f + 0.2f * (who % 4) : 18.8f + 0.1f * who;
                crew = New(Village(Day + evening), book);
                var said = crew.Ask(who, hour);
                Assert.IsNotNull(said, $"{NearVillageFolk.People[who].name} on evening {evening}");
                Assert.IsNotEmpty(said, $"{NearVillageFolk.People[who].name} on evening {evening}");
                foreach (var words in said)
                    if (!heard.Add(words)) twice.Add($"{NearVillageFolk.People[who].name}, evening {evening}: {words}");
            }
        }
        Assert.IsEmpty(twice, string.Join("\n", twice));
    }

    [Test]
    public void TwoCrewsInTwoVillagesAtOnceEachHearTheirOwn()
    {
        var home = HomeVillageAlive.Of(IslandPlan.Home(1), rows, frames, Day);
        var near = Village();
        Assert.AreNotEqual(home.Number, near.Number);
        var book = new SpokenBook();
        Crew a = New(home, book, 0), b = New(near, book, 1);
        var friend = new Dictionary<int, VillageTalking> { [home.Number] = new(home, acting, new SpokenBook()), [near.Number] = new(near, acting, new SpokenBook()) };
        float hour = 9.5f, t0 = home.SecondsAt(hour);
        int kas = Enumerable.Range(0, 24).First(i => TalkRound.Answers(TalkShown.MoodOf(home.life.Now(home.life.people[i], t0), home.Folk.people[i].age == AgeBand.Child, false)) && home.life.Now(home.life.people[i], t0 + 30f).stay == home.life.Now(home.life.people[i], t0).stay);
        const int vaea = NearVillageFolk.Vaea;
        a.Tick(t0, null);
        b.Tick(t0, null);
        for (float t = t0 + Step; t < t0 + 15f; t += Step)
            foreach (var (crew, who) in new[] { (a, kas), (b, vaea) })
                foreach (var s in crew.Tick(t, crew.By(who, t, true)))
                    friend[crew.talking.alive.Number].Hear(s, World_(crew.talking.alive, t), t);
        float end = t0 + 15f;
        Assert.AreEqual(0, a.talking.shown.TalksTo(kas));
        Assert.AreEqual(1, b.talking.shown.TalksTo(vaea));
        CollectionAssert.AreEqual(new[] { 0 }, friend[home.Number].shown.alive.life.people.Where((_, i) => friend[home.Number].shown.Talks(i)).Select(p => friend[home.Number].shown.TalksTo(p.index)));
        CollectionAssert.AreEqual(new[] { vaea }, near.life.people.Where((_, i) => friend[near.Number].shown.Talks(i)).Select(p => p.index));
        Assert.AreEqual("near", friend[near.Number].shown.SaidBy(vaea).line.who.town.cast);
        Assert.AreEqual(b.talking.shown.SaidBy(vaea).line.words, friend[near.Number].shown.SaidBy(vaea).line.words);
        Assert.IsEmpty(friend[near.Number].shown.Words(0, end), "nobody reads what is said in the other village");
        Assert.Greater(book.DaysTalked("near/" + vaea), 0);
        Assert.Greater(book.DaysTalked(OwnWords.KeyOf(home.Folk.people[kas])), 0, "one book of both");
    }

    [Test]
    public void ACrewNeverSeenHereIsMetByARaisedHandThoughHomeKnowsThem()
    {
        var book = new SpokenBook();
        book.Talked("home/3", 1);
        var crew = New(Village(), book);
        float t = crew.talking.alive.SecondsAt(8f);
        crew.Tick(t, null);
        for (float until = t + 8f; t < until && crew.sent.Count == 0; t += Step) crew.Tick(t, crew.By(NearVillageFolk.Maru, t, false));
        CollectionAssert.AreEqual(new[] { (NearVillageFolk.Maru, TalkSent.Opens), (NearVillageFolk.Maru, (int)TalkKind.Greeting) }, crew.sent.Select(s => (s.person, s.kind)));
        Assert.IsFalse(crew.talking.round.NeverTalked, "and once only");
    }

    [Test]
    public void WhoeverJoinsLateSeesWhatIsBeingSaid()
    {
        var crew = New(Village(), Known());
        float t = crew.talking.alive.SecondsAt(8f);
        crew.Tick(t, null);
        for (float until = t + 6f; t < until; t += Step) crew.Tick(t, crew.By(NearVillageFolk.Vaea, t, true));
        var late = new VillageTalking(Village(), acting, new SpokenBook());
        Assert.AreEqual(1, crew.talking.Open.Count);
        foreach (var s in crew.talking.Open) late.Hear(s, World_(late.alive, t), t);
        Assert.AreEqual(0, late.shown.TalksTo(NearVillageFolk.Vaea));
        int before = crew.sent.Count;
        for (; !crew.sent.Skip(before).Any(s => s.kind == (int)TalkKind.Own); t += Step)
            foreach (var s in crew.Tick(t, crew.By(NearVillageFolk.Vaea, t, true))) late.Hear(s, World_(late.alive, t), t);
        Assert.AreEqual(crew.talking.shown.SaidBy(NearVillageFolk.Vaea).line.words, late.shown.SaidBy(NearVillageFolk.Vaea).line.words);
        Assert.Less((late.shown.Now(NearVillageFolk.Vaea, t, null).at - crew.talking.shown.Now(NearVillageFolk.Vaea, t, null).at).magnitude, 0.05f);
    }

    [Test]
    public void WhatWasSaidIsSavedAndReadAndNotSaidAgainThatEvening()
    {
        var book = Known();
        var first = New(Village(), book).Ask(NearVillageFolk.Isako, 18.6f);
        var read = new SpokenBook();
        Assert.AreEqual(SpokenBook.ReadAs.Read, read.Take(book.Text()));
        var again = New(Village(), read).Ask(NearVillageFolk.Isako, 19.4f);
        Assert.IsNotEmpty(first);
        Assert.IsNotEmpty(again);
        CollectionAssert.IsEmpty(first.Intersect(again));
        Assert.Less(book.Text().Length, 400, "a talk is a line or two of the save");
    }

    [Test]
    public void NobodyIsKeptFromTheRaftThatLeavesWithThem()
    {
        var v = Village();
        foreach (int who in new[] { NearVillageFolk.Sina, NearVillageFolk.Fetu })
            foreach (float hour in new[] { 14.4f, 16f, 18.2f })
            {
                var crew = New(v, Known());
                float t = v.SecondsAt(hour);
                LiveNow was = default;
                crew.Tick(t, null);
                for (float until = t + 90f; t < until; t += Step)
                {
                    crew.Tick(t, crew.By(who, t, true));
                    var n = crew.talking.shown.Now(who, t, was.at + Vector3.forward, Step);
                    Assert.IsTrue((n.at - v.life.Now(v.life.people[who], t).at).magnitude < 0.01f, $"{NearVillageFolk.People[who].name} at {v.HourAt(t):0.00} is behind the clock");
                    was = n;
                }
                Assert.IsTrue(crew.sent.Any(s => s.person == who), $"{NearVillageFolk.People[who].name} answers all the same at {hour}");
            }
    }

    [Test]
    public void TheySayWhatTheySeeOfTheCrewAndHomesRuinDoesNotSilenceThem()
    {
        var book = new SpokenBook();
        var v = Village();
        var talking = new VillageTalking(v, acting, book);
        double now = World_(v, v.SecondsAt(9f));
        talking.Sees(new CrewSeen { hasABoat = true }, now);
        talking.Sees(new CrewSeen { anyHome = true, hasABoat = true, noMast = true }, now);
        var folk = v.Folk.people;
        var when = talking.round.WhenAt(now);
        foreach (int who in Enumerable.Range(0, folk.Count))
        {
            var line = OwnWords.Pick(folk[who], when, book);
            Assert.IsTrue(line.done.Contains(CrewWatched.Near) || line.done.Contains(CrewWatched.NoSail), $"{folk[who].name}: {line.words}");
        }
        Assert.IsFalse(book.Has(CrewWatched.NoSail), "home did not see it");
        book.Done(CrewWatched.Ruin, when.evening);
        book.Done(SpokenBook.StormHere, when.evening);
        Assert.IsFalse(folk.Any(p => OwnWords.Hushed(p, book)));
        Assert.IsFalse(talking.round.WhenAt(now).after, "a storm over home was not over them");
        when.evening += 9;
        book.DoneFirst(CrewWatched.Brought, when.evening);
        CollectionAssert.Contains(OwnWords.Pick(folk[NearVillageFolk.Meri], when, book).done, CrewWatched.Brought);
        book.Say("near/none", 1);
        book.Done("sail-word", when.evening - 5);
        Assert.IsTrue(OwnWords.Pick(folk[NearVillageFolk.Vaea], when, book).words.StartsWith("Nearly done, she says?"), "a word from home is given");
    }

    [Test]
    public void WhoAParcelIsForSpeaksOfItFirstAndNobodyElseDoes()
    {
        var home = HomeVillageAlive.Of(IslandPlan.Home(1), rows, frames, Day);
        var near = Village();
        var pairs = new HashSet<(int, int)>();
        foreach (int giver in new[] { HomeSea.Home, AskPlaces.Near })
            for (int day = 0; day < 40; day++)
            {
                var ask = new Ask { giver = giver, archetype = CarryAsk.Kind, offered = day * GameDay.Seconds, onDelivery = true };
                var (from, to) = ParcelKin.Of(1, ask);
                Assert.AreEqual((from, to), ParcelKin.Of(1, ask));
                pairs.Add(giver == HomeSea.Home ? (from, to) : (to, from));
            }
        Assert.AreEqual(4, pairs.Count, "each of the four families, both ways");
        foreach (var (alive, whose) in new (LiveVillage, IEnumerable<int>)[] { (home, pairs.Select(p => p.Item1)), (near, pairs.Select(p => p.Item2)) })
            foreach (int who in whose)
                foreach (string deed in CrewWatched.OfOne)
                {
                    var book = new SpokenBook();
                    var talking = new VillageTalking(alive, acting, book);
                    double now = World_(alive, alive.SecondsAt(9f));
                    var when = talking.round.WhenAt(now);
                    book.DoneFirst(CrewWatched.Near, when.evening);
                    book.DoneFirst(CrewWatched.At(alive.Folk.town.cast, CrewWatched.Back), when.evening);
                    var one = alive.Folk.people[who];
                    OwnWords.Said(one, OwnWords.Pick(one, when, book), when, book);
                    talking.ComesTo(who, deed, now);
                    CollectionAssert.AreEqual(new[] { deed }, OwnWords.Pick(one, when, book).done, $"{one.name} of {deed}");
                    foreach (var p in alive.Folk.people.Where(p => p != one)) Assert.IsFalse(OwnWords.Of(p).Any(l => l.done.Any(CrewWatched.OfOne.Contains) && OwnWords.May(l, p, when, book)), p.name);
                    var read = new SpokenBook();
                    Assert.AreEqual(SpokenBook.ReadAs.Read, read.Take(book.Text()));
                    Assert.AreEqual(deed, OwnWords.Pick(one, when, read).done.Single(), "after a load");
                }
    }

    [Test]
    public void AllTwelveSpeakOfTheStormOverHomeOnceTheySeeItComeAndOnceItIsGoneAndNotBefore()
    {
        var pace = RuiningStorm.Begin(PaceSettings.Default, 20 * GameDay.Seconds);
        var v = Village();
        var book = new SpokenBook();
        var talking = new VillageTalking(v, acting, book);
        var folk = v.Folk.people;
        string Said(Person p, SpokenWhen when) => OwnWords.Pick(p, when, book)?.done.FirstOrDefault();
        void NoneOf(params string[] deeds)
        {
            foreach (string d in deeds) Assert.IsFalse(book.Has(CrewWatched.At(PeopleLines.Near, d)), d);
        }
        talking.SeesTheStormOverHome(PaceSettings.Default, 90 * GameDay.Seconds);
        talking.SeesTheStormOverHome(pace, RuiningStorm.BegunAt(pace) - 1.0);
        talking.SeesTheStormOverHome(pace, RuiningStorm.BegunAt(pace) + 5.0);
        NoneOf(CrewWatched.Swell, CrewWatched.Ruin);
        double comes = RuiningStorm.OverheadAt(pace) - 60.0, over = RuiningStorm.OverheadAt(pace) + 60.0, gone = RuiningStorm.PastAt(pace) + 60.0;
        talking.SeesTheStormOverHome(pace, comes);
        NoneOf(CrewWatched.Ruin);
        var when = talking.round.WhenAt(comes);
        foreach (var p in folk) Assert.AreEqual(CrewWatched.Swell, Said(p, when), p.name);
        talking.SeesTheStormOverHome(pace, over);
        NoneOf(CrewWatched.Ruin);
        talking.SeesTheStormOverHome(pace, gone);
        when = talking.round.WhenAt(gone);
        when.evening += 1;
        foreach (var p in folk)
        {
            Assert.IsTrue(OwnWords.Of(p).Any(l => l.done.Contains(CrewWatched.Ruin) && OwnWords.May(l, p, when, book)), p.name);
            Assert.IsFalse(OwnWords.Hushed(p, book), $"{p.name} has their own days still");
        }
        Assert.IsFalse(book.Has(CrewWatched.Ruin) || book.Has(CrewWatched.Swell), "home's own is home's");
        var late = new SpokenBook();
        new VillageTalking(v, acting, late).SeesTheStormOverHome(pace, gone);
        Assert.IsFalse(late.Has(CrewWatched.At(PeopleLines.Near, CrewWatched.Swell)), "who comes after it hears nothing of its signs");
        foreach (var p in folk) CollectionAssert.Contains(OwnWords.Pick(p, talking.round.WhenAt(gone), late).done, CrewWatched.Ruin, p.name);
    }

    [Test]
    public void TheWhitePansAreNeverRainedOnAndTheFlaxIsInWhileItRains()
    {
        var bad = new List<string>();
        for (float hour = 0.5f; hour < 23.5f; hour += 0.5f)
        {
            var v = Village(rainAt: hour);
            var s = v.weather.sky.rain[0];
            for (float t = s.from + 40f; t < s.to; t += 5f)
            {
                if (v.PansCovered(t) < 1f) bad.Add($"rain at {hour}: the pans are open {t - s.from:0} s on");
                if (hour is > 7f and < 16.5f && (v.weather.Put(HomeStorm.FlaxHung, t) < 1f || v.weather.Put(NearVillageAlive.FarRack, t) < 1f)) bad.Add($"rain at {hour}: the flax hangs {t - s.from:0} s on");
                if (hour is > 6.6f and < 20f && v.weather.Put(HomeStorm.Fire, t) < 1f) bad.Add($"rain at {hour}: no lid {t - s.from:0} s on");
            }
            if (hour is > 7f and < 11f) Assert.AreEqual(0f, v.PansCovered(s.to + 150f), $"open again after rain at {hour}");
        }
        Assert.IsEmpty(bad, string.Join("\n", bad.GroupBy(b => b.Substring(0, 24)).Select(g => g.First())));
        var (recipe, _, _) = NearVillageWorks.Covers(plan);
        Assert.That(NearVillageWorks.White().Count, Is.InRange(4, 12));
        Assert.IsNotNull(recipe);
        Assert.AreEqual(1, NearVillageWorks.Of(plan).Count(p => p.recipe.type == NearVillageWorks.HungFlax));
    }
}
