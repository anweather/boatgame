using System.Collections.Generic;
using UnityEngine;

// The village's fire: the flames, the sparks, the burning wood under them, the smoke carried by the wind, the torches' glow in fog and the nearest fires handed to the sea (Village).
public partial class Village
{
    BonfireLight bonfire = BonfireLight.TightPool;

    void AddFire(Vector3 at, float size)
    {
        bonfire = VillageHomes.Laid?.Bonfire ?? BonfireLight.TightPool;
        var (light, ps) = Flames("Fire", at, size, bonfire.up);
        light.color = bonfire.colour;
        light.range = bonfire.reach * Mathf.Sqrt(size);
        FireShadow.Cast(light, stands: true);
        licks = FireOption.Licks(transform, at - Vector3.up * FireOption.BonfireLow, flameMaterial, "bonfire", size, (uint)(seed * 3571 + 7));
        sparks = Sparks(at + Vector3.up * 0.4f, size);
        fires.Add((light, ps, size));
    }

    public (Light light, ParticleSystem flames, ParticleSystem licks) GatheringFire(Transform under, Vector3 at, float size)
    {
        var how = BonfireLight.WholeGathering;
        var (light, ps) = Flames("Fire", at, size, how.up, under);
        light.color = how.colour;
        light.range = how.reach * Mathf.Sqrt(size);
        FireShadow.Cast(light);
        return (light, ps, FireOption.Licks(under, at - Vector3.up * FireOption.BonfireLow, flameMaterial, "bonfire", size, (uint)(seed * 3571 + 71)));
    }

    Material wood0, bed;
    static readonly int BurningId = Shader.PropertyToID("_Burning"), BedAtId = Shader.PropertyToID("_BedAt"), BedId = Shader.PropertyToID("_Bed");
    public const float BedWide = 0.62f;

