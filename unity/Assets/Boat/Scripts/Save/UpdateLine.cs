// The line the launcher hands the game about its updates (T87, B337), for the start screen to show, and its words for each case: plain C#, no Unity; the game reads it from its arguments and the launcher links this same file.
public static class UpdateLine
{
    public const string Flag = "-update-line";
    public const string Stable = "stable";
    public const string HoldShift = "hold Shift as Boat starts";

    public static string From(string[] args)
    {
        if (args == null) return null;
        for (int i = 0; i + 1 < args.Length; i++)
            if (args[i] == Flag && !string.IsNullOrWhiteSpace(args[i + 1])) return args[i + 1].Trim();
        return null;
    }

    public static string Boat(string version, string channel) =>
        "Boat " + version + (string.IsNullOrEmpty(channel) || channel == Stable ? "" : " (" + channel + ")");

    public const string NotInstalled = "Boat: this copy was not installed by its setup, so it does not update itself.";

    public static string StayingOn(string version, string channel) =>
        $"{Boat(version, channel)}, staying on this version. To take updates again, {HoldShift}.";

    public static string NoPlaceToLook(string version) => $"Boat {version}. This copy has no place to look for updates.";

    public static string NoAnswerYet(string version, string channel) =>
        $"{Boat(version, channel)}. Updates not checked yet: still asking. A newer Boat, if there is one, starts next time.";

    public static string NoInternet(string version, string channel) =>
        $"{Boat(version, channel)}. Updates not checked: no internet. They are checked again next start.";

    public static string UpToDate(string version, string channel) => $"{Boat(version, channel)}, up to date.";

    public static string Downloading(string version, string channel, string target) =>
        $"{Boat(version, channel)}. Boat {target} is downloading and starts next time.";

    public static string UpdateFailed(string version, string channel, string target) =>
        $"{Boat(version, channel)}. The update to {target} failed; it is tried again next start.";

    public static string NothingToGoBackTo(string version, string channel) =>
        $"{Boat(version, channel)}. There is no earlier version to go back to, so this one stays. To take updates again, {HoldShift}.";

    public static string GoingBackFailed(string version, string channel) =>
        $"{Boat(version, channel)}. Going back failed, so this version stays. To try again or take updates again, {HoldShift}.";
}
