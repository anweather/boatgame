using UnityEngine;

// Fog as it looks (B66, GLOSSARY: fog), the sky's part: from how far the weather says you see where the camera is (Fog.SeeFar, B60) the haze thickens until a dark shape is lost at that distance, its colour goes a flat grey, the sun's light goes flat and the sky closes over so the sun is a pale disc; lights glow through it further than shapes are seen (GlowThrough); and before a fog comes its bank is drawn as a grey wall standing on the water where the fog lies (FogWall), seen from clear water a few kilometres off (B111, Fog.Coming), from the same numbers on every machine.
public partial class Sky
{
    public Shader fogWall;
    public Fog.Amounts? heldFog;

    public const float Told = 1.7308f, SunLowest = 0.05f, SkyDepthInFog = 3f, ShapeOfLook = 1.5f, CatchUp = 0.5f, CatchUpLate = 1.6f, WallLow = -4f, WallHigh = 80f, WallBright = 0.72f, WallHazed = 0.5f, GlowReach = 2.5f, GlowWide = 0.08f, GlowLeast = 3f;
    public const float ComingEvery = 1f;
    const int WallWays = 32, WallWaysAFrame = 2, WallWaysASecond = 60, WallPoints = WallWays * FogWallLook.Between;
    static readonly float[] WallSteps = { 80f, 160f, 250f, 350f, 470f, 600f, 750f, 900f, 1050f, 1200f, 1500f, 1900f, 2400f, 3000f, 3700f, Fog.BankSeenFrom };

    public Fog.Amounts BankHere { get; private set; }

    public float FogLook { get; private set; }

    public float FogSeen { get; private set; } = Fog.Clear;

    public float FogDensity { get; private set; }

    public float FogAdded { get; private set; }

    public float SunThroughFog { get; private set; } = 1f;

    public global::Air AirHere { get; private set; }

    float fogShare;
    static readonly int FogWallBrightId = Shader.PropertyToID("_FogWallBright"), FogWallHazedId = Shader.PropertyToID("_FogWallHazed");

    public static float ShareOf(float see, PaceSettings pace)
    {
        float thick = Mathf.Clamp(pace[Fog.FogSee], 1f, Fog.Clear);
        return Mathf.Clamp01(Mathf.Log(Fog.Clear / Mathf.Clamp(see, thick, Fog.Clear)) / Mathf.Log(Fog.Clear / thick));
    }

    public static float LookOf(float share) => Mathf.Pow(Mathf.Clamp01(share), ShapeOfLook);

    public static float SeenAt(float look, float clearSee, float thick) => Fog.DrawnSee(look, clearSee, thick);

    public static float ShapeLeft(float far, float seen) => Mathf.Exp(-(Told * far / seen) * (Told * far / seen));

    public static float GlowAt(float far, float look, float seen) => look > 0f ? look * Mathf.Exp(-far / (GlowReach * seen)) : 0f;

    void ShowFog(Vector3 toSun, Color seen)
    {
        var pace = Pace.Settings;
        float target = ShareOf(SeeHere, pace);
        fogShare = Application.isPlaying ? Mathf.Lerp(fogShare, target, Mathf.Clamp01(GameClock.StepAtMost(0.25f) / (fogLate.Coming ? CatchUpLate : CatchUp))) : target;
        if (Mathf.Abs(fogShare - target) < 1e-4f) fogShare = target;
        float clear = global::Air.Clear;
        float clearSee = Told / Mathf.Max(clear, 1e-6f), thick = Mathf.Clamp(pace[Fog.FogSee], 1f, Fog.Clear);
        FogLook = LookOf(fogShare);
        FogSeen = SeenAt(FogLook, clearSee, thick);
        FogDensity = FogLook > 0f ? Told / FogSeen : 0f;
        FogAdded = global::Air.Beyond(FogDensity, clear);
        Shader.SetGlobalFloat(FogWallHazedId, WallHazed);
        Shader.SetGlobalFloat(FogWallBrightId, Mathf.GammaToLinearSpace(WallBright));
        float depth = SkyDepthInFog * FogLook * FogLook * FogLook;
        SunThroughFog = Mathf.Exp(-depth / Mathf.Max(toSun.y, SunLowest));
        AirHere = global::Air.Of(clear, Here.Dark, Here.rainSheet, Here.humidity, FogDensity, FogLook, depth, hereLook.w, seen).ClearNear(ClearNearest * StormGradeHere);
        if (!Application.isPlaying) return;
        if (sun != null && sunFelt >= 0f) sun.intensity = sunFelt * SunThroughFog * FireDim * (SquallWarns ? SquallSigns.Light(GameClock.World, FirstBreezeNow.Told) : 1f);
    }

