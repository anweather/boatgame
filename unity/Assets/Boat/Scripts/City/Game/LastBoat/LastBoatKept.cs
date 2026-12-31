// What a save holds of the last boat (-last-boat): how it stands now (said, LastBoatSaid), kept here from one day's people to the next, and the text of a save that was opened, until the village takes it. Empty with no evening begun, and then a save has no line of it.
public sealed class LastBoatKept
{
    public static readonly LastBoatKept Now = new();

    public LastBoatSaid said = new();
    public string loaded;

    int me;

    public bool Becomes(int now, bool keeps)
    {
        if (now == me) return false;
        me = now;
        if (keeps) return false;
        bool had = said.evening != LastEvening.Not;
        (said, loaded) = (new LastBoatSaid(), null);
        return had;
    }

    public string Saved => loaded ?? said.Text;

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset() => (Now.said, Now.loaded, Now.me) = (new LastBoatSaid(), null, 0);
}
