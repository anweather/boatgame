using System.IO;
using NUnit.Framework;
using UnityEngine;

// How far the fires near the eye have burnt down (EmberBook, #647): the nearest are handed on, a place that says no more is forgotten, and a room's banked fire still shows its coals.
public class EmberBookTests
{
    [Test]
    public void TheNearestFiresAreHandedOn()
    {
        var book = new EmberBook();
        book.Begin("village", 1.0);
        for (int i = 0; i < 30; i++) book.Say("village", new Vector3(i * 10f, 0f, 0f), i / 30f);
        Assert.AreEqual(EmberBook.Most, book.Nearest(new Vector3(290f, 0f, 0f), 1.0));
        for (int i = 0; i < EmberBook.Most; i++) Assert.AreEqual(290f - 10f * i, book.fires[i].x, 1e-3f);
    }

    [Test]
    public void WhatIsSaidAnewTakesThePlaceOfWhatWasSaid()
    {
        var book = new EmberBook();
        for (int t = 0; t < 5; t++)
        {
            book.Begin("supper", t);
            book.Say("supper", Vector3.zero, 1f - 0.2f * t);
        }
        Assert.AreEqual(1, book.Nearest(Vector3.zero, 4.0));
        Assert.AreEqual(0.2f, book.fires[0].w, 1e-4f);
    }

    [Test]
    public void APlaceThatHasGoneIsForgotten()
    {
        var book = new EmberBook();
        book.Begin("supper", 10.0);
        book.Say("supper", Vector3.zero, 0.5f);
        Assert.AreEqual(1, book.Nearest(Vector3.zero, 10.0 + EmberBook.Lasts));
        Assert.AreEqual(0, book.Nearest(Vector3.zero, 10.1 + EmberBook.Lasts));
        book.Begin("supper", 50.0);
        book.Say("supper", Vector3.zero, 0.5f);
        Assert.AreEqual(0, book.Nearest(Vector3.zero, 20.0), "the clock went back");
    }

    [Test]
    public void ABankedFireShowsItsCoalsAndAColdHearthIsNotTold()
    {
        var book = new EmberBook();
        book.Rooms("city", 0.0, new[] { new Vector4(0f, 0f, 0f, 2.4f), new Vector4(9f, 0f, 0f, 0.25f), Vector4.zero, new Vector4(5f, 0f, 0f, 1f) }, 3, 2.4f);
        Assert.AreEqual(2, book.Nearest(Vector3.zero, 0.0));
        Assert.AreEqual(1f, book.fires[0].w, 1e-4f);
        Assert.That(book.fires[1].w, Is.InRange(0.25f, 0.4f));
    }

    [Test]
    public void TheShaderHasTheBooksNumbers()
    {
        var at = new DirectoryInfo(System.AppContext.BaseDirectory);
        while (at != null && !Directory.Exists(Path.Combine(at.FullName, "unity", "Assets"))) at = at.Parent;
        string shader = File.ReadAllText(Path.Combine(at.FullName, "unity/Assets/Boat/Scripts/Materials/Shaders/KitEmbers.hlsl"));
        StringAssert.Contains($"#define KIT_EMBER_FIRES {EmberBook.Most}\n", shader);
        StringAssert.Contains(System.FormattableString.Invariant($"KitEmberWide = {EmberBook.Wide:0.0};"), shader);
    }
}
