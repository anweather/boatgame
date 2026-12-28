using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using NUnit.Framework;
using UnityEngine;

// The people of the city above the clouds speaking in the played world and in the cave (TownTalking, TownTold, TownDay, PeakTold, HollowTold): every line the walking page gave them is somebody's here word for word, nobody says a thing twice in an evening, a stranger is held by the hand at each edge before anything is said, nobody is spoken to through a floor, the day empties the streets at night, and what they say of the weather is what lies under them.
public class CitiesSpeakTests
{
    const float Step = 0.2f;
    static readonly Vector3 Corner = new(4000f, 2221f, -9000f);
    static readonly TownTold Told = PeakTold.Told;
    static readonly IReadOnlyList<TownPerson>[] Kept = new[] { PlaceHour.Dawn, PlaceHour.Noon, PlaceHour.Dusk }.Select(h => (IReadOnlyList<TownPerson>)PeakFolk.At(h).Select(p => new TownPerson(p)).ToList()).ToArray();

    static string Root
    {
        get
        {
            var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
            while (!Directory.Exists(Path.Combine(d.FullName, "docs", "design", "cities"))) d = d.Parent;
            return d.FullName;
        }
    }

    static Folk Folk() => TownTalking.PeopleOf(Told, Corner, Kept);

    static TownStoodOne[] Stood(float hour)
    {
        var all = new TownStoodOne[Told.people.Length];
        foreach (var p in Told.day.Folk(Told.day.PartAt(hour), Kept)) all[p.who.number] = new TownStoodOne { at = p.who.at + Corner, turn = p.who.turn, pose = p.who.pose, tall = p.who.tall, here = true, walks = p.who.pose is PlacePose.Walk or PlacePose.Carry or PlacePose.Run };
        return all;
    }

    sealed class Walk
    {
        public readonly SpokenBook book = new();
        public readonly TownTalking talk;
        public readonly List<TalkSent> sent = new();
        public double now;
        public TownStoodOne[] people;
        public TalkSign sign;

        public Walk(float hour, int day = 4)
        {
            talk = new TownTalking(Told, Folk(), book);
            now = Told.settings.TimeOf(day, hour) - Warmth.DaysEast(World.Of(talk.folk.town.centre).x) * Told.settings.daySeconds;
            people = Stood(hour);
        }

        public Hearer By(int who, float off = 1.2f, bool raised = false, float high = 0f, int id = 0)
        {
            float turn = people[who].turn * Mathf.Deg2Rad;
            var ahead = new Vector2(Mathf.Sin(turn), Mathf.Cos(turn));
            return new Hearer { id = id, at = new Vector2(people[who].at.x, people[who].at.z) + ahead * off, high = people[who].at.y + high, facing = -ahead, waving = raised };
        }

        public void For(float seconds, params Hearer[] h)
        {
            for (float t = 0f; t < seconds; t += Step, now += Step) sent.AddRange(talk.Decide(now, people, h, sign, Corner));
        }

        public string Words(TalkSent s) => s.Said(talk.folk, Vector2.zero, Told.settings)?.words;

        public List<string> Ask(int who)
        {
            int from = sent.Count;
            For(1f);
            For(24f, By(who, raised: true));
            For(4f, By(who));
            For(8f);
            return sent.Skip(from).Where(s => s.IsLine && s.person == who).Select(Words).Where(w => !string.IsNullOrEmpty(w)).ToList();
        }
    }

    [Test]
    public void WhoComesWithAThingThatIsWantedSeesBothHandsOpenAndHearsNothing()
    {
        var w = new Walk(12f);
        var rack = BroughtPlaces.Of(FarTown.Peak, Brought.Fish).at;
        w.talk.wanting.Add((rack, 3));
        w.For(4f);
        var opened = w.sent.Single();
        Assert.AreEqual((TalkSent.HandOut, TownTalking.BothHands, 3), (opened.kind, opened.about, opened.to));
        Assert.Less((w.people[opened.person].at - Corner - rack).magnitude, TownTalking.KeepersWithin);
        w.For(40f);
        Assert.AreEqual(1, w.sent.Count, "held open for as long as it is carried there");
        w.talk.wanting.Clear();
        w.For(2f);
        Assert.AreEqual(TalkSent.HandBack, w.sent.Last().kind);
        Assert.AreEqual(2, w.sent.Count);
        Assert.IsFalse(w.sent.Any(s => s.IsLine));
    }

