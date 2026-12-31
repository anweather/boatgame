// Dry sand that runs in the wind (#1731, RunningSand, SandShelter, RunningSandStepMade.cs): off it is no step of raising and nothing the shader has; it lies still in a light wind and runs more the harder it blows; the shader reads the rule's own numbers and its layers wrap without a jump; a rock keeps the wind off the sand behind it and not before it; blown sand smooths a footprint over and a calm does not; and the home island's rocks, driftwood and huts all stand in its way.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RunningSandTests
{
    static string Script(string at)
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (!Directory.Exists(Path.Combine(folder, "unity/Assets"))) folder = Path.GetDirectoryName(folder);
        return File.ReadAllText(Path.Combine(folder, "unity/Assets/Boat/Scripts", at));
    }

    [Test]
    public void OffItIsNotOneOfTheRaisingSteps()
    {
        Assert.That(RunningSandStep.On, Is.False);
        Assert.That(RaisingStep.All.OfType<RunningSandStep>(), Is.Empty);
    }

    [Test]
    public void EveryLineOfItIsBehindItsWord()
    {
        string land = Script("Land/Shaders/Land.shader");
        Assert.That(land, Does.Match(@"#pragma multi_compile _ SAND_RUNS\r?\n"));
        Assert.That(land, Does.Match(@"#ifdef SAND_RUNS\r?\n\s+#include ""RunningSand.hlsl"""));
        var open = new Stack<bool>();
        foreach (string line in land.Split('\n').Select(l => l.Trim()))
        {
            if (line.StartsWith("#if")) open.Push(line == "#ifdef SAND_RUNS");
            else if (line.StartsWith("#endif")) open.Pop();
            else if (line.Contains("SandBlown") || line.Contains("SandShelterAt") || line.Contains("blows")) Assert.That(open.Contains(true), line);
        }
    }

    [Test]
    public void TheShaderReadsTheRulesOwnNumbers()
    {
        string sand = Script("Land/Shaders/RunningSand.hlsl");
        Assert.That(sand, Does.Contain($"SandFrom = {RunningSand.From:0.0}, SandWhole = {RunningSand.Whole:0.0},"));
        Assert.That(sand, Does.Contain($"SandWraps = {RunningSand.Wraps:0.0};"));
    }

    [Test]
    public void ItRunsMoreTheHarderItBlowsAndNotInALightWind()
    {
        Assert.That(RunningSand.Running(5f), Is.Zero);
        Assert.That(RunningSand.Running(RunningSand.From), Is.Zero);
        float before = 0f;
        for (float wind = 7.5f; wind <= 15f; wind += 0.5f)
        {
            Assert.That(RunningSand.Running(wind), Is.GreaterThan(before));
            before = RunningSand.Running(wind);
        }
        Assert.That(before, Is.EqualTo(1f).Within(1e-5f));
        Assert.That(RunningSand.Hiss(5f, 1f), Is.Zero);
        Assert.That(RunningSand.Hiss(12f, 0f), Is.Zero);
        Assert.That(RunningSand.Hiss(14f, 1f), Is.GreaterThan(RunningSand.Hiss(9f, 1f)));
    }

    [Test]
    public void ItIsCompiledInOnlyWhileAGustCouldMoveIt()
    {
        Assert.That(RunningSand.Compiled(false, false, 4f, 1f), Is.False);
        Assert.That(RunningSand.Compiled(false, false, 6f, 1f), Is.True);
        Assert.That(RunningSand.Compiled(true, true, 14f, 1f), Is.False);
        float close = RunningSand.From - 0.5f * RunningSand.Settles;
        Assert.That(RunningSand.Compiled(false, false, close, 0f), Is.False);
        Assert.That(RunningSand.Compiled(true, false, close, 0f), Is.True);
    }

    static float[] Three(Vector4 v) => new[] { v.x, v.y, v.z };

    [Test]
    public void ItsLayersAreCarriedOnWithNoJumpHoweverLongTheGame()
    {
        foreach (double now in new[] { 10.0, 98.46, 196.9, 86400.0, 4000000.0 })
        {
            float[] a = Three(RunningSand.Carried(now)), b = Three(RunningSand.Carried(now + 0.1));
            for (int k = 0; k < 3; k++)
            {
                float pace = k == 0 ? RunningSand.SlowPace : k == 1 ? RunningSand.Pace : RunningSand.GrainPace, went = b[k] - a[k];
                Assert.That(a[k], Is.InRange(0f, RunningSand.Wraps));
                if (went < 0f) went += RunningSand.Wraps;
                Assert.That(went, Is.EqualTo(pace * 0.1f).Within(1e-3f));
            }
        }
    }

    [Test]
    public void ARockKeepsTheWindOffTheSandBehindIt()
    {
        var rock = new SandShelter.Stands(new Vector2(20f, 5f), 1f, 1.5f);
        var way = new Vector2(0.8f, 0.6f);
        float At(float along, float across) => SandShelter.At(rock, way, rock.at + way * along + new Vector2(-way.y, way.x) * across).shelter;
        Assert.That(At(2f, 0f), Is.GreaterThan(0.9f));
        Assert.That(At(-2f, 0f), Is.Zero);
        Assert.That(At(2f, 3f), Is.Zero);
        Assert.That(At(SandShelter.Behind(rock) + 2f, 0f), Is.Zero);
        Assert.That(At(8f, 0f), Is.InRange(0.01f, At(2f, 0f)));
        Assert.That(SandShelter.At(rock, way, rock.at + way * 1.5f).rests, Is.GreaterThan(0.2f));
        Assert.That(SandShelter.At(rock, way, rock.at - way * 1.1f).rests, Is.GreaterThan(0.2f));
    }

    [Test]
    public void TheMapIsLaidWhereTheShaderLooksAndAgainOnlyWhenOld()
    {
        var eye = new Vector2(-311.3f, 742.9f);
        var way = Vector2.right;
        var shelter = new SandShelter();
        Assert.That(shelter.Old(eye, way), Is.True);
        shelter.Lay(eye, way, new List<SandShelter.Stands> { new(eye + new Vector2(6f, 0f), 1f, 1.5f) });
        byte Seen(Vector2 at)
        {
            var uv = (at - new Vector2(shelter.Rect.x, shelter.Rect.y)) * shelter.Rect.z * SandShelter.Texels;
            return shelter.map[(Mathf.FloorToInt(uv.y) * SandShelter.Texels + Mathf.FloorToInt(uv.x)) * 2];
        }
        Assert.That(Seen(eye + new Vector2(8f, 0f)), Is.GreaterThan(200));
        Assert.That(Seen(eye + new Vector2(3f, 0f)), Is.Zero);
        Assert.That(shelter.Old(eye + Vector2.one, way), Is.False);
        Assert.That(shelter.Old(eye + new Vector2(SandShelter.MovesPast + 1f, 0f), way), Is.True);
        Assert.That(shelter.Old(eye, new Vector2(1f, 0.2f)), Is.True);
    }

    [Test]
    public void BlownSandSmoothsAFootprintOverAndACalmDoesNot()
    {
        var book = new FootprintBook();
        book.Add(new Footprint { sand = 1f });
        Assert.That(book.Shown(book.prints[0], 40f), Is.EqualTo(1f));
        for (int k = 0; k < 30; k++) book.blown += RunningSand.Running(13f);
        Assert.That(book.Shown(book.prints[0], 40f), Is.InRange(0.3f, 0.7f));
        book.Add(new Footprint { sand = 1f, made = 40f });
        Assert.That(book.Shown(book.prints[1], 41f), Is.EqualTo(1f));
        for (int k = 0; k < 40; k++) book.blown += RunningSand.Running(13f);
        Assert.That(book.Forget(80f), Is.EqualTo(1));
        Assert.That(book.prints, Has.Count.EqualTo(1));
        Assert.That(RunningSand.Kept(5f, 0.25f), Is.EqualTo(1f));
    }

    [Test]
    public void TheHomeIslandsRocksDriftwoodAndHutsStandInItsWay()
    {
        var plan = IslandPlan.Home(1);
        var island = new RaisedIsland(plan, 1);
        foreach (var step in RaisingStep.ByMake)
            if (step is GroundStep or PalmsStep or RocksStep or PlantsStep) step.Make(island);
        var stands = RunningSandStep.StandsOn(island);
        Assert.That(stands.Count(s => (s.at - plan.village).magnitude < 60f && s.high > 2f && s.round > 2f), Is.GreaterThanOrEqualTo(3), "huts");
        Assert.That(stands.Count(s => s.high < 0.6f), Is.GreaterThan(10), "driftwood");
        Assert.That(stands, Has.All.Matches<SandShelter.Stands>(s => (s.at - plan.centre).magnitude < plan.half * 1.5f));
        TestContext.Out?.WriteLine($"{stands.Count} things stand in the way of the sand");
    }

    [Test]
    public void TheFormWithSandThatRunsIsMadeReadyInTheFirstFramesAGroundStands()
    {
        int left = 3;
        Assert.That(RunningSand.Readies(ref left, false, false), Is.False, "no ground is drawn yet, so nothing would be made ready");
        Assert.That(RunningSand.Readies(ref left, true, true), Is.False, "at low detail no sand ever runs");
        Assert.That(left, Is.EqualTo(3));
        for (int k = 0; k < 3; k++) Assert.That(RunningSand.Readies(ref left, false, true), Is.True);
        Assert.That(RunningSand.Readies(ref left, false, true), Is.False);
        Assert.That(left, Is.Zero);
    }
}
