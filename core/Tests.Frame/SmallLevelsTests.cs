using NUnit.Framework;
using UnityEngine;

// The small things' stand-ins (F51, SmallLevels): the lines stand where the plan put them (rocks 1.6 km as the game draws them, whatever the LoD bias, people 45 and 150 m, a body 150 and 600 m); a loose thing's or a piece of furniture's line grows with its size between its least and most, and each size class takes its top's line, the largest none; a share moves over FadeSeconds and no faster, and a body's whole and plain bands share the screen with no gap and no overlap, also in PersonFade's sixteenths; a share of the screen turns back into the same metres for any view and LoD bias.
public class SmallLevelsTests
{
    [Test]
    public void TheLinesStandWhereThePlanPutThem()
    {
        Assert.That(SmallLevels.RocksNearTo, Is.EqualTo(1600f));
        Assert.That(SmallLevels.PeopleWholeTo, Is.EqualTo(45f));
        Assert.That(SmallLevels.PeopleShownTo, Is.EqualTo(150f));
        Assert.That(SmallLevels.BodyWholeTo, Is.EqualTo(150f));
        Assert.That(SmallLevels.BodyPlainTo, Is.GreaterThan(SmallLevels.BodyWholeTo));
        Assert.That(SmallLevels.FadeSeconds, Is.EqualTo(0.5f));
    }

    [Test]
    public void ASmallThingsLineGrowsWithItsSize()
    {
        Assert.That(SmallLevels.LineOf(0.1f), Is.EqualTo(SmallLevels.LeastLine), "a lump of resin at the least line");
        Assert.That(SmallLevels.LineOf(0.6f), Is.EqualTo(90f).Within(1e-3f), "a bundle of flax");
        Assert.That(SmallLevels.LineOf(1.6f), Is.EqualTo(240f).Within(1e-3f), "a rolled sail");
        Assert.That(SmallLevels.LineOf(4f), Is.EqualTo(SmallLevels.MostLine), "a log at the most");
        float last = 0f;
        for (float s = 0.05f; s < 6f; s += 0.05f)
        {
            Assert.That(SmallLevels.LineOf(s), Is.GreaterThanOrEqualTo(last));
            last = SmallLevels.LineOf(s);
        }
        Assert.That(SmallLevels.ClassOf(0.8f), Is.EqualTo(0));
        Assert.That(SmallLevels.ClassOf(1.5f), Is.EqualTo(1));
        Assert.That(SmallLevels.ClassOf(3f), Is.EqualTo(2));
        Assert.That(SmallLevels.ClassOf(9f), Is.EqualTo(SmallLevels.SizeClasses.Length));
        Assert.That(SmallLevels.Fades(SmallLevels.ClassOf(9f)), Is.False, "the largest keep their old cull");
        for (int c = 0; c < SmallLevels.SizeClasses.Length; c++)
            Assert.That(SmallLevels.ClassLine(c), Is.EqualTo(SmallLevels.LineOf(SmallLevels.SizeClasses[c])));
    }

    [Test]
    public void AShareMovesOverTheFadeAndNoFaster()
    {
        bool off = SmallLevels.Off;
        SmallLevels.Off = false;
        try
        {
            float share = 1f;
            int frames = 0;
            while (share > 0f && frames < 1000)
            {
                share = SmallLevels.Toward(share, false, 1f / 60f);
                frames++;
            }
            Assert.That(frames, Is.EqualTo(Mathf.RoundToInt(SmallLevels.FadeSeconds * 60f)).Within(1));
            Assert.That(SmallLevels.Toward(0.3f, true, -1f), Is.EqualTo(1f));
            SmallLevels.Off = true;
            Assert.That(SmallLevels.Toward(0.3f, false, 1f / 60f), Is.EqualTo(0f), "off swaps in one frame");
        }
        finally
        {
            SmallLevels.Off = off;
        }
    }

    [Test]
    public void TheWholeAndThePlainShareTheScreen()
    {
        for (float shown = 0f; shown <= 1f; shown += 0.125f)
            for (float whole = 0f; whole <= 1f; whole += 0.1f)
            {
                var a = SmallLevels.Whole(shown, whole);
                var b = SmallLevels.Plain(shown, whole);
                Assert.That(a.x, Is.EqualTo(0f));
                Assert.That(b.x, Is.EqualTo(a.y).Within(1e-6f), "no gap and no overlap");
                Assert.That(b.y, Is.EqualTo(shown).Within(1e-6f));
                var sa = SmallLevels.Steps(a, 16);
                var sb = SmallLevels.Steps(b, 16);
                Assert.That(sb.x, Is.EqualTo(sa.y), "in sixteenths too");
            }
        Assert.That(SmallLevels.Steps(SmallLevels.Whole(1f, 1f), 16), Is.EqualTo(new Vector2Int(0, 16)));
        Assert.That(SmallLevels.Steps(SmallLevels.Plain(1f, 0f), 16), Is.EqualTo(new Vector2Int(0, 16)));
    }

    [Test]
    public void AShareTurnsBackIntoTheSameMetres()
    {
        foreach (float fov in new[] { 60f, 20f, 7f })
            foreach (float bias in new[] { 1f, 2f })
                foreach (float metres in new[] { 45f, 150f, 600f, SmallLevels.RocksNearTo })
                {
                    float share = SmallLevels.Share(SmallLevels.FigureSize, metres, fov, bias);
                    float back = SmallLevels.FigureSize * bias / (share * 2f * Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad));
                    Assert.That(back, Is.EqualTo(metres).Within(metres * 1e-4f));
                }
    }

    [Test]
    public void AVastIslandsGroundIsWholeToItsOwnEdgeInAnyView()
    {
        Assert.AreEqual(SmallLevels.RocksNearTo, SmallLevels.GroundNearTo(700f), 0f, "a smaller island as it was");
        Assert.AreEqual(SmallLevels.GroundGroupSize, SmallLevels.GroundGroupSizeOf(700f), 0f);
        foreach (float half in new[] { 1700f, 2300f, 2900f })
        {
            Assert.GreaterOrEqual(SmallLevels.GroundNearTo(half), half);
            foreach (float view in new[] { 4f, 60f, 90f })
                foreach (float bias in new[] { 1f, 2f })
                    Assert.AreEqual(SmallLevels.Share(SmallLevels.GroundGroupSize, SmallLevels.RocksNearTo, view, bias), SmallLevels.Share(SmallLevels.GroundGroupSizeOf(half), SmallLevels.GroundNearTo(half), view, bias), 1e-6f, $"{half} m, {view} degrees, bias {bias}");
        }
    }
}
