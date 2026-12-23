// Every new look of the sky and the sea turned on by one switch (-all-looks), each at the strength it was judged at, so one flag shows the whole; a look given its own switch and number keeps that number (-all-looks -cloud-fluff 0 shows all but the fluff), where the shaders for it are: always in the Editor, and in a build made for it (node tools/make/build.mjs --single-looks, BOAT_SINGLE_LOOKS). Any other build has the looks drawn by shaders of their own (Drawn) all or none (InThisBuild), and Refused says so for the log. -clouds-light is none of them: it is a cheaper picture for a weaker machine, not a look.
public static class AllLooks
{
    public const string Flag = "-all-looks";

#if UNITY_5_3_OR_NEWER && !UNITY_EDITOR && !BOAT_SINGLE_LOOKS
    public const bool SingleInThisBuild = false;
#else
    public const bool SingleInThisBuild = true;
#endif

    public static readonly string[] Drawn =
    {
        "-cloud-fluff", "-cloud-gold", "-cloud-rim", "-cloud-sea", "-cirrus-combed", "-afterglow", "-moon-silver", "-fog-drifts", "-sea-blue", "-foam-torn", "-sea-glow",
    };

    public static bool Asked(string[] args) => System.Array.IndexOf(args, Flag) >= 0;

    public static float Strength(string[] args, string look, float off = 0f, float judged = 1f, float most = float.MaxValue, bool single = SingleInThisBuild)
    {
        float together = Asked(args) ? judged : off;
        return single || System.Array.IndexOf(Drawn, look) < 0 ? CommandLine.Strength(args, look, together, most) : together;
    }

    public static string Refused(string[] args, bool single = SingleInThisBuild)
    {
        if (single) return null;
        string asked = string.Join(" ", System.Array.FindAll(Drawn, look => System.Array.IndexOf(args, look) >= 0));
        return asked == "" ? null : $"{asked}: not heeded, for this build has the new looks all or none and shows {(Asked(args) ? "all" : "none")} of them ({Flag} turns them all on); one built by node tools/make/build.mjs --single-looks has each by itself";
    }
}
