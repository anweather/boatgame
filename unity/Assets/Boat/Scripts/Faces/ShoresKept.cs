// What the crew has been told of shores and what it has met on the way to them, for the save (-somebody-knows): the text of the crew's book (KnownShores), kept here by whoever has the book and read by whoever writes the save, so neither names the other. A load puts the saved text in Loaded; the book takes it the next time it is looked at. Cleared as the game starts.
public static class ShoresKept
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
