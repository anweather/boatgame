using UnityEngine;

// The still things' foam experiment (#1131): with -still-foam the sea whitens in a ragged ring where it meets something standing in it (a pile, a post, a rock, a still hull), found by the scene's depth just behind the water and its normals standing up, rising and draining as the water does (_StillFoam, Sea.shader, SeaNear.hlsl's StillFoam); without it, the default, the sea meets them with a clean edge as before.
public static class StillFoam
{
    public const string Flag = "-still-foam";

    static readonly int FoamId = Shader.PropertyToID("_StillFoam");

    public static bool On { get; private set; } = Read(System.Environment.GetCommandLineArgs());

    public static bool Read(string[] args) => System.Array.IndexOf(args, Flag) >= 0;

    public static void Choose(bool on)
    {
        On = on;
        Apply();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Apply() => Shader.SetGlobalFloat(FoamId, On ? 1f : 0f);
}
