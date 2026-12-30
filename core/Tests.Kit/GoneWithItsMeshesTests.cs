using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using NUnit.Framework;

// What is drawn from the kit has meshes of its own, and Unity keeps a mesh whose object is destroyed: whoever draws a thing again and again while the game goes on throws the last one away with KitDrawn.Gone, or an evening fills the memory (the crew's ship whole is 10.7 MB a time, the slip with the ship on it up to 7).
public class GoneWithItsMeshesTests
{
    static string Script(string path, [CallerFilePath] string here = "") => File.ReadAllText(Path.Combine(Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts", path));

    [TestCase("Boats/ShipMadeShown.cs", "s.root")]
    [TestCase("City/Game/SlipInPlay.cs", "shown")]
    [TestCase("City/Game/SlipInPlay.cs", "goesOn")]
    [TestCase("City/Game/SlipInPlay.cs", "tallies")]
    [TestCase("City/Game/SlipInPlay.cs", "launching.root")]
    [TestCase("City/Game/SlipInPlay.cs", "wedge")]
    [TestCase("City/Game/ShipAtCities.cs", "slip")]
    [TestCase("City/Game/VillageGiftInPlay.cs", "cloth")]
    [TestCase("Crossing/HeardBetween.cs", "root")]
    [TestCase("Crossing/HeardShown.cs", "laid[k]")]
    [TestCase("Crossing/HalfWayShown.cs", "shown[k].root")]
    public void WhatIsDrawnAgainIsThrownAwayWithItsMeshes(string file, string thing)
    {
        string script = Script(file), named = Regex.Escape(thing);
        Assert.IsTrue(Regex.IsMatch(script, @"KitDrawn\.Gone\(" + named + @"(\.transform)?\)"), $"{file} lets {thing} go by KitDrawn.Gone");
        Assert.IsFalse(Regex.IsMatch(script, @"\bDestroy\(" + named + @"(\.gameObject)?\)"), $"{file} destroys {thing} and leaves its meshes");
    }

    [TestCase("Kit/Drawn/PartsDrawn.cs")]
    [TestCase("Land/FindsLying.cs")]
    [TestCase("Land/LooseThingsMade.cs")]
    [TestCase("Boats/RaftMadeShown.cs")]
    public void WhatIsTakenAwayByAnyHandWearsItsMeshes(string file) =>
        Assert.IsTrue(Regex.IsMatch(Script(file), @"OwnMeshes\.(Wear|Keep)\("), $"{file} draws a thing with meshes of its own that nobody gives back");

    [TestCase("Meteor/IcebergBody.cs", "foreach (var mesh in own) Destroy(mesh);")]
    [TestCase("Meteor/IceCalvings.cs", "Destroy(go.GetComponent<MeshFilter>().sharedMesh);")]
    public void IceThatIsGoneTakesItsMeshesWithIt(string file, string givesBack) => StringAssert.Contains(givesBack, Script(file));
}
