// A join on another version is refused, naming both (B336), and one that makes another world, saying what differs (SameWorld).
using NUnit.Framework;

public class NetVersionTests
{
    [Test, Category("Smoke")]
    public void TheSameVersionJoinsAnotherIsRefusedNamingBoth()
    {
        Assert.IsNull(NetVersion.Refusal("0.0.13", NetVersion.Of(NetVersion.Data("0.0.13"))));
        var why = NetVersion.Refusal("0.0.13", NetVersion.Of(NetVersion.Data("0.0.12")));
        StringAssert.Contains("0.0.13", why);
        StringAssert.Contains("0.0.12", why);
        StringAssert.Contains("Start Boat again to update", why);
        StringAssert.Contains("unknown", NetVersion.Refusal("0.0.13", NetVersion.Of(null)));
    }

    [Test, Category("Smoke")]
    public void TwoBuildsOfOneVersionWithOtherLandAreRefusedInWordsAndNeverLetIn()
    {
        string evening = NetNumber.Named("0.0.14", "1f2e3d4c"), night = NetNumber.Named("0.0.14", "99aabbcc"), editor = NetNumber.Named("0.0.14");
        var why = NetVersion.Refusal(evening, "-people", NetVersion.Data(night, "-people"));
        StringAssert.Contains("not the same copy", why);
        StringAssert.DoesNotContain("99aabbcc", why);
        StringAssert.Contains("not the same copy", NetWords.VersionRefusedHere(night, evening));
        Assert.IsNull(NetVersion.Refusal(evening, "-people", NetVersion.Data(evening, "-people")));
        Assert.IsNull(NetVersion.Refusal(evening, "-people", NetVersion.Data(editor, "-people")), "one that cannot say is let in");
        Assert.IsNull(NetVersion.Refusal(editor, "-people", NetVersion.Data(evening, "-people")));
        var older = NetVersion.Refusal(evening, "-people", NetVersion.Data("0.0.13", "-people"));
        StringAssert.Contains("you have 0.0.13.", older);
        StringAssert.DoesNotContain("built", older);
        StringAssert.StartsWith("A friend on Boat 0.0.13 could not join", NetWords.VersionRefusedHere("0.0.13", evening));
    }

    [Test, Category("Smoke")]
    public void AnotherWorldIsRefusedSayingWhatDiffersAndHowToStartTheSame()
    {
        Assert.IsNull(NetVersion.Refusal("0.0.14", "-people -made-islands", NetVersion.Data("0.0.14", "-people")));
        Assert.IsNull(NetVersion.Refusal("0.0.14", "", NetVersion.Data("0.0.14")));
        var why = NetVersion.Refusal("0.0.14", "-people -talk", NetVersion.Data("0.0.14"));
        StringAssert.Contains("your friend's game has the people", why);
        StringAssert.Contains("-people -talk", why);
        StringAssert.Contains("the other islands' own woods", NetVersion.Refusal("0.0.14", "", NetVersion.Data("0.0.14", "-island-plants")));
        StringAssert.Contains("Start Boat again to update", NetVersion.Refusal("0.0.14", "-people", NetVersion.Data("0.0.13", "-people")), "another version is said first");
    }

    [Test]
    public void AFriendWithTheOldVersionReadsAShortLineAndNotEveryPartByName()
    {
        string sent = SameWorld.Sent(AllNew.Started(new[] { "Boat.exe" }, true));
        string old = System.Text.Encoding.UTF8.GetString(NetVersion.Data("0.0.14", sent));
        string said = $"The host plays version 0.0.13; this game is version {old}. Both must be the same.";
        Assert.Less(said.Length, 110, said);
    }

    [TestCase("-all-new")]
    [TestCase("-all-new", "-not", "talk", "animals-ashore")]
    [TestCase("-all-new", "-not", "made-islands")]
    [TestCase("-all-new", "-song-in-pieces", "34", "-town", "bone")]
    [TestCase("-people", "-trade")]
    [TestCase()]
    public void WhatIsSentTheShortWayIsTheSameWorld(params string[] typed)
    {
        var given = AllNew.Given(typed);
        Assert.AreEqual(SameWorld.Of(given), SameWorld.Read(SameWorld.Sent(given)));
        Assert.IsNull(NetVersion.Refusal("0.0.14", SameWorld.Started(given, false), NetVersion.Data("0.0.14", SameWorld.Sent(given))));
    }

    [Test]
    public void WithNothingSwitchedOnTheDataIsTheVersionAloneAsAnOlderGameSendsIt()
    {
        CollectionAssert.AreEqual(System.Text.Encoding.UTF8.GetBytes("0.0.14"), NetVersion.Data("0.0.14", ""));
        var both = NetVersion.Data("0.0.14", "-people -talk");
        Assert.AreEqual("0.0.14", NetVersion.Of(both));
        Assert.AreEqual("-people -talk", NetVersion.WorldOf(both));
        Assert.AreEqual("", NetVersion.WorldOf(null));
    }

    static string Scripts([System.Runtime.CompilerServices.CallerFilePath] string file = "") => System.IO.Path.Combine(System.IO.Path.GetDirectoryName(file), "../../unity/Assets/Boat/Scripts");

    static string WhatTheNetworkSays()
    {
        var said = new System.Collections.Generic.List<string>();
        foreach (var path in System.IO.Directory.GetFiles(System.IO.Path.Combine(Scripts(), "Net"), "*.cs"))
        {
            string text = System.IO.File.ReadAllText(path), of = System.IO.Path.GetFileNameWithoutExtension(path);
            foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(text, @"\[Rpc\((?<to>[^\]]*)\)\]\s*(public )?void (?<what>\w+\([^)]*\))|(?<what>Network(Variable|List)<[^;=]*)[;=]")) said.Add($"{of} {m.Groups["to"].Value} {m.Groups["what"].Value.Trim()}");
        }
        said.Sort(System.StringComparer.Ordinal);
        return string.Join("\n", said);
    }

    [Test]
    public void WhoeverChangesWhatTheNetworkSaysRaisesItsNumber()
    {
        uint sum = 2166136261;
        foreach (char c in WhatTheNetworkSays()) sum = (sum ^ c) * 16777619;
        Assert.AreEqual((24, "238793ce"), (NetNumber.Speaks, sum.ToString("x8")), "a message or a shared value of Net/ has changed: raise NetNumber.Speaks by one and put both numbers here, or a friend of the build before is let in and nothing is understood");
    }

    [Test]
    public void AFriendOfTheReleaseWithThisOnesNumberIsToldSoInWords()
    {
        string mine = NetNumber.Named("0.0.14");
        foreach (string theirs in new[] { "0.0.13", "0.0.14" })
        {
            var why = NetVersion.Refusal(mine, "-people", NetVersion.Data(theirs, "-people"));
            StringAssert.Contains("you have " + theirs + ".", why);
            StringAssert.Contains(mine, why);
            Assert.Less(why.Length, SameWorld.MostSaid);
        }
        Assert.IsNull(NetVersion.Refusal(mine, "-people", NetVersion.Data(mine, "-people")));
    }
}
