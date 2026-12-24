// The looks of the sky and the sea, the game's own since D65 (the user, 2026-12-23): each is drawn at the strength it was judged at with no switch asked for. -not all-looks gives the sky and the sea of before, for the tools and for a machine that chokes; -not and a look's name leaves that one out, and a look given its own switch and number has that strength (-cloud-fluff 0.5). -clouds-light is no look: it is how a weaker machine draws them. -cirrus-combed is not one of these: it is off until it is made again.
public static class AllLooks
{
    public const string Flag = "-all-looks";

    public static readonly string[] Every =
    {
        "-cloud-fluff", "-cloud-gold", "-cloud-rim", "-cloud-sea", "-sunset-blue", "-afterglow", "-moon-silver", "-fog-drifts", "-shade-kept", "-evening-light", "-leaf-light", "-sea-blue", "-foam-torn", "-sea-glow",
    };

    public static float Strength(string[] args, string look, float off = 0f, float judged = 1f, float most = float.MaxValue)
    {
        var left = AllNew.LeftOut(args);
        return CommandLine.Strength(args, look, left.Contains(Flag) || left.Contains(look) ? off : judged, most);
    }

    public static string Said(string[] args)
    {
        var left = AllNew.LeftOut(args);
        if (left.Contains(Flag)) return $"LOOKS the sky and the sea of before ({AllNew.Without} {Flag.Substring(1)})";
        left.RemoveAll(name => System.Array.IndexOf(Every, name) < 0);
        return left.Count == 0 ? null : $"LOOKS left out: {string.Join(", ", left)}";
    }
}
