// The pass through broken ledges as the game reads it (704): the file holds the pass as the code works it out today, no dearer near than was asked and few triangles afar; an island's ground is led into it with no edge, and beyond it is what it was.
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class LedgesKeptTests
{
    static readonly LedgesKept kept = LedgesKept.Read(Assets());

    static string Assets()
    {
        var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (at != null && !Directory.Exists(Path.Combine(at.FullName, "unity/Assets/StreamingAssets"))) at = at.Parent;
        return Path.Combine(at.FullName, "unity/Assets/StreamingAssets");
    }

    [Test]
    public void TheFileIsThePassAsItIsWorkedOutToday()
    {
        var (file, now) = (new LedgesPass(kept), new LedgesPass(kept.seed));
        Assert.That((file.Seat - now.Seat).magnitude + (file.Left - now.Left).magnitude, Is.LessThan(0.01f), "node tools/ledges-page/keep.mjs writes it anew");
        for (int k = 0; k < 400; k++)
        {
            var at = new Vector2(-28f + 64f * Seeded.Unit(1, k, 1), -10f + 55f * Seeded.Unit(1, k, 2));
            Assert.That(file.Bare(at), Is.EqualTo(now.Bare(at)).Within(0.01f), $"{at}: node tools/ledges-page/keep.mjs writes it anew");
        }
    }

    [Test]
    public void ItIsNoDearerThanAsked()
    {
        int Of(int level) => kept.levels[level].Sum(q => q.tris.Length / 3);
        Assert.That(Of(0), Is.InRange(60000, 112000));
        Assert.That(Of(1), Is.LessThan(30000));
        Assert.That(Of(2), Is.LessThan(7000));
        foreach (var quarter in kept.levels.SelectMany(l => l))
        {
            Assert.That(quarter.tris.All(t => t >= 0 && t < quarter.at.Length));
            Assert.That(quarter.normal.All(n => Mathf.Abs(n.magnitude - 1f) < 0.03f));
        }
    }

    [Test]
    public void AnIslandIsLedIntoItWithNoEdgeButItsOwn()
    {
        var pass = new LedgesPass(kept);
        var spot = new LedgesSpot { at = new Vector2(12f, -40f), turn = 0.7f, level = 21f };
        float Own(Vector2 at) => spot.level + pass.Bare(spot.Local(at)) + 3f * Mathf.Sin(at.x / 15f);
        float Share(Vector2 at) => spot.Share(pass, at);
        float Ground(Vector2 at) => Mathf.Lerp(Own(at), spot.level + pass.Bare(spot.Local(at)), Share(at));
        var middle = spot.World(new Vector2(4f, 16f));
        for (int turn = 0; turn < 24; turn++)
        {
            var way = new Vector2(Mathf.Cos(turn * Mathf.PI / 12f), Mathf.Sin(turn * Mathf.PI / 12f));
            Assert.That(Ground(middle + way * 95f), Is.EqualTo(Own(middle + way * 95f)));
            for (float off = 0f; off < 95f; off += 0.25f)
            {
                var (at, next) = (middle + way * off, middle + way * (off + 0.25f));
                float own = Mathf.Abs(pass.Bare(spot.Local(next)) - pass.Bare(spot.Local(at)));
                Assert.That(Mathf.Abs(Ground(next) - Ground(at)) - own, Is.LessThan(0.16f), $"{at}");
            }
        }
    }
}
