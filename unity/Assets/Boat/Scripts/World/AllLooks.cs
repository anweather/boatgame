// Every new look of the sky and the sea turned on by one switch (-all-looks), each at the strength it was judged at, so one flag shows the whole; a look given its own switch and number keeps that number (-all-looks -cloud-fluff 0 shows all but the fluff; -all-looks -not cloud-fluff does too). -clouds-light is none of them: it is a cheaper picture for a weaker machine, not a look.
public static class AllLooks
{
    public const string Flag = "-all-looks";

    public static bool Asked(string[] args) => System.Array.IndexOf(args, Flag) >= 0;

    public static float Strength(string[] args, string look, float off = 0f, float judged = 1f, float most = float.MaxValue) =>
        CommandLine.Strength(args, look, Asked(args) && !AllNew.LeftOut(args).Contains(look) ? judged : off, most);
}
