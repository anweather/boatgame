// The words at the foot of the picture while friends sit to let time pass (#1667), and how what one's own machine says of it goes with the rest's code to the others: whether one asks, whether one was asked, and whether something roused one.
public static class SitWords
{
    public const string Flag = "-sit-together";
    public const string SitsDown = " is sitting down to let time pass. Sit too?", GotUp = " got up.", LookedUp = " looked up: somebody or something is there.", StillUp = "Still up: ", WasAsked = " (asked)", Nobody = "Your friend";
    public const int AsksBit = 8, ToldBit = 16, RousedBit = 32;

    public static int Code(int rest, bool asks, bool told, bool roused = false) => rest | (asks ? AsksBit : 0) | (told ? ToldBit : 0) | (roused ? RousedBit : 0);

    public static bool Roused(int code) => (code & RousedBit) != 0;

    public static bool Asks(int code) => (code & AsksBit) != 0;

    public static bool Told(int code) => (code & ToldBit) != 0;
}
