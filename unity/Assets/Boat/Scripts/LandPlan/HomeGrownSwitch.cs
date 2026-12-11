// Whether a run raises the grown home island (C156): a builder's flag on the command line, read before the first island is made; no setting and no menu row.
public static class HomeGrownSwitch
{
    public const string Asked = "-home-grown";

    public static bool On(string[] args) => args != null && System.Array.IndexOf(args, Asked) >= 0;
}
