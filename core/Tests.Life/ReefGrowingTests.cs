// A reef's patch grown on a worker, guessing the beds it has not been told and grown again once they are cast
// (ReefGrowing, B487), comes out the same as one grown asking each bed as it goes: the same points, colours and sway.
using NUnit.Framework;
using UnityEngine;

public class ReefGrowingTests
{
    static bool Bed(Vector2 xz, float guess, out float height)
    {
        float wave = Mathf.Sin(xz.x * 1.7f + xz.y * 0.9f);
        height = wave > 0.93f ? ReefGrowing.NoBed : wave < -0.9f ? -0.2f : -0.5f - 0.8f * (1f + wave);
        return height > ReefGrowing.NoBed + 1f;
    }

    [Test]
    public void APatchMadeCloseBeforeAFastEyeComesInAndNeverStandsThereAtOnce()
    {
        const float within = 70f, patch = 28f, frame = 1f / 60f;
        float shown = 0f, most = 0f;
        for (float away = 40f; away > 0f; away -= 200f * frame)
        {
            float next = ReefGrowing.ComesIn(shown, away, within, patch, frame);
            most = Mathf.Max(most, next - shown);
            shown = next;
        }
        Assert.Less(most, 0.03f);
        Assert.AreEqual(0f, ReefGrowing.ComesIn(0f, within + patch, within, patch, frame));
        Assert.AreEqual(1f, ReefGrowing.ComesIn(1f, within * 0.5f, within, patch, frame));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void GuessedAndCastIsTheSameAsAskedAsItGoes(bool inLife)
    {
        var plan = IslandPlan.Home(1);
        Laying.Patches(plan, 28f, 20f, out int x0, out int x1, out int z0, out int z1);
        int patches = 0, rounds = 0, points = 0;
        var asked = new ReefShape(0);
        var guessed = new ReefShape(0);
        for (int z = z0; z <= z1; z += 2)
            for (int x = x0; x <= x1; x += 2)
            {
                var corner = Laying.PatchCorner(plan, 28f, x, z);
                var direct = new ReefGrowing(plan, corner, 28f, 0.85f, x, z, inLife);
                var rows = direct.Rows(asked, Bed);
                while (rows.MoveNext()) { }
                var growing = new ReefGrowing(plan, corner, 28f, 0.85f, x, z, inLife);
                int round = 0;
                while (!growing.Guess(guessed))
                {
                    foreach (var xz in growing.guessed)
                        growing.Found(xz, Bed(xz, 0f, out float h) ? h : ReefGrowing.NoBed);
                    Assert.Less(++round, 400, "the guesses settle");
                }
                rounds += round;
                Assert.AreEqual(asked.verts, guessed.verts, $"patch {x} {z}: the same points");
                Assert.AreEqual(asked.colors, guessed.colors, $"patch {x} {z}: the same colours");
                Assert.AreEqual(asked.sway, guessed.sway, $"patch {x} {z}: the same sway");
                Assert.AreEqual(asked.tris, guessed.tris, $"patch {x} {z}: the same faces");
                if (asked.verts.Count > 0) patches++;
                points += asked.verts.Count;
            }
        TestContext.Out?.WriteLine($"REEF {patches} patches grown, {points} points, {rounds} rounds of casting");
        Assert.Greater(patches, 3, "the home island has a reef");
    }

    static ReefShape Grown(bool inLife)
    {
        var plan = IslandPlan.Home(1);
        Laying.Patches(plan, 28f, 20f, out int x0, out int x1, out int z0, out int z1);
        var all = new ReefShape(0);
        var one = new ReefShape(0);
        for (int z = z0; z <= z1; z += 2)
            for (int x = x0; x <= x1; x += 2)
            {
                var rows = new ReefGrowing(plan, Laying.PatchCorner(plan, 28f, x, z), 28f, 0.85f, x, z, inLife).Rows(one, Bed);
                while (rows.MoveNext()) { }
                all.verts.AddRange(one.verts);
                all.colors.AddRange(one.colors);
                all.tris.AddRange(one.tris);
            }
        return all;
    }

    [Test]
    public void AsInLifeItIsDullAndDarkAndNoneOfItIsTurquoise()
    {
        var before = Grown(false);
        var after = Grown(true);
        TestContext.Out?.WriteLine($"REEF {before.verts.Count} points and {before.tris.Count / 3} faces before, {after.verts.Count} and {after.tris.Count / 3} as in life");
        float bright = 0f, was = 0f;
        foreach (var c in before.colors) was += 0.3f * c.r + 0.59f * c.g + 0.11f * c.b;
        foreach (var c in after.colors)
        {
            bright += 0.3f * c.r + 0.59f * c.g + 0.11f * c.b;
            Assert.That(c.b, Is.LessThanOrEqualTo(Mathf.Max(c.r, c.g) * 1.1f + 1e-4f), $"{c.r:0.00} {c.g:0.00} {c.b:0.00} is blue");
            Assert.That(Mathf.Max(c.r, Mathf.Max(c.g, c.b)), Is.LessThan(0.6f));
        }
        Assert.That(bright / after.colors.Count, Is.InRange(0.04f, 0.6f * was / before.colors.Count));
        Assert.That(after.verts.Count, Is.LessThan(2.5f * before.verts.Count));
    }

    [Test]
    public void AKnobbedBoulderDrawsAsManyNumbersAsTheOldOneSoThePatchRoundItIsTheSame()
    {
        var old = new ReefShape(7);
        var knobbed = new ReefShape(7);
        old.Boulder(Vector3.zero, 1f, Color.white, 0.4f);
        knobbed.Knobbed(Vector3.zero, 1f, Color.white, 0.4f, ReefShape.FoldedSkin);
        Assert.That(knobbed.Next(), Is.EqualTo(old.Next()));
        Assert.That(knobbed.sway, Is.All.EqualTo(new Vector2(0f, ReefShape.FoldedSkin)), "stiff, and its skin told");
        Assert.That(ReefShape.FoldedSkin, Is.InRange(6.5f, 6.9f), "over any swaying thing's phase, as Reef.shader asks it");
        for (int i = 0; i < knobbed.tris.Count; i += 3)
        {
            Vector3 a = knobbed.verts[knobbed.tris[i]], b = knobbed.verts[knobbed.tris[i + 1]], c = knobbed.verts[knobbed.tris[i + 2]];
            Assert.That(Vector3.Dot(Vector3.Cross(b - a, c - a), (a + b + c) / 3f), Is.GreaterThan(0f), $"face {i / 3} looks out");
        }
    }

    [Test]
    public void TheReefIsAsInLifeWithNoSwitchAsked() => Assert.That(ReefGrowing.AsInLife, Is.True);
}
