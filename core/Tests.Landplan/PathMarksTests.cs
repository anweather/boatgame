// What people have left along an ordinary island's footpath (#202) and how its wood sounds, on made-up ground: cairns apart on open level ground and none under trees, logs let in where it climbs, branches over a wet place, the tall cairn at the view; and a wood silent on a still day, louder in its middle than outside it, heard from where it stands, in its plants' own voice.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PathMarksTests
{
    static PlantedIsland Path()
    {
        var planted = new PlantedIsland { biome = "downs", seed = 5, view = new Vector2(0f, 210f) };
        planted.trodden.Add(Enumerable.Range(0, 41).Select(k => new Vector2(0f, k * 5f)).ToList());
        return planted;
    }

    static PlantPlace Ground(Vector2 p, float rise = 0f, float wet = 0f, float shade = 0f) => new PlantPlace { p = p, height = 3f + p.y * rise, slope = rise, wet = wet, shade = shade, look = MadeLook.Low };

    [Test]
    public void CairnsStandApartOnOpenLevelGround()
    {
        var marks = PathMarks.Lay(Path(), p => Ground(p));
        var cairns = marks.Where(m => m.kind == IslandPlant.Cairn && m.shape == 0).ToList();
        Assert.That(cairns.Count, Is.InRange(4, 7));
        for (int k = 1; k < cairns.Count; k++) Assert.Greater((cairns[k].Local - cairns[k - 1].Local).magnitude, 25f);
        Assert.IsTrue(cairns.All(c => Mathf.Abs(c.at.x) > PlantedIsland.TroddenHalf + c.stem));
        Assert.AreEqual(1, marks.Count(m => m.kind == IslandPlant.Cairn && m.shape == 1));
        Assert.AreEqual(cairns.Count + 1, marks.Count);
    }

    [Test]
    public void NoCairnUnderTheTrees() => Assert.AreEqual(1, PathMarks.Lay(Path(), p => Ground(p, shade: 0.9f)).Count);

    [Test]
    public void StepsAreCutWhereItClimbs()
    {
        var marks = PathMarks.Lay(Path(), p => Ground(p, rise: 0.4f));
        Assert.That(marks.Count(m => m.kind == IslandPlant.StepLog), Is.InRange(120, 180));
        Assert.AreEqual(0, marks.Count(m => m.kind == IslandPlant.LaidBranch));
    }

    [Test]
    public void BranchesAreLaidOverAWetPlace()
    {
        var marks = PathMarks.Lay(Path(), p => Ground(p, wet: p.y > 50f && p.y < 60f ? 1f : 0f)).Where(m => m.kind == IslandPlant.LaidBranch).ToList();
        Assert.That(marks.Count, Is.InRange(15, 40));
        Assert.IsTrue(marks.All(m => m.at.z > 49f && m.at.z < 61f));
    }

    static WoodVoices.Heard[] Heard(IslandPlant kind, Vector2 ear, float wind)
    {
        var pieces = new List<PlantedPiece>();
        for (int i = 0; i < 8; i++)
            for (int j = 0; j < 8; j++) pieces.Add(new PlantedPiece { kind = kind, size = 1f, at = new Vector3(100f + i * 7f, 2f, j * 7f) });
        var heard = new WoodVoices.Heard[WoodVoices.Count];
        WoodVoices.From(pieces).At(ear, wind, heard);
        return heard;
    }

    [Test]
    public void AWoodIsSilentOnAStillDayAndLouderAsTheWindRises()
    {
        var middle = new Vector2(125f, 25f);
        Assert.AreEqual(0f, Heard(IslandPlant.Oak, middle, 0.3f)[0].loud);
        float last = 0f;
        foreach (float wind in new[] { 3f, 6f, 10f })
        {
            float loud = Heard(IslandPlant.Oak, middle, wind)[0].loud;
            Assert.Greater(loud, last);
            last = loud;
        }
        Assert.LessOrEqual(last, 1f);
    }

    [Test]
    public void ItIsHeardFromWhereItStandsAndInItsOwnVoice()
    {
        var outside = Heard(IslandPlant.RedPine, new Vector2(75f, 25f), 7f);
        var inside = Heard(IslandPlant.RedPine, new Vector2(125f, 25f), 7f);
        Assert.Greater(inside[1].loud, outside[1].loud * 2f);
        Assert.Greater(outside[1].from.x, 95f);
        Assert.AreEqual(0f, inside[0].loud + inside[2].loud + inside[3].loud);
        Assert.AreEqual(0f, Heard(IslandPlant.RedPine, new Vector2(0f, 25f), 7f)[1].loud);
    }
}
