// Whether the paths there are get steps of what lies there where they climb (704): -steps-of-what-lies. Without it no flight is looked for, nothing is cut into the ground and nothing is drawn.
public static class StepsLook
{
    public const string Flag = "-steps-of-what-lies";

    public static bool Shown = CommandLine.Has(Flag);
}
