// The colour of each painting on the whole, written down (PaintedMeans), is what averaging it gives, and none is left to be averaged on the game's own thread. A painting changed: put the line the failure prints into the table.
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PaintedMeansTests
{
    static IEnumerable<KitPainting> Averaged => KitPaintings.All.Where(p => !p.Alike).Distinct();

    [TestCaseSource(nameof(Averaged)), Parallelizable(ParallelScope.All)]
    public void EachIsWhatAveragingItGives(KitPainting painting)
    {
        var is_ = painting.Averaged();
        string row = string.Format(CultureInfo.InvariantCulture, "{{ \"{0}\", new Color({1:R}f, {2:R}f, {3:R}f) }},", PaintedMeans.Called(painting), is_.r, is_.g, is_.b);
        Assert.That(PaintedMeans.Of(painting), Is.Not.Null, "not in the table: " + row);
        var said = PaintedMeans.Of(painting).Value;
        Assert.That(Mathf.Max(Mathf.Abs(said.r - is_.r), Mathf.Abs(said.g - is_.g), Mathf.Abs(said.b - is_.b)), Is.LessThan(1e-5f), "the table is old: " + row);
        Assert.That(painting.Mean, Is.EqualTo(said));
    }

    [Test]
    public void NoTwoPaintingsShareARow() =>
        Assert.That(Averaged.GroupBy(PaintedMeans.Called).Where(g => g.Count() > 1).Select(g => g.Key), Is.Empty);
}
