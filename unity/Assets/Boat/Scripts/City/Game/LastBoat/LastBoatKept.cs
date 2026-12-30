// What a save holds of the last boat (-last-boat): how it stands now (said, LastBoatSaid), kept here from one day's people to the next, and the text of a save that was opened, until the village takes it. Empty with no evening begun, and then a save has no line of it.
public sealed class LastBoatKept
{
    public static readonly LastBoatKept Now = new();

    public LastBoatSaid said = new();
    public string loaded;

    public string Saved => loaded ?? said.Text;

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset() => (Now.said, Now.loaded) = (new LastBoatSaid(), null);
}
