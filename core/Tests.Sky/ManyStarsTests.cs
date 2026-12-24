using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

// The night's stars as unlike as real ones (#1713, ManyStars, StarTable): counted by brightness as the real sky's are, no thicker toward a cube's corners and twice as thick along the Milky Way, with tight knots, a colour in the brightest alone; the pole star outshines all within 20 degrees and nothing brilliant is near it; the steering groups stand where they stood, told apart; every world its own and the same twice; and the table gives a pixel every star that can reach it, with the shader's numbers the same as these.
public class ManyStarsTests
{
    static readonly int[] Seeds = { 1, 2, 3, 7, 42 };
    static readonly Dictionary<int, List<ManyStars.Lit>> Made = new();

    static List<ManyStars.Lit> Sky(int seed) => Made.TryGetValue(seed, out var s) ? s : Made[seed] = ManyStars.All(seed);

    static void Say(string line) => TestContext.Out?.WriteLine(line);

    [Test]
    public void AsManyOfEachBrightnessAsTheRealSkyHas()
    {
        foreach (int seed in Seeds)
        {
            var sky = Sky(seed);
            foreach (var (magnitude, real) in new[] { (0f, 4), (1f, 15), (2f, 48), (3f, 170), (4f, 513), (5f, 1604), (6f, 5023) })
            {
                int n = sky.Count(s => s.magnitude < magnitude);
                Assert.That(n, Is.InRange(real * 0.85 - 2, real * 1.15 + 2), $"seed {seed}, brighter than {magnitude}: the real sky has {real}");
            }
            float brightest = sky.Max(s => s.Light);
            Assert.That(sky.Count(s => s.Light > brightest * 0.5f), Is.LessThanOrEqualTo(8), $"seed {seed}: none stands out");
        }
    }

    [Test]
    public void TwiceAsThickAlongTheMilkyWayAndNoThickerTowardACubesCorners()
    {
        int along = 0, far = 0, corners = 0, middles = 0;
        foreach (int seed in Seeds)
            foreach (var s in ManyStars.Scatter(seed))
            {
                float off = Mathf.Abs(Vector3.Dot(s.place, ManyStars.WayAxis));
                if (off < 0.1f) along++;
                if (off > 0.5f && off < 0.9f) far++;
                var a = new Vector3(Mathf.Abs(s.place.x), Mathf.Abs(s.place.y), Mathf.Abs(s.place.z));
                if (off < 0.45f) continue;
                if (Vector3.Angle(a, Vector3.one) < 20f) corners++;
                if (Mathf.Max(a.x, Mathf.Max(a.y, a.z)) > Mathf.Cos(20f * Mathf.Deg2Rad)) middles++;
            }
        double twice = along / 0.1 / (far / 0.4);
        Assert.That(twice, Is.InRange(1.7, 2.2));
        var rays = Enumerable.Range(0, 200000).Select(i => Ray(i)).Where(d => Mathf.Abs(Vector3.Dot(d, ManyStars.WayAxis)) >= 0.45f).ToArray();
        double cornerRoom = rays.Count(d => Vector3.Angle(new Vector3(Mathf.Abs(d.x), Mathf.Abs(d.y), Mathf.Abs(d.z)), Vector3.one) < 20f), middleRoom = rays.Count(d => Mathf.Max(Mathf.Abs(d.x), Mathf.Max(Mathf.Abs(d.y), Mathf.Abs(d.z))) > Mathf.Cos(20f * Mathf.Deg2Rad));
        double thicker = corners / cornerRoom / (middles / middleRoom);
        Say($"along the way {twice:F2} times; the corners {thicker:F2} times the middles");
        Assert.That(thicker, Is.InRange(0.88, 1.13));
    }

    static Vector3 Ray(int i)
    {
        float y = 1f - 2f * (i + 0.5f) / 200000f, a = i * 2.39996323f % (2f * Mathf.PI), r = Mathf.Sqrt(1f - y * y);
        return new Vector3(r * Mathf.Cos(a), y, r * Mathf.Sin(a));
    }

    [Test]
    public void FourToSixTightKnotsAndAColourInTheBrightestAlone()
    {
        foreach (int seed in Seeds)
        {
            var sky = Sky(seed);
            var knot = sky.Where(s => s.knot).ToList();
            Assert.That(knot.Count, Is.InRange(ManyStars.KnotsLeast * ManyStars.KnotLeast, ManyStars.KnotsMost * ManyStars.KnotMost), $"seed {seed}");
            foreach (var s in knot) Assert.That(knot.Count(o => NightStars.Apart(o.place, s.place) < 3f), Is.InRange(ManyStars.KnotLeast, ManyStars.KnotMost));
            var coloured = sky.Where(s => !s.figure && s.tint != ManyStars.White).ToList();
            Assert.That(coloured.Count, Is.LessThanOrEqualTo(ManyStars.Coloured));
            Assert.That(coloured.Max(s => s.magnitude), Is.LessThan(3f), $"seed {seed}: a faint star with a colour");
        }
    }

