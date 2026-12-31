using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Worn land's rock drawn with fewer faces (#1770): two chunks side by side leave out the same points of the line they share, so no gap opens between them; far chunks are much lighter than near ones were; what a foot stands on stays near the stone however light the drawn skin becomes; and land that is not worn is made as it was.
public sealed class SkinSeamsTests
{
    static HashSet<(Vector3, Vector3)> Seam(BrokenCliffs of, CliffKey key, out int raw)
    {
        var skin = BrokenSkin.Made(of, key.Cell, key.x, key.y, key.z);
        bool On(Vector3 a, Vector3 b) => (skin.seams.GetValueOrDefault(a) & skin.seams.GetValueOrDefault(b)) is 1 or 2 or 4;
        var before = skin.at.ToArray();
        raw = CliffPiece.Open(skin.tris.ToArray()).Keys.Count(e => On(before[e.Item1], before[e.Item2]));
        var (at, tris, _) = CliffPiece.Skin(of, key, out _);
        return CliffPiece.Open(tris).Keys.Select(e => (at[e.Item1], at[e.Item2])).Where(e => On(e.Item1, e.Item2)).ToHashSet();
    }

    [TestCase(CliffKey.Coarsest), TestCase(CliffKey.Feet), TestCase(CliffKey.Near)]
    public void TwoChunksSideBySideLeaveOutTheSamePoints(int level)
    {
        var of = CliffHeadland.Made(worn: true);
        var all = new HashSet<(Vector3, Vector3)>();
        int raw = 0;
        foreach (var key in CliffHeadland.Leaves(of, level))
        {
            all.UnionWith(Seam(of, key, out int had));
            raw += had;
        }
        float Off(Vector3 p, (Vector3 a, Vector3 b) e)
        {
            var along = e.b - e.a;
            return (p - e.a - along * Mathf.Clamp01(Vector3.Dot(p - e.a, along) / Mathf.Max(1e-9f, along.sqrMagnitude))).magnitude;
        }
        var before = new HashSet<(Vector3, Vector3)>();
        foreach (var key in CliffHeadland.Leaves(of, level))
        {
            var skin = BrokenSkin.Made(of, key.Cell, key.x, key.y, key.z);
            foreach (var (a, b) in CliffPiece.Open(skin.tris.ToArray()).Keys)
                if ((skin.seams.GetValueOrDefault(skin.at[a]) & skin.seams.GetValueOrDefault(skin.at[b])) is 1 or 2 or 4) before.Add((skin.at[a], skin.at[b]));
        }
        int ends = before.Count(e => !before.Contains((e.Item2, e.Item1)));
        var alone = all.Where(e => !all.Contains((e.Item2, e.Item1))).ToList();
        int parted = alone.Count(e => !alone.Any(o => Vector3.Dot(o.Item2 - o.Item1, e.Item2 - e.Item1) < 0f && Off((e.Item1 + e.Item2) * 0.5f, o) < 0.02f));
        TestContext.Out.WriteLine($"{CliffKey.CellOf(level)} m: {raw} edges along the seams, {all.Count} left, {alone.Count} not met whole from the other side, {parted} parted from it, where {ends} were the rock's end before");
        Assert.That(all.Count, Is.LessThan(raw * 0.9f));
        Assert.That(parted, Is.LessThanOrEqualTo(ends + all.Count * 0.06f));
    }

    [Test]
    public void FarRockIsLightAndNearRockIsAsItWas()
    {
        BrokenCliffs worn = CliffHeadland.Made(worn: true), today = CliffHeadland.Made();
        int Faces(BrokenCliffs of, int level) => CliffHeadland.Leaves(of, level).Where((_, k) => level < CliffKey.Near || k % 5 == 0).Sum(k => CliffPiece.Skin(of, k, out _).tris.Length / 3);
        for (int level = 0; level < CliffKey.Levels; level++)
        {
            int now = Faces(worn, level), was = Faces(today, level);
            TestContext.Out.WriteLine($"{CliffKey.CellOf(level)} m: {was} faces today, {now} worn");
            Assert.That(now, Is.LessThan(was * (level < CliffKey.Finest ? 0.8f : 1f)));
        }
    }

    [Test]
    public void WhatAFootStandsOnStaysAsFineAsItWas()
    {
        var of = CliffHeadland.Made(worn: true);
        foreach (int level in new[] { CliffKey.Feet, CliffKey.Near })
        {
            int drawn = 0, stood = 0;
            foreach (var key in CliffHeadland.Leaves(of, level).Where((_, k) => level < CliffKey.Near || k % 5 == 0))
            {
                drawn += CliffPiece.Skin(of, key, out _).tris.Length / 3;
                stood += CliffPiece.Underfoot(of, key).tris.Length / 3;
            }
            Assert.That(stood, Is.GreaterThan(drawn * 1.1f), $"{CliffKey.CellOf(level)} m");
        }
    }
}
