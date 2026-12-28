using UnityEngine;

// The particle systems the ship's burning and leaking patches are seen by (DeckFireShown, SpurtsShown), each made with its own seed and fed by hand: flames stretched along their rise and licking about, smoke that grows as it thins, water spurting in.
public static class PatchParticles
{
    public static Material Smoke()
    {
        var shader = Shader.Find("Boat/Smoke");
        return shader != null ? new Material(shader) { hideFlags = HideFlags.DontSave } : null;
    }

    public static ParticleSystem Made(Transform on, string name, Material material, int most)
    {
        var ps = FireParticles.Begun(on, name, material, most, 3);
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        var root = name.Contains("smoke") ? new Color(0.55f, 0.54f, 0.53f) : Color.white;
        g.SetKeys(new[] { new GradientColorKey(root, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.08f), new GradientAlphaKey(0.6f, 0.5f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var grow = ps.sizeOverLifetime;
        grow.enabled = true;
        grow.size = name.Contains("smoke") ? new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(0.3f, 1.4f), new Keyframe(1f, 2.6f))) : FlameLife.Size;
        ps.Play();
        return ps;
    }

    public static void Flames(ParticleSystem ps)
    {
        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Stretch;
        r.velocityScale = 0.08f;
        r.lengthScale = 1.8f;
        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.55f;
        noise.frequency = 1.6f;
        noise.scrollSpeed = 0.8f;
        noise.quality = ParticleSystemNoiseQuality.Low;
        var fade = ps.colorOverLifetime;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.92f, 0.62f), 0f), new GradientColorKey(new Color(1f, 0.55f, 0.15f), 0.3f), new GradientColorKey(new Color(0.75f, 0.18f, 0.05f), 0.75f), new GradientColorKey(new Color(0.3f, 0.06f, 0.02f), 1f) },
            FlameLife.Fades);
        fade.color = g;
        var grow = ps.sizeOverLifetime;
        grow.size = FlameLife.Size;
    }
}
