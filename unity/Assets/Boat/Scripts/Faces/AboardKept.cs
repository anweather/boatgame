// Where the village's people are as they are carried over the sea, for the save and for a crew's friends (behind -everybody-aboard; PeopleCarried's text), kept here as SongKept keeps the old song's: whoever holds it gives it, whoever writes the save or carries it to another machine asks here, so none names another. Always empty without the switch.
public static class AboardKept
{
    public const string Flag = "-everybody-aboard";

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
