// Whether the islands' broken cliffs are built in the layers of their own rock (#1660, StoneLayers): off unless the game is started with -cliffs-in-layers beside -broken-cliffs, and with it off no layer is counted and nothing of its paint is compiled in.
public static class CliffLayersSwitch
{
    public const string Asked = "-cliffs-in-layers";

    public static bool On(string[] args) => args != null && System.Array.IndexOf(args, Asked) >= 0;
}
