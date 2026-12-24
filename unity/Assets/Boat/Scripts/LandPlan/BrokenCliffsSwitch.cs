// Whether the islands' cliffs are broken rock (#1660): -broken-cliffs, one of the new parts everybody has (D66); without it nothing here is asked, so no island moves by a bit.
public static class BrokenCliffsSwitch
{
    public const string Asked = "-broken-cliffs";

    public static bool On(string[] args) => args != null && System.Array.IndexOf(args, Asked) >= 0;
}
