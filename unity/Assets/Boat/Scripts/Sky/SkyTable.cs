using UnityEngine;

// The sky from a small table (experiment #1106, the default since X47; -sky-march marches it as before, for comparison): once a frame the air's colour is marched into a 192 by 108 table from the eye's height (Shaders/SkyTable.shader), and the sky, the clouds' pass and the far line read it in place of marching the air for every pixel (SkyCommon.hlsl, AirSkyOrTable).
public sealed class SkyTable
{
    public const string MarchFlag = "-sky-march";
    public const int Wide = 192, High = 108;

    public static bool On = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), MarchFlag) < 0;

    static readonly int TableId = Shader.PropertyToID("_SkyTable"), OnId = Shader.PropertyToID("_SkyTableOn"), EyeId = Shader.PropertyToID("_SkyTableEye"), SizeId = Shader.PropertyToID("_SkyTableSize");

    readonly Material fill;
    readonly RenderTexture table;

    public SkyTable(Shader shader)
    {
        fill = new Material(shader) { hideFlags = HideFlags.DontSave };
        table = new RenderTexture(Wide, High, 0, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave, name = "Sky table" };
        table.Create();
    }

    public void Fill(float eyeHeight)
    {
        Shader.SetGlobalFloat(EyeId, eyeHeight);
        Shader.SetGlobalVector(SizeId, new Vector4(Wide, High));
        Graphics.Blit(null, table, fill);
        Shader.SetGlobalTexture(TableId, table);
        Shader.SetGlobalFloat(OnId, 1f);
    }

    public static void Off() => Shader.SetGlobalFloat(OnId, 0f);
}
