// The boats this world's own crews have scratched into the wall of the ring with one gap (brief 440), for the save: the wall's own text (WaitedWall), kept here by whoever has the wall and read by whoever writes the save, so neither names the other. A load puts the saved text in Loaded; the wall takes it the next time it is looked at, and until then it is what is saved again. Cleared as the game starts.
public static class WaitedKept
{
    public static System.Func<string> Text;
    public static string Loaded;

    public static string Saved => Loaded ?? Text?.Invoke() ?? "";

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        Text = null;
        Loaded = null;
    }
}
