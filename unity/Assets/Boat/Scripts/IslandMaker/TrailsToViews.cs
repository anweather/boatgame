// Whether trails lead on to a seat with a view that gives away where to go next (D35, D36), on the near isle and on about one ordinary island in three: asked for on the command line; a crew's games are to be started alike, for the seats, the stumps and the wrecks are solid.
public static class TrailsToViews
{
    public const string Asked = "-trails-to-views";

    public static bool On { get; set; } = CommandLine.Has(Asked);
}
