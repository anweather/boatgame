using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

// A URP Lit material saved, imported (where URP sets its _Color from _BaseColor by a sum that rounds by the machine) and saved again keeps _Color as _BaseColor is written (T41).
public class MaterialColorKeptTests
{
    const string Path = "Assets/Boat/Materials/T41 kept colour test.mat";

    static string Line(string text, string name) => Regex.Match(text, @"- " + Regex.Escape(name) + @": (\{[^}]*\})").Groups[1].Value;

    static float StepBelow(float x) => System.BitConverter.Int32BitsToSingle(System.BitConverter.SingleToInt32Bits(x) - 1);

    [Test]
    public void TheKeeperWritesAColourAStepOffAsTheBaseColour()
    {
        var lit = Shader.Find("Universal Render Pipeline/Lit");
        if (lit == null) Assert.Ignore("no URP Lit here");
        var m = new Material(lit);
        m.SetColor(MaterialColorKept.From, new Color(0.74f, 0.62f, 0.36f));
        m.SetColor(MaterialColorKept.Kept, new Color(0.74f, 0.62f, StepBelow(0.36f)));
        Assert.IsTrue(MaterialColorKept.Keep(m), "a colour a step off is kept");
        Assert.AreEqual(m.GetColor(MaterialColorKept.From), m.GetColor(MaterialColorKept.Kept));
        Assert.IsFalse(MaterialColorKept.Keep(m), "kept already: nothing to write");
        Object.DestroyImmediate(m);
    }

    [Test]
    public void ASecondSaveWritesTheColorAsTheBaseColor()
    {
        var lit = Shader.Find("Universal Render Pipeline/Lit");
        if (lit == null) Assert.Ignore("no URP Lit here");
        AssetDatabase.DeleteAsset(Path);
        try
        {
            var m = new Material(lit);
            m.SetColor(MaterialColorKept.From, new Color(0.74f, 0.62f, 0.36f));
            AssetDatabase.CreateAsset(m, Path);
            AssetDatabase.SaveAssets();
            var loaded = AssetDatabase.LoadAssetAtPath<Material>(Path);
            var from = loaded.GetColor(MaterialColorKept.From);
            loaded.SetColor(MaterialColorKept.Kept, new Color(from.r, from.g, StepBelow(from.b), from.a));
            Assert.AreNotEqual(from, loaded.GetColor(MaterialColorKept.Kept), "the colour set a float's step off, as URP's sum rounds on one machine");
            EditorUtility.SetDirty(loaded);
            AssetDatabase.SaveAssets();
            string text = File.ReadAllText(Path);
            Assert.AreEqual("{r: 0.74, g: 0.62, b: 0.36, a: 1}", Line(text, MaterialColorKept.From));
            Assert.AreEqual(Line(text, MaterialColorKept.From), Line(text, MaterialColorKept.Kept));
        }
        finally
        {
            AssetDatabase.DeleteAsset(Path);
        }
    }
}
