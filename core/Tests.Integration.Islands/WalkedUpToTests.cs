// An arm's length and words that hide nobody (D50; ArmWalks, WordsJudged): two thousand ways of coming up to the people of the caps, the stilts and the home village, walking, running, backing into them and standing in the way of one who walks, with nobody stuck, nobody's face at the eye and nobody pushed into a wall; and four hundred talks from 1 to 5 metres in which no word lies on a face or leaves the picture.
using System.IO;
using NUnit.Framework;

[NonParallelizable]
public class WalkedUpToTests
{
    static string People(string name)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", name));
    }

    static WayPlace Place(string name)
    {
        var rows = new PeopleRows(People("people.txt"), People("parts.txt"));
        var frames = PersonFrame.Read(People("bodies.txt"));
        return name switch { "the caps" => WayPlace.Caps(rows, frames), "the stilts" => WayPlace.Stilts(rows, frames), _ => WayPlace.Home(rows, frames) };
    }

    [TestCase("the caps", 700)]
    [TestCase("the stilts", 700)]
    [TestCase("the home village", 700)]
    public void ComingUpToPeopleNobodyIsStuckAndNoFaceIsAtTheEye(string name, int ways)
    {
        var j = ArmWalks.Of(Place(name), 1, ways, (at, faces) => SolidFolk.Stand(this, at, faces), (at, step, beyond) => SolidFolk.Step(at, step, 1f / 30f, 1.6f, beyond));
        TestContext.Out.WriteLine($"{name}: {j}");
        Assert.Greater(j.ways, ways * 0.8f);
        Assert.AreEqual(0, j.stuck);
        Assert.AreEqual(0, j.walls);
        Assert.LessOrEqual(j.under35, ways / 100);
        Assert.LessOrEqual(j.under75, ways / 8);
    }

    static readonly string[] lines =
    {
        "Take two. One is an insult.", "Up.", "Toward the fire by the garden path to the fire, then away from the fire by the hill path to the shrine. Look right.",
        "Moulds, line, me. Room?", "I have the end of that, and never anybody to sing it at. Is there room, and for six hens?", "There you are.", "Eleven barrels. Not ten.",
    };

    [TestCase("the caps")]
    [TestCase("the stilts")]
    [TestCase("the home village")]
    public void WordsLieOnNoFaceAndNeverLeaveThePicture(string name)
    {
        var j = WordsJudged.Of(Place(name), lines, 7, 140);
        TestContext.Out.WriteLine($"{name}: {j}");
        Assert.Greater(j.talks, 120);
        Assert.AreEqual(0, j.outside);
        Assert.AreEqual(0, j.sides);
        Assert.LessOrEqual(j.noRoom, 3, "only where two faces close by leave no room in a tall picture");
        Assert.Less(j.covered, 0.0003f * j.faces);
        Assert.GreaterOrEqual(j.leastCapital, WordsLaid.CapitalLeast - 1e-4f);
        Assert.LessOrEqual(j.mostCapital, WordsLaid.CapitalMost + 1e-4f);
    }
}
