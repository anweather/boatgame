// Whether the island of dinosaurs has them (K44, #1634): asked for on the command line, off; every copy of the game in a crew is to be started alike, since the wood is laid round the herds' streets and its trees are solid, and with -made-islands and -island-plants, which raise and plant it.
public static class DinosaurSwitch
{
    public const string Asked = "-dinosaurs";

    public static bool On { get; set; } = CommandLine.Has(Asked);
}
