using UnityEngine;

// F42's candidate looks for a generated island's ground from above, picked with -made-grain <n> (0 as before; 1 toned
// to the hand-made islands' brightness; 2 toned with seeded patches; 3 toned with the hand-made islands' own layers).
public static class MadeGrainSwitch
{
    static readonly int MadeGrainId = Shader.PropertyToID("_MadeGrain");

    public static int Chosen { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Read()
    {
        var args = System.Environment.GetCommandLineArgs();
        int at = System.Array.IndexOf(args, "-made-grain");
        Chosen = at >= 0 && at + 1 < args.Length && int.TryParse(args[at + 1], out int n) ? Mathf.Clamp(n, 0, 3) : 0;
        Shader.SetGlobalFloat(MadeGrainId, Chosen);
    }
}
