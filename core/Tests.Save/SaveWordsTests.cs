// What a save says to the player when it fails, will not read or is newer: what happened and what to do next, never an exception's text.
using NUnit.Framework;

public class SaveWordsTests
{
    static readonly ISaveFormat Json = new SaveJson();

    sealed class ReadOnlyStore : ISaveStore
    {
        public bool Has(string name) => false;
        public string Text(string name) => null;
        public void Put(string name, string text) => throw new System.UnauthorizedAccessException("Access to the path 'C:\\saves\\save.json.tmp' is denied.");
        public void Copy(string from, string to) => throw new System.UnauthorizedAccessException("denied");
        public void Move(string from, string to) => throw new System.UnauthorizedAccessException("denied");
        public void Remove(string name) => throw new System.UnauthorizedAccessException("denied");
    }

    [Test, Category("Smoke")]
    public void ASaveThatCannotBeWrittenSaysWhereAndWhatToDoNotTheException()
    {
        string said = null;
        try { SaveGame.Write(new ReadOnlyStore(), "save.json", new SaveGame { game = "0.0.12" }, Json); }
        catch (System.Exception e) { said = SaveGame.NotSaved(e, "C:\\saves"); }
        Assert.AreEqual(SaveGame.NotWritten("C:\\saves"), said);
        StringAssert.Contains("C:\\saves", said);
        StringAssert.Contains("save again", said);
        StringAssert.DoesNotContain("Access to the path", said);
        Assert.AreEqual(SaveGame.NotSavedElse, SaveGame.NotSaved(new System.NullReferenceException(), "C:\\saves"));
    }

    [Test, Category("Smoke")]
    public void ANewerSaveSaysToUpdateEvenWhenItsVersionIsUnknown()
    {
        var store = new MemorySaveStore();
        store.Put("save.json", "{\"version\": " + (SaveGame.Version + 1) + "}");
        string said = SaveGame.Refused(store, "save.json", Json, "0.0.12");
        StringAssert.StartsWith("Your save is from a newer Boat than this one (0.0.12).", said);
        StringAssert.Contains("Start Boat again to update", said);
        StringAssert.Contains("save.newer.json", said);
        StringAssert.Contains("Start Boat again to update", SaveGame.Newer);
    }
}
