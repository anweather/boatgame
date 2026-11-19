using UnityEngine;

// Fog as it looks (B66, GLOSSARY: fog), the sky's part: from how far the weather says you see where the camera is (Fog.SeeFar, B60) the haze thickens until a dark shape is lost at that distance, its colour goes a flat grey, the sun's light goes flat and the sky closes over so the sun is a pale disc; lights glow through it further than shapes are seen (GlowThrough); and before a fog comes its bank is drawn as a grey wall standing on the water where the fog lies (FogWall), from the same numbers on every machine.
public partial class Sky
{
    public Shader fogWall;
    public Fog.Amounts? heldFog;

    public const float Told = 1.7308f, SunLowest = 0.05f, SkyDepthInFog = 3f, ShapeOfLook = 1.5f, CatchUp = 0.5f, WallLow = -4f, WallHigh = 80f, WallBright = 0.72f, WallHazed = 0.5f, GlowReach = 2.5f, GlowWide = 0.08f, GlowLeast = 3f;
    const int WallWays = 32, WallWaysAFrame = 2;
    static readonly float[] WallSteps = { 80f, 160f, 250f, 350f, 470f, 600f, 750f, 900f, 1050f, 1200f };

    public Fog.Amounts BankHere { get; private set; }

    public float FogLook { get; private set; }

    public float FogSeen { get; private set; } = Fog.Clear;

    public float FogDensity { get; private set; }

    public float FogAdded { get; private set; }

    public float SunThroughFog { get; private set; } = 1f;

    public Color FogGrey { get; private set; }

    float fogShare;
    static readonly int FogLookId = Shader.PropertyToID("_FogLook"), FogWallColorId = Shader.PropertyToID("_FogWallColor"), FogWallHazedId = Shader.PropertyToID("_FogWallHazed");

    public static float ShareOf(float see, PaceSettings pace)
    {
        float thick = Mathf.Clamp(pace[Fog.FogSee], 1f, Fog.Clear);
        return Mathf.Clamp01(Mathf.Log(Fog.Clear / Mathf.Clamp(see, thick, Fog.Clear)) / Mathf.Log(Fog.Clear / thick));
    }

    public static float LookOf(float share) => Mathf.Pow(Mathf.Clamp01(share), ShapeOfLook);

    public static float SeenAt(float look, float clearSee, float thick) => look > 0f ? clearSee * Mathf.Pow(Mathf.Min(thick, clearSee) / clearSee, look) : Fog.Clear;

    public static float ShapeLeft(float far, float seen) => Mathf.Exp(-(Told * far / seen) * (Told * far / seen));

    public static float GlowAt(float far, float look, float seen) => look > 0f ? look * Mathf.Exp(-far / (GlowReach * seen)) : 0f;

    void ShowFog(Vector3 toSun)
    {
        var pace = Pace.Settings;
        float target = ShareOf(SeeHere, pace);
        fogShare = Application.isPlaying ? Mathf.Lerp(fogShare, target, Mathf.Clamp01(GameClock.StepAtMost(0.25f) / CatchUp)) : target;
        if (Mathf.Abs(fogShare - target) < 1e-4f) fogShare = target;
        float clear = fogDensity > 0f ? fogDensity : RenderSettings.fogDensity;
        float clearSee = Told / Mathf.Max(clear, 1e-6f), thick = Mathf.Min(Mathf.Clamp(pace[Fog.FogSee], 1f, Fog.Clear), clearSee);
        FogLook = LookOf(fogShare);
        FogSeen = SeenAt(FogLook, clearSee, thick);
        FogDensity = FogLook > 0f ? Told / FogSeen : 0f;
        FogAdded = Mathf.Sqrt(Mathf.Max(0f, FogDensity * FogDensity - clear * clear));
        var c = RenderSettings.fogColor;
        float l = 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
        FogGrey = new Color(l * 0.98f, l, l * 1.02f);
        RenderSettings.fogColor = Color.Lerp(c, FogGrey, FogLook);
        var wall = FogGrey * WallBright;
        Shader.SetGlobalFloat(FogWallHazedId, WallHazed);
        Shader.SetGlobalColor(FogWallColorId, new Color(Mathf.Clamp01(wall.r), Mathf.Clamp01(wall.g), Mathf.Clamp01(wall.b)).linear);
        float depth = SkyDepthInFog * FogLook * FogLook * FogLook;
        SunThroughFog = Mathf.Exp(-depth / Mathf.Max(toSun.y, SunLowest));
        Shader.SetGlobalVector(FogLookId, new Vector4(FogLook, FogAdded, depth, 0f));
        if (!Application.isPlaying) return;
        if (sun != null && sunFelt >= 0f) sun.intensity = sunFelt * SunThroughFog;
        if (hazeFelt >= 0f) RenderSettings.fogDensity = Mathf.Max(hazeFelt, FogDensity);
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
    int wallNext;
    bool wallAny;

    public float WallAt(int way, out float far)
    {
        far = wallFarShown[way];
        return wallThickShown[way];
    }

    public static int WallCount => WallWays;

    void FogWall()
    {
        if (!Application.isPlaying || fogWall == null) return;
        var cam = Camera.main;
        if (cam == null) return;
        var eye = cam.transform.position;
        var at = new Vector2(eye.x, eye.z);
        bool near = BankHere.haze > 0f && heldFog == null;
        if (!near && !wallAny) return;
        if (near)
        {
            var pace = Pace.Settings;
            double now = Pace.WeatherNow;
            for (int n = 0; n < WallWaysAFrame; n++, wallNext = (wallNext + 1) % WallWays)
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
        foreach (float s in WallSteps)
        {
            float f = Fog.At(seed, at + way * s, now, pace).fog;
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
            wallPoints = new Vector3[(WallWays + 1) * 2];
            wallColors = new Color[wallPoints.Length];
            var uv = new Vector2[wallPoints.Length];
            var tris = new int[WallWays * 6];
            for (int k = 0; k <= WallWays; k++)
            {
                uv[k * 2] = new Vector2((float)k / WallWays, 0f);
                uv[k * 2 + 1] = new Vector2((float)k / WallWays, 1f);
                if (k == WallWays) continue;
                int b = k * 2, t = k * 6;
                tris[t] = b; tris[t + 1] = b + 1; tris[t + 2] = b + 2;
                tris[t + 3] = b + 2; tris[t + 4] = b + 1; tris[t + 5] = b + 3;
            }
            wallMesh.vertices = wallPoints;
            wallMesh.uv = uv;
            wallMesh.triangles = tris;
            wallMaterial = new Material(fogWall) { hideFlags = HideFlags.DontSave };
        }
        float level = Sea.Instance != null ? Sea.Instance.level : 0f;
        for (int i = 0; i <= WallWays; i++)
        {
            int k = i % WallWays;
            float a = k * Mathf.PI * 2f / WallWays, r = Mathf.Max(wallFarShown[k], 30f), thick = wallThickShown[k];
            var p = new Vector3(eye.x + Mathf.Sin(a) * r, level, eye.z + Mathf.Cos(a) * r);
            float high = WallHigh * (0.6f + 0.4f * Mathf.Clamp01(thick)) * (1f + 0.18f * Mathf.Sin(a * 3f + seed) + 0.1f * Mathf.Sin(a * 7f + seed * 0.37f));
            wallPoints[i * 2] = p + Vector3.up * WallLow;
            wallPoints[i * 2 + 1] = p + Vector3.up * high;
            var c = new Color(1f, 1f, 1f, Mathf.Clamp01(thick) * (1f - FogLook));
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
