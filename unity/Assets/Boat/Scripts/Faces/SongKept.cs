// What a crew knows of the old song, for the save and for its friends (behind -song-in-pieces): the text of its story (SongStory), kept here by whoever holds the story, read by whoever writes the save or carries it to another machine, so none names another. A load puts the saved text in Loaded and a friend's machine gets the host's by Told; the holder takes either the next time it looks. Cleared as the game starts, and always empty without the switch.
public static class SongKept
{
    public static System.Func<string> Text;
    public static System.Action<string> Told;
    public static string Loaded;

    public static string Saved => Loaded ?? Text?.Invoke() ?? "";

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        Text = null;
        Told = null;
        Loaded = null;
    }
}
