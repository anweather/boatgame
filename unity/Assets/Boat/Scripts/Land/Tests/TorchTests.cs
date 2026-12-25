using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A torch (B83): out at once in water, dying down in rain over the set time of steady rain and slower in lighter rain, never coming back by itself, the dock's lit from dusk to dawn, standing upright with its head up, and kept in a save with its flame and its place.
public class TorchTests
{
    static float SecondsToGoOut(float rain, float step = 0.02f)
    {
        float flame = 1f, t = 0f;
        while (flame > 0f && t < 10000f)
        {
            flame = Torches.Rained(flame, rain, step);
            t += step;
        }
        return t;
    }

    [Test]
    public void SteadyRainPutsItOutInTheSetTime()
    {
        Assert.AreEqual(Torches.RainOutDefault, Torches.RainOutSeconds);
        float t = SecondsToGoOut(1f);
        Assert.That(t, Is.InRange(Torches.RainOutSeconds * 0.97f, Torches.RainOutSeconds * 1.001f));
        Assert.AreEqual(t, SecondsToGoOut(Torches.SteadyRain), 0.05f, "any rain from steady rain up is steady rain");
        Assert.AreEqual(2f * t, SecondsToGoOut(Torches.SteadyRain * 0.5f), 0.1f, "half as heavy, twice as long");
    }

    [Test]
    public void ItShrinksInRainAndNeverComesBackByItself()
    {
        float flame = Torches.Rained(1f, 1f, 15f);
        Assert.AreEqual(0.75f, flame, 1e-4f);
        Assert.AreEqual(flame, Torches.Rained(flame, 0f, 600f), "out of the rain a smouldering torch stays as it was");
        Assert.AreEqual(flame, Torches.Rained(flame, Torches.Drizzle * 0.5f, 600f), "a drizzle does not hurt it");
        Assert.AreEqual(0f, Torches.Rained(0f, 0f, 600f), "out stays out");
        Assert.AreEqual(0f, Torches.Rained(0.005f, 1f, 0.02f), "the last of it goes out");
    }

    [Test]
    public void WaterPutsItOut()
    {
        Assert.IsTrue(Torches.Drowned(0.01f, 0f));
        Assert.IsTrue(Torches.Drowned(-0.4f, 0f));
        Assert.IsFalse(Torches.Drowned(0.3f, 0f));
        Assert.IsTrue(Torches.Near(new Vector3(1f, 0.5f, 0f), Vector3.zero, Torches.FireWithin));
        Assert.IsFalse(Torches.Near(new Vector3(2f, 0.5f, 0f), Vector3.zero, Torches.FireWithin));
    }

    [Test]
    public void ATorchSmokesDarkByDayAndPaleByNight()
    {
        Assert.AreEqual(1f, Torches.Daylight(12f));
        Assert.AreEqual(0f, Torches.Daylight(22f));
        Assert.AreEqual(0f, Torches.Daylight(4f));
        Assert.AreEqual(0.5f, Torches.Daylight(7f), 1e-5f);
        Assert.Less(Torch.DaySmoke.grayscale, Torch.NightSmoke.grayscale);
    }

    [Test]
    public void TheDocksBurnFromDuskToDawn()
    {
        Assert.IsTrue(Torches.LitByTheVillage(21f));
        Assert.IsTrue(Torches.LitByTheVillage(3f));
        Assert.IsFalse(Torches.LitByTheVillage(12f));
        Assert.IsTrue(Torches.OnAPost(0) && Torches.OnAPost(1));
        Assert.IsFalse(Torches.OnAPost(Torches.OnPosts) || Torches.OnAPost(-1));
    }

    [Test]
    public void ItStandsHeadUp()
    {
        var head = Torches.HeadOf(new Vector3(3f, 1f, 2f), Torches.Upright(70f));
        Assert.AreEqual(1f + Torches.Length * 0.5f, head.y, 1e-4f);
        Assert.AreEqual(3f, head.x, 1e-4f);
        Assert.AreEqual(2f, head.z, 1e-4f);
    }

    [Test]
    public void TheSettingIsReadFromTheCommandLine()
    {
        Torches.ReadFlags(new[] { "game", "-torch-rain-out", "12.5" });
        Assert.AreEqual(12.5f, Torches.RainOutSeconds);
        Torches.ReadFlags(new[] { "game" });
        Assert.AreEqual(Torches.RainOutDefault, Torches.RainOutSeconds);
    }

    [Test]
    public void ASaveKeepsATorchsPlaceAndFlame()
    {
        var a = new SaveGame
        {
            world = 900.0,
            loose = new List<LooseSaved>
            {
                new() { kind = (int)LooseKind.Torch, state = (int)LooseState.Stood, slot = 3, moved = true, at = new Vector3(4f, 1.1f, 5f), turn = Torches.Upright(10f), flame = 0.4f },
                new() { kind = (int)LooseKind.Torch, state = (int)LooseState.Aboard, slot = -1, at = new Vector3(0.3f, 0.5f, 0.2f), turn = Torches.Upright(0f), flame = 0f },
            },
        };
        var b = SaveGame.Parse(JsonUtility.ToJson(a, true), new UnitySaveJson(), out string problem);
        Assert.IsNull(problem);
        Assert.AreEqual(SaveGame.Version, b.version);
        Assert.AreEqual((int)LooseKind.Torch, b.loose[0].kind);
        Assert.AreEqual((int)LooseState.Stood, b.loose[0].state);
        Assert.AreEqual(3, b.loose[0].slot);
        Assert.AreEqual(0.4f, b.loose[0].flame);
        Assert.AreEqual(0f, b.loose[1].flame);
        Assert.IsTrue(LooseThings.Made((int)LooseKind.Torch));
        var older = SaveGame.Parse("{\"version\":8,\"world\":640.0}", new UnitySaveJson(), out problem);
        Assert.IsNull(problem);
        Assert.Less(older.version, 9, "an older save has no torches: the village keeps its own");
    }
}
