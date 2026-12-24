using UnityEngine;

// The particle systems a grass fire is drawn with (I26b), made with a fixed random seed each and emitted by hand (ValleyFlames): the flames' and the smoke's (Particles) and the tall smoke columns' (Columns); and the material each is dressed in once the fire's shaders are found.
public static class ValleyFireParts
{
    const float ColumnLong = 3f, FlameScreenMost = 0.04f, FlameCover = 0.35f, FrontPivot = 0.44f, FrontScreenMost = 0.35f;
    const int FlamesQueue = 3010, ColumnsMost = 90;

    static ParticleSystem Begun(Transform parent, string name, int most, uint seed)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.useAutoRandomSeed = false;
        ps.randomSeed = seed;
        var main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = most;
        main.playOnAwake = false;
        var emission = ps.emission;
        emission.rateOverTime = 0f;
        var shape = ps.shape;
        shape.enabled = false;
        return ps;
    }

    public static ParticleSystem Particles(Transform parent, string name, int most, bool isSmoke)
    {
        var ps = Begun(parent, name, most, (uint)(name.Length * 7919 + 3));
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        if (isSmoke)
            g.SetKeys(new[] { new GradientColorKey(new Color(0.62f, 0.6f, 0.58f), 0f), new GradientColorKey(new Color(0.88f, 0.87f, 0.85f), 0.3f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.9f, 0.08f), new GradientAlphaKey(0.7f, 0.35f), new GradientAlphaKey(0.3f, 0.75f), new GradientAlphaKey(0f, 1f) });
        else
            g.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.92f, 0.62f), 0f), new GradientColorKey(new Color(1f, 0.55f, 0.15f), 0.3f), new GradientColorKey(new Color(0.75f, 0.18f, 0.05f), 0.75f), new GradientColorKey(new Color(0.3f, 0.06f, 0.02f), 1f) },
                FlameLife.Fades);
        fade.color = g;
        var grow = ps.sizeOverLifetime;
        grow.enabled = true;
        grow.size = isSmoke
            ? new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(0.3f, 1.6f), new Keyframe(1f, 3.4f)))
            : FlameLife.Size;
        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        if (!isSmoke)
        {
            r.renderMode = ParticleSystemRenderMode.Stretch;
            r.velocityScale = 0.04f;
            r.lengthScale = 1.5f;
            r.maxParticleSize = FlameScreenMost;
            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = 0.6f;
            noise.frequency = 1.2f;
            noise.scrollSpeed = 0.8f;
            noise.quality = ParticleSystemNoiseQuality.Low;
        }
        ps.Play();
        return ps;
    }

    public static ParticleSystem Columns(Transform parent)
    {
        var ps = Begun(parent, "Valley smoke columns", ColumnsMost, 71);
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0.8f, 0.6f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var grow = ps.sizeOverLifetime;
        grow.enabled = true;
        grow.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(1f, 1.6f)));
        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.renderMode = ParticleSystemRenderMode.Stretch;
        r.velocityScale = 0f;
        r.lengthScale = ColumnLong;
        ps.Play();
        return ps;
    }

    static bool Dressed(ParticleSystem ps, Shader shader)
    {
        var r = ps.GetComponent<ParticleSystemRenderer>();
        if (r.sharedMaterial != null || shader == null) return false;
        r.sharedMaterial = new Material(shader) { hideFlags = HideFlags.DontSave };
        return true;
    }

    public static void Flames(ParticleSystem ps, string kind)
    {
        if (!Dressed(ps, FireLooks.Flame)) return;
        var r = ps.GetComponent<ParticleSystemRenderer>();
        var material = r.sharedMaterial;
        material.SetFloat("_Cover", FlameCover);
        material.renderQueue = FlamesQueue;
        r.sharedMaterial = FireOption.For(material, kind);
        FireOption.Streams(r);
        var main = ps.main;
        main.startSize3D = true;
        r.maxParticleSize = FrontScreenMost;
        r.pivot = new Vector3(0f, FrontPivot, 0f);
    }

    public static void Smoke(ParticleSystem ps, string how)
    {
        if (!Dressed(ps, FireLooks.Smoke)) return;
        var material = ps.GetComponent<ParticleSystemRenderer>().sharedMaterial;
        material.SetFloat(how, 1f);
        material.SetFloat("_LitLow", 1f);
    }
}
