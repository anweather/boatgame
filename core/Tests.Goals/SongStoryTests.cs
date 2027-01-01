using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

// One crew's story of the old song (SongStory): a line at the yard's city is known when it has been heard through, a far one only when its singer's feet are on home's sand; the bundle carried aboard is what brings them, and set ashore again they stay; the village sings once an evening and once more when somebody has come since; and written and read back at every step the story goes on as it was.
public class SongStoryTests
{
    const int Yard = 11, Second = 12, Third = 13, Fourth = 14, Fifth = 15;

    static List<SongKeeper> Keepers => SongPieces.Of(new[] { (Yard, 21000f), (Second, 52000f), (Third, 80000f), (Fourth, 95000f), (Fifth, 111000f) });

    static SongStory Again(SongStory s)
    {
        Assert.IsTrue(SongStory.TryRead(s.Text(), Keepers, out var read));
        Assert.AreEqual(s.Text(), read.Text());
        foreach (int place in new[] { Yard, Second, Third, Fourth, Fifth })
        {
            Assert.AreEqual(s.HomeOn.ContainsKey(place), s.LivesAtHome(place));
            Assert.AreEqual(s.HomeOn.ContainsKey(place), read.LivesAtHome(place), "and after a save");
        }
        return read;
    }

    [Test]
    public void AWholeStoryGoesOnThroughASaveAtEveryStep()
    {
        var s = Again(new SongStory(Keepers));
        Assert.IsTrue(s.SingsTonight(3), "a village has its own line from the first evening");
        s.HeardThrough(Yard);
        s = Again(s);
        Assert.IsTrue(s.Heard.Knows(SongPieces.SailLine));
        Assert.AreEqual(SongStory.Nobody, s.Waits, "the yard's own singer stays by her work");
        s.LandsAtHome(3);
        Assert.IsTrue(s.SingsTonight(3));
        s.Sang(3);
        s = Again(s);
        Assert.IsFalse(s.SingsTonight(3), "once an evening");

        Assert.IsTrue(s.HeardThrough(Second) is { comesHome: true });
        s = Again(s);
        Assert.AreEqual(Second, s.Waits);
        Assert.AreEqual(1, s.Heard.Known, "they sit on their bundle, and nothing is learned yet");
        s.CrewLeft();
        Assert.IsTrue(s.SingsAt(Second), "a crew that sails without them loses nothing");
        s.HeardThrough(Second);
        Assert.IsTrue(s.BundleAboard(Second));
        s = Again(s);
        Assert.IsTrue(s.BundleAshore(Second), "the bundle set on the quay again");
        Assert.AreEqual(Second, Again(s).Waits);
        s.BundleAboard(Second);
        s = Again(s);
        Assert.AreEqual(1, s.Heard.Known);
        Assert.AreEqual(new[] { Second }, s.LandsAtHome(3).ToArray());
        s = Again(s);
        Assert.IsTrue(s.SingsTonight(3), "at once when somebody has come home");
        Assert.AreEqual(3, s.HomeOn[Second]);
        Assert.AreEqual(Second, s.VoiceOf(SongPieces.EveningLine));
        Assert.AreEqual(Yard, s.VoiceOf(SongPieces.SailLine));
        Assert.AreEqual(SongStory.Nobody, s.VoiceOf(SongPieces.StoneLine));
        Assert.AreEqual(new[] { null, null, SongPieces.Words[2], SongPieces.Words[3] }, s.Heard.Sung());

        foreach (int place in new[] { Third, Fifth })
        {
            s.HeardThrough(place);
            s.BundleAboard(place);
        }
        s = Again(s);
        Assert.AreEqual(2, s.LandsAtHome(6).Count, "two may be aboard at once");
        Assert.IsTrue(s.Heard.Whole);
        Assert.IsFalse(s.SingsAt(Fourth), "the other city with the first line has nothing left to ask of this crew");
        s.LandsAtTheDoor();
        s = Again(s);
        Assert.IsTrue(s.SeenTheDoor);
        Assert.AreEqual(1, s.CallsWithItWhole);
    }

    [Test]
    public void NobodyIsBroughtByABundleThatIsNotTheirs()
    {
        var s = new SongStory(Keepers);
        Assert.IsFalse(s.BundleAboard(Yard));
        Assert.IsFalse(s.BundleAboard(99));
        Assert.IsFalse(s.BundleAshore(Second));
        Assert.IsNull(s.HeardThrough(99));
        Assert.AreEqual(0, s.LandsAtHome(1).Count);
    }

    [Test]
    public void AnOlderSaveHasHeardNothingAndABrokenOneSaysSo()
    {
        Assert.IsTrue(SongStory.TryRead(null, Keepers, out var none));
        Assert.IsTrue(SongStory.TryRead("", Keepers, out none));
        Assert.AreEqual(0, none.Heard.Known);
        foreach (var broken in new[] { "song1", "song2;;;-1;0;0;-1;0;0", "song1;;12@x;-1;0;0;-1;0;0", "song1;;;-1;0;0;-1;z;0", "song1;;;-1;0;0;-1;0;x" })
        {
            Assert.IsFalse(SongStory.TryRead(broken, Keepers, out var s), broken);
            Assert.AreEqual(0, s.Heard.Known);
        }
    }

    [Test]
    public void TheLinesComeHomeOneAfterAnotherFromTheDebugPageUntilTheSongIsWhole()
    {
        var s = new SongStory(Keepers);
        var came = new List<int>();
        for (int k = 0; k < SongPieces.Lines && s.NextUnknown() < SongPieces.Lines; k++)
        {
            int line = s.NextUnknown();
            s.LearnsAtHome(line);
            Assert.IsTrue(s.Heard.Knows(line));
            came.Add(line);
            s = Again(s);
        }
        Assert.IsTrue(s.Heard.Whole);
        Assert.AreEqual(came.Distinct().Count(), came.Count);
    }
}
