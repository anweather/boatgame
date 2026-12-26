// A reef's patch grown on a worker, guessing the beds it has not been told and grown again once they are cast
// (ReefGrowing, B487), comes out the same as one grown asking each bed as it goes: the same points, colours and sway.
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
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

    static string Differs<T>(List<T> asked, List<T> guessed, string what)
    {
        if (asked.Count != guessed.Count) return $"{asked.Count} {what} asked, {guessed.Count} guessed";
        for (int i = 0; i < asked.Count; i++)
            if (!EqualityComparer<T>.Default.Equals(asked[i], guessed[i])) return $"{what} {i}: {asked[i]} asked, {guessed[i]} guessed";
        return null;
    }

    [Test]
    public void APatchMadeCloseBeforeAFastEyeComesInAndNeverStandsThereAtOnce()
    {
        const float within = 70f, patch = 28f, frame = 1f / 60f;
        float shown = 0f, most = 0f;
        for (float away = 40f; away > 0f; away -= 200f * frame)
        {
            float next = ReefComesIn.Shown(shown, away, within, patch, frame);
            most = Mathf.Max(most, next - shown);
            shown = next;
        }
        Assert.Less(most, 0.03f);
        Assert.AreEqual(0f, ReefComesIn.Shown(0f, within + patch, within, patch, frame));
        Assert.AreEqual(1f, ReefComesIn.Shown(1f, within * 0.5f, within, patch, frame));
    }

    [TestCase(false)]
    [TestCase(true)]
    public void GuessedAndCastIsTheSameAsAskedAsItGoes(bool inLife)
    {
        var plan = IslandPlan.Home(1);
        Laying.Patches(plan, 28f, 20f, out int x0, out int x1, out int z0, out int z1);
        int across = (x1 - x0) / 2 + 1, down = (z1 - z0) / 2 + 1, patches = 0, rounds = 0;
        long points = 0;
        var faults = new ConcurrentBag<string>();
        Parallel.For(0, across * down, () => (asked: new ReefShape(0), guessed: new ReefShape(0)), (k, _, shapes) =>
        {
            int x = x0 + k % across * 2, z = z0 + k / across * 2, round = 0;
            var (asked, guessed) = shapes;
            var corner = Laying.PatchCorner(plan, 28f, x, z);
            var rows = new ReefGrowing(plan, corner, 28f, 0.85f, x, z, inLife).Rows(asked, Bed);
            while (rows.MoveNext()) { }
            var growing = new ReefGrowing(plan, corner, 28f, 0.85f, x, z, inLife);
            while (!growing.Guess(guessed) && ++round < 400)
                foreach (var xz in growing.guessed)
                    growing.Found(xz, Bed(xz, 0f, out float h) ? h : ReefGrowing.NoBed);
            string fault = round >= 400 ? "the guesses do not settle" : Differs(asked.verts, guessed.verts, "points") ?? Differs(asked.colors, guessed.colors, "colours") ?? Differs(asked.sway, guessed.sway, "sway") ?? Differs(asked.tris, guessed.tris, "faces");
            if (fault != null) faults.Add($"patch {x} {z}: {fault}");
            Interlocked.Add(ref rounds, round);
            Interlocked.Add(ref points, asked.verts.Count);
            if (asked.verts.Count > 0) Interlocked.Increment(ref patches);
            return shapes;
        }, _ => { });
        Assert.IsEmpty(faults);
        TestContext.Out?.WriteLine($"REEF {patches} patches grown, {points} points, {rounds} rounds of casting");
        Assert.Greater(patches, 3, "the home island has a reef");
    }

    [Test]
    public void WhatOneBedTaughtIsGuessedForTheNextSoAPatchSettlesInAFewRounds()
    {
        var plan = IslandPlan.Home(1);
        Laying.Patches(plan, 28f, 20f, out int x0, out int x1, out int z0, out int z1);
        int across = (x1 - x0) / 2 + 1, down = (z1 - z0) / 2 + 1;
        var rounds = new ConcurrentBag<int>();
        bool EdgeAndRocks(Vector2 xz, out float height)
        {
            height = plan.Shape(xz, out _, out _, out _, false);
            var rock = new Vector2(Mathf.Repeat(xz.x, 9f) - 4.5f, Mathf.Repeat(xz.y, 9f) - 4.5f);
            if (rock.magnitude < 1.5f) height = -0.3f;
            if (Mathf.Repeat(xz.x, 40f) < 14f) height = ReefGrowing.NoBed;
            return height > ReefGrowing.NoBed + 1f;
        }
        Parallel.For(0, across * down, () => new ReefShape(0), (k, _, shape) =>
        {
            int x = x0 + k % across * 2, z = z0 + k / across * 2, round = 1;
            var growing = new ReefGrowing(plan, Laying.PatchCorner(plan, 28f, x, z), 28f, 0.85f, x, z, true);
            for (; !growing.Guess(shape) && round < 400; round++)
                foreach (var xz in growing.guessed) growing.Found(xz, EdgeAndRocks(xz, out float h) ? h : ReefGrowing.NoBed);
            if (shape.verts.Count > 0) rounds.Add(round);
            return shape;
        }, _ => { });
        var all = new List<int>(rounds);
        all.Sort();
        TestContext.Out?.WriteLine($"REEF {all.Count} patches with rocks and an edge: {all[all.Count / 2]} rounds in the middle, {all[all.Count * 9 / 10]} at nine in ten, {all[^1]} at most");
        Assert.Less(all[all.Count * 9 / 10], 30);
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
            if (!(c.b <= Mathf.Max(c.r, c.g) * 1.1f + 1e-4f)) Assert.Fail($"{c.r:0.00} {c.g:0.00} {c.b:0.00} is blue");
            if (!(Mathf.Max(c.r, Mathf.Max(c.g, c.b)) < 0.6f)) Assert.Fail($"{c.r:0.00} {c.g:0.00} {c.b:0.00} is bright");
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
