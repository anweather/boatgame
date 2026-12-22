// Two saves set side by side field by field (B472, SaveCompare): the same save differs in nothing; an own raft untied after a load, a list grown or shrunk, a string, a number past its tolerance are each named with both values; an ignored field and a number moved within its path's tolerance are not.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class SaveCompareTests
{
    static SaveGame Saved()
    {
        var s = new SaveGame { when = "2026-12-17T10:00:00", world = 1500.5, raftAt = new Vector3(10f, 0.2f, -4f), chart = "chart 2\ncrew 1" };
        s.ownRafts.Add(new SaveGame.OwnRaft { owner = "client 1", raft = 1, at = new Vector3(310.5f, 0.25f, -42f), tiedTo = 3, tieLength = 4.5f });
        s.lashings.Add(new SaveGame.Lashing { keep = "Own raft 1", join = "Own raft 2", beams = 2 });
        s.shipSets.AddRange(new[] { 1f, 0.5f, 0f });
        s.patches.Add(new SaveGame.PatchesSaved { thing = "the ship", state = "AQG", dials = new List<PaceRecord.Named> { new() { name = "catches", value = 2f } } });
        return s;
    }

    [Test]
    public void TheSameSaveDiffersInNothing()
    {
        Assert.That(SaveCompare.Differences(Saved(), Saved()), Is.Empty);
        Assert.That(SaveCompare.Differences(new SaveGame(), new SaveGame()), Is.Empty);
    }

    [Test]
    public void AnOwnRaftUntiedIsNamedWithBothValues()
    {
        var after = Saved();
        after.ownRafts[0].tiedTo = -1;
        Assert.That(SaveCompare.Differences(Saved(), after), Is.EqualTo(new[] { "ownRafts[0].tiedTo: 3 saved, -1 after" }));
    }

    [Test]
    public void AListGrownOrShrunkAndWhatIsInsideItAreNamed()
    {
        var after = Saved();
        after.lashings.Clear();
        after.shipSets[1] = 0.25f;
        after.patches[0].dials[0] = new PaceRecord.Named { name = "catches", value = 3f };
        Assert.That(SaveCompare.Differences(Saved(), after), Is.EquivalentTo(new[]
        {
            "lashings: 1 saved, 0 after",
            "shipSets[1]: 0.5 saved, 0.25 after",
            "patches[0].dials[0].value: 2 saved, 3 after",
        }));
    }

    [Test]
    public void AStringAndAnUnsetStringAreTold()
    {
        var after = Saved();
        after.chart = "";
        after.aboardBoat = null;
        Assert.That(SaveCompare.Differences(Saved(), after), Is.EqualTo(new[] { "chart: \"chart 2\\ncrew 1\" saved, \"\" after" }));
    }

    [Test]
    public void IgnoredFieldsAndNumbersWithinTheirToleranceAreNotNamed()
    {
        var after = Saved();
        after.when = "2026-12-17T10:00:03";
        after.world = 1503.0;
        after.ownRafts[0].at = new Vector3(310.6f, 0.3f, -42.05f);
        after.raftAt = new Vector3(10f, 0.2f, -3.5f);
        var ignored = new[] { "when", "world" };
        var near = new Dictionary<string, double> { ["ownRafts[].at"] = 0.2, ["raftAt"] = 0.2 };
        Assert.That(SaveCompare.Differences(Saved(), after, ignored, near), Is.EqualTo(new[] { "raftAt.z: -4 saved, -3.5 after" }));
        Assert.That(SaveCompare.Differences(Saved(), after), Has.Count.EqualTo(6));
    }
}