    [Test]
    public void ThoseWhoWaitByThePlacesHaveBothHandsMadeAndTheKeepersOne()
    {
        foreach (var (town, told, kept) in new[] { (FarTown.Peak, Told, Kept) })
        {
            var made = HandsOpened.In(town, told);
            var all = kept.SelectMany(k => k).Select(p => p.who).ToList();
            Assert.IsNotEmpty(all.Where(p => made(p).pose == PlacePose.BothOut));
            foreach (var p in all.Where(p => told.edges.Any(e => e.who.Contains(told.ids(p, false))))) Assert.AreNotEqual(PlacePose.BothOut, made(p).pose);
        }
    }

    [Test]
    public void ThoseWhoSpeakAreThoseWhoStandThere()
    {
        Assert.AreEqual(PeakFolk.Count, Told.people.Length);
        Assert.AreEqual(PeakFolk.Count, PeopleLines.Count(PeopleLines.OverTheClouds));
        var folk = Folk();
        CollectionAssert.AreEqual(Told.people.Select(p => p.name), folk.people.Select(p => p.name));
        var ages = Kept[1].ToDictionary(p => p.who.number, p => p.who);
        foreach (var p in folk.people)
        {
            Assert.AreEqual(ages[p.index].Young, p.age == AgeBand.Child, p.name);
            Assert.AreEqual(ages[p.index].old, p.age == AgeBand.Old, p.name);
        }
        string names = string.Concat(File.ReadAllLines(Path.Combine(Root, "unity/Assets/Boat/Scripts/IslandMaker/City/Grounds/PeakFolk.cs")));
        foreach (var p in Told.people) StringAssert.Contains(p.name.ToLowerInvariant() + "\"", names.ToLowerInvariant());
    }

