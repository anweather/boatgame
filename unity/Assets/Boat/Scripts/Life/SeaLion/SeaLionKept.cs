using System;

// What a save holds of the sea lion on the oars (#1782): its text, asked for by whoever writes the save and left in loaded by whoever reads one, so neither names the other. Empty with no sea lion ashore and both oars on the raft, and then a save has no line of it.
public sealed class SeaLionKept
{
    public static readonly SeaLionKept Now = new();

    public Func<string> text;
    public string loaded;

    public string Saved => loaded ?? text?.Invoke() ?? "";

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset() => Now.text = null;
}
