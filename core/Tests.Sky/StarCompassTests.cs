using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The star compass (#1598) by the trial's own measure (experiment #1126): at home, the share of the dark hours each quarter of the horizon has a star group 3 to 20 degrees up (the pole star counts in the north), held to what the trial's sixteen gave on seed 1, and the widest stretch of horizon where none rises or sets in the dark; and each world's groups all unlike, clear of the scatter's bright stars and of each other, dimmer than the pole star, the seed's alone, and the scatter and the pole star's figure as they were.
public class StarCompassTests
{
    const float Home = NightStars.HomeLatitude, Step = 0.02f, NearestBright = 2f;
    static readonly float[] TrialShare = { 100f, 81f, 100f, 69f };
    static readonly string[] Quarters = { "north", "east", "south", "west" };

    static void Say(string line) => TestContext.Out?.WriteLine(line);

    static bool Dark(float hour) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.04f, -0.2f, Sky.SunDirection(hour, Home).y)) >= 0.5f;

    static List<(string name, Vector3 place)> Marks(int seed)
    {
        var marks = StarCompass.Groups(seed).Select(g => (g.Name, g.place)).ToList();
        marks.Add(("the pole star", NightStars.Plan(seed).pole.place));
        return marks;
    }

    static float[] Shares(int seed)
    {
        var marks = Marks(seed);
        var covered = new int[4];
        int samples = 0;
        for (float h = 0f; h < 24f; h += Step)
        {
            if (!Dark(h)) continue;
            samples++;
            var seen = new bool[4];
            foreach (var (_, place) in marks)
            {
                var d = NightStars.ToWorld(place, h, Home);
                float up = NightStars.Altitude(d);
                if (up >= 3f && up <= 20f) seen[(int)((NightStars.Bearing(d) + 45f) / 90f) % 4] = true;
            }
            for (int q = 0; q < 4; q++)
                if (seen[q]) covered[q]++;
        }
        return covered.Select(c => 100f * c / samples).ToArray();
    }

    static List<(string name, float hour, float bearing, bool rising)> Crossings(int seed)
    {
        var list = new List<(string, float, float, bool)>();
        foreach (var (name, place) in Marks(seed))
        {
            float before = NightStars.Altitude(NightStars.ToWorld(place, 0f, Home));
            for (int k = 1; k <= 1200; k++)
            {
                float h = k * Step, up = NightStars.Altitude(NightStars.ToWorld(place, h, Home));
                if (before < 0f != up < 0f)
                {
                    float at = h - Step * up / (up - before);
                    if (Dark(at)) list.Add((name, at, NightStars.Bearing(NightStars.ToWorld(place, at, Home)), up >= 0f));
                }
                before = up;
            }
        }
        return list;
    }

    static float WidestStretch(int seed)
    {
        var bearings = Crossings(seed).Select(c => c.bearing).ToList();
        bearings.Add(NightStars.Bearing(NightStars.ToWorld(NightStars.Plan(seed).pole.place, 0f, Home)));
        bearings.Sort();
        float widest = bearings[0] + 360f - bearings[^1];
        for (int i = 1; i < bearings.Count; i++) widest = Mathf.Max(widest, bearings[i] - bearings[i - 1]);
        return widest;
    }

    static IEnumerable<int> Worlds => Enumerable.Range(1, 200);

    [Test]
    public void EachQuarterHasALowGroupForAtLeastTheTrialsShareOfTheDark()
    {
        foreach (int seed in Worlds)
        {
            var share = Shares(seed);
            Say($"seed {seed}: a group 3 to 20 degrees up for {string.Join(", ", Quarters.Select((q, i) => $"{q} {share[i]:F1}%"))} of the dark");
            for (int q = 0; q < 4; q++) Assert.GreaterOrEqual(share[q], TrialShare[q], $"seed {seed}, {Quarters[q]}");
        }
    }

    [Test]
    public void NoStretchOfHorizonWiderThan45DegreesGoesWithoutOneRisingOrSettingInTheDark()
    {
        foreach (int seed in Worlds)
        {
            float widest = WidestStretch(seed);
            Say($"seed {seed}: the widest stretch {widest:F1} degrees");
            Assert.LessOrEqual(widest, 45f, $"seed {seed}");
        }
    }

    [Test]
    public void OneRisesInTheEastAndAnotherSetsInTheWestAboutEveryTwoHours()
    {
        foreach (int seed in Worlds)
            foreach (bool rising in new[] { true, false })
            {
                var hours = Crossings(seed).Where(c => c.rising == rising).Select(c => c.hour > 12f ? c.hour - 24f : c.hour).ToList();
                hours.Add(-StarCompass.HalfNight);
                hours.Add(StarCompass.HalfNight);
                hours.Sort();
                float longest = 0f;
                for (int i = 1; i < hours.Count; i++) longest = Mathf.Max(longest, hours[i] - hours[i - 1]);
                Assert.LessOrEqual(longest, 2.25f, $"seed {seed}, {(rising ? "rising" : "setting")}");
            }
    }

    [Test]
    public void TheDarkIsTheSkysOwn()
    {
        Assert.IsTrue(Dark(StarCompass.HalfNight - 0.01f) && !Dark(StarCompass.HalfNight + 0.01f));
        Assert.IsTrue(Dark(24.01f - StarCompass.HalfNight) && !Dark(23.99f - StarCompass.HalfNight));
    }

    [Test]
    public void NoTwoGroupsInOneWorldAreAlike()
    {
        foreach (int seed in Worlds)
        {
            var groups = StarCompass.Groups(seed);
            Assert.AreEqual(16, groups.Length);
            Assert.AreEqual(groups.Length, groups.Select(g => g.Name).Distinct().Count(), $"seed {seed}");
            foreach (var g in groups)
            {
                Assert.AreEqual(g.stars.Count(s => s.hue == g.kind.rest) + (g.kind.rest == g.kind.chief ? 0 : 1), g.stars.Length, g.Name);
                switch (g.kind.shape)
                {
                    case StarCompass.Shape.Lone: Assert.AreEqual(1, g.stars.Length); break;
                    case StarCompass.Shape.Pair: Assert.AreEqual(2, g.stars.Length); break;
                    case StarCompass.Shape.Row:
                        Assert.AreEqual(3, g.stars.Length);
                        Assert.AreEqual(2f * StarCompass.RowStep, NightStars.Apart(g.stars[1].star.place, g.stars[2].star.place), 0.01f);
                        break;
                    default: Assert.That(g.stars.Length, Is.InRange(5, 6)); break;
                }
                for (int i = 0; i < g.stars.Length; i++)
                    for (int j = i + 1; j < g.stars.Length; j++)
                        Assert.Greater(NightStars.Apart(g.stars[i].star.place, g.stars[j].star.place), 0.5f, $"seed {seed}, {g.Name}: two stars run together");
            }
        }
    }

    [Test]
    public void AGroupStandsClearOfTheBrightStarsAndTheOtherGroupsAndIsDimmerThanThePoleStar()
    {
        foreach (int seed in Worlds)
        {
            var groups = StarCompass.Groups(seed);
            var bright = NightStars.Scatter(seed).Where(s => s.Shine >= StarCompass.BrightShine).ToList();
            var (nearest, way, name) = groups.Select(g => (bright.Min(s => NightStars.Apart(s.place, g.place)), g.way, g.Name)).Min();
            Say($"seed {seed}: the nearest bright star to a group's middle {nearest:F2} degrees off ({name}, {way})");
            Assert.GreaterOrEqual(nearest, NearestBright, $"seed {seed}");
            float pole = NightStars.Plan(seed).pole.Shine;
            for (int i = 0; i < groups.Length; i++)
            {
                for (int j = i + 1; j < groups.Length; j++)
                    Assert.GreaterOrEqual(NightStars.Apart(groups[i].place, groups[j].place), StarCompass.GroupsApart, $"seed {seed}, {groups[i].Name} and {groups[j].Name}");
                Assert.Less(groups[i].stars.Max(s => s.star.Shine), pole);
            }
        }
    }

    [Test]
    public void TheSameSeedGivesTheSameGroupsAndAnotherSeedOthers()
    {
        StarCompass.Group[] a = StarCompass.Groups(5), b = StarCompass.Groups(5), c = StarCompass.Groups(6);
        for (int i = 0; i < a.Length; i++)
        {
            Assert.AreEqual(a[i].Name, b[i].Name);
            for (int k = 0; k < a[i].stars.Length; k++) Assert.AreEqual(a[i].stars[k].star.place, b[i].stars[k].star.place);
        }
        Assert.Greater(Enumerable.Range(0, a.Length).Count(i => a[i].Name != c[i].Name), 8);
    }

    [Test]
    public void TheScatterAndThePoleStarsFigureHoldNoneOfTheGroups()
    {
        foreach (int seed in new[] { 1, 2, 3 })
        {
            Assert.AreEqual(NightStars.Scatter(seed).Count + 4, NightStars.All(seed).Count);
            var drawn = NightStars.All(seed).Select(s => s.place).ToHashSet();
            foreach (var g in StarCompass.Groups(seed))
                foreach (var s in g.stars) Assert.IsFalse(drawn.Contains(s.star.place));
        }
    }
}
