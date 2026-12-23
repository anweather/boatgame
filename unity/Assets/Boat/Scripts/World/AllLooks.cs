// Every new look of the sky and the sea turned on by one switch (-all-looks), each at the strength it was judged at, so one flag shows the whole; a look given its own switch and number keeps that number (-all-looks -cloud-fluff 0 shows all but the fluff; -all-looks -not cloud-fluff does too). A player's build holds the shaders for none of the looks, for all of them and for any mix (SkyLooks and SeaLooks NeedSingleLooks say what it leaves out), so it draws whatever is asked for; the shader of one look alone, cheaper than the mix, is only in the Editor and in a build made for it (node tools/make/build.mjs --single-looks, BOAT_SINGLE_LOOKS), and DrawnByTheMix says for the log when that is missed. -clouds-light is none of them: it is a cheaper picture for a weaker machine, not a look, and changes no shader.
public static class AllLooks
{
    public const string Flag = "-all-looks";

#if UNITY_5_3_OR_NEWER && !UNITY_EDITOR && !BOAT_SINGLE_LOOKS
    public const bool SingleInThisBuild = false;
#else
    public const bool SingleInThisBuild = true;
#endif

    public static bool Asked(string[] args) => System.Array.IndexOf(args, Flag) >= 0;

    public static float Strength(string[] args, string look, float off = 0f, float judged = 1f, float most = float.MaxValue) =>
        CommandLine.Strength(args, look, Asked(args) && !AllNew.LeftOut(args).Contains(look) ? judged : off, most);

    public static string DrawnByTheMix(string asked, string drawn) =>
        asked == drawn ? null : $"LOOKS drawn by {drawn}, the shader of every mix, for {(asked == "" ? "a steady dusk or the beach with no look" : $"{asked}, whose own is left out of this build (node tools/make/build.mjs --single-looks keeps it)")}: the picture asked for, at the mix's cost";
}
