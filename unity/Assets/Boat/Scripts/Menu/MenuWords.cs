// What the menu says that changes with what the player does: the join code screen's title, hint and middle word, why a friend's game has no Save, where the log says a crew mate was saved, the Play together page's Join row, the Keys page for keys and mouse or for a pad, and each setting's value as the Settings page shows it.
public static class MenuWords
{
    public const string CodeTitle = "Your friend's join code";
    public const string CodeHintKeys = "Type the code, or click its letters · Backspace or right click takes one back · Enter joins · Esc goes back";
    public const string CodeHintPad = "Point the stick at a letter, A takes it · X takes one back · B goes back";
    public const string TypedBox = "Or type a join code or an address";
    public const string OpensMicrophone = "Host, or a join code, opens your microphone so that your friends hear you; <b>M</b> mutes you.";
    public const string OpensMuted = "Your microphone stays muted when you host or join; <b>M</b> opens it.";
    public const string TheShell = "The small shell in the corner is open while your microphone is.";

    public static string BeforeTheMicrophone(bool muted) => muted ? OpensMuted : OpensMicrophone;

    public static string MicrophoneRow(bool muted) => "Your microphone: " + (muted ? "muted" : "open");

    public const string JoinWithCode = "Join with a code";
    public const string HostSaves = "Your friend's game: the host saves it.";

    public static readonly float[] WordsSizes = { 1f, 1.2f, 1.45f, 1.75f };

    public static string WordsSize(float v) => (int)v switch { 0 => "As they are", 1 => "Larger", 2 => "Large", _ => "Largest" };

    public static string WordsGlow(float v) => (int)v switch { 0 => "Soft", 1 => "Stronger", _ => "Strongest" };

    public static string CodeHint(bool byPad) => byPad ? CodeHintPad : CodeHintKeys;

    public static string CodeMiddle(string code, int length, char? aimed)
    {
        int have = code?.Length ?? 0;
        if (have >= length) return "Join";
        if (aimed.HasValue) return aimed.Value.ToString();
        return $"{length - have} more";
    }

    public static bool IsAddress(string typed)
    {
        string t = (typed ?? "").Trim();
        return t.Contains(".") || t == "localhost";
    }

    public static string JoinTyped(string typed)
    {
        string t = (typed ?? "").Trim();
        return IsAddress(t) ? $"Join {t} on this network" : "Join " + t.ToUpperInvariant();
    }

    public static string NoteKept(string where) => $"Playtest note  <b>F10</b>{where}: a picture and a line, kept in the notes folder beside your saves";

    public static string WhereSaved(bool aboard, bool onShip, int ownRaft) =>
        !aboard ? ", ashore" : onShip ? ", aboard the ship" : ownRaft >= 0 ? $", aboard own raft {ownRaft + 1}" : ", aboard";

    public static string Moving(string up, string left, string down, string right)
    {
        foreach (string k in new[] { up, left, down, right })
            if (k == null || k.Length != 1) return "WASD";
        string all = (up + left + down + right).ToUpperInvariant();
        return all is "WASD" ? all : string.Join(" ", up, left, down, right).ToUpperInvariant();
    }

    public static string Keys(bool byPad, string moves = "WASD") => byPad
        ? "Move  <b>left stick</b>      Look  <b>right stick</b>\n" +
          "Run  <b>press the left stick</b>      Jump  <b>A</b>      Rest  <b>B</b>\n" +
          "Hands  <b>left and right triggers</b>: hold one down to take hold with that hand, let go to drop\n" +
          "Raise an open hand  <b>left or right bumper</b>, held, with your hands empty: a greeting, and somebody near may answer\n" +
          "What you hold decides what the left stick does. To throw, pull the other, empty hand's trigger to wind up, then let go.\n" +
          "Menu  <b>Start</b>      Mute your voice  <b>M</b> on the keyboard\n" +
          NoteKept(" on the keyboard")
        : $"Move  <b>{moves}</b>      Look  <b>mouse</b>      Run  <b>Shift</b>\n" +
          "Jump  <b>Space</b>      Rest  <b>C</b>\n" +
          "Hands  <b>left and right mouse</b>: hold one down to take hold with that hand, let go to drop\n" +
          "Raise an open hand  <b>middle mouse</b> or <b>E</b>, held, with your hands empty: a greeting, and somebody near may answer\n" +
          $"What you hold decides what {moves} does. To throw, close the other, empty hand to wind up, then let go.\n" +
          "Menu  <b>Esc</b>      Mute your voice  <b>M</b>\n" +
          NoteKept("");

    public static string Percent(float v) => $"{System.Math.Round(v * 100.0, System.MidpointRounding.AwayFromZero):0}%";

    public static string Times(float v) => "x" + System.Math.Round(v, 2).ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);

    public static string ScreenSize(int width, int height) => width > 0 && height > 0 ? $"{width} x {height}" : "";

    public static string Detail(float v)
    {
        int d = (int)System.Math.Round(v);
        return d <= 0 ? "low" : d == 1 ? "middle" : "high";
    }

    public static string PicturesASecond(int most) => most == PicturePace.ByItself ? "by itself" : most == PicturePace.AllItCan ? "all it can" : "at most " + most.ToString(System.Globalization.CultureInfo.InvariantCulture);

    public static string PicturesAbout(int most) => most == PicturePace.ByItself ? "As many as the computer can, but 60 on a battery and in the menu." : "";

    public static string PictureSize(int size) => size <= 0 ? "by itself" : size + "%";

    public static string Edges(int smoothing, bool byFilter) => smoothing == EdgeSmoothing.Off ? "off" : smoothing == EdgeSmoothing.On ? "on" : byFilter ? "by itself: lighter" : "by itself: full";

    public static string EdgesAbout(int smoothing, bool byFilter) => smoothing == EdgeSmoothing.ByItself && byFilter
        ? "The game chose a lighter smoothing by itself, because the full one is slow on this computer's graphics card. Set it to on to have the full one."
        : "";

    public static string Degrees(float v) => $"{System.Math.Round(v, System.MidpointRounding.AwayFromZero):0}°";
}
