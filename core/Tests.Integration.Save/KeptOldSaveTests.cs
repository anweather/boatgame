using System.IO;
using NUnit.Framework;

// A friend's save from 0.0.13 beside a game that keeps itself (#1730): it is gone on from as before while nothing is kept, is not touched by the keeping, and is still there to load after it.
public class KeptOldSaveTests
{
    const string Own = "save.json";
    static readonly ISaveFormat Json = new SaveJson();

    static string Old => File.ReadAllText(Path.Combine(TestContext.CurrentContext.TestDirectory, "save-0.0.13-on-the-forest-island.json"));

    [Test]
    public void ASaveOf0013IsGoneOnFromKeptBesideAndStillLoads()
    {
        var store = new MemorySaveStore();
        store.Put(Own, Old);
        Assert.IsNull(KeptSaves.Refused(store, Own, Json, "0.0.14"));
        var save = KeptSaves.Read(store, Own, Json, out string said);
        Assert.IsNull(said);
        Assert.AreEqual(20, save.version);
        Assert.AreEqual(Json.Write(SaveGame.Parse(Old, Json, out _)), Json.Write(save), "as it was read before");
        for (int k = 0; k < 4; k++) KeptSaves.Keep(store, Json.Write(new SaveGame { game = "0.0.14", world = save.world + k, when = $"2027-01-01T10:0{k}:00" }));
        Assert.AreEqual(Old, store.Text(Own));
        Assert.AreEqual(save.world + 3, KeptSaves.Read(store, Own, Json, out _).world);
        Assert.AreEqual(20, KeptSaves.Read(store, Own, Json, Own, out _).version, "asked for by name");
    }
}
