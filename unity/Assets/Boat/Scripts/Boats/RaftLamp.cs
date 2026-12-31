using UnityEngine;

// The lamp on the raft's pole, lit (#1656, behind -raft-made): by the hours and the colour of the ship's own lanterns, a light over the whole deck hung a little in from the glass, so the pole beside it does not burn white, and a round glow on the glass that is seen from afar. With -dark-nights it is a lamp and no longer only a light (LampLight): it hangs by itself and swings (LampSwing, by game time), its light falls from it in one cone, with one shadow map for the nearest lamp and none at low detail, lies in the water (SeaLamp), dazzles whoever looks into it (FireLights.Dazzle), and from afar it is a point.
public sealed class RaftLamp : MonoBehaviour
{
    public const float Bright = 2.6f, Reach = 9f, GlowWide = 0.55f, GlowBefore = 0.4f;
    static readonly Vector3 InFromTheGlass = new(-0.35f, -0.25f, 0.5f);
    public static readonly Color GlowColour = new(1f, 0.74f, 0.4f, 0.85f);

    static Material glowing;

    public static Material Glowing => glowing != null ? glowing : glowing = LampGlow.Paint("A lamp's glow", GlowBefore);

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
        var one = LampGlow.Made(hangs != null ? light.transform : transform, "Glow", Glowing, 1);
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
        float shade = mine && LampLight.Shadowed(Settings.Detail) ? LampLight.ShadowAt(away) : 0f;
        light.shadows = shade > 0f ? LightShadows.Soft : LightShadows.None;
        light.shadowStrength = shade;
        if (shade > 0f) FireShadow.Name(light);
        if (mine)
        {
            if (away < SeaLamp.Seen && LampLight.Shadowed(Settings.Detail)) SeaLamp.Hold(light.transform.position, light.intensity);
            else SeaLamp.Drop();
            FireLights.Dazzle(LampLight.Dazzles(eye, cam.transform.forward, light.transform.position));
        }
        if (point != null) Afar(point, glow, eye, light.transform.position, boat.theSky.InScene);
    }

    public static void Afar(ParticleSystem point, Renderer glow, Vector3 eye, Vector3 flame, Sky sky, float burns = 1f)
    {
        float away = (flame - eye).magnitude, bright = away < LampLight.PointFrom ? 1f : LampLight.Point(away, sky.ShapeThrough(away)) * LightsOverSea.Seen(eye, flame);
        glow.enabled = bright > 0f;
        point.transform.localScale = Vector3.one * (LampLight.PointSize(away, GlowWide) / GlowWide);
        LampGlow.Tint(glow, bright * burns);
    }

    float Away(Vector3 eye) => (light.transform.position - eye).magnitude;

    void Darkened()
    {
        if (nearest[0] != this) return;
        nearest[0] = null;
        SeaLamp.Drop();
        FireLights.Dazzle(0f);
    }

    void OnDisable() => Darkened();
}
