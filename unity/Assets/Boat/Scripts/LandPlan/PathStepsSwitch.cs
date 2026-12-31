// Whether the paths there are get steps of what lies there where they climb (704): -steps-of-what-lies. Without it no flight is looked for, nothing is cut into the ground and nothing is drawn.
public static class PathStepsSwitch
{
    public const string Asked = "-steps-of-what-lies";

    public static bool OnIn(string[] args) => args != null && System.Array.IndexOf(args, Asked) >= 0;
}
