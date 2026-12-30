// Whether the valley isle's mountains are worn by thousands of years of water (#1770, Worn/): off unless the game is started with -worn-valley, and then nothing here is asked.
public static class WornValleySwitch
{
    public const string Asked = "-worn-valley";

    public static bool OnIn(string[] args) => args != null && System.Array.IndexOf(args, Asked) >= 0;
}