    [Test]
    public void EveryLineOfTheWalkingPageIsSomebodysHereWordForWord()
    {
        using var page = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "tools/walk-page/page/talk-peak-hanging.json")));
        var v = CityVoice.Of("peak");
        var own = Enumerable.Range(0, Told.people.Length).SelectMany(i => PeopleLines.Of(Told.cast, i)).Concat(v.says).Select(l => l.Substring(l.IndexOf(':') + 2)).Concat(v.greetings).Concat(v.leaveTakings).ToHashSet();
        var asleep = new[] { "You're up. The water boils early and the beans don't care." };
        var missing = page.RootElement.GetProperty("lines").EnumerateArray().Select(l => l.GetString()).Where(l => !l.StartsWith("Go ") || own.Contains(l)).Where(l => l != "No." && !own.Contains(l) && !l.Contains("wooden bird") && !l.Contains("small bird")).Except(asleep).ToList();
        CollectionAssert.IsEmpty(missing.Where(l => !l.StartsWith("Go ")), "said on the page and by nobody in the game");
    }

    [Test]
    public void NobodyHasTheWordsOfAnotherAndEveryLineIsShortEnough()
    {
        var folk = Folk().people;
        var own = folk.SelectMany(p => PeopleLines.Of(Told.cast, p.index).Select(t => (p.name, line: SpokenLine.Read(t, 0)))).ToList();
        var twice = own.Where(l => !l.line.hello).Select(l => l.line.words).Concat(CityVoice.Of("peak").says.Select(t => SpokenLine.Read(t, 0).words)).Where(w => w.Length > 5).GroupBy(w => w).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        CollectionAssert.IsEmpty(twice);
        var never = CityVoice.Of("peak").never;
        foreach (var (name, line) in own)
        {
            Assert.LessOrEqual(line.words.Length, 104, $"{name}: {line.words}");
            Assert.LessOrEqual(System.Text.RegularExpressions.Regex.Matches(System.Text.RegularExpressions.Regex.Replace(line.words.Replace("...", ""), "^No[.!] ", ""), @"[.?!]+(\s|$)").Count, line.words.Length < 60 ? 3 : 2, $"{name}: {line.words}");
            foreach (var w in never) Assert.IsFalse(TalkWords.HasWord(line.words, w), $"{name} never says \"{w}\": {line.words}");
        }
        foreach (var p in folk.Where(p => p.age == AgeBand.Child))
            foreach (var l in OwnWords.Of(p).Where(l => l.index < PeopleLines.Of(Told.cast, p.index).Length)) StringAssert.IsMatch("(^|\\W)[Nn]o(\\W|$)", l.words, p.name);
        foreach (var p in folk) Assert.IsFalse(OwnWords.Of(p).Any(l => OwnWords.Words(p, l).Contains('{')), p.name);
    }

    [Test]
    public void WhoeverIsOutHasThreeThingsToSayAtThatHourInAnyWeatherOverTheClouds()
    {
        var folk = Folk().people;
        var book = new SpokenBook();
        for (float hour = 0.25f; hour < 24f; hour += 0.5f)
            for (int i = 0; i < Told.people.Length; i++)
                if (Stood(hour)[i].here)
                    foreach (TalkSign atSea in System.Enum.GetValues(typeof(TalkSign)))
                    {
                        var when = new SpokenWhen { part = SpokenWhen.PartAt(hour), sign = Told.weather(atSea), evening = 9 };
                        Assert.GreaterOrEqual(OwnWords.Of(folk[i]).Count(l => OwnWords.May(l, folk[i], when, book)), 3, $"{folk[i].name} at {hour}, {atSea}");
                    }
    }

    [Test]
    public void InOneEveningTheWholeTownRepeatsNothing()
    {
        var walk = new Walk(18f);
        var heard = new List<string>();
        double from = walk.now;
        for (int i = 0; i < walk.people.Length; i++)
        {
            walk.now = from + i * 0.01;
            if (walk.people[i].here) heard.AddRange(walk.Ask(i));
        }
        var own = walk.sent.Where(s => s.kind == (int)TalkKind.Own).Select(walk.Words).ToList();
        Assert.Greater(own.Count, 45, "two each, nearly");
        CollectionAssert.AllItemsAreUnique(own);
        CollectionAssert.AllItemsAreUnique(heard.Where(w => w != "No."));
        TestContext.Out?.WriteLine(string.Join("\n", heard));
    }

    [Test]
    public void AHandIsHeldOutAtEveryEdgeAndTheWordsComeAfterIt()
    {
        for (int e = 0; e < Told.edges.Length; e++)
        {
            var edge = Told.edges[e];
            var walk = new Walk(10f);
            Assert.IsTrue(edge.who.Any(w => walk.people[w].here), edge.name);
            var at = edge.at + Corner;
            Hearer Comes(float off) => new() { id = 0, at = new Vector2(at.x + off, at.z), high = at.y, facing = Vector2.up };
            walk.For(1f, Comes(30f));
            Assert.IsEmpty(walk.sent, edge.name);
            walk.For(2f, Comes(0f));
            var hand = walk.sent.SingleOrDefault(s => s.kind == TalkSent.HandOut);
            Assert.AreEqual(1, walk.sent.Count(s => s.kind == TalkSent.HandOut), edge.name);
            CollectionAssert.Contains(edge.who, hand.person, edge.name);
            Assert.IsTrue(TownFolkMade.Upright(Kept[1].First(p => p.who.number == hand.person).who) || Kept[1].First(p => p.who.number == hand.person).who.pose == PlacePose.Walk, $"{edge.name}: hands are free");
            walk.For(2f, walk.By(hand.person, 1f));
            walk.For(20f, walk.By(hand.person, 1f));
            var greeted = walk.sent.FindIndex(s => s.kind == (int)TalkKind.Greeting && s.person == hand.person);
            Assert.Greater(greeted, walk.sent.FindIndex(s => s.kind == TalkSent.HandOut), edge.name);
            Assert.IsNotEmpty(walk.Words(walk.sent[greeted]) ?? walk.sent[greeted].Said(walk.talk.folk, Vector2.zero, Told.settings).gesture, edge.name);
            Assert.AreEqual(1, walk.sent.Count(s => s.kind == TalkSent.HandOut && s.about == e), $"{edge.name}: once a day");
        }
    }

    [Test]
    public void WhereTheRopeIsHeldOldIsmerListensAFewStepsOn()
    {
        foreach (var hour in Kept)
        {
            var clear = PeakTold.ClearOfTheRope(hour);
            Assert.AreEqual(hour.Count, clear.Count, "nobody is lost");
            var at = clear.Single(p => p.who.number == PeakTold.Ismer).who.at;
            Assert.Greater((at - PeakHanging.RopeEdge).magnitude, PeakTold.RopeClear);
            Assert.IsTrue(clear.Where(p => p.who.number != PeakTold.Ismer).All(p => (p.who.at - at).magnitude > 1.2f), "and stands in nobody");
            Assert.IsTrue(PeakWays.All.Any(w => w.name == PeakWays.MarketWay && Mathf.Abs(w.line[0].z - at.z) < w.half && at.x < w.line[0].x && at.x > w.line[^1].x), "on the market's own rock");
        }
    }

    [Test]
    public void AHandNobodyTakesSinksAgain()
    {
        var walk = new Walk(10f);
        var at = Told.edges[0].at + Corner;
        var stands = new Hearer { id = 0, at = new Vector2(at.x - 1.5f, at.z - 2f), high = at.y, facing = Vector2.up };
        walk.For(20f, stands);
        Assert.AreEqual(1, walk.sent.Count(s => s.kind == TalkSent.HandOut));
        Assert.AreEqual(1, walk.sent.Count(s => s.kind == TalkSent.HandBack));
        Assert.IsNull(walk.talk.Held);
    }

    [Test]
    public void NobodyIsSpokenToThroughAFloor()
    {
        var walk = new Walk(10f);
        walk.For(20f, walk.By(PeakTold.Asp, raised: true, high: -12f));
        Assert.IsFalse(walk.sent.Any(s => s.person == PeakTold.Asp), "she sits twelve metres overhead");
        for (int i = 0; i < walk.people.Length; i++)
            if (walk.people[i].here) Assert.IsNotEmpty(walk.Ask(i), Told.people[i].name);
    }

    [Test]
    public void ByNightOnlyThoseWhoWatchAreOutAndAtNoonTheyRest()
    {
        int Out(float hour) => Stood(hour).Count(p => p.here);
        Assert.AreEqual(5, Out(1f));
        Assert.That(Out(4.5f), Is.InRange(8, 14));
        Assert.AreEqual(32, Out(10f));
        Assert.AreEqual(31, Out(18f));
        Assert.That(Out(22f), Is.InRange(8, 13));
        Assert.IsTrue(Stood(1f)[PeakTold.Seld].here && Stood(1f)[PeakTold.Ebba].here, "somebody watches, and the blue door is open");
        Assert.AreEqual(PlacePose.Floor, Stood(12.5f)[PeakTold.Tamsa].pose);
        Assert.AreEqual(PlacePose.Work, Stood(10f)[PeakTold.Tamsa].pose);
        Assert.AreEqual(PlacePose.Walk, Stood(12.5f)[PeakTold.Vey].pose);
        for (float hour = 0f; hour < 24f; hour += 0.25f)
            foreach (var p in Told.day.Folk(Told.day.PartAt(hour), Kept)) Assert.Less(p.who.number, Told.people.Length);
    }

    [Test]
    public void RainAtSeaIsNoRainUpHereAndTheStormIsUnderThem()
    {
        var walk = new Walk(18f) { sign = TalkSign.Rain };
        walk.Ask(PeakTold.Seld);
        Assert.AreEqual(TalkSign.Fair, walk.talk.round.sign);
        walk = new Walk(18f) { sign = TalkSign.Storm };
        var said = walk.Ask(PeakTold.Corm);
        Assert.IsTrue(walk.sent.Any(s => s.kind == (int)TalkKind.Weather) || said.Any(w => w.Contains("thunder")), string.Join("|", said));
    }

    [Test]
    public void WhoCameByTheBasketStoodOnTheLipOrFellIsSpokenToOfIt()
    {
        foreach (var (deed, who, words) in new[] { ("basket", PeakTold.Dorr, "+basket"), ("fell", PeakTold.Mina, "+fell") })
        {
            var walk = new Walk(10f);
            walk.talk.Did(deed, walk.now);
            var said = walk.Ask(who);
            var lines = CityVoice.Of("peak").says.Where(l => l.StartsWith(words)).Select(l => l.Substring(l.IndexOf(':') + 2)).ToList();
            Assert.IsTrue(said.Any(lines.Contains), $"{deed}: {string.Join("|", said)}");
        }
        var lip = new Walk(10f);
        var at = Told.lookout + Corner;
        lip.For(1f, new Hearer { id = 0, at = new Vector2(at.x, at.z), high = at.y, facing = Vector2.up });
        Assert.IsTrue(lip.book.Has("lip"));
    }

    [Test]
    public void AskedWithAnOpenHandTheyShowTheWay()
    {
        var walk = new Walk(10f);
        walk.For(1f);
        walk.For(12f, walk.By(PeakTold.Ismer, raised: true));
        var h = walk.By(PeakTold.Ismer);
        h.handOut = true;
        var lift = Told.spots.First(s => s.kind == TalkSpotKind.Quay).at + new Vector2(Corner.x, Corner.z);
        h.facing = (lift - h.at).normalized;
        walk.For(10f, h);
        var way = walk.sent.FirstOrDefault(s => s.kind == (int)TalkKind.Way);
        Assert.AreEqual((int)TalkKind.Way, way.kind, "no way told");
        string said = way.Said(walk.talk.folk, new Vector2(walk.people[PeakTold.Ismer].at.x, walk.people[PeakTold.Ismer].at.z), Told.settings).words;
        StringAssert.Contains("lank street", said);
        TestContext.Out?.WriteLine(said);
    }

    [Test]
    public void WhoIsLiftedOutToTurnLeavesTheRestAsTheyWere()
    {
        var place = PlaceList.Find(PeakHanging.Key);
        var made = new TownFolkMade(place, Told.day.Folk(2, Kept), true);
        Assert.AreEqual(32, made.from.Count);
        int k = made.from.FindIndex(f => f.who.number == PeakTold.Orrel);
        var own = made.Own(k);
        Assert.AreEqual(made.still.triangles.Count, made.Without(new[] { PeakTold.Orrel }).Count + own.triangles.Count);
        var who = made.from[k].who;
        var again = Quaternion.Euler(0f, who.turn, 0f) * own.vertices[0] + who.at;
        Assert.Less((again - made.still.vertices[made.from[k].vertices]).magnitude, 1e-3f);
        Assert.IsTrue(made.handsOut.ContainsKey(PeakTold.Orrel));
        Assert.IsFalse(made.handsOut.ContainsKey(PeakTold.Corm), "who sits stays seated");
        Assert.IsTrue(made.handsOut[PeakTold.Orrel].uvs.All(u => u.x > 0f && u.x < 1f));
        var plain = new TownFolkMade(place, Told.day.Folk(2, Kept));
        Assert.AreEqual(0, plain.handsOut.Count);
        Assert.AreEqual(plain.still.vertices.Count, made.still.vertices.Count);
    }

    [Test]
    public void TheSevenPartsOfTheMountainsDayAreSmall()
    {
        var place = PlaceList.Find(PeakHanging.Key);
        var parts = Enumerable.Range(0, Told.day.parts.Length).Select(i => new TownFolkMade(place, Told.day.Folk(i, Kept), true)).ToArray();
        long corners = parts.Sum(p => p.still.vertices.Count + (long)p.walkers.Sum(w => w.steps.Sum(k => k.vertices.Count)));
        Assert.Less(corners * 32 / 1e6, 16.0, "megabytes");
    }

    static IReadOnlyList<TownPerson>[] InTheCave()
    {
        TownPerson One(Vector3 at, int who, string act, int own, PlacePose pose = PlacePose.Stand) => new(new PlacePerson(at, 0f, pose, HollowWardrobe.Number(who, act, own), who is 3 or 9 ? 1.2f : 1.66f, null, who is 6 or 10 or 11));
        int Body(int i) => HollowTold.Named[i].age switch { AgeBand.Child => 3, AgeBand.Old => 6, _ => i == HollowTold.Noon ? 0 : 1 };
        var all = Enumerable.Range(0, HollowTold.Named.Length).Select(i => One(HollowTold.Named[i].at, Body(i), i % 2 == 1 ? "hands in the lap, on a seat" : "talking, standing", 40 + i, i % 2 == 1 ? PlacePose.Sit : PlacePose.Stand)).ToList();
        for (int k = 0; k < 160; k++) all.Add(One(new Vector3(-120f + k * 1.5f, 1.6f, 200f), k % 5 == 0 ? 6 : 4, "listening, standing", 200 + k));
        all.AddRange(HollowTold.Of(new IReadOnlyList<TownPerson>[] { all, all, all }).edges.Select((e, k) => One(e.at + new Vector3(1.5f, 0f, 1.5f), 4, "talking, standing", 500 + k)));
        var walks = new TownPerson(new PlacePerson(new Vector3(8f, 12f, 80f), 0f, PlacePose.Walk, 1 + 12 * 3, 1.66f), new[] { new Vector3(8f, 12f, 80f), new Vector3(20f, 12f, 80f) });
        all.Add(walks);
        return new IReadOnlyList<TownPerson>[] { all, all, all };
    }

    [Test]
    public void InTheCaveTheTwentyFourAreFoundWhereTheyStandAndEverybodyHasANumber()
    {
        var kept = InTheCave();
        var told = HollowTold.Of(kept);
        Assert.AreEqual(HollowTold.Named.Length, PeopleLines.Count(told.cast));
        Assert.AreEqual(kept[0].Count, told.people.Length);
        CollectionAssert.AllItemsAreUnique(kept[0].Select(p => told.ids(p.who, p.Walks)));
        for (int i = 0; i < HollowTold.Named.Length; i++) Assert.AreEqual(i, told.ids(kept[0][i].who, false), HollowTold.Named[i].name);
        var folk = TownTalking.PeopleOf(told, Corner, kept);
        for (int i = 0; i < HollowTold.Named.Length; i++) Assert.AreEqual((HollowTold.Named[i].name, HollowTold.Named[i].age), (folk.people[i].name, folk.people[i].age));
        var lines = File.ReadAllLines(Path.Combine(Root, "docs/design/cities/hollow/says/town.txt")).Where(l => l.StartsWith("== ")).Select(l => l.Split(' ')[2]);
        CollectionAssert.AreEqual(HollowTold.Named.Select(n => n.name), lines);
    }

    [Test]
    public void InTheCaveNobodySaysWhatIsNotSaidThereAndTheLightIsOnlySpokenOfWhileItFalls()
    {
        var v = CityVoice.Of("hollow");
        var folk = TownTalking.PeopleOf(HollowTold.Of(InTheCave()), Corner, InTheCave()).people;
        var all = folk.Take(HollowTold.Named.Length).SelectMany(p => PeopleLines.Of("hollow-town", p.index).Select(t => (p.name, line: SpokenLine.Read(t, 0)))).Concat(v.says.Select(t => (name: "anybody", line: SpokenLine.Read(t, 0)))).ToList();
        foreach (var (name, line) in all)
        {
            Assert.LessOrEqual(line.words.Length, 104, $"{name}: {line.words}");
            Assert.LessOrEqual(System.Text.RegularExpressions.Regex.Matches(System.Text.RegularExpressions.Regex.Replace(line.words.Replace("...", ""), "^No[.!] ", ""), @"[.?!]+(\s|$)").Count, line.words.Length < 60 ? 3 : 2, $"{name}: {line.words}");
            foreach (var w in v.never) Assert.IsFalse(TalkWords.HasWord(line.words, w), $"{name} never says \"{w}\": {line.words}");
        }
        CollectionAssert.IsEmpty(all.Where(l => !l.line.bye && !l.line.hello).GroupBy(l => l.line.words).Where(g => g.Count() > 1).Select(g => g.Key));
        CollectionAssert.IsEmpty(all.Where(l => l.name == "Nib" || l.name == "Pebble" || l.name == "Lint").Where(l => !System.Text.RegularExpressions.Regex.IsMatch(l.line.words, @"\bNo\b")).Select(l => l.line.words));
        Assert.AreEqual(SpokenPart.Noon, HollowTold.PartAt(12f));
        Assert.AreEqual(SpokenPart.Evening, HollowTold.PartAt(14f), "the Light is over, and lids are up");
        Assert.AreEqual(SpokenPart.Night, HollowTold.PartAt(23f));
        Assert.AreEqual(SpokenPart.Night, HollowTold.PartAt(3f));
        using var page = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "tools/walk-page/Talk/words.json")));
        var said = all.Select(l => l.line.words).Concat(v.greetings).Concat(v.leaveTakings).Concat(v.sayings).ToHashSet();
        var its = page.RootElement.GetProperty("hollow").EnumerateObject().Where(p => p.Name is not ("asleep" or "out" or "spots" or "voice" or "way" or "side")).SelectMany(p => Texts(p.Value));
        CollectionAssert.IsEmpty(its.Where(t => !said.Contains(t)), "written for its page and said by nobody here");
    }

    static IEnumerable<string> Texts(JsonElement e) => e.ValueKind switch
    {
        JsonValueKind.String => new[] { e.GetString() },
        JsonValueKind.Array => e.EnumerateArray().SelectMany(Texts),
        JsonValueKind.Object => e.EnumerateObject().SelectMany(p => Texts(p.Value)),
        _ => new string[0],
    };

    [Test]
    public void InTheCaveAStrangerIsAskedForTheirLight()
    {
        var kept = InTheCave();
        var told = HollowTold.Of(kept);
        var asked = new List<string>();
        var book = new SpokenBook();
        for (int e = 0; e < told.edges.Length; e++)
        {
            var folk = TownTalking.PeopleOf(told, Corner, kept);
            var talk = new TownTalking(told, folk, book);
            var people = new TownStoodOne[told.people.Length];
            foreach (var p in told.day.Folk(1, kept, told.ids)) people[told.ids(p.who, p.Walks)] = new TownStoodOne { at = p.who.at + Corner, pose = p.who.pose, tall = p.who.tall, here = true, walks = p.Walks };
            var at = told.edges[e].at + Corner;
            double now = told.settings.TimeOf(4, 9f) - Warmth.DaysEast(World.Of(folk.town.centre).x) * told.settings.daySeconds;
            var sent = new List<TalkSent>();
            Vector3 stands = at;
            for (int k = 0; k < 60; k++, now += Step)
            {
                sent.AddRange(talk.Decide(now, people, new[] { new Hearer { id = 0, at = new Vector2(stands.x, stands.z), high = stands.y, facing = Vector2.up } }, TalkSign.Fair, Corner));
                if (talk.Held is { } h) stands = people[h.who].at + new Vector3(1f, 0f, 0f);
            }
            Assert.AreEqual(1, sent.Count(s => s.kind == TalkSent.HandOut && s.about == e), told.edges[e].name);
            var first = sent.First(s => s.IsLine);
            Assert.AreEqual((int)TalkKind.Own, first.kind, told.edges[e].name);
            asked.Add(first.Said(folk, Vector2.zero, told.settings).words);
        }
        CollectionAssert.AllItemsAreUnique(asked, "another says it another way");
        StringAssert.IsMatch("light|mine|Light", string.Join("|", asked));
        TestContext.Out?.WriteLine(string.Join("\n", asked));
    }

    [Test]
    public void AfterLidsDownOneInFiveIsAboutInTheCaveAndTheSmithIsNot()
    {
        var kept = InTheCave();
        var told = HollowTold.Of(kept);
        int[] Out(float hour) => told.day.Folk(told.day.PartAt(hour), kept, told.ids).Select(p => told.ids(p.who, p.Walks)).ToArray();
        CollectionAssert.AreEquivalent(Out(23f), Out(3f));
        CollectionAssert.DoesNotContain(Out(3f), HollowTold.Ember);
        CollectionAssert.IsSubsetOf(new[] { HollowTold.Wick, HollowTold.Umber, HollowTold.Hush, HollowTold.Fennel }, Out(3f));
        Assert.That(Out(3f).Length / (float)Out(9f).Length, Is.InRange(0.12f, 0.35f));
        CollectionAssert.AllItemsAreUnique(Out(3f));
        CollectionAssert.AllItemsAreUnique(Out(9f));
    }
}
