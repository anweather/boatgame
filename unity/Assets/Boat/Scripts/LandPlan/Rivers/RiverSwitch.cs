// Whether the islands' rivers are made to be followed (#1756, Rivers/): off unless the game is started with -river-to-follow; first the valley isle's, from its spring to the sea, and its beaches gentler with it.
public static class RiverSwitch
{
    public const string Asked = "-river-to-follow";

    public static bool OnIn(string[] args) => args != null && System.Array.IndexOf(args, Asked) >= 0;
}
