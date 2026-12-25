// Who joins again keeps their colour and their face (CrewLooks): by who they are, over a line that fell, another order of joining and another evening; nobody wears a crew mate's; and when more were known than there are colours a new friend takes one nobody here wears.
using System.Linq;
using NUnit.Framework;

public class CrewLooksTests
{
    static readonly int[] Nobody = { };

    static string Key(int n) => CrewKeys.Of(1000 + n, null, 0);

    [Test]
    public void WhoJoinsAgainWearsWhatTheyWore()
    {
        var evening = new CrewLooks();
        Assert.AreEqual(0, evening.Of(Key(0), Nobody), "the host");
        int ann = evening.Of(Key(1), new[] { 0 }), bo = evening.Of(Key(2), new[] { 0, 1 });
        Assert.AreEqual((1, 2), (ann, bo));
        Assert.AreEqual(ann, evening.Of(Key(1), new[] { 0, 2 }), "her line fell and she joins as the fourth");
        var next = CrewLooks.Read(evening.Text());
        Assert.AreEqual(bo, next.Of(Key(2), new[] { 0 }), "another evening, and he is the first to join");
        Assert.AreEqual(ann, next.Of(Key(1), new[] { 0, 2 }));
        Assert.AreEqual(3, next.Of(Key(3), new[] { 0 }), "one who is new takes nobody's");
        Assert.AreEqual(evening.Text(), CrewLooks.Read(evening.Text()).Text());
    }

    [Test]
    public void WithMoreFriendsThanColoursNobodyHereWearsTheSame()
    {
        var looks = new CrewLooks();
        for (int n = 0; n < CrewLooks.Many; n++) Assert.AreEqual(n, looks.Of(Key(n), Nobody));
        Assert.AreEqual(KitPalette.Dye(0), KitPalette.Dye(CrewLooks.Many), "as many as there are dyes");
        Assert.AreEqual(CrewLooks.Many, Enumerable.Range(0, CrewLooks.Many).Select(n => KitPalette.Dye(n)).Distinct().Count());
        Assert.AreEqual(1, looks.Of(Key(77), new[] { 0, 2, 3 }));
        Assert.AreEqual(1, looks.Of(Key(77), new[] { 0, 1 }), "and keeps it");
    }

    [Test]
    public void ATextThatWillNotReadIsNobody()
    {
        foreach (string bad in new[] { null, "", "|", "=x", "a=b", "3=", "-1=player 5" }) Assert.AreEqual("", CrewLooks.Read(bad).Text(), bad ?? "null");
    }
}
