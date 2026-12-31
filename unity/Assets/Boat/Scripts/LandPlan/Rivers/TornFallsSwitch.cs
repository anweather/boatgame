// Whether a river's fall is torn water (612): -torn-falls, off; without it a fall is the one sheet it was, and nothing of the other is made or drawn.
public static class TornFallsSwitch
{
    public const string Asked = "-torn-falls";

    public static bool OnIn(string[] args) => args != null && System.Array.IndexOf(args, Asked) >= 0;
}
