// What a village's people hand to the card in one step (#1647, HandedOver): of every build the game ships, a whole near body, one shape of its face, the crowd's mesh and its picture of moves, each under a frame's share.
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
            var shown = System.Enum.GetValues(typeof(PersonWhole.Shown)).Cast<PersonWhole.Shown>().Select(whole.Of).ToArray();
            piece = System.Math.Max(piece, shown.Max(p => p.points.Length * (12L + 12 + 8 + 32) + p.triangles.Length * 4L));
            face = System.Math.Max(face, shown.Max(p => p.shapes.Count == 0 ? 0L : p.points.Length * 12L));
            var mesh = new CrowdMesh(PeopleFiles.Shape(b));
            crowd = System.Math.Max(crowd, mesh.Vertices * (12L + 12 + 8 + 16 + 16) + mesh.triangles.Length * 4L);
        }
        string castle = Path.Combine(PeopleFiles.Root, "unity", "Assets", "Resources", "CastleFolk");
        var rows = new PeopleRows(File.ReadAllText(Path.Combine(castle, "people.txt")), "");
        var lighter = new LighterFolk(File.ReadAllBytes(Path.Combine(castle, "..", LighterFolk.File + ".bytes")));
        var widest = Directory.GetFiles(Path.Combine(castle, "Far"), "*.bytes").Select(f => new PersonShape(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f))).Max(b => b.painted.Count + (lighter.Of(b.name) is { } two ? two.less.painted.Count + two.afar.painted.Count : 0));
        long colours = 997L * 2 * widest * 4;
        moves = new CrowdBake(PeopleFiles.Frames["man"], acting).Bytes;
        foreach (var (what, bytes) in new[] { ("a near body", piece), ("one shape of a face", face), ("a build of the crowd", crowd), ("its page of moves", moves), ("the colours of all the castle's people", colours) })
        {
            TestContext.Out?.WriteLine($"{what}: {bytes / 1048576.0:0.00} MB, {HandedOver.Ms(bytes):0.00} ms");
            Assert.That(HandedOver.Ms(bytes), Is.LessThan(HandedOver.MostMs), what);
        }
    }
}
