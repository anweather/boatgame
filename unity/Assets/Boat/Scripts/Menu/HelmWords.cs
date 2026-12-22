// What the debug panel (F2, HelmHud) says (B485): the test helm's keys, shown only with the test helm on, in plain words; the skip points; and its readout in the glossary's plain words, with the sailing word in brackets where it teaches one.
public static class HelmWords
{
    public const string TestHelmKeys = "Test helm (F1): W/S row or motor · A/D steer · Q/E the sail's rope in and out · R raise the sail · F reef or furl it · Space trim by itself · B bail · right mouse look · wheel zoom";

    public const string TestHelmMore = "Tab the test helm's next boat · Backspace puts it back at its start · [ ] wind strength · , . wind direction · \\ the weather's wind again · 9 0 time of day";

    public const string SkipPoints = "<b>Skip points:</b> <b>F6</b> the raft, built · <b>F7</b> the village · <b>F8</b> a storm · <b>F9</b> the open sea · <b>F11</b> the flax";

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