    public float GlowThrough(float far, out float size)
    {
        size = Mathf.Max(GlowLeast, far * GlowWide);
        return GlowAt(far, FogLook, FogSeen);
    }

    public float ShapeThrough(float far) => Mathf.Exp(-FogAdded * FogAdded * far * far);

    Mesh wallMesh;
    Material wallMaterial;
    Vector3[] wallPoints;
    Color[] wallColors;
    readonly float[] wallFar = new float[WallWays], wallThick = new float[WallWays], wallFarShown = new float[WallWays], wallThickShown = new float[WallWays];
    readonly float[] wallHigh = new float[WallWays], wallRagged = new float[WallWays], wallSeen = new float[WallWays], wallReach = new float[WallWays];
    int wallNext;
    float wallOwed;
    bool wallAny, fogComing;
    float nextComing;

    public bool FogComing => fogComing;

    public float WallAt(int way, out float far)
    {
        far = wallFarShown[way];
        return wallThickShown[way];
    }

    public static int WallCount => WallWays;

    public const float SideSpread = 0.25f, SideFarApart = 0.5f;

    public static float SideFaded(float[] thick, float[] far, int k)
    {
        int n = thick.Length, before = (k + n - 1) % n, after = (k + 1) % n;
        float spread = Mathf.Clamp01(thick[k]) * (1f - 2f * SideSpread) + (Mathf.Clamp01(thick[before]) + Mathf.Clamp01(thick[after])) * SideSpread;
        float near = Mathf.Max(far[k], 30f);
        float apart = Mathf.Min(Along(near, thick[before], far[before]), Along(near, thick[after], far[after]));
        return spread * apart;
    }

