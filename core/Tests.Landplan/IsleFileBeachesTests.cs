// The valley isle's beaches let out gently (455, IsleFileGround.Eased): over the file's own ground, its sand rises about one in fifteen from the water where it rose a metre in three; the coast stays where it was, nothing beyond the beach moves, and rock, rivers and lakes stay as the file has them.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class IsleFileBeachesTests
{
    static IsleFileGround eased;

    static IsleFileGround File => IsleFileGroundTests.Isle();

    static IsleFileGround Eased => eased ??= File.Eased();

    static float[] Shore(IsleFileGround ground, float ashore)
    {
        var heights = new System.Collections.Generic.List<float>();
        for (int y = 2; y < ground.h; y += 5)
            for (int x = 2; x < ground.w; x += 5)
            {
                var at = ground.Middle(x, y);
                float high = ground.Shape(at, out _, out _, out float here);
                if (Mathf.Abs(here - ashore) < 1f && Eased.LookOf(x, y) is MadeLook.Beach or MadeLook.Sea) heights.Add(high);
            }
        return heights.OrderBy(v => v).ToArray();
    }

    static float Middling(IsleFileGround ground, float ashore) => Shore(ground, ashore) is { Length: > 0 } all ? all[all.Length / 2] : float.NaN;

    [Test]
    public void TheSandRunsUpFromTheWatersEdgeWithNoBank()
    {
        foreach (float ashore in new[] { -20f, -10f, -4f, 4f, 10f, 20f, 40f })
            TestContext.Out?.WriteLine($"{ashore:0} m from the edge: {Middling(File, ashore):0.00} m before, {Middling(Eased, ashore):0.00} m after");
        Assert.That(Middling(File, 4f), Is.GreaterThan(0.9f), "the file's bank");
        Assert.That(Middling(Eased, 4f), Is.InRange(0.1f, 0.45f));
        Assert.That(Middling(Eased, 10f), Is.InRange(0.5f, 1.1f));
        Assert.That(Middling(Eased, -4f), Is.InRange(-0.5f, -0.1f));
    }

    [Test]
    public void TheGentlerBeachDigsNoTrenchBehindTheCoastsCliff()
    {
        var gentler = File.Eased(true);
        for (float along = 0f; along <= 12f; along += 4f)
            for (float s = -40f; s <= 20f; s += 4f)
            {
                var at = new Vector2(300f, -60f) + new Vector2(0.78f, 0.62f) * along + new Vector2(0.62f, -0.78f) * s;
                Assert.That(gentler.HeightAt(at), Is.EqualTo(File.HeightAt(at)).Within(0.5f), $"the hill behind the cliff at {at}");
            }
        Assert.That(Middling(gentler, 10f), Is.LessThan(Middling(Eased, 10f)), "the sand is gentler still");
    }

    [Test]
    public void OnlyTheBeachIsTouched()
    {
        int moved = 0;
        for (int y = 0; y < File.h; y += 3)
            for (int x = 0; x < File.w; x += 3)
            {
                var at = File.Middle(x, y);
                float was = File.Shape(at, out _, out _, out float ashore), now = Eased.HeightAt(at);
                var look = Eased.LookOf(x, y);
                if (ashore > IsleFileGround.EasedInEnds + 6f || ashore < -IsleFileGround.EasedOutEnds - 6f || look is MadeLook.Cliff or MadeLook.River or MadeLook.Lake)
                    Assert.That(now, Is.EqualTo(was).Within(0.02f), $"{look} {ashore:0} m from the edge at {at}");
                else if (Mathf.Abs(now - was) > 0.1f) moved++;
                if (ashore > 3f) Assert.That(now, Is.LessThanOrEqualTo(was + 0.02f), $"land raised at {at}");
                if (ashore < -3f) Assert.That(now, Is.InRange(was - 0.02f, was + IsleFileGround.MostFilled + 0.02f), $"the sea's bed at {at}");
            }
        Assert.That(moved, Is.GreaterThan(1000));
        Assert.That(Eased.Peak, Is.EqualTo(File.Peak));
    }

    [Test]
    public void TheSeaStaysSeaAndOnlyTheLineOfCliffBeforeTheSandChangesItsLook()
    {
        int turned = 0;
        for (int y = 0; y < File.h; y++)
            for (int x = 0; x < File.w; x++)
            {
                MadeLook was = File.LookOf(x, y), now = Eased.LookOf(x, y);
                if (was == now) continue;
                Assert.That((was, now), Is.EqualTo((MadeLook.Cliff, MadeLook.Beach)), $"cell {x},{y}");
                File.Shape(File.Middle(x, y), out _, out _, out float ashore);
                Assert.That(ashore, Is.LessThan(2.5f), $"cell {x},{y}");
                turned++;
            }
        TestContext.Out?.WriteLine($"{turned} cells of the bank are sand");
        Assert.That(turned, Is.InRange(3000, 8000));
    }

    [Test]
    public void AGentleSlopeIsNoStair()
    {
        Assert.That(Eased.unit, Is.LessThan(0.02f));
        for (float ashore = -IsleFileGround.EasedOutTo; ashore < IsleFileGround.EasedInTo; ashore += 0.5f)
        {
            float slope = (IsleFileGround.BeachAt(ashore + 0.5f) - IsleFileGround.BeachAt(ashore)) / 0.5f;
            Assert.That(slope, Is.InRange(0.05f, 0.15f), $"{ashore} m from the edge");
        }
    }

    [Test]
    public void TheEasedGroundLiesAsFarInlandAsItsOwnLooksSay()
    {
        const float Across = 1.41421356f;
        bool Sea(int x, int y) => Eased.LookOf(x, y) == MadeLook.Sea;
        for (int y = 40; y < Eased.h - 40; y += 37)
            for (int x = 40; x < Eased.w - 40; x += 37)
            {
                float nearest = float.MaxValue;
                for (int j = -30; j <= 30; j++)
                    for (int i = -30; i <= 30; i++)
                        if (Sea(x + i, y + j) != Sea(x, y)) nearest = Mathf.Min(nearest, Mathf.Abs(Mathf.Abs(i) - Mathf.Abs(j)) + Across * Mathf.Min(Mathf.Abs(i), Mathf.Abs(j)));
                if (nearest > 30f) continue;
                Eased.Shape(Eased.Middle(x, y), out _, out _, out float ashore);
                Assert.That(ashore, Is.EqualTo((Sea(x, y) ? -1f : 1f) * (nearest - 0.5f) * Eased.cell).Within(0.05f), $"cell {x}, {y}");
            }
    }
}
