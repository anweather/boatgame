using NUnit.Framework;
using UnityEngine;

// Which plants let light through (#1122, LeafGrowth): broad leaves most, needles little, wood and stones none; a crown measured round its leaves; no leaf neon in the evening sun; of the kit the flame tree's petals and leaves and nothing else.
public class LeafGrowthTests
{
    [Test]
    public void BroadLeavesMostNeedlesLittleWoodNone()
    {
        Assert.That(LeafGrowth.Of(FloraKind.Banana).lets, Is.GreaterThan(LeafGrowth.Of(FloraKind.Naupaka).lets));
        Assert.That(LeafGrowth.Of(ForestTrees.Kind.Aspen).lets, Is.GreaterThan(3f * LeafGrowth.Of(ForestTrees.Kind.Spruce).lets));
        foreach (var k in new[] { IslandPlant.Sarsen, IslandPlant.Bough, IslandPlant.Cairn, IslandPlant.DeadThorn }) Assert.That(LeafGrowth.Of(k).lets, Is.EqualTo(0f), k.ToString());
        Assert.That(LeafGrowth.Of(FloraKind.Breadfruit).wax, Is.GreaterThan(0f));
        Assert.That(LeafGrowth.Of(FloraKind.TreeHeliotrope).wax, Is.EqualTo(0f), "wool does not gleam");
    }

    [Test]
    public void ATreesCrownIsRoundItsLeavesNotItsTrunk()
    {
        var timber = ForestShapes.Of(ForestTrees.Kind.Timber, true);
        var crown = LeafGrowth.Of(timber, LeafGrowth.Tree);
        Assert.That(crown.at.y - crown.lets.z, Is.GreaterThan(ForestShapes.TimberHeight * 0.4f), "its foot");
        Assert.That(crown.at.y + crown.lets.z, Is.InRange(ForestShapes.TimberHeight * 0.95f, ForestShapes.TimberHeight * 1.05f), "its top");
        Assert.That(crown.at.w, Is.InRange(3f, 12f), "its half width");
        Assert.That(crown.lets.w, Is.EqualTo(LeafGrowth.OwnShade));
    }

    [Test]
    public void OnlyTheVanesTwoFacesLetTheSunByAtAnySize()
    {
        var vane = LeafGrowth.Of(IslandPlant.Vane);
        Assert.That(LeafGrowth.Of(IslandPlantStand.ShapesOf(IslandPlantStand.Slot(IslandPlant.Vane, 0))[0], vane.lets, vane.wax, vane.twoFaced).lets.w, Is.EqualTo(1f + LeafGrowth.OwnShade));
        foreach (IslandPlant k in System.Enum.GetValues(typeof(IslandPlant)))
            if (k != IslandPlant.Vane) Assert.That(LeafGrowth.Of(k).twoFaced, Is.False, k.ToString());
    }

    [Test]
    public void StonesAndDriftwoodHaveNone()
    {
        Assert.That(LeafGrowth.Of(PlantShapes.Driftwood(), LeafGrowth.None).lets, Is.EqualTo(Vector4.zero));
        Assert.That(LeafGrowth.Of(IslandPlantStand.ShapesOf(IslandPlantStand.Slot(IslandPlant.Sarsen, 0))[0], 0f).lets, Is.EqualTo(Vector4.zero));
    }

    [Test]
    public void EveryKindOfTheStrangeIslandsAndOfHomesHillIsNamedSoNoStoneGlows()
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (!System.IO.Directory.Exists(System.IO.Path.Combine(folder, "unity/Assets"))) folder = System.IO.Path.GetDirectoryName(folder);
        string rows = System.IO.File.ReadAllText(System.IO.Path.Combine(folder, "unity/Assets/Boat/Scripts/Look/LeafGrowth.cs"));
        var leafy = new[] { IslandPlant.Candlenut, IslandPlant.HillTree, IslandPlant.UncutTree, IslandPlant.HillBush, IslandPlant.RustIronwood, IslandPlant.BackThicket, IslandPlant.LanternTree };
        for (var k = IslandPlant.Breadfruit; System.Enum.IsDefined(typeof(IslandPlant), k); k++)
            if (System.Array.IndexOf(leafy, k) < 0) Assert.IsTrue(System.Text.RegularExpressions.Regex.IsMatch(rows, $@"IslandPlant\.{k}\b"), $"{k} would be lit as a tree's leaf: give it a row in LeafGrowth");
        foreach (var k in new[] { IslandPlant.Obsidian, IslandPlant.BrainCoral, IslandPlant.SeatStone, IslandPlant.GiantCap, IslandPlant.IceBlock }) Assert.That(LeafGrowth.Of(k).lets, Is.EqualTo(0f), k.ToString());
    }

    [Test]
    public void NeverNeon()
    {
        foreach (var (leaf, lets) in new[]
            { (new Vector3(0.024f, 0.107f, 0.012f), LeafGrowth.Frond), (new Vector3(0.016f, 0.038f, 0.013f), LeafGrowth.Tree), (new Vector3(0.35f, 0.45f, 0.1f), LeafGrowth.Broad), (new Vector3(0.8f, 0.1f, 0.05f), KitLeaves.Lets(CityLooks.Flame)) })
        {
            var most = LeafLight.Softened(Vector3.Scale(LeafLight.Tint(leaf), LeafLight.Light(new Vector3(2.6f, 1.31f, 0.39f))) * lets);
            Assert.That(Mathf.Max(most.x, Mathf.Max(most.y, most.z)), Is.LessThan(0.5f), $"{leaf} in the evening sun");
        }
    }

    [Test]
    public void OnlyPetalsAndLeavesOfTheKit()
    {
        Assert.That(KitLeaves.Lets(CityLooks.Flame), Is.GreaterThan(0f));
        Assert.That(KitLeaves.Lets(CityLooks.LeafLight), Is.GreaterThan(0f));
        foreach (string look in new[] { CityLooks.TreeBark, CityLooks.HomeThatch, CityLooks.Rope, CityLooks.Stone }) Assert.That(KitLeaves.Lets(look), Is.EqualTo(0f), look);
    }
}
