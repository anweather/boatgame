using System.Collections.Generic;
using UnityEngine;

// What somebody always knows: anyone who lives where the crew has come ashore knows one shore it has not walked yet, and says it in two or three short sentences, the way by the sun in hands held out at arm's length (TaleWords) and the sign that shore will give when they come (Goals' ShoreSigns), never a name, a number of kilometres or a mark on a chart; where nobody lives, the seat at the path's view looks out to that same shore. It is the nearest by boat within its reach; none in the stormy seas, and none where the crew has been. A sum of what the crew has walked, where it stands and the hour (D2), so every machine hears the same, and when it has been walked the next is known. Nothing is paid for it. The caller hands in the shores that may be spoken of: never the Evening Door (Untold).
public sealed class TalePlace
{
    public long place;
    public string biome;
    public string[] signs = System.Array.Empty<string>();
    public Vector2 metresAway;
    public float kmByBoat;
    public bool walked, stormy, lived;

    public float Km => metresAway.magnitude / 1000f;

    public float Bearing => Mathf.Atan2(metresAway.x, metresAway.y) * Mathf.Rad2Deg;
}

public sealed class Tale
{
    public TalePlace of;
    public ShoreSign sign;
    public bool waits;

    public string Words(string voice) => TaleWords.Say(voice, of.Bearing, sign, waits);
}

public static class Tales
{
    public static TalePlace Nearest(IReadOnlyList<TalePlace> places, float reachKm)
    {
        TalePlace best = null;
        foreach (var p in places)
        {
            if (p.walked || p.stormy || p.kmByBoat > reachKm) continue;
            if (best == null || p.kmByBoat < best.kmByBoat || p.kmByBoat == best.kmByBoat && p.place < best.place) best = p;
        }
        return best;
    }

    public static Tale Next(IReadOnlyList<TalePlace> places, AskBoat boat, float reachKm, float hour, TalkSettings s)
    {
        var best = Nearest(places, reachKm);
        if (best == null) return null;
        var sign = ShoreSigns.Promised(best.biome, best.signs, best.lived, hour, best.kmByBoat, HoursAKm(boat, s), out bool waits);
        return new Tale { of = best, sign = sign, waits = waits };
    }

    public static float HoursAKm(AskBoat boat, TalkSettings s) => (float)(1000.0 / s.pace.MetresASecond(boat) / s.daySeconds * 24.0);
}
