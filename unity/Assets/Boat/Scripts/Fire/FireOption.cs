using System.Collections.Generic;
using UnityEngine;

// The game's fire (X40's B, chosen in X38): X37's baked flipbook on few big particles, three big cards on the bonfire, a few on the torch, the ship's fire a few big masses, each played PlaysFaster, covering BigCover, eaten from its thin parts as it ages; each fire's material its own copy of Flame.shader's with the fire's sheet.
public static class FireOption
{
    static readonly int SheetId = Shader.PropertyToID("_FireSheet"), MotionId = Shader.PropertyToID("_FireMotion"), FpsId = Shader.PropertyToID("_FireFps"), CoverId = Shader.PropertyToID("_Cover"), LayerId = Shader.PropertyToID("_FireLayer"), HotId = Shader.PropertyToID("_FireHot"), CoolsId = Shader.PropertyToID("_FireCools"), SootId = Shader.PropertyToID("_Soot"), TornId = Shader.PropertyToID("_Torn"), TowardEyeId = Shader.PropertyToID("_TowardEye"), FogThroughId = Shader.PropertyToID("_FogThrough"), DayCoolsId = Shader.PropertyToID("_DayCools"), DayTearId = Shader.PropertyToID("_DayTear");
    public const float ShipTorn = 0.22f, TorchTowardEye = 0.14f, MeadowFogThrough = 0.6f, TorchDayCools = 0.55f, TorchDayTear = 1f;

    static readonly Dictionary<(Material, string), Material> dressed = new();

    public const float PlaysFaster = 1.6f, BigCover = 0.9f, LicksFaster = 1.35f;

    public static void Masses(ParticleSystem ps)
    {
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(1f, 0.75f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var shrink = ps.sizeOverLifetime;
        shrink.enabled = false;
        var main = ps.main;
        main.startSize3D = true;
        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.pivot = new Vector3(0f, 0.4f, 0f);
        r.sortMode = ParticleSystemSortMode.OldestInFront;
    }

    public static (float hot, float cools, float soot) Colours(string sheet) => sheet switch
    {
        "ship" => (0.78f, 0.55f, 1f),
        "meadow" => (0.8f, 0.6f, 0.2f),
        "torch" => (0.88f, 0.65f, 0.1f),
        "blaze" => (0.97f, 0.62f, 0.2f),
        _ => (0.85f, 0.6f, 0.3f),
    };

    public static string Baked(string sheet) => sheet == "blaze" ? "bonfire" : sheet;

    public static float LoopSeconds(string sheet) => sheet switch { "torch" => 2f, "meadow" => 3f, _ => 4f };

    public static Material For(Material shared, string sheet)
    {
        if (shared == null) return shared;
        if (dressed.TryGetValue((shared, sheet), out var m) && m != null) return m;
        m = new Material(shared) { hideFlags = HideFlags.DontSave, name = shared.name + " " + sheet, renderQueue = shared.renderQueue };
        Pictured(m, sheet);
        m.SetFloat(FpsId, 64f / LoopSeconds(sheet) * PlaysFaster);
        m.SetFloat(CoverId, BigCover);
        var (hot, cools, soot) = Colours(sheet);
        m.SetFloat(HotId, hot);
        m.SetFloat(CoolsId, cools);
        m.SetFloat(SootId, soot);
        m.SetFloat(TornId, sheet == "ship" ? ShipTorn : 0.08f);
        if (sheet == "torch")
        {
            m.SetFloat(TowardEyeId, TorchTowardEye);
            m.SetFloat(DayCoolsId, TorchDayCools);
            m.SetFloat(DayTearId, TorchDayTear);
        }
        if (sheet == "meadow" || sheet == "blaze") m.SetFloat(FogThroughId, MeadowFogThrough);
        dressed[(shared, sheet)] = m;
        return m;
    }

    static void Pictured(Material m, string sheet)
    {
        m.SetTexture(SheetId, Resources.Load<Texture2D>("Fire/Fire " + Baked(sheet)));
        m.SetTexture(MotionId, Resources.Load<Texture2D>("Fire/Fire " + Baked(sheet) + " motion"));
    }

    public static Material CopyOf(Material shared, string sheet)
    {
        var m = new Material(For(shared, sheet));
        Pictured(m, sheet);
        return m;
    }

    public static Material LicksFor(Material shared, string sheet)
    {
        var body = For(shared, sheet);
        if (body == shared || body == null) return body;
        string key = sheet + " licks";
        if (dressed.TryGetValue((shared, key), out var m) && m != null) return m;
        m = new Material(body) { name = shared.name + " " + key };
        m.SetFloat(LayerId, 1f);
        m.SetFloat(FpsId, 64f / LoopSeconds(sheet) * PlaysFaster * LicksFaster);
        m.renderQueue = body.renderQueue + 1;
        dressed[(shared, key)] = m;
        return m;
    }

    public static ParticleSystem Licks(Transform parent, Vector3 at, Material shared, string sheet, float size, uint seed)
    {
        var go = new GameObject("Fire licks");
        go.transform.SetParent(parent, false);
        go.transform.position = at;
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        ps.useAutoRandomSeed = false;
        ps.randomSeed = seed;
        var main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.9f, 1.5f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0f, 0.15f * size);
        main.startSize3D = true;
        main.startSizeX = new ParticleSystem.MinMaxCurve(0.75f * size, 1.1f * size);
        main.startSizeY = new ParticleSystem.MinMaxCurve(1.5f * size, 2.3f * size);
        main.startSizeZ = 1f;
        main.maxParticles = 16;
        main.startColor = Color.white;
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.prewarm = true;
        main.loop = true;
        var emission = ps.emission;
        emission.rateOverTime = LicksAtOnce / 1.2f;
        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 4f;
        shape.radius = 0.3f * size;
        shape.rotation = new Vector3(-90f, 0f, 0f);
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.pivot = new Vector3(0f, 0.38f, 0f);
        r.sortMode = ParticleSystemSortMode.OldestInFront;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        Streams(r);
        r.sharedMaterial = LicksFor(shared != null || FireLooks.Flame == null ? shared : new Material(FireLooks.Flame) { hideFlags = HideFlags.DontSave }, sheet);
        return ps;
    }

