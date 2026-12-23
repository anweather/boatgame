// How much of a made island a walker reaches from its beaches (#1475, WalkerReach): a ramp is walked to its top and a wall is not, the scramble is the sailor's own, and for the islands of seeds 1 to 50 the table of land reached, the top, the pieces left and where walks straight uphill stop.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class WalkerReachTests
{
    static readonly List<Vector2> West = new() { new Vector2(-45f, 0f) };

    static Func<Vector2, float> Cone(float peak, float radius, Func<Vector2, float> plus = null) => p => peak * (1f - p.magnitude / radius) + (plus?.Invoke(p) ?? 0f);

    [Test]
    public void AGentleConeIsReachedToItsTop()
    {
        var w = WalkerReach.Of(Cone(30f, 50f), 60f, West, 1);
        Assert.That(w.Share, Is.EqualTo(1f));
        Assert.That(w.TopReached);
        Assert.That(w.ends[(int)WalkerReach.End.Summit], Is.EqualTo(w.WalksTaken));
        Assert.That(w.WalksTaken, Is.EqualTo(WalkerReach.Walks));
    }

    [Test]
    public void ACliffRingLeavesTheTopUnreachedAndWalksStopAtItsRim()
    {
        var w = WalkerReach.Of(Cone(20f, 50f, p => p.magnitude < 20f ? 8f : 0f), 60f, West, 2);
        TestContext.Out?.WriteLine($"cone with an 8 m ring: {w.Share * 100f:0.0}% reached, top {(w.TopReached ? "yes" : "no")}, walks summit {w.ends[0]}, lower top {w.ends[1]}, rim {w.ends[2]}; largest piece {w.pieces[0].cells} m2, top {w.pieces[0].top:0.0} m, wall {w.pieces[0].lowestWall:0.0} m");
        Assert.That(w.TopReached, Is.False);
        Assert.That(w.pieces[0].bySea, Is.False);
        Assert.That(w.pieces[0].lowestWall, Is.GreaterThan(6f));
        Assert.That(w.ends[(int)WalkerReach.End.CliffRim], Is.GreaterThan(w.WalksTaken / 2));
    }

    [Test]
    public void AKnollBesideTheHillStopsSomeWalks()
    {
        var w = WalkerReach.Of(p => Mathf.Max(30f * (1f - p.magnitude / 50f), 12f * (1f - (p - new Vector2(30f, 30f)).magnitude / 15f)), 60f, West, 3);
        Assert.That(w.TopReached);
        Assert.That(w.ends[(int)WalkerReach.End.LowerTop], Is.GreaterThan(0));
        Assert.That(w.ends[(int)WalkerReach.End.Summit], Is.GreaterThan(0));
    }

    [Test]
    public void AnIsletAcrossWaterIsWalledBySea()
    {
        var w = WalkerReach.Of(p => Mathf.Max(10f - (p - new Vector2(-30f, 0f)).magnitude * 0.5f, 5f - (p - new Vector2(30f, 0f)).magnitude * 0.5f), 60f, new List<Vector2> { new Vector2(-48f, 0f) }, 4);
        Assert.That(w.pieces.Count, Is.EqualTo(1));
        Assert.That(w.pieces[0].bySea);
    }

    [Test]
    public void TheScrambleIsTheSailors()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        string Sailor(DirectoryInfo at) => Path.Combine(at.FullName, "unity", "Assets", "Boat", "Scripts", "Play", "Sailor.cs");
        while (d != null && !File.Exists(Sailor(d))) d = d.Parent;
        Assert.That(d, Is.Not.Null);
        var m = Regex.Match(File.ReadAllText(Sailor(d)), @"public float scramble = ([\d.]+)f;");
        Assert.That(m.Success, "Sailor.cs names its scramble");
        Assert.That(float.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture), Is.EqualTo(WalkerReach.Scramble));
    }

    [Test, Category("Long")]
    public void TheMadeIslandsOfFiftySeeds()
    {
        string maps = Environment.GetEnvironmentVariable("WALKER_REACH_MAPS");
        var rows = new List<(int seed, IslandShape shape, WalkerReach w, int landings)>();
        var all = Enumerable.Range(1, 50).AsParallel().AsOrdered().Select(seed =>
        {
            var shape = IslandMaker.For(seed, 1, 0);
            IslandMaker.Settle(shape, SiteGrant.Own);
            var landings = IslandCheck.Landings(shape);
            var w = WalkerReach.Of(shape.Height, shape.recipe.OwnLandReach + 10f, landings.Select(l => l.shore).ToList(), shape.recipe.seed);
            return (seed, shape, w, landings.Count);
        }).ToList();
        var o = TestContext.Out;
        o?.WriteLine("| seed | island | landings | land m2 | reached | top m | top reached | uphill walks: summit / lower top (of them a knoll standing 2 m) / cliff rim | lower tops' median height, share of the top | largest unreached pieces: m2, top m, walled by |");
        o?.WriteLine("|---|---|---|---|---|---|---|---|---|");
        int topOk = 0, whole = 0, allSummit = 0;
        float shares = 0f;
        int sumKnolls = 0, mostlySummit = 0, sumWalks = 0, sumSummit = 0, sumLower = 0, sumRim = 0, stuckSeeds = 0;
        foreach (var (seed, shape, w, landings) in all)
        {
            var r = shape.recipe;
            string Piece(WalkerReach.Piece p) => $"{p.cells * WalkerReach.Grid * WalkerReach.Grid:0}, {p.top:0}, {(p.bySea ? "the sea" : $"a wall {p.lowestWall:0.0} m at its lowest")}";
            var big = w.pieces.Where(p => p.cells >= 25).Take(3).Select(Piece).ToList();
            o?.WriteLine($"| {seed} | {r.biome.id} {r.form} r {r.radius:0} peak {r.peak:0} cliffs {r.cliffs:0.00} | {landings} | {w.land:0} | {w.Share * 100f:0.0}% | {w.TopHeight:0} | {(w.TopReached ? "yes" : "no")} | {w.ends[0]} / {w.ends[1]} ({w.knolls}) / {w.ends[2]} | {Median(w.lowerTops, w.TopHeight)} | {(big.Count == 0 ? "-" : string.Join("; ", big))} |");
            if (w.TopReached) topOk++;
            if (w.Share > 0.99f) whole++;
            if (w.ends[1] == 0 && w.ends[2] == 0) allSummit++;
            if (w.ends[1] > 0) stuckSeeds++;
            shares += w.Share;
            sumWalks += w.WalksTaken;
            sumSummit += w.ends[0];
            sumLower += w.ends[1];
            sumKnolls += w.knolls;
            if (w.ends[0] * 2 > w.WalksTaken) mostlySummit++;
            sumRim += w.ends[2];
            if (maps != null) Map(Path.Combine(maps, $"seed{seed}.bin"), w);
        }
        o?.WriteLine($"WALKER REACH 50 seeds: mean {shares / all.Count * 100f:0.0}% of the land reached, {whole} with over 99%, top reached on {topOk}; uphill walks {sumWalks}: summit {sumSummit} ({100f * sumSummit / sumWalks:0}%), lower top {sumLower} ({100f * sumLower / sumWalks:0}%; {sumKnolls} on a knoll standing {WalkerReach.KnollRise:0} m over {WalkerReach.KnollRing:0} m round), cliff rim {sumRim} ({100f * sumRim / sumWalks:0}%); {stuckSeeds} seeds with a walk stuck on a lower top, {allSummit} with every walk at the summit, {mostlySummit} with over half");
        Assert.That(all.All(x => x.w.WalksTaken > 0));
    }

    static string Median(List<float> tops, float top)
    {
        if (tops.Count == 0) return "-";
        var s = tops.OrderBy(x => x).ToList();
        float m = s[s.Count / 2];
        return $"{m:0} m, {m / top * 100f:0}%";
    }

    static void Map(string file, WalkerReach w)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(file));
        using var b = new BinaryWriter(File.Create(file));
        b.Write(w.width);
        b.Write(WalkerReach.Grid);
        b.Write(w.topCell);
        foreach (var v in w.h) b.Write(v);
        b.Write(w.state);
    }
}