    [Test]
    public void ThePoleStarOutshinesAllRoundItAndTheFiguresStandWhereTheyStood()
    {
        foreach (int seed in Seeds)
        {
            var sky = Sky(seed);
            var plan = NightStars.Plan(seed);
            var pole = sky.Single(s => s.place == plan.pole.place);
            foreach (var s in sky)
                if (s.place != pole.place && NightStars.Apart(s.place, pole.place) < 19f) Assert.That(s.Light, Is.LessThan(pole.Light * 0.8f), $"seed {seed}");
            foreach (var p in plan.pointers) Assert.That(sky.Count(s => s.place == p.place), Is.EqualTo(1));
            var groups = StarCompass.Groups(seed);
            foreach (var g in groups)
            {
                foreach (var star in g.stars) Assert.That(sky.Count(s => s.figure && s.tint == ManyStars.GroupTint(star.hue) && NightStars.Apart(s.place, star.star.place) < 0.7f), Is.GreaterThanOrEqualTo(1), $"seed {seed}, {g.Name}");
                var near = sky.Where(s => s.figure && NightStars.Apart(s.place, g.place) < 1.8f).ToList();
                Assert.That(near.Count, Is.EqualTo(g.stars.Length));
                foreach (var one in near)
                    foreach (var other in near)
                        if (one.place != other.place) Assert.That(NightStars.Apart(one.place, other.place), Is.GreaterThan(0.2f), $"seed {seed}, {g.Name}: two stars run together");
                foreach (var s in sky)
                    if (!s.figure && s.magnitude < ManyStars.Marked) Assert.That(NightStars.Apart(s.place, g.place), Is.GreaterThan(3f), $"seed {seed}, {g.Name}");
            }
        }
    }

    [Test]
    public void EveryWorldItsOwnAndTheSameOnEveryMachine()
    {
        var a = ManyStars.All(5);
        var b = ManyStars.All(5);
        Assert.That(a.Select(s => (s.place, s.magnitude, s.tint)), Is.EqualTo(b.Select(s => (s.place, s.magnitude, s.tint))));
        var c = ManyStars.All(6).OrderBy(s => s.magnitude).First();
        Assert.That(NightStars.Apart(a.OrderBy(s => s.magnitude).First().place, c.place), Is.GreaterThan(1f));
    }

    [Test]
    public void ThePixelsCellHoldsEveryStarThatCanReachIt()
    {
        var sky = Sky(1);
        var table = new StarTable(sky);
        Say($"{sky.Count} stars, {table.listed} listed, the fullest cell {table.fullest}, {100f * table.empty / (StarTable.Cells * StarTable.Cells * 6):F0} in 100 cells empty, {table.texels.Length * 4 / 1024} KB");
        Assert.That(table.fullest, Is.LessThanOrEqualTo(24));
        for (int i = 0; i < 4000; i++)
        {
            var star = sky[i * 7 % sky.Count];
            float reach = star.Light > 1f ? StarTable.GlowReach : StarTable.SpotReach;
            Asked(table, star, NightStars.Away(star.place, i * 137.5f, reach * 0.999f * Mathf.Rad2Deg));
        }
        foreach (int x in new[] { -1, 1 })
            foreach (int y in new[] { -1, 1 })
                foreach (int z in new[] { -1, 1 })
                {
                    var star = new ManyStars.Lit { place = new Vector3(x, y, z).normalized, magnitude = -1f };
                    var one = new StarTable(new[] { star });
                    for (int k = 0; k < 360; k++) Asked(one, star, NightStars.Away(star.place, k, StarTable.GlowReach * 0.999f * Mathf.Rad2Deg));
                }
    }

    static void Asked(StarTable table, ManyStars.Lit star, Vector3 pixel)
    {
        int cell = StarTable.CellOf(pixel), first = (int)table.texels[cell * 4], count = (int)table.texels[cell * 4 + 1];
        for (int k = 0; k < count; k++)
        {
            int at = (first + k * StarTable.TexelsAStar) * 4;
            if (table.texels[at] == star.place.x && table.texels[at + 1] == star.place.y && table.texels[at + 2] == star.place.z) return;
        }
        Assert.Fail($"a pixel {NightStars.Apart(pixel, star.place):F3} degrees from a star is not told of it");
    }

    [Test]
    public void TheShadersNumbersAreTheTables()
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (folder != null && !Directory.Exists(Path.Combine(folder, "unity", "Assets"))) folder = Path.GetDirectoryName(folder);
        string shader = File.ReadAllText(Path.Combine(folder, "unity/Assets/Boat/Scripts/Sky/Shaders/ManyStars.hlsl"));
        float Of(string name) => float.Parse(Regex.Match(shader, $@"\b{name} = ([\d.]+)").Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
        Assert.That(Of("StarTableCells"), Is.EqualTo(StarTable.Cells));
        Assert.That(Of("StarTableWidth"), Is.EqualTo(StarTable.Width));
        Assert.That(Of("StarSpotReach"), Is.EqualTo(StarTable.SpotReach));
        Assert.That(Of("StarGlowReach"), Is.EqualTo(StarTable.GlowReach));
        Assert.That(Of("StarWidestPlain"), Is.GreaterThanOrEqualTo(Mathf.Sqrt(1f + Of("StarWidens") * Mathf.Log(1f / Of("StarWidensFrom"), 2f))));
    }

    [Test]
    public void TheFaintGoOutFirstAtDuskAndUnderTheMoon()
    {
        Assert.That(ManyStars.PutOut(1f, 0f, 1f), Is.EqualTo(0f));
        Assert.That(ManyStars.PutOut(0.3f, 0f, 1f), Is.GreaterThan(ManyStars.LightOf(4f)));
        Assert.That(ManyStars.PutOut(1f, 1f, 1f), Is.InRange(ManyStars.LightOf(8f), ManyStars.LightOf(5f)));
        Assert.That(ManyStars.PutOut(1f, 1f, -0.1f), Is.EqualTo(0f));
        Assert.That(ManyStars.FlickerClock(1e7), Is.InRange(0f, ManyStars.FlickerWrap));
    }
}
