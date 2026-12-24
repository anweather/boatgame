using UnityEngine;

// The camp's lamp (FirstLamp) off its stick by night, wherever it is before it hangs on the raft's pole: in a hand, on the sand by the frame, on a deck. One light with no shadow at any detail, held for the ground as the nearest fires are (FireLights), a soft glow on its glass, and with -dark-nights a point from afar as the raft's lamp is, so that whoever stays behind sees who carries it, its light in the water one wades in (SeaLamp) and its glare in the eye of whoever looks at it (LampLight.Dazzles). It looks the same as on the pole (Draw).
public sealed class FoundLampLight : MonoBehaviour
{
    public const float Reach = 9f, InTheSea = 0.35f;

    Loose thing;
    Light shines;
    ParticleSystem point;
    ParticleSystemRenderer glow;
    Vector3 stick;
    bool lit;

    public static void Draw(Transform lamp)
    {
        RaftMadeShown.HangLamp(lamp, -RaftMade.LampAt);
        lamp.gameObject.AddComponent<FoundLampLight>();
    }

    void Start()
    {
        thing = GetComponent<Loose>();
        var cay = Castaway.Instance != null ? IslandPlan.Wreck(Castaway.Instance.seed) : null;
        stick = cay?.cay != null ? FirstLamp.PlaceOn(cay) : Vector3.positiveInfinity;
    }

    void Made()
    {
        var go = new GameObject("Light");
        go.transform.SetParent(transform, false);
        shines = go.AddComponent<Light>();
        shines.type = LightType.Point;
        shines.color = LampLight.Warm;
        shines.range = LampLight.Reach;
        shines.shadows = LightShadows.None;
        if (FireLooks.Flame == null) return;
        point = LampGlow.Made(transform, "Glow", RaftLamp.Glowing, 1);
        var main = point.main;
        main.startSize = RaftLamp.GlowWide;
        main.startColor = RaftLamp.GlowColour;
        point.Emit(1);
        glow = point.GetComponent<ParticleSystemRenderer>();
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("FoundLampLight.LateUpdate");
        var sky = SkyInScene.Handed;
        bool burns = thing != null && sky.Here && RaftLamp.LitAt(sky.Hour) && FirstLamp.HasLeft(stick, transform.position);
        if (burns != lit) Turn(burns);
        if (!lit) return;
        float bright = LampLight.Bright * LampLight.Flicker((float)(GameClock.Now % 1000.0));
        shines.intensity = bright;
        FireLights.Hold(FireLights.Lamp, transform.position, Reach, LampLight.Warm, bright, 1f, 0f);
        if (!DarkNights.Switched || Camera.main is not { } cam) return;
        var eye = cam.transform.position;
        if (point != null) LampGlow.Afar(point, glow, eye, transform.position, sky.InScene);
        FireLights.Dazzle(LampLight.Dazzles(eye, cam.transform.forward, transform.position));
        if (LampLight.Shadowed(Settings.Detail) && (transform.position - eye).magnitude < SeaLamp.Seen) SeaLamp.Hold(transform.position, bright * InTheSea);
        else SeaLamp.Drop();
    }

    void Turn(bool on)
    {
        lit = on;
        if (on && shines == null) Made();
        shines.enabled = on;
        if (glow != null) glow.enabled = on;
        if (on) return;
        FireLights.Drop(FireLights.Lamp);
        FireLights.Dazzle(0f);
        SeaLamp.Drop();
    }

    void OnDisable()
    {
        if (lit) Turn(false);
    }
}
