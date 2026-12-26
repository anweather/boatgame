// A skin with no places on its paint's picture is drawn even, in its look's own colour (KitEven, #480): which skins are, and that the whole building the far one is painted from shows that same colour.
using NUnit.Framework;
using UnityEngine;

public class KitEvenTests
{
    static KitMesh Board(string look)
    {
        var r = new KitRecipe("test", "board", BuildingRole.Furniture, true, 1f, 1f, 0) { Bones = BoneForm.Plain };
        r.Box(look, Vector3.zero, Vector3.one);
        return KitMesh.Of(r);
    }

    [TestCase(CityLooks.Tarred, true)]
    [TestCase(CityLooks.FreshPlank, true)]
    [TestCase("bone.rye", true)]
    [TestCase("bone.vertebra", true)]
    [TestCase(CityLooks.Plait, false)]
    [TestCase(CityLooks.Missing, false)]
    public void AWallWithNoPlacesIsEvenButAPlaitOrAMissingOneIsNot(string look, bool even)
    {
        foreach (var k in Board(look).skins) Assert.AreEqual(even, KitEven.Is(k), look);
    }

    [Test]
    public void AWallWithPlacesKeepsItsPicture()
    {
        foreach (var k in Board(CityLooks.OldPlank).skins) Assert.IsFalse(KitEven.Is(KitGrain.Laid(k)));
    }

    [Test]
    public void AnIndoorWallsColourIsItsLooksOwn()
    {
        Assert.AreEqual(KitMesh.ColourOf("bone.rye"), KitEven.ColourOf(KitMesh.IndoorLook("bone.rye", 0f)));
    }

    [TestCase(CityLooks.Tarred)]
    [TestCase("bone.rye")]
    [TestCase("bone.kelp")]
    public void TheHousePaintedFromAfarSeesTheColourTheWallIsDrawnIn(string look)
    {
        var drawn = KitEven.ColourOf(look).linear;
        var seen = new AfarWhole(Board(look)).At(0, new Vector3(1f, 0f, 0f)).colour;
        Assert.AreEqual(drawn.r, seen.x, 1e-6f);
        Assert.AreEqual(drawn.g, seen.y, 1e-6f);
        Assert.AreEqual(drawn.b, seen.z, 1e-6f);
    }
}
