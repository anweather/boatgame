using UnityEngine;

// The ground's shade experiment (#1145): with -ground-shade the island's ground and its grass take the screen's ambient occlusion on their sky light (_GroundShade, read by Land.shader and Grass.shader where URP works it out), so a hut's foot, a beached hull or a rock in the grass sits on the ground; without it, the default, they take none, as before.
public static class GroundShade
{
    public const string Flag = "-ground-shade";

    static readonly int ShadeId = Shader.PropertyToID("_GroundShade");

    public static bool On { get; private set; } = Read(System.Environment.GetCommandLineArgs());

    public static bool Read(string[] args) => System.Array.IndexOf(args, Flag) >= 0;

    public static void Choose(bool on)
    {
        On = on;
        Apply();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Apply() => Shader.SetGlobalFloat(ShadeId, On ? 1f : 0f);
}
