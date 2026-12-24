// The grain of the kit's plain looks (PlainGrain, #1709): every corner of a grained skin gets a place on its drawing, nothing moves and no triangle is added but a round end's two, wood runs along what it is a post or beam of, a painted look and what glows have none, a drawing tiles and is no one flat colour, and a round post is lit round.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PlainGrainTests
{
    static KitMesh.Skin Skin(SolidShape shape, string look, Vector3 size, Quaternion turn)
    {
        var m = new KitMesh();
        m.Add(new KitSolid(shape, look, 0, new Vector3(5f, 2f, 3f), size, turn, 0), Vector3.zero, Quaternion.identity);
        return m.skins.Single();
    }

    [TestCase(CityLooks.Drift)]
    [TestCase(CityLooks.TreeBark)]
    [TestCase(CityLooks.Coral)]
    [TestCase(CityLooks.Linen)]
    [TestCase(CityLooks.Rope)]
    public void ABoxGetsAPlaceForEveryCornerAndKeepsItsShape(string look)
    {
        var plain = Skin(SolidShape.Box, look, new Vector3(0.2f, 2f, 0.3f), Quaternion.Euler(10f, 30f, 0f));
        var laid = PlainGrain.Laid(plain);
        Assert.AreEqual(plain.Triangles, laid.Triangles);
        Assert.AreEqual(laid.vertices.Count, laid.uvs.Count);
        CollectionAssert.AreEqual(plain.triangles.Select(t => plain.vertices[t]), laid.triangles.Select(t => laid.vertices[t]));
        Assert.Greater(laid.uvs.Max(u => u.x) - laid.uvs.Min(u => u.x), 0.05f);
    }

    [Test]
    public void AWoodenPostsGrainRunsUpIt()
    {
        var k = PlainGrain.Laid(Skin(SolidShape.Box, CityLooks.Drift, new Vector3(0.2f, 3f, 0.2f), Quaternion.identity));
        int seen = 0;
        for (int t = 0; t < k.triangles.Count; t += 3)
            for (int c = 0; c < 3; c++)
            {
                int a = k.triangles[t + c], b = k.triangles[t + (c + 1) % 3];
                var d = k.vertices[b] - k.vertices[a];
                if (Mathf.Abs(d.y) < 2.9f || Mathf.Abs(d.x) + Mathf.Abs(d.z) > 1e-4f) continue;
                Assert.AreEqual(1.5f, Mathf.Abs(k.uvs[b].y - k.uvs[a].y), 0.01f);
                seen++;
            }
        Assert.Greater(seen, 7);
    }

    [Test]
    public void ARoundEndHasItsRingsForTwoTrianglesMore()
    {
        var plain = Skin(SolidShape.Round, CityLooks.TreeBark, new Vector3(0.5f, 2f, 0.5f), Quaternion.Euler(90f, 0f, 0f));
        var laid = PlainGrain.Laid(plain);
        Assert.AreEqual(plain.Triangles + 4, laid.Triangles);
        for (int t = 0; t < laid.triangles.Count; t += 3)
        {
            Vector3 a = laid.vertices[laid.triangles[t]], b = laid.vertices[laid.triangles[t + 1]], c = laid.vertices[laid.triangles[t + 2]];
            Assert.Greater(Vector3.Dot(Vector3.Cross(b - a, c - a), (a + b + c) / 3f - new Vector3(5f, 2f, 3f)), 0f, "faces out");
        }
    }

    [Test]
    public void APaintedLookAndAFlameHaveNone()
    {
        foreach (var look in new[] { CityLooks.HomeFire, CityLooks.HomeFlameHigh, CityLooks.DriftBoards, CityLooks.Plait, CityLooks.Limewash, CityLooks.Glow }) Assert.IsNull(PlainGrain.Of(look), look);
        Assert.IsNotNull(PlainGrain.Of(CityLooks.Drift + KitMesh.Indoors), "wood is wood indoors");
    }

    [Test]
    public void EachDrawingIsAPictureAndTiles()
    {
        foreach (var p in CityLooks.Shared.Select(PlainGrain.Of).Where(p => p != null).Distinct())
        {
            var light = Enumerable.Range(0, 400).Select(i => p.At(0.37f * i, 0.61f * i).g).ToList();
            Assert.Greater(light.Max() - light.Min(), 0.12f, p.name);
            for (int i = 0; i < 8; i++)
            {
                Color over = p.At(0.9999f, i / 8f), under = p.At(0.0001f, i / 8f);
                Assert.AreEqual(over.g, under.g, 0.16f, $"{p.name} at {i}");
            }
        }
    }

    [Test]
    public void ARoundPostIsLitRound()
    {
        var k = Skin(SolidShape.Round, CityLooks.Drift, new Vector3(0.4f, 2f, 0.4f), Quaternion.identity);
        foreach (int v in Enumerable.Range(0, k.vertices.Count).Where(v => Mathf.Abs(k.normals[v].y) < 0.5f))
        {
            var from = k.vertices[v] - new Vector3(5f, 0f, 3f);
            Assert.Greater(Vector3.Dot(k.normals[v], new Vector3(from.x, 0f, from.z).normalized), 0.999f);
        }
    }
}
