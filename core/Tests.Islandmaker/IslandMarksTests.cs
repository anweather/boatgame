// One mark to an island (#1274): no maker lays one by itself; the kinds are shared out the same on every run and never the same within 15 km; a mark laid on a settled island moves no landing, site, way or view and stays inside the island's reach, over the ground that was there; an island kept in the island cache keeps its mark; and an island's far shape with its mark on stays within the far view's most points and weighs at most a tenth more, but for a span of 64 points.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class IslandMarksTests
{
    const int Seed = 1;

    static List<PlacedIsland> placed;
    static WorldSites sites;
    static Dictionary<int, MarkKind> given;

    [OneTimeSetUp]
    public void Lay()
    {
        placed = IslandLayout.All(Seed, IslandWorld.Current.HandMade(Seed));
        sites = WorldSites.Make(Seed, placed);
        given = IslandMarks.Give(Seed, placed, sites.cityKeys);
    }

    static IEnumerable<(PlacedIsland placed, IslandShape shape, IslandSites sites)> Settled()
    {
        var seen = new HashSet<MarkKind>();
        foreach (var p in placed.Where(p => given.ContainsKey(p.key) && p.recipe.scale <= IslandScale.Large))
        {
            if (!seen.Add(given[p.key])) continue;
            var shape = IslandMaker.Fitted(p.recipe, out _);
            yield return (p, shape, IslandMaker.Settle(shape, sites.GrantOf(p)));
        }
    }

    static string Stands(IslandShape shape, IslandSites on)
    {
        var landings = IslandCheck.Landings(shape).Select(l => $"{l.bearing} {l.arc} {l.shore.x:R} {l.shore.y:R}");
        var at = on.sites.Select(s => $"{s.type.id} {shape.Height(s.at):R}");
        var ways = shape.ways.SelectMany(w => w.points).Select(q => $"{shape.Height(new Vector2(q.x, q.z)):R}");
        var views = on.views.vantages.Select(v => $"{shape.Height(v.At):R}").Concat(on.views.Faults(shape));
        return string.Join("\n", landings.Concat(at).Concat(ways).Concat(views));
    }

    [Test]
    public void NoTwoOfAKindStandWithinFifteenKilometres()
    {
        var at = placed.Where(p => given.ContainsKey(p.key)).ToList();
        Assert.Greater(at.Count, 100);
        for (int a = 0; a < at.Count; a++)
            for (int b = a + 1; b < at.Count; b++)
                if (given[at[a].key] == given[at[b].key]) Assert.GreaterOrEqual(World.Distance(at[a].centre, at[b].centre), IslandMarks.ApartKm * 1000f);
        CollectionAssert.AreEquivalent(given, IslandMarks.Give(Seed, placed, sites.cityKeys));
    }

    [Test]
    public void AMarkMovesNothingAndNoneIsLaidUnasked()
    {
        int laid = 0;
        foreach (var (p, shape, on) in Settled())
        {
            Assert.IsNull(shape.mark, "the maker lays none by itself");
            var bare = IslandMaker.Fitted(p.recipe, out _);
            string before = Stands(shape, on);
            var mark = IslandMarks.Lay(shape, on, given[p.key], WorldSites.WeatherFrom(Seed));
            if (mark == null) continue;
            laid++;
            Assert.AreEqual(before, Stands(shape, on), $"{mark.kind} on {p.recipe.Line()}");
            Assert.Less(mark.at.magnitude + mark.radius, shape.recipe.Reach);
            var (kept, _) = Back(shape, on);
            Assert.AreEqual(mark.Top, kept.mark.Top);
            bare.mark = mark;
            Weighs(p, bare);
        }
        Assert.GreaterOrEqual(laid, 7, "kinds laid");
    }

    static (IslandShape shape, IslandSites sites) Back(IslandShape shape, IslandSites on)
    {
        Assert.IsTrue(IslandsKept.FromBytes("mark", IslandsKept.Bytes("mark", shape, on), out var kept));
        return kept;
    }

    static void Weighs(PlacedIsland p, IslandShape marked)
    {
        var with = IslandFar.For(new IslandSeen(MadeIslands.CoarseOf(p, marked)), Seed).Packed();
        var mark = marked.mark;
        marked.mark = null;
        var without = IslandFar.For(new IslandSeen(MadeIslands.CoarseOf(p, marked)), Seed).Packed();
        var verts = new List<Vector3>();
        var tris = new List<int>();
        mark.Span(verts, tris);
        Assert.LessOrEqual(with.verts.Length, without.verts.Length * 1.1f, mark.kind.ToString());
        Assert.LessOrEqual(with.verts.Length + verts.Count, IslandFar.MadeMostPoints * IslandFar.MadeMostPoints, mark.kind.ToString());
        Assert.LessOrEqual(verts.Count, 64);
        Assert.LessOrEqual(tris.Count / 3, 120);
        if (!IslandMark.AtSea(mark.kind) && !IslandMark.OfTrees(mark.kind)) Assert.Greater(with.highest, mark.ground + mark.height * 0.4f, mark.kind + " shows in the far shape");
    }
}
