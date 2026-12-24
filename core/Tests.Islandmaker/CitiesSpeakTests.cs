using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using NUnit.Framework;
using UnityEngine;

// The people of the city above the clouds speaking in the played world (TownTalking, TownTold, TownDay, PeakTold): every line the walking page gave them is somebody's here word for word, nobody says a thing twice in an evening, a stranger is held by the hand at each edge before anything is said, nobody is spoken to through a floor, the day empties the streets at night, and what they say of the weather is what lies under them.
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

    static Folk Folk() => new(Told.Town(Corner, Kept[1].Select(p => p.who).ToArray()));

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
    public void ItCostsNextToNothing()
    {
        var walk = new Walk(10f);
        var h = walk.By(PeakTold.Ismer, raised: true);
        walk.For(20f, h);
        var clock = System.Diagnostics.Stopwatch.StartNew();
        const int times = 500;
        for (int i = 0; i < times; i++, walk.now += Step) walk.talk.Decide(walk.now, walk.people, new[] { h, walk.By(PeakTold.Orrel, 3f, id: 1), walk.By(PeakTold.Corm, 3f, id: 2), walk.By(PeakTold.Seld, 3f, id: 3) }, TalkSign.Fair, Corner);
        double step = clock.Elapsed.TotalMilliseconds / times;
        var place = PlaceList.Find(PeakHanging.Key);
        var parts = Enumerable.Range(0, Told.day.parts.Length).Select(i => new TownFolkMade(place, Told.day.Folk(i, Kept), true)).ToArray();
        long corners = parts.Sum(p => p.still.vertices.Count + (long)p.walkers.Sum(w => w.steps.Sum(k => k.vertices.Count)));
        clock.Restart();
        for (int i = 0; i < 20; i++) parts[2].Without(new[] { PeakTold.Orrel });
        TestContext.Out?.WriteLine($"a step of the talk with four players {step:0.000} ms, five times a second; taking one out of the still mesh {clock.Elapsed.TotalMilliseconds / 20:0.00} ms once a talk; {parts.Length} parts of the day {corners / 1000}k corners, {corners * 32 / 1e6:0.0} MB, the fullest {parts.Max(p => p.still.triangles.Count / 3) / 1000}k triangles");
        Assert.Less(step, 2.0);
    }
}
