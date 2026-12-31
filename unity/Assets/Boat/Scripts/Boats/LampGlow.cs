using UnityEngine;

// The soft glow drawn round a lamp's glass (RaftLamp, ShipLampsShown): still particles that never die, facing the eye, painted with the fires' own flame made round and drawn a little before the glass.
public static class LampGlow
{
    public static Material Paint(string name, float beforeTheGlass)
    {
        var paint = new Material(FireLooks.Flame) { name = name, hideFlags = HideFlags.DontSave };
        paint.SetFloat("_Round", 1f);
        paint.SetFloat("_TowardEye", beforeTheGlass);
        return paint;
    }

    static readonly int TintId = Shader.PropertyToID("_Tint");

    public static void Tint(Renderer glow, float bright)
    {
        var block = new MaterialPropertyBlock();
        block.SetColor(TintId, new Color(1f, 1f, 1f, bright));
        glow.SetPropertyBlock(block);
    }

    public static void Afar(ParticleSystem point, Renderer glow, Vector3 eye, Vector3 flame, Sky sky, float burns = 1f)
    {
        float away = (flame - eye).magnitude, bright = away < LampLight.PointFrom ? 1f : LampLight.Point(away, sky.ShapeThrough(away)) * LightsOverSea.Seen(eye, flame);
        glow.enabled = bright > 0f;
        point.transform.localScale = Vector3.one * (LampLight.PointSize(away, RaftLamp.GlowWide) / RaftLamp.GlowWide);
        Tint(glow, bright * burns);
    }

    public static ParticleSystem Made(Transform root, string name, Material paint, int most)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root, false);
        var glows = go.AddComponent<ParticleSystem>();
        glows.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = glows.main;
        main.playOnAwake = false;
        main.startLifetime = float.PositiveInfinity;
        main.startSpeed = 0f;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = most;
        var emission = glows.emission;
        emission.enabled = false;
        var shape = glows.shape;
        shape.enabled = false;
        var drawn = go.GetComponent<ParticleSystemRenderer>();
        drawn.renderMode = ParticleSystemRenderMode.Billboard;
        drawn.sharedMaterial = paint;
        drawn.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return glows;
    }
}
