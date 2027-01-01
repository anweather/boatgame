using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A packed piece of a city as Unity holds it (#1818): looks whose shade is drawn together lie a second time in one part over their own triangles, and Unity writes no warning about it.
public class PackedDrawnTests
{
    static PackedMesh.Part Part(int from) => new(from, 3, new KitPaintAsk { by = PaintedBy.Given, look = from.ToString() }, Vector3.zero, Vector3.one);

    [Test]
    public void TwoLooksShadedTogetherAreLaidWithoutAWord()
    {
        var parent = new GameObject("Packed piece test");
        var looks = new Dictionary<string, Material>();
        var said = new List<string>();
        void Hear(string words, string from, LogType kind) => said.Add(words);
        Material Given(string look) => looks.TryGetValue(look, out var known) ? known : looks[look] = new Material(Shader.Find("Boat/Kit"));
        var piece = new PackedMesh { name = "two looks", plain = new PackedMesh.Plain[6], few = new ushort[] { 0, 1, 2, 3, 4, 5 }, parts = new[] { Part(0), Part(3) }, most = Vector3.one, layers = 1u };
        Application.logMessageReceived += Hear;
        try
        {
            var drawn = PackedDrawn.Raise(parent.transform, piece, Given);
            var mesh = drawn.GetComponent<MeshFilter>().sharedMesh;
            Assert.AreEqual(3, mesh.subMeshCount);
            Assert.AreEqual(3, drawn.sharedMaterials.Length);
            Assert.AreEqual((3, 3), (mesh.GetSubMesh(1).indexStart, mesh.GetSubMesh(1).indexCount));
            Assert.AreEqual((0, 6), (mesh.GetSubMesh(2).indexStart, mesh.GetSubMesh(2).indexCount));
            Assert.IsEmpty(said);
            Object.DestroyImmediate(mesh);
        }
        finally
        {
            Application.logMessageReceived -= Hear;
            Object.DestroyImmediate(parent);
            foreach (var look in looks.Values) Object.DestroyImmediate(look);
        }
    }
}
