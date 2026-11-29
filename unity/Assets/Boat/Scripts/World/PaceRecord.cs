using System.Collections.Generic;
using System.Globalization;

// The world's pace as a save keeps it (R16): the day's length, the hour the world begins at, how fast the weather runs and from where, as plain numbers, and each weather kind's setting by its name. The sky makes its pace from it (PaceSettings.Of) and writes it (PaceSettings.Record, Kept), so the save never names the sky.
[System.Serializable]
public struct PaceRecord
{
    public float dayMinutes, startHour, weatherPace;
    public double weatherStart;

    [System.Serializable]
    public struct Named
    {
        public string name;
        public float value;
    }

    static readonly System.Text.RegularExpressions.Regex Pair = new("\"(\\w+)\"\\s*:\\s*(-?[0-9][0-9.eE+-]*)");

    public static IEnumerable<(string name, double value)> Pairs(string text)
    {
        foreach (System.Text.RegularExpressions.Match m in Pair.Matches(text ?? ""))
            if (double.TryParse(m.Groups[2].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
                yield return (m.Groups[1].Value, v);
    }

    public static List<Named> NamedIn(string text)
    {
        var list = new List<Named>();
        foreach (var (name, value) in Pairs(text)) list.Add(new Named { name = name, value = (float)value });
        return list;
    }

    public static string Inside(string json, string key)
    {
        int at = json.IndexOf("\"" + key + "\"", System.StringComparison.Ordinal);
        if (at < 0) return "";
        int open = json.IndexOf('{', at);
        if (open < 0) return "";
        int depth = 0;
        for (int i = open; i < json.Length; i++)
        {
            if (json[i] == '{') depth++;
            else if (json[i] == '}' && --depth == 0) return json.Substring(open, i - open + 1);
        }
        return "";
    }
}
