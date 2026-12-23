// Whether the islands' cliffs are broken rock (#1660): off unless the game is started with -broken-cliffs, and with it off nothing here is asked, so no island moves by a bit.
public static class BrokenCliffsSwitch
{
    public const string Asked = "-broken-cliffs";

    public static bool On(string[] args) => args != null && System.Array.IndexOf(args, Asked) >= 0;
}
