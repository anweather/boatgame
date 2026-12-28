using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The ground's triangles drawn in runs, near the eye and past it: cutting them another way keeps every one of them.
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
}
