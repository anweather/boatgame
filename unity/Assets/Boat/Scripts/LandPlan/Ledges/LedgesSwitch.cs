// Whether one or two islands of a world have the pass through broken ledges (699, 704): -ledges-pass. Without it no island is looked at and nothing of it is read.
public static class LedgesSwitch
{
    public const string Asked = "-ledges-pass";

    public static bool OnIn(string[] args) => args != null && System.Array.IndexOf(args, Asked) >= 0;
}
