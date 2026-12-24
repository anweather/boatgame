using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The three cities under low detail's one rule (StandIns, #1647, brief 439): each line where a thing goes plainer is drawn in, where it is let go stays but for the small things and the people far off, and middle and high detail draw exactly what they drew before.
public class CitiesAtLowDetailTests
{
    static readonly float[] Offs = Enumerable.Range(0, 900).Select(i => i * 0.1f).ToArray();

    static bool DrawnBefore(DeepPart part, bool alone, float off)
    {
        if (off > 84f) return false;
        if (alone) return part == DeepPart.RockFar || part == DeepPart.HomeMid == off < 15f;
        return part switch
        {
            DeepPart.Rock => off < 8.5f, DeepPart.RockFar => true, DeepPart.Home => off < 5.6f, DeepPart.HomeMid => off >= 5.6f && off < 15f, DeepPart.HomeFar => off >= 15f,
            DeepPart.Rods => off < 72f, DeepPart.Bell => off < 60f, DeepPart.Ship => true, _ => off < 52f,
        };
    }

    [Test]
    public void AtMiddleAndHighTheDeepDrawsWhatItDrew()
    {
        foreach (DeepPart part in Enum.GetValues(typeof(DeepPart)))
            foreach (float off in Offs)
            {
                foreach (bool alone in new[] { false, true }) Assert.That(DeepPicked.Drawn(part, alone, off, false), Is.EqualTo(DrawnBefore(part, alone, off)), $"{part} at {off}");
                Assert.That(DeepPicked.Shades(part, off, false), Is.EqualTo(off < 70f && part is DeepPart.Cloth or DeepPart.Rods or DeepPart.Ship));
            }
        Assert.That(DeepPicked.Steps, Is.EqualTo(14f));
        foreach (float metres in new[] { HollowLaying.RockNearTo, HollowLaying.NearTo, HollowLaying.SmallTo, HollowLaying.FolkTo })
            foreach (bool last in new[] { false, true })
                foreach (AtLow by in Enum.GetValues(typeof(AtLow))) Assert.That(StandIns.Till(metres, false, last, by), Is.EqualTo(metres));
    }

    [Test]
    public void AtLowTheDeepIsPlainerNearerAndNothingIsMissing()
    {
        Assert.That(DeepPicked.Drawn(DeepPart.Rock, false, 6f, true), Is.False);
        Assert.That(DeepPicked.Drawn(DeepPart.Rock, false, 4f, true), Is.True);
        Assert.That(DeepPicked.Drawn(DeepPart.HomeFar, false, 10f, true), Is.True);
        Assert.That(DeepPicked.Drawn(DeepPart.HomeFar, false, 10f, false), Is.False);
        foreach (float off in Offs.Where(o => o <= DeepPicked.Far))
        {
            int homes = new[] { DeepPart.Home, DeepPart.HomeMid, DeepPart.HomeFar }.Count(p => DeepPicked.Drawn(p, false, off, true));
            Assert.That(homes, Is.EqualTo(1), $"a house once and once alone at {off} m");
            foreach (var part in new[] { DeepPart.Cloth, DeepPart.Rods, DeepPart.Bell, DeepPart.Ship, DeepPart.RockFar }) Assert.That(DeepPicked.Drawn(part, false, off, true), Is.EqualTo(DeepPicked.Drawn(part, false, off, false)), $"{part} at {off}");
        }
        Assert.That(DeepPicked.LowSteps, Is.LessThan(DeepPicked.Steps));
    }

    [Test]
    public void AtLowASmallThingUnderTheSeaIsPlainerNearerAndGoneWhereItWas()
    {
        int plainer = 0;
        foreach (float size in new[] { 0.3f, 0.8f, 1.4f })
            for (int number = 0; number < 4; number++)
                foreach (float away in Offs)
                {
                    int low = DeepPicked.Level(Vector3.forward * away, size, number, false, 1f, true), before = DeepPicked.Level(Vector3.forward * away, size, number, false, 1f, false);
                    Assert.That(low == DeepPicked.Not, Is.EqualTo(before == DeepPicked.Not));
                    Assert.That(low, Is.GreaterThanOrEqualTo(before));
                    if (low > before) plainer++;
                }
        Assert.That(plainer, Is.GreaterThan(100));
    }

    [Test]
    public void AtLowSomebodyUnderTheSeaIsPlainerNearer()
    {
        var one = new DeepFolkKept.Build();
        foreach (float away in Offs) Assert.That(DeepFolkTold.Level(one, away, false), Is.EqualTo(away < 3f ? 0 : away < 9f ? 1 : 2));
        Assert.That(DeepFolkTold.Level(one, 2.5f, true), Is.EqualTo(1));
        Assert.That(DeepFolkTold.Level(one, 6f, true), Is.EqualTo(1), "the plainest body has a box for hair: past 9 m alone");
        Assert.That(DeepFolkTold.Level(one, 1.5f, true), Is.EqualTo(0));
    }

    [Test]
    public void AtLowOnlyWhatIsSmallIsLetGoSooner()
    {
        Assert.That(StandIns.Till(100f, true, false, AtLow.PlainerSooner), Is.EqualTo(100f * StandIns.LowShare));
        Assert.That(StandIns.Till(100f, true, true, AtLow.PlainerSooner), Is.EqualTo(100f));
        Assert.That(StandIns.Till(100f, true, true, AtLow.GoneSooner), Is.EqualTo(100f * StandIns.LowShare));
        foreach (bool last in new[] { false, true }) Assert.That(StandIns.Till(100f, true, last, AtLow.Held), Is.EqualTo(100f));
    }
}
