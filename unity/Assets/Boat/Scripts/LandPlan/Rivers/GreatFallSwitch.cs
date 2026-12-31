// Whether one island of a world has a great fall one can walk behind (634): -great-fall, off, and only with -river-to-follow and -torn-falls; without it every river is what it was and nothing of the place is made.
public static class GreatFallSwitch
{
    public const string Asked = "-great-fall";

    public static bool OnIn(string[] args) => args != null && System.Array.IndexOf(args, Asked) >= 0;
}
