// A build of the crowd packed off the frame (#1647, CrowdPacked): the same points, squares, bones and seated moves as CrowdMesh has, a row of colours for each who wears it and nobody else's, and every person's row their own.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CrowdPackedTests
{
    static double Now => System.Environment.TickCount64 / 1000.0;

    static PeopleRows Rows => new(File.ReadAllText(PeopleFiles.Shipped("people.txt")), File.ReadAllText(PeopleFiles.Shipped("parts.txt")));

    [Test]
    public void EverybodysRowIsTheirOwnColoursAndTheMeshIsTheCrowds()
    {
        var rows = Rows;
        var people = rows.All.Where(p => PeopleFiles.Frames.ContainsKey(p.model)).Take(40).ToList();
        var far = people.Select(p => p.model).Distinct().ToDictionary(m => m, PeopleFiles.Shape);
        var all = CrowdPacked.All(far, rows, people);
        Assert.That(all.Keys, Is.EquivalentTo(far.Keys));
        var seen = new List<int>();
        foreach (var (name, packed) in all)
        {
            var mesh = new CrowdMesh(far[name]);
            Assert.That(packed.mesh.points, Is.EqualTo(mesh.points));
            Assert.That(packed.mesh.triangles, Is.EqualTo(mesh.triangles));
            for (int v = 0; v < mesh.Vertices; v++)
            {
                Assert.That((int)(packed.painted[v].x * packed.wide), Is.EqualTo(mesh.squares[v]));
                Assert.That(packed.bones[v], Is.EqualTo(new Vector4(mesh.first[v], mesh.second[v], mesh.share[v], 0f)));
                Assert.That(packed.seated[v], Is.EqualTo(new Vector4(mesh.seated[v].x, mesh.seated[v].y, mesh.seated[v].z, 0f)));
            }
            for (int k = 0; k < packed.wearers.Length; k++)
            {
                seen.Add(packed.wearers[k]);
                Assert.That((int)(packed.RowOf(k) * packed.wearers.Length), Is.EqualTo(k));
                Assert.That(packed.colours.Skip(k * packed.wide).Take(packed.wide), Is.EqualTo(rows.Squares(people[packed.wearers[k]], far[name])));
            }
        }
        Assert.That(seen, Is.EquivalentTo(Enumerable.Range(0, people.Count)));
    }

    [Test]
    public void WhatTheFrameNoLongerWorksOut()
    {
        var rows = Rows;
        var people = rows.All.Where(p => PeopleFiles.Frames.ContainsKey(p.model)).ToList();
        var models = people.Select(p => p.model).Distinct().ToList();
        var far = models.ToDictionary(m => m, PeopleFiles.Shape);
        var near = models.ToDictionary(m => m, m => new PersonShape(m, File.ReadAllBytes(PeopleFiles.Shipped("Whole", m + ".bytes"))));
        double Took(System.Action work)
        {
            work();
            double from = Now;
            for (int k = 0; k < 20; k++) work();
            return (Now - from) * 50.0;
        }
        double crowd = Took(() => CrowdPacked.All(far, rows, people));
        var wholes = models.Select(m => Took(() => new PersonWhole(near[m]))).ToList();
        int most = near.Values.Max(s => new PersonWhole(s).parts.Max(p => p.points.Length)), moves = near.Values.Max(s => new PersonWhole(s).parts[0].shapes.Count);
        TestContext.Out?.WriteLine($"{models.Count} builds: the crowd {crowd:0.0} ms, a near body {wholes.Average():0.0} ms, {wholes.Max():0.0} at most; its largest piece {most} points, {moves} shapes of the face");
        Assert.That(models.Count, Is.GreaterThan(3));
    }
}
