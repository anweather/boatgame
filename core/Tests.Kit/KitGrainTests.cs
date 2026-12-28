// The grain of the towns' plain looks (KitGrain, GrainPaint, #1709): laying it adds no triangle and moves no corner, a painting lies by the metre on it with no more than a little stretch, wood runs along its length and a flame from foot to tip, a look keeps the colour it was seen in near and far, every painting meets itself at its edges, a sheet stays low enough to be one picture, and what is dark behind a window stays inside its walls.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class KitGrainTests
{
    static KitMesh.Skin Boxed(string look, Vector3 size, float turn = 0f)
    {
        var r = new KitRecipe("plain", "a box", BuildingRole.PoorHouse, false, 4f, 4f, 7);
        r.Add(SolidShape.Box, look, new Vector3(1f, 1f, 1f), size, Quaternion.Euler(0f, turn, 0f));
        return KitMesh.Of(r).skins.Single(k => k.look == look);
    }

    static float Area(KitMesh.Skin k, int f) => 0.5f * Vector3.Cross(k.vertices[k.triangles[f + 1]] - k.vertices[k.triangles[f]], k.vertices[k.triangles[f + 2]] - k.vertices[k.triangles[f]]).magnitude;

    [Test]
    public void GrainAddsNoTriangleAndMovesNoCorner()
    {
        foreach (string look in KitGrain.Looks)
        {
            var was = Boxed(look, new Vector3(2f, 0.3f, 0.1f), 27f);
            var now = KitGrain.Laid(was);
            Assert.IsTrue(now.Painted, look);
            Assert.AreEqual(was.triangles.Count, now.triangles.Count);
            Assert.AreEqual(now.vertices.Count, now.uvs.Count);
            for (int i = 0; i < was.triangles.Count; i++)
            {
                Assert.AreEqual(was.vertices[was.triangles[i]], now.vertices[now.triangles[i]]);
                Assert.AreEqual(was.normals[was.triangles[i]], now.normals[now.triangles[i]]);
            }
        }
    }

    [Test]
    public void ItLiesByTheMetreHoweverAThingIsTurned()
    {
        foreach (string look in KitGrain.Looks.Where(l => KitGrain.StuffOf(l).way is not (GrainWay.Rising or GrainWay.Fitted)))
        {
            var stuff = KitGrain.StuffOf(look);
            var k = KitGrain.Laid(Boxed(look, new Vector3(1.2f, 0.4f, 0.7f), 27f));
            for (int f = 0; f < k.triangles.Count; f += 3)
            {
                Vector2 At(int c) => Vector2.Scale(k.uvs[k.triangles[f + c]], new Vector2(stuff.across, stuff.up));
                Vector2 ab = At(1) - At(0), ac = At(2) - At(0);
                Assert.AreEqual(1f, 0.5f * Mathf.Abs(ab.x * ac.y - ab.y * ac.x) / Area(k, f), 0.02f, look);
            }
        }
    }

    [Test]
    public void WhatIsFittedHasItsBlocksWholeOnEveryFace()
    {
        foreach (string look in KitGrain.Looks.Where(l => KitGrain.StuffOf(l).way == GrainWay.Fitted))
            foreach (var size in new[] { new Vector3(0.6f, 0.58f, 0.45f), new Vector3(0.7f, 9f, 0.9f), new Vector3(6f, 0.3f, 0.6f) })
            {
                var stuff = KitGrain.StuffOf(look);
                var k = KitGrain.Laid(Boxed(look, size, 0f));
                foreach (var uv in k.uvs)
                {
                    Assert.AreEqual(Mathf.Round(uv.x * stuff.columns), uv.x * stuff.columns, 1e-3f, $"{look} {size}");
                    Assert.AreEqual(Mathf.Round(uv.y * stuff.rows), uv.y * stuff.rows, 1e-3f, $"{look} {size}");
                }
            }
    }

    [Test]
    public void WoodRunsAlongAPlankAndAFlameFromItsFootToItsTip()
    {
        var plank = KitGrain.Laid(Boxed(CityLooks.OldPlank, new Vector3(0.2f, 3f, 0.05f)));
        float along = plank.uvs.Max(u => u.x) - plank.uvs.Min(u => u.x);
        Assert.Greater(along, 2.9f / GrainPaint.Timber.across);
        var flame = KitGrain.Laid(Boxed(CityLooks.Ember, new Vector3(0.1f, 0.4f, 0.1f)));
        foreach (int i in Enumerable.Range(0, flame.vertices.Count)) Assert.AreEqual(flame.vertices[i].y < 1f ? 0.02f : 0.98f, flame.uvs[i].y, 0.01f);
    }

    [Test]
    public void ALookKeepsTheColourItWasSeenIn()
    {
        foreach (string look in KitGrain.Looks)
        {
            Color said = KitPaintings.Seen(look), far = KitGrain.ColourOf(KitGrain.Plain(look));
            var sum = Vector3.zero;
            var pixels = KitGrain.Of(look).Pixels();
            foreach (var p in pixels) sum += new Vector3(p.linear.r, p.linear.g, p.linear.b);
            var mean = new Color(sum.x / pixels.Length, sum.y / pixels.Length, sum.z / pixels.Length, 1f).gamma;
            Assert.Less(Mathf.Abs(mean.r - said.r) + Mathf.Abs(mean.g - said.g) + Mathf.Abs(mean.b - said.b), 0.04f, look);
            Assert.Less(Mathf.Abs(far.r - said.r) + Mathf.Abs(far.g - said.g) + Mathf.Abs(far.b - said.b), 0.01f, look);
        }
    }

    [Test]
    public void EveryStuffMeetsItselfAtItsEdges()
    {
        foreach (var stuff in KitGrain.Looks.Select(KitGrain.StuffOf).Distinct())
        {
            float Off(Color a, Color b) => Mathf.Abs(a.g - b.g);
            float edge = 0f, within = 0f;
            for (int i = 0; i < stuff.height; i++)
            {
                float v = (i + 0.5f) / stuff.height, step = 1f / stuff.width;
                edge += Off(stuff.Tone(step * 0.5f, v), stuff.Tone(1f - step * 0.5f, v));
                within += Off(stuff.Tone(0.4f, v), stuff.Tone(0.4f + step, v));
            }
            Assert.Less(edge, 2.5f * within + 0.02f * stuff.height, stuff.name);
        }
    }

    [Test]
    public void ASheetOfManyStuffsStaysOnePicture()
    {
        var sheet = new KitSheet(KitGrain.Looks.Take(26));
        Assert.LessOrEqual(sheet.height, KitSheet.Tallest);
        Assert.Greater(sheet.bands.Count, 20);
    }

    [Test]
    public void WhatIsDarkBehindAWindowStaysInsideItsWalls()
    {
        var r = new KitRecipe("plain", "a house", BuildingRole.PoorHouse, false, 5f, 6f, 7);
        r.Add(SolidShape.Box, CityLooks.Stone, new Vector3(2.5f, 1.2f, 3f), new Vector3(5f, 2.4f, 6f), Quaternion.identity);
        var room = new KitStorey { lo = new Vector3(0.3f, 0f, 0.3f), hi = new Vector3(4.7f, 2.3f, 5.7f) };
        room.Open((new Vector3(0.1f, 1.4f, 3f), 2.4f));
        r.storeys.Add(room);
        var dark = new KitThin(r, false).At(new KitThinning(5.6f, 3f, false, true, 2f, 0.4f), new KitShapes()).shut.all.SelectMany(k => k.vertices).ToList();
        foreach (var v in dark) Assert.IsTrue(room.Holds(v, 0.03f), v.ToString());
    }
}
