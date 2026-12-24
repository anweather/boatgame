using UnityEngine;

// Foam that stays (D12): a square of sea round the view that remembers where crests have broken
// (SeaFoam.compute). Foam is laid where the surface folds over itself and fades over some tens of
// seconds, so a whitecap leaves a patch that thins to lace behind the crest that made it; the harder
// it blows, the sooner a crest breaks. A second channel (g) is how fresh the foam is, laid by the same
// folds and gone in a second or two: far off, the sea's shader draws a whitecap bright only while it
// breaks and its old foam as lace. The shader whitens the water by it; beyond the square it falls back
// on where the surface is folding now.
//
// For looks only, on each machine (what is in the square depends on where the view has been). The
// waves that make it are the same for everyone, so two crews see whitecaps on the same crests.
public class SeaFoam : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public ComputeShader compute;
    [Tooltip("Texels a side, and a texel's size (m).")]
    public int size = 1024;
    public float texel = 0.5f;
    [Tooltip("How long foam lasts (s): what is left falls to a third in this time.")]
    public float life = 9f;
    [Tooltip("How fast a fold lays foam (a full fold fills a texel in 1 / this seconds).")]
    public float rate = 5f;
    [Tooltip("How long foam stays fresh (s): its freshness falls to a third in this time once the crest stops breaking. Far off, fresh foam is drawn bright and old foam as lace.")]
    public float freshFor = 1.2f;
    [Tooltip("Foam starts where the surface's Jacobian is under this, for each wind strength (0 to 6): set so that as much of the sea is white as in a real one (tools/measure/sea/foam.cs).")]
    public float[] breaksUnder = (float[])Breakers.BreaksUnder.Clone();
    [Tooltip("How far under that is a full fold.")]
    public float foldWidth = Breakers.FoldWidth;
    [Tooltip("How much the small waves' squeeze sharpens a fold.")]
    public float small = 0.8f;
    [Tooltip("From this wind strength to the next number, old foam is drawn out into streaks along the wind.")]
    public float streaksFrom = 4f, streaksFull = 6.5f;
    [Tooltip("Old foam on a streak lasts this many times as long; off one, it fades this many times as fast.")]
    public float streakLasts = 8f, offStreakFades = 3f;
    [Tooltip("How fast foam drifts down the wind, as a share of the wind's speed.")]
    public float drift = 0.03f;

    RenderTexture now, next;
    int step;
    float torn;
    RenderTexture longWaves, longEvery;
    int longStep;
    readonly Vector4[] tornLong = new Vector4[SeaWaves.MaxDrawn], tornShortWay = new Vector4[SeaWaves.MaxDrawn], tornShortFold = new Vector4[SeaWaves.MaxDrawn];
    long atX, atZ;
    bool placed;

    static readonly int PrevId = Shader.PropertyToID("_Prev"), NextId = Shader.PropertyToID("_Next"), SmallId = Shader.PropertyToID("_Small"),
        WindowId = Shader.PropertyToID("_Window"), MovedId = Shader.PropertyToID("_Moved"), FoamingId = Shader.PropertyToID("_Foaming"),
        SmallAtId = Shader.PropertyToID("_SmallAt"), StreakingId = Shader.PropertyToID("_Streaking"), DriftId = Shader.PropertyToID("_Drift"), FreshId = Shader.PropertyToID("_Fresh"),
        StreakAId = Shader.PropertyToID("_SeaStreakA"), StreakBId = Shader.PropertyToID("_SeaStreakB"), TexId = Shader.PropertyToID("_SeaFoamTex"), FoldId = Shader.PropertyToID("_SeaFoamFold"), RectId = Shader.PropertyToID("_SeaFoamRect"),
        TornPrevId = Shader.PropertyToID("_TornPrev"), TornNextId = Shader.PropertyToID("_TornNext"), TornLaidId = Shader.PropertyToID("_TornLaid"), TornNearId = Shader.PropertyToID("_TornNear"), TornWavesId = Shader.PropertyToID("_TornWaves"), TornShortWayId = Shader.PropertyToID("_TornShortWay"), TornShortFoldId = Shader.PropertyToID("_TornShortFold"),
        TornShortCountId = Shader.PropertyToID("_TornShortCount"), TornLongAtId = Shader.PropertyToID("_TornLongAt"), TornLongId = Shader.PropertyToID("_TornLong"), TornLongEveryId = Shader.PropertyToID("_TornLongEvery"),
        TornLongNextId = Shader.PropertyToID("_TornLongNext"), TornLongEveryNextId = Shader.PropertyToID("_TornLongEveryNext"), TornSpreadId = Shader.PropertyToID("_TornSpread"), TornId = Shader.PropertyToID("_FoamTorn");

    public static SeaFoam Instance { get; private set; }

    public RenderTexture Texture => now;

    public float FoldAt(float strength) => Breakers.FoldAt(breaksUnder, strength);

    public float Streaking(float strength) => Mathf.Clamp01((strength - streaksFrom) / (streaksFull - streaksFrom)) * (1f - CalmWater.GlassHere);

    SmallWaves smallWaves;

    void OnEnable()
    {
        if (compute == null || !SystemInfo.supportsComputeShaders) { enabled = false; return; }
        Instance = this;
        smallWaves = GetComponent<SmallWaves>();
        torn = FoamTorn.Switched;
        step = compute.FindKernel(torn > 0f ? "StepTorn" : "Step");
        now = Make("Sea foam A", size);
        next = Make("Sea foam B", size);
        if (torn > 0f)
        {
            longStep = compute.FindKernel("TornLongWaves");
            longWaves = Make("Sea foam long waves", size / FoamTorn.LongCoarser);
            longEvery = Make("Sea foam every long wave", size / FoamTorn.LongCoarser);
        }
        placed = false;
    }

    RenderTexture Make(string name, int side)
    {
        var t = new RenderTexture(side, side, 0, torn > 0f ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.RGHalf, RenderTextureReadWrite.Linear)
        {
            name = name, enableRandomWrite = true, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave,
        };
        t.Create();
        Wipe(t);
        return t;
    }

    static void Wipe(RenderTexture t)
    {
        var was = RenderTexture.active;
        RenderTexture.active = t;
        GL.Clear(false, true, Color.clear);
        RenderTexture.active = was;
    }

    int stepsLeft = -1;
    float waited;
    float givenStep;

    public bool Given => stepsLeft >= 0;

    public void Clear()
    {
        foreach (var t in new[] { now, next })
            if (t != null) Wipe(t);
        placed = false;
    }

    public void Build(int steps, float step)
    {
        Clear();
        stepsLeft = steps;
        givenStep = step;
    }

    public void Free() => stepsLeft = -1;

    float NextStep()
    {
        if (!Given)
        {
            float laid = waited;
            waited = 0f;
            return laid;
        }
        if (stepsLeft == 0) return 0f;
        stepsLeft--;
        return givenStep;
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
        Shader.SetGlobalVector(RectId, Vector4.zero);
        foreach (var t in new[] { now, next, longWaves, longEvery })
            if (t != null) { t.Release(); DestroyImmediate(t); }
        now = next = longWaves = longEvery = null;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("SeaFoam.LateUpdate");
        var sea = theSea.InScene;
        var cam = Camera.main;
        if (sea == null || cam == null || now == null) return;
        long x = (long)System.Math.Floor(cam.transform.position.x / texel), z = (long)System.Math.Floor(cam.transform.position.z / texel);
        var origin = sea.Origin;
        waited = Given ? 0f : Mathf.Min(waited + GameClock.StepAtMost(FoamTorn.MostStep), FoamTorn.MostStep);
        if (placed && !Given && !FoamTorn.StepDue(waited, System.Math.Max(System.Math.Abs(x - atX), System.Math.Abs(z - atZ)), Settings.Detail <= 0))
        {
            LiesAt(CornerOf(origin));
            return;
        }
        int movedX = placed ? (int)System.Math.Clamp(x - atX, -size, size) : size, movedZ = placed ? (int)System.Math.Clamp(z - atZ, -size, size) : size;
        atX = x; atZ = z; placed = true;
        var corner = CornerOf(origin);

        float dt = NextStep();
        float strength = sea.weather.windStrength;
        compute.SetVector(WindowId, new Vector4(corner.x, corner.y, texel, size));
        compute.SetVector(MovedId, new Vector4(movedX, movedZ, 0f, 0f));
        compute.SetVector(FoamingId, new Vector4(FoldAt(strength), foldWidth, rate * dt, Mathf.Pow(1f / 3f, dt / life)));
        compute.SetVector(FreshId, new Vector4(Mathf.Pow(1f / 3f, dt / (torn > 0f ? FoamTorn.FreshFor : freshFor)), 0f, 0f, 0f));
        compute.SetVector(StreakingId, new Vector4(Streaking(strength), 1f / streakLasts, offStreakFades, 0f));
        var downwind = sea.weather.windToward.normalized * (drift * sea.weather.WindSpeed * dt / texel);
        compute.SetVector(DriftId, new Vector4(downwind.x, downwind.y, 0f, 0f));
        compute.SetVector(StreakAId, Shader.GetGlobalVector(StreakAId));
        compute.SetVector(StreakBId, Shader.GetGlobalVector(StreakBId));
        var square = smallWaves != null && smallWaves.isActiveAndEnabled ? smallWaves.Square(0) : null;
        float side = SmallWaves.Sizes[0];
        float steep = square != null ? small * Mathf.Sqrt(0.85f * CalmWater.SlopeVariance(sea.weather.WindSpeed, 0f, CalmWater.GlassHere)) : 0f;
        compute.SetVector(SmallAtId, new Vector4(1f / side, (float)(Mod(origin.x, side) / side), (float)(Mod(origin.z, side) / side), steep));
        compute.SetTexture(step, SmallId, square != null ? square : Texture2D.blackTexture);
        compute.SetTexture(step, torn > 0f ? TornPrevId : PrevId, now);
        compute.SetTexture(step, torn > 0f ? TornNextId : NextId, next);
        if (torn > 0f)
        {
            compute.SetVector(TornLaidId, FoamTorn.Laid(strength, dt));
            compute.SetInt(TornShortCountId, sea.TornWaves(tornLong, tornShortWay, tornShortFold));
            compute.SetVectorArray(TornWavesId, tornLong);
            compute.SetVectorArray(TornShortWayId, tornShortWay);
            compute.SetVectorArray(TornShortFoldId, tornShortFold);
            compute.SetVector(TornNearId, FoamTorn.Near);
            compute.SetVector(TornSpreadId, FoamTorn.Spread(sea.weather.windToward, dt));
        }
        WetSand.BindSeaTextures(compute, step);
        if (torn > 0f) LongWaves();
        compute.Dispatch(step, size / 8, size / 8, 1);
        (now, next) = (next, now);

        Shader.SetGlobalVector(TornId, FoamTorn.Shown(torn));
        Shader.SetGlobalVector(FoldId, new Vector4(FoldAt(strength), foldWidth, Streaking(strength), 0f));
        Shader.SetGlobalTexture(TexId, now);
        LiesAt(corner);
    }

    Vector2 CornerOf((double x, double z) origin) => new((float)((atX - size / 2) * (double)texel - origin.x), (float)((atZ - size / 2) * (double)texel - origin.z));

    void LiesAt(Vector2 corner) => Shader.SetGlobalVector(RectId, new Vector4(corner.x, corner.y, 1f / (size * texel), 1f));

    void LongWaves()
    {
        int side = size / FoamTorn.LongCoarser;
        compute.SetVector(TornLongAtId, new Vector4(texel * FoamTorn.LongCoarser, 0f, 0f, 0f));
        compute.SetTexture(longStep, TornLongNextId, longWaves);
        compute.SetTexture(longStep, TornLongEveryNextId, longEvery);
        WetSand.BindSeaTextures(compute, longStep);
        compute.Dispatch(longStep, side / 8, side / 8, 1);
        compute.SetTexture(step, TornLongId, longWaves);
        compute.SetTexture(step, TornLongEveryId, longEvery);
    }

    static double Mod(double a, double b) => a - System.Math.Floor(a / b) * b;
}