    static float Along(float near, float thick, float far)
    {
        if (thick <= 0.001f) return 1f;
        float other = Mathf.Max(far, 30f), ratio = Mathf.Min(near, other) / Mathf.Max(near, other);
        return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(SideFarApart * 0.5f, SideFarApart, ratio));
    }

    void FogWall()
    {
        if (!Application.isPlaying || fogWall == null) return;
        using var cost = Cost.Of("Sky.FogWall");
        var cam = Camera.main;
        if (cam == null) return;
        var eye = cam.transform.position;
        var at = World.Of(new Vector2(eye.x, eye.z));
        bool ownWeather = heldFog == null && force == null && held == null && !double.IsPositiveInfinity(breezeUntil);
        if (!ownWeather) fogComing = false;
        else if (GameClock.Reached(nextComing) && FogKnown(at, Pace.WeatherNow, Pace.Settings, Fog.BankSeenFrom))
        {
            nextComing = GameClock.Time + ComingEvery;
            fogComing = Fog.Coming(seed, at, Pace.WeatherNow, Pace.Settings, Fog.BankSeenFrom, Shift);
        }
        bool near = ownWeather && (BankHere.haze > 0f || fogComing);
        if (!near && !wallAny) return;
        if (near)
        {
            var pace = Pace.Settings;
            double now = Pace.WeatherNow;
            wallOwed = Mathf.Min(WallWaysAFrame, wallOwed + (GameClock.FramesFixed ? WallWaysAFrame : GameClock.FrameTookSeconds * WallWaysASecond));
            for (; wallOwed >= 1f; wallOwed--, wallNext = (wallNext + 1) % WallWays)
                Sample(wallNext, at, now, pace);
        }
        else
            for (int k = 0; k < WallWays; k++) wallThick[k] = 0f;
        float catchUp = Mathf.Clamp01(GameClock.StepAtMost(0.25f) / CatchUp);
        wallAny = false;
        for (int k = 0; k < WallWays; k++)
        {
            wallFarShown[k] = wallThickShown[k] <= 0.001f ? wallFar[k] : Mathf.Lerp(wallFarShown[k], wallFar[k], catchUp);
            wallThickShown[k] = Mathf.Lerp(wallThickShown[k], wallThick[k], catchUp);
            if (wallThickShown[k] < 0.002f && wallThick[k] <= 0f) wallThickShown[k] = 0f;
            wallAny |= wallThickShown[k] > 0f;
        }
        if (!wallAny) return;
        DrawWall(eye);
    }

    void Sample(int k, Vector2 at, double now, PaceSettings pace)
    {
        float a = k * Mathf.PI * 2f / WallWays;
        var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
        float before = FogHere, from = 0f, most = 0f, mostAt = WallSteps[^1];
        if (before >= 0.5f)
        {
            wallFar[k] = 0f;
            wallThick[k] = 1f;
            return;
        }
        foreach (float s in WallSteps)
        {
            if (!FogKnown(at + way * s, now, pace, 0f)) return;
            int missed = PlansAway.Missed;
            float f = (GameClock.Scripted ? Fog.At(seed, at + way * s, now, pace, Shift) : Fog.AtKnown(seed, at + way * s, now, pace, Shift)).fog;
            if (PlansAway.Missed != missed) return;
            if (f >= 0.5f)
            {
                wallFar[k] = Mathf.Lerp(from, s, Mathf.Clamp01((0.5f - before) / Mathf.Max(f - before, 1e-4f)));
                wallThick[k] = 1f;
                return;
            }
            if (f > most) { most = f; mostAt = s; }
            before = f;
            from = s;
        }
        wallFar[k] = mostAt;
        wallThick[k] = most > 0.05f ? most / 0.5f : 0f;
    }

    void DrawWall(Vector3 eye)
    {
        if (wallMesh == null)
        {
            wallMesh = new Mesh { name = "Fog wall", hideFlags = HideFlags.DontSave };
            wallMesh.MarkDynamic();
            wallPoints = new Vector3[(WallPoints + 1) * 2];
            wallColors = new Color[wallPoints.Length];
            var uv = new Vector2[wallPoints.Length];
            var tris = new int[WallPoints * 6];
            for (int k = 0; k <= WallPoints; k++)
            {
                uv[k * 2] = new Vector2((float)k / WallPoints, 0f);
                uv[k * 2 + 1] = new Vector2((float)k / WallPoints, 1f);
                if (k == WallPoints) continue;
                int b = k * 2, t = k * 6;
                tris[t] = b; tris[t + 1] = b + 1; tris[t + 2] = b + 2;
                tris[t + 3] = b + 2; tris[t + 4] = b + 1; tris[t + 5] = b + 3;
            }
            wallMesh.vertices = wallPoints;
            wallMesh.uv = uv;
            wallMesh.triangles = tris;
            wallMaterial = new Material(fogWall) { hideFlags = HideFlags.DontSave };
        }
        float level = SkyFaces.SeaLevel;
        for (int k = 0; k < WallWays; k++)
        {
            float a = k * Mathf.PI * 2f / WallWays, r = wallReach[k] = Mathf.Max(wallFarShown[k], 30f), thick = wallThickShown[k];
            float tall = WallHigh * FogWallLook.Tall(r);
            float rolling = tall * (0.6f + 0.4f * Mathf.Clamp01(thick)) * (1f + 0.18f * Mathf.Sin(a * 3f + seed) + 0.1f * Mathf.Sin(a * 7f + seed * 0.37f));
            float ragged = wallRagged[k] = FogWallLook.Ragged(wallFarShown[k], eye.y - level, rolling);
            wallHigh[k] = Mathf.Lerp(tall, rolling, ragged);
            wallSeen[k] = SideFaded(wallThickShown, wallFarShown, k) * (1f - FogLook);
        }
        for (int i = 0; i <= WallPoints; i++)
        {
            int k = i % WallPoints;
            float a = k * Mathf.PI * 2f / WallPoints, r = FogWallLook.Round(wallReach, k), high = FogWallLook.Round(wallHigh, k);
            var p = new Vector3(eye.x + Mathf.Sin(a) * r, level - WorldShapes.Now.Drop(r, 0f), eye.z + Mathf.Cos(a) * r);
            wallPoints[i * 2] = p + Vector3.up * WallLow;
            wallPoints[i * 2 + 1] = p + Vector3.up * high;
            var c = new Color(FogWallLook.Round(wallRagged, k), FogWallLook.FootSoft(eye.y - level, high), 1f, FogWallLook.Round(wallSeen, k) * FogWallLook.FromAloft(eye.y - level, high));
            wallColors[i * 2] = c;
            wallColors[i * 2 + 1] = c;
        }
        wallMesh.vertices = wallPoints;
        wallMesh.colors = wallColors;
        wallMesh.RecalculateBounds();
        var rp = new RenderParams(wallMaterial)
        {
            worldBounds = new Bounds(eye, Vector3.one * 5000f),
            shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off,
            receiveShadows = false,
        };
        Graphics.RenderMesh(rp, wallMesh, 0, Matrix4x4.identity);
    }
}
