using System.Globalization;

// Where the storm that ruins the village stands, as one line of text for the save and for a friend who joins (S06): the day of the world's clock it began (0 not begun), how many days its signs last, and, once it is past, what it left of the village as the village's own text (HomeVillageRuin.Text). The storm itself is worked out from these, so it goes on as it was from any moment.
public struct RuinSaved
{
    public const string First = "ruin1";
    const char Between = ';';

    public float day, signDays;
    public string village;

    public readonly bool Begun => day > 0f;

    public readonly string Text => string.Join(Between.ToString(), First, day.ToString("R", CultureInfo.InvariantCulture), signDays.ToString("R", CultureInfo.InvariantCulture), village ?? "");

    public static bool TryRead(string text, out RuinSaved saved)
    {
        saved = default;
        if (string.IsNullOrEmpty(text)) return true;
        var parts = text.Split(new[] { Between }, 4);
        if (parts.Length != 4 || parts[0] != First || !Number(parts[1], out float day) || !Number(parts[2], out float signDays)) return false;
        saved = new RuinSaved { day = day, signDays = signDays, village = parts[3] };
        return true;
    }

    static bool Number(string text, out float v) => float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out v) && v >= 0f && !float.IsNaN(v) && !float.IsInfinity(v);
}
