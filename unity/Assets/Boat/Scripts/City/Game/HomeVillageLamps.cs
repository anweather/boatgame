using System.Collections.Generic;
using UnityEngine;

// The home village's lamps lit from dusk to dawn (-home-village-made): a round glow on every one, all of them one draw, and a light of Unity's own at the few nearest the eye, each fading out as the next lamp comes as near, so none of them jumps as one walks by. Handed when each burns (Hang's burns, asked every AsksEvery seconds), only those that do are drawn and give light, so they can be lit one after another. Another place hangs its own the same way (SmallPlaceShown), lit by its own hour (litBy) and, but for its landing's, only for an eye within so many metres of one (within).
public sealed class HomeVillageLamps : MonoBehaviour
{
    public const int Lights = 6;
    public const float Bright = 1.6f, Reach = 7f, GlowWide = 3.4f, GlowBefore = 0.3f, Drawn = 60f, AsksEvery = 0.5f;
    static readonly Color Light = CityNights.HomeLamp, GlowColour = new(1f, 0.7f, 0.36f, 0.8f);

    readonly List<(Vector3 at, float wide)> lamps = new();
    readonly Light[] lights = new Light[Lights];
    readonly int[] nearest = new int[Lights + 1];
    readonly float[] away = new float[Lights + 1];
    ParticleSystemRenderer glow;
    ParticleSystem glows;
    System.Func<int, bool> burns;
    bool[] lit;
    float nextAsk;

    public float within = float.PositiveInfinity, bright = Bright;
    public System.Func<bool> litBy;

    public int Count => lamps.Count;
    public bool Lit => Asked();

    public static HomeVillageLamps Hang(Transform root, IEnumerable<(Vector3 at, float wide)> lamps, System.Func<int, bool> burns = null)
    {
        var go = new GameObject("Lamps");
        go.transform.SetParent(root, false);
        var made = go.AddComponent<HomeVillageLamps>();
        made.lamps.AddRange(lamps);
        made.burns = burns;
        made.lit = new bool[made.lamps.Count];
        if (burns == null) System.Array.Fill(made.lit, true);
        for (int i = 0; i < Lights; i++)
        {
            var light = new GameObject("Lamp's light").AddComponent<Light>();
            light.transform.SetParent(go.transform, false);
            light.type = LightType.Point;
            light.color = Light;
            light.range = Reach;
            light.shadows = LightShadows.None;
            light.enabled = false;
            GroundLampsLit.Hang(light);
            made.lights[i] = light;
        }
        return made;
    }

    void Glow()
    {
        if (glow != null || FireLooks.Flame == null || lamps.Count == 0) return;
        var go = new GameObject("Glows");
        go.transform.SetParent(transform, false);
        var all = go.AddComponent<ParticleSystem>();
        all.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = all.main;
        main.playOnAwake = false;
        main.startLifetime = float.PositiveInfinity;
        main.startSpeed = 0f;
        main.startColor = GlowColour;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = lamps.Count;
        var emission = all.emission;
        emission.enabled = false;
        var shape = all.shape;
        shape.enabled = false;
        glows = all;
        Emitted();
        glow = go.GetComponent<ParticleSystemRenderer>();
        glow.renderMode = ParticleSystemRenderMode.Billboard;
        var look = new Material(FireLooks.Flame) { name = "A lamp's glow", hideFlags = HideFlags.DontSave };
        look.SetFloat("_Round", 1f);
        look.SetFloat("_TowardEye", GlowBefore);
        glow.sharedMaterial = look;
        glow.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    FireAfar afar;
    Vector3 highest;
    bool seenAfar;

    public void SeenAfar()
    {
        if (!DarkNights.Switched || lamps.Count == 0) return;
        seenAfar = true;
        highest = lamps[0].at;
        foreach (var (at, _) in lamps) if (at.y > highest.y) highest = at;
    }

    void Afar(bool burns, Camera cam)
    {
        if (!seenAfar || cam == null || Village.Instance is not { FlameMaterial: { } flame } || SkyInScene.Handed.InScene is not { } sky) return;
        if (afar == null) afar = FireAfar.Hang(transform, highest, flame);
        afar.Show(burns, highest, cam.transform, sky, (float)(GameClock.Now % 1000.0));
    }

    void Emitted()
    {
        glows.Clear();
        for (int k = 0; k < lamps.Count; k++)
            if (lit[k]) glows.Emit(new ParticleSystem.EmitParams { position = lamps[k].at, startSize = lamps[k].wide * GlowWide, startLifetime = float.PositiveInfinity, velocity = Vector3.zero }, 1);
    }

    bool Asked()
    {
        if (burns == null) return litBy != null ? litBy() : Village.Instance != null && Village.Instance.Lit;
        if (GameClock.Reached(nextAsk))
        {
            nextAsk = GameClock.Next(AsksEvery);
            bool changed = false;
            for (int k = 0; k < lit.Length; k++)
            {
                bool now = burns(k);
                changed |= now != lit[k];
                lit[k] = now;
            }
            if (changed && glows != null) Emitted();
        }
        return System.Array.IndexOf(lit, true) >= 0;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("HomeVillageLamps.LateUpdate");
        bool any = Asked();
        var cam = Camera.main;
        Afar(any, cam);
        int near = any && cam != null ? Nearest(cam.transform.position) : 0;
        if (near > 0 && away[0] > within) (near, any) = (0, false);
        if (any) Glow();
        if (glow != null) glow.enabled = any;
        for (int i = 0; i < Lights; i++)
        {
            float share = i < near ? 1f - away[i] / Mathf.Min(Drawn, near > Lights ? away[Lights] : Drawn) : 0f;
            lights[i].enabled = share > 0.01f;
            if (!lights[i].enabled) continue;
            float t = (float)(GameClock.Now % 1000.0) + nearest[i] * 1.7f;
            lights[i].transform.position = lamps[nearest[i]].at + Vector3.down * 0.25f;
            lights[i].intensity = bright * Mathf.Min(1f, share * 3f) * (0.93f + 0.04f * Mathf.Sin(t * 5.3f) + 0.03f * Mathf.Sin(t * 13.1f));
        }
    }

    int Nearest(Vector3 eye)
    {
        int found = 0;
        for (int k = 0; k < lamps.Count; k++)
        {
            if (!lit[k]) continue;
            float d = (lamps[k].at - eye).magnitude;
            int slot = found < nearest.Length ? found++ : nearest.Length;
            if (slot == nearest.Length && d >= away[slot - 1]) continue;
            if (slot == nearest.Length) slot--;
            while (slot > 0 && away[slot - 1] > d)
            {
                away[slot] = away[slot - 1];
                nearest[slot] = nearest[slot - 1];
                slot--;
            }
            away[slot] = d;
            nearest[slot] = k;
        }
        return found;
    }
}
