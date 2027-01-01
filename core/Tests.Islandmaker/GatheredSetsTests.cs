using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// A city's small tiles gathered from far off (691): only where none of a set is near one of its lines, not in and out at one place, and the joined meshes the very triangles of the tiles, a look once.
public class GatheredSetsTests
{
    static KitMesh.Skin Skin(string look, int k, bool placed)
    {
        var s = new KitMesh.Skin(look);
        for (int c = 0; c < 4; c++)
        {
            s.vertices.Add(new Vector3(k * 10f + (c & 1), c >> 1, k));
            s.normals.Add(Vector3.back);
        }
        s.triangles.AddRange(new[] { 0, 2, 1, 1, 2, 3 });
        return s;
    }

    static List<PackedMesh> Tile(int k)
    {
        var mesh = new KitMesh();
        mesh.skins.Add(Skin(CityLooks.Stone, k, false));
        mesh.skins.Add(Skin(CityLooks.DarkWood, k, false));
        if (k % 2 == 0) mesh.skins.Add(Skin(CityLooks.Linen, k, false));
        return KitPacked.Meshes("tile", KitPacked.Homely(mesh.skins));
    }

    static string PaintOf(KitPaintAsk a) => $"{a.by} {a.look} {a.grain?.name} {a.key.paint}";

    static List<string> Triangles(IEnumerable<PackedMesh> meshes) => meshes.SelectMany(m => m.parts.SelectMany(p => Enumerable.Range(0, p.count / 3).Select(t => PaintOf(p.paint) + " " + m.layers + " " + string.Join(" ", Enumerable.Range(p.from + t * 3, 3).Select(i => m.few != null ? m.few[i] : m.many[i]).Select(c => m.placed != null ? $"{m.placed[c].at} {m.placed[c].normal} {m.placed[c].uv}" : $"{m.plain[c].at} {m.plain[c].normal}"))))).OrderBy(s => s, StringComparer.Ordinal).ToList();

    [Test]
    public void JoinedTilesAreTheirVeryTrianglesAndALookOnce()
    {
        var tiles = Enumerable.Range(0, 4).SelectMany(Tile).ToList();
        var joined = GatheredSets.Joined(tiles);
        Assert.That(Triangles(joined), Is.EqualTo(Triangles(tiles)));
        Assert.That(joined.SelectMany(m => m.parts.Select(p => (m.layers, m.placed != null, PaintOf(p.paint)))), Is.Unique);
        Assert.That(joined.Sum(m => m.parts.Length), Is.LessThan(tiles.Sum(m => m.parts.Length) / 2));
        foreach (var m in joined)
        {
            int at = 0;
            foreach (var p in m.parts)
            {
                Assert.That(p.from, Is.EqualTo(at));
                at += p.count;
            }
            Assert.That(tiles.All(t => Vector3.Min(t.least, m.least) == m.least || t.placed != null != (m.placed != null)));
        }
    }

    [Test]
    public void ASetIsGatheredOnlyWhereNoneOfItChanges()
    {
        var sets = new GatheredSets();
        var set = sets.OfWalls(new Vector3(8f, 0f, 8f));
        for (int k = 0; k < 4; k++) set.middles.Add(new Vector3(8f + k * 16f, 0f, 8f));
        Assert.That(sets.OfWalls(new Vector3(56f, 0f, 8f)), Is.SameAs(set));
        Assert.That(sets.OfWalls(new Vector3(70f, 0f, 8f)), Is.Not.SameAs(set));
        for (float x = 0f; x < 4000f; x += 1f)
        {
            var eye = new Vector3(-x, 2f, 8f);
            set.gathered = GatheredSets.Gathers(set, eye);
            if (!set.gathered) continue;
            foreach (var m in set.middles) Assert.That((m - eye).magnitude, Is.InRange(EarthworksLaid.PaintedTo + GatheredSets.Again - 0.01f, StandIns.CityBlockTo - GatheredSets.Again + 0.01f));
        }
        Assert.That(GatheredSets.Gathers(set, new Vector3(-400f, 2f, 8f)));
    }

    [Test]
    public void ItDoesNotGoInAndOutAtOnePlace()
    {
        var set = new GatheredSets.Set(100f, 600f);
        set.middles.Add(Vector3.zero);
        set.middles.Add(new Vector3(0f, 0f, 1f));
        int turns = 0;
        for (int k = 0; k < 400; k++)
        {
            bool was = set.gathered;
            set.gathered = GatheredSets.Gathers(set, new Vector3(140f + 5f * Mathf.Sin(k), 0f, 0f));
            if (was != set.gathered) turns++;
        }
        Assert.That(turns, Is.EqualTo(1));
    }

    [Test]
    public void ASetIsJoinedOnlyWhereItSavesDrawsForWhatItHolds()
    {
        GatheredSets.Set Of(int tiles)
        {
            var set = new GatheredSets.Set(100f, 600f);
            for (int k = 0; k < tiles; k++)
            {
                set.middles.Add(Vector3.right * k);
                set.packed.AddRange(Tile(k));
            }
            return set;
        }
        Assert.That(GatheredSets.Pays(Of(1)), Is.False);
        Assert.That(GatheredSets.Pays(Of(4)));
        var heavy = Of(2);
        heavy.packed[0].many = new int[1000000];
        heavy.packed[0].few = null;
        Assert.That(GatheredSets.Pays(heavy), Is.False);
    }

    [Test]
    public void OneTileAloneStaysAsItIs()
    {
        var set = new GatheredSets.Set(100f, 600f);
        set.middles.Add(Vector3.zero);
        Assert.That(GatheredSets.Gathers(set, new Vector3(300f, 0f, 0f)), Is.False);
    }
}
