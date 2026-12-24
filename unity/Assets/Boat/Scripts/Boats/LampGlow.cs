using UnityEngine;

// The soft glow drawn round a lamp's glass (RaftLamp, ShipLampsShown): still particles that never die, facing the eye, painted with the fires' own flame made round and drawn a little before the glass, and seen through a fog as the village's fire is (Through, #1739), so that a lamp is the last one loses of a friend's boat.
public static class LampGlow
{
    public const float Through = 1f;

    public static Material Paint(string name, float beforeTheGlass)
    {
        var paint = new Material(FireLooks.Flame) { name = name, hideFlags = HideFlags.DontSave };
        paint.SetFloat("_Round", 1f);
        paint.SetFloat("_TowardEye", beforeTheGlass);
        paint.SetFloat("_FogThrough", Through);
        return paint;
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
