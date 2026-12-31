using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

// No way into the rock from outside (#1661): rays sent at an island's broken cliffs as they are drawn at one fineness must meet a face before they are in the stone (a sliver turned over may lie on it here and there, never a way in), and a fresh scar's hollow has no pit behind the floor its blocks left, where several blocks' corners meet. In a cliff built in layers (StoneLayers) one ray in four thousand may graze the lip of a level ledge and be met by its top from beneath.
public sealed class NoWayIntoTheRockTests
{
    const float Off = 26f, DeepestHollow = 20f;

    static IEnumerable<string> Isles() => new[] { "1:home", "1:536674352", "1:537067520", "1:536674352" + Layered, "5:537067520" + Layered, "8:536674308" + Layered, "4:537722960" + Layered, "5:537067520" + InMasses, "8:536674308" + InMasses, "9:536674320" + InMasses, "4:537722960" + InMasses };

    const string Layered = " in layers", InMasses = " in masses";

    static readonly Dictionary<string, BrokenCliffs> made = new();

    static BrokenCliffs Cliffs(string which)
    {
        lock (made)
        {
            if (made.TryGetValue(which, out var known)) return known;
            var isle = new BrokenCliffsIsle(which.Replace(Layered, "").Replace(InMasses, ""));
            return made[which] = new BrokenCliffs(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, WallSets.Of(CliffHeadland.Folder, isle.Rock), isle.kept, default, which.EndsWith(InMasses) ? CliffsKept.PageOf(isle.biome.id).WithoutColumns : which.EndsWith(Layered) ? CliffsKept.PageOf(isle.biome.id) : null);
        }
    }

    [TestCaseSource(nameof(Isles))]
    public void NoPitBehindTheFloorOfAFreshScar(string which)
    {
        var of = Cliffs(which);
        int asked = 0;
        var pits = new List<string>();
        foreach (var scar in of.scars.all)
        {
            var side = new Vector3(-scar.outward.z, 0f, scar.outward.x);
            var seen = new BrokenCliffs.Seen();
            for (float u = -0.45f * scar.tall; u < 0.45f * scar.tall; u += 0.4f)
                for (float a = -0.45f * scar.wide; a < 0.45f * scar.wide; a += 0.4f)
                {
                    bool floor = false;
                    for (float into = -8f; into < 16f; into += 0.25f)
                    {
                        var p = scar.middle + side * a + Vector3.up * u - scar.outward * into;
                        var here = of.At(p, seen, out var place);
                        if (here == RockSide.Air && floor && (place.piece != null || place.layered) && place.bite == 0 && place.drum.high == 0 && scar.Bite(Mathf.FloorToInt(p.x * 256f + 0.5f), Mathf.FloorToInt(p.y * 256f + 0.5f), Mathf.FloorToInt(p.z * 256f + 0.5f), out _) > 0) pits.Add($"{p}");
                        floor |= here != RockSide.Air && place.block > 0;
                    }
                    asked++;
                }
        }
        TestContext.Out.WriteLine($"{which}: {of.scars.all.Count} fresh scars, {asked} ways in asked, {pits.Count} places of air behind the floor");
        Assert.That(asked, Is.GreaterThan(1000));
        Assert.That(pits, Is.Empty);
    }

