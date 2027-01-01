// Two friends in one world (SameWorld): every switch of the command line and every new part is sorted in exactly one place, so a new one cannot be forgotten; what differs is told in plain words with how to start the same, short enough for the network to carry; and a game started again as the host's was has the host's world, keeps its own picture, joins, and takes nothing from the host but the names it knows.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class SameWorldTests
{
    static string[] Game(params string[] args) => AllNew.Given(new[] { "Boat.exe" }.Concat(args).ToArray());

    static string World(params string[] args) => SameWorld.Of(Game(args));

    static string Started(params string[] args) => SameWorld.Started(Game(args), Game(args).Contains(SameWorld.MadeIslands));

    [Test, Category("Smoke")]
    public void EverySwitchIsSortedInOnePlace()
    {
        foreach (var s in CommandLine.Switches) Assert.AreEqual(1, SameWorld.PlacesOf(s.name, s.owner), $"{s.name}: put it in one list of World/SameWorld.cs: does it change the world, its people, what things do or where they stand, or only a picture?");
        foreach (var p in AllNew.Parts) Assert.AreEqual(1, SameWorld.PlacesOf(p.flag), p.flag);
        Assert.AreEqual(0, SameWorld.PlacesOf("-no-such-switch", "sky"), "a new switch is in none until it is put there");
    }

    [Test]
    public void NothingIsSortedThatIsNoSwitch()
    {
        var known = CommandLine.Switches.Select(s => s.name).Concat(AllNew.Parts.Select(p => p.flag)).ToHashSet();
        foreach (var name in SameWorld.Same.Select(s => s.flag).Concat(new[] { SameWorld.TheHosts, SameWorld.Picture, SameWorld.MyOwn, SameWorld.Shorthand }.SelectMany(l => l).Select(n => "-" + n)))
            Assert.IsTrue(known.Contains(name) || known.Contains(name.Substring(1)), name);
    }

    [Test]
    public void EveryNewPartButALookOrTheHostsMustBeTheSame()
    {
        var free = new[] { "-slow-sun", "-storms-at-home", "-beach", "-cut-leaves", "-home-fall", "-soft-flames", "-warm-ahead", "-trodden-ground", "-made-islands", "-song", "-town-nights", "-ears", "-far-sights", "-hand-shown", "-helm-shown", "-many-stars", "-keeps-itself", "-sail-tucked", "-oars-where-to", "-storm-on-the-sea", "-running-sand", "-ground-underfoot", "-dark-nights", "-after-the-rain", "-low-haze" };
        CollectionAssert.AreEquivalent(free, AllNew.Parts.Select(p => p.flag).Where(f => SameWorld.Same.All(s => s.flag != f)));
    }

    [Test]
    public void TheWorldIsTheSameHoweverItWasTyped()
    {
        string all = World("-all-new");
        Assert.AreEqual(all, World(AllNew.Parts.Select(p => p.flag).Reverse().ToArray()));
        Assert.AreEqual(all, World("-all-new", "-all-looks", "-cloud-fluff", "0", "-detail", "2"));
        Assert.AreNotEqual(all, World("-all-new", "-not", "talk"));
        Assert.AreEqual("", World());
        Assert.AreEqual("", World("-made-islands", "-start-hour", "15", "-all-looks", "-net-version", "9"));
        Assert.AreNotEqual(World("-town", "bone"), World("-town", "salt"), "another town is another world");
    }

    [Test]
    public void SquaresWithOtherStallsAndOtherPeopleAreAnotherWorld() => StringAssert.Contains("squares", SameWorld.Differs(World("-squares-lived-in"), World()) ?? "nothing differs");

    [TestCase("-sleeping-hill", "near", "")]
    [TestCase("-sleeping-hill", "near", "beach")]
    [TestCase("-town-storm", "8@200:0.5", "3@90:1")]
    [TestCase("-three-cities", "near", "far")]
    public void AWordThatPutsAThingElsewhereIsComparedAndComesWithTheHostsWorld(string flag, string hosts, string mine)
    {
        string host = World(flag, hosts), own = mine.Length > 0 ? World(flag, mine) : World(flag);
        StringAssert.Contains("(" + hosts + ")", SameWorld.Differs(host, own) ?? "nothing differs");
        var like = SameWorld.Told(SameWorld.Refusal(host, own)).hosts;
        Assert.AreEqual(host, SameWorld.Of(AllNew.Given(SameWorld.StartedLike(new[] { "Boat.exe", flag, mine }, like, "BCD678", false).Prepend("Boat.exe").ToArray())));
    }

    [TestCase(new[] { "-all-new" }, "-all-new")]
    [TestCase(new[] { "-all-new", "-not", "talk", "animals-ashore" }, "-all-new -not talk animals-ashore")]
    [TestCase(new[] { "-all-new", "-not", "village-weather" }, "-all-new -not village-weather")]
    [TestCase(new[] { "-all-new", "-song-in-pieces", "34" }, "-all-new -song-in-pieces 34")]
    [TestCase(new[] { "-all-new", "-town", "bone" }, "-all-new -town bone")]
    [TestCase(new[] { "-cay-made" }, "-cay-made")]
    [TestCase(new[] { "-made-islands", "-island-homes" }, "-island-homes -made-islands")]
    [TestCase(new string[0], "")]
    public void HowToStartTheSameIsSentTheShortWay(string[] hosts, string how) => Assert.AreEqual(how, SameWorld.InShort(Started(hosts)));

    [TestCase(new[] { "-all-new" }, "")]
    [TestCase(new[] { "-all-new", "-not", "talk", "animals-ashore" }, "-not talk animals-ashore")]
    [TestCase(new[] { "-all-new", "-town", "bone" }, "-town bone")]
    [TestCase(new[] { "-cay-made" }, "-nothing-new -cay-made")]
    [TestCase(new string[0], "-nothing-new")]
    public void WhatOneTypesForItStartsThatWorldInABuild(string[] hosts, string typed)
    {
        Assert.AreEqual(typed, SameWorld.HowToType(Started(hosts)));
        var build = AllNew.Started(new[] { "Boat.exe" }.Concat(typed.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries)).ToArray(), true);
        Assert.AreEqual(Started(hosts), SameWorld.Started(build, System.Array.IndexOf(build, SameWorld.MadeIslands) >= 0));
    }

    [Test]
    public void TwoFriendsWithDifferentSwitchesInTwoBuildsAreToldAndStartAgainAsOne()
    {
        string[] Build(params string[] typed) => AllNew.Started(new[] { "Boat.exe" }.Concat(typed).ToArray(), true);
        string Of(string[] given) => SameWorld.Started(given, System.Array.IndexOf(given, SameWorld.MadeIslands) >= 0);
        Assert.IsNull(SameWorld.Refusal(Of(Build()), SameWorld.Of(Build())), "nobody typed anything");
        Assert.IsNull(SameWorld.Refusal(Of(Build()), SameWorld.Of(Build("-not", "beach", "town-nights"))), "the picture is each player's own");
        foreach (var (hosts, mine) in new[] { (Build(), Build("-nothing-new")), (Build("-nothing-new"), Build()), (Build("-not", "people"), Build()), (Build(), Build("-not", "people", "beach")) })
        {
            var (said, like) = SameWorld.Told(SameWorld.Refusal(Of(hosts), SameWorld.Of(mine)));
            StringAssert.StartsWith("You would not see the same world: ", said);
            var again = Build(SameWorld.StartedLike(mine, like, "BCD678", false).ToArray());
            Assert.AreEqual(SameWorld.Of(hosts), SameWorld.Of(again), said);
            Assert.AreEqual(System.Array.IndexOf(mine, "-beach") >= 0, System.Array.IndexOf(again, "-beach") >= 0, "one's own picture is kept");
        }
    }

    [Test, Category("Smoke")]
    public void WhatDiffersIsToldInOneSentenceWithHowToStartTheSame()
    {
        Assert.IsNull(SameWorld.Refusal(Started("-all-new"), World("-all-new")));
        Assert.IsNull(SameWorld.Refusal(Started("-made-islands"), World()), "the host's made islands are followed");
        Assert.AreEqual("You would not see the same world: your friend's game has the people and the people's talk, and yours has not.", SameWorld.Differs("-people -talk", ""));
        Assert.AreEqual("You would not see the same world: your game has the animals, and your friend's has not.", SameWorld.Differs("", "-animals-ashore"));
        Assert.AreEqual("You would not see the same world: your friend's game has a town in the sea (bone), and yours has a town in the sea (salt).", SameWorld.Differs("-town bone", "-town salt"));
        StringAssert.IsMatch(@"has the new island to wake on, the lamp at the camp on the island to wake on and \d+ other things, and yours has not\.$", SameWorld.Differs(World("-all-new"), ""));
        var (said, hosts) = SameWorld.Told(SameWorld.Refusal(Started("-all-new"), World()));
        StringAssert.EndsWith($"To join, choose \"{SameWorld.StartAgain}\" below, or start Boat yourself with nothing after its name.", said);
        StringAssert.DoesNotContain("#", said);
        Assert.AreEqual(Started("-all-new"), hosts);
        Assert.AreEqual("", SameWorld.Told(SameWorld.Refusal("", World("-all-new"))).hosts, "a host with nothing switched on");
        Assert.AreEqual(("This crew is full.", (string)null), SameWorld.Told("This crew is full."));
    }

    [Test]
    public void WhatIsToldIsShortEnoughForTheNetwork()
    {
        var every = SameWorld.Same.SelectMany(s => s.takesValue ? new[] { s.flag, new string('x', 40) } : new[] { s.flag }).ToArray();
        foreach (var hosts in new[] { every, Game("-all-new"), Game(), Game("-all-new", "-not", "people", "talk", "raft-made", "ship-made") })
            foreach (var mine in new[] { every, Game("-all-new"), Game() })
                Assert.LessOrEqual(SameWorld.Refusal(SameWorld.Started(hosts, true), SameWorld.Of(mine))?.Length ?? 0, SameWorld.MostSaid);
    }

    static string[] StartFile(string file)
    {
        var at = new System.IO.DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!System.IO.Directory.Exists(System.IO.Path.Combine(at.FullName, "unity", "Assets"))) at = at.Parent;
        string start = System.IO.File.ReadAllLines(System.IO.Path.Combine(at.FullName, "docs/work/reviews/seventh-build/folder", file)).Single(l => l.StartsWith("start "));
        return AllNew.Started(CitySwitches.Given(start.Split('"')[4].Split(' ', System.StringSplitOptions.RemoveEmptyEntries).TakeWhile(w => w != "-save-folder").Prepend("Boat.exe").ToArray()), true);
    }

    static readonly string[] StartFiles = { "1 The whole game.cmd", "2 The castle town.cmd", "3 The castle island.cmd", "4 The Valley Island river.cmd", "5 The city above the clouds.cmd", "6 The city in the cave.cmd", "7 The city under the sea.cmd", "8 The rocks at sea.cmd", "9 Two evenings at home.cmd", "10 The great fall.cmd", "11 A great city.cmd", "12 The plank walk.cmd", "13 The dam and its lake.cmd" };

    [Test]
    public void WhoeverStartedAnotherFileOfTheFolderOrTheGameItselfIsHandedTheHostsWorldAndMayStartAgainInIt()
    {
        var games = StartFiles.ToDictionary(f => f, StartFile);
        games["Boat.exe alone"] = AllNew.Started(new[] { "Boat.exe" }, true);
        games["the game of before"] = AllNew.Started(new[] { "Boat.exe", AllNew.Nothing }, true);
        foreach (var (host, hosts) in games)
            foreach (var (friend, mine) in games)
            {
                string started = SameWorld.Started(hosts, true), refused = SameWorld.Refusal(started, SameWorld.Of(mine));
                if (SameWorld.Of(hosts) == SameWorld.Of(mine)) continue;
                Assert.IsNotNull(refused, $"{friend} is let in by {host}");
                var (said, like) = SameWorld.Told(refused);
                Assert.IsNotNull(like, $"{friend} joining {host} has no way to start the same");
                StringAssert.Contains(SameWorld.StartAgain, said);
                Assert.LessOrEqual(System.Text.Encoding.Unicode.GetByteCount(refused), 1296);
                var again = AllNew.Started(CitySwitches.Given(new[] { "Boat.exe" }.Concat(SameWorld.StartedLike(mine, like, "BCD678", false)).ToArray()), true);
                Assert.AreEqual(SameWorld.Of(hosts), SameWorld.Of(again), $"{friend} started again as {host}");
            }
    }

    [Test]
    public void FilesOfOneFolderThatHaveAnotherCityAreAnotherWorld()
    {
        foreach (string one in StartFiles.Skip(4).Take(3))
            foreach (string other in StartFiles.Skip(4).Take(3).Where(o => o != one))
                Assert.IsNotNull(SameWorld.Differs(SameWorld.Of(StartFile(one)), SameWorld.Of(StartFile(other))), $"{one} and {other}");
    }

    [Test]
    public void AGameStartedAgainHasTheHostsWorldAndItsOwnPictureAndJoins()
    {
        string hosts = Started("-all-new", "-town", "bone");
        foreach (var mine in new[] { Game("-cay-made", "-town", "salt", "-detail", "0", "-new-game", "-host-online"), Game("-all-new", "-not", "beach", "-detail", "0"), Game("-made-islands", "-detail", "0", "-join-code", "XXXXXX", "-started-new") })
        {
            var again = new[] { "Boat.exe" }.Concat(SameWorld.StartedLike(mine, hosts, "BCD678", false)).ToArray();
            Assert.AreEqual(World("-all-new", "-town", "bone"), SameWorld.Of(AllNew.Given(again)));
            CollectionAssert.Contains(again, SameWorld.MadeIslands);
            foreach (var gone in new[] { "-new-game", "-started-new", "-host-online", "salt", "XXXXXX", "-all-new" }) CollectionAssert.DoesNotContain(again, gone);
            Assert.AreEqual("0", again[System.Array.IndexOf(again, "-detail") + 1]);
            CollectionAssert.AreEqual(new[] { "-join-code", "BCD678" }, again.Skip(again.Length - 2));
            Assert.AreEqual(again.Length, again.Where((a, i) => !a.StartsWith("-") || System.Array.IndexOf(again, a) == i).Count(), "no switch twice");
        }
        var plain = SameWorld.StartedLike(Game("-all-new"), "", "192.168.1.20", true);
        Assert.AreEqual("", SameWorld.Of(plain.ToArray()));
        CollectionAssert.AreEqual(new[] { "-join-address", "192.168.1.20" }, plain.Skip(plain.Count - 2));
    }

    [Test]
    public void AHostCanHandOverNothingButTheNamesOfItsWorld()
    {
        var hosts = SameWorld.Told("Anything.\n#-people -save-folder C:/else -town \"a&b\" -town --x -quit-by-menu 1 ; rm").hosts;
        Assert.AreEqual("-people -town", hosts);
        CollectionAssert.AreEqual(new[] { AllNew.Nothing, "-people", "-town" }, SameWorld.StartedLike(new[] { "Boat.exe" }, hosts, "a b\" -x", false));
    }
}
