using NUnit.Framework;
using UnityEngine;

// The ground's colours by island (B149, GroundPalette): only the forest island has its own; its sand is black, its
// rock darker than the home island's, its moss and fern green and darker than the home grass, its ground wet and its
// shell grass shorter and sparser; the home island keeps the land's material as it was.
public class GroundPaletteTests
{
    [Test]
    public void OnlyTheForestIslandHasItsOwn()
    {
        foreach (IslandKind kind in System.Enum.GetValues(typeof(IslandKind)))
        {
            TestContext.Out?.WriteLine($"{kind}: own colours {GroundPalette.OwnColours(kind)}");
            Assert.AreEqual(kind == IslandKind.Tall, GroundPalette.OwnColours(kind));
        }
        Assert.AreSame(GroundPalette.Home, GroundPalette.For(IslandKind.High));
        Assert.AreEqual(0f, GroundPalette.Home.wet);
        Assert.AreEqual(1f, GroundPalette.Home.grassTall);
        Assert.AreEqual(1f, GroundPalette.Home.grassCover);
    }

    [Test]
    public void BlackSandDarkRockDeepMoss()
    {
        var home = GroundPalette.Home;
        var forest = GroundPalette.Forest;
        float B(Color c) => GroundPalette.Brightness(c);
        TestContext.Out?.WriteLine($"sand {B(home.sand):F3} -> {B(forest.sand):F3}, rock {B(home.rock):F3} -> {B(forest.rock):F3}, grass {B(home.grass):F3} -> {B(forest.grass):F3}, lush {B(home.lush):F3} -> {B(forest.lush):F3}, earth {B(home.earth):F3} -> {B(forest.earth):F3}");
        Assert.Less(B(forest.sand), B(home.sand) * 0.3f);
        Assert.Less(B(forest.rock), B(home.rock) * 0.55f);
        Assert.Less(B(forest.earth), B(home.earth) * 0.4f);
        Assert.Less(B(forest.grass), B(home.grass));
        Assert.Less(B(forest.lush), B(home.lush));
        foreach (var green in new[] { forest.grass, forest.lush, forest.dry })
            Assert.Greater(GroundPalette.Greenness(green), 0.05f);
        Assert.Less(Mathf.Abs(forest.rock.r - forest.rock.b), 0.02f);
    }

    [Test, Category("Smoke")]
    public void WetAndThinGrassUnderTheTrees()
    {
        var forest = GroundPalette.Forest;
        TestContext.Out?.WriteLine($"wet {forest.wet:F2}, grass {forest.grassTall:F2} as tall, {forest.grassCover:F2} as thick");
        Assert.Greater(forest.wet, 0.5f);
        Assert.Less(forest.grassTall, 0.6f);
        Assert.Less(forest.grassCover, 0.6f);
        Assert.AreEqual(1f, forest.columns);
        Assert.AreEqual(0f, GroundPalette.Home.columns);
    }
}
