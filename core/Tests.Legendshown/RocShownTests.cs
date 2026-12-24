// The giant bird's shadow as it is shown (K43, #1633): the small picture of its outline is the outline; the sun's cookie, read as the pipeline reads one, is the same shadow at the same place as the sum every shader of ours does; its wings beat once, over the top, and it is a bird at each moment of it; every world has an island it passes; its crag and bare ledge are where they are said to be; and each sound comes at its moment once.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RocShownTests
{
    static RocPassing Passing(Vector3 sun) => new()
    {
        begins = 0.0, reaches = 60.0, over = 100.0, leaves = 140.0, ends = 200.0, silent = 30.0, flat = 50.0, rises = 200.0, way = new Vector2(0.6f, 0.8f), overAt = new Vector2(30f, -20f), speed = 25f, span = 90f, birdHigh = 600f, showsOver = 1f,
        beatTakes = LegendSettings.Default.beatTakes, beatLift = LegendSettings.Default.beatLift, sun = _ => sun,
    };

    [Test]
    public void TheSmallPictureIsTheOutline()
    {
        for (float x = -1.05f; x <= 1.05f; x += 0.013f)
            for (float y = -0.5f; y <= 0.42f; y += 0.013f)
                Assert.AreEqual(RocOutline.Inside(new Vector2(x, y)), RocSquare.Inside(new Vector2(x, y)), 0.008f);
    }

    [TestCase(98.9)]
    [TestCase(101.1)]
    [TestCase(110.0)]
    public void TheSunsCookieIsTheSameShadowInTheSamePlace(double world)
    {
        var sun = new Vector3(0.4f, 0.8f, -0.3f).normalized;
        var p = Passing(sun);
        Vector3 right = Vector3.Cross(Vector3.up, -sun).normalized, up = Vector3.Cross(-sun, right), light = new(500f, 40f, -900f);
        var cells = new byte[RocCookie.Size * RocCookie.Size];
        const float High = 20f;
        RocCookie.Fill(p, world, High, right, up, cells);
        var centre = p.CentreAtSea(world);
        var offset = RocCookie.Offset(new Vector3(centre.x, 0f, centre.y), light, right, up);
        float width = RocCookie.Width(p), worst = 0f, darkest = 0f, all = 0f;
        int looked = 0;
        for (float x = -80f; x <= 80f; x += 2.7f)
            for (float y = -80f; y <= 80f; y += 2.7f)
            {
                var at = new Vector3(centre.x + x, High, centre.y + y);
                float u = (Vector3.Dot(at - light, right) - offset.x) / width + 0.5f, v = (Vector3.Dot(at - light, up) - offset.y) / width + 0.5f;
                float fx = Mathf.Clamp(u * RocCookie.Size - 0.5f, 0f, RocCookie.Size - 1.001f), fy = Mathf.Clamp(v * RocCookie.Size - 0.5f, 0f, RocCookie.Size - 1.001f);
                int i = (int)fx, j = (int)fy, k = j * RocCookie.Size + i;
                float seen = Mathf.Lerp(Mathf.Lerp(cells[k], cells[k + 1], fx - i), Mathf.Lerp(cells[k + RocCookie.Size], cells[k + RocCookie.Size + 1], fx - i), fy - j) / 255f;
                float shade = p.Shade(new Vector2(at.x, at.z), High, world);
                all += Mathf.Abs(1f - shade - seen);
                looked++;
                worst = Mathf.Max(worst, Mathf.Abs(1f - shade - seen));
                darkest = Mathf.Max(darkest, shade);
            }
        Assert.Greater(darkest, 0.95f);
        Assert.Less(worst, 0.2f, "at an edge, between two of its texels");
        Assert.Less(all / looked, 0.012f);
        for (int k = 0; k < RocCookie.Size; k++)
        {
            Assert.AreEqual(255, cells[k]);
            Assert.AreEqual(255, cells[(RocCookie.Size - 1) * RocCookie.Size + k]);
            Assert.AreEqual(255, cells[k * RocCookie.Size]);
            Assert.AreEqual(255, cells[k * RocCookie.Size + RocCookie.Size - 1]);
        }
    }

    [Test]
    public void ThePictureMadeAheadIsTheOneThatWasAskedFor()
    {
        var sun = new Vector3(0.4f, 0.8f, -0.3f).normalized;
        var p = Passing(sun);
        Vector3 right = Vector3.Cross(Vector3.up, -sun).normalized, up = Vector3.Cross(-sun, right);
        Assert.IsFalse(RocCookieAhead.Due(p, p.begins - RocCookieAhead.Ahead - 1.0));
        Assert.IsTrue(RocCookieAhead.Due(p, p.begins - 1.0), "before it comes");
        var ahead = new RocCookieAhead(work => LowWork.First(work));
        var wanted = new byte[RocCookie.Size * RocCookie.Size];
        double asked = 98.9;
        int fresh = 0;
        Assert.IsFalse(ahead.Look(p, asked, 20f, right, up, false), "nothing is worked out where it is asked");
        for (double now = 98.9; fresh < 5 && now < 130.0; now += 0.016)
        {
            System.Threading.Thread.Sleep(2);
            if (!ahead.Look(p, now, 20f, right, up, false)) continue;
            RocCookie.Fill(p, asked, 20f, right, up, wanted);
            CollectionAssert.AreEqual(wanted, ahead.Cells);
            asked = now;
            fresh++;
        }
        Assert.AreEqual(5, fresh);
        Assert.IsTrue(ahead.Look(p, 101.1, 20f, right, up, true));
        RocCookie.Fill(p, 101.1, 20f, right, up, wanted);
        CollectionAssert.AreEqual(wanted, ahead.Cells);
    }

    [Test]
    public void ItsWingsBeatOnceOverTheTop()
    {
        var p = Passing(new Vector3(0.5f, 0.8f, 0f).normalized);
        int turns = 0;
        float last = 0f, high = 0f, low = 0f;
        for (double t = 0.0; t <= 200.0; t += 0.02)
        {
            float lift = p.Lift(t);
            if (last > 0f && lift < 0f) turns++;
            if (Mathf.Abs((float)(t - p.over)) > LegendSettings.Default.beatTakes * 0.5f) Assert.AreEqual(0f, lift);
            Assert.Less(Mathf.Abs(lift - last), 0.03f, "slowly");
            high = Mathf.Max(high, lift);
            low = Mathf.Min(low, lift);
            last = lift;
        }
        Assert.AreEqual(1, turns);
        Assert.Greater(high, 0.3f);
        Assert.Less(low, -0.3f);
    }

    [Test]
    public void EveryWorldHasAnIslandItPasses()
    {
        foreach (int count in Enumerable.Range(1, 12).AsParallel().Select(seed =>
        {
            var (placed, w) = LegendGrounds.WorldOf(seed);
            var has = LegendGrounds.Shadowed(placed, w);
            Assert.IsTrue(has.All(p => p.recipe.biome.id == "birdmount" && w.GrantOf(p) != SiteGrant.City));
            var strange = has.Where(p => p.recipe.strangeness >= LegendSettings.Default.shadowStrangeFrom).ToList();
            Assert.IsTrue(strange.Count == has.Count || has.Count == 1);
            return has.Count;
        })) Assert.Greater(count, 0);
    }

    [Test]
    public void ItsStreakIsDownASteepCragAndItsLedgeIsFlatAboveIt()
    {
        float Height(Vector2 p) => 40f * Mathf.Clamp01((60f - p.magnitude) / 9f);
        var signs = RocSigns.Of(Height, 120f);
        Assert.IsNotNull(signs);
        Assert.Greater(signs.drop, 25f);
        Assert.AreEqual(40f, Height(signs.ledge), 0.01f);
        var quads = GroundMarks.Of(signs, Height);
        Assert.Greater(quads.tris.Count, 300);
        Assert.IsTrue(quads.tris.All(t => t >= 0 && t < quads.verts.Count));
        foreach (var v in quads.verts) Assert.AreEqual(Height(new Vector2(v.x, v.z)), v.y, 0.4f);
        float wide = quads.verts.Max(v => Mathf.Abs(Vector2.Dot(new Vector2(v.x, v.z) - signs.lip, new Vector2(-signs.down.y, signs.down.x))));
        Assert.Greater(wide, 2.2f);
    }

    [Test]
    public void ItsSoundsComeInTheirOrder()
    {
        var p = Passing(Vector3.up);
        var roc = new RocIsland(1, 7, Vector2.zero, 100f, q => 50f - q.magnitude, PaceSettings.Default, 0f, LegendSettings.Default);
        var ear = p.CentreAtSea(100.0);
        var heard = LegendHeard.Of(p, roc, ear).ToList();
        CollectionAssert.AreEqual(new[] { "Legend: hush", "Legend: rush", "Legend: first bird" }, heard.Select(h => h.name));
        Assert.AreEqual(p.silent, heard[0].moment);
        Assert.AreEqual(100.0 - LegendHeard.RushPeak, heard[1].moment, 1e-3);
        Assert.Less(heard[2].moment, p.rises);
        Assert.AreEqual(2, LegendHeard.Of(p, roc, ear + new Vector2(-0.8f, 0.6f) * 400f).Count(), "no rush so far aside");
    }

    [Test]
    public void AMomentPassesOnceAndNeverLate()
    {
        Assert.IsTrue(LegendMoment.Passed(9.99, 10.01, 10.0));
        Assert.IsFalse(LegendMoment.Passed(10.01, 10.03, 10.0));
        Assert.IsTrue(LegendMoment.Passed(9.0, 10.0, 10.0));
        Assert.IsFalse(LegendMoment.Passed(0.0, 500.0, 10.0));
    }
}
