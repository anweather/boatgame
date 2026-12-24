// The crew's asks, coins and what they have earned, for the save (#1560): the one text the asks are written as (AsksSaved), kept here by whoever has them in play and read by whoever writes the save, so neither names the other. A load puts the saved text in Loaded; the trade takes it the next time it steps, and a game played without -trade hands it on untouched. Coins that lie on a bench go back into their purses first (BeforeSaved, SlipPay). Cleared as the game starts.
public static class AsksKept
{
    public static System.Func<string> Text;
    public static System.Action BeforeSaved;
    public static string Loaded;

    public static string Saved
    {
        get
        {
            BeforeSaved?.Invoke();
            return Loaded ?? Text?.Invoke() ?? "";
        }
    }

    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset()
    {
        Text = null;
        BeforeSaved = null;
        Loaded = null;
    }
}
