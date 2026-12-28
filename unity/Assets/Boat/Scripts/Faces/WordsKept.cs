// What has been said to the crew, for the save (#1567): the text the village's book of spoken lines is written as (SpokenBook), kept here by whoever has the book and read by whoever writes the save, so neither names the other. A load puts the saved text in Loaded; the book takes it the next time it is looked at. Cleared as the game starts.
public static class WordsKept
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
