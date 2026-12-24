// Plain looks of one paint in one draw (#1647): every skin lies in exactly one group, a group's looks share all that a material says but the colour, a room's skins never lie with the open air's, and the home village as made comes down to few draws.
using System.Linq;
using NUnit.Framework;

public class KitTogetherTests
{
    static KitMesh.Skin Face(string look, bool painted = false)
    {
        var k = new KitMesh.Skin(look);
        for (int i = 0; i < 3; i++)
        {
            k.vertices.Add(new UnityEngine.Vector3(i, i == 1 ? 1 : 0, 0));
            k.normals.Add(UnityEngine.Vector3.back);
            k.triangles.Add(i);
            if (painted) k.uvs.Add(UnityEngine.Vector2.one * i);
        }
        return k;
    }

    static readonly string Room = KitMesh.IndoorLook(CityLooks.Drift, 0f), Back = KitMesh.IndoorLook(CityLooks.Drift, 9f);

    [Test]
    public void LooksThatDifferByAColourGoTogether()
    {
        var groups = KitTogether.Of(new[] { Face(CityLooks.Drift), Face(CityLooks.OldLog), Face(CityLooks.Rope) }, false);
        Assert.AreEqual(2, groups.Count);
        Assert.AreEqual(2, groups[0].skins.Count);
        Assert.AreEqual(KitMesh.PaintOf(CityLooks.Drift), groups[0].key.paint);
    }

    [Test]
    public void ARoomsSkinsKeepTheirOwnShade()
    {
        var groups = KitTogether.Of(new[] { Face(CityLooks.Drift), Face(Room), Face(Back) }, false);
        Assert.AreEqual(3, groups.Count);
        Assert.AreEqual(groups[1].key, groups[2].key, "one material, its renderer says how deep in the room");
        Assert.AreNotEqual(groups[0].key, groups[1].key);
    }

    [Test]
    public void PaintedPlaitedAndMissingLooksStandAlone()
    {
        var skins = new[] { Face(CityLooks.Plait), Face(CityLooks.Missing), Face(CityLooks.Drift, true), Face(CityLooks.OldPlait), new KitMesh.Skin(CityLooks.Rope) };
        var groups = KitTogether.Of(skins, false);
        Assert.AreEqual(4, groups.Count, "an empty skin is not drawn");
        Assert.IsTrue(groups.All(g => g.skins.Count == 1));
    }

    [Test]
    public void EverySkinIsDrawnOnceAndInItsOwnShade()
    {
        var skins = CityLooks.All.Select(l => l.id).Concat(new[] { Room, Back }).Select(l => Face(l)).ToList();
        var groups = KitTogether.Of(skins, true);
        CollectionAssert.AreEquivalent(skins, groups.SelectMany(g => g.skins));
        foreach (var g in groups.Where(g => g.skins.Count > 1))
            foreach (var k in g.skins)
            {
                Assert.AreEqual(g.key.paint, KitMesh.PaintOf(k.look));
                Assert.AreEqual(g.key.lets, KitLeaves.Lets(k.look));
                Assert.AreEqual(g.key.shine, KitWetLooks.Of(k.look).shine);
                Assert.AreEqual(g.key.porous, KitWetLooks.Of(k.look).porous);
            }
        Assert.Less(groups.Count, skins.Count / 3);
    }
}
