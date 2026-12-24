using NUnit.Framework;

// The two kinds of save that both called themselves version 46 on 24 December 2026, one with a wet parcel and one with a first day that waits: today's game reads either, and its own keeps both.
public class TwoKindsOf46Tests
{
    static readonly ISaveFormat Json = new SaveJson();

    static SaveGame Read(string json)
    {
        var save = SaveGame.Parse(json, Json, out string problem);
        Assert.IsNull(problem);
        return save;
    }

    [Test]
    public void TheOneWithAWetParcelIsReadAndItsDayDoesNotWait()
    {
        var save = Read("{\"version\":46,\"world\":1200.0,\"loose\":[{\"kind\":0,\"wet\":true},{\"kind\":0}]}");
        Assert.AreEqual((true, false, false), (save.loose[0].wet, save.loose[1].wet, save.firstDayWaits));
    }

    [Test]
    public void TheOneWithAWaitingDayIsReadAndItsParcelIsDry()
    {
        var save = Read("{\"version\":46,\"world\":1200.0,\"firstDayWaits\":true,\"loose\":[{\"kind\":0}]}");
        Assert.AreEqual((false, true), (save.loose[0].wet, save.firstDayWaits));
    }

    [Test]
    public void TodaysKeepsBothAndIsNeitherOfThem()
    {
        var wrote = new SaveGame { world = 1200.0, firstDayWaits = true };
        wrote.loose.Add(new LooseSaved { wet = true });
        var save = Read(Json.Write(wrote));
        Assert.Greater(save.version, 46);
        Assert.AreEqual((true, true), (save.loose[0].wet, save.firstDayWaits));
    }
}
