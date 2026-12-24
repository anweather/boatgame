using UnityEngine;

// The words a shore is told in (Tales), each people's own way (CityVoice's shore, shoreWaits and shoreEcho, from its voice.json; the near village's twelve here): the bearing as so many hands, a fist at the end of a straight arm, left or right of where the sun comes up, stands at noon or goes down, or of where a shadow points at noon; then the sign, as what the crew will see; and, when the sign shows only by day and the crew would come in the dark, the same with a word to wait for the light. Echo is what the second of two at the fire says back when one tells the other.
public static class TaleWords
{
    public const float HandDegrees = 10f;
    public const string NearVillage = "near", Home = "home";

    static readonly string[] hands = { "straight at", "one hand", "two hands", "three hands", "four hands", "five hands" };

    static readonly (float bearing, string where)[] marks = { (0f, "where your shadow points at noon"), (90f, "where the sun comes up"), (180f, "where the sun stands at noon"), (270f, "where the sun goes down") };

    static readonly string[] near = { "{W}. Look for {S}.", "Sleep first, then {w}. Look for {S}.", "Is it far? It is only far once." };

    static (string says, string waits, string echo) Of(string voice)
    {
        if (voice == NearVillage) return (near[0], near[1], near[2]);
        var v = CityVoice.Of(voice) ?? CityVoice.Of(Home);
        return (v.shore, v.shoreWaits, v.shoreEcho);
    }

    public static string Toward(float bearing)
    {
        var best = marks[0];
        float off = 360f;
        foreach (var m in marks)
        {
            float d = Mathf.DeltaAngle(m.bearing, bearing);
            if (Mathf.Abs(d) >= Mathf.Abs(off)) continue;
            off = d;
            best = m;
        }
        int count = Mathf.Min(Mathf.RoundToInt(Mathf.Abs(off) / HandDegrees), hands.Length - 1);
        return count == 0 ? $"{hands[0]} {best.where}" : $"{hands[count]} {(off < 0f ? "left" : "right")} of {best.where}";
    }

    static string Capital(string s) => char.ToUpperInvariant(s[0]) + s.Substring(1);

    public static string Say(string voice, float bearing, ShoreSign sign, bool waits)
    {
        var v = Of(voice);
        string way = Toward(bearing);
        return (waits ? v.waits : v.says).Replace("{W}", Capital(way)).Replace("{w}", way).Replace("{S}", sign.seen).Replace("{T}", sign.shortly).Replace("{t}", char.ToLowerInvariant(sign.shortly[0]) + sign.shortly.Substring(1));
    }

    public static string Echo(string voice) => Of(voice).echo;
}
