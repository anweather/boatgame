// The tundra ground (C143's biome test grounds): a low plain with barely any relief but rough underfoot, cracked into uneven ice-wedge polygons; thaw ponds of differing sizes each at its own level and no water standing over its shore; a pingo in its drained basin; a braided stream whose channels split and join and fall downstream; late snow in the lee; a near-flat gravel terrace by the stream for the quarter; its scatter where the ground puts it; past its edges the ground goes on.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class TundraGroundTests
{
    static readonly TundraGroundScatter scatter = TundraGroundScatter.Make();

    static bool OnThePlain(float x, float z, TundraPlace p) =>
        p.zone == TundraZone.Tundra && p.pingo == 0f && !(p.water > p.ground) && p.basin < 0.05f && p.shore == 0f && p.bead == 0f && TundraGround.OldPingoRise(x, z) == 0f;

    [Test]
    public void ThePlainIsLowAndNearlyLevelButRoughUnderfoot()
    {
        float low = float.MaxValue, high = float.MinValue;
        int points = 0, troughs = 0;
        float squares = 0f;
        for (float x = 2f; x < TundraGround.Size; x += 4f)
            for (float z = 2f; z < TundraGround.Size; z += 4f)
            {
                var p = TundraGround.Place(x, z);
                if (!OnThePlain(x, z, p)) continue;
                float regional = TundraGround.Regional(x, z);
                low = Mathf.Min(low, regional);
                high = Mathf.Max(high, regional);
                float near = p.ground - regional;
                squares += near * near;
                points++;
                if (p.trough > 0.3f) troughs++;
            }
        float rough = Mathf.Sqrt(squares / points);
        TestContext.Out?.WriteLine($"plain: {points} points, its broad heights {low:0.00} to {high:0.00} m, the near ground's spread {rough:0.00} m, in a trough {100f * troughs / points:0}%");
        Assert.Greater(points, 4000);
        Assert.Less(high - low, 3.5f, "barely any relief over 400 m");
        Assert.Greater(rough, 0.1f, "rough underfoot: troughs, rims, hummocks");
        Assert.Less(rough, 0.45f, "but never more than a person steps over");
        Assert.Greater(troughs, points / 8, "the ice wedges' troughs");
    }

    [Test]
    public void IceWedgePolygonsAreUnevenAndNoGrid()
    {
        var gaps = new List<float>();
        for (float z = 10f; z < TundraGround.Size; z += 37f)
        {
            float last = -1f;
            bool inTrough = false;
            for (float x = 0f; x < TundraGround.Size; x += 0.5f)
            {
                var p = TundraGround.Place(x, z);
                if (p.zone != TundraZone.Tundra || p.pingo > 0f) { last = -1f; inTrough = false; continue; }
                bool now = p.inner < 0.6f;
                if (now && !inTrough)
                {
                    if (last >= 0f) gaps.Add(x - last);
                    last = x;
                }
                inTrough = now;
            }
        }
        float sum = 0f, squares = 0f;
        foreach (float g in gaps) { sum += g; squares += g * g; }
        float mean = sum / gaps.Count, spread = Mathf.Sqrt(squares / gaps.Count - mean * mean);
        TestContext.Out?.WriteLine($"{gaps.Count} troughs crossed, {mean:0.0} m apart on average, spread {spread:0.0} m");
        Assert.Greater(gaps.Count, 200);
        Assert.That(mean, Is.InRange(5f, 25f), "polygons of 5 to 25 m, as the ice wedges crack them");
        Assert.Greater(spread / mean, 0.35f, "uneven, never a grid");
    }

    [Test]
    public void ThawPondsOfDifferingSizesEachHoldTheirOwnLevelAndNoWaterStandsOverItsShore()
    {
        const int n = 400;
        var level = new float[n * n];
        var ground = new float[n * n];
        var still = new bool[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                var p = TundraGround.Place(i + 0.5f, j + 0.5f);
                ground[j * n + i] = p.ground;
                level[j * n + i] = p.water;
                still[j * n + i] = p.water > p.ground && p.zone == TundraZone.Tundra;
            }
        int walls = 0;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i;
                if (!(level[k] > ground[k])) continue;
                foreach (int m in new[] { k - 1, k + 1, k - n, k + n })
                {
                    if (m < 0 || m >= n * n || (m % n == 0 && k % n == n - 1) || (k % n == 0 && m % n == n - 1)) continue;
                    bool wet = level[m] > ground[m];
                    if (!wet && ground[m] < level[k] - 0.1f) walls++;
                }
            }
        var seen = new bool[n * n];
        var areas = new List<int>();
        var levels = new List<float>();
        for (int k = 0; k < n * n; k++)
        {
            if (!still[k] || seen[k]) continue;
            int area = 0;
            var todo = new Stack<int>();
            todo.Push(k);
            seen[k] = true;
            while (todo.Count > 0)
            {
                int c = todo.Pop();
                area++;
                int ci = c % n, cj = c / n;
                foreach (var (di, dj) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                {
                    int ii = ci + di, jj = cj + dj;
                    if (ii < 0 || jj < 0 || ii >= n || jj >= n) continue;
                    int m = jj * n + ii;
                    if (still[m] && !seen[m]) { seen[m] = true; todo.Push(m); }
                }
            }
            if (area >= 60) { areas.Add(area); levels.Add(level[k]); }
        }
        areas.Sort();
        TestContext.Out?.WriteLine($"{areas.Count} ponds of 60 m2 or more: {string.Join(", ", areas)} m2; {walls} edges where water stands over a dry neighbour");
        Assert.GreaterOrEqual(areas.Count, 8, "thaw ponds, many");
        Assert.Greater(areas[areas.Count - 1], areas[0] * 30, "of differing sizes");
        Assert.AreEqual(0, walls, "no water stands higher than the ground at its shore");
        var distinct = new HashSet<int>();
        foreach (float l in levels) distinct.Add(Mathf.RoundToInt(l * 50f));
        Assert.Greater(distinct.Count, levels.Count / 2, "each pond at its own level");
    }

    [Test]
    public void APingoRisesFromItsDrainedBasinAndCanBeClimbed()
    {
        var at = TundraGround.Pingo.at;
        float top = 0f, steepest = 0f;
        for (float x = at.x - 45f; x <= at.x + 45f; x += 1f)
            for (float z = at.y - 45f; z <= at.y + 45f; z += 1f)
            {
                top = Mathf.Max(top, TundraGround.Ground(x, z));
                float r = Vector2.Distance(new Vector2(x, z), at) / TundraGround.Pingo.reach;
                if (r > 0.45f && r < 1f) steepest = Mathf.Max(steepest, TundraGround.Slope(x, z));
            }
        var basinAt = TundraGround.Basin.at;
        float basin = TundraGround.Regional(basinAt.x, basinAt.y);
        float plain = TundraGround.Regional(basinAt.x + 150f, basinAt.y + 40f);
        TestContext.Out?.WriteLine($"pingo top {top:0.0} m, its basin's floor {basin:0.0} m, the plain beyond {plain:0.0} m, its flank's steepest {steepest:0.00}");
        Assert.Greater(top - basin, 9f, "a pingo, the only hill");
        Assert.Less(basin, plain - 0.4f, "standing in a drained thaw basin");
        Assert.Less(steepest, 1f, "climbed on foot");
        Assert.Greater(steepest, 0.35f, "steeper than anything else on the plain");
    }

    [Test]
    public void TheStreamIsBraidedItsChannelsSplitAndJoinAndItFallsDownstream()
    {
        var counts = new List<int>();
        float sFrom = TundraGround.SAt(new Vector2(5f, 96f)), sTo = TundraGround.SAt(new Vector2(395f, 262f));
        for (float s = sFrom; s < sTo; s += 5f)
        {
            int channels = 0;
            bool wet = false;
            float half = TundraGround.HalfAt(s);
            for (float u = -half; u <= half; u += 0.5f)
            {
                var point = TundraGround.StreamPoint(s, u);
                var p = TundraGround.Place(point.x, point.y);
                bool now = p.water > p.ground;
                if (now && !wet) channels++;
                wet = now;
            }
            counts.Add(channels);
        }
        int braided = 0, changes = 0;
        for (int k = 0; k < counts.Count; k++)
        {
            if (counts[k] >= 2) braided++;
            if (k > 0 && counts[k] != counts[k - 1]) changes++;
        }
        TestContext.Out?.WriteLine($"{counts.Count} sections: {string.Join("", counts)}; {braided} with two channels or more, {changes} splits and joins");
        Assert.Greater(braided, counts.Count / 2, "braided along most of it");
        Assert.Greater(changes, 10, "its channels split and join");
        Assert.Greater(TundraGround.Floor(sTo), TundraGround.Floor(sFrom) + 0.5f, "it falls toward the south-west");
    }

    [Test]
    public void LateSnowLiesInTheLeeAndOnlyThere()
    {
        int points = 0, snowy = 0, lee = 0, windward = 0, leeSnow = 0, windwardSnow = 0;
        for (float x = 1f; x < TundraGround.Size; x += 2f)
            for (float z = 1f; z < TundraGround.Size; z += 2f)
            {
                points++;
                float g = TundraGround.Ground(x, z);
                float fall = TundraGround.Ground(x + TundraGround.WindTo.x, z + TundraGround.WindTo.y) - TundraGround.Ground(x - TundraGround.WindTo.x, z - TundraGround.WindTo.y);
                float snow = TundraGround.SnowOn(x, z);
                if (snow > 0.05f) snowy++;
                if (fall < -0.3f) { lee++; if (snow > 0.05f) leeSnow++; }
                if (fall > 0.3f) { windward++; if (snow > 0.05f) windwardSnow++; }
            }
        float share = (float)snowy / points, onLee = (float)leeSnow / Mathf.Max(1, lee), onWindward = (float)windwardSnow / Mathf.Max(1, windward);
        TestContext.Out?.WriteLine($"snow on {100f * share:0.0}% of the ground; on lee slopes {100f * onLee:0.0}%, on windward slopes {100f * onWindward:0.0}%");
        Assert.That(share, Is.InRange(0.003f, 0.06f), "late snow: patches, not a cover");
        Assert.Greater(onLee, onWindward * 3f, "it lies in the lee");
    }

    [Test]
    public void TheQuartersSiteIsANearFlatGravelTerraceByTheStream()
    {
        var site = TundraGround.Site;
        float low = float.MaxValue, high = float.MinValue, steepest = 0f, nearestWater = float.MaxValue;
        for (float dx = -TundraGround.SiteHalf; dx <= TundraGround.SiteHalf; dx += 1f)
            for (float dz = -TundraGround.SiteHalf; dz <= TundraGround.SiteHalf; dz += 1f)
            {
                if (dx * dx + dz * dz > TundraGround.SiteHalf * TundraGround.SiteHalf) continue;
                float x = site.x + dx, z = site.y + dz;
                var p = TundraGround.Place(x, z);
                Assert.AreEqual(TundraZone.Terrace, p.zone, $"{x}, {z} on the terrace");
                Assert.False(p.water > p.ground, $"{x}, {z} dry");
                float h = TundraGround.Height(x, z);
                low = Mathf.Min(low, h);
                high = Mathf.Max(high, h);
                float dhx = TundraGround.Height(x + 1f, z) - TundraGround.Height(x - 1f, z), dhz = TundraGround.Height(x, z + 1f) - TundraGround.Height(x, z - 1f);
                steepest = Mathf.Max(steepest, Mathf.Sqrt(dhx * dhx + dhz * dhz) / 2f);
            }
        for (float a = 0f; a < 360f; a += 5f)
            for (float r = TundraGround.SiteHalf; r < 80f; r += 1f)
            {
                var q = site + new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad)) * r;
                var p = TundraGround.Place(q.x, q.y);
                if (p.water > p.ground && p.zone == TundraZone.Floor) { nearestWater = Mathf.Min(nearestWater, r); break; }
            }
        TestContext.Out?.WriteLine($"the site {2f * TundraGround.SiteHalf} m across: heights {low:0.00} to {high:0.00} m, steepest {steepest:0.000}, the stream's water {nearestWater:0} m off its middle");
        Assert.GreaterOrEqual(2f * TundraGround.SiteHalf, TundraGround.SiteWanted);
        Assert.Less(high - low, 0.6f, "near flat");
        Assert.Less(steepest, 0.1f, "no slope a house would need levelling for");
        Assert.Less(nearestWater, 45f, "by the stream");
        var cover = TundraGround.Cover(site.x, site.y);
        Assert.True(cover == TundraCover.Lichen || cover == TundraCover.Shingle, $"gravel under lichen, not {cover}");
    }

    [Test]
    public void PastItsEdgesTheGroundGoesOnUnbroken()
    {
        float most = 0f;
        foreach (float z in new[] { -60f, 100f, 300f, 460f })
        {
            float last = TundraGround.Height(-80f, z);
            for (float x = -79.5f; x <= 480f; x += 0.5f)
            {
                float h = TundraGround.Height(x, z);
                Assert.False(float.IsNaN(h) || float.IsInfinity(h), $"{x}, {z}");
                most = Mathf.Max(most, Mathf.Abs(h - last));
                last = h;
            }
        }
        TestContext.Out?.WriteLine($"the largest step in half a metre: {most:0.00} m");
        Assert.Less(most, 0.8f, "no cliff or seam anywhere, the map's edges too");
    }

    [Test]
    public void StonesAndPlantsLieWhereTheGroundPutsThemAndTheSameEveryTime()
    {
        int willowsNear = 0, willowsFar = 0, tussocks = 0, sedges = 0;
        for (int k = 0; k < scatter.stones.Count; k += 7)
        {
            var s = scatter.stones[k];
            var p = TundraGround.Place(s.at.x, s.at.z);
            Assert.False(p.water > p.ground + 0.05f, $"stone at {s.at} in the water");
        }
        foreach (var t in scatter.plants)
        {
            var p = TundraGround.Place(t.at.x, t.at.z);
            Assert.False(p.water > p.ground, $"plant at {t.at} in the water");
            Assert.Less(t.high, 1.5f, "nothing as tall as a person: no trees");
            if (t.kind == TundraPlantKind.Willow)
            {
                if (Mathf.Abs(p.u) < p.edge + 25f) willowsNear++;
                else willowsFar++;
            }
            if (t.kind == TundraPlantKind.Tussock) tussocks++;
            if (t.kind == TundraPlantKind.Sedge || t.kind == TundraPlantKind.Cotton) sedges++;
        }
        var sizes = new List<float>();
        foreach (var s in scatter.stones) sizes.Add(s.size);
        sizes.Sort();
        TestContext.Out?.WriteLine($"{scatter.stones.Count} stones, {scatter.plants.Count} plants: {tussocks} tussocks, {sedges} sedges and cottongrass, willows {willowsNear} by the stream and {willowsFar} away; stones' middle {sizes[sizes.Count / 2]:0.00} m, 99th {sizes[sizes.Count * 99 / 100]:0.00} m");
        Assert.Greater(sizes[sizes.Count * 99 / 100], sizes[sizes.Count / 2] * 3f, "many small stones, few large");
        Assert.Greater(sizes[sizes.Count - 1], 0.8f, "a few boulders the ice left");
        Assert.Greater(willowsNear, willowsFar * 2, "dwarf willow along the stream");
        Assert.Greater(tussocks, 5000);
        Assert.Greater(sedges, 2000);
        var again = TundraGroundScatter.Make();
        Assert.AreEqual(scatter.stones.Count, again.stones.Count);
        Assert.AreEqual(scatter.plants[1000].at, again.plants[1000].at, "fixed, no seed");
    }
}
