using System.Globalization;

// Where the storm that ruins the village stands, as one line of text for the save and for a friend who joins (S06): the day of the world's clock it began (0 not begun), how many days its signs last, its shape (StormShape) when it is not the usual one, and, once it is past, what it left of the village as the village's own text (HomeVillageRuin.Text). The storm itself is worked out from these, so it goes on as it was from any moment.
public struct RuinSaved
{
    public const string First = "ruin1", Shaped = "ruin2";
    const char Between = ';';

    public float day, signDays;
    public StormShape shape;
    public string village;

    public readonly bool Begun => day > 0f;

    static string Say(float v) => v.ToString("R", CultureInfo.InvariantCulture);

    static string Say(in StormShape s) => string.Join(",", Say(s.rise), Say(s.height), Say(s.eye), Say(s.second), Say(s.tail), Say(s.wall), Say(s.lull), Say(s.pushes), Say(s.pushesAfter));

    readonly bool Usual => shape.Equals(default) || shape.Equals(StormShape.Default);

    public readonly string Text => Usual
        ? string.Join(Between.ToString(), First, Say(day), Say(signDays), village ?? "")
        : string.Join(Between.ToString(), Shaped, Say(day), Say(signDays), Say(shape), village ?? "");

    public static bool TryRead(string text, out RuinSaved saved)
    {
        saved = default;
        if (string.IsNullOrEmpty(text)) return true;
        bool shaped = text.StartsWith(Shaped + Between, System.StringComparison.Ordinal);
        int count = shaped ? 5 : 4;
        var shape = StormShape.Default;
        var parts = text.Split(new[] { Between }, count);
        if (parts.Length != count || !shaped && parts[0] != First || !Number(parts[1], out float day) || !Number(parts[2], out float signDays) || shaped && !TryShape(parts[3], out shape)) return false;
        saved = new RuinSaved { day = day, signDays = signDays, shape = shape, village = parts[count - 1] };
        return true;
    }

    static bool TryShape(string text, out StormShape shape)
    {
        shape = default;
        var parts = text.Split(',');
        var v = new float[9];
        if (parts.Length != v.Length) return false;
        for (int k = 0; k < v.Length; k++)
            if (!Number(parts[k], out v[k])) return false;
        shape = new StormShape { rise = v[0], height = v[1], eye = v[2], second = v[3], tail = v[4], wall = v[5], lull = v[6], pushes = (int)v[7], pushesAfter = (int)v[8] };
        return true;
    }

    static bool Number(string text, out float v) => float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out v) && v >= 0f && !float.IsNaN(v) && !float.IsInfinity(v);
}
