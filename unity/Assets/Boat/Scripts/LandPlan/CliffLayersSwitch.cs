// Whether the islands' broken cliffs are built in the layers of their own rock (#1660, StoneLayers): -cliffs-in-layers beside -broken-cliffs, one of the new parts everybody has (D66); without it no layer is counted and nothing of its paint is compiled in.
public static class CliffLayersSwitch
{
    public const string Asked = "-cliffs-in-layers";

    public static bool On = OnIn(CommandLine.Given);

    public static bool OnIn(string[] args) => args != null && System.Array.IndexOf(args, Asked) >= 0;
}