    void Burns(Vector3 middle, List<Transform> fuel)
    {
        if (coals == null) return;
        var bedAt = new Vector4(middle.x, middle.y, middle.z, BedWide);
        wood0 = new Material(coals) { hideFlags = HideFlags.DontSave, name = "Charred wood" };
        wood0.SetVector(BedAtId, bedAt);
        foreach (var f in fuel)
            if (f != null && f.GetComponent<MeshRenderer>() is { } r) r.sharedMaterial = wood0;
        bed = new Material(coals) { hideFlags = HideFlags.DontSave, name = "Coals" };
        bed.SetFloat(BedId, 1f);
        bed.SetVector(BedAtId, bedAt);
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "Coals";
        BuildingKit.Drop(quad.GetComponent<Collider>());
        quad.transform.SetParent(transform, false);
        quad.transform.SetPositionAndRotation(middle + Vector3.up * 0.06f, Quaternion.Euler(90f, 0f, 0f));
        quad.transform.localScale = Vector3.one * (BedWide * 2.2f);
        var qr = quad.GetComponent<MeshRenderer>();
        qr.sharedMaterial = bed;
        qr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    public const float FlameCover = 0.35f;
    public const int FlamesQueue = 3010;
    public const float SparksRate = 60f, EmberLeast = 0.012f, EmberMost = 0.028f;

    public static float Flicker(float t, int i) => VillageLights.Flicker(t, i);

    ParticleSystem sparks, licks;

    ParticleSystem Sparks(Vector3 at, float size)
    {
        var go = new GameObject("Sparks");
        go.transform.SetParent(transform, false);
        go.transform.position = at;
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.useAutoRandomSeed = false;
        ps.randomSeed = (uint)(seed * 6271 + 9);
        var main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 2.4f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f * size, 4.5f * size);
        main.startSize = new ParticleSystem.MinMaxCurve(EmberLeast, EmberMost);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.97f, 0.85f), new Color(1f, 0.8f, 0.5f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 260;
        main.gravityModifier = -0.05f;
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        var emission = ps.emission;
        emission.rateOverTime = SparksRate;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 14f;
        shape.radius = 0.45f * size;
        shape.rotation = new Vector3(-90f, 0f, 0f);
        var drag = ps.limitVelocityOverLifetime;
        drag.enabled = true;
        drag.drag = 0.6f;
        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 1.6f;
        noise.frequency = 1.3f;
        noise.octaveCount = 2;
        noise.scrollSpeed = 0.6f;
        noise.quality = ParticleSystemNoiseQuality.Low;
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.95f, 0.8f), 0f), new GradientColorKey(new Color(1f, 0.6f, 0.2f), 0.5f), new GradientColorKey(new Color(0.8f, 0.2f, 0.05f), 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.9f, 0.5f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Stretch;
        r.velocityScale = 0.012f;
        r.lengthScale = 1f;
        r.sharedMaterial = glowMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return ps;
    }

    (Light light, ParticleSystem flames) Flames(string name, Vector3 at, float size, float lightUp = 0f, Transform under = null)
    {
        var go = new GameObject(name);
        go.transform.SetParent(under != null ? under : transform, false);
        go.transform.position = at;
        var lit = new GameObject(name + " light");
        lit.transform.SetParent(go.transform, false);
        lit.transform.localPosition = Vector3.up * lightUp;
        var light = lit.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.56f, 0.22f);
        light.range = 22f * Mathf.Sqrt(size);
        light.shadows = LightShadows.None;
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.useAutoRandomSeed = false;
        ps.randomSeed = (uint)(seed * 7919 + fires.Count + hearths.Count * 131 + 1);
        var main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.95f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.9f * size, 1.9f * size);
        main.startSize = new ParticleSystem.MinMaxCurve(0.5f * size, 0.95f * size);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.62f, 0.2f), new Color(1f, 0.35f, 0.08f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 80;
        var emission = ps.emission;
        emission.rateOverTime = 34f;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 9f;
        shape.radius = 0.28f * size;
        shape.rotation = new Vector3(-90f, 0f, 0f);
        FireOption.Bonfire(ps, size);
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = FireOption.For(flameMaterial, "bonfire");
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return (light, ps);
    }

    void AddSmoke(Vector3 at, Vector4 crown)
    {
        smokes = Smoke("Smoke", at, SmokePuffs, 5);
        var r = smokes.GetComponent<ParticleSystemRenderer>();
        r.SetActiveVertexStreams(new List<ParticleSystemVertexStream> { ParticleSystemVertexStream.Position, ParticleSystemVertexStream.Color, ParticleSystemVertexStream.UV, ParticleSystemVertexStream.StableRandomX });
        var beside = new MaterialPropertyBlock();
        SmokeLaid.Lay(beside, crown, at, FarSights.SmokeShown);
        r.SetPropertyBlock(beside);
        var fade = smokes.colorOverLifetime;
        var g = fade.color.gradient;
        g.SetKeys(new[] { new GradientColorKey(SmokeCooked, 0f), new GradientColorKey(new Color(0.66f, 0.7f, 0.76f), 0.12f), new GradientColorKey(SmokePale, 0.4f), new GradientColorKey(SmokePale, 1f) }, System.Array.ConvertAll(g.alphaKeys, k => new GradientAlphaKey(k.alpha * CookedThins, k.time)));
        fade.color = g;
    }

    public const float CookedThins = 0.7f;
    static readonly Color SmokeCooked = new(0.42f, 0.47f, 0.55f);

    public const int BuildingSmokeMost = 900;

    public ParticleSystem BuildingSmoke()
    {
        if (smoke == null) return null;
        var ps = Smoke("Burning buildings' smoke", transform.position, 0f, 23);
        var main = ps.main;
        main.maxParticles = BuildingSmokeMost;
        main.prewarm = false;
        var fade = ps.colorOverLifetime;
        var g = fade.color.gradient;
        g.SetKeys(new[] { new GradientColorKey(SmokeSooty, 0f), new GradientColorKey(SmokeSooty, 0.15f), new GradientColorKey(new Color(0.42f, 0.4f, 0.38f), 0.45f), new GradientColorKey(SmokePale, 1f) }, g.alphaKeys);
        fade.color = g;
        return ps;
    }

    public const float SmokeFromTips = SmokeOrder.FireTips;
    static readonly Color SmokeSooty = new(0.22f, 0.2f, 0.19f);

    ParticleSystem Smoke(string name, Vector3 at, float puffs, int salt)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        go.transform.position = at;
        var smokes = go.AddComponent<ParticleSystem>();
        allSmokes.Add((smokes, at));
        smokes.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        smokes.useAutoRandomSeed = false;
        smokes.randomSeed = (uint)(seed * 104729 + salt);
        var main = smokes.main;
        main.startLifetime = SmokeLasts;
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.9f, 1.4f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f);
        main.startColor = new Color(0.8f, 0.79f, 0.77f, 1f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 320;
        main.prewarm = true;
        var emission = smokes.emission;
        emission.rateOverTime = puffs;
        var shape = smokes.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 4f;
        shape.radius = 0.25f;
        shape.rotation = new Vector3(-90f, 0f, 0f);
        var grow = smokes.sizeOverLifetime;
        grow.enabled = true;
        grow.size = new ParticleSystem.MinMaxCurve(SmokeSpreads, new AnimationCurve(new Keyframe(0f, 0.12f), new Keyframe(0.15f, 0.35f), new Keyframe(0.5f, 0.7f), new Keyframe(1f, 1f)));
        var fade = smokes.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(new Color(0.55f, 0.53f, 0.5f), 0f), new GradientColorKey(SmokePale, 0.25f), new GradientColorKey(SmokePale, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(SmokeThick, 0.03f), new GradientAlphaKey(SmokeThin, 0.2f), new GradientAlphaKey(SmokeThin * 0.35f, 0.45f), new GradientAlphaKey(SmokeThin * 0.1f, 0.75f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var stir = smokes.noise;
        stir.enabled = true;
        stir.strength = new ParticleSystem.MinMaxCurve(SmokeStir, new AnimationCurve(new Keyframe(0f, 0.1f), new Keyframe(0.4f, 1f), new Keyframe(1f, 1f)));
        stir.frequency = 0.12f;
        stir.scrollSpeed = 0.15f;
        stir.damping = true;
        stir.octaveCount = 1;
        stir.quality = ParticleSystemNoiseQuality.Medium;
        var carried = smokes.velocityOverLifetime;
        carried.enabled = true;
        carried.space = ParticleSystemSimulationSpace.World;
        smokeMaterial ??= new Material(smoke) { hideFlags = HideFlags.DontSave };
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = smokeMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.sortMode = ParticleSystemSortMode.YoungestInFront;
        Carry(smokes, at);
        smokes.Play();
        return smokes;
    }

    readonly List<(ParticleSystem ps, Vector3 at)> allSmokes = new();

    public ParticleSystem SmokeOver(Transform under, Vector3 at, float puffs)
    {
        if (smoke == null) return null;
        var ps = Smoke("Smoke of the new home", at, puffs, 71);
        ps.transform.SetParent(under, true);
        return ps;
    }

    public void NoSmoke(ParticleSystem ps)
    {
        allSmokes.RemoveAll(s => s.ps == ps);
        if (ps != null) Destroy(ps.gameObject);
    }

    public const float SmokeLasts = 30f, SmokeRise = 3f, SmokePuffs = 6.5f, SmokeSpreads = 10f, SmokeThick = 0.38f, SmokeThin = 0.2f, SmokeStir = 0.6f, SmokeCarried = 0.8f, SmokeCarriedMost = 7f;

    AnimationCurve smokeRise, smokeDrift;

    AnimationCurve SmokeRising() => smokeRise ??= new(new Keyframe(0f, 1f), new Keyframe(0.1f, 0.75f), new Keyframe(0.3f, 0.35f), new Keyframe(1f, 0.12f));
    AnimationCurve SmokeDrifting() => smokeDrift ??= new(new Keyframe(0f, 0.08f), new Keyframe(0.12f, 0.35f), new Keyframe(0.35f, 0.85f), new Keyframe(1f, 1f));

    void Carry(ParticleSystem ps, Vector3 at)
    {
        var wind = theSea.Here ? Vector3.ClampMagnitude(theSea.WindAt(at) * SmokeCarried, SmokeCarriedMost) : Vector3.zero;
        var carried = ps.velocityOverLifetime;
        carried.x = new ParticleSystem.MinMaxCurve(wind.x, SmokeDrifting());
        carried.y = new ParticleSystem.MinMaxCurve(SmokeRise, SmokeRising());
        carried.z = new ParticleSystem.MinMaxCurve(wind.z, SmokeDrifting());
    }

    static readonly Color SmokePale = new(0.86f, 0.86f, 0.85f);

    void TorchGlows(Transform eye, Sky sky)
    {
        if (sky.FogLook <= 0f || torchGlowMesh == null) return;
        glowTint ??= new MaterialPropertyBlock();
        foreach (var torch in Torch.All)
        {
            if (torch == null || !torch.Burning) continue;
            var head = torch.Head;
            float shows = sky.GlowThrough((eye.position - head).magnitude, out float wide) * torch.Bright * TorchGlow;
            if (shows < 0.001f) continue;
            glowTint.SetColor(TintId, new Color(1f, 0.55f, 0.2f, shows));
            Graphics.DrawMesh(torchGlowMesh, Matrix4x4.TRS(head, eye.rotation, Vector3.one * (wide * TorchGlowWide)), glowMaterial, 0, null, 0, glowTint, false, false);
        }
    }

    void Nearest(Vector3 eye, float hour)
    {
        bool night = Torches.LitByTheVillage(hour);
        for (int slot = fires.Count; slot < fireAt.Length; slot++)
        {
            Torch best = null;
            float bestFar = float.MaxValue;
            foreach (var torch in Torch.All)
            {
                if (torch == null || !torch.Burning || !night || System.Array.IndexOf(lighting, torch, fires.Count, slot - fires.Count) >= 0) continue;
                float far = (torch.Head - eye).sqrMagnitude;
                if (far >= bestFar) continue;
                bestFar = far;
                best = torch;
            }
            lighting[slot] = best;
            var p = best != null ? best.Head : Vector3.zero;
            fireAt[slot] = new Vector4(p.x, p.y, p.z, best != null ? Torches.Size * best.Bright : 0f);
            int held = FireLights.FirstTorch + slot - fires.Count;
            if (held >= FireLights.FirstTorch + FireLights.TorchSlots) continue;
            if (night && held == FireLights.FirstTorch + FireLights.TorchSlots - 1 && LidLamps.LitGround(held, eye, bestFar)) continue;
            if (best != null && !DarkPlaces.Now.here) FireLights.Hold(held, p, DarkNights.Switched ? NightReach : TorchReach, TorchLight, best.Flame * (DarkNights.Switched ? NightBright : TorchBright), DarkNights.Switched ? NightWide : 1f, DarkNights.Switched ? NightGlare : 1f);
            else FireLights.Drop(held);
        }
        var away = FireLooks.Far;
        if (away.w > 0f) fireAt[fireAt.Length - 1] = away;
    }

    public const int FireSticks = 7;
    public const float TorchReach = 5f, TorchBright = 2.2f;
    public const float NightReach = 18f, NightBright = 20f, NightWide = 2f, NightGlare = 0.05f;
    static readonly Color TorchLight = new(1f, 0.45f, 0.15f);
}
