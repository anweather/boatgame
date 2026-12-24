// What a village's people hand to the card in one step (#1647, HandedOver): of every build the game ships, the largest piece of a near body, one shape of its face, the crowd's mesh and its picture of moves, each under a frame's share.
using System.IO;
using System.Linq;
using NUnit.Framework;

public class PeopleHandedOverTests
{
    [Test]
    public void NoStepOfAnyBuildIsPastAFramesShare()
    {
        var acting = new PersonActing(PeopleFiles.Moves);
        long piece = 0, face = 0, crowd = 0, moves = 0;
        foreach (var b in PeopleFiles.Frames.Keys)
        {
            var whole = new PersonWhole(new PersonShape(b, File.ReadAllBytes(PeopleFiles.Shipped("Whole", b + ".bytes"))));
            piece = System.Math.Max(piece, whole.parts.Max(p => p.points.Length * (12L + 12 + 8 + 32) + p.triangles.Length * 4L));
            face = System.Math.Max(face, whole.parts.Max(p => p.shapes.Count == 0 ? 0L : p.points.Length * 12L));
            var mesh = new CrowdMesh(PeopleFiles.Shape(b));
            crowd = System.Math.Max(crowd, mesh.Vertices * (12L + 12 + 8 + 16 + 16) + mesh.triangles.Length * 4L);
        }
        moves = new CrowdBake(PeopleFiles.Frames["man"], acting).Bytes;
        foreach (var (what, bytes) in new[] { ("a near body's largest piece", piece), ("one shape of a face", face), ("a build of the crowd", crowd), ("its picture of moves", moves) })
        {
            TestContext.Out?.WriteLine($"{what}: {bytes / 1048576.0:0.00} MB, {HandedOver.Ms(bytes):0.00} ms");
            Assert.That(HandedOver.Ms(bytes), Is.LessThan(HandedOver.MostMs), what);
        }
    }
}
