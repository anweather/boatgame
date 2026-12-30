// Whether the ground at a cliff's foot is fallen blocks sunk in soil and grass, and a river's fall torn water (597): -cliff-feet, off; without it neither shape nor paint is asked for, and no island moves by a bit.
public static class CliffFeetSwitch
{
    public const string Asked = "-cliff-feet";

    public static bool OnIn(string[] args) => args != null && System.Array.IndexOf(args, Asked) >= 0;
}
