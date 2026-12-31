using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The ground's triangles drawn in runs, near the eye and past it: cutting them another way keeps every one of them, and a mesh whose main-memory copy was let go is never cut, for the game stops there without a word (#1801).
public class UnderfootRunsTests
{
    static UnderfootCells.Run Run(int first, int count, bool near = false) => new() { first = first, count = count, near = near };

    [Test]
    public void CuttingTheGroundIntoFewerRunsKeepsEveryTriangle()
    {
        const int Triangles = 400;
        var mesh = new Mesh { vertices = Enumerable.Range(0, Triangles * 3).Select(k => new Vector3(k, k % 7, k % 5)).ToArray() };
        var all = Enumerable.Range(0, Triangles * 3).ToArray();
        mesh.SetTriangles(all, 0);
        var cuts = new List<UnderfootCells.Run[]>
        {
            new[] { Run(0, 300), Run(300, 300, true), Run(600, 600) },
            new[] { Run(0, 1200) },
            new[] { Run(0, 60), Run(60, 90, true), Run(150, 30), Run(180, 300, true), Run(480, 720) },
            new[] { Run(0, 900, true), Run(900, 300) },
            new[] { Run(0, 1200) },
        };
        foreach (var cut in cuts)
        {
            UnderfootStep.InRuns(mesh, cut);
            Assert.AreEqual(cut.Length, mesh.subMeshCount);
            Assert.AreEqual(all, Enumerable.Range(0, cut.Length).SelectMany(r => mesh.GetIndices(r)).ToArray(), cut.Length + " runs");
        }
        Object.DestroyImmediate(mesh);
    }

    static Mesh Ground()
    {
        var mesh = new Mesh { name = "Ground tried", vertices = Enumerable.Range(0, 30).Select(k => new Vector3(k, k % 7, k % 5)).ToArray() };
        mesh.SetTriangles(Enumerable.Range(0, 30).ToArray(), 0);
        return mesh;
    }

    [Test]
    public void AMeshWhoseCopyWasLetGoIsNotCutAndSaysSo()
    {
        var mesh = Ground();
        Assert.IsTrue(MeshCopies.LetGo(mesh));
        var said = new List<string>();
        Application.LogCallback hear = (text, _, kind) => { if (kind == LogType.Error) said.Add(text); };
        Application.logMessageReceived += hear;
        var cut = UnderfootStep.InRuns(mesh, new[] { Run(0, 12), Run(12, 18, true) });
        Application.logMessageReceived -= hear;
        Assert.IsFalse(cut);
        CollectionAssert.Contains(said, UnderfootStep.LetGoAlready + " Ground tried");
        Assert.AreEqual(1, mesh.subMeshCount);
        Object.DestroyImmediate(mesh);
    }

    [Test]
    public void TheGroundCutAgainKeepsItsCopy()
    {
        var mesh = Ground();
        MeshCopies.Rewritten(mesh);
        Assert.IsFalse(MeshCopies.LetGo(mesh));
        Assert.IsTrue(UnderfootStep.InRuns(mesh, new[] { Run(0, 12), Run(12, 18, true) }));
        Assert.AreEqual(2, mesh.subMeshCount);
        Object.DestroyImmediate(mesh);
    }
}
