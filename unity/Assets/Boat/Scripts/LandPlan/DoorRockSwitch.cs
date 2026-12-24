// Whether the Evening Door stands in its broken rock (#1660): off unless the game is started with -evening-door-rock, and with it off the rock's file is not read and nothing of the Door is changed.
public static class DoorRockSwitch
{
    public const string Asked = "-evening-door-rock";

    public static bool On(string[] args) => args != null && System.Array.IndexOf(args, Asked) >= 0;
}
