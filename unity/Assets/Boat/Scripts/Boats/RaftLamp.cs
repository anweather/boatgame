using UnityEngine;

// The lamp on the raft's pole, lit (#1656, behind -raft-made): by the hours and the colour of the ship's own lanterns, a light over the whole deck hung a little in from the glass, so the pole beside it does not burn white, and a round glow on the glass that is seen from afar.
public sealed class RaftLamp : MonoBehaviour
{
    public const float Bright = 2.6f, Reach = 9f, GlowWide = 0.55f, GlowBefore = 0.4f;
    static readonly Vector3 InFromTheGlass = new(-0.35f, -0.25f, 0.5f);
    static readonly Color GlowColour = new(1f, 0.74f, 0.4f, 0.85f);

    static Material glowing;

    Boat boat;
    Light light;
    ParticleSystemRenderer glow;

    public static bool LitAt(float hour) => hour > ShipLook.LampFrom || hour < ShipLook.LampTo;

    public static void Hang(Transform root, Boat boat)
    {
        var go = new GameObject("Lamp's light");
        go.transform.SetParent(root, false);
        go.transform.localPosition = RaftMade.LampAt;
        var lamp = go.AddComponent<RaftLamp>();
        lamp.boat = boat;
        var shines = new GameObject("Light");
        shines.transform.SetParent(go.transform, false);
        shines.transform.localPosition = InFromTheGlass;
        lamp.light = shines.AddComponent<Light>();
        lamp.light.type = LightType.Point;
        lamp.light.color = ShipLook.LampColour;
        lamp.light.range = Reach;
        lamp.light.shadows = LightShadows.None;
        lamp.light.enabled = false;
    }

    void Glow()
    {
        if (glow != null || FireLooks.Flame == null) return;
        if (glowing == null)
        {
            glowing = new Material(FireLooks.Flame) { name = "A lamp's glow", hideFlags = HideFlags.DontSave };
            glowing.SetFloat("_Round", 1f);
            glowing.SetFloat("_TowardEye", GlowBefore);
        }
        var go = new GameObject("Glow");
        go.transform.SetParent(transform, false);
        var one = go.AddComponent<ParticleSystem>();
        one.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = one.main;
        main.playOnAwake = false;
        main.startLifetime = float.PositiveInfinity;
        main.startSpeed = 0f;
        main.startSize = GlowWide;
        main.startColor = GlowColour;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = 1;
        var emission = one.emission;
        emission.enabled = false;
        var shape = one.shape;
        shape.enabled = false;
        one.Emit(1);
        glow = go.GetComponent<ParticleSystemRenderer>();
        glow.renderMode = ParticleSystemRenderMode.Billboard;
        glow.sharedMaterial = glowing;
        glow.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("RaftLamp.LateUpdate");
        light.enabled = boat != null && !boat.Stowed && boat.theSky.Here && LitAt(boat.theSky.Hour);
        if (light.enabled) Glow();
        if (glow != null) glow.enabled = light.enabled;
        if (!light.enabled) return;
        float t = (float)(GameClock.Now % 1000.0);
        light.intensity = Bright * (0.92f + 0.05f * Mathf.Sin(t * 7.1f) + 0.03f * Mathf.Sin(t * 17.3f));
    }
}
