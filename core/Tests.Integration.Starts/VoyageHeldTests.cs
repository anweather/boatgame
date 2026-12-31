// What the game holds does not grow with the way sailed (brief 649): twice round the same three islands from home's shore and back in fast time (VoyageHeld), and the second time round leaves nothing behind that the first did not. tools/start-weight sails twelve islands and three hours, and names who holds what each half hour.
using System.Linq;
using NUnit.Framework;

[NonParallelizable, Property("Alone", "weighs the whole process's memory and puts its own islands' world in place"), Category("Long")]
public class VoyageHeldTests
{
    const int Past = 3;
    const float MostMoreASecondTime = 4f;

    IslandWorld before;

    [SetUp]
    public void Mine()
    {
        Colony.Forget();
        before = IslandWorld.Use(AsAPlayerStarts.Tell(new IslandWorld()));
    }

    [TearDown]
    public void PutBack()
    {
        MadeIslands.Stop();
        IslandWorld.Use(before);
        Colony.Forget();
    }

    [Test]
    public void ASecondVoyageLeavesNoMoreBehindThanTheFirst()
    {
        var voyage = new VoyageHeld(IslandWorld.Current, 1);
        var way = voyage.Way(Past);
        voyage.Sail(way, 1.0, 9.0 * 3600.0, _ => { });
        float first = VoyageHeld.KeptMB();
        var stood = voyage.Raised.Select(r => r.plan.seed).OrderBy(s => s).ToArray();
        voyage.Sail(way, 1.0, 10.0 * 3600.0, _ => { });
        float second = VoyageHeld.KeptMB();
        string who = string.Join(", ", voyage.WhoHolds(10).Select(w => $"{w.who} {w.mb:0.0} MB"));
        TestContext.Out?.WriteLine($"{first:0.0} MB after once round {way.Count - 2} islands, {second:0.0} after twice; {who}");
        Assert.That(voyage.Raised.Select(r => r.plan.seed).OrderBy(s => s), Is.EqualTo(stood));
        Assert.Greater(voyage.Made, Past);
        Assert.Less(second - first, MostMoreASecondTime, who);
    }
}
