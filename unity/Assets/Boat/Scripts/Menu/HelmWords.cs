// What the debug panel (F2, DebugReadout) says (B485): the test helm's keys, shown only with the test helm on, in plain words; the skip points; and its readout in the glossary's plain words, with the sailing word in brackets where it teaches one.
public static class HelmWords
{
    public const string TestHelmKeys = "Test helm (F1): W/S row or motor · A/D steer · Q/E the sail's rope in and out · R raise the sail · F reef or furl it · Space trim by itself · B bail · right mouse look · wheel zoom";

    public const string TestHelmMore = "Tab the test helm's next boat · Backspace puts it back at its start · [ ] wind strength · , . wind direction · \\ the weather's wind again · 9 0 time of day";

    public const string SkipPoints = "<b>Skip points:</b> <b>F6</b> the raft, built · <b>F7</b> the village · <b>F8</b> a storm · <b>F9</b> the open sea · <b>F11</b> the flax";

    const string Aboard = "WASD walk · mouse look · left / right mouse button: take hold with that hand · what you hold decides what WASD does · Space at the edge: over the side · C crouch, sit, lie back · take hold of a boat to climb aboard · Esc frees the mouse";

    const string Everywhere = "\n<b>F1</b> hands / helm keys   <b>F2</b> this panel   <b>F3</b> frame times" +
        "\n<b>F4</b> time at normal speed   <b>F5</b> time faster (x2, 3, 6, 12, 30)   <b>Shift F5</b> the whole game faster (x2, 4, 8)   <b>H</b> hides the keys" +
        "\n<b>Shift</b> run   <b>Space / X</b> jump   <b>Alt+Enter</b> window / full screen\n" + SkipPoints + "\n<b>F10</b> a note (a picture and where you are)   <b>M</b> mute your voice   <b>Esc</b> the menu (play together, save, load, leave)";

    public static string Keys(bool aboard) => (aboard ? Aboard : TestHelmKeys + "\n" + TestHelmMore) + Everywhere;

    public const string SkipTo = "Skip to:";

    public const string Flapping = "flapping (luffing)", Stalled = "stalled: ease the sail out", Pulling = "pulling", Furled = "furled";

    public static string Trim(bool furled, bool luffing, bool stalled) =>
        furled ? Furled : luffing ? "<color=#ffcc55>" + Flapping + "</color>" : stalled ? Stalled : Pulling;

    public static string WindOffTheBow(float degrees) => $"wind {degrees:0}° off the bow";

    public static string SidewaysDrift(float degrees) => $"sideways drift {degrees:0}°";

    public const string Full = "full of water", TakingOn = "taking on water";

    public static string PointOfSail(float offWind, bool square)
    {
        if (offWind < (square ? 60f : 42f)) return "head to wind (in irons)";
        if (offWind < 100f) return "close reach";
        if (offWind < 155f) return "broad reach";
        return "run";
    }
}
