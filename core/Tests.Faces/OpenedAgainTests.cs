using System.IO;
using System.Runtime.CompilerServices;
using NUnit.Framework;

// An earlier save opened in the same sitting (IRemembersTime): the parts that only Unity runs, read as text. Each says that it remembers a moment and lets go of it when the clock goes back, and the clock tells them wherever it is moved. The plain parts are held where their other tests are.
public class OpenedAgainTests
{
    static string Script(string path, [CallerFilePath] string here = "") => File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts", path));

    [TestCase("City/Game/CityIndoorsShown.cs", "SaysFrom(now);")]
    [TestCase("City/Game/NearPeople.cs", "heardTo = double.NaN;")]
    [TestCase("City/Game/VillageHands.cs", "calls.Clear();")]
    [TestCase("City/Game/VillageSings.cs", "began = double.NegativeInfinity;")]
    [TestCase("City/Game/AboardAshore.cs", "noShoreUntil = double.NegativeInfinity;")]
    [TestCase("Crossing/HalfWayShown.cs", "Array.Clear(s.fell")]
    [TestCase("Life/Whales/Whales.cs", "visits.Clear();")]
    [TestCase("Sky/Lightning.cs", "seen.Clear();")]
    [TestCase("Legend/Drawn/Dinosaurs.cs", "wentBack = true;")]
    [TestCase("Meteor/RoguesInPlay.cs", "SeaHeightSources.Clear();")]
    [TestCase("Meteor/Lightnings.cs", "Drop(i);")]
    [TestCase("Sound/TownSound.cs", "done.Clear();")]
    public void ThePartsOnlyUnityRunsLetGo(string path, string letsGo)
    {
        string code = Script(path), told = code.Substring(code.IndexOf("void ClockWentBack("));
        StringAssert.Contains("WentBack.Tells(this)", code);
        StringAssert.Contains(letsGo, told.Substring(0, told.IndexOf("\n\n")));
    }

    [Test]
    public void TheStallkeepersSpeakAfterAnEarlierSave()
    {
        string trade = Script("Asks/Drawn/TradeInPlay.cs"), load = trade.Substring(trade.IndexOf("void Load(string saved)"));
        load = load.Substring(0, load.IndexOf("\n    }"));
        StringAssert.Contains("nextSpeaks = watchedUntil = 0.0;", load);
        StringAssert.Contains("spokenTo.Clear();", load);
    }

    [TestCase("MoveWorldTo(double world)")]
    [TestCase("AskAhead(string who, Rank rank, double asked)")]
    [TestCase("void Run()")]
    public void TheClockTellsWheneverItIsMoved(string by)
    {
        string clock = Script("World/GameClock.cs"), moved = clock.Substring(clock.IndexOf(by));
        StringAssert.Contains("Tells();", moved.Substring(0, moved.IndexOf("\n    }")));
    }
}
