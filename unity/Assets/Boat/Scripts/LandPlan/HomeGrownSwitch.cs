// Whether a run raises the grown home island (C156, the default since C174): every run does, but one started with -home-today, which raises today's smaller island (a builder's flag for a before and after); -home-grown is still taken and changes nothing. Read before the first island is made; no setting and no menu row.
public static class HomeGrownSwitch
{
    public const string Asked = "-home-grown", Today = "-home-today";

    public static bool On(string[] args) => args == null || System.Array.IndexOf(args, Today) < 0;
}
