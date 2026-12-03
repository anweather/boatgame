using UnityEngine;

// The sea's small waves (D12): every wave shorter than the wave bank's shortest, down to a few
// centimetres, as three tiling squares of sea worked out on the graphics card each frame
// (SmallWaves.compute: an FFT, some 65,000 waves a square). Each wave runs at its own speed, so the
// pattern is always re-forming as real ripples do; a picture of ripples slid across the sea never did.
//
// Each wave's phase is fixed by the seed and the shared clock (D2), and which way the most of them
// run follows the wind. How steep they are is the sea shader's business (it knows the wind and the
// gusts at each place): the squares are worked out for slopes with a variance of 1.
//
// For looks only: nothing floats on these (boats float on the wave bank), so the sea stays one
// function (D3).
[ExecuteAlways]
public class SmallWaves : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public static SmallWaves InEditor { get; private set; }

    public ComputeShader compute;
    public int seed = 1;

    /// <summary>Each square's side (m): none a whole multiple of another, so their repeats never line up.</summary>
    public static readonly float[] Sizes = { 37f, 7.3f, 1.45f };
    /// <summary>The longest of the small waves (m): the wave bank has everything longer.</summary>
    public const float Longest = 3.5f;
    /// <summary>The waves' speeds are whole multiples of one turn in this many seconds, so the clock can
    /// loop without a jump.</summary>
    public const double Loop = 120.0;

    const int N = 256, Stages = 8;

    RenderTexture ping, pong;
    readonly RenderTexture[] squares = new RenderTexture[3];
    int spectrum, step, assemble;

    static readonly int OutId = Shader.PropertyToID("_Out"), InId = Shader.PropertyToID("_In"), FinalId = Shader.PropertyToID("_Final"),
        SizesId = Shader.PropertyToID("_Sizes"), KLowId = Shader.PropertyToID("_KLow"), KHighId = Shader.PropertyToID("_KHigh"),
        WindId = Shader.PropertyToID("_Wind"), TimeId = Shader.PropertyToID("_Time"), Omega0Id = Shader.PropertyToID("_Omega0"),
        SeedId = Shader.PropertyToID("_Seed"), StageId = Shader.PropertyToID("_Stage"), VerticalId = Shader.PropertyToID("_Vertical"),
        FirstId = Shader.PropertyToID("_First"), CascadeId = Shader.PropertyToID("_Cascade");
    static readonly int[] SquareIds = { Shader.PropertyToID("_SeaSmall0"), Shader.PropertyToID("_SeaSmall1"), Shader.PropertyToID("_SeaSmall2") };
    static readonly int SmallSizeId = Shader.PropertyToID("_SeaSmallSize"), ShiftAId = Shader.PropertyToID("_SeaSmallShiftA"),
        ShiftBId = Shader.PropertyToID("_SeaSmallShiftB"), OctavesId = Shader.PropertyToID("_SeaSmallOctaves");

    /// <summary>Each square's waves: wavenumbers from and to (rad/m). A square holds waves from four of its
    /// texels long up to where the next bigger square takes over.</summary>
    public static (float low, float high) Band(int square)
    {
        float high = Mathf.PI * N / (2f * Sizes[square]);
        float low = square == 0 ? 2f * Mathf.PI / Longest : Mathf.PI * N / (2f * Sizes[square - 1]);
        return (low, high);
    }

    void OnEnable()
    {
        if (compute == null || !SystemInfo.supportsComputeShaders)
        {
            if (Application.isPlaying) enabled = false;
            return;
        }
        if (!Application.isPlaying) InEditor = this;
        spectrum = compute.FindKernel("Spectrum");
        step = compute.FindKernel("Step");
        assemble = compute.FindKernel("Assemble");
        ping = Working("Small waves A");
        pong = Working("Small waves B");
        for (int i = 0; i < 3; i++)
        {
            squares[i] = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear)
            {
                name = "Small waves " + i, enableRandomWrite = true, useMipMap = true, autoGenerateMips = false,
                wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear, anisoLevel = 8, hideFlags = HideFlags.DontSave,
            };
            squares[i].Create();
        }
    }

    static RenderTexture Working(string name)
    {
        var t = new RenderTexture(N, N, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear)
        {
            name = name, dimension = UnityEngine.Rendering.TextureDimension.Tex2DArray, volumeDepth = 3,
            enableRandomWrite = true, filterMode = FilterMode.Point, hideFlags = HideFlags.DontSave,
        };
        t.Create();
        return t;
    }

    void OnDisable()
    {
        if (InEditor == this) InEditor = null;
        Shader.SetGlobalVector(SmallSizeId, Vector4.zero);
        foreach (var t in new[] { ping, pong, squares[0], squares[1], squares[2] })
            if (t != null) { t.Release(); DestroyImmediate(t); }
        ping = pong = null;
    }

    void Update()
    {
        using var cost = Cost.Of("SmallWaves.Update");
        Work();
    }

    public void Work()
    {
        var sea = theSea.InScene;
        if (sea == null || ping == null) return;
        var wind = sea.weather.Wind;
        var toward = new Vector2(wind.x, wind.z);
        toward = toward.sqrMagnitude > 1e-6f ? toward.normalized : Vector2.right;

        Vector4 low = default, high = default;
        for (int i = 0; i < 3; i++) (low[i], high[i]) = Band(i);
        // Equal slope in every octave: the whole comes to 1 over all the small waves.
        float norm = 1f / (2f * Mathf.PI * Mathf.Log(high[2] / low[0]));
        compute.SetVector(SizesId, new Vector4(Sizes[0], Sizes[1], Sizes[2], 0f));
        compute.SetVector(KLowId, low);
        compute.SetVector(KHighId, high);
        compute.SetVector(WindId, new Vector4(toward.x, toward.y, low[0], norm));
        compute.SetFloat(TimeId, (float)(GameClock.Now % Loop));
        compute.SetFloat(Omega0Id, (float)(2.0 * System.Math.PI / Loop));
        compute.SetInt(SeedId, seed);

        compute.SetTexture(spectrum, OutId, ping);
        compute.Dispatch(spectrum, N / 8, N / 8, 3);
        RenderTexture from = ping, to = pong;
        for (int vertical = 0; vertical < 2; vertical++)
            for (int stage = 0; stage < Stages; stage++)
            {
                compute.SetInt(StageId, stage);
                compute.SetInt(VerticalId, vertical);
                compute.SetInt(FirstId, stage == 0 ? 1 : 0);
                compute.SetTexture(step, InId, from);
                compute.SetTexture(step, OutId, to);
                compute.Dispatch(step, N / 8, N / 8, 3);
                (from, to) = (to, from);
            }
        for (int i = 0; i < 3; i++)
        {
            compute.SetInt(CascadeId, i);
            compute.SetTexture(assemble, InId, from);
            compute.SetTexture(assemble, FinalId, squares[i]);
            compute.Dispatch(assemble, N / 8, N / 8, 1);
            squares[i].GenerateMips();
            Shader.SetGlobalTexture(SquareIds[i], squares[i]);
        }

        // Where the sea's mesh is within each square's repeat, worked out in double precision: the
        // shader lays the squares from the mesh's own middle, so they stay sharp far from the world's.
        var at = sea.Origin;
        Vector2 Shift(int i) => new((float)(Mod(at.x, Sizes[i]) / Sizes[i]), (float)(Mod(at.z, Sizes[i]) / Sizes[i]));
        Vector2 s0 = Shift(0), s1 = Shift(1), s2 = Shift(2);
        Shader.SetGlobalVector(ShiftAId, new Vector4(s0.x, s0.y, s1.x, s1.y));
        Shader.SetGlobalVector(ShiftBId, new Vector4(s2.x, s2.y, 0f, 0f));
        Shader.SetGlobalVector(SmallSizeId, new Vector4(Sizes[0], Sizes[1], Sizes[2], 1f));
        // How many octaves of wavelength each square holds (its share of the slopes, and how many
        // halvings of its texture it takes to lose them all).
        Shader.SetGlobalVector(OctavesId, new Vector4(Mathf.Log(high[0] / low[0], 2f), Mathf.Log(high[1] / low[1], 2f), Mathf.Log(high[2] / low[2], 2f), Mathf.Log(high[2] / low[0], 2f)));
    }

    static double Mod(double a, double b) => a - System.Math.Floor(a / b) * b;

    /// <summary>A square's texture (rg the slope, b the height, a the squeeze), for checks.</summary>
    public RenderTexture Square(int i) => squares[i];
}