    [TestCase(CliffKey.Near, "1:home")]
    [TestCase(CliffKey.Finest, "1:home")]
    [TestCase(CliffKey.Near, "1:536674352" + Layered)]
    [TestCase(CliffKey.Finest, "1:536674352" + Layered)]
    [TestCase(CliffKey.Finest, "5:537067520" + Layered)]
    [TestCase(CliffKey.Near, "5:537067520" + InMasses)]
    [TestCase(CliffKey.Finest, "9:536674320" + InMasses)]
    public void ARayFromOutsideNeverReachesTheInside(int level, string which)
    {
        var of = Cliffs(which);
        var open = new CliffOpen(of);
        int asked = 0, met = 0, turned = 0;
        var wrong = new List<string>();
        foreach (var scar in of.scars.all)
        {
            var faces = Faces(of, open, scar.middle - scar.outward * (0.5f * DeepestHollow), level);
            var side = new Vector3(-scar.outward.z, 0f, scar.outward.x);
            var ways = new[] { -scar.outward, (-scar.outward + side * 0.5f).normalized, (-scar.outward - side * 0.5f).normalized, (-scar.outward + Vector3.up * 0.6f).normalized };
            if (which.EndsWith(Layered)) ways = ways[..^1];
            var said = new string[ways.Length * 40 * 40];
            var hits = new bool[said.Length];
            Parallel.For(0, said.Length, k =>
            {
                var way = ways[k / 1600];
                var to = scar.middle + side * ((k % 40 - 19.5f) * 0.47f) + Vector3.up * ((k / 40 % 40 - 19.5f) * 0.47f);
                if (of.At(to - way * Off, new BrokenCliffs.Seen(), out _) != RockSide.Air) return;
                hits[k] = First(faces, to - way * Off, way, out float least, out bool back);
                if (!back || !hits[k]) return;
                Interlocked.Increment(ref turned);
                if (of.At(to + way * (least - Off - Skin), new BrokenCliffs.Seen(), out _) != RockSide.Air) said[k] = $"{to} along {way}, {least - Off:0.0} m past it";
            });
            asked += said.Length;
            met += hits.Count(h => h);
            wrong.AddRange(said.Where(s => s != null));
        }
        TestContext.Out.WriteLine($"{CliffKey.CellOf(level)} m: {asked} rays, {met} met rock, {turned} met a sliver lying turned over on the rock, {wrong.Count} went inside: {string.Join("; ", wrong.Take(6))}");
        Assert.That(met, Is.GreaterThan(asked * 3 / 4));
        bool layered = which.EndsWith(Layered);
        Assert.That(wrong, Has.Count.LessThanOrEqualTo(layered ? met / GrazesOneIn : 0));
        Assert.That(turned, Is.LessThan(met / (layered ? 1000 : 2000)));
    }

    const float Skin = 0.6f;
    const int GrazesOneIn = 4000;

    static bool First(List<(Vector3 a, Vector3 b, Vector3 c)> faces, Vector3 from, Vector3 way, out float least, out bool back)
    {
        least = float.MaxValue;
        back = false;
        foreach (var (a, b, c) in faces)
        {
            if (!Meets(from, way, a, b, c, out float far, out bool behind) || far >= least) continue;
            least = far;
            back = behind;
        }
        return least < Off + DeepestHollow;
    }

    static List<(Vector3 a, Vector3 b, Vector3 c)> Faces(BrokenCliffs of, CliffOpen open, Vector3 round, int level)
    {
        const float Wide = 15f;
        float size = BrokenSkin.Size(CliffKey.CellOf(level));
        var keys = new List<CliffKey>();
        int Down(float v) => Mathf.FloorToInt(v / size);
        for (int z = Down(round.z - Wide); z <= Down(round.z + Wide); z++)
            for (int y = Down(round.y - Wide); y <= Down(round.y + Wide); y++)
                for (int x = Down(round.x - Wide); x <= Down(round.x + Wide); x++) keys.Add(new CliffKey(level, x, y, z));
        var pieces = new CliffPiece[keys.Count];
        Parallel.For(0, keys.Count, k => pieces[k] = CliffPiece.Made(of, open, keys[k]));
        var faces = new List<(Vector3, Vector3, Vector3)>();
        foreach (var part in pieces.SelectMany(p => new[] { p.rock, p.ground }))
            for (int t = 0; t < part.curtain; t += 3) faces.Add((part.corners[part.tris[t]].at, part.corners[part.tris[t + 1]].at, part.corners[part.tris[t + 2]].at));
        return faces;
    }

    static bool Meets(Vector3 from, Vector3 way, Vector3 a, Vector3 b, Vector3 c, out float far, out bool behind)
    {
        Vector3 u = b - a, v = c - a, n = Vector3.Cross(u, v), to = from - a, q = Vector3.Cross(to, way);
        float d = -Vector3.Dot(way, n);
        (far, behind) = (0f, d < 0f);
        if (Mathf.Abs(d) < 1e-6f) return false;
        far = Vector3.Dot(to, n) / d;
        float s = Vector3.Dot(v, q) / d, t = -Vector3.Dot(u, q) / d;
        return far > 0f && s >= 0f && t >= 0f && s + t <= 1f;
    }
}
