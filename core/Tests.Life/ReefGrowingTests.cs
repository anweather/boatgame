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
    public void GuessedAndCastIsTheSameAsAskedAsItGoes()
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
                var direct = new ReefGrowing(plan, corner, 28f, 0.85f, x, z);
                var rows = direct.Rows(asked, Bed);
                while (rows.MoveNext()) { }
                var growing = new ReefGrowing(plan, corner, 28f, 0.85f, x, z);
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

    [Test]
    public void InClearWaterTheCoralIsQuietNeverBlueAndAPlateHasAnUnderside()
    {
        foreach (var c in ReefGrowing.Quiet)
        {
            Assert.That(c.maxColorComponent, Is.LessThan(0.5f));
            Assert.That(c.g, Is.LessThanOrEqualTo(c.r));
        }
        var shape = new ReefShape(3);
        shape.Plate(Vector3.zero, 1f, ReefGrowing.Quiet[0]);
        float highest = float.MinValue, brightest = 0f, darkest = 1f;
        for (int i = 0; i < shape.verts.Count; i++)
        {
            highest = Mathf.Max(highest, shape.verts[i].y);
            brightest = Mathf.Max(brightest, shape.colors[i].r);
            darkest = Mathf.Min(darkest, shape.colors[i].r);
        }
        Assert.That(highest, Is.LessThan(0.35f), "it lies low in the reef");
        Assert.That(brightest, Is.GreaterThan(4f * darkest), "a paler rim over a dark underside");
        Assert.That(shape.tris, Has.All.InRange(0, shape.verts.Count - 1));
    }
}
