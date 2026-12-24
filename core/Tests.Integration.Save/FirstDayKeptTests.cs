using NUnit.Framework;

// A save and the first day that waits (FirstDayWaits): one made while it waits goes on waiting at its hour, one of a game that knew no wait does not begin to.
public class FirstDayKeptTests
{
    static float Waits(double world) => FirstDayWaits.Waits(world, PaceSettings.Default.startHour, PaceSettings.Default.DaySeconds);

    static readonly ISaveFormat Json = new SaveJson();

    static SaveGame Written(SaveGame save) => SaveGame.Parse(Json.Write(save), Json, out _);

    [Test]
    public void ASaveMadeWhileItWaitsGoesOnWaitingWhereItWas()
    {
        const double saved = 1200.0;
        var read = Written(new SaveGame { world = saved, hourShift = 0f, firstDayWaits = FirstDayWaits.Waiting(true, 0f) });
        float shift = FirstDayWaits.Loaded(true, read.hourShift, read.firstDayWaits);
        Assert.AreEqual(0f, shift);
        Assert.IsTrue(FirstDayWaits.Holds(read.world, shift, false));
        Assert.AreEqual(Waits(saved), Waits(read.world), "the hour is the one it was saved at");
    }

    [Test]
    public void ASaveOfAnOlderGameDoesNotBeginToWait()
    {
        var old = SaveGame.Parse("{\"version\":45,\"world\":1200.0,\"hourShift\":0.0}", Json, out _);
        float shift = FirstDayWaits.Loaded(true, old.hourShift, old.firstDayWaits);
        Assert.AreEqual(1200.0, old.world);
        Assert.IsFalse(FirstDayWaits.Holds(old.world, shift, false));
        Assert.AreEqual(PaceSettings.Default.HourAt(old.world, 0f), PaceSettings.Default.HourAt(old.world, shift), 0.01f, "the hour it was left at");
    }
}
