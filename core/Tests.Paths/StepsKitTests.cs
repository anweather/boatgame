// The kit of steps (699): steps come only where a path climbs, each within what a foot takes and none like the next, whatever they are made of; the land's mesh keeps under them; a way bends round a block; what lies there is chosen by the ground.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class StepsKitTests
{
    static readonly StepStuff[] All = { StepStuff.Logs, StepStuff.Squared, StepStuff.Slabs, StepStuff.Hewn, StepStuff.Drift };

    static WornPath Way(int seed) => WornPath.Along(new[] { new Vector2(0f, 0f), new Vector2(2f, 8f), new Vector2(0f, 16f), new Vector2(6f, 24f), new Vector2(14f, 28f) }, 0.75f, 1f, PathGround.ForestFloor, seed);

    static float Hill(Vector2 at) => at.y < 5f ? 0.03f * at.y : at.y < 14f ? 0.15f + 0.45f * (at.y - 5f) : at.y < 18f ? 4.2f : 4.2f - 0.38f * (at.y - 18f);

    static StepsLaid Laid(StepStuff stuff, int seed = 4, float age = 0.5f) => new(Way(seed), Hill, stuff, age, 0.7f);

    [TestCaseSource(nameof(All))]
    public void EveryStepIsWithinWhatAFootTakes(StepStuff stuff)
    {
        for (int seed = 0; seed < 12; seed++)
        {
            var laid = Laid(stuff, seed);
            Assert.That(laid.steps.Count, Is.GreaterThan(20));
            foreach (var s in laid.steps)
            {
                Assert.That(s.top - s.foot, Is.InRange(0.06f, StepsLaid.MostRise + 0.001f), $"seed {seed} step {s.k}");
                Assert.That(s.tread, Is.GreaterThan(0.25f), $"seed {seed} step {s.k}");
            }
        }
    }

    [TestCaseSource(nameof(All))]
    public void NoTwoStepsAreAlike(StepStuff stuff)
    {
        var steps = Laid(stuff).steps;
        for (int i = 1; i < steps.Count; i++)
        {
            PathStep a = steps[i - 1], b = steps[i];
            Assert.That(Mathf.Abs(a.half - b.half) + Mathf.Abs(a.turned - b.turned) + Mathf.Abs(a.leans - b.leans) + Mathf.Abs(a.top - a.foot - b.top + b.foot), Is.GreaterThan(0.005f));
        }
    }

    [Test]
    public void TheSameSeedLaysTheSameSteps() => Assert.That(Laid(StepStuff.Slabs).steps, Is.EqualTo(Laid(StepStuff.Slabs).steps));

    [Test]
    public void StepsLieOnlyWhereThePathClimbsOrFalls()
    {
        var laid = Laid(StepStuff.Logs);
        Assert.That(laid.stretches.Select(s => s.up), Is.EquivalentTo(new[] { 1, -1 }));
        foreach (var s in laid.steps) Assert.That(laid.Point(s.along).y, Is.GreaterThan(4.3f).And.Not.InRange(15f, 17.5f));
    }

    [TestCaseSource(nameof(All))]
    public void AFootGoesUpAndDownInStepsAndTheGroundIsMetAtTheSides(StepStuff stuff)
    {
        var laid = Laid(stuff);
        float before = laid.Height(laid.Point(0f));
        for (float s = 0.02f; s < laid.length; s += 0.02f)
        {
            float here = laid.Height(laid.Point(s));
            Assert.That(Mathf.Abs(here - before), Is.LessThan(0.3f), $"at {s}");
            Assert.That(Mathf.Abs(here - Hill(laid.Point(s))), Is.LessThan(0.35f), $"at {s}");
            before = here;
        }
        foreach (float s in new[] { 6f, 9f, 24f })
        {
            var ahead = laid.Ahead(s);
            var out_ = laid.Point(s) + new Vector2(-ahead.y, ahead.x) * 1.7f;
            Assert.That(laid.Height(out_), Is.EqualTo(Hill(out_)).Within(1e-4f));
            Assert.That(laid.Under(out_), Is.EqualTo(0f));
        }
    }

    [TestCaseSource(nameof(All))]
    public void TheLandsMeshKeepsUnderTheTreads(StepStuff stuff)
    {
        var laid = Laid(stuff);
        foreach (var s in laid.stretches)
            for (float along = s.from + 0.7f; along < s.to - 0.7f; along += 0.11f)
            {
                var at = laid.Point(along);
                Assert.That(Hill(at) - laid.Under(at), Is.LessThan(laid.Height(at)), $"at {along}");
            }
    }

    [TestCaseSource(nameof(All))]
    public void WhatIsSeenIsWholeAndHasItsNumbers(StepStuff stuff)
    {
        var laid = Laid(stuff);
        var seen = StepsShapes.Of(laid);
        Assert.That(seen.normals.Count == seen.verts.Count && seen.told.Count == seen.verts.Count && seen.grain.Count == seen.verts.Count);
        Assert.That(seen.tris.All(t => t >= 0 && t < seen.verts.Count));
        Assert.That(seen.verts.All(v => !float.IsNaN(v.x + v.y + v.z)));
        Assert.That(seen.normals.All(n => Mathf.Abs(n.magnitude - 1f) < 1e-3f));
        Assert.That(seen.tris.Count / 3f / laid.steps.Count, Is.LessThan(1000f));
    }

    [Test]
    public void AWayBendsRoundABlockAndKeepsItsEnds()
    {
        var line = new[] { new Vector2(0f, 0f), new Vector2(0f, 20f) };
        var block = new Vector3(0.2f, 10f, 1.1f);
        var round = StepsWay.Round(line, new[] { block }, 0.7f);
        Assert.That(round[0], Is.EqualTo(line[0]));
        Assert.That(round[round.Count - 1], Is.EqualTo(line[1]));
        foreach (var p in round) Assert.That((p - new Vector2(block.x, block.y)).magnitude, Is.GreaterThan(1.7f));
        for (int i = 1; i + 1 < round.Count; i++) Assert.That(Vector2.Dot((round[i] - round[i - 1]).normalized, (round[i + 1] - round[i]).normalized), Is.GreaterThan(0.8f));
    }

    [Test]
    public void WhatLiesThereIsChosen()
    {
        Assert.That(new StepsPlace { ground = PathGround.Sand, fromBeach = 8f }.Chosen(), Is.EqualTo(StepStuff.Drift));
        Assert.That(new StepsPlace { ground = PathGround.ForestFloor, wood = 0.9f, fromBeach = 200f }.Chosen(), Is.EqualTo(StepStuff.Logs));
        Assert.That(new StepsPlace { ground = PathGround.ForestFloor, wood = 0.9f, fromBeach = 200f, tools = true }.Chosen(), Is.EqualTo(StepStuff.Squared));
        Assert.That(new StepsPlace { ground = PathGround.ForestFloor, wood = 0.5f, ledges = 0.7f, fromBeach = 200f }.Chosen(), Is.EqualTo(StepStuff.Slabs));
        Assert.That(new StepsPlace { ground = PathGround.Rock, wood = 0.5f, fromBeach = 200f }.Chosen(), Is.EqualTo(StepStuff.Hewn));
    }

    [Test]
    public void OlderStepsAreMossierAndMoreOfThemSlipped()
    {
        float Moss(float age) => StepsShapes.Of(Laid(StepStuff.Logs, 4, age)).told.Average(c => c.g);
        int Slipped(float age) => Enumerable.Range(0, 20).Sum(seed => Laid(StepStuff.Logs, seed, age).steps.Count(s => s.slipped));
        Assert.That(Moss(1f), Is.GreaterThan(Moss(0.1f) * 2f));
        Assert.That(Slipped(1f), Is.GreaterThan(Slipped(0f)));
    }
}
