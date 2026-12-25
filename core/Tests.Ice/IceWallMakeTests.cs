// The ice wall made on a worker (T181): what IceWallMake works out off the frame's thread is the wall the frame's thread made before, its strip, shelter, dents, brash, surge and mist to the bit, and its normals those of its triangles.
using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class IceWallMakeTests
{
    static readonly (int seed, float middle)[] Places = { (1, 0f), (2, 12345f), (7, -80000f) };

    [Test]
    public void TheWorkersWallIsTheFramesWall()
    {
        foreach (var (seed, middle) in Places)
        {
            double now = 5000.0;
            var bites = new List<IceBreaks.Bite> { new() { x = middle + 300f, width = 40f, depth = 20f, at = now - 30.0, id = 5 } };
            var made = Task.Run(new IceWallMake(seed, middle, now, 900.0, bites, true, true).Make).Result;

            var points = new List<Vector3>();
            var uv = new List<Vector2>();
            var look = new List<Vector2>();
            var triangles = new List<int>();
            var shelter = new List<Vector3>();
            IceStrip.Strip(seed, middle, points, uv, look, triangles, x => IceBreaks.Dent(x, now, bites));
            IceStrip.Shelter(points, shelter);
            Assert.That(made.wallPoints, Is.EqualTo(points));
            Assert.That(made.wallUv, Is.EqualTo(uv));
            Assert.That(made.wallLook, Is.EqualTo(look));
            Assert.That(made.wallTriangles, Is.EqualTo(triangles));
            Assert.That(made.wallShelter, Is.EqualTo(shelter));
            Assert.That(made.dentHi, Is.GreaterThanOrEqualTo(made.dentLo), "the bite dents the face");
            for (int c = 0; c < IceStrip.Columns; c++)
                Assert.That(made.dentOf[c], Is.EqualTo(IceBreaks.Dent(IceStrip.ColumnX(middle, c), now, bites)));

            IceFoot.Brash(seed, middle, points, uv, look, triangles);
            Assert.That(made.brashPoints, Is.EqualTo(points));
            Assert.That(made.brashTriangles, Is.EqualTo(triangles));
            IceFoot.Surge(seed, middle, points, uv, triangles);
            Assert.That(made.surgePoints, Is.EqualTo(points));
            Assert.That(made.surgeTriangles, Is.EqualTo(triangles));
            IceMist.Mist(seed, middle, points, uv, triangles);
            Assert.That(made.mistPoints, Is.EqualTo(points));
            var colors = new List<Color>();
            IceMist.MistThick(seed, middle, 900.0, colors);
            Assert.That(made.mistColors, Is.EqualTo(colors));
        }
    }

    [Test]
    public void ItsNormalsAreThoseOfItsTriangles()
    {
        var made = new IceWallMake(1, 0f, 100.0, 100.0, new List<IceBreaks.Bite>(), false, false).Make();
        var whole = IceWallMake.Normals(made.wallPoints, made.wallTriangles);
        Assert.That(made.wallNormals.Length, Is.EqualTo(whole.Length));
        for (int i = 0; i < whole.Length; i++) Assert.That((made.wallNormals[i] - whole[i]).magnitude, Is.LessThan(1e-4f), $"vertex {i}");
        foreach (var n in made.brashNormals) Assert.That(n.magnitude, Is.EqualTo(1f).Within(1e-3f));
        Assert.That(made.surgePoints, Is.Empty);
        Assert.That(made.mistPoints, Is.Empty);
    }
}
