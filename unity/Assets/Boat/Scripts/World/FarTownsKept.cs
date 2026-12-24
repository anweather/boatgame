// What the crew has brought to the three far towns, was given there and did there (D67), for the save: the text of the crew's book (CityBook), kept here by whoever has the book and read by whoever writes the save, so neither names the other. A load puts the saved text in Loaded; the book takes it the next time it is looked at. Cleared as the game starts.
public static class FarTownsKept
{
    public const string PeakTown = "peak-hanging";

    public static bool Asked => CommandLine.Has(DarkPlaces.HollowFlag) || CommandLine.Has(StartPlace.Deep) || CommandLine.After(StartPlace.Town) == PeakTown;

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
