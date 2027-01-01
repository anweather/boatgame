// An island's plants come into the picture a kind at a time (brief 638), a kind that has been drawn never waiting again; and an island's worth of plants that all change at once are gathered, looked through and boxed in under two thousandths of a second by .NET. A shape made ready by a worker has the box and the colours the card was given before.
using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class PlantsComeTests
{
    [Test]
    public void OneNewKindAPictureAndAllItsForms()
    {
        const int Kinds = 12, Forms = 3;
        var coming = new KindsComing();
        var known = new bool[Kinds];
        for (int picture = 1; picture <= Kinds; picture++)
        {
            coming.Begins(false);
            var drawn = new List<int>();
            for (int slot = 0; slot < Kinds * Forms; slot++)
                if (coming.May(slot % Kinds, known[slot % Kinds])) drawn.Add(slot);
            Assert.That(drawn.Count, Is.EqualTo(picture * Forms), "what was drawn before, and one more kind in every form");
            foreach (int slot in drawn) known[slot % Kinds] = true;
        }
        coming.Begins(true);
        for (int kind = 0; kind < Kinds; kind++) Assert.That(coming.May(kind, false), Is.True, "a picture that must be whole at once");
    }

    [Test]
    public void AllThePlantsOfAGreatIslandGoOverInUnderTwoThousandths()
    {
        const int Plants = 20000, Kinds = 12;
        const string Part = "plants going over";
        var kinds = new List<Matrix4x4>[Kinds];
        var into = new List<Matrix4x4>[Kinds];
        for (int k = 0; k < Kinds; k++) (kinds[k], into[k]) = (new List<Matrix4x4>(), new List<Matrix4x4>());
        var lots = new List<byte>[Kinds];
        for (int i = 0; i < Plants; i++) kinds[i % Kinds].Add(Matrix4x4.TRS(new Vector3(i % 173, 1f, i / 173), Quaternion.Euler(0f, i, 0f), Vector3.one));
        for (int k = 0; k < Kinds; k++) lots[k] = kinds[k].ConvertAll(p => (byte)TreeLevels.LotOf(p));
        Cost.CountThisThread();
        double Spent() => Cost.SpentSince(Array.Empty<long>(), name => name == Part);
        double least = double.MaxValue;
        for (int again = 0; again < 9; again++)
        {
            double before = Spent();
            using (Cost.Of(Part))
                for (int k = 0; k < Kinds; k++)
                {
                    into[k].Clear();
                    TreeLevels.Add(into[k], kinds[k], TreeLevels.Form.Whole, 0.6f, 0.4f, 0f, lots[k]);
                    TreeLevels.Add(into[k], kinds[k], TreeLevels.Form.Plain, 0.6f, 0.4f, 0f, lots[k]);
                    TreeLevels.AnyFades(into[k]);
                    PlantBox.Round(into[k], Vector3.up, Vector3.one);
                }
            least = Math.Min(least, Spent() - before);
        }
        TestContext.Out.WriteLine($"{Plants} plants going over: {least:0.00} ms");
        Assert.That(least, Is.LessThan(2.0));
        var asked = new List<Matrix4x4>();
        TreeLevels.Add(asked, kinds[3], TreeLevels.Form.Whole, 0.6f, 0.4f);
        TreeLevels.Add(asked, kinds[3], TreeLevels.Form.Plain, 0.6f, 0.4f);
        Assert.That(into[3], Is.EqualTo(asked), "a lot kept is the lot asked for");
    }

    [Test]
    public void AShapeMadeReadyByAWorkerIsTheOneTheCardHadBefore()
    {
        var shape = new ForestShapes.Shape();
        for (int i = 0; i < 9; i++)
        {
            shape.verts.Add(new Vector3(i - 3f, i * i, -i));
            shape.normals.Add(Vector3.up);
            shape.colors.Add(new Color(0.1f * i, 0.5f, 0.2f, 0.3f));
            shape.sway.Add(Vector4.zero);
            shape.tris.Add(i);
        }
        var ready = new ShapeReady(shape, 0f);
        Assert.That((ready.low, ready.high), Is.EqualTo((new Vector3(-3f, 0f, -8f), new Vector3(5f, 64f, 0f))));
        Assert.That(ready.colours[4], Is.EqualTo(new Color(0.4f, 0.5f, 0.2f, 0f)));
        Assert.That(ready.second, Is.EqualTo(shape.Second()));
    }
}
