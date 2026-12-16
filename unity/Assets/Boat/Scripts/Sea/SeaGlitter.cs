using UnityEngine;

// The sun's glitter rougher along the wind than across it (experiment #1173; off unless -sea-glitter-along, the default unchanged): the water's unseen slopes split by Cox and Munk's fit, up and down the wind 0.00316 W, across it 0.003 + 0.00192 W, drawn by anisotropic GGX in Sea.shader.
public static class SeaGlitter
{
    public const string Flag = "-sea-glitter-along";

    public static bool On = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), Flag) >= 0;

    static readonly int Id = Shader.PropertyToID("_SeaGlitterAlong");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Set() => Shader.SetGlobalFloat(Id, On ? 1f : 0f);
}
