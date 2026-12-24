using UnityEngine;

// The lamp on the raft's pole, lit (#1656, behind -raft-made): by the hours and the colour of the ship's own lanterns, a light over the whole deck hung a little in from the glass, so the pole beside it does not burn white, and a round glow on the glass that is seen from afar. With -dark-nights it is a lamp and no longer only a light (LampLight): it hangs by itself and swings (LampSwing, by game time), its light falls from it in one cone, with one shadow map for the nearest lamp and none at low detail, lies in the water (SeaLamp), dazzles whoever looks into it (FireLights.Dazzle), and from afar it is a point.
public sealed class RaftLamp : MonoBehaviour
{
    public const float Bright = 2.6f, Reach = 9f, GlowWide = 0.55f, GlowBefore = 0.4f;
    static readonly Vector3 InFromTheGlass = new(-0.35f, -0.25f, 0.5f);
    static readonly Color GlowColour = new(1f, 0.74f, 0.4f, 0.85f);

    static Material glowing;

    Boat boat;
    Light light;
    ParticleSystemRenderer glow;
    ParticleSystem point;
    Transform hangs;
    LampSwing swing = LampSwing.Still;

    static readonly RaftLamp[] nearest = new RaftLamp[1];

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
        if (DarkNights.Switched) lamp.HungByItself(go.transform, shines.transform);
    }

    void HungByItself(Transform here, Transform shines)
    {
        here.localPosition = RaftMade.LampHook;
        hangs = new GameObject("Lamp, hung").transform;
        hangs.SetParent(here, false);
        RaftMadeShown.HangLamp(hangs, -RaftMade.LampHook);
        shines.SetParent(hangs, false);
        shines.localPosition = RaftMade.LampAt - RaftMade.LampHook;
        light.type = LightType.Spot;
        light.color = LampLight.Warm;
        light.range = LampLight.Reach;
        light.spotAngle = LampLight.ConeWide;
        light.innerSpotAngle = LampLight.ConeWhole;
        light.shadowNearPlane = LampLight.ShadowFrom;
    }

    void Glow()
    {
        if (glow != null || FireLooks.Flame == null) return;
        if (glowing == null) glowing = LampGlow.Paint("A lamp's glow", GlowBefore);
        var one = LampGlow.Made(hangs != null ? light.transform : transform, "Glow", glowing, 1);
        var main = one.main;
        main.startSize = GlowWide;
        main.startColor = GlowColour;
        one.Emit(1);
        point = one;
        glow = one.GetComponent<ParticleSystemRenderer>();
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("RaftLamp.LateUpdate");
        light.enabled = boat != null && !boat.Stowed && boat.theSky.Here && LitAt(boat.theSky.Hour);
        if (light.enabled) Glow();
        if (glow != null) glow.enabled = light.enabled;
        if (hangs != null) swing.Move(transform.position, GameClock.Step);
        if (!light.enabled)
        {
            Darkened();
            return;
        }
        float t = (float)(GameClock.Now % 1000.0);
        if (hangs != null)
        {
            Burns(t);
            return;
        }
        light.intensity = Bright * (0.92f + 0.05f * Mathf.Sin(t * 7.1f) + 0.03f * Mathf.Sin(t * 17.3f));
    }

    void Burns(float t)
    {
        hangs.rotation = swing.Turn * transform.rotation;
        light.transform.rotation = Quaternion.LookRotation(transform.TransformDirection(LampLight.Aim), transform.up);
        light.intensity = LampLight.Bright * LampLight.Flicker(t);
        var cam = Camera.main;
        if (cam == null) return;
        var eye = cam.transform.position;
        float away = Away(eye);
        if (nearest[0] == null || away < nearest[0].Away(eye)) nearest[0] = this;
        bool mine = nearest[0] == this;
        light.shadows = mine && LampLight.Shadowed(Settings.Detail) ? LightShadows.Soft : LightShadows.None;
        if (mine)
        {
            if (away < SeaLamp.Seen && LampLight.Shadowed(Settings.Detail)) SeaLamp.Hold(light.transform.position, light.intensity);
            else SeaLamp.Drop();
            FireLights.Dazzle(LampLight.Dazzles(eye, cam.transform.forward, light.transform.position));
        }
        Afar(eye, away);
    }

    float Away(Vector3 eye) => (light.transform.position - eye).magnitude;

    void Afar(Vector3 eye, float away)
    {
        if (point == null) return;
        float bright = away < LampLight.PointFrom ? 1f : LampLight.Point(away, boat.theSky.InScene.ShapeThrough(away)) * LightsOverSea.Seen(eye, light.transform.position);
        glow.enabled = bright > 0f;
        point.transform.localScale = Vector3.one * (LampLight.PointSize(away, GlowWide) / GlowWide);
        LampGlow.Tint(glow, bright);
    }

    void Darkened()
    {
        if (nearest[0] != this) return;
        nearest[0] = null;
        SeaLamp.Drop();
        FireLights.Dazzle(0f);
    }

    void OnDisable() => Darkened();
}
