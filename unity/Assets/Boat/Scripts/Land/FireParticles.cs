using UnityEngine;

// The particle systems a burning building, a raft and the ship are seen by, made one way and fed by hand: standing still until told, in the world's own space, with a seed of its name and its owner's salt; and the puffs that swell and thin away as they rise (VillagePatches, RaftFlames).
public static class FireParticles
{
    public static ParticleSystem Begun(Transform on, string name, Material material, int most, int salt)
    {
        var go = new GameObject(name);
        go.transform.SetParent(on, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.useAutoRandomSeed = false;
        ps.randomSeed = (uint)(name.Length * 7919 + salt);
        var main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = most;
        main.playOnAwake = false;
        var emission = ps.emission;
        emission.rateOverTime = 0f;
        var shape = ps.shape;
        shape.enabled = false;
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return ps;
    }

    public static ParticleSystem Puffs(Transform on, string name, Material material, int most, float grows, int salt)
    {
        var ps = Begun(on, name, material, most, salt);
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.12f), new GradientAlphaKey(0.6f, 0.6f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var grow = ps.sizeOverLifetime;
        grow.enabled = true;
        grow.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(0.3f, 1f), new Keyframe(1f, grows)));
        ps.Play();
        return ps;
    }
}
