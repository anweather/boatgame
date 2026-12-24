// The looks of the sky and the sea, the game's own since D65 (the user, 2026-12-23): each is drawn at the strength it was judged at with no switch asked for. -not all-looks gives the sky and the sea of before, for the tools and for a machine that chokes; -not and a look's name leaves that one out, and a look given its own switch and number has that strength (-cloud-fluff 0.5). A player's build holds the shaders for none of the looks and for all of them (SkyLooks and SeaLooks NeedSingleLooks say what it leaves out), and a look left out is drawn by all with that look at nought; the shader of a mix or of one look alone, cheaper, is only in the Editor and in a build made for it (node tools/make/build.mjs --single-looks, BOAT_SINGLE_LOOKS), and DrawnByTheMix says for the log when that is missed. -clouds-light is no look: it is how a weaker machine draws them, and changes no shader. -cirrus-combed is not one of these: it is off until it is made again, and in no player's build.
public static class AllLooks
{
    public const string Flag = "-all-looks";

#if UNITY_5_3_OR_NEWER && !UNITY_EDITOR && !BOAT_SINGLE_LOOKS
    public const bool SingleInThisBuild = false;
#else
    public const bool SingleInThisBuild = true;
#endif

    public static readonly string[] Every =
    {
        "-cloud-fluff", "-cloud-gold", "-cloud-rim", "-cloud-sea", "-sunset-blue", "-afterglow", "-moon-silver", "-fog-drifts", "-shade-kept", "-evening-light", "-leaf-light", "-sea-blue", "-foam-torn", "-sea-glow", "-under-clear",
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

    public static string DrawnByTheMix(string asked, string drawn, bool combed = false) =>
        asked == drawn ? null : $"LOOKS drawn by {drawn}, the shader of every look, for {(asked == "" ? "a steady dusk or the beach with no look" : $"{asked}, whose own is left out of this build (node tools/make/build.mjs --single-looks keeps it)")}: what was not asked for is drawn at nought, at the whole's cost{(combed ? "; -cirrus-combed is not drawn, for this shader has not a line of it" : "")}";
}
