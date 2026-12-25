using NUnit.Framework;
using UnityEngine;

// The spray clouds in a still (B395): a view taken with the clock held lays its puffs from a scatter fixed by the clock and the eye alone, so two takes of one view on one build show the same puffs whatever came before them.
public class SprayCloudsStillTests
{
    [Test]
    public void TheStillsScatterIsFixedByTheClockAndTheEyeAlone()
    {
        var eye = new Vector3(400f, 3f, -12.5f);
        Assert.AreEqual(SprayClouds.StillScatter(2400.0, eye), SprayClouds.StillScatter(2400.0, eye));
        Assert.AreNotEqual(SprayClouds.StillScatter(2400.0, eye), SprayClouds.StillScatter(2401.0, eye));
        Assert.AreNotEqual(SprayClouds.StillScatter(2400.0, eye), SprayClouds.StillScatter(2400.0, eye + Vector3.right));
        Assert.AreNotEqual(0u, SprayClouds.StillScatter(0.0, Vector3.zero), "xorshift never leaves zero");
    }

    [Test]
    public void TwoTakesThrowTheSamePuffsAndTheWindTossesThemAlike()
    {
        var made = new GameObject("Puffs") { hideFlags = HideFlags.HideAndDontSave };
        try
        {
            var puffs = made.AddComponent<ParticleSystem>();
            var emission = puffs.emission;
            emission.enabled = false;
            var noise = puffs.noise;
            noise.enabled = true;
            noise.strength = 3f;
            ParticleSystem.Particle[] first = Taken(puffs), second = Taken(puffs);
            Assert.AreEqual(20, first.Length);
            Assert.AreEqual(20, second.Length);
            for (int i = 0; i < first.Length; i++)
            {
                Assert.AreEqual(first[i].randomSeed, second[i].randomSeed, "a puff's own look");
                Assert.AreEqual(first[i].position, second[i].position, "where the wind tossed it");
            }
        }
        finally
        {
            Object.DestroyImmediate(made);
        }
    }

    static ParticleSystem.Particle[] Taken(ParticleSystem puffs)
    {
        SprayClouds.FromTheStart(puffs, 77u);
        for (int i = 0; i < 20; i++)
        {
            puffs.Emit(new ParticleSystem.EmitParams { position = Vector3.right * i, velocity = Vector3.up, startLifetime = 9f, startSize = 1f }, 1);
            puffs.Simulate(SprayClouds.StillStep, true, false, false);
        }
        var all = new ParticleSystem.Particle[puffs.particleCount];
        puffs.GetParticles(all);
        return all;
    }

    [Test]
    public void AStillIsLaidOverAFixedSpanOfTheSeasTime()
    {
        Assert.AreEqual(3f, SprayClouds.StillStep * SprayClouds.StillSteps, 1e-4f, "as long as the views' settle, so a still shows clouds of every age");
    }
}
