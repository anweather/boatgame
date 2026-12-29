using System.IO;
using System.Runtime.CompilerServices;
using NUnit.Framework;

// What waits on the world's clock in the parts that only Unity runs, read as text: when a save from earlier is opened in the same sitting the clock goes back, and whoever waits for a later moment lets go of it.
public class OpenedAgainTests
{
    static string Script(string path, [CallerFilePath] string here = "") => File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts", path));

    [Test]
    public void TheNearVillageHearsWhatIsBroughtAfterAnEarlierSave() =>
        StringAssert.Contains("heardTo > GameClock.World + ComesLate) heardTo = GameClock.World;", Script("City/Game/NearPeople.cs"));

    [Test]
    public void TheStallkeepersSpeakAfterAnEarlierSave()
    {
        string trade = Script("Asks/Drawn/TradeInPlay.cs"), load = trade.Substring(trade.IndexOf("void Load(string saved)"));
        load = load.Substring(0, load.IndexOf("\n    }"));
        StringAssert.Contains("nextSpeaks = watchedUntil = 0.0;", load);
        StringAssert.Contains("spokenTo.Clear();", load);
    }
}
