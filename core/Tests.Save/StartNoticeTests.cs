using NUnit.Framework;

// The start's notice (B337): the launcher's line read from the game's arguments, the save's refusal beside it, the menu opened at the start only for a refused save or a picture asked, and nothing said when there is neither.
public class StartNoticeTests
{
    static readonly ISaveFormat Json = new SaveJson();
    static readonly string Newer = "{\"version\": " + (SaveGame.Version + 1) + ", \"game\": \"0.0.13\"}";

    [Test]
    public void TheLaunchersLineIsReadFromTheGamesArguments()
    {
        Assert.AreEqual("Boat 0.0.12, up to date.", UpdateLine.From(new[] { "Boat.exe", "-screen-fullscreen", "0", UpdateLine.Flag, " Boat 0.0.12, up to date. " }));
        Assert.IsNull(UpdateLine.From(new[] { "Boat.exe" }), "started without the launcher");
        Assert.IsNull(UpdateLine.From(new[] { "Boat.exe", UpdateLine.Flag }), "the flag with nothing after it");
        Assert.IsNull(UpdateLine.From(new[] { "Boat.exe", UpdateLine.Flag, "  " }));
        Assert.IsNull(UpdateLine.From(null));
    }

    [Test]
    public void TheLaunchersLinesSayWhatHappenedAndHowToChange()
    {
        Assert.AreEqual(UpdateLine.UpToDate("0.0.12", "stable"), UpdateLine.From(new[] { "Boat.exe", UpdateLine.Flag, " Boat 0.0.12, up to date. " }));
        Assert.AreEqual("Boat 0.0.12 (nightly), up to date.", UpdateLine.UpToDate("0.0.12", "nightly"));
        Assert.AreEqual("Boat 0.0.12. Going back failed, so this version stays. To try again or take updates again, hold Shift as Boat starts.", UpdateLine.GoingBackFailed("0.0.12", "stable"));
        StringAssert.Contains("hold Shift as Boat starts", UpdateLine.StayingOn("0.0.12", "stable"));
        StringAssert.Contains("hold Shift as Boat starts", UpdateLine.NothingToGoBackTo("0.0.12", "stable"));
        StringAssert.Contains("tried again next start", UpdateLine.UpdateFailed("0.0.12", "stable", "0.0.13"));
        StringAssert.Contains("checked again next start", UpdateLine.NoInternet("0.0.12", "stable"));
        StringAssert.Contains("not checked", UpdateLine.NoAnswerYet("0.0.12", "stable"));
        StringAssert.Contains("Boat 0.0.13 is downloading and starts next time", UpdateLine.Downloading("0.0.12", "stable", "0.0.13"));
        foreach (var line in new[] { UpdateLine.NotInstalled, UpdateLine.StayingOn("1", "stable"), UpdateLine.NoPlaceToLook("1"), UpdateLine.NoAnswerYet("1", "stable") })
        {
            StringAssert.DoesNotContain("feed", line);
            StringAssert.DoesNotContain("let go", line);
            StringAssert.DoesNotContain("no updates", line);
        }
        StringAssert.Contains("so it does not update itself", UpdateLine.NotInstalled);
    }

    [Test]
    public void ARefusedSaveAndTheLaunchersLineAreSaidTogether()
    {
        var store = new MemorySaveStore();
        store.Put("save.json", Newer);
        string[] args = { "Boat.exe", UpdateLine.Flag, "Boat 0.0.12. Going back failed, so this version stays. To try again or take updates again, hold Shift as Boat starts." };
        var notice = StartNotice.Of(store, "save.json", Json, "0.0.12", args);
        Assert.AreEqual("Your save is from Boat 0.0.13, newer than this one (0.0.12). Start Boat again to update and play it. If you save here, a new game is saved and yours is kept beside it as save.newer.json.", notice.Refused);
        Assert.AreEqual("Your save is from Boat 0.0.13, newer than this one (0.0.12). Start Boat again to update and play it. If you save here, a new game is saved and yours is kept beside it as save.newer.json.\nBoat 0.0.12. Going back failed, so this version stays. To try again or take updates again, hold Shift as Boat starts.", notice.Text);
        Assert.IsTrue(notice.SaveRefused);
        Assert.IsTrue(notice.OpensTheMenu(args));
        Assert.AreEqual(Newer, store.Text("save.json"), "saying so changes nothing in the store");
        CollectionAssert.AreEquivalent(new[] { "save.json" }, store.Texts.Keys);
    }

    [Test]
    public void TheLaunchersLineAloneIsShownButOpensNothing()
    {
        var store = new MemorySaveStore();
        string[] args = { "Boat.exe", UpdateLine.Flag, "Boat 0.0.12, up to date." };
        var notice = StartNotice.Of(store, "save.json", Json, "0.0.12", args);
        Assert.IsNull(notice.Refused, "no save is not a refused save");
        Assert.AreEqual("Boat 0.0.12, up to date.", notice.Text);
        Assert.IsTrue(notice.Says);
        Assert.IsFalse(notice.OpensTheMenu(args), "a line about updates does not stop the game at its start");
        string[] pictured = { "Boat.exe", UpdateLine.Flag, "Boat 0.0.12, up to date.", StartNotice.Picture, "C:/shots/update.png" };
        Assert.AreEqual("C:/shots/update.png", StartNotice.PictureAsked(pictured));
        Assert.IsTrue(StartNotice.Of(store, "save.json", Json, "0.0.12", pictured).OpensTheMenu(pictured), "opened to be pictured");
    }

    [Test]
    public void NothingIsSaidWithAGoodSaveAndNoLauncher()
    {
        var store = new MemorySaveStore();
        var save = new SaveGame { version = SaveGame.Version, game = "0.0.12" };
        SaveGame.Write(store, "save.json", save, Json);
        string[] args = { "Boat.exe", StartNotice.Picture, "C:/shots/none.png" };
        var notice = StartNotice.Of(store, "save.json", Json, "0.0.12", args);
        Assert.IsFalse(notice.Says);
        Assert.IsNull(notice.Text);
        Assert.IsFalse(notice.OpensTheMenu(args), "nothing to picture");
        Assert.IsNull(StartNotice.PictureAsked(new[] { "Boat.exe", StartNotice.Picture }));
    }

    [Test]
    public void ASpoiledSaveIsSaidAsUnreadWithTheLine()
    {
        var store = new MemorySaveStore();
        store.Put("save.json", "{ not a save");
        var notice = new StartNotice(SaveGame.Refused(store, "save.json", Json, "0.0.12"), "  ");
        Assert.AreEqual(SaveGame.WillNotRead + ", so this is a new game. If you save, the old one is kept beside it as save.unread.json.", notice.Text);
        Assert.IsNull(notice.Update);
    }
}
