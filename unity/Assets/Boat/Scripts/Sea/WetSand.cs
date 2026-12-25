using UnityEngine;

// Wet sand (B94): a square of ground round the view that remembers how long ago the sea last stood over each place (WetSand.compute), so the land's shader darkens and shines the sand where the waves have reached and lets it dry back to pale over a minute or so behind the water's edge. For looks only, on each machine; the waves that wet it are the same for everyone.
public class WetSand : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public ComputeShader compute;
    [Tooltip("Texels a side, and a texel's size (m).")]
    public int size = 512;
    public float texel = 0.3f;
    [Tooltip("Sand the sea left this many seconds ago is dry again.")]
    public float dries = 75f;
    [Tooltip("The shine of the water's film on the sand is gone in about this many seconds.")]
    public float shineLasts = 5f;
    [Tooltip("Seconds counted at most: a place the sea has not reached for this long reads as never wet.")]
    public float longest = 1000f;
    [Tooltip("Off: the land is drawn as if there were none (a picture to compare), while the square still keeps count.")]
    public bool drawn = true;

    RenderTexture now, next, cells, round;
    int step, rounded;
    long atX, atZ;
    bool placed;
    Vector4 rect;
    Texture2D one;

    static readonly int PrevId = Shader.PropertyToID("_Prev"), NextId = Shader.PropertyToID("_Next"), WindowId = Shader.PropertyToID("_Window"), MovedId = Shader.PropertyToID("_Moved"),
        TexId = Shader.PropertyToID("_WetSandTex"), CellsId = Shader.PropertyToID("_Cells"), RoundId = Shader.PropertyToID("_WetSandCells"), NextCellsId = Shader.PropertyToID("_NextCells"), DryById = Shader.PropertyToID("_DryBy"), RectId = Shader.PropertyToID("_WetSandRect"), LookId = Shader.PropertyToID("_WetSandLook");
    static readonly int[] SeaTextureIds = { Shader.PropertyToID("_SeaBed"), Shader.PropertyToID("_SeaShoreWay"), Shader.PropertyToID("_SeaStorms") };

    public const int GroupSide = 8, CellTexels = 4;
    public const float DriesLatest = 1.35f;

    public static WetSand Instance { get; private set; }

    public RenderTexture Texture => now;

    void OnEnable()
    {
        if (compute == null || !SystemInfo.supportsComputeShaders) { enabled = false; return; }
        Instance = this;
        step = compute.FindKernel("Step");
        rounded = compute.FindKernel("Round");
        now = Make("Wet sand A", size);
        next = Make("Wet sand B", size);
        cells = Make("Wet sand cells", size / CellTexels);
        round = Make("Wet sand cells and round them", size / CellTexels);
        placed = false;
    }

    RenderTexture Make(string name, int side)
    {
        var t = new RenderTexture(side, side, 0, RenderTextureFormat.RFloat, RenderTextureReadWrite.Linear)
        {
            name = name, enableRandomWrite = true, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave,
        };
        t.Create();
        var was = RenderTexture.active;
        RenderTexture.active = t;
        GL.Clear(false, true, new Color(-1f, 0f, 0f, 0f));
        RenderTexture.active = was;
        return t;
    }

    void OnDisable()
    {
        if (Instance == this) Instance = null;
        Shader.SetGlobalVector(RectId, Vector4.zero);
        foreach (var t in new[] { now, next, cells, round })
            if (t != null) { t.Release(); DestroyImmediate(t); }
        now = next = cells = round = null;
        if (one != null) DestroyImmediate(one);
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("WetSand.LateUpdate");
        var sea = theSea.InScene;
        var cam = Camera.main;
        if (sea == null || cam == null || now == null) return;
        long x = (long)System.Math.Floor(cam.transform.position.x / texel), z = (long)System.Math.Floor(cam.transform.position.z / texel);
        int movedX = placed ? (int)System.Math.Clamp(x - atX, -size, size) : size, movedZ = placed ? (int)System.Math.Clamp(z - atZ, -size, size) : size;
        atX = x; atZ = z; placed = true;
        var corner = new Vector2((float)((x - size / 2) * (double)texel), (float)((z - size / 2) * (double)texel));
        float dt = Mathf.Min(GameClock.Step, 5f);
        compute.SetVector(WindowId, new Vector4(corner.x, corner.y, texel, size));
        compute.SetVector(MovedId, new Vector4(movedX, movedZ, dt, longest));
        compute.SetTexture(step, PrevId, now);
        compute.SetTexture(step, NextId, next);
        compute.SetTexture(step, NextCellsId, cells);
        compute.SetFloat(DryById, dries * DriesLatest);
        BindSeaTextures(compute, step);
        compute.Dispatch(step, size / GroupSide, size / GroupSide, 1);
        compute.SetTexture(rounded, CellsId, cells);
        compute.SetTexture(rounded, NextCellsId, round);
        compute.Dispatch(rounded, size / (GroupSide * CellTexels), size / (GroupSide * CellTexels), 1);
        (now, next) = (next, now);
        rect = new Vector4(corner.x, corner.y, 1f / (size * texel), 1f);
        Shader.SetGlobalTexture(TexId, now);
        Shader.SetGlobalTexture(RoundId, round);
        Shader.SetGlobalVector(RectId, drawn ? rect : Vector4.zero);
        Shader.SetGlobalVector(LookId, new Vector4(dries, shineLasts, longest, 0f));
    }

    public static void BindSeaTextures(ComputeShader compute, int kernel)
    {
        foreach (int id in SeaTextureIds)
        {
            var t = Shader.GetGlobalTexture(id);
            compute.SetTexture(kernel, id, t != null ? t : Texture2D.blackTexture);
        }
    }

    public static float Wetness(float since, float dries) => since < 0f ? 0f : Mathf.Pow(Mathf.Clamp01(1f - since / dries), 1.5f);

    public float SinceAt(Vector2 xz)
    {
        if (now == null || rect.w < 0.5f) return -1f;
        var uv = (xz - new Vector2(rect.x, rect.y)) * rect.z;
        if (uv.x < 0f || uv.y < 0f || uv.x >= 1f || uv.y >= 1f) return -1f;
        if (one == null) one = new Texture2D(1, 1, TextureFormat.RGBAFloat, false, true) { hideFlags = HideFlags.DontSave };
        var was = RenderTexture.active;
        RenderTexture.active = now;
        one.ReadPixels(new Rect(Mathf.Floor(uv.x * size), Mathf.Floor(uv.y * size), 1, 1), 0, 0, false);
        one.Apply(false);
        RenderTexture.active = was;
        return one.GetPixel(0, 0).r;
    }
}
