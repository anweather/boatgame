using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

// The people's files read once for everybody (#1708, PeopleRead): the same shapes as each village read for itself, and of a near figure no more kept than its squares of colour.
public class PeopleReadTests
{
    static List<(string name, byte[] data)> Of(string folder) => Directory.GetFiles(PeopleFiles.Shipped(folder), "*.bytes").Select(f => (Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f))).ToList();

    [Test]
    public void ANearFigureIsReadWholeForItsBodyAndKeptByItsSquaresAlone()
    {
        var whole = Of("Whole");
        var read = new PeopleRead(File.ReadAllText(PeopleFiles.Shipped("people.txt")), File.ReadAllText(PeopleFiles.Shipped("parts.txt")), Of("Moves"), Of("Crowd"), whole);
        Assert.AreEqual(Of("Crowd").Count, read.far.Count);
        foreach (var (name, data) in whole)
        {
            var own = new PersonShape(name, data);
            var squares = read.Painted(name);
            Assert.AreEqual(own.painted, squares.painted, name);
            Assert.AreEqual(name, squares.name);
            Assert.AreEqual(0, squares.points.Length + squares.corners.Length + squares.shapes.Count);
            Assert.AreEqual(own.points, read.Whole(name).points, name);
            Assert.AreSame(read.Painted(name), read.Painted(name));
        }
    }

    [Test]
    public void VillagesMadeAtOnceFromOneReadingActAsOneMadeAlone()
    {
        var read = new PeopleRead(File.ReadAllText(PeopleFiles.Shipped("people.txt")), File.ReadAllText(PeopleFiles.Shipped("parts.txt")), Of("Moves"), Of("Crowd"), Of("Whole"));
        CrowdBake Baked() => new(PeopleFiles.Frames["man"], new PersonActing(read.moves));
        var alone = Baked();
        var together = new CrowdBake[8];
        System.Threading.Tasks.Parallel.For(0, together.Length, k => together[k] = Baked());
        foreach (var one in together) Assert.IsTrue(alone.halves.SequenceEqual(one.halves));
    }

    [Test]
    public void ItsColoursAreThoseOfTheWholeFigure()
    {
        var read = new PeopleRead(File.ReadAllText(PeopleFiles.Shipped("people.txt")), File.ReadAllText(PeopleFiles.Shipped("parts.txt")), Of("Moves"), Of("Crowd"), Of("Whole"));
        foreach (var row in read.rows.All.Take(24)) Assert.AreEqual(read.rows.Squares(row, read.Whole(row.model)), read.rows.Squares(row, read.Painted(row.model)), row.name);
    }
}
