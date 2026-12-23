using System.Collections.Generic;
using UnityEngine;

// What somebody always knows: anyone who lives where the crew has come ashore knows one shore it has not walked yet, and says it in two short sentences, the way by the sun (Directions) with the days in the crew's own boat, and the sign that shore gives (HalfWay.SignOf), never a mark on a chart; where nobody lives, the seat at the path's view looks out to that same shore. It is the nearest by boat within its reach; none in the stormy seas, and none where the crew has been. A sum of what the crew has walked and where it stands (D2), so every machine hears the same, and when it has been walked the next is known. Nothing is paid for it. The caller hands in the shores that may be spoken of: never the Evening Door (Untold).
public sealed class TalePlace
{
    public int place;
    public string sign;
    public Vector2 metresAway;
    public float kmByBoat;
    public bool walked, stormy;

    public float Km => metresAway.magnitude / 1000f;

    public float Bearing => Mathf.Atan2(metresAway.x, metresAway.y) * Mathf.Rad2Deg;
}

public sealed class Tale
{
    public TalePlace of;
    public string words;
}

public static class Tales
{
    public static Tale Next(IReadOnlyList<TalePlace> places, AskBoat boat, float reachKm, TalkSettings s)
    {
        TalePlace best = null;
        foreach (var p in places)
        {
            if (p.walked || p.stormy || p.kmByBoat > reachKm) continue;
            if (best == null || p.kmByBoat < best.kmByBoat || p.kmByBoat == best.kmByBoat && p.place < best.place) best = p;
        }
        return best == null ? null : new Tale { of = best, words = Words(best, boat, s) };
    }

    public static string Words(TalePlace p, AskBoat boat, TalkSettings s)
    {
        string way = Directions.Sun(p.Bearing);
        return $"{char.ToUpperInvariant(way[0])}{way.Substring(1)}, {Sail(p.kmByBoat, boat, s)}. You know it by {p.sign}.";
    }

    static string Sail(float km, AskBoat boat, TalkSettings s)
    {
        double days = km * 1000.0 / s.pace.MetresASecond(boat) / s.daySeconds;
        return days < s.morningDays ? "a morning's sail" : days < s.halfDays ? "half a day's sail" : days < s.oneDays ? "a day's sail" : $"{TalkWords.Number((int)System.Math.Round(days))} days' sail";
    }
}