    public const float LicksAtOnce = 5f;

    public static void Streams(ParticleSystemRenderer r)
    {
        r.renderMode = ParticleSystemRenderMode.Billboard;
        r.SetActiveVertexStreams(new List<ParticleSystemVertexStream> { ParticleSystemVertexStream.Position, ParticleSystemVertexStream.Normal, ParticleSystemVertexStream.Color, ParticleSystemVertexStream.UV, ParticleSystemVertexStream.StableRandomX, ParticleSystemVertexStream.AgePercent });
    }

    public const int BonfireFlames = 3;

    public static void Bonfire(ParticleSystem ps, float size)
    {
        var main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(2.4f, 3.6f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0f, 0.08f * size);
        main.startSize3D = true;
        const float wide = 2.45f, high = 1.65f;
        main.startSizeX = new ParticleSystem.MinMaxCurve(wide * size, wide * 1.2f * size);
        main.startSizeY = new ParticleSystem.MinMaxCurve(high * size, high * 1.45f * size);
        main.startSizeZ = 1f;
        main.maxParticles = 24;
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.86f, 0.55f), new Color(1f, 0.6f, 0.24f));
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        main.prewarm = true;
        main.loop = true;
        var emission = ps.emission;
        emission.rateOverTime = BonfireFlames / 3f;
        var shape = ps.shape;
        shape.angle = 2f;
        shape.radius = 0.22f * size;
        var noise = ps.noise;
        noise.enabled = false;
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.25f), new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var shrink = ps.sizeOverLifetime;
        shrink.enabled = false;
        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.pivot = new Vector3(0f, BonfirePivot, 0f);
        r.renderMode = ParticleSystemRenderMode.Billboard;
        r.sortMode = ParticleSystemSortMode.OldestInFront;
        Streams(r);
    }

    public const float BonfirePivot = 0.36f, BonfireLow = 0.25f;

    public const float TorchRate = 2.5f, TorchSize = 2.2f, TorchLean = 0.15f;

    public static void Torch(ParticleSystem ps)
    {
        var main = ps.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(1.1f, 1.6f);
        main.maxParticles = 8;
        main.startSize3D = true;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        var fade = ps.colorOverLifetime;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.25f), new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) });
        fade.color = g;
        var shrink = ps.sizeOverLifetime;
        shrink.enabled = false;
        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Billboard;
        r.pivot = new Vector3(0f, 0.36f, 0f);
        Streams(r);
    }

    public const float TorchWide = 1.4f, TorchHigh = 1.9f;
}
