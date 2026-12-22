// The wind's shadow behind a tall island (experiment #1183): off unless -wind-shadow; with no island near, the wind is the weather's times its gust bit for bit; straight downwind of the high ground it falls to a third from 4 to 10 heights and is back by 25; beside it and upwind the wind is whole; at its edges the gusts swing harder, no more than the gusts' cap, and the wind turns in toward the lee; its width follows the wind's way across a long island; a low island casts none; the home island casts one a crew can find.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class WindShadowTests
{
    static readonly Vector2 North = new Vector2(0f, 1f);
    static readonly Vector3 Wind = new Vector3(0f, 0f, 13f);

    static WindShadow.Island Tall(float height = 100f, float half = 400f) => new WindShadow.Island { centre = Vector2.zero, along = new Vector2(1f, 0f), length = half, width = half, height = height };

    [Test]
    public void OffUnlessAsked() => Assert.IsFalse(WindShadow.On);

    [Test]
    public void NoIslandIsTheWindAsBefore()
    {
        var none = new WindShadow();
        foreach (float gust in new[] { 0.35f, 0.8f, 1f, 1.17f, 1.4f })
            for (int i = 0; i < 50; i++)
            {
                var at = new Vector3(i * 137.3f - 3000f, 0f, i * 91.7f - 2000f);
                Assert.AreEqual(Wind * gust, none.WindAt(Wind, gust, at));
            }
    }

    [Test]
    public void FallsToAThirdDownwindAndComesBack()
    {
        var island = Tall();
        foreach (float h in new[] { 4f, 6f, 10f })
            Assert.AreEqual(WindShadow.Lowest, WindShadow.At(island, North, new Vector2(0f, h * island.height)).share, 1e-4f, $"{h} heights");
        Assert.Greater(WindShadow.At(island, North, new Vector2(0f, 15f * island.height)).share, WindShadow.Lowest);
        foreach (float h in new[] { -10f, -1f, 0f, 25f, 40f })
            Assert.AreEqual(1f, WindShadow.At(island, North, new Vector2(0f, h * island.height)).share, $"{h} heights");
    }

    [Test]
    public void WholeBesideTheShadowGustyAndTurnedInAtItsEdges()
    {
        var island = Tall();
        float half = WindShadow.HalfWidth(island, North), deep = 7f * island.height;
        Assert.AreEqual(1f, WindShadow.At(island, North, new Vector2(2f * half, deep)).share);
        var east = WindShadow.At(island, North, new Vector2(half, deep));
        var west = WindShadow.At(island, North, new Vector2(-half, deep));
        Assert.AreEqual(1f, east.edge, 1e-4f);
        Assert.Less(east.turn, 0f);
        Assert.Greater(west.turn, 0f);
        Assert.AreEqual(0f, WindShadow.At(island, North, new Vector2(0f, deep)).edge, 1e-4f);
        var turned = WindShadow.Apply(Wind, 1f, east);
        Assert.Less(turned.x, 0f, "the wind on the east edge turns in toward the lee, westward");
        Assert.Greater(WindShadow.Gust(1.2f, 1f), 1.2f);
        Assert.Less(WindShadow.Gust(0.8f, 1f), 0.8f);
        Assert.LessOrEqual(WindShadow.Gust(1.4f, 1f), WindGusts.MostOfTheWind);
    }

    [Test]
    public void ItsWidthFollowsTheWindAcrossALongIsland()
    {
        var island = new WindShadow.Island { centre = Vector2.zero, along = new Vector2(1f, 0f), length = 900f, width = 300f, height = 200f };
        Assert.AreEqual(900f, WindShadow.HalfWidth(island, North), 1e-2f);
        Assert.AreEqual(300f, WindShadow.HalfWidth(island, new Vector2(1f, 0f)), 1e-2f);
        Assert.Less(WindShadow.At(island, North, new Vector2(700f, 1000f)).share, 0.5f);
        Assert.AreEqual(1f, WindShadow.At(island, new Vector2(1f, 0f), new Vector2(1000f, 700f)).share);
    }

    [Test]
    public void ALowIslandCastsNone()
    {
        var cay = Tall(height: WindShadow.LeastHeight * 0.5f);
        Assert.IsFalse(WindShadow.Casts(cay));
        Assert.AreEqual(1f, WindShadow.At(cay, North, new Vector2(0f, 30f)).share);
    }

    [Test]
    public void TheHomeIslandCastsOneFoundFromItsLee()
    {
        var home = IslandsSeen.Home(1);
        var island = WindShadow.Of(home);
        Assert.IsTrue(WindShadow.Casts(island));
        var shadow = new WindShadow();
        var view = home.Extent.centre + North * (6f * island.height);
        shadow.Find(1, view);
        var seeds = new List<int>();
        for (int i = 0; i < shadow.count; i++) seeds.Add(shadow.islands[i].seed);
        CollectionAssert.Contains(seeds, home.seed);
        Assert.AreEqual(WindShadow.Lowest, shadow.At(North, view).share, 0.05f);
    }
}
