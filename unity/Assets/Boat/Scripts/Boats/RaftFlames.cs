using System.Collections.Generic;
using UnityEngine;

// The rafts' fires seen (#1592), made the first time one burns: flames where the patches burn, smoke where they warm, a puff of steam where water puts one out, the village's own sooty column of smoke that carries far by day, and by night a light on the deck, on the sea and a round glow that never shrinks to nothing with distance, so a friend ashore sees it. Drawn the same on every machine from the shared patches.
public sealed class RaftFlames
{
    public const float FlameWide = 0.75f, FlameHigh = 1.15f, FlameLasts = 0.9f, ColumnPuffs = 6f, ColumnSize = 2.2f, GlowLeast = 2.4f, GlowByDistance = 0.012f, GlowLasts = 0.2f, Leans = 0.05f;
    public const int FlamesMost = 400, FlamesATick = 26, SmokesATick = 8;

    readonly Transform root;
    readonly ParticleSystem flames, smoke, glow;
    ParticleSystem column;
    readonly Light light;
    bool columnAsked, lights;
    float columnOwed;
    int tick;
    int burning, smokes;
    Vector3 sum, top;
    Vector4 farHeld;

    public RaftFlames(Transform parent)
    {
        root = new GameObject("Raft fires").transform;
        root.SetParent(parent, false);
        flames = Particles("Raft flames", FireOption.For(Village.Instance != null ? Village.Instance.FlameMaterial : null, "ship"), FlamesMost, 0.1f);
        FireOption.Streams(flames.GetComponent<ParticleSystemRenderer>());
        FireOption.Masses(flames);
        smoke = Particles("Raft smoke", FireLooks.Smoke != null ? new Material(FireLooks.Smoke) { hideFlags = HideFlags.DontSave } : null, 300, 2.4f);
        Material round = null;
        if (FireLooks.Flame != null)
        {
            round = new Material(FireLooks.Flame) { name = "A raft fire's glow", hideFlags = HideFlags.DontSave };
            round.SetFloat("_Round", 1f);
        }
        glow = Particles("Raft fire's glow", round, 8, 1f);
        var go = new GameObject("Raft fire's light");
        go.transform.SetParent(root, false);
        light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.5f, 0.18f);
        light.shadows = LightShadows.None;
        light.enabled = false;
    }

    ParticleSystem Particles(string name, Material material, int most, float grows)
    {
        var go = new GameObject(name);
        go.transform.SetParent(root, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.useAutoRandomSeed = false;
        ps.randomSeed = (uint)(name.Length * 7919 + 11);
        var main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = most;
        main.playOnAwake = false;
        var emission = ps.emission;
        emission.rateOverTime = 0f;
        var shape = ps.shape;
        shape.enabled = false;
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.12f), new GradientAlphaKey(0.6f, 0.6f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var grow = ps.sizeOverLifetime;
        grow.enabled = true;
        grow.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(0.3f, 1f), new Keyframe(1f, grows)));
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = material;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        ps.Play();
        return ps;
    }

    public void Begin()
    {
        tick++;
        burning = smokes = 0;
        sum = Vector3.zero;
        top = Vector3.down * 1e6f;
    }

    public void Draw(BurningThing thing, bool[] burned, Vector3 wind)
    {
        var set = thing.set;
        int stride = Mathf.Max(1, set.BurningCount * 2 / FlamesATick);
        var ep = new ParticleSystem.EmitParams();
        for (int i = 0; i < set.Count; i++)
        {
            var at = thing.now[i];
            bool burns = set.Burning(i);
            if (burned[i] && !burns && !set.BurntThrough(i)) Puff(at, true, wind, ep);
            burned[i] = burns;
            uint h = (uint)(i * 2654435761u) ^ (uint)(tick * 40503);
            if (!burns)
            {
                if (smokes < SmokesATick && ((i + tick) & 7) == 0 && (set.Smokes(i) || set.Steams(i)))
                {
                    smokes++;
                    Puff(at, set.Steams(i), wind, ep);
                }
                continue;
            }
            burning++;
            sum += at;
            if (at.y > top.y) top = at;
            if ((burning + tick) % stride != 0) continue;
            float u = (h & 1023) / 1023f, v = ((h >> 10) & 1023) / 1023f, k = ((h >> 20) & 1023) / 1023f, size = Mathf.Lerp(0.5f, 1f, Mathf.InverseLerp(0.25f, 0.5f, set.SizeOf(i)));
            ep.position = at + new Vector3(u - 0.5f, 0.1f, v - 0.5f) * 0.25f;
            ep.velocity = Vector3.up * (0.4f + 0.4f * k) + Vector3.ClampMagnitude(wind * Leans, 0.5f);
            ep.startSize3D = new Vector3(FlameWide * size * (0.8f + 0.4f * u), FlameHigh * size * (0.8f + 0.5f * k), 1f);
            ep.startLifetime = FlameLasts * (0.8f + 0.4f * v);
            ep.startColor = Color.white;
            flames.Emit(ep, 1);
        }
    }

    void Puff(Vector3 at, bool steam, Vector3 wind, ParticleSystem.EmitParams ep)
    {
        ep.position = at + Vector3.up * 0.2f;
        ep.velocity = Vector3.up * 1.1f + Vector3.ClampMagnitude(wind * 0.25f, 2f);
        ep.startSize = steam ? 0.55f : 0.8f;
        ep.startLifetime = steam ? 1.6f : 4f;
        ep.startColor = steam ? new Color(0.95f, 0.95f, 0.95f, 0.65f) : new Color(0.3f, 0.28f, 0.26f, 0.8f);
        smoke.Emit(ep, 1);
    }

    public void End(float seconds, float daylight)
    {
        if (burning == 0)
        {
            Out();
            return;
        }
        var middle = sum / burning;
        float grown = Mathf.Clamp01(burning / 30f), night = 1f - daylight;
        light.enabled = true;
        light.transform.position = middle + Vector3.up * 0.8f;
        light.intensity = Mathf.Lerp(1.2f, 3.5f, grown);
        light.range = Mathf.Lerp(7f, 18f, grown);
        lights = PatchesShown.Instance is not { Burning: > 0 };
        if (lights) FireLights.Hold(FireLights.Ship, light.transform.position, light.range * 1.4f, light.color, light.intensity * 1.5f);
        if (FireLooks.Far == Vector4.zero || FireLooks.Far == farHeld)
        {
            farHeld = new Vector4(middle.x, middle.y, middle.z, Mathf.Lerp(0.4f, 1.1f, grown));
            FireLooks.Far = farHeld;
        }
        var cam = Camera.main;
        float far = cam != null ? Vector3.Distance(cam.transform.position, middle) : 0f;
        var ep = new ParticleSystem.EmitParams
        {
            position = middle,
            velocity = Vector3.zero,
            startSize = Mathf.Max(GlowLeast, far * GlowByDistance) * Mathf.Lerp(0.6f, 1.2f, grown),
            startLifetime = GlowLasts,
            startColor = new Color(1f, 0.55f, 0.22f, Mathf.Lerp(0.12f, 0.6f, night)),
        };
        glow.Emit(ep, 1);
        Column(middle, grown, seconds);
    }

    void Column(Vector3 middle, float grown, float seconds)
    {
        if (!columnAsked)
        {
            columnAsked = true;
            if (Village.Instance != null) column = Village.Instance.BuildingSmoke();
        }
        if (column == null) return;
        columnOwed += ColumnPuffs * Mathf.Lerp(0.4f, 1f, grown) * seconds;
        while (columnOwed >= 1f)
        {
            columnOwed -= 1f;
            var ep = new ParticleSystem.EmitParams
            {
                position = new Vector3(middle.x, top.y + 0.6f, middle.z),
                startSize = ColumnSize * Mathf.Lerp(0.7f, 1.2f, grown),
                startColor = Color.white,
            };
            column.Emit(ep, 1);
        }
    }

    public void Out()
    {
        if (!light.enabled) return;
        light.enabled = false;
        columnOwed = 0f;
        if (lights) FireLights.Drop(FireLights.Ship);
        lights = false;
        if (FireLooks.Far == farHeld) FireLooks.Far = Vector4.zero;
        farHeld = Vector4.zero;
    }
}
